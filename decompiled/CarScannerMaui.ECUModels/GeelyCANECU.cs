using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class GeelyCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public GeelyCANECU(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(request, "Geely", null);
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1001" };
		ReadDTCCommands = new List<string> { "190209", "190101", "1800FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[30]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("7E2", "Battery management System"),
			("7E3", "Instruments panel/Dashboard (IPK) #2/BSG"),
			("7E4", BaseECU.ECU_ABS_NAME),
			("7E5", "SRS/Airbags"),
			("7E6", "VCU"),
			("714", "Transmission actuator system"),
			("720", "BCM"),
			("721", "Instruments panel/Dashboard (IPK) #1"),
			("737", "TPMS"),
			("746", "Seat ventilation and heating"),
			("791", "Front radar"),
			("792", "Adaptive lights / Steering column combination switch"),
			("793", "Front camera system"),
			("794", "Electronic shifter (EGSM)"),
			("795", "Easy entry (PEPS)"),
			("796", "4WD"),
			("7A0", "Telematics"),
			("7A1", "Camera"),
			("7A4", "Electric parking brake"),
			("7A5", "Parking assistant (PAS)"),
			("7A7", "Gateway"),
			("7A9", "360 camera"),
			("7B4", "DC DC Converter"),
			("7C1", "Multimedia"),
			("7C6", "A/C, Heater #2"),
			("7C9", "Multimedia (MMI)"),
			("7D1", "Steering column lock system"),
			("7D2", "Power steering")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "190209" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			GeelyCANECU item = new GeelyCANECU(request: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}
}
