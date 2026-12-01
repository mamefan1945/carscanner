using System.Collections.Generic;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ECUModels;

internal class LandRoverECUCAN11bit : VolvoCAN11bitECU
{
	public new static IReadOnlyList<IECU> ECUs => BuildList();

	public LandRoverECUCAN11bit(string name, string request, string response, bool ms_can)
		: base(name, request, response, ms_can)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string>();
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "190278", "1800FF00", "1802FF00", "17FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddUDSIdents();
	}

	protected override void AddUDSIdents()
	{
		IdentsASCII.TryAdd("22F180", "Boot software identification");
		IdentsASCII.TryAdd("22F188", "Manufacturer ECU software number");
		IdentsASCII.TryAdd("22F18C", "ECU serial number");
		IdentsASCII.TryAdd("22F190", "VIN");
		IdentsASCII.TryAdd("22F194", "System supplier ECU software number");
		IdentsASCII.TryAdd("22F191", "Manufacturer ECU hardware number");
		if (SharedSettings.Current.ShowExperimental)
		{
			IdentsHEX.TryAdd("22F112", "$F112");
			IdentsHEX.TryAdd("22F113", "$F113");
			IdentsHEX.TryAdd("22F111", "$F111");
			IdentsHEX.TryAdd("22F0E8", "$F0E8");
			IdentsHEX.TryAdd("22F0E9", "$F0E9");
			IdentsHEX.TryAdd("22F0EA", "$F0EA");
			IdentsHEX.TryAdd("22F0EB", "$F0EB");
			IdentsHEX.TryAdd("22F0EE", "$F0EE");
			IdentsHEX.TryAdd("22F0EF", "$F0EF");
			IdentsHEX.TryAdd("22F0F0", "$F0F0");
			IdentsHEX.TryAdd("22F0F5", "$F0F5");
			IdentsHEX.TryAdd("22F0FD", "$F0FD");
			IdentsHEX.TryAdd("22F108", "$F108");
			IdentsHEX.TryAdd("22F10A", "$F10A");
			IdentsHEX.TryAdd("22F120", "$F120");
			IdentsHEX.TryAdd("22F124", "$F124");
			IdentsHEX.TryAdd("22F125", "$F125");
			IdentsHEX.TryAdd("22F126", "$F126");
			IdentsHEX.TryAdd("22F121", "$F121");
			IdentsHEX.TryAdd("22F122", "$F122");
			IdentsHEX.TryAdd("22F123", "$F123");
			IdentsHEX.TryAdd("22F127", "$F127");
			IdentsHEX.TryAdd("22F128", "$F128");
			IdentsHEX.TryAdd("22F12B", "$F12B");
			IdentsHEX.TryAdd("22F18C", "$F18C");
			IdentsHEX.TryAdd("22F1A5", "$F1A5");
			IdentsHEX.TryAdd("22F1A6", "$F1A6");
			IdentsHEX.TryAdd("22F1A9", "$F1A9");
			IdentsHEX.TryAdd("22F1AA", "$F1AA");
			IdentsHEX.TryAdd("22F1AC", "$F1AC");
			IdentsHEX.TryAdd("22FD22", "$FD22");
			IdentsHEX.TryAdd("22FD23", "$FD23");
			IdentsHEX.TryAdd("22E200", "$E200");
		}
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[70]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME),
			("760", BaseECU.ECU_ABS_NAME),
			("7E6", BaseECU.ECU_ABS_NAME),
			("795", "Rear differential"),
			("761", "Transfer case"),
			("792", "Terrain response"),
			("7D3", "Body"),
			("737", "SRS/Airbag"),
			("720", "Dashboard"),
			("726", "BCM"),
			("797", "Steering assist module/SASM"),
			("732", "Gear selection module/GSM"),
			("703", "All wheel drive control module/AWDCM"),
			("433", "All wheel drive control module (B)/AWDB"),
			("751", "TPMS"),
			("706", "Image Processing Module"),
			("710", "Chassis Control Module"),
			("726", "Body Control Module/Gateway Module"),
			("730", "Power Steering Control Module"),
			("731", "Remote function Actuator"),
			("732", "Gear Shift Control Module"),
			("733", "HVAC Control Module"),
			("734", "Headlamp Control Module"),
			("736", "Parking Assist Control Module"),
			("737", "Restraints Control Module"),
			("740", "Driver Door Module"),
			("741", "Passenger Door Module"),
			("742", "Driver Rear Door Module"),
			("743", "Passenger Rear Door Module"),
			("744", "Driver Seat Module"),
			("746", "Rear Electric Power Inverter Converter"),
			("747", "Front Electric Power Inverter Converter"),
			("752", "Occupant Monitoring Model"),
			("753", "Direct Current to Direct Current Converter"),
			("754", "Telematics Control Module"),
			("764", "Adaptative Speed Control Module"),
			("775", "Rear Gate/Trunk Module"),
			("785", "Rear HVAC"),
			("792", "Jaguar Drive Switchpack"),
			("797", "Steering Angle Sensing Module"),
			("7A2", "Interactive Display Module"),
			("7A3", "Passenger Seat Module"),
			("7A4", "Audio Amplifier Module"),
			("7B1", "Camera Module Rear/IPMB"),
			("7B2", "Head-up Display"),
			("7B3", "Infotainment Master Control"),
			("7C3", "Headlight Control Module B"),
			("7C4", "Side Object Detection Control Module - Left"),
			("7C6", "Side Object Detection Control Module - Right"),
			("7E2", "Break Booster Module"),
			("7E4", "Battery Energy Control Module"),
			("7E5", "Battery Charger Control Module"),
			("407", "WDCMB"),
			("4B3", "IGM"),
			("716", "SDLC"),
			("7E3", "HVAC"),
			("7E7", "SGCM (EPICC)"),
			("727", "ACM"),
			("7D0", "APIM"),
			("7D6", "DABM"),
			("7A5", "FCDIM"),
			("7A7", "FCIM"),
			("7A0", "FCIMB"),
			("784", "FEM"),
			("771", "REM"),
			("772", "SPRM"),
			("782", "SRM"),
			("781", "TEL"),
			("707", "TVM")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string>
				{
					"03", "03", "07", "07", "0A", "1902AF", "1902AF", "190278", "1800FF00", "1802FF00",
					"17FF00"
				},
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string possibleResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(item, "Land Rover", null);
			LandRoverECUCAN11bit item3 = new LandRoverECUCAN11bit(item2, item, possibleResponseHeader, ms_can: false);
			list.Add(item3);
		}
		if (App.OBDReader.STCommandsStupported)
		{
			array2 = new (string, string)[20]
			{
				("7A4", "Audio Amplifier Module"),
				("727", "ACM"),
				("7D0", "APIM"),
				("7D6", "DABM"),
				("740", "Driver Door Module"),
				("744", "Driver Seat Module"),
				("7A7", "FCIM"),
				("7A0", "FCIMB"),
				("784", "FEM"),
				("7C3", "Headlight Control Module B"),
				("733", "HVAC Control Module"),
				("7B1", "Camera Module Rear/IPMB"),
				("731", "Remote function Actuator"),
				("736", "Parking Assist Control Module"),
				("741", "Passenger Door Module"),
				("771", "REM"),
				("772", "SPRM"),
				("782", "SRM"),
				("781", "TEL"),
				("707", "TVM")
			};
			for (int i = 0; i < array2.Length; i++)
			{
				(string, string) tuple2 = array2[i];
				string item4 = tuple2.Item1;
				string item5 = tuple2.Item2;
				LandRoverECUCAN11bit item6 = new LandRoverECUCAN11bit(response: CAN11bitHelper.GetPossibleResponseHeader(item4, "Land Rover", null), name: item5 + " (MS-CAN)", request: item4, ms_can: true);
				list.Add(item6);
			}
		}
		return list;
	}
}
