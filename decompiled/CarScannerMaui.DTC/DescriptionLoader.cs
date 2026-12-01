using System;
using System.Collections.Generic;
using System.Threading;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DTC;

public static class DescriptionLoader
{
	private static string dir = "dtcdb.";

	private static string[] _package_files = null;

	private static Dictionary<string, Dictionary<string, string>> CacheDictionary = new Dictionary<string, Dictionary<string, string>>();

	private static string[] package_files
	{
		get
		{
			if (_package_files == null)
			{
				_package_files = PackageFileReader.GetFilesInDirectory("dtcdb");
			}
			return _package_files;
		}
	}

	internal static List<BrandAndDescription> GetDescriptionsForCode(string code, string brand)
	{
		code = code.Replace("(", "").Replace(")", "").Replace(" ", "")
			.Replace("-", "");
		List<BrandAndDescription> list = new List<BrandAndDescription>(2);
		string localizedOrDefaultDescriptionFromFile = GetLocalizedOrDefaultDescriptionFromFile(code, "OBDII.db");
		if (!string.IsNullOrEmpty(localizedOrDefaultDescriptionFromFile))
		{
			list.Add(new BrandAndDescription("OBDII", localizedOrDefaultDescriptionFromFile));
		}
		switch (brand)
		{
		default:
			_ = brand == "Jetta";
			break;
		case "Audi":
		case "Volkswagen":
		case "Seat":
		case "Skoda":
		case "Bentley":
		case "Cupra":
			break;
		}
		string[] filesForBrand = GetFilesForBrand(brand);
		foreach (string text in filesForBrand)
		{
			if (text != null)
			{
				string localizedOrDefaultDescriptionFromFile2 = GetLocalizedOrDefaultDescriptionFromFile(code, text);
				if (!string.IsNullOrEmpty(localizedOrDefaultDescriptionFromFile2))
				{
					list.Add(new BrandAndDescription(brand, localizedOrDefaultDescriptionFromFile2));
				}
			}
		}
		return list;
	}

	private static string GetLocalizedOrDefaultDescriptionFromFile(string code, string file)
	{
		string text = null;
		try
		{
			string localizedFile = GetLocalizedFile(file);
			if (!string.IsNullOrEmpty(localizedFile))
			{
				text = GetDescriptionForCodeFromFile(code, localizedFile);
				if (string.IsNullOrEmpty(text))
				{
					text = GetDescriptionForCodeFromFile(code, file);
				}
			}
			else
			{
				text = GetDescriptionForCodeFromFile(code, file);
			}
		}
		catch (Exception)
		{
		}
		return text;
	}

	private static string GetLocalizedFile(string file)
	{
		string twoLetterISOLanguageName = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
		string text = file + "." + twoLetterISOLanguageName;
		if (package_files.Contains(text))
		{
			return text;
		}
		return null;
	}

	private static string[] GetFilesForBrand(string brand)
	{
		switch (brand)
		{
		case "Acura":
		case "Honda":
			return new string[1] { "Honda.db" };
		case "Alfa Romeo":
			return new string[1] { "AlfaRomeo.db" };
		case "Chery":
		case "Kaiyi":
		case "Omoda":
		case "Exeed":
		case "Jietu":
		case "Xcite":
		case "Jaecoo":
		case "Jetour":
		case "Soueast":
			return new string[1] { "chery_cvt25.db" };
		case "Aston Martin":
			return new string[0];
		case "BAW":
			return new string[0];
		case "BMW":
		case "Mini":
			return new string[1] { "BMW.db" };
		case "Brilliance":
			return new string[0];
		case "Bugatti":
			return new string[0];
		case "BYD":
			return new string[0];
		case "Changan":
			return new string[1] { "Changan.db" };
		case "Dodge":
		case "RAM":
		case "Jeep":
		case "Chrysler":
			return new string[1] { "Chrysler.db" };
		case "Citroen":
		case "Peugeot":
		case "DS":
			return new string[1] { "Peugeot_Citroen.db" };
		case "Daihatsu":
			return new string[0];
		case "Datsun":
			return new string[0];
		case "Daytona":
			return new string[0];
		case "DFM":
			return new string[0];
		case "Dongfeng":
			return new string[0];
		case "FAW":
			return new string[0];
		case "Lancia":
		case "Ferrari":
		case "Fiat":
			return new string[1] { "Fiat.db" };
		case "Ford":
			return new string[1] { "Ford.db" };
		case "Geely":
			return new string[0];
		case "ISUZU":
		case "Ravon":
		case "Buick":
		case "Daewoo":
		case "Saturn":
		case "Holden":
		case "Hummer":
		case "Pontiac":
		case "GMC":
		case "Opel":
		case "Vauxhall":
		case "Cadillac":
		case "Chevrolet":
		case "General Motors":
			return new string[1] { "GM.db" };
		case "Saab":
			return new string[1] { "Saab.db" };
		case "Hafei":
			return new string[0];
		case "Haima":
			return new string[0];
		case "Hover":
		case "Haval":
		case "Euler":
		case "Great Wall":
		case "Ora":
		case "WEY":
		case "Tank":
			return new string[5] { "havalh54wd.db", "havalh5bcm.db", "havalh5tod.db", "havalh5_4G63T.db", "havalh5gen2.db" };
		case "Hyundai":
		case "Genesis":
		case "Kia":
			return new string[1] { "Hyundai_Kia.db" };
		case "JAC":
			return new string[0];
		case "Lamborghini":
			return new string[1] { "Lambo.db" };
		case "Land Rover":
		case "Jaguar":
		case "Range Rover":
			return new string[0];
		case "Lifan":
			return new string[0];
		case "Lincoln":
			return new string[1] { "Lincoln.db" };
		case "Lotus":
			return new string[0];
		case "Mahindra":
			return new string[0];
		case "Mando":
			return new string[0];
		case "Maserati":
			return new string[0];
		case "Mazda":
			return new string[1] { "Mazda.db" };
		case "McLaren":
			return new string[0];
		case "Mercedes-Benz":
			return new string[1] { "Mercedes_Benz.db" };
		case "Mercury":
			return new string[1] { "Mercury.db" };
		case "MG":
			return new string[0];
		case "Mitsubishi":
			return new string[1] { "Mitsubishi.db" };
		case "Nissan":
		case "Infiniti":
			return new string[1] { "Nissan.db" };
		case "Oldsmobile":
			return new string[1] { "Oldsmobile.db" };
		case "Proton":
			return new string[1] { "Proton.db" };
		case "Plymouth":
			return new string[1] { "Plymouth.db" };
		case "Dacia":
		case "Renault":
		case "Samsung":
			return new string[1] { "Renault.db" };
		case "Rover":
			return new string[0];
		case "Scion":
			return new string[0];
		case "Smart":
			return new string[0];
		case "SsangYong":
			return new string[0];
		case "Subaru":
			return new string[1] { "Subaru.db" };
		case "Suzuki":
			return new string[0];
		case "Tata":
			return new string[0];
		case "Lexus":
		case "Toyota":
			return new string[1] { "TOYOTA.db" };
		case "Porsche":
			return new string[1] { "Porsche.db" };
		case "Skoda":
		case "Volkswagen":
		case "Bentley":
		case "Seat":
		case "Audi":
			return new string[1] { "VAG.db" };
		case "Volvo":
			return new string[1] { "Volvo.db" };
		case "Vortex":
			return new string[0];
		case "Zotye":
			return new string[0];
		case "ВАЗ":
		case "Lada":
		case "Лада":
			return new string[3] { "ВАЗ_Bosch_M7.9.7.db", "ВАЗ_Январь_5.db", "ladavestangpp.db" };
		case "ГАЗ":
			return new string[0];
		case "ЗАЗ":
		case "ZAZ":
			return new string[0];
		case "УАЗ":
			return new string[1] { "УАЗ_Bosch_ME17.9.71.db" };
		case "Тайга":
			return new string[1] { "Continental_Synerject_Easy_U.db" };
		case "Delphi":
			if (SharedSettings.Current.ProfileUpdateAlias == "1a509bc4fd184dcbaafadb74b90e66bf" || SharedSettings.Current.ProfileUpdateAlias == "d0c52754b1594cf3a0a807c8739b746c")
			{
				return new string[1] { "delphimt05.db" };
			}
			return new string[0];
		default:
			return new string[0];
		}
	}

