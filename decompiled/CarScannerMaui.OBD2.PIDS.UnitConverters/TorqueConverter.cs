namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class TorqueConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.Nm;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[2]
	{
		UnitsHelper.Units.Nm,
		UnitsHelper.Units.lbf_ft
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		if (units_from == UnitsHelper.Units.lbf_ft)
		{
			return value * 1.355818;
		}
		return value;
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		if (units_to == UnitsHelper.Units.lbf_ft)
		{
			return value / 1.355818;
		}
		return value;
	}
}
