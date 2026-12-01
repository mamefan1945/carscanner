using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class GenericCAN11bitBrand : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public GenericCAN11bitBrand(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "190223", "190278", "1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00" };
		ClearDTCCommands = new List<string> { "14", "14FF00", "14FFFF", "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[2]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME)
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190223", "190278",
					"1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00"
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
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Ford", null);
			GenericCAN11bitBrand item3 = new GenericCAN11bitBrand(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		return list;
	}
}
