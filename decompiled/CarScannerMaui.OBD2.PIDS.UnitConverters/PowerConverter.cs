namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class PowerConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.W;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[3]
	{
		UnitsHelper.Units.W,
		UnitsHelper.Units.kW,
		UnitsHelper.Units.hp
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.hp => value * 745.7, 
			UnitsHelper.Units.kW => value * 1000.0, 
			_ => value, 
		};
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.kW => value / 1000.0, 
			UnitsHelper.Units.hp => value / 745.7, 
			_ => value, 
		};
	}
}
