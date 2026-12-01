using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class GM29bitCANECU : BaseCAN29bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public GM29bitCANECU(string name, string requestHeader, string responseHeader)
		: base(name, requestHeader, responseHeader)
	{
		ReadDTCCommands.Clear();
		ReadDTCCommands.Add("19022C");
		ReadDTCCommands.Add("19020C");
		ClearDTCCommands.Clear();
		ClearDTCCommands.Add("04");
		ClearDTCCommands.Add("14FFFF");
		ClearDTCCommands.Add("14FFFFFF");
	}

	private static List<IECU> BuildList()
	{
		return new List<IECU>
		{
			new OBD2Can29bitECU(),
			new GM29bitCANECU("Drive Motor Control Module (DMCM)", "14DA17F1", "142AF117"),
			new GM29bitCANECU("Drive Motor Control Module 2 (DMCM2)", "14DA1DF1", "142AF11D"),
			new GM29bitCANECU("Brake system (BSCM/ABS)", "14DA28F1", "142AF128"),
			new GM29bitCANECU("Rear wheel steering control", "14DA32F1", "142AF132"),
			new GM29bitCANECU("Power steering control module 1 (PSCM1)", "14DA31F1", "142AF131"),
			new GM29bitCANECU("Power steering control module 2 (PSCM2)", "14DA35F1", "142AF135"),
			new GM29bitCANECU("Battery control module (BECM2)", "14DACBF1", "142AF1CB"),
			new GM29bitCANECU("Battery control module 2 (BECM2)", "14DACDF1", "142AF1CD"),
			new GM29bitCANECU("Engine control unit (29 bit)", "14DA11F1", "142AF111"),
			new GM29bitCANECU("Transmission control unit (29 bit)", "14DA18F1", "142AF118"),
			new GM29bitCANECU("Transfer case (29 bit)", "14DA1AF1", "142AF11A"),
			new GM29bitCANECU("CCMA (29 bit)", "14DA13F1", "142AF113"),
			new GM29bitCANECU("ABS (29 bit)", "14DA28F1", "142AF128"),
			new GM29bitCANECU("BCM (29 bit)", "14DA40F1", "142AF140"),
			new GM29bitCANECU("LCM (29 bit)", "14DA41F1", "142AF141"),
			new GM29bitCANECU("DMSM (29 bit)", "14DA6AF1", "142AF16A"),
			new GM29bitCANECU("Front view camera - windshield (29 bit)", "14DABDF1", "142AF1BD"),
			new GM29bitCANECU("Gear shift control module (29 bit)", "14DA46F1", "142AF146"),
			new GM29bitCANECU("Lighting control module (29 bit)", "14DA41F1", "142AF141")
		};
	}
}
