using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class DongFengCAN11bitECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public DongFengCAN11bitECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "190101", "190104", "190108", "190109", "190201", "190208", "19020C" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14", "14FF00", "14FFFF" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F113", "Assembly ver.");
		IdentsASCII.TryAdd("22F188", "ECU Software Number.");
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[15]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("722", BaseECU.ECU_ABS_NAME),
			("720", "SRS/Airbag"),
			("702", "Instruments cluster"),
			("721", "Electric parking brake"),
			("723", "Electric power steering (EPS)"),
			("701", "BCM"),
			("703", "PEPS (Keyless start system)"),
			("724", "Around view monitor"),
			("725", "Radio entertainment system"),
			("726", "A/C"),
			("728", "Telematics box"),
			("73D", "DC-DC Converter"),
			("729", "Gear selector module")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "190101", "190104", "190108", "190109", "190201",
					"190208", "19020C"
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
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "DongFeng", null);
			DongFengCAN11bitECU item3 = new DongFengCAN11bitECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		(string, string, string)[] array3 = new (string, string, string)[9]
		{
			("702", "712", BaseECU.ECU_ABS_NAME + " #2"),
			("740", "750", "Instrument cluster"),
			("7F1", "7F9", "SRS/Airbag #2"),
			("712", "792", "MCU"),
			("713", "793", "BMS"),
			("711", "791", "VCU"),
			("714", "794", "On-board charger"),
			("718", "798", "Electronic parking lock"),
			("717", "797", "Thermal management controller")
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(string, string, string) tuple2 = array3[i];
			DongFengCAN11bitECU item4 = new DongFengCAN11bitECU(request: tuple2.Item1, response: tuple2.Item2, name: tuple2.Item3);
			list.Add(item4);
		}
		foreach (IECU eCU in RenaultDaciaCAN11bitECU.ECUs)
		{
			eCU.Name += " (Renault based ECU)";
		}
		return list;
	}
}
