using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class HondaECU29bit : BaseCAN29bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public HondaECU29bit(string name, string ecuID)
		: base(name, "18DA" + ecuID + "F1", "")
	{
		Protocol = 7;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "190208", "190204" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "A410", "14" };
		CloseSessionCommands = new List<string>();
	}

	private static List<IECU> BuildList()
	{
		OBD2Can29bitECU oBD2Can29bitECU = new OBD2Can29bitECU();
		oBD2Can29bitECU.ReadDTCCommands.AddRange(new string[3] { "190208", "190204", "1902AF" });
		oBD2Can29bitECU.ClearDTCCommands.Add("14FFFFFF");
		return new List<IECU>
		{
			oBD2Can29bitECU,
			new HondaECU29bit("Engine #1", "0E"),
			new HondaECU29bit("Engine #2", "10"),
			new HondaECU29bit("Engine #3", "11"),
			new HondaECU29bit("ABS", "28"),
			new HondaECU29bit("AT/CVT #1", "1D"),
			new HondaECU29bit("AT/CVT #2", "18"),
			new HondaECU29bit("SRS", "53"),
			new HondaECU29bit("EPS", "30"),
			new HondaECU29bit("Hybrid", "01"),
			new HondaECU29bit("FCV", "07"),
			new HondaECU29bit("Active suspension", "3A"),
			new HondaECU29bit("AWD/4WD", "25")
		};
	}
}
