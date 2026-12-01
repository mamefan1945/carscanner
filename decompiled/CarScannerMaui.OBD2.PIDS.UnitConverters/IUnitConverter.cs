namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal interface IUnitConverter
{
	UnitsHelper.Units[] GetUnits { get; }

	bool CanConvert(UnitsHelper.Units unit);

	double Convert(double original_value, UnitsHelper.Units units_from, UnitsHelper.Units units_to);
}
