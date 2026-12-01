using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class MercedesBenzCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public MercedesBenzCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AC", "190208", "19020D", "1800FF00", "1802FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		List<IECU> list = new List<IECU>();
		OBD2Can11bitECU oBD2Can11bitECU = new OBD2Can11bitECU();
		oBD2Can11bitECU.ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF" };
		oBD2Can11bitECU.ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" };
		list.Add(oBD2Can11bitECU);
		(string, string)[] array = new (string, string)[8]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("7E2", BaseECU.ECU_ABS_NAME),
			("7E3", "Fuel pump control unit"),
			("7E4", "SCR/AdBlue"),
			("7E5", "PTCU"),
			("7E6", "SG-EM-1"),
			("7E7", "Battery management system")
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, string) tuple = array[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Mercedes-Benz", null);
			MercedesBenzCANECU item3 = new MercedesBenzCANECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		(string, string, string)[] array2 = new (string, string, string)[79]
		{
			("600", "580", "Left front door control unit"),
			("602", "582", "Right front door control unit"),
			("603", "583", "Augumented reality camera"),
			("604", "584", "Left rear door control unit"),
			("605", "585", "Telephone control unit"),
			("606", "586", "Right rear door control unit"),
			("607", "587", "Electronic Ignition Lock Control Unit"),
			("608", "58C", "Driver side electric seat adjustment control unit"),
			("609", "589", "Front SAM signal aciquisition control unit"),
			("60B", "58B", "Telematics service control unit"),
			("60C", "58C", "Passenger side electric seat adjustment control unit"),
			("60D", "58D", "Rear SAM signal aciquisition control unit"),
			("610", "590", "Right front multi-profile seat control unit"),
			("611", "591", "A/C control unit"),
			("612", "592", "Right front multi-profile seat control unit"),
			("615", "595", "Trunk lid control unit"),
			("618", "598", "Interior protection System Control Unit"),
			("619", "599", "Trailer recognition"),
			("61A", "59A", "MSS"),
			("61C", "59C", "Sunroof control unit"),
			("61D", "59D", "KAB (Reversing camera cover control unit)"),
			("61F", "59F", "Ambient lighting lamp"),
			("620", "5A0", "Keyless Go"),
			("621", "5A1", "Sunroof control unit"),
			("622", "5A2", "DC Converter control unit 48V"),
			("624", "5A4", "EM1"),
			("625", "5A5", "Right rear Outer Driving assist radar"),
			("626", "5A6", "Left rear Outer Driving assist radar"),
			("62A", "5AA", "Active driving sound compensation control unit"),
			("62F", "5AF", "Steering wheel Electronics"),
			("632", "486", BaseECU.ECU_ABS_NAME + " var.2"),
			("632", "5B2", "Fuel cell DC/DC converter control unit"),
			("634", "5B4", "Fuel cell management system"),
			("635", "5B5", "Exhaust air turbocharger"),
			("636", "5B6", "Fuel cell control unit"),
			("637", "5B7", "TPAD"),
			("638", "5B8", "Head Unit control unit"),
			("63A", "5BA", "Head unit display"),
			("63B", "5BB", "Center display control unit"),
			("63F", "5BF", "Phone cradle Control unit"),
			("640", "5C0", "Left front Seat belt tensioner control units"),
			("641", "5C1", "Instrument cluster"),
			("642", "5C2", "Head-up display control unit"),
			("644", "5C4", "Reversing camera"),
			("645", "5C5", "SRS/AirBag"),
			("646", "5C6", "Fuel tank control unit"),
			("647", "5C7", "Right front Seat belt tensioner control units"),
			("648", "5C8", "Car2Go information exchange control unit"),
			("649", "5C9", "Electric Differential Lock Control Unit"),
			("64A", "5CD", "AMG Drive"),
			("64E", "5CE", "Sound generator for electric vehicle"),
			("64D", "5CD", "Engine mount control unit"),
			("650", "5D0", "Left headlamp control unit"),
			("651", "5D1", "Left front LED Matrix light control unit"),
			("652", "5D2", "TPMS"),
			("653", "5D3", "MFK"),
			("654", "5D4", "Electric parking brake"),
			("655", "5D5", "ABA (Collision prevent assist)"),
			("656", "5D6", "Right headlamp control unit"),
			("657", "5D7", "Right front LED Matrix light control unit"),
			("65C", "5DC", "HFPM"),
			("65F", "5DF", "Shift lever"),
			("662", "5E2", "SG-EM"),
			("663", "5E3", "SG-LG"),
			("664", "5E4", "High voltage Crash Power off relay control"),
			("666", "5E6", "DC/DC Converter control unit"),
			("668", "5E8", "Gesture recognition control unit"),
			("67B", "5FB", "ASCM"),
			("692", "492", "Adaptive damping system"),
			("6B2", "496", "Steering"),
			("740", "720", "Multifunctional stereo camera"),
			("741", "721", "Distronic"),
			("742", "722", "Radar sensor control unit"),
			("743", "723", "Parking system"),
			("744", "724", "ADS (Suspension)"),
			("745", "725", "Electric Power steering"),
			("746", "726", "Steering column control unit"),
			("748", "728", "SPC (Air suspension)"),
			("749", "729", "AWD")
		};
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple2 = array2[i];
			MercedesBenzCANECU item4 = new MercedesBenzCANECU(request: tuple2.Item1, response: tuple2.Item2, name: tuple2.Item3);
			list.Add(item4);
		}
		_ = new (string, string, string, string)[4]
		{
			("609", "589", "02", "LIN:Analog clock"),
			("645", "5C5", "02", "LIN:WSS-1 (Wheight sensing sensor control unit"),
			("6BC", "69C", "24", "LIN:UBF(Lower control panel)"),
			("6B6", "696", "7A", "LIN:STH-TSE(Aux Heating control unit)")
		};
		return list;
	}
}
