using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class MazdaECUCAN11bit : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public MazdaECUCAN11bit(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "19028F", "1902AC", "1800FF00", "1802FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[16]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("760", BaseECU.ECU_ABS_NAME),
			("720", "Dashboard"),
			("726", "BCM"),
			("730", "Steering"),
			("731", "Access system"),
			("734", "Adaptive headlights"),
			("737", "SRS/Airbag"),
			("744", "Driver seat"),
			("754", "DCM"),
			("756", "Parking brake"),
			("761", "4WD"),
			("775", "Rear door"),
			("784", "Multimedia"),
			("7AC", "Amplifier")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190278" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Mazda", null);
			MazdaECUCAN11bit item3 = new MazdaECUCAN11bit(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		return list;
	}
}
