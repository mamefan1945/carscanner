using System;
using System.Collections.Generic;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ProxySettings;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui;

public static class StaticLists
{
	private static List<string> _ConnectionPickerItems;

	private static List<string> _Numbers0_300;

	private static List<string> _DoubleFormats;

	private static List<string> _DashboardItemTypesList;

	private static List<DescriptionPage> _DashboardPageTypes;

	private static List<string> _SoundsList;

	private static List<EnumOption<FuelTypes>> _FuelTypesList;

	private static List<EnumOption<FuelFlowCalculationSchemes>> _FuelFlowCalculationSchemesList;

	public static List<string> Numbers0_300
	{
		get
		{
			if (_Numbers0_300 == null)
			{
				List<string> list = new List<string>(301);
				for (int i = 0; i <= 300; i++)
				{
					list.Add(i.ToString());
				}
				_Numbers0_300 = list;
			}
			return _Numbers0_300;
		}
	}

	public static List<string> ConnectionPickerItems
	{
		get
		{
			if (OperatingSystem.IsAndroid())
			{
				return new List<string> { "Wi-Fi", "Bluetooth LE", "Bluetooth" };
			}
			if (OperatingSystem.IsIOS())
			{
				return new List<string> { "Wi-Fi", "Bluetooth LE (4.0)", "OBDLink MX+ MFI" };
			}
			throw new NotImplementedException("Platform Unknown=" + Device.RuntimePlatform);
		}
	}

	public static List<string> AndroidConnectionMethods => new List<string>
	{
		App.LocalizationManager["common_SelectAutomatically"],
		"1",
		"2",
		"3",
		"4"
	};

	public static List<string> DoubleFormats
	{
		get
		{
			if (_DoubleFormats == null)
			{
				_DoubleFormats = new List<string>(9);
				_DoubleFormats.Add("0");
				_DoubleFormats.Add("0.#");
				_DoubleFormats.Add("0.##");
				_DoubleFormats.Add("0.###");
				_DoubleFormats.Add("0.####");
				_DoubleFormats.Add("0.0");
				_DoubleFormats.Add("0.00");
				_DoubleFormats.Add("0.000");
				_DoubleFormats.Add("0.0000");
				_DoubleFormats.Add("00");
				_DoubleFormats.Add("00.#");
				_DoubleFormats.Add("00.##");
				_DoubleFormats.Add("00.###");
				_DoubleFormats.Add("00.0");
				_DoubleFormats.Add("00.00");
				_DoubleFormats.Add("00.000");
				_DoubleFormats.Add("000");
				_DoubleFormats.Add("000.#");
				_DoubleFormats.Add("000.##");
				_DoubleFormats.Add("000.###");
				_DoubleFormats.Add("000.0");
				_DoubleFormats.Add("000.00");
				_DoubleFormats.Add("000.000");
			}
			return _DoubleFormats;
		}
	}

