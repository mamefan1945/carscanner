using System;
using System.Threading.Tasks;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.SpeedTest;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.CarPlay;

public static class CarPlayOBDHelper
{
	public static async Task StartConnectionLight()
	{
		_ = 6;
		try
		{
			if (App.OBDReader.CurrentStatus != OBDDataReaderStatus.Disconnected)
			{
				return;
			}
			if (!ae.a)
			{
				CarPlayManager.Instance?.DisplayAlert(Translate.GetString("main_VersionOutdatedTitle") + "\n" + Translate.GetString("main_VersionOutdatedText"));
				return;
			}
			if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceID))
			{
				CarPlayManager.Instance?.DisplayAlert(Translate.GetString("main_NoBTLE_DeviceSelectedTitle") + "\n" + Translate.GetString("main_NoBTLE_DeviceSelectedText"));
				return;
			}
			if ((SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth || SharedSettings.Current.ConnectionType == ConnectionTypes.MFI_OBDLinkMXPlus) && string.IsNullOrEmpty(SharedSettings.Current.BTDeviceID))
			{
				CarPlayManager.Instance?.DisplayAlert(Translate.GetString("main_NoBT_DeviceSelectedTitle") + "\n" + Translate.GetString("main_NoBT_DeviceSelectedText"));
				return;
			}
			App.OBDReader.DisconnectRequested = false;
			if (OperatingSystem.IsIOS())
			{
				try
				{
					if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && OperatingSystem.IsIOSVersionAtLeast(13) && PlatformHelper.IOSService.IsCoreBluetoothAuthorizationStatusDeniedOrRestricted())
					{
						CarPlayManager.Instance?.DisplayAlert(Translate.GetString("settings_DeviceSelector_Android12BluetoothPermissionMissing_Title") + "\n" + Translate.GetString("main_NoBluetoothPermissionText"));
					}
				}
				catch
				{
				}
			}
			if (SharedSettings.Current.ForceProfileUpdateScheduled)
			{
				w.c();
			}
			bool connected = false;
			try
			{
				LifecycleLogger.Log("OBDReader.stopwatch.Restart//CPOBDHelper.StartConnectionLight", "StartConnectionLight", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\CarPlay\\CarPlayOBDHelper.cs", 84, writeToLog: true);
				DataRecorderV2.StopRecording(OBDDataReaderStatus.Disconnected);
				App.OBDReader.stopwatch.Restart();
				SharedSettings.Current.OptimizedRequestStuckCounter = 0;
				App.OBDReader?.ELMStatus?.ResetErrorsState();
				if (SharedSettings.Current.SpeedCalibrationTaskPending && SpeedCalibrationModelV2.Instance == null)
				{
					SpeedCalibrationModelV2.Instance = new SpeedCalibrationModelV2();
				}
				OBDRequestQueueOptimizer.ClearOptimizationDictionary();
				await Task.Run(async () =>
				{
					connected = await App.OBDReader.Connect();
				}).ConfigureAwait(continueOnCapturedContext: true);
			}
			catch (Exception)
			{
			}
			if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && !connected && SharedSettings.Current.SearchForBTLEIfConnectionFailed && !App.OBDReader.DisconnectRequested)
			{
				OBDDataReaderStatus prevStatus = App.OBDReader.CurrentStatus;
				App.OBDReader.SetStatusForTest(OBDDataReaderStatus.ConnectingToECU);
				bool flag = await BTLEDeviceSelectorViewModel.FindDeviceWithRandomizedUUID();
				App.OBDReader.SetStatusForTest(prevStatus);
				if (flag)
				{
					try
					{
						OBDRequestQueueOptimizer.ClearOptimizationDictionary();
						await Task.Run(async () =>
						{
							try
							{
								connected = await App.OBDReader.Connect();
							}
							catch (Exception)
							{
							}
						}).ConfigureAwait(continueOnCapturedContext: true);
					}
					catch (Exception)
					{
					}
				}
			}
			string device_id = "";
			switch (SharedSettings.Current.ConnectionType)
			{
			case ConnectionTypes.BluetoothLE:
				device_id = SharedSettings.Current.BTLEDeviceID;
				break;
			case ConnectionTypes.Bluetooth:
				device_id = SharedSettings.Current.BTDeviceID;
				break;
			case ConnectionTypes.WiFi:
				device_id = SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort;
				break;
			}
			aa.d(device_id);
			if (!connected || App.OBDReader.DisconnectRequested)
			{
				return;
			}
			int attempts = 3;
			if (SharedSettings.Current.ProtocolNumber == 0 && SharedSettings.Current.UseDefaultInit)
			{
				attempts = 2;
			}
			App.OBDReader.CarInfoModel.Reset();
			bool initResult = false;
			Progress<string> progress = new Progress<string>();
			await Task.Run(async () =>
			{
				initResult = await App.OBDReader.a(attempts, OBDDataReader.InitModes.Default, progress);
			}).ConfigureAwait(continueOnCapturedContext: true);
			if (initResult)
			{
				SharedSettings.Current.FreePeriodGoodConnections++;
				if (!SharedSettings.Current.AdsProductPurchased)
				{
					ab.c();
				}
				if (OperatingSystem.IsAndroid() && SharedSettings.Current.AndroidStartBackgroundService)
				{
					PlatformHelper.DroidService?.AndroidHelper_StartService();
				}
				App.OBDReader.CurrentCarData.Recorder?.Save();
				await Task.Delay(500);
				await App.OBDReader.CarInfoModel.Load(LoadTests: false, TimeSpan.FromSeconds(3L));
				await Task.Delay(500);
				if (SharedSettings.Current.RecordData)
				{
					DataRecorderV2.StartRecording();
				}
				else
				{
					App.OBDReader.CurrentCarData.Recorder = null;
				}
				OBDRequestProducerStatic.UpdateOBDReaderRequests();
				SpeedTestViewModel.Instance.Initialize();
			}
		}
		catch (Exception)
		{
		}
	}

	public static void Initialize()
	{
		CustomPIDViewModel.LoadAllSafe();
	}
}
