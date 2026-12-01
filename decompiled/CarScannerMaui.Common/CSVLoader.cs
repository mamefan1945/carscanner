using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Common;

public static class CSVLoader
{
	private static Dictionary<string, UnitsHelper.Units> StringUnitsDictionary = new Dictionary<string, UnitsHelper.Units>
	{
		{
			"mg/cyc",
			UnitsHelper.Units.mgpc
		},
		{
			"mg/hub",
			UnitsHelper.Units.mg_stroke
		},
		{
			"hPa",
			UnitsHelper.Units.hPa
		},
		{
			"В°C",
			UnitsHelper.Units.celicium
		},
		{
			"*C",
			UnitsHelper.Units.celicium
		},
		{
			"bar",
			UnitsHelper.Units.bar
		},
		{
			"V",
			UnitsHelper.Units.volts
		},
		{
			"volts",
			UnitsHelper.Units.volts
		},
		{
			"Volts",
			UnitsHelper.Units.volts
		},
		{
			"%",
			UnitsHelper.Units.percent
		},
		{
			"Nm",
			UnitsHelper.Units.Nm
		},
		{
			"mV",
			UnitsHelper.Units.mV
		},
		{
			"мкс",
			UnitsHelper.Units.microseconds
		},
		{
			"мбар",
			UnitsHelper.Units.mbar
		},
		{
			"s",
			UnitsHelper.Units.seconds
		},
		{
			"W",
			UnitsHelper.Units.W
		},
		{
			"Ом",
			UnitsHelper.Units.Ohm
		},
		{
			"km",
			UnitsHelper.Units.km
		},
		{
			"",
			UnitsHelper.Units.None
		},
		{
			"град С",
			UnitsHelper.Units.celicium
		},
		{
			"мм",
			UnitsHelper.Units.mm
		},
		{
			"мин",
			UnitsHelper.Units.minutes
		},
		{
			"*V",
			UnitsHelper.Units.grads
		},
		{
			"км/час",
			UnitsHelper.Units.kmh
		},
		{
			"л.",
			UnitsHelper.Units.liters
		},
		{
			"об/мин",
			UnitsHelper.Units.rpm
		},
		{
			"час",
			UnitsHelper.Units.h
		},
		{
			"м3/ч",
			UnitsHelper.Units.m3_hour
		},
		{
			"mg/cp",
			UnitsHelper.Units.mgpc
		},
		{
			"грамм",
			UnitsHelper.Units.gramms
		},
		{
			"g/s",
			UnitsHelper.Units.grams_sec
		},
		{
			"d*",
			UnitsHelper.Units.grads
		},
		{
			"*/с",
			UnitsHelper.Units.grads
		},
		{
			"м/с?",
			UnitsHelper.Units.m_sec2
		},
		{
			"ДЕНЬ",
			UnitsHelper.Units.days
		},
		{
			"Литр",
			UnitsHelper.Units.liters
		},
		{
			"°C",
			UnitsHelper.Units.celicium
		},
		{
			"°Crk",
			UnitsHelper.Units.grads
		},
		{
			"kg/h",
			UnitsHelper.Units.kg_h
		},
		{
			"mbar",
			UnitsHelper.Units.mbar
		},
		{
			"µs",
			UnitsHelper.Units.microseconds
		},
		{
			"A",
			UnitsHelper.Units.A
		},
		{
			"kWh",
			UnitsHelper.Units.kWh
		},
		{
			"KWh",
			UnitsHelper.Units.kWh
		},
		{
			"Wh",
			UnitsHelper.Units.Wh
		},
		{
			"C",
			UnitsHelper.Units.celicium
		},
		{
			"N-m",
			UnitsHelper.Units.Nm
		},
		{
			"?",
			UnitsHelper.Units.None
		},
		{
			"Volt",
			UnitsHelper.Units.volts
		},
		{
			"deg C",
			UnitsHelper.Units.celicium
		},
		{
			"Watt",
			UnitsHelper.Units.W
		},
		{
			"Mohm",
			UnitsHelper.Units.MOhm
		},
		{
			"F",
			UnitsHelper.Units.fahrengheit
		},
		{
			"g/L",
			UnitsHelper.Units.g_L
		},
		{
			"Mg/Strk",
			UnitsHelper.Units.mg_stroke
		},
		{
			"mm^3",
			UnitsHelper.Units.mm3
		},
		{
			"Deg",
			UnitsHelper.Units.grads
		},
		{
			"degree",
			UnitsHelper.Units.grads
		},
		{
			"volt",
			UnitsHelper.Units.volts
		},
		{
			"m/s2",
			UnitsHelper.Units.m_sec2
		},
		{
			"°F",
			UnitsHelper.Units.fahrengheit
		},
		{
			"°",
			UnitsHelper.Units.grads
		},
		{
			"litre",
			UnitsHelper.Units.liters
		},
		{
			"m3/h",
			UnitsHelper.Units.m3_hour
		},
		{
			"revs",
			UnitsHelper.Units.revs
		},
		{
			"d°",
			UnitsHelper.Units.grads
		},
		{
			"°/s",
			UnitsHelper.Units.grads_sec
		},
		{
			"degrees",
			UnitsHelper.Units.grads
		},
		{
			"degrees/s",
			UnitsHelper.Units.grads_sec
		},
		{
			"gm/sec",
			UnitsHelper.Units.grams_sec
		},
		{
			"grads",
			UnitsHelper.Units.grads
		}
	};