	internal static void ResetCache()
	{
		CacheDictionary.Clear();
		ad.k();
	}

	internal static void PreloadDescriptionsForBrand(string brand)
	{
		LoadDescriptionsFromFile("OBDII.db");
		string localizedFile = GetLocalizedFile("OBDII.db");
		if (localizedFile != null)
		{
			LoadDescriptionsFromFile(localizedFile);
		}
		string[] filesForBrand = GetFilesForBrand(brand);
		foreach (string file in filesForBrand)
		{
			LoadDescriptionsFromFile(file);
			string localizedFile2 = GetLocalizedFile(file);
			if (localizedFile2 != null)
			{
				LoadDescriptionsFromFile(localizedFile2);
			}
		}
	}

	private static void LoadDescriptionsFromFile(string file)
	{
		try
		{
			Dictionary<string, string> dictionary = null;
			dictionary = PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingStream<Dictionary<string, string>>(dir + file, rootIsArray: false);
			if (file.Contains('.'))
			{
				file = file.Substring(0, file.IndexOf('.'));
			}
			if (CacheDictionary.ContainsKey(file))
			{
				Dictionary<string, string> dictionary2 = CacheDictionary[file];
				{
					foreach (string key in dictionary.Keys)
					{
						if (dictionary2.ContainsKey(key))
						{
							dictionary2[key] = dictionary2[key] + "\n" + dictionary[key];
						}
						else
						{
							dictionary2[key] = dictionary[key];
						}
					}
					return;
				}
			}
			CacheDictionary.Add(file, dictionary);
		}
		catch (Exception)
		{
		}
	}

	public static List<BrandAndDescription> GetDescriptionsForCode(string code)
	{
		List<BrandAndDescription> list = new List<BrandAndDescription>();
		string text = code.Replace("(", "").Replace(")", "").Replace(" ", "")
			.Replace("-", "");
		foreach (string key in CacheDictionary.Keys)
		{
			Dictionary<string, string> dictionary = CacheDictionary[key];
			try
			{
				string value = null;
				if (dictionary.TryGetValue(text, out value))
				{
					list.Add(new BrandAndDescription(key, value));
					continue;
				}
				if (text.Length > 5)
				{
					text = text.Substring(0, 5);
				}
				if (dictionary.TryGetValue(text, out value))
				{
					list.Add(new BrandAndDescription(key, value));
				}
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	private static string GetDescriptionForCodeFromFile(string code, string file)
	{
		Dictionary<string, string> value = null;
		if (!CacheDictionary.TryGetValue(file, out value))
		{
			value = PackageFileReader.BinaryDeserilzeFromEmbeddedFileUsingStream<Dictionary<string, string>>(dir + file, rootIsArray: false);
			CacheDictionary.Add(file, value);
		}
		string value2 = null;
		try
		{
			if (value.TryGetValue(code, out value2))
			{
				return value2;
			}
			if (!file.Contains("VAG"))
			{
				if (code.Length > 5)
				{
					code = code.Substring(0, 5);
				}
				if (value.TryGetValue(code, out value2))
				{
					return value2;
				}
			}
			return null;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
