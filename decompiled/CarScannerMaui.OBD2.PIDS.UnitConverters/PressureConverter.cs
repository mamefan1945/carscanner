namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class PressureConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.Pa;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[7]
	{
		UnitsHelper.Units.Pa,
		UnitsHelper.Units.kPa,
		UnitsHelper.Units.MPa,
		UnitsHelper.Units.hPa,
		UnitsHelper.Units.psi,
		UnitsHelper.Units.bar,
		UnitsHelper.Units.mbar
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		switch (units_from)
		{
		case UnitsHelper.Units.kPa:
			return value * 1000.0;
		case UnitsHelper.Units.MPa:
			return value * 1000000.0;
		case UnitsHelper.Units.mbar:
		case UnitsHelper.Units.hPa:
			return value * 100.0;
		case UnitsHelper.Units.psi:
			return value / 0.000145038;
		case UnitsHelper.Units.bar:
			return value * 100000.0;
		case UnitsHelper.Units.atm:
			return value * 101325.0;
		case UnitsHelper.Units.InHg:
			return value * 3386.39;
		case UnitsHelper.Units.mmHg:
			return value * 133.322;
		default:
			return value;
		}
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		switch (units_to)
		{
		case UnitsHelper.Units.kPa:
			return value / 1000.0;
		case UnitsHelper.Units.MPa:
			return value / 1000000.0;
		case UnitsHelper.Units.mbar:
		case UnitsHelper.Units.hPa:
			return value / 100.0;
		case UnitsHelper.Units.psi:
			return value * 0.000145038;
		case UnitsHelper.Units.bar:
			return value / 100000.0;
		case UnitsHelper.Units.atm:
			return value / 101325.0;
		case UnitsHelper.Units.InHg:
			return value / 3386.39;
		case UnitsHelper.Units.mmHg:
			return value / 133.322;
		default:
			return value;
		}
	}
}
