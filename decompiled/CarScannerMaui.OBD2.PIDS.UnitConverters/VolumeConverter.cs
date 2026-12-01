using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class VolumeConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.liters;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[3]
	{
		UnitsHelper.Units.liters,
		UnitsHelper.Units.gallons,
		UnitsHelper.Units.mm3
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		switch (units_from)
		{
		case UnitsHelper.Units.gallons:
			if (!SharedSettings.Current.UseUSGallon)
			{
				return value * 4.54609;
			}
			return value * 3.78541;
		case UnitsHelper.Units.mm3:
			return value * 1E-06;
		default:
			return value;
		}
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		switch (units_to)
		{
		case UnitsHelper.Units.gallons:
			if (!SharedSettings.Current.UseUSGallon)
			{
				return value / 4.54609;
			}
			return value / 3.78541;
		case UnitsHelper.Units.mm3:
			return value / 1E-06;
		default:
			return value;
		}
	}
}
