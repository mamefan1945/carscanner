using System;
using System.Collections.Generic;

namespace CarScannerMaui.ECUModels;

internal class NissanCANECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public NissanCANECU(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "10C0" };
		ReadDTCCommands = new List<string> { "17FF00", "1902AF", "19022B" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00", "14" };
		CloseSessionCommands = new List<string> { "1081" };
		AddUDSIdents();
		AddKWP2000Idents();
		IdentsHEX.TryAdd("2181", "ECU Idents");
		IdentsHEX.TryAdd("2183", "ECU Idents");
		IdentsHEX.TryAdd("2110", "ECU Idents");
		IdentsHEX.TryAdd("21FE", "ECU Idents");
		IdentsHEX.TryAdd("22F1A0", "ECU Idents");
		IdentsHEX.TryAdd("22F190", "ECU Idents");
		IdentsHEX.TryAdd("22F18A", "ECU Idents");
		IdentsHEX.TryAdd("22F194", "ECU Idents");
		IdentsHEX.TryAdd("22F195", "ECU Idents");
		IdentsHEX.TryAdd("22F191", "ECU Idents");
	}

	private static List<IECU> BuildList()
	{
		try
		{
			(string, string, string)[] array = new (string, string, string)[69]
			{
				("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
				("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME),
				("740", "760", BaseECU.ECU_ABS_NAME),
				("752", "772", "SRS/Airbags (11 bit)"),
				("748", "768", "All wheel drive system (AWD/4WD) (11 bit)"),
				("710", "730", "CAN network gateway (11 bit)"),
				("745", "765", "BCM (11 bit)"),
				("743", "763", "Dashboard/Instrument cluster (11 bit)"),
				("718", "738", "Dashboard/Instrument cluster submodule (11 bit)"),
				("75C", "77C", "Adaptive headlights (11 bit)"),
				("701", "721", "Four wheel active steering (11 bit)"),
				("71A", "73A", "Accelerator pedal position sensor (11 bit)"),
				("75D", "77D", "Adaptive cruise control (11 bit)"),
				("7C3", "7C9", "Adaptive cruise control submodule (11 bit)"),
				("74F", "76F", "Automatic driver positioner (11 bit)"),
				("749", "74A", "Active noise control (11 bit)"),
				("759", "779", "Sliding door (left) (11 bit)"),
				("709", "729", "Sliding door (right) (11 bit)"),
				("7B7", "7BA", "All-round vision camera (11 bit)"),
				("795", "7B5", "Blind spot monitor (11 bit)"),
				("798", "794", "Active steering (DAST1) (11 bit)"),
				("781", "7C2", "Active steering (DAST2) (11 bit)"),
				("742", "762", "Active steering (DAST3) (11 bit)"),
				("753", "773", "Active steering (HICAS) (11 bit)"),
				("746", "783", "Telematics (11 bit)"),
				("7A4", "7AC", "Differential lock (11 bit)"),
				("755", "775", "Hill start assist (11 bit)"),
				("790", "791", "Energy management (11 bit)"),
				("6FA", "49F", "Fuel pump (11 bit)"),
				("744", "764", "Heater & air conditioning (11 bit)"),
				("75B", "77B", "Audio amplifier (11 bit)"),
				("78E", "78F", "Multi-function display (11 bit)"),
				("70C", "700", "Chassis (11 bit)"),
				("747", "767", "Multi audio/video control unit (11 bit)"),
				("7E5", "7ED", "Hybrid battery (11 bit)"),
				("79B", "7BB", "Electric vehicle battery (11 bit)"),
				("707", "727", "Lane-keeping assist (11 bit)"),
				("7E3", "7EB", "Motor control (11 bit)"),
				("784", "78C", "EV motor control (11 bit)"),
				("792", "793", "Battery charging (11 bit)"),
				("713", "733", "Rear hatch (11 bit)"),
				("7A1", "7A9", "Mass airflow sensor (11 bit)"),
				("70A", "72A", "Pop-up engine hood for pedestrian protection (11 bit)"),
				("754", "774", "Precrash seatbelt protection (11 bit)"),
				("7D9", "7DB", "Auxiliary heater (11 bit)"),
				("723", "735", "Intelligent brake assist (11 bit)"),
				("74B", "76B", "Convertible top (11 bit)"),
				("704", "724", "Adaptive suspension (11 bit)"),
				("79D", "7BD", "Shift control unit (11 bit)"),
				("73D", "73E", "Blind spot warning (left) (11 bit)"),
				("7D4", "7D5", "Blind spot warning (right) (11 bit)"),
				("7DC", "7DD", "Side magic bumper (11 bit)"),
				("74C", "76C", "Entry / smart key (11 bit)"),
				("74E", "76E", "Sonar (11 bit)"),
				("748", "768", "All wheel drive system (AWD/4WD) (11 bit)"),
				("74D", "76D", "Intelligent power distribution module (IPDM) (11 bit)"),
				("797", "79A", "Vehicle control module (11 bit)"),
				("73F", "761", "Vehicle stability control (11 bit)"),
				("70E", "70F", "e-ACT brake controller (11 bit)"),
				("7CA", "7DA", "Inter-vehicle communication module (11 bit)"),
				("782", "7A2", "Audio amplifier (11 bit)"),
				("799", "7B9", "Hands free (11 bit)"),
				("7E7", "7EF", "Generator control module (11 bit)"),
				("796", "7B6", "Lithium-ion battery controller (11 bit)"),
				("7B0", "7B8", "Electronically controlled brake system (11 bit)"),
				("7E4", "7EC", "HCM (11 bit)"),
				("79C", "7BC", "HAS (11 bit)"),
				("7E6", "7EE", "ADCM (11 bit)"),
				("758", "778", "TPMS (11 bit)")
			};
			List<IECU> list = new List<IECU>
			{
				new OBD2Can11bitECU
				{
					ReadDTCCommands = new List<string>
					{
						"03", "03", "03", "07", "07", "07", "0A", "17FF00", "1902AF", "1902AC",
						"1800FF00", "1802FF00"
					},
					ClearDTCCommands = new List<string> { "04", "04", "04", "14", "14FF00", "14FFFFFF" }
				}
			};
			(string, string, string)[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(string, string, string) tuple = array2[i];
				NissanCANECU item = new NissanCANECU(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
				list.Add(item);
			}
			return list;
		}
		catch (Exception ex)
		{
			throw ex;
		}
	}
}
