namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class VoltageConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.volts;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[2]
	{
		UnitsHelper.Units.volts,
		UnitsHelper.Units.mV
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		if (units_from == UnitsHelper.Units.mV)
		{
			return value / 1000.0;
		}
		return value;
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		if (units_to == UnitsHelper.Units.mV)
		{
			return value * 1000.0;
		}
		return value;
	}
}
