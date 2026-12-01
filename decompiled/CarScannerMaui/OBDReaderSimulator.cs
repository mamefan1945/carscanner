using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui;

public class OBDReaderSimulator
{
	private static Random rnd = new Random(4623870);

	private static OBDReaderSimulator _Current = null;

	public List<PID> PIDsChanging = new List<PID>(300);

	private static byte temp_b = 200;

	public static OBDReaderSimulator Current
	{
		get
		{
			if (_Current == null)
			{
				_Current = new OBDReaderSimulator();
			}
			return _Current;
		}
	}

	public bool IsActive { get; private set; }

	private OBDDataReader reader => App.OBDReader;

	public static void Reload()
	{
		Current.Stop();
		_Current = null;
	}

	private OBDReaderSimulator()
	{
	}

	public void CreateFreezeFrame()
	{
		App.OBDReader.CurrentCarData.FreezeFrameNumber.ToString("X2", CultureInfo.InvariantCulture);
		Random random = new Random();
		byte[] array = new byte[80];
		if (OperatingSystem.IsAndroid())
		{
			random.NextBytes(array);
		}
		foreach (PID mode02PID in App.OBDReader.CurrentCarData.Mode02PIDs)
		{
			try
			{
				RandomizePid(random, mode02PID, array);
			}
			catch
			{
			}
		}
	}

	private static void RandomizePidV2(PID pid, byte[] data)
	{
		if (pid is IPIDFloatValue { Minimum: var num, Maximum: var num2 } iPIDFloatValue)
		{
			if (!double.IsNaN(num) && !double.IsNaN(num2) && !double.IsInfinity(num) && !double.IsInfinity(num2))
			{
				if (num > num2)
				{
					double num3 = num2;
					num2 = num;
					num = num3;
				}
				double value = num + rnd.NextDouble() * (num2 - num);
				iPIDFloatValue.SetValue(value);
			}
		}
		else
		{
			byte[] data2;
			if (pid.Command == "0902")
			{
				data2 = Encoding.UTF8.GetBytes(" 2C4GJ453XYR693123");
			}
			else if (pid.Command == "0904")
			{
				data2 = Encoding.UTF8.GetBytes(" 012034A");
			}
			else
			{
				data2 = ((!(pid.Command == "090A")) ? data : Encoding.UTF8.GetBytes(" Engine.Control"));
			}
			pid.Decode(data2, App.OBDReader.stopwatch.Elapsed, "7E8");
		}
	}

	private static void RandomizePid(Random rnd, PID pid, byte[] data)
	{
		byte[] array;
		if (pid.Command == "0902")
		{
			array = Encoding.UTF8.GetBytes(" 2C4GJ453XYR693123");
		}
		else if (pid.Command == "0904")
		{
			array = Encoding.UTF8.GetBytes(" 012034A");
		}
		else if (pid.Command == "090A")
		{
			array = Encoding.UTF8.GetBytes(" Engine.Control");
		}
		else if (OperatingSystem.IsIOS())
		{
			array = ((!(pid is CustomPID)) ? new byte[24] : new byte[64]);
			rnd.NextBytes(array);
		}
		else
		{
			array = data;
		}
		pid.Decode(array, App.OBDReader.stopwatch.Elapsed, "7E8");
	}

	public async Task Start(bool loadSavedSensors)
	{
		PIDsChanging.Clear();
		if (loadSavedSensors)
		{
			foreach (PID liveDataPID in reader.CurrentCarData.LiveDataPIDs)
			{
				liveDataPID.IsAvailable = false;
			}
			try
			{
				string[] array = SharedSettings.Current.LastCarAvailableSensors.Split(new char[1] { ';' });
				for (int num = 0; num < array.Length; num++)
				{
					int id = 0;
					int.TryParse(array[num], out id);
					PID pID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID2) => pID2.Id == id);
					if (pID != null)
					{
						PIDsChanging.Add(pID);
						pID.IsAvailable = true;
					}
				}
			}
			catch (Exception ex)
			{
				_ = ex;
				await Start(loadSavedSensors: false);
				return;
			}
		}
		else if (SharedSettings.Current.UseOBD2)
		{
			foreach (PID liveDataPID2 in reader.CurrentCarData.LiveDataPIDs)
			{
				if (!(liveDataPID2 is PID014F_MaxValues) && !(liveDataPID2 is PID0150_MAFMaxValues) && !(liveDataPID2 is PID_SupportedPids) && !(liveDataPID2.Command == "0908") && !(liveDataPID2.Command == "090B"))
				{
					liveDataPID2.IsAvailable = true;
					PIDsChanging.Add(liveDataPID2);
				}
			}
		}
		foreach (CustomPID item in CustomPIDViewModel.CurrentProfile.PidCollection)
		{
			if (item.IsAvailable)
			{
				PIDsChanging.Add(item);
			}
		}
		foreach (CustomPID item2 in CustomPIDViewModel.CurrentCustom.PidCollection)
		{
			item2.IsAvailable = true;
			if (item2.IsAvailable)
			{
				PIDsChanging.Add(item2);
			}
		}
		reader.CurrentCarData.InitializeCalculatedPIDs();
		IsActive = true;
		App.OBDReader.CurrentELMFormat = ELMFormat.CAN11bit;
		Thread thread = new Thread(async () =>
		{
			await Worker();
		});
		thread.Priority = ThreadPriority.Lowest;
		thread.Start();
	}

	private async ValueTask Worker()
	{
		int batchSize = 50;
		int batchDelayMs = 0;
		int loopDelayMs = 0;
		Stopwatch sw = new Stopwatch();
		sw.Start();
		while (IsActive)
		{
			long loopStart = sw.ElapsedMilliseconds;
			try
			{
				List<PID> pids = new List<PID>(PIDsChanging);
				byte[] data = new byte[80];
				rnd.NextBytes(data);
				int total = pids.Count;
				for (int num = 0; num < total; num += batchSize)
				{
					if (!IsActive)
					{
						break;
					}
					int num2 = Math.Min(batchSize, total - num);
					for (int num3 = 0; num3 < num2; num3++)
					{
						RandomizePidV2(pids[num + num3], data);
						if (!IsActive)
						{
							break;
						}
					}
					if (IsActive && batchDelayMs > 0)
					{
						await Task.Delay(batchDelayMs);
					}
				}
			}
			catch (Exception)
			{
			}
			if (sw.ElapsedMilliseconds - loopStart < 200)
			{
				await Task.Delay(200);
			}
			if (loopDelayMs > 0)
			{
				await Task.Delay(loopDelayMs);
			}
		}
		sw.Stop();
	}

	public void Stop()
	{
		IsActive = false;
		App.OBDReader.SetStatusForTest(OBDDataReaderStatus.Disconnected);
	}
}
