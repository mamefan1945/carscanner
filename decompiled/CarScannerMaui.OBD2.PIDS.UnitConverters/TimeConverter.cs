namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class TimeConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.seconds;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[9]
	{
		UnitsHelper.Units.μs,
		UnitsHelper.Units.microseconds,
		UnitsHelper.Units.ms,
		UnitsHelper.Units.seconds,
		UnitsHelper.Units.minutes,
		UnitsHelper.Units.Hours,
		UnitsHelper.Units.days,
		UnitsHelper.Units.months,
		UnitsHelper.Units.h
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		switch (units_from)
		{
		case UnitsHelper.Units.μs:
			return value * 1E-09;
		case UnitsHelper.Units.microseconds:
			return value / 1000000.0;
		case UnitsHelper.Units.ms:
			return value * 0.001;
		case UnitsHelper.Units.minutes:
			return value * 60.0;
		case UnitsHelper.Units.h:
		case UnitsHelper.Units.Hours:
			return value * 3600.0;
		case UnitsHelper.Units.days:
			return value * 86400.0;
		case UnitsHelper.Units.months:
			return value * 2678400.0;
		default:
			return value;
		}
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		switch (units_to)
		{
		case UnitsHelper.Units.μs:
			return value / 1E-09;
		case UnitsHelper.Units.microseconds:
			return value * 1000000.0;
		case UnitsHelper.Units.ms:
			return value / 0.001;
		case UnitsHelper.Units.minutes:
			return value / 60.0;
		case UnitsHelper.Units.h:
		case UnitsHelper.Units.Hours:
			return value / 3600.0;
		case UnitsHelper.Units.days:
			return value / 86400.0;
		case UnitsHelper.Units.months:
			return value / 2678400.0;
		default:
			return value;
		}
	}
}
