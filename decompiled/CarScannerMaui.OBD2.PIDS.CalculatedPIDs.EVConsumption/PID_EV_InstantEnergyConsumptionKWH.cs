using System;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_InstantEnergyConsumptionKWH : CalculatedPIDV2
{
	private IPIDFloatValue BATT_POWER;

	private TimeSpan lastReadTime = TimeSpan.Zero;

	public PID_EV_InstantEnergyConsumptionKWH()
		: base("EV Instant Energy Consumption (kWh)", "EV_INST_CONSUMPTION_KWH", UnitsHelper.Units.kWh, -20.0, 20.0, Roles.EV_INSTANT_CONSUMPTION_KWH)
	{
		Id = 910;
		ShortName = Name;
	}

	public override void Initialize()
	{
		BATT_POWER = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_BatteryPower);
		requiredPIDs.Clear();
		if (BATT_POWER != null)
		{
			requiredPIDs.Add(BATT_POWER);
			DependencyPID = BATT_POWER;
		}
		lastReadTime = TimeSpan.Zero;
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid == null || pid != BATT_POWER)
		{
			result = double.NaN;
			return false;
		}
		if (lastReadTime == TimeSpan.Zero)
		{
			lastReadTime = pid.TimeStamp;
			result = 0.0;
			return false;
		}
		TimeSpan timeStamp = pid.TimeStamp;
		long num = timeStamp.Ticks - lastReadTime.Ticks;
		lastReadTime = timeStamp;
		if (num > 0)
		{
			double num2 = (double)num / 36000000000.0;
			double num3 = BATT_POWER.Value * num2;
			result = num3;
			return true;
		}
		result = double.NaN;
		return false;
	}

	public override void ResetValues()
	{
		lastReadTime = TimeSpan.Zero;
		base.ResetValues();
	}
}
