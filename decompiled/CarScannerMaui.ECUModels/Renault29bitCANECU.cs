using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ECUModels;

internal class Renault29bitCANECU : BaseCAN29bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public Renault29bitCANECU(string name, string requestHeader, string responseHeader)
		: base(name, requestHeader, responseHeader)
	{
		Protocol = 7;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "1902AF" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F18A", "Supplier code");
		IdentsASCII.TryAdd("22F194", "Soft version");
		IdentsASCII.TryAdd("22F195", "Version");
		IdentsASCII.TryAdd("22F1A0", "Diag. ver.");
		AddUDSIdents();
	}

	public Renault29bitCANECU(string name, string requestHeader)
		: base(name, requestHeader.Substring(2), CAN29bitHelper.GetPossibleResponseHeader(requestHeader.Substring(2), SharedSettings.Current.BrandForDTC, null))
	{
		Protocol = 7;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "1902AF" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F18A", "Supplier code");
		IdentsASCII.TryAdd("22F194", "Soft version");
		IdentsASCII.TryAdd("22F195", "Version");
		IdentsASCII.TryAdd("22F1A0", "Diag. ver.");
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		return new List<IECU>
		{
			new OBD2Can29bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "17FF00", "1902AF", "1902AC" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF" }
			},
			new Renault29bitCANECU(BaseECU.ECU_ENGINE_NAME + " (29 bit)", "18DA15F1"),
			new Renault29bitCANECU(BaseECU.ECU_TRANSMISSION_NAME + " (29 bit)", "18DA18F1"),
			new Renault29bitCANECU(BaseECU.ECU_ABS_NAME + " (29 bit)", "18DA2DF1"),
			new Renault29bitCANECU("HMD (29 bit)", "18DA60F1"),
			new Renault29bitCANECU("Superviseur-DCDC  (29 bit)", "18DADDF1"),
			new Renault29bitCANECU("ADB-L (29 bit)", "18DA72F2"),
			new Renault29bitCANECU("ADB-R (29 bit)", "18DA73F2"),
			new Renault29bitCANECU("ADB-LCU (29 bit)", "18DA71F2"),
			new Renault29bitCANECU("BAT (29 bit)", "18DA5DF2"),
			new Renault29bitCANECU("BLE VK (29 bit)", "18DAABF2"),
			new Renault29bitCANECU("LIB 12V (29 bit)", "18DA0BF1"),
			new Renault29bitCANECU("BMS Master (29 bit)", "18DA92F1"),
			new Renault29bitCANECU("BSG 48v (29 bit)", "18DA55F1"),
			new Renault29bitCANECU("SSG (29 bit)", "18DA14F2"),
			new Renault29bitCANECU("CHADeMo (29 bit)", "18DAD7F2"),
			new Renault29bitCANECU("GATEWAY (29 bit)", "18DAD0F1"),
			new Renault29bitCANECU("S-GW3 (29 bit)", "18DAD2F1"),
			new Renault29bitCANECU("S-GW4 (29 bit)", "18DAD4F1"),
			new Renault29bitCANECU("BEV - SRVM (29 bit)", "18DA6CF2"),
			new Renault29bitCANECU("SCCM (29 bit)", "18DAA2F2"),
			new Renault29bitCANECU("E-ACT-EBA (29 bit)", "18DAE2F1"),
			new Renault29bitCANECU("EVC-HCM-VCM (29 bit)", "18DADAF1"),
			new Renault29bitCANECU("UDM (29 bit)", "18DAE1F1"),
			new Renault29bitCANECU("HSG-LNG-SSG (29 bit)", "18DAE3F1"),
			new Renault29bitCANECU("INV-ME (29 bit)", "18DADFF1"),
			new Renault29bitCANECU("BCB-OBC (29 bit)", "18DADEF1"),
			new Renault29bitCANECU("LBC2 (29 bit)", "18DADCF1"),
			new Renault29bitCANECU("LBC (HEV) (29 bit)", "18DADBF1"),
			new Renault29bitCANECU("HVAC 2 (29 bit)", "18DA98F1"),
			new Renault29bitCANECU("INV-RE1 (29 bit)", "18DAE5F1"),
			new Renault29bitCANECU("EVAP (29 bit)", "18DAE0F1"),
			new Renault29bitCANECU("GATEWAY (29 bit)", "18DAD2F1"),
			new Renault29bitCANECU("Signal Converter Unit (29 bit)", "18DAD6F2"),
			new Renault29bitCANECU("DMC (29 bit)", "18DA69F2"),
			new Renault29bitCANECU("eCALL (29 bit)", "18DAE5F1"),
			new Renault29bitCANECU("SOW Front Left (29 bit)", "18DA23F2"),
			new Renault29bitCANECU("SOW Front Right (29 bit)", "18DA24F2"),
			new Renault29bitCANECU("SCCM (29 bit)", "18DA28F3"),
			new Renault29bitCANECU("Controlographe (29 bit)", "18DAEEF2")
		}.DistinctBy((IECU iECU) => iECU.RequestHeader).ToList();
	}
}
