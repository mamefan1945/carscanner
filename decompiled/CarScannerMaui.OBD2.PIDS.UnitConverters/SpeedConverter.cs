namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class SpeedConverter : AbstractUnitConverter
{
	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[3]
	{
		UnitsHelper.Units.kmh,
		UnitsHelper.Units.mph,
		UnitsHelper.Units.m_s
	};

	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.kmh;

	protected override double ConvertToBaseUnit(double original_value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.mph => original_value * 1.60934, 
			UnitsHelper.Units.m_s => original_value * 3.6, 
			_ => original_value, 
		};
	}

	protected override double ConvertFromBaseUnit(double original_value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.mph => original_value / 1.60934, 
			UnitsHelper.Units.m_s => original_value / 3.6, 
			_ => original_value, 
		};
	}
}
