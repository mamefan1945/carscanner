using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class CheryExeedECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public CheryExeedECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1001" };
		ReadDTCCommands = new List<string> { "1902AF", "1902AC" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[40]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME + " #1"),
			("700", "710", BaseECU.ECU_ENGINE_NAME + " #2"),
			("702", "712", BaseECU.ECU_TRANSMISSION_NAME + "#1 / AWD"),
			("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME + "#2"),
			("703", "713", BaseECU.ECU_TRANSMISSION_NAME + "#3"),
			("720", "730", BaseECU.ECU_ABS_NAME),
			("640", "650", "BCM"),
			("646", "656", "SRS/Airbags"),
			("663", "673", "Parking sensors"),
			("666", "676", "Around view system"),
			("66C", "67C", "Power rear gate"),
			("682", "692", "Rain light sensor"),
			("701", "711", "Fuel pump"),
			("702", "712", "AWD"),
			("705", "715", "EVCC"),
			("724", "734", "Power steering"),
			("72B", "73B", "EGS/CSA"),
			("72E", "73E", "FCM"),
			("745", "765", "BCM"),
			("747", "757", "ICM"),
			("74A", "75A", "Infotainment Head Unit"),
			("74B", "75B", "HVAC"),
			("74C", "75C", "T-BOX/ECall"),
			("760", "770", "BDM"),
			("763", "773", "RADAR/PDC"),
			("768", "788", "ERA"),
			("76C", "77C", "Power lift gate"),
			("782", "792", "1st row left seat heat"),
			("783", "793", "Wireless charger"),
			("788", "798", "DMC-IHU"),
			("789", "799", "CCP"),
			("7C3", "7D3", "Rear left corner radar"),
			("7C7", "7D7", "2nd row left seat heat"),
			("7C9", "7D9", "2nd row right seat heat"),
			("7C4", "7D4", "Rear right corner radar"),
			("7A6", "7B6", "1st row right seat heat"),
			("7AF", "7BF", "CIR"),
			("7E3", "7EB", "MCU"),
			("7E5", "7ED", "BMS"),
			("7E6", "7EE", "Charger")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "1902AC" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FFFFFF" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			CheryExeedECU item = new CheryExeedECU(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
