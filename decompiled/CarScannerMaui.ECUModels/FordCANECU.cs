using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class FordCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public FordCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "190223", "190278", "1800FF00", "1802FF00", "18FF00", "17FF00", "13FF00" };
		ClearDTCCommands = new List<string> { "14", "14FF00", "14FFFF", "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F113", "Assembly ver.");
		IdentsASCII.TryAdd("22F188", "ECU Software Number.");
		DefaultTestEcuExistsCommands.Add("220200");
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[47]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("760", "ABS/ESP"),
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
			("725", "WACM"),
			("703", "AWD")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190223", "190278",
					"1800FF00"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Ford", null);
			FordCANECU item3 = new FordCANECU(item2, item, possibleResponseHeader);
			list.Add(item3);
		}
		return list;
	}
}
