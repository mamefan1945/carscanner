using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class LiAutoCAN11bit : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public LiAutoCAN11bit(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(request, "Li Auto", null);
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "19020F" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[45]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E3", "Vehicle Control Unit"),
			("720", "Dashboard"),
			("7C7", "ACCM"),
			("727", "ACM"),
			("7D0", "APIM"),
			("726", "BCM"),
			("6F0", "BCMC/BJB"),
			("7E4", "BECM"),
			("723", "BECMB"),
			("764", "CCM"),
			("7C1", "CMR"),
			("746", "DCDC"),
			("7A2", "DCME"),
			("762", "SCMF"),
			("7B3", "DCMG"),
			("7B4", "DCMH"),
			("740", "DDM"),
			("744", "DSM"),
			("783", "DSP"),
			("7A1", "GFM (FTRM)"),
			("732", "GSM"),
			("716", "GWM"),
			("734", "HCM"),
			("733", "HVAC"),
			("706", "IPMA"),
			("7D1", "OBCC"),
			("765", "OCS"),
			("750", "PACM"),
			("741", "PDM"),
			("730", "PSCM"),
			("737", "RCM"),
			("731", "RFA"),
			("775", "RGTM"),
			("724", "SCCM"),
			("7E2", "SOBDM (BCCM)"),
			("795", "SOBDMB"),
			("7E6", "SOBDMC"),
			("6F2", "SODCMC"),
			("6F3", "SODCMD"),
			("7C4", "SODL"),
			("7C6", "SODR"),
			("754", "TCU"),
			("721", "VDM"),
			("725", "WACM")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "19020F" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			LiAutoCAN11bit item = new LiAutoCAN11bit(request: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}
}
