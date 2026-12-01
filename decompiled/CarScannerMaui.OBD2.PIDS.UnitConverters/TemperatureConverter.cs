namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class TemperatureConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.celicium;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[3]
	{
		UnitsHelper.Units.celicium,
		UnitsHelper.Units.fahrengheit,
		UnitsHelper.Units.Kelvin
	};

	protected override double ConvertToBaseUnit(double original_value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.fahrengheit => (original_value - 32.0) * 5.0 / 9.0, 
			UnitsHelper.Units.Kelvin => original_value - 273.15, 
			_ => original_value, 
		};
	}

	protected override double ConvertFromBaseUnit(double original_value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.fahrengheit => original_value * 9.0 / 5.0 + 32.0, 
			UnitsHelper.Units.Kelvin => original_value + 273.15, 
			_ => original_value, 
		};
	}
}
