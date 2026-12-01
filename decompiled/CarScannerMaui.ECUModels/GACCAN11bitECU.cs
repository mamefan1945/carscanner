using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class GACCAN11bitECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public GACCAN11bitECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "1902AF" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[27]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
			("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME),
			("714", "794", "EPS"),
			("727", "7A7", "SRS/AirBag"),
			("710", "790", "ABS/ESP/Brakes"),
			("720", "7A0", "IBCM"),
			("72B", "7AB", "ACU"),
			("70E", "78E", "ADAS"),
			("741", "7C1", "HUD"),
			("740", "7C0", "IFC_VNE/IFC_BOSCH"),
			("739", "7B9", "SVM (360 camera)/FAPA (Auto Parking)"),
			("73E", "7BE", "FR/MRR/FCW (Front Radar)"),
			("712", "792", "Front left radar"),
			("713", "793", "Front right radar"),
			("74A", "7CA", "Rear left radar"),
			("73F", "7BF", "Rear right radar"),
			("728", "7A8", "ICM (Instrument cluster)"),
			("723", "7A3", "PCU"),
			("701", "781", "TMM"),
			("7E2", "7EA", "BMS"),
			("7E3", "7EB", "VCU"),
			("7E4", "7EC", "DCU (HV Drive Controller)"),
			("7E6", "7EE", "IPS"),
			("731", "7B1", "Parking Assistance System"),
			("724", "7A4", "Tailgate door module"),
			("67E", "6FE", "NIDU (Integrated Power Drive Unit)"),
			("67B", "6FB", "ITS (Integrated Thermal System)")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			GACCAN11bitECU item = new GACCAN11bitECU(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