	public static List<string> Protocols => new List<string>(48)
	{
		"0) " + App.LocalizationManager["common_Auto"],
		"1) SAE J1850 PWM (41.6 kbaud)",
		"2) SAE J1850 VPW (10.4 kbaud)",
		"3) ISO 9141-2 (5 baud init, 10.4 kbaud)",
		"4) ISO 14230-4 KWP (5 baud init, 10.4 kbaud)",
		"5) ISO 14230-4 KWP (fast baud init, 10.4 kbaud)",
		"6) ISO 15765-4 CAN (11 bit ID, 500 kbaud)",
		"7) ISO 15765-4 CAN (29 bit ID, 500 kbaud)",
		"8) ISO 15765-4 CAN (11 bit ID, 250 kbaud)",
		"9) ISO 15765-4 CAN (29 bit ID, 250 kbaud)",
		"10) SAE J1939 CAN (11 bit ID, 125 kbaud)",
		"11) Nissan Consult II (experimental support)",
		"12) ISO 14230-4 KWP (fast baud init, 9.6 kbaud)",
		"13) ISO 14230-4 KWP (fast baud init, 4.8 kbaud)",
		"14) ISO 14230-4 KWP (fast baud init 0x7A, 4.8 kbaud)",
		"15) ISO 14230-4 KWP (fast baud init 0x13, 4.8 kbaud)",
		"16) ISO 14230-4 KWP (fast baud init 0x33, 48 kbaud)",
		"17) ISO 14230-4 KWP (5 baud init, 9.6 kbaud)",
		"18) ISO 14230-4 KWP (5 baud init, 4.8 kbaud)",
		"19) ISO 14230-4 KWP (5 baud init 0x7A, 4.8 kbaud)",
		"20) ISO 14230-4 KWP (5 baud init 0x13, 4.8 kbaud)",
		"21) ISO 14230-4 KWP (5 baud init 0x33, 4.8 kbaud)",
		"22) ISO 9141-2 (5 baud init, 9.6 kbaud)",
		"23) ISO 9141-2 (5 baud init, 4.8 kbaud)",
		"24) ISO 9141-2 (5 baud init 0x7A, 4.8 kbaud)",
		"25) ISO 9141-2 (5 baud init 0x13, 4.8 kbaud)",
		"26) ISO 9141-2 (5 baud init 0x33, 4.8 kbaud)",
		"27) ISO 14230-4 KWP (fast baud init 0x13F1, 10.4 kbaud)",
		"28) ISO 14230-4 KWP (fast baud init 0x8013F0, 9.6 kbaud)",
		"29) ISO 14230-4 KWP (fast baud init 0x8213F0, 9.6 kbaud)",
		"30) ISO 14230-4 KWP (fast baud init 0x8013FC, 10.4 kbaud)",
		"31) ISO 14230-4 KWP (fast baud init 0x8013FC, 9.6 kbaud)",
		"32) ISO 14230-4 KWP (5 baud init 0x8013F1, 10.4 kbaud)",
		"33) ISO 14230-4 KWP (5 baud init 0x8013F0, 9.6 kbaud)",
		"34) ISO 14230-4 KWP (5 baud init 0x8213F0, 9.6 kbaud)",
		"35) ISO 14230-4 KWP (5 baud init 0x8013FC, 10.4 kbaud)",
		"36) ISO 14230-4 KWP (5 baud init 0x8013F1, 9.6 kbaud)",
		"37) ISO 14230-4 KWP (5 baud init 0x8113F1, 9.6 kbaud)",
		"38) ISO 14230-4 KWP (fast init 0x8110FC, 10.4 kbaud)",
		"39) ISO 14230-4 KWP (5 baud init 0x8013F1, 10.4 kbaud)",
		"40) ISO 14230-4 KWP (fast init 0x8113F1, 9.6 kbaud)",
		"41) ISO 14230-4 KWP (fast init 0x8213F1, 9.6 kbaud)",
		"42) ISO ISO 9141-2 (0x686AF1, 10.4 kbaud)",
		"43) Nissan Consult III (experimental)",
		"44) ISO 14230-4 KWP (fast baud init 0x8110F1, 10.4 kbaud)",
		"45) ISO 15765-4 CAN (11 bit ID, 500 kbaud, with flow control)"
	};

	public static List<string> AdaptiveTimingsList => new List<string>(3)
	{
		App.LocalizationManager["common_OFF"],
		App.LocalizationManager["common_Auto"] + " #1",
		App.LocalizationManager["common_Auto"] + " #2"
	};

	public static List<string> ATSTList
	{
		get
		{
			List<string> list = new List<string>
			{
				App.LocalizationManager["settingsEcuInit_ATST_OFF"],
				App.LocalizationManager["settingsEcuInit_ATST_0"],
				App.LocalizationManager["settingsEcuInit_ATST_8"],
				App.LocalizationManager["settingsEcuInit_ATST_16"],
				App.LocalizationManager["settingsEcuInit_ATST_32"],
				App.LocalizationManager["settingsEcuInit_ATST_48"],
				App.LocalizationManager["settingsEcuInit_ATST_64"],
				App.LocalizationManager["settingsEcuInit_ATST_96"]
			};
			string text = App.LocalizationManager["settingsEcuInit_ATST_96"];
			text = text.Replace("96", "FF");
			list.Add(text);
			return list;
		}
	}

	public static List<string> DTCModesList => new List<string> { "Auto", "CAN", "ISO", "KWP2000", "Nissan Consult II", "UDS" };

	public static List<string> DashboardItemTypesList
	{
		get
		{
			if (_DashboardItemTypesList == null)
			{
				_DashboardItemTypesList = new List<string>();
			}
			return _DashboardItemTypesList;
		}
	}

