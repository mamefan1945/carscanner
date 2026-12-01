using System.Collections.Generic;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class SubaruCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public SubaruCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "1800FF00", "1802FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F18E", "Part num.");
		IdentsASCII.TryAdd("22F189", "Soft ver.");
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[20]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME + " #1"),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME + " #1"),
			("7A2", BaseECU.ECU_ENGINE_NAME + " #2"),
			("7A3", BaseECU.ECU_TRANSMISSION_NAME + " #2"),
			("7B0", BaseECU.ECU_ABS_NAME),
			("752", "BCM"),
			("780", "SRS/Airbag"),
			("7C4", "A/C, Heater), Climate"),
			("783", "Dashboard"),
			("7D5", "Display"),
			("782", "Start-Stop system"),
			("7A2", "Eyesight"),
			("747", "Headlights"),
			("782", "Auto start-stop"),
			("751", "Keyless access"),
			("755", "Light and rain sensor"),
			("756", "Occupant detection"),
			("757", "Power rear gate"),
			("746", "Power steering"),
			("753", "TPMS")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "1902AF", "1800FF00", "1802FF00" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Subaru", null);
			SubaruCANECU item3 = new SubaruCANECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		return list;
	}

	public static void FixSubaruDTCItems(List<DTCItemV2> dtcs, OBDRequest request, IECU ecu)
	{
		for (int i = 0; i < dtcs.Count; i++)
		{
			DTCItemV2 dTCItemV = dtcs[i];
			if (dTCItemV.RawCode != null && dTCItemV.RawCode.Length == 6 && dTCItemV.RawCode.StartsWith("00"))
			{
				DTCItemV2 dTCItemV2 = new DTCItemV2(BitHelpers.ConvertHexToBytesX(dTCItemV.RawCode.Substring(2)), request.Header, ecu.ResponseHeader, request.Command, DTCStatusHelper.DTCStatus.uds_bit0_testFailed, "");
				dTCItemV2.Statuses.Clear();
				dTCItemV2.Statuses.AddRange(dTCItemV.Statuses);
				dtcs[i] = dTCItemV2;
			}
		}
	}
}
