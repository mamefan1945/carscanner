using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class ToyotaCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public ToyotaCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string>
		{
			"1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00", "13FFFF", "13", "1381", "1902AC", "190278",
			"190208", "190FAC"
		};
		ClearDTCCommands = new List<string> { "04", "14", "14FF00", "14FFFF", "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("1A81", "Part num.");
		IdentsASCII.TryAdd("1A8881", "Calibration ID");
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[47]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME + " #1"),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME + " #1"),
			("700", BaseECU.ECU_ENGINE_NAME + " #2"),
			("701", BaseECU.ECU_TRANSMISSION_NAME + " #2"),
			("7A2", BaseECU.ECU_ENGINE_NAME + " #3 OR Self parking system"),
			("7A3", BaseECU.ECU_TRANSMISSION_NAME + " #2 OR Steering (VGRS)"),
			("760", BaseECU.ECU_ABS_NAME + " #1"),
			("7B0", BaseECU.ECU_ABS_NAME + " #2"),
			("780", "SRS/Airbag #1"),
			("737", "SRS/Airbag #2"),
			("7E2", "Hybrid engine system"),
			("7E3", "HV battery"),
			("7E7", "Plug-in control"),
			("703", "Solar Charging Control"),
			("705", "Rear motor generator"),
			("723", "Active engine mount"),
			("724", "Motor generator"),
			("726", "Start and stop/BCM"),
			("727", "Gear selector switch"),
			("730", "Power steering"),
			("731", "Smart start"),
			("733", "Electronic air temperature control"),
			("734", "Air suspension/Auto-leveling suspension"),
			("741", "4WD"),
			("744", "Dynamic rear steering"),
			("745", "Plug-in Control"),
			("746", "Diagnostic recorder"),
			("747", "HV Battery"),
			("750", "Gateway"),
			("781", "Pre-collision safety"),
			("784", "Telematics"),
			("790", "Adaptive cruise control"),
			("791", "Radar cruise control/Pre-collision safety"),
			("792", "LKA/LDA"),
			("793", "Smart city brake support"),
			("7A1", "Steering (EMPS/EHPS/PPS)"),
			("7AA", "Parking assist"),
			("7B1", "4WD"),
			("7B2", "Charging control"),
			("7B3", "Steering angle"),
			("7B4", "Starter electronics"),
			("7B7", "Electric supply"),
			("7C0", "Dashboard/Instrument cluster #1"),
			("7C1", "Electric power control"),
			("7C4", "Climate/Heater"),
			("7D0", "Multimedia/Navigation"),
			("7D2", "Electric propulsion control")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00",
					"13FFFF", "13", "1381", "1902AC", "190278", "190208", "190FAC"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFF", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Toyota", null);
			ToyotaCANECU item3 = new ToyotaCANECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		list.AddRange(ToyotaCANGatewayECU.ECUs);
		return list;
	}
}
