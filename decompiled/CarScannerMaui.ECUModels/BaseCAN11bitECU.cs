using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.ECUModels;

internal class BaseCAN11bitECU : BaseECU
{
	protected static string[] DEFAULT_DTC_CLEAR_COMMANDS = new string[5] { "14", "14FF00", "14FFFFFF", "140000", "14FFFF" };

	protected static string[] DEFAULT_DTC_READ_COMMANDS = new string[17]
	{
		"1800FF00", "1802FF00", "1802FFFF", "1800FFFF", "18FF00", "17FF00", "13FF00", "1902AF", "1902AC", "19028D",
		"190223", "190278", "190208", "190FAC", "190F8D", "190F23", "19D2FF00"
	};

	protected string currentOpenSession = "";

	public override ELMFormat ELMFormat => ELMFormat.CAN11bit;

	public override List<string> ReadDTCCommands { get; set; } = DEFAULT_DTC_READ_COMMANDS.ToList();

	public override List<string> ClearDTCCommands { get; set; } = DEFAULT_DTC_CLEAR_COMMANDS.ToList();

	public string AdditionalPreInit { get; set; } = "";

	public string AdditionalPostInit { get; set; } = "";

	public List<string> DefaultTestEcuExistsCommands { get; set; } = new List<string> { "3E", "3E01", "3E00" };

