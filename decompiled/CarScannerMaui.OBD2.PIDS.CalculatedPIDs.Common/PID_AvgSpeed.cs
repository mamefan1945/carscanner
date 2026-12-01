using System;
using System.Diagnostics;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_AvgSpeed : CalculatedPIDV2
{
	private Stopwatch sw;

	private long total_time_ticks;

	private double maxSpeed;

	private PID_TotalDistance TotalDistancePID;

	public PID_AvgSpeed(PID_TotalDistance TotalDistancePID)
		: base(PID.GetResourceString("PID_CalculatedAvgSpeed"), "AVG_SPEED", UnitsHelper.Units.kmh)
	{
		this.TotalDistancePID = TotalDistancePID;
		Minimum = 0.0;
		Maximum = 150.0;
		Id = 233;
		sw = new Stopwatch();
	}

	public override void ResetValues()
	{
		sw.Restart();
		total_time_ticks = 0L;
		maxSpeed = 0.0;
		base.ResetValues();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (TotalDistancePID != null && TotalDistancePID.DependencyPID != null)
		{
			TimeSpan timeSpan = new TimeSpan(TotalDistancePID.timeElapsedTicks);
			double num = TotalDistancePID.Value / timeSpan.TotalHours;
			result = num;
			return true;
		}
		result = 0.0;
		return false;
	}

	public override void Initialize()
	{
		sw?.Stop();
		sw = new Stopwatch();
		total_time_ticks = 0L;
		DependencyPID = TotalDistancePID;
		base.Initialize();
	}
}
