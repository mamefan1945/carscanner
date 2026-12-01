using CarScannerMaui.Common;

namespace CarScannerMaui.DTC.VagDTC;

internal static class VINDecoder
{
	private static int GetYearFromChar2010_2039(char c10)
	{
		return c10 switch
		{
			'A' => 2010, 
			'B' => 2011, 
			'C' => 2012, 
			'D' => 2013, 
			'E' => 2014, 
			'F' => 2015, 
			'G' => 2016, 
			'H' => 2017, 
			'J' => 2018, 
			'K' => 2019, 
			'L' => 2020, 
			'M' => 2021, 
			'N' => 2022, 
			'P' => 2023, 
			'R' => 2024, 
			'S' => 2025, 
			'T' => 2026, 
			'V' => 2027, 
			'W' => 2028, 
			'X' => 2029, 
			'Y' => 2030, 
			'1' => 2031, 
			'2' => 2032, 
			'3' => 2033, 
			'4' => 2034, 
			'5' => 2035, 
			'6' => 2036, 
			'7' => 2037, 
			'8' => 2038, 
			'9' => 2039, 
			_ => 0, 
		};
	}

	private static int GetYearFromChar1980_2009(char c10)
	{
		return c10 switch
		{
			'A' => 1980, 
			'B' => 1981, 
			'C' => 1982, 
			'D' => 1983, 
			'E' => 1984, 
			'F' => 1985, 
			'G' => 1986, 
			'H' => 1987, 
			'J' => 1988, 
			'K' => 1989, 
			'L' => 1990, 
			'M' => 1991, 
			'N' => 1992, 
			'P' => 1993, 
			'R' => 1994, 
			'S' => 1995, 
			'T' => 1996, 
			'V' => 1997, 
			'W' => 1998, 
			'X' => 1999, 
			'Y' => 2000, 
			'1' => 2001, 
			'2' => 2002, 
			'3' => 2003, 
			'4' => 2004, 
			'5' => 2005, 
			'6' => 2006, 
			'7' => 2007, 
			'8' => 2008, 
			'9' => 2009, 
			_ => 0, 
		};
	}

	public static int GetYearFromVin(string vin, bool? usesCAN = null)
	{
		if (vin == null)
		{
			return 0;
		}
		if (vin.Length < 10)
		{
			return 0;
		}
		char c = vin[6];
		char c2 = vin[9];
		int year = DateTimeNowHelper.NowSafe.Year;
		if (char.IsDigit(c))
		{
			int yearFromChar1980_ = GetYearFromChar1980_2009(c2);
			if (usesCAN.HasValue && usesCAN.Value && yearFromChar1980_ < 1991)
			{
				return GetYearFromChar2010_2039(c2);
			}
			if (yearFromChar1980_ < 1996)
			{
				return GetYearFromChar2010_2039(c2);
			}
			return yearFromChar1980_;
		}
		if (char.IsLetter(c))
		{
			int yearFromChar2010_ = GetYearFromChar2010_2039(c2);
			if (yearFromChar2010_ > year)
			{
				return GetYearFromChar1980_2009(c2);
			}
			return yearFromChar2010_;
		}
		return 0;
	}

	public static string GetVagModelCodeFromVIN(string vin)
	{
		if (string.IsNullOrEmpty(vin))
		{
			return "";
		}
		if (vin.Length < 8)
		{
			return "";
		}
		return vin.Substring(6, 2);
	}
}
