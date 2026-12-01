using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class ToyotaCAN29Bit : BaseCAN29bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public ToyotaCAN29Bit(string name, string requestHeader)
		: base(name, requestHeader, CAN29bitHelper.GetPossibleResponseHeader(requestHeader.Substring(2), "Toyota", null))
	{
		Protocol = 7;
		OpenSessionCommands = new List<string> { "3E00" };
		ReadDTCCommands = new List<string> { "19020D", "190209" };
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	private static List<IECU> BuildList()
	{
		int num = 34;
		List<IECU> list = new List<IECU>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<IECU> span = CollectionsMarshal.AsSpan(list);
		span[0] = new Renault29bitCANECU(BaseECU.ECU_ENGINE_NAME + " (29 bit)", "18DA00E0");
		span[1] = new Renault29bitCANECU("HV/EV (29 bit)", "18DA5AE0");
		span[2] = new Renault29bitCANECU("Brake Booster (29 bit)", "18DA0CE0");
		span[3] = new Renault29bitCANECU("Brakes/EPB (29 bit)", "18DA0BE0");
		span[4] = new Renault29bitCANECU("SRS/AirBag (29 bit)", "18DA58E0");
		span[5] = new Renault29bitCANECU("Meter (29 bit)", "18DA17E0");
		span[6] = new Renault29bitCANECU("TPMS (29 bit)", "18DA76E0");
		span[7] = new Renault29bitCANECU("Integrated body 2 (29 bit)", "18DA72E0");
		span[8] = new Renault29bitCANECU("Integrated body 1 (29 bit)", "18DA71E0");
		span[9] = new Renault29bitCANECU("A/C / HVAC (29 bit)", "18DA98E0");
		span[10] = new Renault29bitCANECU("Motor A (29 bit)", "18DA5BE0");
		span[11] = new Renault29bitCANECU("Motor B (29 bit)", "18DA5CE0");
		span[12] = new Renault29bitCANECU("Acoustic alert system (29 bit)", "18DA8BE0");
		span[13] = new Renault29bitCANECU("Navigation (29 bit)", "18DA1CE0");
		span[14] = new Renault29bitCANECU("Telematics (29 bit)", "18DA2BE0");
		span[15] = new Renault29bitCANECU("Sub battery system (29 bit)", "18DA61E0");
		span[16] = new Renault29bitCANECU("Digital key (29 bit)", "18DA77E0");
		span[17] = new Renault29bitCANECU("Smart key (29 bit)", "18DA1DE0");
		span[18] = new Renault29bitCANECU("Headlamp leveling (29 bit)", "18DA80E0");
		span[19] = new Renault29bitCANECU("Right Headlamp control (29 bit)", "18DA7FE0");
		span[20] = new Renault29bitCANECU("Left Headlamp control (29 bit)", "18DA42E0");
		span[21] = new Renault29bitCANECU("Driver seat (29 bit)", "18DA4FE0");
		span[22] = new Renault29bitCANECU("Back door (29 bit)", "18DA7EE0");
		span[23] = new Renault29bitCANECU("Left rear side radar (29 bit)", "18DA83E0");
		span[24] = new Renault29bitCANECU("Right rear side radar (29 bit)", "18DA82E0");
		span[25] = new Renault29bitCANECU("Left front side radar (29 bit)", "18DA85E0");
		span[26] = new Renault29bitCANECU("Right front side radar (29 bit)", "18DA84E0");
		span[27] = new Renault29bitCANECU("Front radar (29 bit)", "18DA70E0");
		span[28] = new Renault29bitCANECU("ADAS Domain controller (29 bit)", "18DA75E0");
		span[29] = new Renault29bitCANECU("EMPS (29 bit)", "18DA13E0");
		span[30] = new Renault29bitCANECU("HV Battery (29 bit)", "18DA62E0");
		span[31] = new Renault29bitCANECU("Shift-by-Wire B (29 bit)", "18DA06E0");
		span[32] = new Renault29bitCANECU("Shift-by-Wire A (29 bit)", "18DA05E0");
		span[33] = new Renault29bitCANECU("Plug-in control (29 bit)", "18DA49E0");
		return list.DistinctBy((IECU iECU) => iECU.RequestHeader).ToList();
	}
}
