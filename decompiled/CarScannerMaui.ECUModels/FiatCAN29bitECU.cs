using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class FiatCAN29bitECU : BaseCAN29bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public FiatCAN29bitECU(string name, string ecuID)
		: base(name, "18DA" + ecuID + "F1", "18DAF1" + ecuID)
	{
		Protocol = 7;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "190208", "19020D", "1800FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
	}

	private static List<IECU> BuildList()
	{
		OBD2Can29bitECU oBD2Can29bitECU = new OBD2Can29bitECU();
		oBD2Can29bitECU.ReadDTCCommands.AddRange(new string[4] { "190208", "190204", "1902AF", "19020D" });
		oBD2Can29bitECU.ClearDTCCommands.Add("14FFFFFF");
		return new List<IECU>
		{
			oBD2Can29bitECU,
			new FiatCAN29bitECU(BaseECU.ECU_ENGINE_NAME, "10"),
			new FiatCAN29bitECU(BaseECU.ECU_TRANSMISSION_NAME, "18"),
			new FiatCAN29bitECU(BaseECU.ECU_ABS_NAME, "28"),
			new FiatCAN29bitECU("BCM", "40"),
			new FiatCAN29bitECU("ACC", "2A"),
			new FiatCAN29bitECU("DTCM", "1A"),
			new FiatCAN29bitECU("FFCM", "31"),
			new FiatCAN29bitECU("ORC/AirBag", "C0"),
			new FiatCAN29bitECU("ESM (Electronic shifter module)", "1F"),
			new FiatCAN29bitECU("IC", "60"),
			new FiatCAN29bitECU("RFH", "C7"),
			new FiatCAN29bitECU("OCM", "58"),
			new FiatCAN29bitECU("AHLM", "71"),
			new FiatCAN29bitECU("DTCM", "1A"),
			new FiatCAN29bitECU("SCCM", "86"),
			new FiatCAN29bitECU("ESL", "C4"),
			new FiatCAN29bitECU("PTU", "1D"),
			new FiatCAN29bitECU("RDM", "1E"),
			new FiatCAN29bitECU("PAM", "A0"),
			new FiatCAN29bitECU("EPS", "30"),
			new FiatCAN29bitECU("EPB", "2B"),
			new FiatCAN29bitECU("RFH", "C7"),
			new FiatCAN29bitECU("DCU (Dosing Control Unit)", "01"),
			new FiatCAN29bitECU("AHCP", "12"),
			new FiatCAN29bitECU("MCPB (Motor Control Processor B)", "15"),
			new FiatCAN29bitECU("BPCM (Battery Pack Control Module)", "44"),
			new FiatCAN29bitECU("HCP (Hybrid Control Processor)", "4B"),
			new FiatCAN29bitECU("APM (Adjustable pedal module)", "4C"),
			new FiatCAN29bitECU("IDCM", "50"),
			new FiatCAN29bitECU("TBM (Telematics Box Module)", "C6"),
			new FiatCAN29bitECU("RF HUB", "C7"),
			new FiatCAN29bitECU("SGW (Security Gateway)", "CB")
		};
	}
}
