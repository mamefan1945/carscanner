namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_GPSAltitude : CalculatedPIDV2
{
	private PID_GPSSpeed GPSSpeedPID;

	public override bool IsAvailable
	{
		get
		{
			if (GPSSpeedPID == null)
			{
				return false;
			}
			return GPSSpeedPID.IsAvailable;
		}
		set
		{
			base.IsAvailable = value;
		}
	}

	public PID_GPSAltitude(PID_GPSSpeed gps_speed)
		: base(PID.GetResourceString("PID_GPSAltitude"), "GPS_ALTITUDE", UnitsHelper.Units.meters)
	{
		Minimum = 0.0;
		Maximum = 150.0;
		Command = "GPS_ALTITUDE";
		Role = Roles.GPS_Altitude;
		GPSSpeedPID = gps_speed;
	}

	public override void Initialize()
	{
		ResetValues();
		DependencyPID = GPSSpeedPID;
		base.Initialize();
	}

	internal void ReportAltitudeFromOtherSource(double lastAltitude)
	{
		SetValue(lastAltitude);
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = Value;
		if (IsAvailable && double.IsFinite(result))
		{
			return true;
		}
		return false;
	}
}
