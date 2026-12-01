namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class ElectricalResistanceUnitConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.Ohm;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[4]
	{
		UnitsHelper.Units.Ohm,
		UnitsHelper.Units.kOhm,
		UnitsHelper.Units.mOhm,
		UnitsHelper.Units.MOhm
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.kOhm => value * 1000.0, 
			UnitsHelper.Units.MOhm => value * 1000000.0, 
			UnitsHelper.Units.mOhm => value / 1000.0, 
			_ => value, 
		};
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.kOhm => value / 1000.0, 
			UnitsHelper.Units.MOhm => value / 1000000.0, 
			UnitsHelper.Units.mOhm => value * 1000.0, 
			_ => value, 
		};
	}
}
