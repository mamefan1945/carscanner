using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class DelphiKWP_ECU : BaseKWPECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public DelphiKWP_ECU(string name, string header)
	{
		Name = name;
		Protocol = 5;
		OpenSessionCommands = new List<string>(0);
		ReadDTCCommands = new List<string> { "18000000", "1800FF00" };
		ClearDTCCommands = new List<string> { "14FF00" };
		RequestHeader = header;
		AddKWP2000Idents();
	}

	protected override OBDRequest[] GetTestECUExistsRequest()
	{
		return new OBDRequest[0];
	}

	private static IReadOnlyList<IECU> BuildList()
	{
		return new List<IECU>
		{
			new DelphiKWP_ECU("Delphi ECU", "8411F1")
		};
	}
}
