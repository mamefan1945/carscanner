using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class BydCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public BydCANECU(string name, int request, string openSession = "1001", string[] readDTCCommands = null, string[] clearDTCCommands = null)
	{
		Name = name;
		RequestHeader = request.ToString("X3");
		ResponseHeader = (request + 8).ToString("X3");
		Protocol = 6;
		OpenSessionCommands = new List<string>(1) { openSession };
		if (readDTCCommands == null)
		{
			ReadDTCCommands = new List<string> { "190209", "180000FF" };
		}
		else
		{
			ReadDTCCommands = new List<string>(readDTCCommands);
		}
		if (clearDTCCommands == null)
		{
			ClearDTCCommands = new List<string>(4) { "14FFFFFF", "1400FF" };
		}
		else
		{
			ClearDTCCommands = new List<string>(clearDTCCommands);
		}
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		string text = "14FFFFFF";
		string text2 = "190209";
		string text3 = "1902FF";
		string text4 = "1901C9";
		string text5 = "1902C9";
		string text6 = "180000FF";
		string text7 = "1400FF";
		string text8 = "19FF";
		_ = new (string, string)[2]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME)
		};
		List<IECU> list = new List<IECU>(100);
		OBD2Can11bitECU oBD2Can11bitECU = new OBD2Can11bitECU();
		oBD2Can11bitECU.ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "190223", "190278" };
		oBD2Can11bitECU.ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" };
		list.Add(oBD2Can11bitECU);
		list.Add(new BydCANECU("ECM", 2016, "1001", new string[4] { text2, text8, "190109", text6 }, new string[2] { text, text7 }));
		list.Add(new BydCANECU("TCM", 2017, "1001", new string[2] { text2, "1800FFFFFF" }, new string[2] { text, text7 }));
		list.Add(new BydCANECU("BPCM", 1792));
		list.Add(new BydCANECU("IPA", 1793));
		list.Add(new BydCANECU("DCVDM", 1794));
		list.Add(new BydCANECU("MPC", 1796));
		list.Add(new BydCANECU("Green clean PM2.5", 1797));
		list.Add(new BydCANECU("DHCUYQ FR door handle", 1798));
		list.Add(new BydCANECU("EPB", 1808, "1001", new string[2] { text5, text4 }));
		list.Add(new BydCANECU("SWS", 1809));
		list.Add(new BydCANECU("MSRF", 1811));
		list.Add(new BydCANECU("RCP", 1812));
		list.Add(new BydCANECU("SWAS", 1813));
		list.Add(new BydCANECU("IBCMB1", 1824));
		list.Add(new BydCANECU("RL_L/TL_L/TL_R/CIL", 1825));
		list.Add(new BydCANECU("INS", 1827));
		list.Add(new BydCANECU("DHCUZH RL door handle", 1828));
		list.Add(new BydCANECU("CS", 1829));
		list.Add(new BydCANECU("DMCU/SRM/WLMRL/WLMRR/SSM", 1830));
		list.Add(new BydCANECU("DMCU", 1838));
		list.Add(new BydCANECU("ECL", 1841, "1001", new string[2] { text2, text6 }, new string[2] { text, text7 }));
		list.Add(new BydCANECU("DHCUZQ FL door handle", 1842));
		list.Add(new BydCANECU("Wireless charging", 1843));
		list.Add(new BydCANECU("PAS", 1845));
		list.Add(new BydCANECU("ACM/PAL", 1847));
		list.Add(new BydCANECU("Multimedia", 1857));
		list.Add(new BydCANECU("MSRZ", 1858));
		list.Add(new BydCANECU("VCU", 1859));
		list.Add(new BydCANECU("RHP", 1862));
		list.Add(new BydCANECU("DCU_FL", 1863));
		list.Add(new BydCANECU("SMRL/SMRR/SECU_D", 1872));
		list.Add(new BydCANECU("AMP", 1873));
		list.Add(new BydCANECU("DCU_FR", 1874));
		list.Add(new BydCANECU("TPMS", 1876));
		list.Add(new BydCANECU("M_P2", 1878));
		list.Add(new BydCANECU("LBMS", 1890));
		list.Add(new BydCANECU("Battery heater", 1891));
		list.Add(new BydCANECU("PTC", 1894));
		list.Add(new BydCANECU("FL_L/FMPL", 1904));
		list.Add(new BydCANECU("FL_R", 1905));
		list.Add(new BydCANECU("FV/FVC", 1907));
		list.Add(new BydCANECU("Radio", 1908));
		list.Add(new BydCANECU("MCU/Front drive MCU/EDCM/VTOG_DSP2", 1920));
		list.Add(new BydCANECU("BMS", 1921));
		list.Add(new BydCANECU("ABS/ESC/IPB", 1922, "1001", new string[1] { text3 }));
		list.Add(new BydCANECU("EPS", 1923));
		list.Add(new BydCANECU("MCU/Rear drive MCU", 1925));
		list.Add(new BydCANECU("Gear position actuator", 1927));
		list.Add(new BydCANECU("Gateway", 1938));
		list.Add(new BydCANECU("DC-DC", 1939));
		list.Add(new BydCANECU("PH", 1940));
		list.Add(new BydCANECU("CDU", 1943));
		list.Add(new BydCANECU("Volume knob", 1953));
		list.Add(new BydCANECU("VTOG_C/VTOG_D/VTOG_M", 1962));
		list.Add(new BydCANECU("4G", 1955));
		list.Add(new BydCANECU("SCPA", 1959));
		list.Add(new BydCANECU("ACC", 1971));
		list.Add(new BydCANECU("BCC", 1972));
		list.Add(new BydCANECU("SECU_P", 1973));
		list.Add(new BydCANECU("AVAS", 1974));
		list.Add(new BydCANECU("ACC", 1979));
		list.Add(new BydCANECU("BDECU", 1986));
		list.Add(new BydCANECU("Blind spot monitoring", 1986));
		list.Add(new BydCANECU("DHCUYH RR door handle", 1987));
		list.Add(new BydCANECU("ACCP", 1990));
		list.Add(new BydCANECU("PTECU", 1991));
		list.Add(new BydCANECU("VTDR", 2001));
		list.Add(new BydCANECU("SECU_RL", 2002));
		list.Add(new BydCANECU("Blind spot distribution", 2004));
		list.Add(new BydCANECU("NCM/Smart Entry", 2006));
		list.Add(new BydCANECU("SRS", 2033, "1001", new string[2] { text2, text6 }, new string[2] { text, text7 }));
		list.Add(new BydCANECU("FMRR", 2034));
		return list;
	}
}
