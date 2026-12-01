using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class ChanganCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public ChanganCANECU(string name, string requestHeader, string responseHeader, string openSessionCommand, string readCommand, string clearCommand)
	{
		Name = name;
		RequestHeader = requestHeader;
		ResponseHeader = responseHeader;
		Protocol = 6;
		OpenSessionCommands = new List<string> { openSessionCommand };
		ReadDTCCommands = new List<string>(readCommand.Split(new char[1] { ';' }));
		ClearDTCCommands = new List<string> { clearCommand };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		return new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190278" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			},
			new ChanganCANECU(BaseECU.ECU_ENGINE_NAME, "7E0", "7E8", "1003", "190289;190201;190208;190209", "14FFFFFF"),
			new ChanganCANECU(BaseECU.ECU_TRANSMISSION_NAME, "7E1", "7E9", "1003", "190208;190209", "14FFFFFF"),
			new ChanganCANECU(BaseECU.ECU_ABS_NAME, "780", "788", "1001", "190208;190209", "14FFFFFF"),
			new ChanganCANECU("BCM", "700", "708", "1003", "19020B;190209;190208", "14FFFFFF"),
			new ChanganCANECU("Dashboard/Instruments cluster", "701", "709", "1001", "190209;190208", "14FFFFFF"),
			new ChanganCANECU("Electronic power steering", "785", "78D", "1003", "190209;190208", "14FFFFFF"),
			new ChanganCANECU("Electronic shift lever", "7D1", "7D9", "1001", "190209;190208", "14FFFFFF"),
			new ChanganCANECU("SRS/AirBag", "7F1", "7F9", "1003", "190209;190208", "14FFFFFF"),
			new ChanganCANECU("Transmission electrical oil pump", "7A5", "7AD", "1003", "190209;190208", "14FFFFFF"),
			new ChanganCANECU("Hybrid control unit", "7A0", "7A8", "1003", "190209;190208", "14FFFFFF"),
			new ChanganCANECU("Battery Management System", "7A1", "7A9", "1001", "190202;190208", "14FFFFFF"),
			new ChanganCANECU("SPEU/DPEU", "7E7", "7EF", "1003", "190201;190208", "14FFFFFF"),
			new ChanganCANECU("Rear motor control unit", "7A7", "7AF", "1003", "190201;190208", "14FFFFFF")
		};
	}
}