	public static IEnumerable<CustomPID> LoadFromCSV(string filename)
	{
		try
		{
			string text = "";
			using (StreamReader streamReader = new StreamReader(filename))
			{
				text = streamReader.ReadToEnd();
			}
			string[] source = text.Split(new char[2] { '\r', '\n' });
			source = source.Where((string value) => !string.IsNullOrEmpty(value)).ToArray();
			List<CustomPID> list = new List<CustomPID>(source.Length - 1);
			for (int num = 1; num < source.Length; num++)
			{
				try
				{
					CustomPID item = CSVLineToPID(source[num]);
					list.Add(item);
				}
				catch (Exception)
				{
				}
			}
			return list;
		}
		catch (Exception)
		{
			return new List<CustomPID>();
		}
	}

	public static IEnumerable<CustomPID> LoadFromCSV(Stream stream)
	{
		try
		{
			string text = "";
			using (StreamReader streamReader = new StreamReader(stream))
			{
				text = streamReader.ReadToEnd();
			}
			string[] source = text.Split(new char[2] { '\r', '\n' });
			source = source.Where((string value) => !string.IsNullOrEmpty(value)).ToArray();
			List<CustomPID> list = new List<CustomPID>(source.Length - 1);
			for (int num = 1; num < source.Length; num++)
			{
				try
				{
					CustomPID item = CSVLineToPID(source[num]);
					list.Add(item);
				}
				catch (Exception)
				{
				}
			}
			return list;
		}
		catch (Exception)
		{
			return new List<CustomPID>();
		}
	}

	public static CustomPID CSVLineToPID(string line, char override_separator = '\0')
	{
		int num = 0;
		int num2 = line.Count((char c3) => c3 == ',');
		num = line.Count((char c3) => c3 == ';');
		char c2 = ((num2 > num) ? ',' : ';');
		if (override_separator != '\0')
		{
			c2 = override_separator;
		}
		string[] array = line.Split(new char[1] { c2 });
		for (int num3 = 0; num3 < array.Length; num3++)
		{
			if (array[num3].StartsWith("\"") && array[num3].EndsWith("\""))
			{
				array[num3] = array[num3].Substring(1);
				array[num3] = array[num3].Substring(0, array[num3].Length - 1);
			}
		}
		string name = array[0];
		string shortName = array[1];
		string text = array[2].Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		text = text.ToUpperInvariant();
		string text2 = array[3].Trim().Replace(" ", "").Replace("IF", "if");
		if (!text2.Contains("GetBit"))
		{
			text2 = FormulaFix(text2);
		}
		array[4] = array[4].Replace(".", Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator).Replace(",", Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator);
		array[5] = array[5].Replace(".", Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator).Replace(",", Thread.CurrentThread.CurrentUICulture.NumberFormat.NumberDecimalSeparator);
		double num4 = 0.0;
		try
		{
			num4 = double.Parse(array[4].Trim());
		}
		catch
		{
			num4 = 0.0;
		}
		double num5 = 100.0;
		try
		{
			num5 = double.Parse(array[5].Trim());
		}
		catch
		{
			num5 = 100.0;
		}
		UnitsHelper.Units units = StringToUnits(array[6]);
		string header = "";
		if (array.Length >= 8)
		{
			header = array[7].ToUpperInvariant().Trim();
		}
		string beforeCommand = "";
		try
		{
			beforeCommand = array[8];
		}
		catch
		{
		}
		string afterCommand = "";
		try
		{
			afterCommand = array[9];
		}
		catch
		{
		}
		return new CustomPID(name, shortName, text, header, text2, units, num4, num5, beforeCommand, afterCommand, IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false);
	}

