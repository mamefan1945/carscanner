using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ProfilesV2;

internal static class ProfileAdviser
{
	public static string CheckForBetterProfileAvailable()
	{
		string result = null;
		string selectedBrand = SharedSettings.Current.SelectedBrand;
		if (selectedBrand == "Toyota" || selectedBrand == "Lexus")
		{
			result = GetBetterProfileForToyota();
		}
		return result;
	}

	private static string GetBetterProfileForToyota()
	{
		if (SharedSettings.Current.SelectedProfileV2Name == "OBD-II / EOBD")
		{
			if (App.OBDReader.CurrentELMFormat == ELMFormat.CAN11bit)
			{
				if (App.OBDReader.CarInfoModel.IsVINAvailable)
				{
					int yearFromVin = GetYearFromVin(App.OBDReader.CarInfoModel.VIN);
					if (yearFromVin >= 2006)
					{
						if (yearFromVin >= 2016)
						{
							return "96260a504ebb4c6781eedee86dba6f09";
						}
						if (yearFromVin < 2009)
						{
							return "7bc899de79a34bf98596ea8e6c6f27b4";
						}
						return "726eab54fe6f4247a5b0c88d7f9e8174";
					}
				}
			}
			else if (App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
			{
				return "cd56b7a6cb8f42d4b52b76c65cf8dddb";
			}
		}
		return null;
	}

	public static int GetYearFromVin(string vin)
	{
		if (vin == null)
		{
			return 0;
		}
		if (vin.Length < 17)
		{
			return 0;
		}
		_ = DateTimeNowHelper.NowSafe.Year;
		return vin[9] switch
		{
			'8' => 2008, 
			'9' => 2009, 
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
			_ => 0, 
		};
	}
}
