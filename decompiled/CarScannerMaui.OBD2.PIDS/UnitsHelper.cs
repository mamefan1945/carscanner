using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2.PIDS.UnitConverters;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS;

public static class UnitsHelper
{
	public enum Units
	{
		None,
		kmh,
		mph,
		km,
		miles,
		kPa,
		rpm,
		grads,
		grams_sec,
		kg_min,
		volts,
		Pa,
		Lh,
		Nm,
		percent,
		celicium,
		fahrengheit,
		seconds,
		minutes,
		mA,
		meters,
		feet,
		liters100km,
		MPG,
		liters,
		gallons,
		Ohm,
		kOhm,
		MOhm,
		MHz,
		Hz,
		Vms,
		Pa_sec,
		kg_h,
		g_cyl,
		g_stroke,
		mm,
		lbs,
		gramms,
		mV_sec,
		gpm,
		ppm,
		g,
		m_sec2,
		ms,
		hp,
		kW,
		psi,
		bar,
		mV,
		km_liter,
		microseconds,
		mbar,
		W,
		h,
		m3_hour,
		mgpc,
		days,
		money,
		A,
		kWh,
		Wh,
		Ah,
		Hours,
		μs,
		g_L,
		kPsi,
		mm3,
		mg_stroke,
		hPa,
		revs,
		grads_sec,
		mm3_stroke,
		kHz,
		MPa,
		cm,
		mg_rev,
		mg,
		mg_m3,
		mOhm,
		mg_cyl,
		grads_CS,
		months,
		lbf_ft,
		m_s,
		Kelvin,
		inch,
		atm,
		gph,
		grams_min,
		lb_min,
		lb_sec,
		lb_h,
		InHg,
		mmHg,
		km_kwh,
		kWh_100km,
		miles_per_kwh,
		kwH_100miles,
		MPGe,
		ATDC,
		BTDC,
		mg_hour,
		per_second,
		l_per_mm,
		per_minute,
		db,
		L_sec,
		L_min,
		mg_km,
		mg_sec,
		grams_hour
	}

	private static List<string> _UnitsCaptionCollection = null;

	private static List<string> _UnitsNamesCollection = null;

	internal static IUnitConverter[] Converters = new IUnitConverter[16]
	{
		new DistanceConverter(),
		new FuelConsumptionConverter(),
		new MassFlowConverter(),
		new PowerConverter(),
		new PressureConverter(),
		new SpeedConverter(),
		new TemperatureConverter(),
		new TimeConverter(),
		new TorqueConverter(),
		new VolumeConverter(),
		new VolumeFlowConverter(),
		new EnergyConsumptionConverter(),
		new kWhWhUnitConverter(),
		new ElectricalResistanceUnitConverter(),
		new VoltageConverter(),
		new CurrentConverter()
	};

	public static List<string> UnitsCaptionCollection
	{
		get
		{
			if (_UnitsCaptionCollection == null)
			{
				_UnitsCaptionCollection = (from Enum obj in Enum.GetValues(typeof(Units))
					select GetCaptionInvariant((Units)(object)obj)).ToList();
				_UnitsCaptionCollection[0] = "None";
			}
			return _UnitsCaptionCollection;
		}
	}

	public static List<string> UnitsNamesCollection
	{
		get
		{
			if (_UnitsNamesCollection == null)
			{
				_UnitsNamesCollection = (from Enum obj in Enum.GetValues(typeof(Units))
					select obj.ToString()).ToList();
			}
			return _UnitsNamesCollection;
		}
	}

