using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class TataECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public TataECU(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(request, "Tata", null);
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1001" };
		ReadDTCCommands = new List<string> { "1902FF" };
		ClearDTCCommands = new List<string> { "04", "14FFFFFF" };
		CloseSessionCommands = new List<string>();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[14]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("700", "IPC"),
			("701", "BCM"),
			("701", "SRS/Airbag"),
			("752", "EPAS"),
			("703", "HU"),
			("705", "FATC"),
			("785", "BMS"),
			("784", "DCDC"),
			("783", "MCU"),
			("786", "OBC"),
			("7E3", "VECU"),
			("750", "ESP")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "1902AC", "19020E" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFF", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			TataECU item = new TataECU(request: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}
}
