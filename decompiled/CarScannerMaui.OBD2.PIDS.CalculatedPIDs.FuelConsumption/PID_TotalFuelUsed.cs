using System;
using System.Diagnostics;
using CarScannerMaui.DriveCyclesV2;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_TotalFuelUsed : CalculatedPIDV2
{
	private PID_InstantFuelRate PID_FuelRate;

	private Stopwatch sw;

	private double S;

	public PID_TotalFuelUsed(PID_InstantFuelRate PID_FuelRate)
		: base(PID.GetResourceString("PID_TotalFuelUsed"), "TOTAL_FUEL_USED", UnitsHelper.Units.liters)
	{
		this.PID_FuelRate = PID_FuelRate;
		Minimum = 0.0;
		Maximum = 40.0;
		Command = "TOTAL_FUEL_USED";
		sw = new Stopwatch();
		Id = 232;
	}

	public override void ResetValues()
	{
		S = 0.0;
		sw.Restart();
		base.ResetValues();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (!sw.IsRunning)
		{
			sw.Start();
			result = 0.0;
			return false;
		}
		result = 0.0;
		TimeSpan elapsed = sw.Elapsed;
		sw.Restart();
		if (elapsed.TotalSeconds > 15.0)
		{
			return false;
		}
		double num = PID_FuelRate.Value * elapsed.TotalHours;
		if (double.IsFinite(num))
		{
			S += num;
			DriveCycleRecorderV2.Instance.RecordFuelStep(num, pid.TimeStamp);
		}
		result = S;
		return true;
	}

	public override void Initialize()
	{
		requiredPIDs.Clear();
		DependencyPID = PID_FuelRate;
		S = 0.0;
		sw.Reset();
		base.Initialize();
	}
}
