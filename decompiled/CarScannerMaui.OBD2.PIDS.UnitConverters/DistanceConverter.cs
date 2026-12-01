namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class DistanceConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.meters;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[7]
	{
		UnitsHelper.Units.meters,
		UnitsHelper.Units.km,
		UnitsHelper.Units.miles,
		UnitsHelper.Units.cm,
		UnitsHelper.Units.mm,
		UnitsHelper.Units.feet,
		UnitsHelper.Units.inch
	};

	protected override double ConvertToBaseUnit(double original_value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.km => original_value * 1000.0, 
			UnitsHelper.Units.miles => original_value * 1609.34, 
			UnitsHelper.Units.cm => original_value * 0.01, 
			UnitsHelper.Units.mm => original_value * 0.001, 
			UnitsHelper.Units.feet => original_value * 0.3048, 
			UnitsHelper.Units.inch => original_value * 0.0254, 
			_ => original_value, 
		};
	}

	protected override double ConvertFromBaseUnit(double baseValue, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.km => baseValue / 1000.0, 
			UnitsHelper.Units.miles => baseValue / 1609.34, 
			UnitsHelper.Units.cm => baseValue / 0.01, 
			UnitsHelper.Units.mm => baseValue / 0.001, 
			UnitsHelper.Units.feet => baseValue / 0.3048, 
			UnitsHelper.Units.inch => baseValue / 0.0254, 
			_ => baseValue, 
		};
	}
}
