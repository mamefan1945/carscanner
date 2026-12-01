using System;
using System.Collections.Generic;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class CitroenPeugeotCAN11bit : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public CitroenPeugeotCAN11bit(string name, string request, string response)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "81", "10C0" };
		ReadDTCCommands = new List<string> { "17FF00", "17FFFF", "1902AF", "1902AC" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00" };
		CloseSessionCommands = new List<string> { "82" };
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[23]
		{
			("6A8", "6C8", BaseECU.ECU_ENGINE_NAME + "#2"),
			("6A9", "6C9", BaseECU.ECU_TRANSMISSION_NAME + "#2"),
			("6A8", "688", BaseECU.ECU_ENGINE_NAME + "#3"),
			("6A9", "689", BaseECU.ECU_TRANSMISSION_NAME + "#3 / BSI"),
			("6A8", "688", BaseECU.ECU_ENGINE_NAME + "#4"),
			("744", "644", "SRS/Airbag"),
			("6C1", "601", "Additional system"),
			("765", "665", "Display"),
			("760", "660", "Radio"),
			("752", "652", "BSI"),
			("742", "642", "Comfort"),
			("6B5", "695", "Power steering"),
			("6AD", "68D", "ABS"),
			("745", "765", "LCE / Key reader"),
			("75D", "65D", "Parking"),
			("77B", "67B", "Multifunction Facade (car radio + gps)"),
			("747", "647", "BSM / Engine relay unit"),
			("76D", "66D", "Climate"),
			("75F", "65F", "Dashboard"),
			("6C8", "628", "Steering wheel controls"),
			("6BC", "69C", "Voltage maintenance device / DMT"),
			("6AF", "68F", "TPMS"),
			("764", "664", "Telematics / Navigation")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "17FF00", "1902AF", "1902AC" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF" }
			}
		};
		OBD2Can11bitECU item = new OBD2Can11bitECU
		{
			ReadDTCCommands = new List<string> { "17FF00", "1902AF", "1902AF", "17FFFF" },
			ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00" },
			OpenSessionCommands = new List<string> { "81", "10C0" },
			CloseSessionCommands = new List<string>(),
			Protocol = 6,
			RequestHeader = "7E0",
			ResponseHeader = "7E8",
			Name = BaseECU.ECU_ENGINE_NAME + "#1"
		};
		list.Add(item);
		OBD2Can11bitECU item2 = new OBD2Can11bitECU
		{
			ReadDTCCommands = new List<string> { "17FF00", "1902AF", "1902AF" },
			ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00" },
			OpenSessionCommands = new List<string> { "81", "10C0" },
			CloseSessionCommands = new List<string>(),
			Protocol = 6,
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			Name = BaseECU.ECU_TRANSMISSION_NAME + "#1"
		};
		list.Add(item2);
		(string, string, string)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			(string, string, string) tuple = array2[num];
			CitroenPeugeotCAN11bit item3 = new CitroenPeugeotCAN11bit(request: tuple.Item1, response: tuple.Item2, name: tuple.Item3);
			list.Add(item3);
		}
		return list;
	}

	protected override OBDRequest[] GetDTCClearRequests()
	{
		OBDRequest requestForCommand = GetRequestForCommand("21CF00");
		OBDRequest writePostDataReq = GetRequestForCommand("34CF00");
		requestForCommand.ResponseReceived += (OBDRequest req, string data) =>
		{
			if (data == null || data == "" || data.Contains("NO DATA"))
			{
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.Remove(writePostDataReq);
				App.OBDReader.ReplaceQueue(queueCopy);
			}
			else if (!OBDDataReader.FilterHexAndNewLineOnly(data).Contains(req.ResponseMarker))
			{
				List<OBDRequest> queueCopy2 = App.OBDReader.GetQueueCopy();
				queueCopy2.Remove(writePostDataReq);
				App.OBDReader.ReplaceQueue(queueCopy2);
			}
			else
			{
				DateTime nowSafe = DateTimeNowHelper.NowSafe;
				int num = nowSafe.Year % 100;
				writePostDataReq.Command = "34CF00000009000000" + nowSafe.Day.ToString("X2") + nowSafe.Month.ToString("X2") + num.ToString("X2") + "000010FFDF";
			}
		};
		List<OBDRequest> list = new List<OBDRequest>();
		list.Add(requestForCommand);
		list.Add(writePostDataReq);
		list.AddRange(base.GetDTCClearRequests());
		return list.ToArray();
	}
}
