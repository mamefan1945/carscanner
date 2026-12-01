using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class LandRover29BitCANECU : BaseCAN29bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public override bool ECUExists
	{
		get
		{
			if (RequestHeader == "18DA18F1" || RequestHeader == "DA18F1")
			{
				return true;
			}
			return base.ECUExists;
		}
		protected set
		{
			base.ECUExists = value;
		}
	}

	public LandRover29BitCANECU(string name, string requestHeader)
		: base(name, requestHeader, requestHeader.Substring(0, 4) + requestHeader.Substring(6, 2) + requestHeader.Substring(4, 2))
	{
		Name = name;
		Protocol = 7;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		return new List<IECU>
		{
			new OBD2Can29bitECU(),
			new LandRover29BitCANECU("PCM", "18DA10F1"),
			new LandRover29BitCANECU("TCM", "18DA18F1"),
			new LandRover29BitCANECU("RCM", "18DA58F1"),
			new LandRover29BitCANECU("IPC", "18DA60F1"),
			new LandRover29BitCANECU("TCCM", "18DA19F1"),
			new LandRover29BitCANECU("ATCM", "18DA1CF1"),
			new LandRover29BitCANECU("SCM", "18DA15F1"),
			new LandRover29BitCANECU("FLM", "18DA70F1"),
			new LandRover29BitCANECU("PBM", "18DA2AF1"),
			new LandRover29BitCANECU("RDCM", "18DA1AF1"),
			new LandRover29BitCANECU("RLM", "18DA2BF1"),
			new LandRover29BitCANECU("SASM", "18DA32F1"),
			new LandRover29BitCANECU("VDM", "18DA20F1")
		};
	}
}
