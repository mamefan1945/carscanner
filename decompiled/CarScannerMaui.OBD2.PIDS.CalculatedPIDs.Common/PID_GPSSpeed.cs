using System;
using System.Linq;
using CarScannerMaui.GPS;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_GPSSpeed : SensorPID, IGpsLocationConsumer
{
	private volatile bool isRunning;

	private PID_GPSAltitude PID_altitude;

	public PID_GPSSpeed()
		: base(PID.GetResourceString("PID_GPSSpeed"), "GPS_SPEED", UnitsHelper.Units.kmh)
	{
		Minimum = 0.0;
		Maximum = 150.0;
		Command = "GPS_SPEED";
		Role = Roles.GPS_Speed;
		CheckIsEnabled();
	}

	public override void Initialize()
	{
		CheckIsEnabled();
		PID_altitude = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_GPSAltitude) as PID_GPSAltitude;
	}

	private void CheckIsEnabled()
	{
		if (!SharedSettings.Current.UseGPS)
		{
			IsAvailable = false;
		}
		else if (Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>().GetAwaiter().GetResult() == PermissionStatus.Granted)
		{
			IsAvailable = true;
		}
		else
		{
			IsAvailable = false;
		}
	}

	public override async void Start()
	{
		if (!isRunning && Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>().GetAwaiter().GetResult() == PermissionStatus.Granted)
		{
			IGpsTrackingService gPSService = PlatformHelper.CommonService.GPSService;
			if (gPSService == null)
			{
				IsAvailable = false;
				isRunning = false;
			}
			else
			{
				await gPSService.AddConsumer(this);
				isRunning = true;
			}
		}
	}

	public override async void Stop()
	{
		isRunning = false;
		if (PlatformHelper.CommonService.GPSService != null)
		{
			await (PlatformHelper.CommonService.GPSService?.RemoveConsumer(this));
		}
	}

	public void ReportSpeedFromOtherSource(double value)
	{
		Value = value;
		SpeedCalibrationModelV2.Instance?.RecordGPSSpeed(Value, TimeStamp);
	}

	public void LocationChanged(GpsLocation location)
	{
		if (location == null)
		{
			return;
		}
		double? horizontalAccuracyMeters = location.HorizontalAccuracyMeters;
		if (horizontalAccuracyMeters.HasValue)
		{
			double valueOrDefault = horizontalAccuracyMeters.GetValueOrDefault();
			if (valueOrDefault > SharedSettings.Current.GpsMinHorizontalAccuracy)
			{
				return;
			}
		}
		horizontalAccuracyMeters = location.SpeedAccuracyMetersPerSecond;
		if (horizontalAccuracyMeters.HasValue)
		{
			double valueOrDefault2 = horizontalAccuracyMeters.GetValueOrDefault();
			if (valueOrDefault2 > SharedSettings.Current.GpsMinSpeedAccuracy)
			{
				return;
			}
		}
		if (location.SpeedSource == SpeedSourceKind.Platform && location.SpeedKmH.HasValue && location.SpeedKmH.HasValue)
		{
			Value = location.SpeedKmH.Value;
			SpeedCalibrationModelV2.Instance?.RecordGPSSpeed(Value, TimeStamp);
		}
		if (!location.AltitudeMeters.HasValue || !location.AltitudeMeters.HasValue || PID_altitude == null)
		{
			return;
		}
		horizontalAccuracyMeters = location.VerticalAccuracyMeters;
		if (horizontalAccuracyMeters.HasValue)
		{
			double valueOrDefault3 = horizontalAccuracyMeters.GetValueOrDefault();
			if (valueOrDefault3 <= SharedSettings.Current.GpsMinVerticalAccuracy)
			{
				PID_altitude.ReportAltitudeFromOtherSource(location.AltitudeMeters.Value);
			}
		}
	}

	public void StatusChanged(GpsTrackingState State, string message)
	{
	}

	public void ErrorOccurred(Exception exc)
	{
	}
}
