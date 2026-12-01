using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

public class PID_PowerFromFuelConsumption : CalculatedPIDV2
{
	private PID_InstantFuelRate CALC_FUEL_RATE;

	public PID_PowerFromFuelConsumption(PID_InstantFuelRate CALC_FUEL_RATE)
		: base(PID.GetResourceString("PID_POWER_FROM_FUEL_CONSUMPTION"), "POWER_FROM_FUEL", UnitsHelper.Units.kW)
	{
		ShortName = PID.GetResourceString("PID_POWER_FROM_FUEL_CONSUMPTION_SHORT");
		Minimum = 0.0;
		Maximum = 300.0;
		Command = "POWER_FROM_FUEL";
		this.CALC_FUEL_RATE = CALC_FUEL_RATE;
		Id = 238;
	}

	public override void Initialize()
	{
		requiredPIDs.Clear();
		DependencyPID = CALC_FUEL_RATE;
		ResetValues();
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		double value = CALC_FUEL_RATE.Value;
		double num = ((SharedSettings.Current.FuelType == FuelTypes.Gasoline) ? 0.73 : 0.832);
		double num2 = value * num * 1000.0 / 60.0 / 60.0;
		double num3 = ((SharedSettings.Current.FuelType == FuelTypes.Gasoline) ? 43.0 : 42.7);
		double num4 = 0.33;
		result = num2 * num4 * num3;
		return true;
	}
}
