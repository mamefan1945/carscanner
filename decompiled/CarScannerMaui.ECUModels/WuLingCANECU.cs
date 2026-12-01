using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class WuLingCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public WuLingCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "190220", "19020C" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[6]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("720", "ABS/ESP"),
			("770", "BMS"),
			("742", "VCU"),
			("771", "MCU")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190223", "190278",
					"1800FF00"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "WuLing", null);
			FordCANECU item3 = new FordCANECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		return list;
	}
}
