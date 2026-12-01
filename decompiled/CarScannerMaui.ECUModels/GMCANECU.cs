using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.ECUModels;

internal class GMCANECU : BaseCAN11bitECU
{
	private string ATCM = "4FF";

	private string ATCF = "";

	public static IReadOnlyList<IECU> ECUs => BuildList();

	public GMCANECU(string name, string request)
	{
		Name = name;
		RequestHeader = request;
		ResponseHeader = "";
		Protocol = 6;
		OpenSessionCommands = new List<string>(0);
		ReadDTCCommands = new List<string> { "1800FF00", "1902AC", "19D2FF00", "A98102F", "A98112F", "A98118F", "A9815AF", "1201" };
		ClearDTCCommands = new List<string> { "04", "04", "14FFFFFF", "14FF00", "14", "14FFFF" };
		CloseSessionCommands = new List<string>();
		AddKWP2000Idents();
		AddUDSIdents();
		if (RequestHeader.StartsWith("7"))
		{
			ATCF = "4" + ((int.Parse(RequestHeader, NumberStyles.HexNumber) + 8) & 0xFF).ToString("X2");
		}
		if (RequestHeader.StartsWith("2"))
		{
			ATCF = "4" + RequestHeader.Substring(1, 2);
		}
	}

	private static List<IECU> BuildList()
	{
		(string, string)[] array = new (string, string)[14]
		{
			("7E0", BaseECU.ECU_ENGINE_NAME),
			("7E1", BaseECU.ECU_TRANSMISSION_NAME + " #1"),
			("7E2", BaseECU.ECU_TRANSMISSION_NAME + " #2"),
			("241", "BCM"),
			("242", "EPS / TDM"),
			("243", "ABS/EBCM/ESC"),
			("244", "EHU (Entertainment Head Unit)"),
			("246", "SIC"),
			("247", "SDC/SRS"),
			("249", "AHL/AFL"),
			("24B", "Continuous Damping Control"),
			("24C", "Intruments cluster/Dashboard"),
			("251", "HVAC (Heater, ventilation, A/C)"),
			("254", "Parking brake")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "1902AF", "1800FF00", "1802FF00", "1201" },
				ClearDTCCommands = new List<string> { "04", "04", "04", "14FFFFFF", "14", "14FF00" }
			}
		};
		(string, string)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			(string, string) tuple = array2[num];
			GMCANECU item = new GMCANECU(request: tuple.Item1, name: tuple.Item2);
			list.Add(item);
		}
		return list;
	}

	protected override OBDRequest[] GetDTCReadRequests()
	{
		List<OBDRequest> list = base.GetDTCReadRequests().ToList();
		OBDRequest[] array = list.Where((OBDRequest oBDRequest2) => oBDRequest2.Command.StartsWith("A981")).ToArray();
		foreach (OBDRequest oBDRequest in array)
		{
			oBDRequest.BeforeCommands = oBDRequest.BeforeCommands.Concat(new string[1] { "ATCAF0" }).ToArray();
			oBDRequest.AfterCommands = oBDRequest.AfterCommands.Concat(new string[1] { "ATCAF1" }).ToArray();
			oBDRequest.ResponseDecoded -= DtcReadRequest_ResponseDecoded;
			oBDRequest.ResponseReceived -= DecodeA981;
			oBDRequest.ResponseReceived += DecodeA981;
			oBDRequest.Command = "03" + oBDRequest.Command;
		}
		return list.ToArray();
	}

	private void DecodeA981(OBDRequest request, string data)
	{
		if (string.IsNullOrEmpty(data) || data.Contains("NO DATA"))
		{
			return;
		}
		string[] array = (from text3 in OBDDataReader.FilterHexAndNewLineOnly(data).Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
			where text3.Length > 3
			select text3).ToArray();
		foreach (string text in array)
		{
			string responseHeader = text.Substring(0, 3);
			string text2 = text.Substring(3);
			if (!text2.StartsWith("81"))
			{
				continue;
			}
			byte[] data2 = BitHelpers.ConvertHexToBytesX(text2);
			DTCItemV2 dtc = DTCDecoder.DecodeGMA981(data2, request, request.Header);
			if (dtc == null)
			{
				continue;
			}
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				bool flag = false;
				if (DTCCollection.ToArray().FirstOrDefault((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code && dTCItemV.Payload == dtc.Payload) == null)
				{
					dtc.LoadDescription();
					dtc.ECU = Name;
					DTCCollection.Add(dtc);
					App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
					flag = true;
				}
				if (flag)
				{
					UpdateCollection();
				}
			});
		}
	}

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		OBDRequest requestForCommand = base.GetRequestForCommand(cmd);
		requestForCommand.BeforeCommands = requestForCommand.BeforeCommands.Concat(new string[2]
		{
			"ATCF" + ATCF,
			"ATCM" + ATCM
		}).ToArray();
		requestForCommand.AfterCommands = requestForCommand.AfterCommands.Concat(new string[1] { "ATAR" }).ToArray();
		return requestForCommand;
	}
}
