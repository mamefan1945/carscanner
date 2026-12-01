using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class UAZCAN11bit : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public UAZCAN11bit(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "1902AF", "19020B", "1800FF00", "1802FF00", "18FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[6]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("7C7", "A/T Shifter (CAN)"),
			("7E3", "ABS (BOSCH 9.1/CAN)"),
			("7E5", "SRS/Takata (CAN)"),
			("7E4", "HVAC (CAN)")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "1800FF00", "1802FF00", "18FF00" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "UAZ", null);
			UAZCAN11bit item3 = new UAZCAN11bit(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		return list;
	}
}
