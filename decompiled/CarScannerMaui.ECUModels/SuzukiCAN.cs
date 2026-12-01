using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class SuzukiCAN : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public SuzukiCAN(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "18000000", "18004000", "18008000", "1800C000", "1800FF00", "1800FFFF" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "140000", "14FF00", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[8]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
			("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME),
			("261", "661", BaseECU.ECU_ABS_NAME),
			("273", "673", "SRS/Airbags"),
			("272", "672", "HVAC (Heater, ventilation, A/C)"),
			("263", "663", "Power steering"),
			("271", "671", "BCM"),
			("262", "662", "4WD")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "18000000", "1902AF", "1902AC" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF", "140000" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			SuzukiCAN item = new SuzukiCAN(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
