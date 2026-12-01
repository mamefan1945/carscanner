using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_AvgSpeedGPS : CalculatedPIDV2
{
	private IPIDFloatValue GPSSpeedPID;

	private long speed_sum;

	private long TicksLastRead;

	private double S;

	private long TimeSinceStart;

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

	public PID_AvgSpeedGPS(IPIDFloatValue GPSSpeedPID)
		: base(PID.GetResourceString("PID_CalculatedAvgSpeedGPS"), "AVG_SPEED_GPS", UnitsHelper.Units.kmh)
	{
		this.GPSSpeedPID = GPSSpeedPID;
		Minimum = 0.0;
		Maximum = 150.0;
		Command = "AVG_SPEED_GPS";
		Id = 543;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (TicksLastRead == 0L)
		{
			TicksLastRead = DateTimeNowHelper.NowSafe.Ticks;
			result = 0.0;
			return false;
		}
		long ticks = DateTimeNowHelper.NowSafe.Ticks;
		TimeSpan timeSpan = new TimeSpan(ticks - TicksLastRead);
		TicksLastRead = ticks;
		double num = GPSSpeedPID.Value * timeSpan.TotalHours;
		S += num;
		TimeSinceStart += timeSpan.Ticks;
		result = S / new TimeSpan(TimeSinceStart).TotalHours;
		return true;
	}

	public override void Initialize()
	{
		ResetValues();
		DependencyPID = GPSSpeedPID;
		base.Initialize();
	}

	public override void ResetValues()
	{
		SetValue(0.0);
		TicksLastRead = 0L;
		speed_sum = 0L;
		S = 0.0;
		TimeSinceStart = 0L;
	}
}
