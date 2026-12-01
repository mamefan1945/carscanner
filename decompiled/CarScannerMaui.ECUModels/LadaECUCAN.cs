using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class LadaECUCAN : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public LadaECUCAN(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "190209", "19020B", "1802FF00", "1800FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddKWP2000Idents();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[5]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("7E3", BaseECU.ECU_ABS_NAME + "# 1"),
			("7E7", "BCM# 1"),
			("7E5", "SRS/Airbag# 1")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "1902AF", "1800FF00", "1802FF00", "17FF00" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Лада", null);
			LadaECUCAN item3 = new LadaECUCAN(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		(string, string, string)[] array3 = new (string, string, string)[12]
		{
			("710", "730", "CAN network gateway"),
			("740", "760", BaseECU.ECU_ABS_NAME + "# 2"),
			("742", "762", "Power steering"),
			("743", "763", "Dashboard/Instrument cluster"),
			("744", "764", "Heater & air conditioning"),
			("745", "765", "BCM"),
			("74D", "76D", "Intelligent power distribution module (IPDM)"),
			("752", "772", "SRS/Airbag# 2"),
			("7CA", "7DA", "ГЛОНАСС"),
			("712", "732", "Multimedia"),
			("786", "7A6", "EDL"),
			("74E", "76E", "Parking sensors")
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(string, string, string) tuple2 = array3[i];
			string item4 = tuple2.Item1;
			RenaultDaciaCAN11bitECU renaultDaciaCAN11bitECU = new RenaultDaciaCAN11bitECU(response: tuple2.Item2, name: tuple2.Item3, request: item4);
			if (item4 == "752")
			{
				renaultDaciaCAN11bitECU.OpenSessionCommands.Add("1003");
			}
			list.Add(renaultDaciaCAN11bitECU);
		}
		return list;
	}
}
