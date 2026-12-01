using System;
using System.Collections.Generic;
using CarScannerMaui.Common;

namespace CarScannerMaui.Bluetooth2;

public static class WrongDeviceChecker
{
	public static string[] valid_names = new string[56]
	{
		"OBD", "obd", "obd2", "OBDI", "OBDII", "V-LINK", "obd-2", "Micro Mechanic", "Viecar", "KONNWEI",
		"Scan Tool Pro", "Android-Vlink", "TOPONE", "OBDII", "OBD II", "CHX", "VEEPEAK", "ANCEL", "Steren SCAN-010", "Vgate",
		"CBT.", "Carly Adapter", "ROADGID", "Carista", "KONNWEI OBDII", "NX3014", "OBDclick", "CarScanX", "CBT", "OBD2ECU",
		"OBDII", "OBDLink", "obd-ii", "Multilaser OBD", "OBDBOUTIK OBDII", "KONNWEIOBD", "Tacklife-OBD2-BT", "OBD-AUS", "CAN OBDII", "FIXD",
		"Elm327", "OBDII iOS", "NY-OM327 OBDII", "iCarsoft", "UniCarScan", "\u0002-LINK", "TECAR", "NexzScan", "Rokodil", "Scan Tool Pro",
		"Vlink", "BDII", "ANCEL", "CBT.", "CAR2LS ScanX", "ScanWill X2"
	};

	public static string[] BAD_ELM327_NAMES = new string[3] { "Scan Tool Pro", "Micro Mechanic", "THINMI.COM" };

	public static bool IsWrongDevice(string name)
	{
		if (name == null)
		{
			return false;
		}
		string[] array = valid_names;
		foreach (string value in array)
		{
			if (name.IndexOf(value, 0, StringComparison.InvariantCultureIgnoreCase) >= 0)
			{
				return false;
			}
		}
		if (new string[7] { "VESTA", "SOLARIS", "MY-CAR", "SYNC", "MYCAR", "CAR BT", "CAR-KIT" }.Contains(name))
		{
			return true;
		}
		List<string> list = PackageFileReader.DeserilzeFromEmbeddedFile<List<string>>("brands.db");
		list.AddRange(new string[2] { "KIA", "HYUNDAI" });
		try
		{
			list.Remove("WEI");
			list.Remove("BMW");
		}
		catch (Exception)
		{
		}
		foreach (string item in list)
		{
			if (name.Contains(item, StringComparison.InvariantCultureIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}
}
