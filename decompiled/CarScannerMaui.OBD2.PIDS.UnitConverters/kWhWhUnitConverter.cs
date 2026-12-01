namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class kWhWhUnitConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.Wh;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[2]
	{
		UnitsHelper.Units.Wh,
		UnitsHelper.Units.kWh
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.kWh => value * 1000.0, 
			_ => value, 
		};
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.kWh => value / 1000.0, 
			_ => value, 
		};
	}
}
