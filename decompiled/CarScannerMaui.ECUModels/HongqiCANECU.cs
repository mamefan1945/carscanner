using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class HongqiCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public HongqiCANECU(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(request, "Hongqi", null);
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "19020C" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[10]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("750", "BCM"),
			("76F", "Digital Key"),
			("773", "T-Box"),
			("780", "Gateway"),
			("7D1", "ACM"),
			("720", "SRS/Airbag"),
			("770", "IVI"),
			("771", "IVI2")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190223", "190278" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			var (text, name) = array2[i];
			CAN11bitHelper.GetPossibleResponseHeader(text, "Hongqi", null);
			HongqiCANECU item = new HongqiCANECU(name, text);
			list.Add(item);
		}
		return list;
	}
}