	public bool RemoveAllOnCANError { get; set; }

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
		IdentsASCII.TryAdd("22F180", "Boot software identification");
		IdentsASCII.TryAdd("22F181", "Application software identification");
		IdentsASCII.TryAdd("22F182", "Application data identification");
		IdentsASCII.TryAdd("22F183", "Boot software fingerprint");
		IdentsASCII.TryAdd("22F184", "Application software fingerprintr");
		IdentsASCII.TryAdd("22F185", "Application data fingerprint");
		IdentsASCII.TryAdd("22F187", "Manufacturer spare part number");
		IdentsASCII.TryAdd("22F188", "Manufacturer ECU software number");
		IdentsASCII.TryAdd("22F189", "Manufacturer ECU software version");
		IdentsASCII.TryAdd("22F18A", "System supplier identifier");
		IdentsASCII.TryAdd("22F18B", "ECU manufacturing date (ASCII)");
		IdentsHEX.TryAdd("22F18B", "ECU manufacturing date (HEX)");
		IdentsASCII.TryAdd("22F18C", "ECU serial number");
		IdentsASCII.TryAdd("22F18E", "Manufacturer kit assembly part number");
		IdentsASCII.TryAdd("22F190", "VIN");
		IdentsASCII.TryAdd("22F191", "Manufacturer ECU hardware number");
		IdentsASCII.TryAdd("22F192", "System supplier ECU hardware number");
		IdentsASCII.TryAdd("22F193", "System supplier ECU hardware version");
		IdentsASCII.TryAdd("22F194", "System supplier ECU software number");
		IdentsASCII.TryAdd("22F195", "System supplier ECU software version");
		IdentsASCII.TryAdd("22F196", "Exhaust regulation or type approval number");
		IdentsASCII.TryAdd("22F197", "System name");
		IdentsASCII.TryAdd("22F198", "Repair shop code or tester serial number");
		IdentsASCII.TryAdd("22F191", "Programming date (ASCII)");
		IdentsHEX.TryAdd("22F191", "Programming date (HEX)");
		IdentsASCII.TryAdd("22F19A", "Calibration repair shop code or equipment serial number");
		IdentsASCII.TryAdd("22F19B", "Calibration date (ASCII)");
		IdentsHEX.TryAdd("22F19B", "Calibration date (HEX)");
		IdentsASCII.TryAdd("22F19C", "Calibration equipment software number");
		IdentsASCII.TryAdd("22F19D", "ECU Installation date (ASCII)");
		IdentsHEX.TryAdd("22F19D", "ECU Installation date (HEX)");
		IdentsASCII.TryAdd("22F19E", "ODX file id");
	}

	protected override OBDRequest[] GetDTCReadRequests()
	{
		List<OBDRequest> list = ReadDTCCommands.Select((string cmd) => GetRequestForCommand(cmd)).ToList();
		OBDRequest[] testECUExistsRequest = GetTestECUExistsRequest();
		List<OBDRequest> list2 = new List<OBDRequest>(list.Count + testECUExistsRequest.Length);
		list2.AddRange(testECUExistsRequest);
		list2.AddRange(list);
		foreach (OBDRequest item in list)
		{
			item.OBDMode = OBDDataReader.OBDModes.ReadDTC;
			item.CheckLength = true;
			item.ResponseReceived += Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
			item.ResponseDecoded += DtcReadRequest_ResponseDecoded;
		}
		return list2.ToArray();
	}

	protected virtual void DtcReadRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (data == null || data.Length == 0)
		{
			return;
		}
		ECUExists = true;
		List<DTCItemV2> dtcs = DTCDecoder.DecodeData(request, request.Header, data);
		if (this is SubaruCANECU || (this is OBD2Can11bitECU && SharedSettings.Current.SelectedBrand == "Subaru"))
		{
			SubaruCANECU.FixSubaruDTCItems(dtcs, request, this);
		}
		if (RemoveOtherRequestsIfUDSReadResponded && !string.IsNullOrEmpty(request.Header) && dtcs.Count > 0 && request.Command.StartsWith("19"))
		{
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			List<OBDRequest> list = new List<OBDRequest>(queueCopy.Count);
			foreach (OBDRequest item in queueCopy)
			{
				if (item.Header == request.Header && item.Command != null && !item.Command.StartsWith("19"))
				{
					list.Add(item);
				}
			}
			foreach (OBDRequest item2 in list)
			{
				queueCopy.Remove(item2);
			}
			App.OBDReader.ReplaceQueue(queueCopy);
		}
		if (dtcs == null || dtcs.Count <= 0)
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			bool flag = false;
			foreach (DTCItemV2 dtc in dtcs)
			{
				if (dtc != null && !DTCCollection.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code))
				{
					dtc.LoadDescription();
					if (!(this is OBD2Can11bitECU))
					{
						dtc.ECU = Name;
					}
					else
					{
						dtc.ECU = CAN11bitHelper.GetECUName(responseHeader, SharedSettings.Current.SelectedBrand, "");
					}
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

	protected override OBDRequest[] GetTestECUExistsRequest()
	{
		List<string> list = ((OpenSessionCommands.Count <= 0) ? DefaultTestEcuExistsCommands : OpenSessionCommands);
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
				else if (!string.IsNullOrEmpty(data) && !data.Contains("NO DATA") && data.Contains("CAN ERROR"))
				{
					if (RemoveAllOnCANError)
					{
						List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
						queueCopy.RemoveAll((OBDRequest oBDRequest) => oBDRequest.ELMFormat == ELMFormat.CAN11bit);
						App.OBDReader.ReplaceQueue(queueCopy);
					}
				}
				else
				{
					string text = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (!string.IsNullOrEmpty(ResponseHeader) && data.Contains(ResponseHeader))
					{
						ECUExists = true;
						List<OBDRequest> queueCopy2 = App.OBDReader.GetQueueCopy();
						queueCopy2.RemoveAll((OBDRequest item) => test_requests.Contains(item));
						App.OBDReader.ReplaceQueue(queueCopy2);
					}
					else if (text.Contains("7F" + request.Command.Substring(0, 2)))
					{
						ECUExists = true;
						List<OBDRequest> queueCopy3 = App.OBDReader.GetQueueCopy();
						queueCopy3.RemoveAll((OBDRequest item) => test_requests.Contains(item));
						App.OBDReader.ReplaceQueue(queueCopy3);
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
								List<OBDRequest> queueCopy4 = App.OBDReader.GetQueueCopy();
								queueCopy4.RemoveAll((OBDRequest item) => test_requests.Contains(item));
								App.OBDReader.ReplaceQueue(queueCopy4);
								return;
							}
						}
						catch (Exception)
						{
						}
						if (request == test_requests[test_requests.Count - 1] && !ECUExists)
						{
							List<OBDRequest> queueCopy5 = App.OBDReader.GetQueueCopy();
							queueCopy5.RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header);
							App.OBDReader.ReplaceQueue(queueCopy5);
						}
					}
				}
			};
		}
		return test_requests.ToArray();
	}

	protected virtual void Last_ResponseReceived(OBDRequest request, string data)
	{
		if (!ECUExists)
		{
			List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
			queueCopy.RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header);
			App.OBDReader.ReplaceQueue(queueCopy);
		}
	}

	public override async Task ReadDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		cancellationToken = token;
		OBDRequest[] array = GetDTCReadRequests();
		if (TestELMDevice)
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			OBDRequest aTFCTestRequest = GetATFCTestRequest(otherECUs, badELMDetectedCallback);
			array = new OBDRequest[2] { aTSHTestRequest, aTFCTestRequest }.Concat(array).ToArray();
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

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		string text = "";
		if (string.IsNullOrEmpty(ResponseHeader) || RequestHeader == "7DF")
		{
			if (SharedSettings.Current.UseDefaultInit || !SharedSettings.Current.CustomInitString.Contains("ATCRA"))
			{
				text = "ATAR;";
			}
		}
		else
		{
			text = "ATCRA" + ResponseHeader + ";";
		}
		string text2 = "";
		if (!string.IsNullOrEmpty(RequestHeader) && !(RequestHeader == "7DF"))
		{
			text2 = ((!string.IsNullOrEmpty(ExtendedAddress) && !(this is VAGECU)) ? $"ATFCSH{RequestHeader};ATFCSD{ExtendedAddress}300005;ATFCSM1;" : ("ATFCSH" + RequestHeader + ";ATFCSD300005;ATFCSM1;"));
		}
		else
		{
			text2 = "ATFCSM0;";
		}
		string text3 = "";
		if (!string.IsNullOrEmpty(ExtendedAddress) && !(this is VAGECU))
		{
			text3 = "ATCEA" + ExtendedAddress + ";";
		}
		string text4 = "";
		if (!string.IsNullOrEmpty(TesterAddress))
		{
			text4 = "ATTA" + TesterAddress + ";";
		}
		string text5 = "";
		if (!string.IsNullOrEmpty(RequestHeader))
		{
			text5 = "ATSP" + Protocol.ToString("X1") + ";";
		}
		string text6 = text5 + AdditionalPreInit + ";" + text2 + text + text3 + text4 + ";";
		foreach (string openSessionCommand in OpenSessionCommands)
		{
			text6 = text6 + openSessionCommand + ";";
		}
		string text7 = AdditionalPostInit + ";";
		foreach (string closeSessionCommand in CloseSessionCommands)
		{
			text7 = text7 + closeSessionCommand + ";";
		}
		text7 += "ATAR;ATFCSM0;ATCEA;ATSTDEF";
		OBDRequest oBDRequest = new OBDRequest(cmd, RequestHeader, text6, text7, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit,
			MaxLines = 1000
		};
		if (CycleThroughOpenSessionCommands)
		{
			if (OpenSessionCommands.Count == 0)
			{
				return oBDRequest;
			}
			if (currentOpenSession == "")
			{
				currentOpenSession = OpenSessionCommands[0];
			}
			List<string> list = oBDRequest.BeforeCommands.ToList();
			list.RemoveAll((string text8) => OpenSessionCommands.Contains(text8) && text8 != currentOpenSession);
			oBDRequest.BeforeCommands = list.ToArray();
			if (OpenSessionCommands.Count > 1)
			{
				oBDRequest.ResponseReceived += Request_ResponseReceived;
			}
		}
		return oBDRequest;
	}

	private void Request_ResponseReceived(OBDRequest request, string data)
	{
		if (request.DoNotDecode)
		{
			return;
		}
		string negativeResponseCode = CAN11bitHelper.GetNegativeResponseCode(request, data);
		if (!(negativeResponseCode == "7F") && !(negativeResponseCode == "7f"))
		{
			return;
		}
		int num = 0;
		int num2 = -1;
		for (int num3 = 0; num3 < request.BeforeCommands.Length; num3++)
		{
			string item = request.BeforeCommands[num3];
			if (OpenSessionCommands.IndexOf(item) >= 0)
			{
				num = OpenSessionCommands.IndexOf(item);
				num2 = num3;
				break;
			}
		}
		string text = OpenSessionCommands[num];
		num++;
		if (num <= 0 || num >= OpenSessionCommands.Count)
		{
			return;
		}
		string text2 = (currentOpenSession = OpenSessionCommands[num]);
		request.BeforeCommands[num2] = text2;
		App.OBDReader.InsertRequestInQueue(request);
		foreach (OBDRequest item2 in App.OBDReader.GetQueueCopy())
		{
			for (int num4 = 0; num4 < item2.BeforeCommands.Length; num4++)
			{
				if (item2.BeforeCommands[num4] == text)
				{
					item2.BeforeCommands[num4] = text2;
				}
			}
		}
	}

	public void Request_ResponseReceivedCheckForNegativeResponseAndForCancellation(OBDRequest request, string data)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			App.OBDReader.ReplaceQueue(new OBDRequest[0]);
		}
		else
		{
			if (data == null)
			{
				return;
			}
			string text = OBDDataReader.FilterHexAndNewLineOnly(data);
			string service = request.Command.Substring(0, 2);
			string value = "037F" + service + "11";
			string nr78_string = "037F" + service + "78";
			if (text.Contains(value))
			{
				App.OBDReader.GetQueueCopy().RemoveAll((OBDRequest oBDRequest) => oBDRequest.Header == request.Header && oBDRequest.Command.StartsWith(service));
			}
			else
			{
				if (text.IndexOf(nr78_string) < 0)
				{
					return;
				}
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length != 1)
				{
					return;
				}
				string[] array = new string[request.BeforeCommands.Length + 2];
				Array.Copy(request.BeforeCommands, array, request.BeforeCommands.Length);
				array[^2] = "ATAT0";
				array[^1] = "ATSTFF";
				string[] array2 = new string[request.AfterCommands.Length + 2];
				Array.Copy(request.AfterCommands, array2, request.AfterCommands.Length);
				array2[^2] = "ATAT" + SharedSettings.Current.AdaptiveTimings;
				string text2 = SharedSettings.Current.GetATST();
				if (string.IsNullOrEmpty(text2))
				{
					text2 = "32";
				}
				array2[^1] = "ATST" + text2;
				request.BeforeCommands = array;
				request.AfterCommands = array2;
				request.ResponseReceived -= Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				request.ResponseReceived += (OBDRequest oBDRequest, string response) =>
				{
					if (response != null && oBDRequest.NR78RepeatCounter <= 3)
					{
						bool flag = false;
						bool flag2 = false;
						if (response != null && response.Contains("NO DATA"))
						{
							flag = true;
						}
						if (!flag)
						{
							string text3 = OBDDataReader.FilterHexAndNewLineOnly(response);
							string[] array3 = text3.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
							if (text3.Contains(nr78_string) && array3.Length == 1)
							{
								flag2 = true;
							}
						}
						if (flag | flag2)
						{
							oBDRequest.NR78RepeatCounter++;
							App.OBDReader.InsertRequestInQueue(oBDRequest);
						}
					}
				};
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.Insert(0, request);
				App.OBDReader.ReplaceQueue(queueCopy);
			}
		}
	}
}
