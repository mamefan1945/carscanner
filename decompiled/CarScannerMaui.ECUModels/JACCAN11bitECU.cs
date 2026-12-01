using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class JACCAN11bitECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public JACCAN11bitECU(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(request, "JAC", null);
		Protocol = 6;
		ReadDTCCommands = new List<string> { "190201", "190208", "1800FF00" };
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
			("742", BaseECU.ECU_ABS_NAME),
			("741", "EPS"),
			("744", "SRS/Airbag"),
			("744", "BCM")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190201", "190208" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			JACCAN11bitECU item = new JACCAN11bitECU(request: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}
}
