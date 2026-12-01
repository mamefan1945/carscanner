using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class ToyotaCANGatewayECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public ToyotaCANGatewayECU(string name, string extendedAddress)
	{
		Name = name;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "13", "1381", "13FF00", "13B0", "1380" };
		ClearDTCCommands = new List<string> { "04", "14", "14FF00", "14FFFF", "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		RequestHeader = "750";
		ResponseHeader = "758";
		ExtendedAddress = extendedAddress;
		TesterAddress = extendedAddress;
		IdentsASCII.TryAdd("1A81", "Part num.");
		IdentsASCII.TryAdd("1A8881", "Calibration ID");
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[83]
		{
			("02", "LKA/LDA"),
			("0F", "Front radar sensor"),
			("26", "Windshield wipers"),
			("2A", "TPMS"),
			("2B", "Trailer brake"),
			("2C", "Electric parking brake"),
			("30", "Pedestrian protection"),
			("36", "Air suspension/Auto-leveling suspension #1"),
			("38", "Air suspension/Auto-leveling suspension #2"),
			("39", "Front stabilizer"),
			("3A", "Rear stabilizer"),
			("3B", "Adaptive suspension"),
			("40", "BCM #1/Convenience systems"),
			("41", "Blind spot monitor"),
			("42", "Blind spot monitor (slave)"),
			("43", "BCM #2"),
			("44", "Pre-collision sensor"),
			("4C", "BCM #3"),
			("4F", "BCM #4/Rear electronics"),
			("51", "BCM #5/Headlights"),
			("52", "CAN gateway"),
			("54", "ECM gateway"),
			("55", "ECB gateway"),
			("56", "WIL gateway"),
			("57", "PM1 gateway"),
			("5B", "Occupant detection"),
			("5F", "Central gateway"),
			("60", "Night view"),
			("67", "Parking sensors"),
			("68", "Night view system"),
			("69", "Head up display"),
			("6D", "Single-lens camera sensor"),
			("70", "Adaptive Front light System (AFS)"),
			("79", "Road sign assist"),
			("7A", "LKA/LDA #2"),
			("7B", "All-round vision camera"),
			("7C", "High beam assist"),
			("80", "Passenger seat"),
			("81", "Front corner radar master"),
			("82", "Front corner radar slave"),
			("83", "Rear right seat"),
			("85", "Rear left seat"),
			("8A", "Front right seat A/C"),
			("8B", "Front left seat A/C"),
			("8C", "Rear right seat A/C"),
			("8D", "Rear left seat A/C"),
			("90", "Electric window/Driver door"),
			("91", "Electric window/Passenger door"),
			("92", "Electric window/Rear right door"),
			("93", "Electric window/Rear left door"),
			("A0", "Ceiling illumination"),
			("A1", "Driver's door"),
			("A2", "Front passenger's door"),
			("A4", "Rear right door electronics"),
			("A5", "Right mirror"),
			("A6", "Left mirror"),
			("A7", "Rear left door electronics"),
			("A8", "Steering column"),
			("AA", "Sliding roof sunshade (rear)"),
			("AB", "Driver seat"),
			("AC", "Sliding roof sunshade"),
			("AE", "Active noise control"),
			("AD", "Sunroof/Sliding roof"),
			("C8", "Accessory gateway"),
			("B0", "Rain sensor"),
			("B5", "Entry & start / Smart key"),
			("B6", "Remote engine starter"),
			("B8", "Tailgate/Rear hatch"),
			("B9", "Tailgate/Rear hatch window motor"),
			("E0", "Theft deterrent"),
			("E9", "Power source control"),
			("EB", "Grill shutters"),
			("EC", "Electric windows main switch/control"),
			("C7", "Telematics"),
			("C8", "Accessory network gateway"),
			("D3", "Special vehicle assist"),
			("D4", "Sub battery"),
			("DA", "Steering wheel"),
			("DD", "Steering column stalks/switches"),
			("DC", "Driver seat switches"),
			("DD", "Center console switches"),
			("DE", "Rear console switches"),
			("F3", "Rear spoiler")
		};
		List<IECU> list = new List<IECU>();
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			ToyotaCANGatewayECU item = new ToyotaCANGatewayECU(extendedAddress: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}
}
