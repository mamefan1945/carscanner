using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class VolvoCAN11bitECU : BaseCAN11bitECU
{
	public readonly bool MS_CAN;

	public static IReadOnlyList<IECU> ECUs => BuildList();

	public VolvoCAN11bitECU(string name, string request, string response, bool ms_can)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		MS_CAN = ms_can;
		ReadDTCCommands = new List<string> { "1902AF", "19028D" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		OBDRequest requestForCommand = base.GetRequestForCommand(cmd);
		if (MS_CAN)
		{
			List<string> list = requestForCommand.BeforeCommands.ToList();
			list.RemoveAll((string text) => text.StartsWith("ATSP"));
			list.Add("STP53");
			requestForCommand.BeforeCommands = list.ToArray();
			List<string> list2 = requestForCommand.AfterCommands.ToList();
			list2.Add("ATSP6");
			requestForCommand.AfterCommands = list2.ToArray();
		}
		return requestForCommand;
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[22]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("7E7", "RDCM"),
			("793", "CVM"),
			("795", "4WD/HALDEX"),
			("726", "CEM"),
			("760", "BCM"),
			("737", "SRS (HS-CAN)"),
			("736", "PAM"),
			("764", "FSM"),
			("794", "PPM"),
			("720", "DIM (HS-CAN)"),
			("756", "PBM"),
			("797", "SAS"),
			("730", "PSCM"),
			("7C7", "ACCM"),
			("746", "DCDC"),
			("753", "OBC"),
			("7E4", "BECM"),
			("745", "ISC/ERAD"),
			("747", "ISG"),
			("727", "IAM (HS)")
		};
		(string, string)[] array2 = new (string, string)[19]
		{
			("737", "SRS"),
			("720", "DIM"),
			("731", "KVM"),
			("7C4", "SODL"),
			("7C6", "SODR"),
			("7C1", "PAC"),
			("7A4", "AUD"),
			("727", "IAM"),
			("7D6", "DABM"),
			("707", "TVM"),
			("784", "ICM"),
			("754", "PHM"),
			("740", "DDM"),
			("741", "PDM"),
			("744", "PSM"),
			("733", "CCM"),
			("7E3", "CPM"),
			("791", "TRM"),
			("775", "TAILGATE")
		};
		List<IECU> list = new List<IECU>();
		OBD2Can11bitECU oBD2Can11bitECU = new OBD2Can11bitECU();
		oBD2Can11bitECU.ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190FAC" };
		oBD2Can11bitECU.ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" };
		list.Add(oBD2Can11bitECU);
		(string, string)[] array3 = array;
		for (int num = 0; num < array3.Length; num++)
		{
			(string, string) tuple = array3[num];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Volvo", null);
			VolvoCAN11bitECU item3 = new VolvoCAN11bitECU("[P3/VEA] " + item2, item, possibleResponseHeader, ms_can: false);
			list.Add(item3);
		}
		if (App.OBDReader.STCommandsStupported)
		{
			array3 = array2;
			for (int num = 0; num < array3.Length; num++)
			{
				(string, string) tuple2 = array3[num];
				string item4 = tuple2.Item1;
				string item5 = tuple2.Item2;
				string possibleResponseHeader2 = CAN11bitHelper.GetPossibleResponseHeader(item4, "Volvo", null);
				VolvoCAN11bitECU item6 = new VolvoCAN11bitECU("[P3/VEA] " + item5 + " (MS-CAN)", item4, possibleResponseHeader2, ms_can: true);
				list.Add(item6);
			}
		}
		return list;
	}
}
