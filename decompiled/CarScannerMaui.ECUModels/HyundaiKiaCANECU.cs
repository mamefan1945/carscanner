using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ECUModels;

internal class HyundaiKiaCANECU : BaseCAN11bitECU
{
	public override bool IsSelected
	{
		get
		{
			if (RequestHeader == "7D2" && !SharedSettings.Current.ShowExperimental)
			{
				return false;
			}
			return base.IsSelected;
		}
		set
		{
			base.IsSelected = value;
		}
	}

	public static IReadOnlyList<IECU> ECUs => BuildList();

	public HyundaiKiaCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1003", "1090", "1081" };
		ReadDTCCommands = new List<string> { "190208", "1902AC", "1902AF", "19020D", "1800FF00", "1802FF00" };
		ClearDTCCommands = new List<string> { "14", "14FF00", "14FFFF", "14FFFFFF", "144000", "146000", "142000" };
		CloseSessionCommands = new List<string> { "20", "20" };
		IdentsASCII.TryAdd("22F180", "SW Boot ver.");
		IdentsASCII.TryAdd("22F181", "SW ver.");
		IdentsASCII.TryAdd("22F182", "SW data id.");
		IdentsASCII.TryAdd("22F18C", "ECU serial number");
		IdentsASCII.TryAdd("22F190", "VIN");
		IdentsASCII.TryAdd("22F191", "ECU part. num.");
		IdentsASCII.TryAdd("22F192", "Supplier part. number");
		IdentsASCII.TryAdd("22F195", "Supplier ECU");
		IdentsASCII.TryAdd("22F19C", "Calibration equipment software number");
		IdentsASCII.TryAdd("22F100", "Idents string");
		IdentsASCII.TryAdd("1A8C", "SW Boot ver.");
		IdentsASCII.TryAdd("1A8D", "SW ver.");
		IdentsASCII.TryAdd("1A8E", "Subsystem calibration version");
		IdentsASCII.TryAdd("1A80", "Idents string");
		IdentsASCII.TryAdd("1A91", "Part num.");
		AddUDSIdents();
		AddKWP2000Idents();
		CycleThroughOpenSessionCommands = true;
		if (RequestHeader == "7D2")
		{
			OpenSessionCommands = new List<string> { "1090", "1003", "1081" };
			RemoveOtherRequestsIfUDSReadResponded = true;
		}
	}

	private static List<IECU> BuildList()
	{
		(string, string, string[])[] array = new (string, string, string[])[54]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME, new string[3] { "190209", "19020D", "1800FF00" }),
			("7E7", BaseECU.ECU_ENGINE_NAME + " #2", new string[3] { "190209", "19020D", "1800FF00" }),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME, new string[2] { "19020D", "1800FF00" }),
			("7E2", "Vehicle Motor control unit", null),
			("7E3", "Motor control unit", null),
			("7E4", "Battery management system", null),
			("7E5", "4WD #1 / OnBoard Charger (Hybrid/EV)", null),
			("7E6", "SBW Control unit", null),
			("723", "Seatbelt reminder / Lighting Module", new string[1] { "190208" }),
			("725", "Wireless power charger", null),
			("73E", "Virtual Engine Sound system", null),
			("740", "4WD #2", new string[1] { "1800FF00" }),
			("744", "VCMS", null),
			("751", "Driver seat switch", null),
			("752", "Seat lumbar module", null),
			("755", "Blind spot detection right", null),
			("757", "Haptic steering Warning System", null),
			("760", "AFS", null),
			("770", "Integrated Gateway and power control module", null),
			("771", "Smart junction", null),
			("776", "Head Up Display", null),
			("777", "Power trunk module", null),
			("780", "Multimedia system", null),
			("783", "Amplifier", null),
			("791", "Active Hood system", new string[3] { "1902FA", "1902AC", "18008000" }),
			("793", "Surround monitor view", null),
			("794", "OBC", null),
			("796", "Parking guide system/Rear view monitor", new string[1] { "190208" }),
			("7A0", "BCM/TPMS #2", new string[1] { "190208" }),
			("7A1", "Driver door", null),
			("7A2", "Passenger door", null),
			("7A3", "Electro seats", null),
			("7A4", "Steering wheel/column", null),
			("7A5", "Smart key", new string[1] { "190208" }),
			("7A6", "Multi function switch", null),
			("7A7", "EPS(Electric power steering) #2", null),
			("7B1", "Parking assistance", null),
			("7B3", "HVAC", new string[1] { "190208" }),
			("7B6", "E-Shifter", null),
			("7B7", "Blind spot detection", null),
			("7D0", "Adaptive cruise-control", new string[1] { "190208" }),
			("7D1", BaseECU.ECU_ABS_NAME, new string[4] { "190208", "1902AC", "1800FF00", "18004000" }),
			("7E7", BaseECU.ECU_ABS_NAME + " #2", null),
			("7D3", "Suspension", null),
			("7D2", "SRS/Airbag", new string[6] { "190208", "1902AC", "1860FF00", "1820FF00", "1800FF00", "1802FF00" }),
			("7D4", "EPS (Electric power steering) #1", new string[3] { "190208", "1902AC", "18004000" }),
			("7D5", "Electric parking brake", new string[3] { "190208", "1902AC", "18004000" }),
			("7D6", "TPMS #1", null),
			("7C1", "Pre-safe seat belt", null),
			("7C4", "Lane assistance/Front view camera", null),
			("7C5", "LDC", null),
			("7C7", "ECALL/CUBIS", new string[1] { "190229" }),
			("7C6", "Dashboard", new string[1] { "190208" }),
			("730", "ADAS", null)
		};
		List<IECU> list = new List<IECU>(array.Length + 1)
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "190208", "1902AC", "1902AF", "1800FF00", "1800FF00",
					"1802FF00"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFF", "14FFFFFF" }
			}
		};
		(string, string, string[])[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			(string, string, string[]) tuple = array2[num];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string[] item3 = tuple.Item3;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Hyundai", null);
			HyundaiKiaCANECU hyundaiKiaCANECU = new HyundaiKiaCANECU(item2, item, possibleResponseHeader);
			if (item3 != null)
			{
				hyundaiKiaCANECU.ReadDTCCommands.Clear();
				hyundaiKiaCANECU.ReadDTCCommands.AddRange(item3);
			}
			if (hyundaiKiaCANECU.RequestHeader == "7E0" || hyundaiKiaCANECU.RequestHeader == "7E7")
			{
				hyundaiKiaCANECU.ClearDTCCommands.Insert(0, "04");
			}
			list.Add(hyundaiKiaCANECU);
		}
		list.FirstOrDefault((IECU iECU2) => iECU2.RequestHeader == "7D1")?.ReadDTCCommands.Add("18004000");
		if (!SharedSettings.Current.ShowExperimental)
		{
			IECU iECU = list.FirstOrDefault((IECU iECU2) => iECU2.RequestHeader == "7D2");
			if (iECU != null)
			{
				iECU.Name = iECU.Name + " (" + Translate.GetString("dtc_ToSelectThisItemTurnOnExperimental") + $"{Translate.GetString("main_btnSettings")}->{Translate.GetString("settingsRoot_Info")}->{Translate.GetString("settingsInfo_ShowExperimentalFeatures")})";
			}
		}
		return list;
	}

	public override async Task ClearDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		await base.ClearDTCAsync(otherECUs, badELMDetectedCallback, token);
	}
}