	public static string GetCaptionInvariant(Units unit)
	{
		return unit switch
		{
			Units.g => "g", 
			Units.m_sec2 => "m/s²", 
			Units.kmh => "km/h", 
			Units.mph => "mph", 
			Units.grams_sec => "g/sec", 
			Units.grads => "°", 
			Units.percent => "%", 
			Units.None => "", 
			Units.celicium => "℃", 
			Units.fahrengheit => "℉", 
			Units.liters100km => "L/100km", 
			Units.MPG => "MPG", 
			Units.liters => "L", 
			Units.Lh => "L/h", 
			Units.gpm => "gpm", 
			Units.feet => "ft.", 
			Units.gallons => "gal.", 
			Units.gramms => "g.", 
			Units.g_cyl => "g/cylinder", 
			Units.g_stroke => "g/stroke", 
			Units.Hz => "Hz", 
			Units.kg_h => "kg/h", 
			Units.kOhm => "kOhm", 
			Units.lbs => "lbs", 
			Units.MHz => "MHz", 
			Units.minutes => "min", 
			Units.MOhm => "MOhm", 
			Units.mV_sec => "mV/sec.", 
			Units.Pa_sec => "Pa/sec.", 
			Units.Vms => "V/msec.", 
			Units.volts => "V", 
			Units.kg_min => "kg/min", 
			Units.seconds => "sec.", 
			Units.kW => "kW", 
			Units.hp => "hp", 
			Units.microseconds => "μs", 
			Units.km_liter => "km/L", 
			Units.mgpc => "mg/c", 
			Units.m3_hour => "m^3/h.", 
			Units.money => SharedSettings.Current.Currency, 
			Units.grads_sec => "°/s", 
			Units.mm3_stroke => "mm³/str.", 
			Units.mg_m3 => "mg/m³", 
			Units.m_s => "m/sec.", 
			Units.km_kwh => "km/kWh", 
			Units.kWh_100km => "kWh/100km", 
			Units.kwH_100miles => "kWh/100mi", 
			Units.miles_per_kwh => "mi/kWh", 
			Units.mg_hour => "mg/hour", 
			Units.per_second => "/sec.", 
			Units.per_minute => "/min.", 
			Units.l_per_mm => "l/mm", 
			Units.L_sec => "L/sec.", 
			Units.L_min => "L/min.", 
			_ => unit.ToString(), 
		};
	}

