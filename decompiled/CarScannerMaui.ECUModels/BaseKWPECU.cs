using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ECUModels;

internal class BaseKWPECU : BaseECU
{
	public string ECUInitSequence { get; set; } = "";

	public bool AddReinitAfter { get; set; }

	public override ELMFormat ELMFormat => ELMFormat.KWP;

	public bool TestIfEcuExists { get; set; }

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		string text = ECUInitSequence;
		foreach (string openSessionCommand in OpenSessionCommands)
		{
			text = text + ";" + openSessionCommand;
		}
		string text2 = "ATSPDEF";
		foreach (string closeSessionCommand in CloseSessionCommands)
		{
			text2 = text2 + closeSessionCommand + ";";
		}
		if (AddReinitAfter)
		{
			text2 += "REINIT;";
		}
		return new OBDRequest(cmd, RequestHeader, text, text2, Repeat: false)
		{
			ELMFormat = ELMFormat.KWP
		};
	}

	public override async Task ReadDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		cancellationToken = token;
		OBDRequest[] array = GetDTCReadRequests();
		if (TestELMDevice)
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			array = new OBDRequest[1] { aTSHTestRequest }.Concat(array).ToArray();
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
		if (!SharedSettings.Current.UseDefaultInit)
		{
			OBDRequest pingRequest = App.OBDReader.GetPingRequest();
			App.OBDReader.ReplaceQueue(pingRequest);
			await App.OBDReader.WaitForCommandQueue();
		}
		cancellationToken = CancellationToken.None;
	}

	public override async Task ClearDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		cancellationToken = token;
		OBDRequest[] array = GetDTCClearRequests();
		bool succcess = false;
		OBDRequest[] array2 = array;
		foreach (OBDRequest request in array2)
		{
			request.ResponseReceived += (OBDRequest req, string response) =>
			{
				string negativeResponseCode = CAN11bitHelper.GetNegativeResponseCode(req, response);
				if ((negativeResponseCode == "0" && response != null && response.Contains(request.ResponseMarker)) || negativeResponseCode == "78")
				{
					succcess = true;
				}
			};
		}
		if (TestELMDevice && !string.IsNullOrEmpty(RequestHeader))
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			array = new OBDRequest[1] { aTSHTestRequest }.Concat(array).ToArray();
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
		if (!SharedSettings.Current.UseDefaultInit)
		{
			OBDRequest pingRequest = App.OBDReader.GetPingRequest();
			App.OBDReader.ReplaceQueue(pingRequest);
			await App.OBDReader.WaitForCommandQueue();
		}
		cancellationToken = CancellationToken.None;
	}

	protected override OBDRequest[] GetDTCReadRequests()
	{
		OBDRequest pingRequest = App.OBDReader.GetPingRequest();
		pingRequest.DoNotDecode = true;
		List<OBDRequest> list = ReadDTCCommands.Select((string cmd) => GetRequestForCommand(cmd)).ToList();
		OBDRequest[] testECUExistsRequest = GetTestECUExistsRequest();
		List<OBDRequest> list2 = new List<OBDRequest>(list.Count + testECUExistsRequest.Length);
		list2.AddRange(testECUExistsRequest);
		foreach (OBDRequest item in list)
		{
			list2.Add(item);
		}
		if (SharedSettings.Current.AlwaysPingECU)
		{
			list2.Add(pingRequest);
		}
		foreach (OBDRequest item2 in list)
		{
			item2.OBDMode = OBDDataReader.OBDModes.ReadDTC;
			item2.CheckLength = false;
			item2.ResponseReceived += DtcReadRequest_ResponseReceived;
			item2.ResponseDecoded += DtcReadRequest_ResponseDecoded1;
		}
		return list2.ToArray();
	}

	private void DtcReadRequest_ResponseDecoded1(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length == 0)
		{
			return;
		}
		ECUExists = true;
		List<DTCItemV2> dtcs = DTCDecoder.DecodeData(request, request.Header, data);
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			bool flag = false;
			foreach (DTCItemV2 dtc in dtcs)
			{
				if (!DTCCollection.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code))
				{
					dtc.LoadDescription();
					dtc.ECU = Name;
					DTCCollection.Add(dtc);
					App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
					flag = true;
				}
			}
			if (flag)
			{
				UpdateCollection();
			}
		});
	}

	private void DtcReadRequest_ResponseReceived(OBDRequest request, string data)
	{
	}

	protected override OBDRequest[] GetTestECUExistsRequest()
	{
		if (!TestIfEcuExists)
		{
			return new OBDRequest[0];
		}
		List<string> list = ((OpenSessionCommands.Count <= 0) ? new List<string> { "3E00" } : OpenSessionCommands);
		List<OBDRequest> test_requests = new List<OBDRequest>(list.Count);
		foreach (string item in list)
		{
			OBDRequest requestForCommand = GetRequestForCommand(item);
			requestForCommand.DoNotDecode = true;
			test_requests.Add(requestForCommand);
			requestForCommand.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (ECUExists)
				{
					App.OBDReader.RemoveFromQueue((OBDRequest item) => test_requests.Contains(item));
				}
				else
				{
					if (!string.IsNullOrEmpty(data))
					{
						data.Contains("NO DATA");
					}
					string text = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (!string.IsNullOrEmpty(ResponseHeader) && data.Contains(ResponseHeader))
					{
						ECUExists = true;
						List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
						queueCopy.RemoveAll((OBDRequest item) => test_requests.Contains(item));
						App.OBDReader.ReplaceQueue(queueCopy);
					}
					else if (text.Contains("7F" + request.Command.Substring(0, 2)))
					{
						ECUExists = true;
						List<OBDRequest> queueCopy2 = App.OBDReader.GetQueueCopy();
						queueCopy2.RemoveAll((OBDRequest item) => test_requests.Contains(item));
						App.OBDReader.ReplaceQueue(queueCopy2);
					}
					else
					{
						try
						{
							int num = int.Parse(request.Command.Substring(0, 2), NumberStyles.HexNumber);
							string value = (num + 64).ToString("X2");
							if (text.Contains(value))
							{
								ECUExists = true;
								List<OBDRequest> queueCopy3 = App.OBDReader.GetQueueCopy();
								queueCopy3.RemoveAll((OBDRequest item) => test_requests.Contains(item));
								App.OBDReader.ReplaceQueue(queueCopy3);
								return;
							}
						}
						catch (Exception)
						{
						}
						if (request == test_requests[test_requests.Count - 1] && !ECUExists)
						{
							List<OBDRequest> queueCopy4 = App.OBDReader.GetQueueCopy();
							queueCopy4.RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header);
							App.OBDReader.ReplaceQueue(queueCopy4);
						}
					}
				}
			};
		}
		return test_requests.ToArray();
	}

	protected override void AddKWP2000Idents()
	{
		IdentsASCII.TryAdd("1A90", "VIN");
		IdentsASCII.TryAdd("1A91", Translate.GetString("PID_1A91"));
		IdentsASCII.TryAdd("1A92", Translate.GetString("PID_1A92"));
		IdentsASCII.TryAdd("1A93", Translate.GetString("PID_1A93"));
		IdentsASCII.TryAdd("1A94", Translate.GetString("PID_1A94"));
		IdentsASCII.TryAdd("1A95", Translate.GetString("PID_1A95"));
		IdentsASCII.TryAdd("1A96", Translate.GetString("PID_1A96"));
		IdentsASCII.TryAdd("1A97", Translate.GetString("PID_1A97"));
		IdentsASCII.TryAdd("1A98", Translate.GetString("PID_1A98"));
		IdentsHEX.TryAdd("1A99", Translate.GetString("PID_1A99"));
	}

	protected override void AddUDSIdents()
	{
	}

	public static List<BaseKWPECU> BuildDetectedECUs()
	{
		List<string> readDTCCommands = new List<string>
		{
			"03", "03", "07", "07", "0A", "1800FF00", "1802FF00", "1802FFFF", "1800FFFF", "18FF00",
			"17FF00", "13FF00", "1902AF", "1902AC", "19028D", "190223", "190278", "190208", "190FAC", "190F8D",
			"190F23", "19D2FF00"
		};
		List<string> clearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF", "140000" };
		string headerFirstByte = "";
		int currentProtocolNumber = App.OBDReader.CurrentProtocolNumber;
		if (currentProtocolNumber > 0 && currentProtocolNumber < 6)
		{
			switch (currentProtocolNumber)
			{
			case 4:
			case 5:
				headerFirstByte = "80";
				break;
			case 3:
				headerFirstByte = "68";
				break;
			case 1:
				headerFirstByte = "61";
				break;
			case 2:
				headerFirstByte = "6C";
				break;
			}
			return App.OBDReader.ECUHeaders.Select((ECUHeader value) => new BaseKWPECU
			{
				Name = $"ECU ID: {value}",
				RequestHeader = $"{headerFirstByte}{value}F1",
				ReadDTCCommands = readDTCCommands,
				ClearDTCCommands = clearDTCCommands
			}).ToList();
		}
		return new List<BaseKWPECU>(0);
	}
}
