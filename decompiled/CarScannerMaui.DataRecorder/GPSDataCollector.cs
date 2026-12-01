using System;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.GPS;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.DataRecorder;

internal class GPSDataCollector : IGpsLocationConsumer
{
	private PID_GPSSpeed gpsSpeedPid;

	private PID_GPSAltitude gpsAltPid;

	public static GPSDataCollector Instance { get; private set; } = new GPSDataCollector();

	public bool IsUpdating { get; private set; }

	public double LastLongtitude { get; private set; }

	public double LastLatitude { get; private set; }

	public double LastGPSSpeed { get; private set; }

	public double LastAltitude { get; private set; }

	public DateTime LastGPSTimeStamp { get; private set; }

	public async void StartUpdates()
	{
		if (IsUpdating)
		{
			await Task.Delay(TimeSpan.FromSeconds(5L));
			if (IsUpdating || App.OBDReader.CurrentStatus != OBDDataReaderStatus.ConnectedToECU)
			{
				return;
			}
		}
		if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted)
		{
			IGpsTrackingService gPSService = PlatformHelper.CommonService.GPSService;
			if (gPSService != null)
			{
				IsUpdating = true;
				gpsSpeedPid = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_GPSSpeed) as PID_GPSSpeed;
				gpsAltPid = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_GPSAltitude) as PID_GPSAltitude;
				await gPSService.AddConsumer(this);
			}
		}
		else
		{
			SharedSettings.Current.RecordLocationData = false;
		}
	}

	internal async void StopUpdates()
	{
		IsUpdating = false;
		IGpsTrackingService gPSService = PlatformHelper.CommonService.GPSService;
		if (gPSService != null)
		{
			await gPSService.RemoveConsumer(this);
		}
	}

	public void LocationChanged(GpsLocation location)
	{
		bool flag = false;
		bool flag2 = false;
		if (LastLatitude != location.Latitude || LastLongtitude != location.Longitude)
		{
			LastLatitude = location.Latitude;
			LastLongtitude = location.Longitude;
			App.OBDReader?.CurrentCarData?.Recorder?.Record(LastLatitude, LastLongtitude);
		}
		if (gpsSpeedPid != null && location.SpeedSource == SpeedSourceKind.Platform && location.SpeedKmH.HasValue && location.SpeedAccuracyMetersPerSecond <= 1.0)
		{
			LastGPSSpeed = location.SpeedKmH.Value;
			gpsSpeedPid?.ReportSpeedFromOtherSource(LastGPSSpeed);
			flag = true;
		}
		if (gpsAltPid != null && location.AltitudeMeters.HasValue && location.VerticalAccuracyMeters < 50.0)
		{
			LastAltitude = location.AltitudeMeters.Value;
			gpsAltPid?.ReportAltitudeFromOtherSource(LastAltitude);
			flag2 = true;
		}
		if (SharedSettings.Current.AbrpEnabled && SharedSettings.Current.AbrpSendLocation && !string.IsNullOrEmpty(SharedSettings.Current.AbrpVehicleToken))
		{
			App.OBDReader?.CurrentCarData?.AbrpBuffer?.AddLocationData(flag ? new double?(location.Latitude) : ((double?)null), flag ? new double?(location.Longitude) : ((double?)null), flag2 ? location.AltitudeMeters : ((double?)null), location.CourseDegrees);
		}
	}

	public void StatusChanged(GpsTrackingState State, string message)
	{
	}

	public void ErrorOccurred(Exception exc)
	{
	}
}
