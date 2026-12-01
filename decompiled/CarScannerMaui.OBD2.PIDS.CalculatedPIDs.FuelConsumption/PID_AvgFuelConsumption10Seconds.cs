using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_AvgFuelConsumption10Seconds : CalculatedPIDV2
{
	private PID_AVGFuelConsumption avgConsumption;

	private DoubleValueTimeLimitedList valueContainer = new DoubleValueTimeLimitedList(TimeSpan.FromSeconds(10L));

	public PID_AvgFuelConsumption10Seconds(PID_AVGFuelConsumption avgConsumption)
		: base(PID.GetResourceString("PID_AvgFuelConsumption") + " 10 sec", "AVG_FUEL_CONSUMPTION_10SEC", UnitsHelper.Units.liters100km)
	{
		this.avgConsumption = avgConsumption;
		Maximum = 50.0;
		Minimum = 0.0;
		Command = "AVG_FUEL_CONSUMPTION_10SEC";
		ShortName = Translate.GetString("PID_AvgFuelConsumption_Short") + " 10 sec";
		Id = 804;
	}

	public override void Initialize()
	{
		ResetValues();
		requiredPIDs.Add(avgConsumption);
		DependencyPID = avgConsumption;
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		valueContainer.AddLast(new DoubleValueItem(pid.Value, pid.TimeStamp));
		result = valueContainer.GetAverage();
		return true;
	}
}
