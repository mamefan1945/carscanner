using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal class VolumeFlowConverter : AbstractUnitConverter
{
	protected override UnitsHelper.Units BaseUnit => UnitsHelper.Units.Lh;

	public override UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[5]
	{
		UnitsHelper.Units.Lh,
		UnitsHelper.Units.gpm,
		UnitsHelper.Units.gph,
		UnitsHelper.Units.lb_min,
		UnitsHelper.Units.L_sec
	};

	protected override double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		switch (units_from)
		{
		case UnitsHelper.Units.gpm:
			if (SharedSettings.Current.UseUSGallon)
			{
				return value * 227.124707;
			}
			return value * 272.7654;
		case UnitsHelper.Units.gph:
			if (SharedSettings.Current.UseUSGallon)
			{
				return value * 3.785412;
			}
			return value * 4.54609;
		case UnitsHelper.Units.L_min:
			return value * 60.0;
		case UnitsHelper.Units.L_sec:
			return value * 3600.0;
		default:
			return value;
		}
	}

	protected override double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		switch (units_to)
		{
		case UnitsHelper.Units.gpm:
			if (SharedSettings.Current.UseUSGallon)
			{
				return value / 227.124707;
			}
			return value / 272.7654;
		case UnitsHelper.Units.gph:
			if (SharedSettings.Current.UseUSGallon)
			{
				return value / 3.785412;
			}
			return value / 4.54609;
		case UnitsHelper.Units.L_min:
			return value / 60.0;
		case UnitsHelper.Units.L_sec:
			return value / 3600.0;
		default:
			return value;
		}
	}
}
