using System.Collections.Generic;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class RenaultKWPECU : BaseKWPECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public RenaultKWPECU(string name, string testerAddress, string ecuAddress, string protocol, string[] readCommands = null, string[] openSessionCommands = null)
	{
		if (protocol == "5")
		{
			Name = name + " (KWP fast)";
		}
		else if (protocol == "4")
		{
			Name = name + " (KWP 5baud)";
		}
		else
		{
			Name = name + " (KWP)";
		}
		if (openSessionCommands == null)
		{
			OpenSessionCommands = new List<string>(1) { "10C0" };
		}
		else
		{
			OpenSessionCommands = new List<string>(openSessionCommands);
		}
		if (readCommands == null)
		{
			ReadDTCCommands = new List<string>(1) { "17FF00" };
		}
		else
		{
			ReadDTCCommands = new List<string>(readCommands);
		}
		ClearDTCCommands = new List<string>(1) { "14FF00" };
		ECUInitSequence = $"ATSH81{ecuAddress}{testerAddress};ATSW96;ATIB10;ATSP{protocol};ATFI;";
		AddReinitAfter = true;
	}

	protected override OBDRequest[] GetTestECUExistsRequest()
	{
		return new OBDRequest[0];
	}

	private static IReadOnlyList<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[17]
		{
			(BaseECU.ECU_ENGINE_NAME, "F1", "7A"),
			("Park assist", "F1", "0E"),
			("Electric parking brake", "F1", "0D"),
			("Airbag #2", "F1", "2C"),
			("ACC", "F1", "0B"),
			("Aux. heater", "E9", "8F"),
			("BVA", "F1", "6E"),
			("CAN Adapter", "6B", "00"),
			("Climate", "F1", "29"),
			("ABS #1", "F1", "01"),
			("ABS #2", "D1", "80"),
			("Direction assist", "F1", "04"),
			("AT", "F1", "6E"),
			("UCH", "F1", "26"),
			("Additional unit", "D0", "8F"),
			("HLL DDL", "6D", "8F"),
			("Suspension", "F1", "02")
		};
		List<IECU> list = new List<IECU>(array.Length * 2);
		(string, string, string)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple = array2[i];
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string item3 = tuple.Item3;
			RenaultKWPECU item4 = new RenaultKWPECU(item, item2, item3, "5");
			list.Add(item4);
		}
		array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(string, string, string) tuple2 = array2[i];
			string item5 = tuple2.Item1;
			string item6 = tuple2.Item2;
			string item7 = tuple2.Item3;
			RenaultKWPECU item8 = new RenaultKWPECU(item5, item6, item7, "4");
			list.Add(item8);
		}
		return list;
	}
}
