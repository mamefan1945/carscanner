using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Pages;
using CarScannerMaui.Settings;
using CarScannerMaui.SpeedTest;
using Newtonsoft.Json;

namespace CarScannerMaui.DataRecorder;

public class DataRecorderV2
{
	public const string RECORDED_MARKER = "CARSCANNERRECORD";

	public const int PID_ID_MARKER = 13984144;

	public const int PID_VALUE_MARKER = 19350352;

	private object write_lock = new object();

	public const int DTC_MARKER = 383857192;

	public const int GEO_MARKER = 527891292;

	public const int SPEED_TEST_MARKER = 59201502;

	private bool hasData;

	private DateTime TimeStarted;

	private FileStream _fileStream;

	private BufferedStream _buffered;

	private Dictionary<int, KeyValuePair<string, string>> pids = new Dictionary<int, KeyValuePair<string, string>>();

	private BinaryWriter _bw;

	public string FileName { get; set; }

	public void Record(IPIDFloatValue pid, double TimeStampSeconds)
	{
		if (pid == null || App.OBDSimulator.IsActive)
		{
			return;
		}
		lock (write_lock)
		{
			if (_bw == null)
			{
				Start((App.OBDReader.CarInfoModel != null) ? App.OBDReader.CarInfoModel.VIN : "");
			}
			if (!pids.ContainsKey(pid.Id))
			{
				_bw?.Write(13984144);
				_bw?.Write(pid.Id);
				_bw?.Write(pid.Name ?? "");
				_bw?.Write(pid.ShortName ?? "");
				_bw?.Write((int)pid.Units);
				pids.Add(pid.Id, new KeyValuePair<string, string>(pid.Name ?? "", pid.ShortName ?? ""));
			}
			_bw?.Write(19350352);
			_bw?.Write(TimeStampSeconds);
			_bw?.Write(pid.Id);
			_bw?.Write(pid.Value);
			if (!hasData && double.IsFinite(pid.Value))
			{
				hasData = true;
			}
		}
	}

