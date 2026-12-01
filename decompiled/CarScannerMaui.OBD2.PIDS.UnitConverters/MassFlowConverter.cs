namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class MassFlowConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.grams_sec;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[8]
	{
		UnitsHelper.Units.grams_sec,
		UnitsHelper.Units.kg_h,
		UnitsHelper.Units.kg_min,
		UnitsHelper.Units.grams_min,
		UnitsHelper.Units.lb_min,
		UnitsHelper.Units.lb_sec,
		UnitsHelper.Units.lb_h,
		UnitsHelper.Units.mg_hour
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		return units_from switch
		{
			UnitsHelper.Units.kg_h => value / 3.6, 
			UnitsHelper.Units.kg_min => value * 16.6667, 
			UnitsHelper.Units.grams_min => value / 60.0, 
			UnitsHelper.Units.grams_hour => value / 3600.0, 
			UnitsHelper.Units.lb_min => value * 7.55987, 
			UnitsHelper.Units.lb_sec => value * 453.592, 
			UnitsHelper.Units.lb_h => value * 0.125998, 
			UnitsHelper.Units.mg_hour => value / 3600000.0, 
			_ => value, 
		};
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		return units_to switch
		{
			UnitsHelper.Units.kg_h => value * 3.6, 
			UnitsHelper.Units.kg_min => value / 16.6667, 
			UnitsHelper.Units.grams_min => value * 60.0, 
			UnitsHelper.Units.lb_min => value / 7.55987, 
			UnitsHelper.Units.lb_sec => value / 453.592, 
			UnitsHelper.Units.lb_h => value / 0.125998, 
			UnitsHelper.Units.grams_hour => value * 3600.0, 
			UnitsHelper.Units.mg_hour => value * 3600000.0, 
			_ => value, 
		};
	}
}
