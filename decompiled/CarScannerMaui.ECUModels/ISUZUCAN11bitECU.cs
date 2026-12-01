using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class ISUZUCAN11bitECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public ISUZUCAN11bitECU(string name, int request)
	{
		Name = name;
		RequestHeader = request.ToString("X3");
		ResponseHeader = (request + 128).ToString("X3");
		Protocol = 6;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "1800FF00", "1902AC", "19D2FF00", "A98102F", "A98112F", "A98118F", "A9815AF" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00" };
	}

	private static List<IECU> BuildList()
	{
		List<IECU> list = new List<IECU>();
		list.AddRange(GMCANECU.ECUs);
		(string, int)[] array = new (string, int)[18]
		{
			(BaseECU.ECU_ENGINE_NAME + " (2019-)", 1568),
			(BaseECU.ECU_TRANSMISSION_NAME + " (2019-)", 1569),
			("Intellingent Battery System (2019-)", 1540),
			("Idling Stop System (2019-)", 1538),
			(BaseECU.ECU_ABS_NAME + " (2019-)", 1536),
			("4WD (2019-)", 1555),
			("Differential lock Module (2019-)", 1557),
			("Immobilizer (2019-)", 1545),
			("Central Gateway (2019-)", 1551),
			("Body Control Module (2019-)", 1541),
			("HVAC (2019-)", 1543),
			("Headlamp (2019-)", 1542),
			("Meter (2019-)", 1537),
			("Navigation (2019-)", 1560),
			("Parking Aid (2019-)", 1546),
			("Radar Sensor Left (2019-)", 1552),
			("Radar Sensor Right (2019-)", 1553),
			("SRS", 1539)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(string, int) tuple = array[i];
			string item = tuple.Item1;
			int item2 = tuple.Item2;
			ISUZUCAN11bitECU item3 = new ISUZUCAN11bitECU(item, item2);
			list.Add(item3);
		}
		ISUZUCAN11bitECU iSUZUCAN11bitECU = new ISUZUCAN11bitECU("Transfer case (2019-)", 2020);
		iSUZUCAN11bitECU.ResponseHeader = "7EC";
		list.Add(iSUZUCAN11bitECU);
		return list;
	}
}
