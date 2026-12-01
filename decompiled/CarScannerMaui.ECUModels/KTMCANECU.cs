using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class KTMCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public KTMCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "190278", "1800FF00" };
		ClearDTCCommands = new List<string> { "14", "14FF00", "14FFFF", "14FFFFFF", "144000" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F113", "Assembly ver.");
		IdentsASCII.TryAdd("22F188", "ECU Software Number.");
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[5]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
			("7E1", "7E9", "7E1/7E9 (ABS)"),
			("780", "781", "Meter"),
			("7A6", "7A7", "Headlamp"),
			("792", "793", "TPMS")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00", "144000" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			string item = tuple.Item1;
			FordCANECU fordCANECU = new FordCANECU(response: tuple.Item2, name: tuple.Item3, request: item);
			if (item == "7E1")
			{
				fordCANECU.ReadDTCCommands.Clear();
				fordCANECU.ReadDTCCommands.AddRange(new string[4] { "19004000", "190208", "190204", "1800FF00" });
				fordCANECU.ClearDTCCommands.Clear();
				fordCANECU.ClearDTCCommands.AddRange(new string[2] { "144000", "14FFFFFF" });
			}
			if (item == "7E8")
			{
				fordCANECU.ReadDTCCommands.Clear();
				fordCANECU.ReadDTCCommands.AddRange(new string[6] { "190208", "190204", "190202", "190201", "190280", "190220" });
			}
			if (item == "780")
			{
				fordCANECU.ReadDTCCommands.Clear();
				fordCANECU.ReadDTCCommands.AddRange(new string[2] { "1800FF00", "190208" });
			}
			list.Add(fordCANECU);
		}
		return list;
	}
}
