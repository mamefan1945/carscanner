namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class EnergyConsumptionConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.km_kwh;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[5]
	{
		UnitsHelper.Units.km_kwh,
		UnitsHelper.Units.kWh_100km,
		UnitsHelper.Units.miles_per_kwh,
		UnitsHelper.Units.kwH_100miles,
		UnitsHelper.Units.MPGe
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.miles_per_kwh => 1.609344 * value, 
			UnitsHelper.Units.MPGe => 0.047748 * value, 
			UnitsHelper.Units.kWh_100km => 100.0 / value, 
			UnitsHelper.Units.kwH_100miles => 160.9344 / value, 
			_ => value, 
		};
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.miles_per_kwh => 0.621371 * value, 
			UnitsHelper.Units.MPGe => 20.943316 * value, 
			UnitsHelper.Units.kWh_100km => 100.0 / value, 
			UnitsHelper.Units.kwH_100miles => 160.9344 / value, 
			_ => value, 
		};
	}
}
