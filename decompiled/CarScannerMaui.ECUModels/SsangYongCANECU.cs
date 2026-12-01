using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class SsangYongCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public SsangYongCANECU(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(request, "SsangYong", null);
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1800FF00", "1902AC", "19020E" };
		ClearDTCCommands = new List<string> { "04", "14", "14FF00", "14FFFF", "14FFFFFF" };
		CloseSessionCommands = new List<string>();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[17]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("7C7", "4WD"),
			("7C0", "ABS"),
			("7E2", "EPS"),
			("7D2", "TPMS"),
			("7D3", "SRS"),
			("7C5", "Smart key"),
			("701", "BCM"),
			("730", "MCU"),
			("761", "BMS"),
			("763", "LDC"),
			("764", "OBC"),
			("771", "SBW"),
			("765", "EVCC/EGP"),
			("730", "EPS"),
			("766", "EHVC")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "1902AC", "19020E" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFF", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			SsangYongCANECU item = new SsangYongCANECU(request: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}
}
