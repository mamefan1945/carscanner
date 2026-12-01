using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class BMWGatewayCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public BMWGatewayCANECU(string name, string extendedAddress)
	{
		Name = name;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "3E", "3E00" };
		ReadDTCCommands = new List<string> { "1902AC", "1902AF", "1800FFFF", "1802FFFF" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FFFF" };
		CloseSessionCommands = new List<string>();
		RequestHeader = "6F1";
		ResponseHeader = "6" + extendedAddress;
		ExtendedAddress = extendedAddress;
		TesterAddress = "F1";
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[102]
		{
			("12", BaseECU.ECU_ENGINE_NAME + " #1"),
			("0B", BaseECU.ECU_ENGINE_NAME + " #2"),
			("18", BaseECU.ECU_TRANSMISSION_NAME),
			("01", "SRS/Airbag"),
			("00", "IPDM/Junction box (JBBF)"),
			("29", "DSC/Traction control"),
			("02", "Steering column"),
			("06", "All-round vision camera"),
			("07", "Battery management system"),
			("08", "Lane-change system"),
			("09", "Left B-pillar safety module"),
			("0A", "Infotainment display"),
			("0E", "Center safety unit"),
			("0F", "Rear differential lock"),
			("10", "CAN gateway"),
			("16", "Active steering"),
			("17", "Fuel pump"),
			("19", "Transmission/4WD"),
			("1C", "Suspension/Dynamic management"),
			("20", "TPMS"),
			("21", "Adaptive cruise control"),
			("22", "Adaptive headlights"),
			("23", "Active roll stabilization"),
			("24", "Convertible top"),
			("26", "Infotainment system"),
			("27", "Keyless ignition"),
			("29", "ABS/DSC"),
			("2A", "Parking brake"),
			("2B", "Rear axle slip angle control"),
			("2C", "Parking/Steering assist"),
			("2E", "Power control unit"),
			("30", "Steering"),
			("31", "Multimedia/DVD Changer"),
			("32", "CAN gateway"),
			("35", "Treble bass extender"),
			("36", "Telephone"),
			("37", "Audio amplifier"),
			("38", "Air suspension"),
			("39", "Electronic damper control (EDC)"),
			("3A", "Headphone interface"),
			("3B", "Navigation"),
			("3C", "CD changer"),
			("3D", "Heads-up display"),
			("3F", "Sound system"),
			("40", "Car access system"),
			("41", "Alarm"),
			("42", "Right headlight"),
			("43", "Micro power supply"),
			("44", "Sliding roof"),
			("45", "Rain/light sensor"),
			("47", "Tuner"),
			("48", "Video switch"),
			("49", "Security module 1"),
			("4A", "Security module 2"),
			("4B", "Video"),
			("4D", "Electric motor-driver reel (left)"),
			("4E", "Electric motor-driver reel (right)"),
			("50", "Alarm sensors"),
			("53", "Radio"),
			("54", "Satelite radio"),
			("55", "Bluetooth"),
			("56", "Center roof module"),
			("57", "Night view"),
			("59", "Active backrest (driver)"),
			("5A", "Active backrest (passenger)"),
			("5B", "Digital radio"),
			("5C", "Emergency response unit"),
			("5D", "Camera-based driver assist system"),
			("5E", "Gear selector switch"),
			("5F", "High beam assist"),
			("60", "Dashboard/Instruments cluster"),
			("61", "Flexible bus interface"),
			("62", "Central gateway"),
			("63", "Infotainment system"),
			("64", "Parking sensors"),
			("65", "Center console switches"),
			("67", "Central electronics"),
			("68", "Rear compartment controller"),
			("69", "Rear seat (driver side)"),
			("6A", "Rear seat (passenger side)"),
			("6B", "Tailgate/Rear hatch"),
			("6D", "Driver's seat"),
			("6E", "Front passenger seat"),
			("70", "Light switch"),
			("71", "Trailer"),
			("72", "Central module (in driver's footwell) (FRM)"),
			("73", "Infotainment display"),
			("74", "Infotainment display (rear)"),
			("75", "Rear compartment display 2"),
			("76", "Vertical dynamics management"),
			("78", "Climate/heater/Air conditioning"),
			("79", "Rear heater and A/C"),
			("7A", "Auxiliary heater"),
			("A0", "Right B-pillar safety module"),
			("A1", "Left B-pillar safety module"),
			("A2", "Right B-pillar safety module"),
			("A5", "Damper control (rear left)"),
			("A6", "Damper control (rear right)"),
			("A7", "Damper control (front left)"),
			("A8", "Damper control (front right)"),
			("AD", "Front left door"),
			("AE", "Front right door")
		};
		List<IECU> list = new List<IECU>(array.Length + 3)
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AC", "1902AF", "1800FFFF", "1802FFFF" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFF", "14FFFFFF" }
			}
		};
		OBD2Can11bitECU item = new OBD2Can11bitECU
		{
			ReadDTCCommands = new List<string> { "1902AC", "1902AF", "1800FFFF", "1802FFFF" },
			ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14FFFF" },
			OpenSessionCommands = new List<string>(),
			CloseSessionCommands = new List<string>(),
			Protocol = 6,
			RequestHeader = "7E0",
			ResponseHeader = "7E8",
			Name = BaseECU.ECU_ENGINE_NAME
		};
		list.Add(item);
		OBD2Can11bitECU item2 = new OBD2Can11bitECU
		{
			ReadDTCCommands = new List<string> { "1902AC", "1902AF", "1800FFFF", "1802FFFF" },
			ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14FFFF" },
			OpenSessionCommands = new List<string>(),
			CloseSessionCommands = new List<string>(),
			Protocol = 6,
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			Name = BaseECU.ECU_TRANSMISSION_NAME
		};
		list.Add(item2);
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			BMWGatewayCANECU item3 = new BMWGatewayCANECU(extendedAddress: tuple.Item1, name: tuple.Item2);
			list.Add(item3);
		}
		return list;
	}
}