	public void RecordNaN(IPIDFloatValue pid, double TimeStampSeconds)
	{
		if (App.OBDSimulator.IsActive || pid == null)
		{
			return;
		}
		lock (write_lock)
		{
			string vIN = "";
			if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.VIN != null)
			{
				vIN = App.OBDReader.CarInfoModel.VIN;
			}
			if (_bw == null)
			{
				Start(vIN);
			}
			if (pids != null && !pids.ContainsKey(pid.Id))
			{
				_bw.Write(13984144);
				_bw.Write(pid.Id);
				_bw.Write(pid.Name ?? "");
				_bw.Write(pid.ShortName ?? "");
				_bw.Write((int)pid.Units);
				pids.Add(pid.Id, new KeyValuePair<string, string>(pid.Name ?? "", pid.ShortName ?? ""));
			}
			_bw.Write(19350352);
			_bw.Write(TimeStampSeconds);
			_bw.Write(pid.Id);
			_bw.Write(double.NaN);
		}
	}

	public void Record(DTCItemV2 dtc)
	{
		if (dtc == null || App.OBDSimulator.IsActive)
		{
			return;
		}
		lock (write_lock)
		{
			hasData = true;
			if (_bw == null)
			{
				Start(App.OBDReader.CarInfoModel.VIN ?? "");
			}
			string value = JsonConvert.SerializeObject(dtc);
			_bw?.Write(383857192);
			_bw?.Write(DateTimeNowHelper.NowSafe.Ticks);
			_bw?.Write(value);
		}
	}

	public void Record(List<DTCItemV2> dtcList)
	{
		if (App.OBDSimulator.IsActive)
		{
			return;
		}
		lock (write_lock)
		{
			hasData = true;
			if (_bw == null)
			{
				Start(App.OBDReader.CarInfoModel.VIN);
			}
			foreach (DTCItemV2 dtc in dtcList)
			{
				string value = JsonConvert.SerializeObject(dtc);
				_bw.Write(383857192);
				_bw.Write(DateTimeNowHelper.NowSafe.Ticks);
				_bw.Write(value);
			}
			Save();
		}
	}

	public void Record(double latitude, double longtitude)
	{
		if (!SharedSettings.Current.RecordLocationData || (latitude == 0.0 && longtitude == 0.0) || App.OBDSimulator.IsActive)
		{
			return;
		}
		lock (write_lock)
		{
			hasData = true;
			if (_bw == null)
			{
				Start(App.OBDReader.CarInfoModel.VIN);
			}
			_bw.Write(527891292);
			_bw.Write(App.OBDReader.stopwatch.Elapsed.TotalSeconds);
			_bw.Write(latitude);
			_bw.Write(longtitude);
		}
	}

	public void Record(ISpeedTestBase speedTest)
	{
		if (App.OBDSimulator.IsActive)
		{
			return;
		}
		lock (write_lock)
		{
			hasData = true;
			if (_bw == null)
			{
				Start(App.OBDReader.CarInfoModel.VIN);
			}
			_bw.Write(59201502);
			TimeSpan elapsed = App.OBDReader.stopwatch.Elapsed;
			_bw.Write(elapsed.TotalSeconds);
			ProxySpeedTest proxyTest = ProxySpeedTest.GetProxyTest(speedTest);
			proxyTest.Timestamp = TimeStarted.Add(elapsed);
			string value = JsonConvert.SerializeObject(proxyTest);
			_bw.Write(value);
		}
	}

	public static void StartRecording()
	{
		DataRecorderV2 dataRecorderV = new DataRecorderV2();
		dataRecorderV.Start(App.OBDReader.CarInfoModel.IsVINAvailable ? App.OBDReader.CarInfoModel.VIN : string.Empty);
		App.OBDReader.CurrentCarData.Recorder = dataRecorderV;
		App.OBDReader.StatusChanged -= StopRecording;
		App.OBDReader.StatusChanged += StopRecording;
	}

	public static async void StopRecording(OBDDataReaderStatus NewStatus)
	{
		if (App.OBDSimulator.IsActive || NewStatus != OBDDataReaderStatus.Disconnected)
		{
			return;
		}
		App.OBDReader.StatusChanged -= StopRecording;
		DataRecorderV2 recorder = App.OBDReader.CurrentCarData.Recorder;
		if (recorder == null)
		{
			return;
		}
		recorder?.Stop();
		string localFilePath = FileSystemHelper.GetLocalFilePath(recorder.FileName);
		File.Exists(localFilePath);
		if (!recorder.hasData)
		{
			try
			{
				File.Delete(localFilePath);
			}
			catch (Exception)
			{
			}
		}
		App.OBDReader.CurrentCarData.Recorder = null;
		SimpleMainPage.ShowActivityFrame();
		await Task.Delay(200);
		SimpleMainPage.HideActivityFrame();
	}

	private void Start(string VIN)
	{
		if (App.OBDSimulator.IsActive)
		{
			return;
		}
		TimeStarted = DateTimeNowHelper.NowSafe;
		FileName = TimeStarted.ToString("yyyy-MM-dd HH-mm-ss", CultureInfo.InvariantCulture) + ".brc";
		try
		{
			string localFilePath = FileSystemHelper.GetLocalFilePath(FileName);
			_fileStream = new FileStream(localFilePath, FileMode.Create, FileAccess.ReadWrite, FileShare.Read, 16384, FileOptions.None);
			_buffered = new BufferedStream(_fileStream, 16384);
			_bw = new BinaryWriter(_buffered, Encoding.UTF8);
			_bw.Write("CARSCANNERRECORD");
			_bw.Write(2);
			_bw.Write(VIN ?? "");
			_bw.Write(SharedSettings.Current.CurrentCarName ?? "");
			_bw.Write(SharedSettings.Current.BrandAndProfile ?? "");
			string value = SharedSettings.Current.ConnectionType switch
			{
				ConnectionTypes.WiFi => "Wi-Fi " + SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort, 
				ConnectionTypes.BluetoothLE => "BTLE " + (SharedSettings.Current.BTLEDeviceName ?? "null"), 
				ConnectionTypes.Bluetooth => $"BT {SharedSettings.Current.BTDeviceName} [{SharedSettings.Current.BTDeviceID}]", 
				_ => "", 
			};
			_bw.Write(value);
			_bw.Write(TimeStarted.Ticks);
			GPSDataCollector.Instance.StartUpdates();
		}
		catch (Exception)
		{
			try
			{
				_bw?.Dispose();
			}
			catch
			{
			}
			try
			{
				_buffered?.Dispose();
			}
			catch
			{
			}
			try
			{
				_fileStream?.Dispose();
			}
			catch
			{
			}
			_bw = null;
			_buffered = null;
			_fileStream = null;
		}
	}

	public void Stop()
	{
		if (App.OBDSimulator.IsActive)
		{
			return;
		}
		GPSDataCollector.Instance.StopUpdates();
		lock (write_lock)
		{
			bool flag = hasData;
			try
			{
				_bw?.Flush();
			}
			catch (Exception)
			{
			}
			finally
			{
				try
				{
					_bw?.Dispose();
				}
				catch
				{
				}
				_bw = null;
				_buffered = null;
				_fileStream = null;
			}
			if (flag)
			{
				return;
			}
			try
			{
				string localFilePath = FileSystemHelper.GetLocalFilePath(FileName);
				if (File.Exists(localFilePath))
				{
					File.Delete(localFilePath);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public void Save()
	{
		if (App.OBDSimulator.IsActive)
		{
			return;
		}
		lock (write_lock)
		{
			_bw?.Flush();
		}
	}
}
