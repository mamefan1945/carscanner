using System;
using System.Collections.Generic;

namespace CarScannerMaui;

public class BTLEDeviceDescription
{
	public string NamePart { get; set; }

	public string ServiceID { get; set; }

	public string InputID { get; set; }

	public string OutputID { get; set; }

	private static BTLEDeviceDescription Viecar => new BTLEDeviceDescription
	{
		NamePart = "viecar",
		ServiceID = "{0000fff0-0000-1000-8000-00805f9b34fb}",
		OutputID = "{0000fff2-0000-1000-8000-00805f9b34fb}",
		InputID = "{0000fff1-0000-1000-8000-00805f9b34fb}"
	};

	private static BTLEDeviceDescription Kiwi3 => new BTLEDeviceDescription
	{
		NamePart = "kiwi",
		ServiceID = "{e47c8027-cca1-4e3b-981f-bdc47abeb5b5}",
		OutputID = "{1cce1ea8-bd34-4813-a00a-c76e028fadcb}",
		InputID = "{cacc07ff-ffff-4c48-8fae-a9ef71b75e26}"
	};

	private static BTLEDeviceDescription Veepeak => new BTLEDeviceDescription
	{
		NamePart = "veepeak",
		ServiceID = "{0000fff0-0000-1000-8000-00805f9b34fb}",
		OutputID = "{0000fff2-0000-1000-8000-00805f9b34fb}",
		InputID = "{0000fff1-0000-1000-8000-00805f9b34fb}"
	};

	public static IReadOnlyList<BTLEDeviceDescription> GetKnownDeviceDefinitions => new List<BTLEDeviceDescription> { Kiwi3, Viecar, Veepeak };

	public static string GetBTLEGuidStringFromBytes(string hex_data)
	{
		if (hex_data.Length < 4)
		{
			throw new ArgumentException("Need 2 meaning bytes for BTLE GUID");
		}
		return $"0000{hex_data.Substring(0, 4)}-0000-1000-8000-00805f9b34fb";
	}

	public static Guid GetBTLEGuidFromBytes(string hex_data)
	{
		if (hex_data.Length < 4)
		{
			throw new ArgumentException("Need 2 meaning bytes for BTLE GUID");
		}
		return Guid.Parse($"0000{hex_data.Substring(0, 4)}-0000-1000-8000-00805f9b34fb");
	}
}