	public static List<DescriptionPage> DashboardPageTypes
	{
		get
		{
			if (_DashboardPageTypes == null)
			{
				_DashboardPageTypes = new List<DescriptionPage>();
				throw new NotImplementedException();
			}
			return _DashboardPageTypes;
		}
	}

	public static List<string> Units => UnitsHelper.UnitsCaptionCollection;

	public static List<string> BoostCalculationSchemesList => new List<string>(6)
	{
		Translate.GetString("Settings_Control_FuelScheme_Auto.Content"),
		Translate.GetString("Settings_Control_FuelScheme_MAP.Content"),
		Translate.GetString("Settings_Control_FuelScheme_MAF.Content"),
		Translate.GetString("Settings_Control_FuelScheme_AbsLOAD.Content")
	};

	public static List<string> SoundsList
	{
		get
		{
			if (_SoundsList == null)
			{
				_SoundsList = new List<string>
				{
					"airhorn", "beep1", "beep2", "beep3", "beep4", "beep5", "buzzer1", "fall", "lazer1", "plennica",
					"police1", "police2", "saw", "sirene1", "sirene2", "sirene3", "sirene4", "sirene5", "sirene6", "whistle"
				};
			}
			return _SoundsList;
		}
	}

	public static List<string> EngineVolumeList
	{
		get
		{
			List<string> list = new List<string>(100);
			for (int i = 0; i < 100; i++)
			{
				list.Add(((double)i / 10.0).ToString("0.0"));
			}
			return list;
		}
	}

	public static List<EnumOption<FuelTypes>> FuelTypesList
	{
		get
		{
			if (_FuelTypesList == null)
			{
				_FuelTypesList = new List<EnumOption<FuelTypes>>(9)
				{
					new EnumOption<FuelTypes>(FuelTypes.Gasoline, App.LocalizationManager["settingsFuel_Gasoline"]),
					new EnumOption<FuelTypes>(FuelTypes.Diesel, App.LocalizationManager["settingsFuel_Diesel"]),
					new EnumOption<FuelTypes>(FuelTypes.EvNoFuel, App.LocalizationManager["settingsFuel_EV"]),
					new EnumOption<FuelTypes>(FuelTypes.Ethanol, App.LocalizationManager["settingsFuel_Ethanol"]),
					new EnumOption<FuelTypes>(FuelTypes.Methanol, App.LocalizationManager["settingsFuel_Methanol"]),
					new EnumOption<FuelTypes>(FuelTypes.Propan, App.LocalizationManager["settingsFuel_Propan"]),
					new EnumOption<FuelTypes>(FuelTypes.Methan, App.LocalizationManager["settingsFuel_Methan"]),
					new EnumOption<FuelTypes>(FuelTypes.FlexFuelOBDII, App.LocalizationManager["settingsFuel_FlexFuelOBDII"]),
					new EnumOption<FuelTypes>(FuelTypes.Custom, App.LocalizationManager["settingsFuel_Custom"])
				};
			}
			return _FuelTypesList;
		}
	}

	public static List<EnumOption<FuelFlowCalculationSchemes>> FuelFlowCalculationSchemesList
	{
		get
		{
			if (_FuelFlowCalculationSchemesList == null)
			{
				_FuelFlowCalculationSchemesList = new List<EnumOption<FuelFlowCalculationSchemes>>(9)
				{
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.Auto, App.LocalizationManager["common_Auto"]),
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.MAF, App.LocalizationManager["settingsFuel_MAF"]),
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.LOAD_ABS, App.LocalizationManager["settingsFuel_LoadABS"]),
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.MAP, App.LocalizationManager["settingsFuel_MAP"]),
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.FuelRate, App.LocalizationManager["settingsFuel_FuelFlowPID"]),
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.Injector, App.LocalizationManager["settingsFuel_Injector"]),
					new EnumOption<FuelFlowCalculationSchemes>(FuelFlowCalculationSchemes.CycleConsumption, App.LocalizationManager["settingsFuel_Cycle_Consumption"])
				};
			}
			return _FuelFlowCalculationSchemesList;
		}
	}

	public static void RegisterDashboardItemType(string typename)
	{
		DashboardItemTypesList.Add(typename);
	}

	public static void RegisterDashboardType(DashboardPageModel dash)
	{
	}
}
