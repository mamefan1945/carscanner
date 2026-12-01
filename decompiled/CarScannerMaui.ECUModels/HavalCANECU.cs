using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class HavalCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public HavalCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "190201", "18000000" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00" };
		AddUDSIdents();
		AddKWP2000Idents();
	}

	public HavalCANECU(string name, int request, int response_diff)
		: this(name, request.ToString("X3"), (request + response_diff).ToString("X3"))
	{
	}

	private static List<IECU> BuildList()
	{
		(int, int, string)[] array = new (int, int, string)[53]
		{
			(2016, 8, BaseECU.ECU_ENGINE_NAME),
			(2017, 8, BaseECU.ECU_TRANSMISSION_NAME),
			(1894, 64, "Instruments panel"),
			(1922, 64, BaseECU.ECU_ABS_NAME),
			(1893, 64, "BCM"),
			(1898, 64, "SRS var.1"),
			(1824, 8, "SRS var.2"),
			(1926, 64, "TOD/4WD"),
			(1891, 64, "A/C"),
			(1896, 64, "Passive entry Passive Start (PEPS)"),
			(1889, 64, "Independent gateway"),
			(1923, 64, "Steering angle sensor"),
			(1900, 64, "TPMS"),
			(1908, 64, "Rear view camera"),
			(1910, 64, "Around view monitoring system"),
			(1909, 64, "Parking assistance system"),
			(1906, 64, "Adaptive cruise control"),
			(1902, 64, "Radar side detection system - Left"),
			(1903, 64, "Radar side detection system - Right"),
			(1914, 64, "Intelligent forward camera"),
			(1907, 64, "HUT"),
			(1895, 64, "Seat heat, massage system"),
			(1897, 64, "Electronic steering control lock"),
			(1918, 64, "Telematics box"),
			(1950, 64, "Glonass"),
			(1682, 1, BaseECU.ECU_TRANSMISSION_NAME + " #2"),
			(1684, 1, BaseECU.ECU_ABS_NAME + " #2"),
			(1698, 1, "SRS #2"),
			(1554, 1, "BCM #2"),
			(1704, 1, "Instruments panel #2"),
			(1552, 1, "Passive entry Passive Start (PEPS) #2"),
			(1562, 1, "A/C #2"),
			(1733, 1, "EPB"),
			(1538, 1, "Gateway"),
			(1616, 1, "DDCM"),
			(1618, 1, "PDCM"),
			(1620, 1, "DSM"),
			(1584, 1, "F-PAS"),
			(1586, 1, "L-PAS"),
			(1702, 1, "RVC #2"),
			(1696, 1, "AFS"),
			(1564, 1, "CD"),
			(1686, 1, "SAS"),
			(1700, 1, "TOD/4WD #2"),
			(1622, 1, "SCM"),
			(1912, 64, "EGD"),
			(1911, 64, "IFV"),
			(1714, 1, "SBWM"),
			(1930, 64, "VCU/HCU"),
			(1931, 64, "BMS"),
			(1927, 64, "MCU/P4M"),
			(1932, 64, "OBC"),
			(1929, 64, "MCU/P2M")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "03", "07", "07", "07", "0A", "17FF00", "1902AF", "1902AC",
					"1800FF00", "1802FF00"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFFFF" }
			}
		};
		(int, int, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, int, string) tuple = array2[i];
			HavalCANECU item = new HavalCANECU(request: tuple.Item1, response_diff: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		return list;
	}
}