	public static UnitsHelper.Units StringToUnits(string input)
	{
		string l_input = input.ToLowerInvariant();
		KeyValuePair<string, UnitsHelper.Units> keyValuePair = StringUnitsDictionary.FirstOrDefault((KeyValuePair<string, UnitsHelper.Units> keyValuePair2) => keyValuePair2.Key.ToLowerInvariant() == l_input);
		if (!string.IsNullOrEmpty(keyValuePair.Key))
		{
			return keyValuePair.Value;
		}
		return TryGetUnitsFromText(input);
	}

	public static UnitsHelper.Units TryGetUnitsFromText(string s)
	{
		if (s == null)
		{
			return UnitsHelper.Units.None;
		}
		s = s.ToLowerInvariant().Trim();
		if (string.IsNullOrEmpty(s))
		{
			return UnitsHelper.Units.None;
		}
		int num = UnitsHelper.UnitsCaptionCollection.FindIndex((string text) => text.ToLowerInvariant().Trim() == s);
		if (num < 0)
		{
			num = UnitsHelper.UnitsCaptionCollection.FindIndex((string text) => text.ToLowerInvariant().Trim() == s);
		}
		if (num >= 0)
		{
			return (UnitsHelper.Units)num;
		}
		Console.WriteLine("UNITS NOT FOUND: " + s);
		return UnitsHelper.Units.None;
	}

	private static string FormulaFix(string s)
	{
		s = FormulaFix_ReplaceTorqueGetBit(s);
		s = FormulaFix_ReplaceSigned(s);
		s = FormulaFix_ReplaceBitOperations(s);
		s = s.Replace(':', ',');
		return s;
	}

	public static string FormulaFix_ReplaceBitOperations(string s)
	{
		s = s.Replace("&", "@&");
		s = s.Replace("<", "@<<");
		s = s.Replace(">", "@>>");
		s = s.Replace("^", "@^");
		return s;
	}

	private static string FormulaFix_ReplaceSigned(string s)
	{
		return s.Replace("signed", "SIGNED");
	}

	private static string FormulaFix_ReplaceTorqueGetBit(string s)
	{
		int num = s.IndexOf('{');
		if (num < 0)
		{
			return s;
		}
		int num2 = s.IndexOf(':', num);
		if (num2 < 0)
		{
			return s;
		}
		int num3 = s.IndexOf('}', num2);
		if (num3 < 0)
		{
			return s;
		}
		if (num >= 0 && num2 >= 0 && num3 >= 0)
		{
			string text = s.Substring(num + 1, num2 - (num + 1));
			string text2 = s.Substring(num2 + 1, num3 - 1 - num2);
			string text3 = "GetBit(" + text + "," + text2 + ")";
			if (num > 0)
			{
				text3 = s.Substring(0, num) + text3;
			}
			if (num3 < s.Length - 1)
			{
				text3 += s.Substring(num3 + 1);
			}
			s = FormulaFix_ReplaceTorqueGetBit(text3);
			return s;
		}
		return s;
	}

	public static string FixAndFunc(string input)
	{
		if (input.Contains("@"))
		{
			return input;
		}
		return input.Replace("&", "@&");
	}
}
