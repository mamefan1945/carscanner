using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Coding.DB.Renault;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ECUModels;

internal class RenaultDaciaCAN11bitECU : BaseCAN11bitECU
{
	public static IReadOnlyList<IECU> ECUs => BuildList();

	public RenaultDaciaCAN11bitECU(string name, string request, string response)
	{
		Name = name + " (11 bit)";
		RequestHeader = request;
		ResponseHeader = response;
		Protocol = 6;
		OpenSessionCommands = new List<string> { "10C0" };
		ReadDTCCommands = new List<string> { "1902AF", "1902AC", "17FF00" };
		ClearDTCCommands = new List<string> { "14FFFFFF", "14FF00" };
		CloseSessionCommands = new List<string>();
		IdentsASCII.TryAdd("22F18A", "Supplier code");
		IdentsASCII.TryAdd("22F194", "Soft version");
		IdentsASCII.TryAdd("22F195", "Version");
		IdentsASCII.TryAdd("22F1A0", "Diag. ver.");
		IdentsHEX.TryAdd("2180", "ECU Ident");
		AddUDSIdents();
		AddKWP2000Idents();
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[24]
		{
			("7E0", "7E8", BaseECU.ECU_ENGINE_NAME),
			("7E1", "7E9", BaseECU.ECU_TRANSMISSION_NAME),
			("740", "760", BaseECU.ECU_ABS_NAME),
			("752", "772", "SRS/Airbags"),
			("742", "762", "Power steering"),
			("743", "763", "Dashboard/Instrument cluster"),
			("744", "764", "Heater & air conditioning"),
			("745", "765", "BCM"),
			("748", "768", "All wheel drive system (AWD/4WD)"),
			("74D", "76D", "EMM"),
			("74E", "76E", "Sonar"),
			("710", "730", "CAN network gateway"),
			("755", "775", "Hill start assist"),
			("799", "7B9", "Key hands free"),
			("747", "767", "Multimedia system"),
			("7CA", "7DA", "Emergency Call and Communication Module"),
			("75D", "77D", "Front radar"),
			("756", "776", "DC-DC"),
			("712", "732", "Radio"),
			("79B", "7BB", "BMS"),
			("7E4", "7EC", "EVC"),
			("75A", "77E", "PEB"),
			("796", "7B6", "LBC2"),
			("758", "778", "TPMS")
		};
		List<IECU> list = new List<IECU>
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902A7", "1902AC", "17FF00" },
				ClearDTCCommands = new List<string> { "04", "04", "14", "14FF00", "14FFFFFF" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			(string, string, string) tuple = array2[num];
			string item = tuple.Item1;
			RenaultDaciaCAN11bitECU renaultDaciaCAN11bitECU = new RenaultDaciaCAN11bitECU(response: tuple.Item2, name: tuple.Item3, request: item);
			list.Add(renaultDaciaCAN11bitECU);
			if (item == "740")
			{
				renaultDaciaCAN11bitECU.CloseSessionCommands = new List<string>(1) { "1081" };
				renaultDaciaCAN11bitECU.ClearDTCCommands.Insert(0, "14FFFFFF");
				renaultDaciaCAN11bitECU.ClearDTCCommands.Add("14FF00");
			}
		}
		return list;
	}

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		OBDRequest requestForCommand = base.GetRequestForCommand(cmd);
		if (requestForCommand.Header == "740")
		{
			List<string> list = requestForCommand.BeforeCommands.ToList();
			List<string> list2 = requestForCommand.AfterCommands.ToList();
			list.Add("ATSTFF");
			list2.Add("ATST" + SharedSettings.Current.GetATST());
			requestForCommand.BeforeCommands = list.ToArray();
			requestForCommand.AfterCommands = list2.ToArray();
		}
		return requestForCommand;
	}

	public override async Task<string> GetECUInformationReportAsync(CancellationToken token)
	{
		cancellationToken = token;
		StringBuilder sb = new StringBuilder(8);
		List<OBDRequest> list = new List<OBDRequest>();
		list.AddRange(GetTestECUExistsRequest());
		OBDRequest requestForCommand = GetRequestForCommand("2180");
		requestForCommand.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string decodedResponseHeader) =>
		{
			if (data != null && data.Length != 0)
			{
				RenaultECUIdents renaultECUIdents = RenaultECUIdents.From2180(request.Header, data);
				if (renaultECUIdents != null && !renaultECUIdents.IsEmpty)
				{
					string text = renaultECUIdents.supplier;
					byte[] data2 = BitHelpers.ConvertHexToBytesX(text);
					string text2 = DecodeAsASCII(request.Command, data2, filterPrintable: true);
					if (text2.Length == 3)
					{
						text = text2 + " (" + text + ")";
					}
					sb.AppendLine("Software: " + renaultECUIdents.soft);
					sb.AppendLine("Diag. version: " + renaultECUIdents.diagversion);
					sb.AppendLine("Supplier: " + text);
					sb.AppendLine("Version: " + renaultECUIdents.version);
					App.OBDReader.RemoveFromQueue((OBDRequest oBDRequest) => oBDRequest.Command == "22F18A" || oBDRequest.Command == "22F194" || oBDRequest.Command == "22F195" || oBDRequest.Command == "22F1A0");
				}
			}
		};
		list.Add(requestForCommand);
		foreach (KeyValuePair<string, string> item in IdentsASCII)
		{
			string key = item.Key;
			string requestTitle = item.Value;
			OBDRequest requestForCommand2 = GetRequestForCommand(key);
			requestForCommand2.ResponseDecoded += (OBDRequest decodedRequest, byte[] data, bool decodeResult, string decodedHeader) =>
			{
				string text = DecodeAsASCII(decodedRequest.Command, data, filterPrintable: true);
				if (!string.IsNullOrEmpty(text))
				{
					sb.AppendLine(requestTitle + ": " + text);
				}
			};
			list.Add(requestForCommand2);
		}
		foreach (KeyValuePair<string, string> item2 in IdentsHEX)
		{
			string key2 = item2.Key;
			string requestTitle2 = item2.Value;
			OBDRequest requestForCommand3 = GetRequestForCommand(key2);
			requestForCommand3.ResponseDecoded += (OBDRequest decodedRequest, byte[] data, bool decodeResult, string decodedHeader) =>
			{
				string text = DecodeAsHEX(decodedRequest.Command, data);
				if (!string.IsNullOrEmpty(text))
				{
					sb.AppendLine(requestTitle2 + ": " + text);
				}
			};
			list.Add(requestForCommand3);
		}
		foreach (OBDRequest item3 in list)
		{
			item3.CheckLength = true;
			item3.ELMFormat = ELMFormat.CAN11bit;
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		return sb.ToString();
	}

	public override async Task ClearDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		cancellationToken = token;
		OBDRequest[] array = GetDTCClearRequests();
		OBDRequest[] array2 = array;
		foreach (OBDRequest oBDRequest in array2)
		{
			if (oBDRequest.Command != null && oBDRequest.Command == "14FFFFFF")
			{
				oBDRequest.ResponseReceived += DtcReadOrClearRequest_ResponseReceived;
			}
		}
		if (TestELMDevice)
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			OBDRequest aTFCTestRequest = GetATFCTestRequest(otherECUs, badELMDetectedCallback);
			array = new OBDRequest[2] { aTSHTestRequest, aTFCTestRequest }.Concat(array).ToArray();
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
		cancellationToken = CancellationToken.None;
	}

	public override async Task ReadDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		cancellationToken = token;
		OBDRequest[] array = GetDTCReadRequests();
		OBDRequest[] array2 = array;
		foreach (OBDRequest oBDRequest in array2)
		{
			if (oBDRequest.Command != null && oBDRequest.Command.StartsWith("19"))
			{
				oBDRequest.ResponseReceived += DtcReadOrClearRequest_ResponseReceived;
			}
		}
		if (TestELMDevice)
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			OBDRequest aTFCTestRequest = GetATFCTestRequest(otherECUs, badELMDetectedCallback);
			array = new OBDRequest[2] { aTSHTestRequest, aTFCTestRequest }.Concat(array).ToArray();
		}
		App.OBDReader.ReplaceQueue(array);
		await App.OBDReader.WaitForCommandQueue();
		cancellationToken = CancellationToken.None;
		await RequestFreezeFrames();
		if (!SharedSettings.Current.UseDefaultInit)
		{
			OBDRequest pingRequest = App.OBDReader.GetPingRequest();
			App.OBDReader.ReplaceQueue(pingRequest);
			await App.OBDReader.WaitForCommandQueue();
		}
	}

	private void DtcReadOrClearRequest_ResponseReceived(OBDRequest request, string data)
	{
		if (data == null || data.Contains("NO DATA") || request.Command == null || request.Command.Length < 2)
		{
			return;
		}
		string text = request.Command.Substring(0, 2);
		if (!data.Contains("037F" + text + "7F") || !request.BeforeCommands.Any((string text2) => text2 == "10C0"))
		{
			return;
		}
		for (int num = 0; num < request.BeforeCommands.Length; num++)
		{
			if (request.BeforeCommands[num] == "10C0")
			{
				request.BeforeCommands[num] = "1003";
			}
		}
		request.BeforeCommands = request.BeforeCommands.Distinct().ToArray();
		App.OBDReader.InsertRequestInQueue(request);
	}

	protected override void DtcReadRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length == 0)
		{
			return;
		}
		ECUExists = true;
		List<DTCItemV2> dtcs = DTCDecoder.DecodeData(request, request.Header, data);
		if (RemoveOtherRequestsIfUDSReadResponded && !string.IsNullOrEmpty(request.Header) && dtcs.Count > 0 && request.Command.StartsWith("19"))
		{
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			queueCopy.RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header && !request.Command.StartsWith("19"));
			App.OBDReader.ReplaceQueue(queueCopy);
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			bool flag = false;
			foreach (DTCItemV2 dtc in dtcs)
			{
				if (dtc != null && !DTCCollection.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code) && (!(RequestHeader == "740") || !(dtc.RawCode == "505004")))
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

	public async Task RequestFreezeFrames()
	{
		if (Count == 0)
		{
			return;
		}
		List<OBDRequest> list = new List<OBDRequest>();
		using (IEnumerator<DTCItemV2> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DTCItemV2 dtc = enumerator.Current;
				if (dtc.RawCode.Length != 6)
				{
					continue;
				}
				dtc.Payload = "";
				OBDRequest requestForCommand = GetRequestForCommand("1906" + dtc.RawCode + "80");
				OBDRequest requestForCommand2 = GetRequestForCommand("1906" + dtc.RawCode + "81");
				OBDRequest requestForCommand3 = GetRequestForCommand("1906" + dtc.RawCode + "82");
				ResponseDecodedDelegate value = (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
				{
					if (data != null && data.Length >= 2)
					{
						switch (data[0])
						{
						case 128:
							if (data.Length >= 4)
							{
								int mileage = data[1] * 256 * 256 + data[2] * 256 + data[3];
								MainThreadHelper.InvokeOnMainThread(() =>
								{
									if (dtc.Payload != "")
									{
										dtc.Payload += "\n";
									}
									dtc.Payload = dtc.Payload + "Odometer: " + UnitsHelper.GetValue(mileage, UnitsHelper.Units.km) + " " + UnitsHelper.GetCaption(UnitsHelper.Units.km);
									App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								});
							}
							break;
						case 129:
							if (data.Length >= 2)
							{
								MainThreadHelper.InvokeOnMainThread(() =>
								{
									if (dtc.Payload != "")
									{
										dtc.Payload += "\n";
									}
									dtc.Payload = dtc.Payload + "Aging counter: " + data[1];
									App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								});
							}
							break;
						case 130:
							if (data.Length >= 2)
							{
								MainThreadHelper.InvokeOnMainThread(() =>
								{
									if (dtc.Payload != "")
									{
										dtc.Payload += "\n";
									}
									dtc.Payload = dtc.Payload + "Occurrence counter: " + data[1];
									App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								});
							}
							break;
						}
					}
				};
				requestForCommand.ResponseDecoded += value;
				requestForCommand2.ResponseDecoded += value;
				requestForCommand3.ResponseDecoded += value;
				requestForCommand.ResponseReceived += Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				requestForCommand2.ResponseReceived += Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				requestForCommand3.ResponseReceived += Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				list.Add(requestForCommand);
				list.Add(requestForCommand2);
				list.Add(requestForCommand3);
			}
		}
		if (list.Count != 0)
		{
			App.OBDReader.ReplaceQueue(list);
			await App.OBDReader.WaitForCommandQueue();
		}
	}
}
