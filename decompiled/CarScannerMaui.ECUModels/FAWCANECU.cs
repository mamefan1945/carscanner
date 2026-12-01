using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class FAWCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public FAWCANECU(string name, string request, string response, string[] readDtcCommands = null, string clearDtcCommands = null, string openSession = "1001")
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1001" };
		ReadDTCCommands = ((readDtcCommands == null) ? new List<string> { "190208" } : new List<string>(readDtcCommands));
		ReadDTCCommands = ((readDtcCommands == null) ? new List<string> { "14FFFFFF" } : new List<string>(readDtcCommands));
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[16]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
			("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME),
			("7E3", "7EB", "HCU (Vehicle control unit)"),
			("740", "748", "A/C"),
			("75E", "77E", "BCM"),
			("764", "784", "PEPS"),
			("763", "783", "Automatic park assist/Parking distance unit"),
			("774", "794", "T-BOX"),
			("76B", "78B", "Entertainment system controller"),
			("7D0", "7D8", "Electronic Gearshift Module"),
			("7D1", "7D9", "Gearshift Actuation Mechanism Control Unit"),
			("7A2", "7C2", "SRS/Airbag"),
			("7A4", "7C4", BaseECU.ECU_ABS_NAME + " #1"),
			("7A4", "7AC", BaseECU.ECU_ABS_NAME + " #2"),
			("7C0", "7C8", "BMS"),
			("7F0", "7F8", "MCU")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "03", "07", "07", "07", "0A", "17FF00", "1902AF", "1902AC",
					"1800FF00", "1802FF00"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFFFF" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			FAWCANECU item = new FAWCANECU(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