	public static string GetCaption(Units unit)
	{
		switch (unit)
		{
		case Units.g:
		case Units.m_sec2:
			if (SharedSettings.Current.AccelerationUseG)
			{
				return "g";
			}
			return "m/s²";
		case Units.kmh:
		case Units.mph:
			if (SharedSettings.Current.Use_km)
			{
				return "km/h";
			}
			return "mph";
		case Units.km:
			if (SharedSettings.Current.Use_km)
			{
				return "km";
			}
			return "miles";
		case Units.kPa:
			if (SharedSettings.Current.Pressure_use_kpa)
			{
				return "kPa";
			}
			return "psi";
		case Units.psi:
			if (SharedSettings.Current.Pressure_use_kpa)
			{
				return "kPa";
			}
			return "psi";
		case Units.bar:
			if (!SharedSettings.Current.Pressure_use_kpa)
			{
				return "psi";
			}
			return "bar";
		case Units.grams_sec:
			if (SharedSettings.Current.Flow_use_grams_sec)
			{
				return "g/sec";
			}
			return "kg/hour";
		case Units.kg_min:
			if (SharedSettings.Current.Flow_use_grams_sec)
			{
				return "g/sec";
			}
			return "kg/hour";
		case Units.kg_h:
			if (SharedSettings.Current.Flow_use_grams_sec)
			{
				return "g/sec";
			}
			return "kg/hour";
		case Units.grads:
			return "°";
		case Units.percent:
			return "%";
		case Units.None:
			return "";
		case Units.celicium:
			if (SharedSettings.Current.Use_celcium)
			{
				return "℃";
			}
			return "℉";
		case Units.fahrengheit:
			if (SharedSettings.Current.Use_celcium)
			{
				return "℃";
			}
			return "℉";
		case Units.meters:
			if (SharedSettings.Current.Use_km)
			{
				return "m";
			}
			return "feet";
		case Units.liters100km:
			return SharedSettings.Current.FuelConsumptionUnit switch
			{
				FuelConsumptionUnits.KmPerLiter => "km/L", 
				FuelConsumptionUnits.MilesPerGallon => "MPG", 
				_ => "L/100km", 
			};
		case Units.liters:
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return "L";
			}
			return "gallon";
		case Units.Lh:
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return "L/h";
			}
			return "gal./h";
		case Units.hp:
			if (SharedSettings.Current.UseHoursePower)
			{
				return "hp";
			}
			return "kW";
		case Units.feet:
			return "ft.";
		case Units.gallons:
			return "gal.";
		case Units.gramms:
			return "g.";
		case Units.g_cyl:
			return "g/cylinder";
		case Units.g_stroke:
			return "g/stroke";
		case Units.Hz:
			return "Hz";
		case Units.kOhm:
			return "kOhm";
		case Units.lbs:
			return "lbs";
		case Units.MHz:
			return "MHz";
		case Units.minutes:
			return "min";
		case Units.MOhm:
			return "MOhm";
		case Units.mV_sec:
			return "mV/sec.";
		case Units.Pa_sec:
			return "Pa/sec.";
		case Units.Vms:
			return "V/msec.";
		case Units.volts:
			return "V";
		case Units.seconds:
			return "sec.";
		case Units.microseconds:
			return "μs";
		case Units.kW:
			if (SharedSettings.Current.UseHoursePower)
			{
				return "hp";
			}
			return "kW";
		case Units.km_liter:
			return "km/L";
		case Units.money:
			return SharedSettings.Current.Currency;
		case Units.mm3:
			return "mm^3";
		case Units.mg_stroke:
			return "mg/str.";
		case Units.grads_sec:
			return "°/s";
		case Units.mm3_stroke:
			return "mm^3/str.";
		case Units.mg_m3:
			return "mg/m^3";
		case Units.Nm:
		case Units.lbf_ft:
			if (SharedSettings.Current.UseNmForTorque)
			{
				return "N⋅m";
			}
			return "lbf⋅ft";
		case Units.m_s:
			return "m/sec.";
		case Units.km_kwh:
			return "km/kWh";
		case Units.kWh_100km:
			if (SharedSettings.Current.Use_km)
			{
				return "kWh/100km";
			}
			return "mi/kWh";
		case Units.miles_per_kwh:
			if (SharedSettings.Current.Use_km)
			{
				return "kWh/100km";
			}
			return "mi/kWh";
		case Units.L_min:
			return "L/min.";
		default:
			return unit.ToString();
		}
	}

	public static double GetValue(double original_value, Units unit)
	{
		switch (unit)
		{
		case Units.g:
			if (SharedSettings.Current.AccelerationUseG)
			{
				return original_value;
			}
			return original_value * 9.80665;
		case Units.m_sec2:
			if (!SharedSettings.Current.AccelerationUseG)
			{
				return original_value;
			}
			return original_value / 9.80665;
		case Units.kmh:
			if (SharedSettings.Current.Use_km)
			{
				return original_value;
			}
			return original_value / 1.609344;
		case Units.mph:
			if (!SharedSettings.Current.Use_km)
			{
				return original_value;
			}
			return original_value * 1.609344;
		case Units.km:
			if (SharedSettings.Current.Use_km)
			{
				return original_value;
			}
			return original_value / 1.609344;
		case Units.meters:
			if (SharedSettings.Current.Use_km)
			{
				return original_value;
			}
			return original_value * 3.28084;
		case Units.kPa:
			if (SharedSettings.Current.Pressure_use_kpa)
			{
				return original_value;
			}
			return original_value * 0.145037738007;
		case Units.bar:
			if (SharedSettings.Current.Pressure_use_kpa)
			{
				return original_value;
			}
			return original_value * 14.5037738;
		case Units.grams_sec:
			if (SharedSettings.Current.Flow_use_grams_sec)
			{
				return original_value;
			}
			return original_value * 3.6;
		case Units.kg_min:
			if (SharedSettings.Current.Flow_use_grams_sec)
			{
				return original_value * 16.6666667;
			}
			return original_value * 60.0;
		case Units.kg_h:
			if (SharedSettings.Current.Flow_use_grams_sec)
			{
				return original_value * 0.277778;
			}
			return original_value;
		case Units.celicium:
			if (SharedSettings.Current.Use_celcium)
			{
				return original_value;
			}
			return original_value * 1.8 + 32.0;
		case Units.fahrengheit:
			if (SharedSettings.Current.Use_celcium)
			{
				return (original_value - 32.0) / 1.8;
			}
			return original_value;
		case Units.liters100km:
			switch (SharedSettings.Current.FuelConsumptionUnit)
			{
			case FuelConsumptionUnits.MilesPerGallon:
				if (double.IsNaN(original_value))
				{
					return double.NaN;
				}
				if (original_value <= 0.0)
				{
					return double.PositiveInfinity;
				}
				if (double.IsPositiveInfinity(original_value))
				{
					return 0.0;
				}
				if (!SharedSettings.Current.UseUSGallon)
				{
					return 282.481 / original_value;
				}
				return 235.215 / original_value;
			case FuelConsumptionUnits.KmPerLiter:
				if (double.IsNaN(original_value))
				{
					return double.NaN;
				}
				if (original_value <= 0.0)
				{
					return double.PositiveInfinity;
				}
				if (double.IsPositiveInfinity(original_value))
				{
					return 0.0;
				}
				return 100.0 / original_value;
			default:
				return original_value;
			}
		case Units.Lh:
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return original_value;
			}
			if (SharedSettings.Current.UseUSGallon)
			{
				return original_value * 0.26417205124156;
			}
			return original_value * 0.21996924829909;
		case Units.liters:
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return original_value;
			}
			if (SharedSettings.Current.UseUSGallon)
			{
				return original_value * 0.264172;
			}
			return original_value * 0.219969;
		case Units.kW:
			if (SharedSettings.Current.UseHoursePower)
			{
				return original_value / 0.73549875;
			}
			return original_value;
		case Units.hp:
			if (SharedSettings.Current.UseHoursePower)
			{
				return original_value;
			}
			return original_value * 0.73549875;
		case Units.psi:
			if (SharedSettings.Current.Pressure_use_kpa)
			{
				return original_value * 6.89476;
			}
			return original_value;
		case Units.Nm:
			if (SharedSettings.Current.UseNmForTorque)
			{
				return original_value;
			}
			return original_value * 0.73756214927727;
		case Units.lbf_ft:
			if (SharedSettings.Current.UseNmForTorque)
			{
				return original_value * 1.35582;
			}
			return original_value;
		case Units.kWh_100km:
			if (SharedSettings.Current.Use_km)
			{
				return original_value;
			}
			return Converters.FirstOrDefault((IUnitConverter unitConverter) => unitConverter is EnergyConsumptionConverter).Convert(original_value, Units.kWh_100km, Units.miles_per_kwh);
		case Units.miles_per_kwh:
			if (SharedSettings.Current.Use_km)
			{
				return Converters.FirstOrDefault((IUnitConverter unitConverter) => unitConverter is EnergyConsumptionConverter).Convert(original_value, Units.miles_per_kwh, Units.kWh_100km);
			}
			return original_value;
		default:
			return original_value;
		}
	}

	public static Units TryGetUnitsFromText(string s)
	{
		int num = UnitsCaptionCollection.FindIndex((string text) => text.ToLowerInvariant() == s.ToLowerInvariant());
		if (num < 0)
		{
			num = UnitsNamesCollection.FindIndex((string text) => text.ToLowerInvariant() == s.ToLowerInvariant());
		}
		if (num >= 0)
		{
			return (Units)num;
		}
		return Units.None;
	}

	public static Units[] GetPossibleConversionsForUnit(Units unit)
	{
		IUnitConverter converterForUnit = GetConverterForUnit(unit);
		if (converterForUnit == null)
		{
			return new Units[1] { unit };
		}
		return converterForUnit.GetUnits;
	}

	internal static IUnitConverter GetConverterForUnit(Units unit)
	{
		IUnitConverter[] converters = Converters;
		foreach (IUnitConverter unitConverter in converters)
		{
			if (unitConverter.CanConvert(unit))
			{
				return unitConverter;
			}
		}
		return null;
	}

	public static double Convert(double value, Units units_from, Units units_to)
	{
		IUnitConverter unitConverter = null;
		IUnitConverter[] converters = Converters;
		foreach (IUnitConverter unitConverter2 in converters)
		{
			if (unitConverter2.CanConvert(units_from) && unitConverter2.CanConvert(units_to))
			{
				unitConverter = unitConverter2;
				break;
			}
		}
		return unitConverter?.Convert(value, units_from, units_to) ?? value;
	}
}
