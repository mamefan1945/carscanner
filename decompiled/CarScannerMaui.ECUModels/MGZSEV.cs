using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class MGZSEV : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public MGZSEV(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>(0);
		ReadDTCCommands = new List<string> { "1902AF", "19020C" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[21]
		{
			("710", "718", "Gateway"),
			("711", "719", "Telematics"),
			("720", "728", "ABS"),
			("721", "729", "Electronic Power Steering"),
			("723", "72B", "Electronic Park Brake"),
			("724", "72C", "Tyre Pressure Monitoring"),
			("730", "738", "SRS"),
			("732", "73A", "Rear cross traffic"),
			("733", "73B", "Forward vehicle collision mitigation"),
			("734", "73C", "Front radar"),
			("740", "748", "BCM"),
			("742", "74A", "Electronic Steering Lock"),
			("745", "74D", "Passive Entry"),
			("750", "758", "Heating/Cooling (HVAC)"),
			("760", "768", "Instrument Panel"),
			("771", "779", "Gear selector"),
			("781", "789", "Battery Management System (HV)"),
			("782", "78A", "Inverter control"),
			("784", "78C", "Charger"),
			("785", "78D", "DC to DC converter"),
			("7E3", "7EB", "Vehicle Control")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "1902AC" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FFFFFF" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			MGZSEV item = new MGZSEV(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
