using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class FuelConsumptionConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.liters100km;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[3]
	{
		UnitsHelper.Units.liters100km,
		UnitsHelper.Units.MPG,
		UnitsHelper.Units.km_liter
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		switch (units_from)
		{
		case UnitsHelper.Units.km_liter:
			if (value == 0.0)
			{
				return double.PositiveInfinity;
			}
			return 100.0 / value;
		case UnitsHelper.Units.MPG:
			if (value == 0.0)
			{
				return double.PositiveInfinity;
			}
			if (!SharedSettings.Current.UseUSGallon)
			{
				return 282.481 / value;
			}
			return 235.215 / value;
		default:
			return value;
		}
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		switch (units_to)
		{
		case UnitsHelper.Units.MPG:
			if (double.IsInfinity(value))
			{
				return 0.0;
			}
			if (!SharedSettings.Current.UseUSGallon)
			{
				return 282.481 * value;
			}
			return 235.215 * value;
		case UnitsHelper.Units.km_liter:
			if (double.IsInfinity(value))
			{
				return 0.0;
			}
			return 100.0 * value;
		default:
			return value;
		}
	}
}
