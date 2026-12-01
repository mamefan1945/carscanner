using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class MitsubishiCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public MitsubishiCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1092" };
		ReadDTCCommands = new List<string> { "1800FF00", "1902AF" };
		ClearDTCCommands = new List<string> { "14FF00", "14FFFF", "14FFFFFF" };
		CloseSessionCommands = new List<string> { "1081" };
		AddKWP2000Idents();
		IdentsHEX.TryAdd("1A87", "Ident $1A87");
		IdentsHEX.TryAdd("1A9C", "Ident $1A9C");
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[40]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("783", BaseECU.ECU_ABS_NAME + " #1"),
			("784", BaseECU.ECU_ABS_NAME + " #2"),
			("7B6", "AWC 4WD #1"),
			("786", "AWC 4WD #2"),
			("7A4", "SRS airbag #1"),
			("78C", "SRS Airbag #2"),
			("782", "Dashboard/Meter #2"),
			("773", "TPMS"),
			("718", "ACC/FCM"),
			("71A", "Lane assistance"),
			("724", "Compressor"),
			("72A", "DC/DC converter"),
			("73A", "EV"),
			("773", "KOS/OSS/Immobilizer"),
			("78A", "ABS/ASC/ASTC/WSS"),
			("790", "Immobilizer"),
			("792", "BCM/ETACS #1"),
			("7A0", "BCM/ETACS #2"),
			("7A2", "Multifunction display"),
			("7A6", "A/C), climate), heater #1"),
			("771", "A/C), climate), heater #2"),
			("7B5", "AYC/ACD"),
			("761", "BMU"),
			("61E", "CMU #1"),
			("62E", "CMU #2"),
			("63E", "CMU #3"),
			("64E", "CMU #4"),
			("65E", "CMU #5"),
			("66E", "CMU #6"),
			("67E", "CMU #7"),
			("68E", "CMU #8"),
			("69E", "CMU #9"),
			("6AE", "CMU #10"),
			("6BE", "CMU #11"),
			("6CE", "CMU #12"),
			("751", "E/V ECU"),
			("755", "MCU"),
			("7AA", "Other unit #1")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1800FF00", "1902AF" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFF", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Mitsubishi", null);
			MitsubishiCANECU item3 = new MitsubishiCANECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		(string, string, string)[] array3 = new (string, string, string)[4]
		{
			("79E", "7A1", "Dashboard/Meter #3"),
			("6A0", "514", "Dashboard/Meter #1"),
			("688", "511", "A/C), climate), heater #3"),
			("600", "500", "TPMS #2")
		};
		for (int i = 0; i < array3.Length; i++)
		{
			(string, string, string) tuple2 = array3[i];
			MitsubishiCANECU item4 = new MitsubishiCANECU(request: tuple2.Item1, response: tuple2.Item2, name: tuple2.Item3);
			list.Add(item4);
		}
		return list;
	}
}
