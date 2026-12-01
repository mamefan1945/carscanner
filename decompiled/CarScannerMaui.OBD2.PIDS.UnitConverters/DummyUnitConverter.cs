namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class DummyUnitConverter : IUnitConverter
{
	public UnitsHelper.Units[] GetUnits { get; private set; } = new UnitsHelper.Units[0];

	public bool CanConvert(UnitsHelper.Units unit)
	{
		return false;
	}

	public double Convert(double original_value, UnitsHelper.Units units_from, UnitsHelper.Units units_to)
	{
		return original_value;
	}
}
