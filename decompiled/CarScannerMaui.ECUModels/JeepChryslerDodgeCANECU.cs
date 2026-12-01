using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class JeepChryslerDodgeCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public JeepChryslerDodgeCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AC", "190208", "1800FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
		IdentsHEX.TryAdd("1A87", "ECU Ident");
		IdentsHEX.TryAdd("21E5", "ECU Ident");
		IdentsHEX.TryAdd("21EA", "ECU Ident");
		IdentsHEX.TryAdd("1A88", "ECU Ident");
		IdentsHEX.TryAdd("1A90", "ECU Ident");
		IdentsHEX.TryAdd("1A9C", "ECU Ident");
		IdentsHEX.TryAdd("22F100", "ECU Ident");
		IdentsHEX.TryAdd("22F1A5", "ECU Ident");
		IdentsHEX.TryAdd("22F110", "ECU Ident");
		IdentsHEX.TryAdd("22F1A0", "ECU Ident");
		IdentsHEX.TryAdd("22F190", "ECU Ident");
		IdentsHEX.TryAdd("22F132", "ECU Ident");
		IdentsHEX.TryAdd("22F150", "ECU Ident");
		IdentsHEX.TryAdd("22F151", "ECU Ident");
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[37]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
			("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME),
			("784", "785", BaseECU.ECU_ABS_NAME),
			("6E0", "51C", "SRS/Airbag"),
			("7F0", "53E", "Amplifier"),
			("710", "522", "Automatic high beam"),
			("690", "512", "Blind spot detection"),
			("640", "508", "Front left door"),
			("650", "50A", "Front right door"),
			("648", "509", "Rear left door"),
			("658", "50B", "Rear right door"),
			("7A0", "534", "DVD Changer"),
			("6CC", "6CD", "Electronic pedestrian protection"),
			("770", "52E", "Fold & Stow module"),
			("620", "504", "Front control"),
			("7F8", "53F", "Hands free"),
			("688", "511", "Heater, ventilation and A/C"),
			("6D8", "51B", "Seat heater"),
			("7C8", "539", "High intensity discharge translator"),
			("6A0", "514", "Instrument cluster"),
			("670", "50E", "Intrusion"),
			("780", "530", "Last row screen"),
			("690", "512", "Left blind spot sensor"),
			("660", "50C", "Memory seat"),
			("698", "513", "Park assist"),
			("628", "505", "Passive entry"),
			("728", "525", "Power liftgate"),
			("678", "50F", "Power sliding door (left)"),
			("680", "510", "Power sliding door (right)"),
			("6B0", "516", "Radio"),
			("6B8", "517", "Right blind spot sensor"),
			("738", "527", "Satellite digital radio/video"),
			("7D0", "53A", "Second row screen"),
			("622", "484", "Steering column"),
			("638", "507", "Sunroof"),
			("7DA", "7DB", "TPMS"),
			("600", "500", "TPMS (wireless control)")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			JeepChryslerDodgeCANECU item = new JeepChryslerDodgeCANECU(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
