using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.ProfilesV2;

internal static class ProfileSupportedPidsTester
{
	public static bool IsTesting { get; private set; }

	public static async Task<string> PerformTest(IProgress<int> progress, CancellationToken cancellationToken)
	{
		IsTesting = true;
		SharedSettings.Current.ShouldCheckProfilePIDs = false;
		object lock_object = new object();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		List<CustomPID> pids_for_test = CustomPIDViewModel.CurrentProfile.PidCollection.Concat(CustomPIDViewModel.DisabledProfile.PidCollection).ToList();
		if (pids_for_test.Count == 0)
		{
			IsTesting = false;
			return "";
		}
		int max_disconnect_counter = 3;
		List<OBDRequest> requests = new List<OBDRequest>(pids_for_test.Count);
		App.OBDReader.NO_DATA_Counter = 0;
		bool tooMuchErrorsDetected = false;
		List<CustomPID> supported_pids = new List<CustomPID>();
		new List<CustomPID>();
		List<CustomPID> action_pids = pids_for_test.Where((CustomPID customPID) => customPID.IsAction).ToList();
		foreach (CustomPID item in action_pids)
		{
			pids_for_test.Remove(item);
		}
		int disconnectCounter = 0;
		CurrentStatusChangedEvent obdReaderStatusChanged = (OBDDataReaderStatus NewStatus) =>
		{
			if (cancellationToken.IsCancellationRequested)
			{
				try
				{
					if (semaphore.CurrentCount == 0)
					{
						semaphore.Release();
					}
					return;
				}
				catch
				{
					return;
				}
			}
			switch (NewStatus)
			{
			case OBDDataReaderStatus.ConnectingToELM:
				disconnectCounter++;
				if (disconnectCounter > max_disconnect_counter)
				{
					try
					{
						if (semaphore.CurrentCount == 0)
						{
							semaphore.Release();
						}
						break;
					}
					catch
					{
						break;
					}
				}
				break;
			case OBDDataReaderStatus.Disconnected:
				try
				{
					if (semaphore.CurrentCount == 0)
					{
						semaphore.Release();
					}
					break;
				}
				catch
				{
					break;
				}
			}
		};
		App.OBDReader.StatusChanged -= obdReaderStatusChanged;
		App.OBDReader.StatusChanged += obdReaderStatusChanged;
		EventHandler<PID> pidValueChanged = (object pid_sender, PID pid_e) =>
		{
			lock (lock_object)
			{
				if (pid_e != null)
				{
					supported_pids.Add((CustomPID)pid_e);
				}
			}
		};
		LiveDataBaseModel liveDataBaseModel = new LiveDataBaseModel();
		foreach (CustomPID item2 in pids_for_test)
		{
			item2.ValueChanged -= pidValueChanged;
			item2.ValueChanged += pidValueChanged;
			liveDataBaseModel.SelectedPID = item2;
			liveDataBaseModel.GetRequests(requests);
		}
		liveDataBaseModel.SelectedPID = PID.Empty;
		int total = requests.Count;
		int current3 = 0;
		int responseReceivedCounter = 0;
		ResponseReceivedDelegate responseReceivedDelegate = (OBDRequest req, string data) =>
		{
			responseReceivedCounter++;
			App.OBDReader.NO_DATA_Counter = 0;
			if (cancellationToken.IsCancellationRequested)
			{
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
			}
			current3++;
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				double num = (double)current3 * 100.0 / (double)total;
				progress?.Report((int)num);
			});
			if (App.OBDReader.ELMStatus.NoFinishCharacterErrors > 10 || App.OBDReader.ELMStatus.WrongNewLineCharactersCounter > 10 || disconnectCounter > 3)
			{
				tooMuchErrorsDetected = true;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
			}
			foreach (string item3 in App.OBDReader.ELMStatus.ATCommandsNotSupported)
			{
				if (item3.StartsWith("ATFC") || item3.StartsWith("ATSH") || item3.StartsWith("ATSP") || item3.StartsWith("ATCP"))
				{
					tooMuchErrorsDetected = true;
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					App.OBDReader.BadELM = true;
				}
			}
		};
		foreach (OBDRequest item4 in requests)
		{
			item4.Repeat = false;
			item4.ResponseReceived -= responseReceivedDelegate;
			item4.ResponseReceived += responseReceivedDelegate;
		}
		App.OBDReader.ReplaceQueue(requests);
		Task.Run(async () =>
		{
			await App.OBDReader.WaitForCommandQueue();
			await Task.Delay(1000);
			try
			{
				if (semaphore.CurrentCount == 0)
				{
					semaphore.Release();
				}
			}
			catch
			{
			}
		});
		await semaphore.WaitAsync();
		await Task.Delay(1000);
		if (responseReceivedCounter + disconnectCounter < requests.Count)
		{
			IsTesting = false;
			return "";
		}
		App.OBDReader.StatusChanged -= obdReaderStatusChanged;
		foreach (CustomPID item5 in pids_for_test)
		{
			item5.ValueChanged -= pidValueChanged;
		}
		foreach (OBDRequest item6 in requests)
		{
			item6.ResponseReceived -= responseReceivedDelegate;
		}
		_ = App.OBDReader.ELMStatus.ATCommandsNotSupported.Count;
		if (tooMuchErrorsDetected)
		{
			IsTesting = false;
			return Translate.GetString("profile_PidDetectionInterruptedDueToBadELM");
		}
		if (cancellationToken.IsCancellationRequested)
		{
			IsTesting = false;
			return "";
		}
		if (supported_pids.Count == 0)
		{
			IsTesting = false;
			return Translate.GetString("profile_PidDetectionZeroPidsSupported");
		}
		CustomPIDViewModel.CurrentProfile.PidCollection.Clear();
		foreach (CustomPID item7 in supported_pids)
		{
			CustomPIDViewModel.CurrentProfile.PidCollection.Add(item7);
			LiveDataPIDModel.AddPid(item7, checkIfAlreadyContains: true);
		}
		foreach (CustomPID item8 in action_pids)
		{
			CustomPIDViewModel.CurrentProfile.PidCollection.Add(item8);
		}
		CustomPIDViewModel.CurrentProfile.Save();
		List<CustomPID> list = (from customPID in pids_for_test.Except(supported_pids)
			where customPID != null
			select customPID).ToList();
		CustomPIDViewModel.DisabledProfile.PidCollection.Clear();
		foreach (CustomPID item9 in list)
		{
			CustomPIDViewModel.DisabledProfile.PidCollection.Add(item9);
			LiveDataPIDModel.RemovePid(item9);
		}
		CustomPIDViewModel.DisabledProfile.Save();
		IsTesting = false;
		return "";
	}
}
