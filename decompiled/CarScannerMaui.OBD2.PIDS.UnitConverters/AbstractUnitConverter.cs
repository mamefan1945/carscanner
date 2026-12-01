using System;

namespace CarScannerMaui.OBD2.PIDS.UnitConverters;

internal abstract class AbstractUnitConverter : IUnitConverter
{
	public virtual UnitsHelper.Units[] GetUnits { get; protected set; } = new UnitsHelper.Units[0];

	protected virtual UnitsHelper.Units BaseUnit => UnitsHelper.Units.None;

	public bool CanConvert(UnitsHelper.Units unit)
	{
		UnitsHelper.Units[] getUnits = GetUnits;
		for (int i = 0; i < getUnits.Length; i++)
		{
			if (getUnits[i] == unit)
			{
				return true;
			}
		}
		return false;
	}

	public virtual double Convert(double original_value, UnitsHelper.Units units_from, UnitsHelper.Units units_to)
	{
		if (units_to == units_from)
		{
			return original_value;
		}
		if (!CanConvert(units_from) || !CanConvert(units_to))
		{
			return original_value;
		}
		double num = original_value;
		if (units_from != BaseUnit)
		{
			num = ConvertToBaseUnit(original_value, units_from);
		}
		if (units_to == BaseUnit)
		{
			return num;
		}
		return ConvertFromBaseUnit(num, units_to);
	}

	protected virtual double ConvertToBaseUnit(double value, UnitsHelper.Units units_from)
	{
		throw new NotImplementedException();
	}

	protected virtual double ConvertFromBaseUnit(double value, UnitsHelper.Units units_to)
	{
		throw new NotImplementedException();
	}
}
