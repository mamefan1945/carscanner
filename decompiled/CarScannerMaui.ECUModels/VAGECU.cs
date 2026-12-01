using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.VWTP20;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.ECUModels;

internal class VAGECU : BaseCAN11bitECU, IVagECU
{
	private enum WorkingModes
	{
		Both,
		UDS,
		TP20
	}

	private WorkingModes WorkingMode;

	protected VwTp20Worker vwTp20Worker;

	private static bool HasVWTP20Unit19 = true;

	private static bool HasVWTP20Unit09 = true;

	public override string ShortName
	{
		get
		{
			if (string.IsNullOrEmpty(Name))
			{
				return "";
			}
			int length = Name.IndexOf('.');
			return Name.Substring(0, length);
		}
	}

	public static IReadOnlyList<IECU> ECUs => BuildList();

	public string ASAM { get; set; } = "";

	public string ASAMVer { get; set; } = "";

	internal static bool HasVWTP20Support
	{
		get
		{
			if (HasVWTP20Unit09 || HasVWTP20Unit19)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsDetectedAsExisting { get; set; }

	public VAGECU(string name, string udsRequest, string tp20_address)
	{
		Name = name;
		RequestHeader = udsRequest;
		if (!string.IsNullOrEmpty(RequestHeader))
		{
			ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(udsRequest, "Audi", null);
		}
		Protocol = 6;
		OpenSessionCommands = new List<string> { "1003" };
		CloseSessionCommands = new List<string> { "1001" };
		if (SharedSettings.Current.ShowExperimental)
		{
			CloseSessionCommands = new List<string> { "1001", "ATCAF0", "A8", "ATCAF1" };
		}
		ReadDTCCommands = new List<string> { "1902AE", "1800FF00", "1800FFFF" };
		if (RequestHeader == "713")
		{
			ReadDTCCommands = new List<string> { "190208", "190204", "1800FF00", "1800FFFF" };
		}
		ClearDTCCommands = new List<string> { "14FFFFFF" };
		if (!string.IsNullOrEmpty(tp20_address))
		{
			ExtendedAddress = tp20_address;
			vwTp20Worker = new VwTp20Worker(ExtendedAddress);
		}
		if (string.IsNullOrEmpty(ExtendedAddress) && !string.IsNullOrEmpty(RequestHeader))
		{
			Name += " (UDS)";
		}
		else if (!string.IsNullOrEmpty(ExtendedAddress) && string.IsNullOrEmpty(RequestHeader))
		{
			Name += " (VW TP2.0)";
		}
		else
		{
			WorkingMode = WorkingModes.Both;
		}
		ResetWorkingMode();
		HasVWTP20Unit09 = true;
		HasVWTP20Unit19 = true;
		if (!Name.Contains(" (VW TP2.0)"))
		{
			AddUDSIdents();
			IdentsASCII["22F187"] = "VAG Part number";
			IdentsASCII["22F191"] = "Hardware Part number";
			IdentsASCII["22F19E"] = "ASAM/ODX";
			IdentsASCII["22F189"] = "Software version";
			IdentsASCII["22F1A3"] = "Hardware version";
			IdentsASCII["22F197"] = "System designation";
			IdentsASCII["22F1A2"] = "ASAM/ODX version";
			IdentsASCII["22F1B1"] = "Application software identification (id/version/valid/plausible/used)";
			IdentsHEX["222A2F"] = "Unit ID";
			IdentsHEX["22F17B"] = "Date of last coding";
			IdentsASCII["22F17C"] = "FAZIT Identification";
			IdentsHEX["22F186"] = "Diagnostic mode";
			IdentsHEX["22F19B"] = "Date of last adaptation";
			IdentsASCII["22F1A0"] = "Parameter set part number";
			IdentsASCII["22F1A1"] = "Parameter set version";
			IdentsHEX["22F1A9"] = "Parametrization date";
			IdentsASCII["22F1AA"] = "System abbreviation";
			if (RequestHeader == "7E0")
			{
				IdentsASCII["22F1AD"] = "Engine code";
			}
			IdentsHEX.TryAdd("220600", "Long Coding");
			if (IdentsHEX.ContainsKey("22F191"))
			{
				IdentsHEX.Remove("22F191");
			}
			if (IdentsASCII.ContainsKey("22F19A"))
			{
				IdentsASCII.Remove("22F19A");
			}
			if (RequestHeader == "773")
			{
				IdentsASCII.TryAdd("223C0A", "VCRN");
			}
		}
	}

	private void ResetWorkingMode()
	{
		if (string.IsNullOrEmpty(ExtendedAddress) && !string.IsNullOrEmpty(RequestHeader))
		{
			WorkingMode = WorkingModes.UDS;
		}
		else if (!string.IsNullOrEmpty(ExtendedAddress) && string.IsNullOrEmpty(RequestHeader))
		{
			WorkingMode = WorkingModes.TP20;
		}
		else
		{
			WorkingMode = WorkingModes.Both;
		}
	}

	private static List<IECU> BuildList()
	{
		(string, string, string)[] array = new (string, string, string)[115]
		{
			("710", "1F", "19. CAN Gateway"),
			("70E", "20", "09. Onboard supply control unit"),
			("7E1", "02", "02. " + BaseECU.ECU_TRANSMISSION_NAME),
			("713", "03", "03. " + BaseECU.ECU_ABS_NAME),
			("7E0", "01", "01. " + BaseECU.ECU_ENGINE_NAME),
			("712", "13", "04. Power steering"),
			("732", "31", "05. Authorization system for access and starting the engine"),
			("74D", "35", "06. Front passenger seat"),
			("", "3F", "07. Head unit controller"),
			("746", "2C", "08. Heater and climate"),
			("", "24", "0D. Slide Door Left"),
			("770", "58", "0E. Media player 1"),
			("", "4F", "0F. Digital radio tuner"),
			("70A", "1D", "10. Parking Assistant 2"),
			("7E2", "15", "11. Engine Electronics No. 2"),
			("757", "0B", "13. Active cruise control"),
			("772", "0C", "14. Electronic system Damping controls"),
			("715", "05", "15. SRS"),
			("70C", "2A", "16. Steering column"),
			("714", "07", "17. Dashboard"),
			("76A", "2F", "18. Additional heater"),
			("", "40", "1C. Car location"),
			("716", "1E", "1B. Active steering"),
			("", "2B", "1D. Driver identification"),
			("", "50", "1E. Mediaplayer 2"),
			("", "5F", "1F. Satelight radio tuner"),
			("730", "16", "20. FLA"),
			("728", "16", "21. Energy Management 2"),
			("70F", "0A", "22. Four-wheel drive"),
			("73B", "0D", "23. Increased braking force"),
			("711", "14", "25. Immobilizer"),
			("72D", "30", "26. Electric folding roof"),
			("", "3E", "27. Rear head unit controller"),
			("71A", "45", "28. Climate Control Panel"),
			("", "38", "29. Left side lights control"),
			("731", "", "2B. Steering column lock"),
			("", "59", "2D. Voice amplifier"),
			("", "54", "2E. Mediaplayer 3"),
			("", "4C", "2F. Digital TV-tuner"),
			("71E", "18", "32. Differential lock electronics"),
			("755", "04", "34. Ride height control system"),
			("74C", "26", "36. Driver seat adjustment"),
			("76C", "5B", "37. Navigation system"),
			("76C", "27", "38. Roof electronics"),
			("", "39", "39. Right side lights control"),
			("74E", "1C", "3C. Lane change assistant"),
			("72C", "3A", "3D. Special function"),
			("", "62", "3E. Mediaplayer 4"),
			("74A", "22", "42. Driver door electronic equipment"),
			("712", "09", "44. Power steering"),
			("", "21", "46. Central comfort systems module"),
			("76F", "53", "47. Acoustic system"),
			("", "37", "48. Rear seat behind driver"),
			("", "5D", "4E. Rear right control and indication unit"),
			("", "08", "4C. TPMS #2"),
			("", "28", "4F. Body control unit #2"),
			("7E6", "", "51. Electric drive"),
			("74B", "23", "52. Front passenger door electronics"),
			("752", "19", "53. Parking brake"),
			("754", "06", "55. Headlights corrector"),
			("", "52", "56. Head unit (MMI)"),
			("76D", "57", "57. Tv tuner"),
			("", "41", "59. Tow protection"),
			("", "1A", "5C. Lane assist"),
			("", "4B", "5D. Control"),
			("", "5E", "5E. Rear left control and indication unit"),
			("773", "4D", "5F. Electronic Information System 1"),
			("", "33", "61. Battery Regulation using CAN"),
			("", "24", "62. Rear left door electoronics"),
			("", "46", "63. Easy entry driver side"),
			("70B", "29", "65. TPMS"),
			("", "36", "66. Rear seats adjustment"),
			("", "5C", "67. Voice control"),
			("", "32", "68. Wipers electronics"),
			("747", "43", "69. Trailer functions"),
			("724", "", "6B. Aerodynamic control module"),
			("769", "49", "6C. Rear view camera system var.1"),
			("6B8", "", "6C. Rear view camera system var.2"),
			("", "3D", "6E. Control Head Roof"),
			("723", "34", "6D. Tailgate/Boot lid"),
			("745", "3C", "6F. Comfort system central module 2"),
			("71D", "0E", "71. Charger / 22.Four-wheel drive 2"),
			("", "25", "72. Rear right door electronics"),
			("", "47", "73. Easy entry passenger side"),
			("", "1B", "74. Chassis Control"),
			("767", "55", "75. Emergency Call and Communication Module"),
			("70A", "2D", "76. Parking assistant"),
			("76B", "5A", "77. Telephone"),
			("", "25", "78. Slide Door Right"),
			("", "2E", "7D. Additional heater"),
			("", "48", "7E. Indication panel in the dashboard"),
			("75A", "4E", "7F. Electronic Information System 2"),
			("753", "", "81. Selector"),
			("71B", "", "82. HUD"),
			("727", "", "84. Night vision"),
			("7E5", "", "8C. Hybrid battery management"),
			("6BC", "", "94. SRS/Airbag"),
			("784", "", "95. ESP"),
			("74F", "", "A5. Front Assistant A5"),
			("749", "", "A7. Infotainment Interface"),
			("71C", "", "A9. Structure-Borne Sound Actuator / Exhaust flaps"),
			("72A", "", "AC. Reducing agent metering system"),
			("762", "", "AD. Sensors for brake control unit"),
			("72E", "", "BA. Subframe mount"),
			("73E", "", "BB. Rear door behind driver"),
			("73F", "", "BC. Rear door behind passenger"),
			("765", "", "BD. High-voltage battery charging management"),
			("733", "", "BE. Left rear sliding door"),
			("734", "", "BF. Right rear sliding door"),
			("764", "", "C0. Actuator for exterior noise"),
			("743", "", "C3. Electric drive 3"),
			("741", "", "C4. Voltage converter"),
			("742", "", "C5. Thermal management"),
			("744", "", "C6. High-voltage battery charger"),
			("760", "", "CB. Rear axle steering")
		};
		List<IECU> list = new List<IECU>(array.Length + 10)
		{
			new OBD2Can11bitECU
			{
				ReadDTCCommands = new List<string> { "03", "03", "07", "07", "0A", "1902AF", "190208", "1800FF00", "1800FFFF" },
				ClearDTCCommands = new List<string> { "04", "14", "14FF00", "14FFFFFF" }
			}
		};
		(string, string, string)[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			(string, string, string) tuple = array2[num];
			VAGECU item = new VAGECU(udsRequest: tuple.Item1, tp20_address: tuple.Item2, name: tuple.Item3);
			list.Add(item);
		}
		if (!SharedSettings.Current.ShowExperimental)
		{
			list.FirstOrDefault((IECU iECU) => iECU.RequestHeader == "767")?.ClearDTCCommands.Clear();
		}
		IReadOnlyList<IECU> eCUs = VAG29bitECU.ECUs;
		list.AddRange(eCUs);
		return list;
	}

	public override async Task ReadDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		ECUExists = false;
		cancellationToken = token;
		if (TestELMDevice)
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			OBDRequest aTFCTestRequest = GetATFCTestRequest(otherECUs, badELMDetectedCallback);
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { aTSHTestRequest, aTFCTestRequest });
			await App.OBDReader.WaitForCommandQueue();
		}
		if (TestELMDevice && BadELMDetected)
		{
			return;
		}
		if (!string.IsNullOrEmpty(ExtendedAddress) && (string.IsNullOrEmpty(RequestHeader) || !ECUExists) && (WorkingMode == WorkingModes.Both || WorkingMode == WorkingModes.TP20) && await ReadDTCTP20(otherECUs, token))
		{
			WorkingMode = WorkingModes.TP20;
		}
		if (WorkingMode == WorkingModes.Both || WorkingMode == WorkingModes.UDS)
		{
			OBDRequest[] dTCReadRequests = GetDTCReadRequests();
			App.OBDReader.ReplaceQueue(dTCReadRequests);
			await App.OBDReader.WaitForCommandQueue();
			await RequestFreezeFrames();
		}
		if (ECUExists)
		{
			App.OBDReader.AllowPing = false;
			try
			{
				await Task.Delay(3000, token);
			}
			catch (Exception)
			{
			}
			App.OBDReader.AllowPing = true;
		}
		cancellationToken = CancellationToken.None;
	}

	protected override OBDRequest[] GetDTCReadRequests()
	{
		List<OBDRequest> list = ReadDTCCommands.Select((string cmd) => GetRequestForCommand(cmd)).ToList();
		OBDRequest[] testECUExistsRequest = GetTestECUExistsRequest();
		List<OBDRequest> list2 = new List<OBDRequest>(list.Count + testECUExistsRequest.Length);
		list2.AddRange(testECUExistsRequest);
		OBDRequest requestForCommand = GetRequestForCommand("22F19E");
		requestForCommand.ResponseDecoded += AsamRequest_ResponseDecoded;
		list2.Add(requestForCommand);
		OBDRequest requestForCommand2 = GetRequestForCommand("22F1A2");
		requestForCommand2.ResponseDecoded += AsamVerRequest_ResponseDecoded;
		list2.Add(requestForCommand2);
		list2.AddRange(list);
		foreach (OBDRequest item in list)
		{
			item.OBDMode = OBDDataReader.OBDModes.ReadDTC;
			item.CheckLength = true;
			item.ResponseReceived += Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
			item.ResponseDecoded += DtcReadRequest_ResponseDecoded;
		}
		if (string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN) || !App.OBDReader.CarInfoModel.IsVINAvailable || (App.OBDReader.CarInfoModel.VIN != null && App.OBDReader.CarInfoModel.VIN.Contains("EEPR0MREADE")))
		{
			PIDWithStringValue vinPid = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Command == "0902" && pID is PIDWithStringValue) as PIDWithStringValue;
			if (vinPid == null)
			{
				vinPid = PIDWithStringValue.PID0902_VIN();
			}
			OBDRequest oBDRequest = new OBDRequest("0902", Repeat: false, vinPid);
			oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (decodeResult)
				{
					App.OBDReader.CarInfoModel.VIN = vinPid.Value;
				}
			};
			FlowControlOverrides flowControlOverrideMode = SharedSettings.Current.FlowControlOverrideMode;
			if ((uint)(flowControlOverrideMode - 1) <= 1u)
			{
				oBDRequest.BeforeCommands = new string[3] { "ATFCSH7E0", "ATFCSD300000", "ATFCSM1" };
				oBDRequest.AfterCommands = new string[1] { "ATFCSM0" };
			}
			list2.Insert(0, oBDRequest);
		}
		return list2.ToArray();
	}

	private void AsamRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		ASAM = DecodeAsASCII(request.Command, data, filterPrintable: true);
	}

	private void AsamVerRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		ASAMVer = DecodeAsASCII(request.Command, data, filterPrintable: true);
	}

	public override OBDRequest GetRequestForCommand(string cmd)
	{
		OBDRequest requestForCommand = base.GetRequestForCommand(cmd);
		if (RequestHeader == "713")
		{
			List<string> list = new List<string>(requestForCommand.BeforeCommands);
			List<string> list2 = new List<string>(requestForCommand.AfterCommands);
			list.Add("ATSTFF");
			list2.Add("ATST" + SharedSettings.Current.GetATST());
			requestForCommand.BeforeCommands = list.ToArray();
			requestForCommand.AfterCommands = list2.ToArray();
			if (!requestForCommand.Command.StartsWith("14"))
			{
				requestForCommand.ForceManualFlowControl = true;
			}
		}
		else if (RequestHeader == "773" && cmd == "223C0A")
		{
			List<string> list3 = new List<string>(requestForCommand.BeforeCommands);
			List<string> list4 = new List<string>(requestForCommand.AfterCommands);
			list3.Add("ATSTFF");
			list4.Add("ATST" + SharedSettings.Current.GetATST());
			requestForCommand.BeforeCommands = list3.ToArray();
			requestForCommand.AfterCommands = list4.ToArray();
			requestForCommand.ForceManualFlowControl = false;
		}
		else if (!requestForCommand.BeforeCommands.Any((string text) => text.StartsWith("ATST")))
		{
			List<string> list5 = new List<string>(requestForCommand.BeforeCommands);
			list5.Add("ATST" + SharedSettings.Current.GetATST());
			requestForCommand.BeforeCommands = list5.ToArray();
		}
		return requestForCommand;
	}

	private OBDRequest GetVWTPRequestForCommand(string cmd)
	{
		return new OBDRequest("VWTP:" + ExtendedAddress + ":" + cmd, "000", "ATCAF0;ATV1;ATSP6;ATCM000", "ATSPDEF;ATCAF1;ATV0", Repeat: false)
		{
			ELMFormat = ELMFormat.VwTp20
		};
	}

	public override void Reset()
	{
		HasVWTP20Unit19 = true;
		HasVWTP20Unit09 = true;
		ResetWorkingMode();
		base.Reset();
	}

	public override async Task ClearDTCAsync(IEnumerable<IECU> otherECUs, Action badELMDetectedCallback, CancellationToken token)
	{
		ECUExists = false;
		cancellationToken = token;
		if (TestELMDevice)
		{
			OBDRequest aTSHTestRequest = GetATSHTestRequest(otherECUs, badELMDetectedCallback);
			OBDRequest aTFCTestRequest = GetATFCTestRequest(otherECUs, badELMDetectedCallback);
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { aTSHTestRequest, aTFCTestRequest });
			await App.OBDReader.WaitForCommandQueue();
		}
		if (!string.IsNullOrEmpty(ExtendedAddress) && (string.IsNullOrEmpty(RequestHeader) || !ECUExists) && (WorkingMode == WorkingModes.Both || WorkingMode == WorkingModes.TP20) && await ClearDTCVWTP20Async(otherECUs, token))
		{
			WorkingMode = WorkingModes.TP20;
		}
		if (WorkingMode == WorkingModes.Both || WorkingMode == WorkingModes.UDS)
		{
			List<OBDRequest> list = GetDTCClearRequests().ToList();
			OBDRequest requestForCommand = GetRequestForCommand("1001");
			list.Add(requestForCommand);
			OBDRequest oBDRequest = list.FirstOrDefault();
			if (oBDRequest != null)
			{
				oBDRequest.ResponseReceived += UDS_Test_request_ResponseReceived;
			}
			if (RequestHeader == "7E0" || RequestHeader == "7E1")
			{
				OBDRequest item = new OBDRequest("04", "700", "", "", Repeat: false);
				list.Insert(0, item);
				if (SharedSettings.Current.VagSendRebootAfterClear)
				{
					list.Add(GetRequestForCommand("1102"));
				}
			}
			if (RequestHeader == "713" && WorkingMode != WorkingModes.TP20)
			{
				OBDRequest oBDRequest2 = list.FirstOrDefault((OBDRequest oBDRequest3) => oBDRequest3.Command == "14FFFFFF");
				if (oBDRequest2 != null)
				{
					oBDRequest2.ResponseReceived += uds_14FFFFFFDelegate;
				}
			}
			App.OBDReader.ReplaceQueue(list);
			await App.OBDReader.WaitForCommandQueue();
		}
		if (ECUExists)
		{
			App.OBDReader.AllowPing = false;
			try
			{
				await Task.Delay(3000, token);
			}
			catch (Exception)
			{
			}
			App.OBDReader.AllowPing = true;
		}
		cancellationToken = CancellationToken.None;
	}

	private void uds_14FFFFFFDelegate(OBDRequest request, string data)
	{
		if (data != null)
		{
			if (data.Contains("77D037F1411") || data.Contains("77D 03 7F 14 11"))
			{
				OBDRequest request2 = new OBDRequest("04", "700", "", "", Repeat: false);
				App.OBDReader.InsertRequestInQueue(request2);
			}
			request.ResponseReceived -= uds_14FFFFFFDelegate;
		}
	}

	protected override void DtcReadRequest_ResponseDecoded(OBDRequest request, byte[] data, bool decodeResult, string responseHeader)
	{
		if (RequestHeader == "710" && data != null && data.Length != 0)
		{
			HasVWTP20Unit19 = false;
		}
		if (RequestHeader == "70E" && data != null && data.Length != 0)
		{
			HasVWTP20Unit09 = false;
		}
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
					if (int.TryParse(dtc.Code, out var result))
					{
						foreach (string item2 in ad.a(result, ASAM, ASAMVer, App.OBDReader.CarInfoModel.VIN))
						{
							if (!string.IsNullOrEmpty(item2))
							{
								BrandAndDescription item = new BrandAndDescription(SharedSettings.Current.SelectedBrand, item2);
								dtc.Descriptions.Add(item);
							}
						}
					}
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
		if (Count == 0 || WorkingMode == WorkingModes.TP20)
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
				OBDRequest requestForCommand = GetRequestForCommand("1906" + dtc.RawCode + "FF");
				requestForCommand.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
				{
					if (data != null && data.Length >= 14)
					{
						DateTime uDSDateFromFreezeFrame = GetUDSDateFromFreezeFrame(new byte[4]
						{
							data[10],
							data[11],
							data[12],
							data[13]
						});
						if (uDSDateFromFreezeFrame > new DateTime(2008, 1, 1) && uDSDateFromFreezeFrame < DateTimeNowHelper.NowSafe)
						{
							string format = Translate.GetString("dtc_VAGFreezeFrameUDS");
							InlineArray6<object> buffer = default;
							buffer[0] = data[0];
							buffer[1] = data[1];
							buffer[2] = data[2];
							buffer[3] = data[4];
							buffer[4] = data[5] * 65536 + data[6] * 256 + data[7] + " km";
							buffer[5] = GetUDSDateStringFromFreezeFrame(uDSDateFromFreezeFrame);
							string freezeframeText = string.Format(format, (ReadOnlySpan<object?>)buffer);
							byte[] array = null;
							if (data.Length > 23 && data[14] == 112)
							{
								if (data.Length > 16)
								{
									freezeframeText = freezeframeText + "\n" + Translate.GetString("PID_010C") + ": " + (data[15] * 256 + data[16]) / 4 + " rpm";
								}
								if (data.Length > 17)
								{
									freezeframeText = freezeframeText + "\n" + Translate.GetString("PID_0104") + ": " + ((double)(int)data[17] * 100.0 / 255.0).ToString("0.00") + " %";
								}
								if (data.Length > 18)
								{
									freezeframeText = freezeframeText + "\n" + Translate.GetString("PID_010D") + ": " + UnitsHelper.GetValue((int)data[18], UnitsHelper.Units.kmh) + " " + UnitsHelper.GetCaption(UnitsHelper.Units.kmh);
								}
								if (data.Length > 19)
								{
									freezeframeText = freezeframeText + "\n" + Translate.GetString("PID_0105") + ": " + UnitsHelper.GetValue(data[19] - 40, UnitsHelper.Units.celicium) + " " + UnitsHelper.GetCaption(UnitsHelper.Units.celicium);
								}
								if (data.Length > 20)
								{
									freezeframeText = freezeframeText + "\n" + Translate.GetString("PID_010F") + ": " + UnitsHelper.GetValue(data[20] - 40, UnitsHelper.Units.celicium) + " " + UnitsHelper.GetCaption(UnitsHelper.Units.celicium);
								}
								if (data.Length > 21)
								{
									freezeframeText = freezeframeText + "\n" + Translate.GetString("PID_0133") + ": " + UnitsHelper.GetValue((int)data[21], UnitsHelper.Units.kPa) + " " + UnitsHelper.GetCaption(UnitsHelper.Units.kPa);
								}
								if (data.Length > 23)
								{
									freezeframeText = freezeframeText + "\nKlemme 30 voltage: " + (data[22] * 256 + data[23]) / 1000;
								}
								if (data.Length > 24 && data[24] == 113)
								{
									array = data.Skip(25).ToArray();
								}
							}
							if (array == null && data.Length > 14 && data[14] == 113)
							{
								array = data.Skip(15).ToArray();
							}
							if (array != null && array.Length != 0)
							{
								StringBuilder stringBuilder = new StringBuilder(array.Length * 2 + 1);
								stringBuilder.Append("Paramteric values: ");
								byte[] array2 = array;
								foreach (byte b2 in array2)
								{
									stringBuilder.Append(' ');
									stringBuilder.Append(b2.ToString("X2"));
								}
								freezeframeText = freezeframeText + "\n" + stringBuilder.ToString();
							}
							if (MainThread.IsMainThread)
							{
								dtc.Payload = freezeframeText;
								App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
							}
							else
							{
								MainThreadHelper.InvokeOnMainThread(() =>
								{
									dtc.Payload = freezeframeText;
									App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								});
							}
						}
						else
						{
							StringBuilder stringBuilder2 = new StringBuilder(data.Length * 2 + 1);
							stringBuilder2.Append("Freeze frame data: ");
							byte[] array2 = data;
							foreach (byte b3 in array2)
							{
								stringBuilder2.Append(' ');
								stringBuilder2.Append(b3.ToString("X2"));
							}
							string freezeframeText2 = stringBuilder2.ToString();
							if (MainThread.IsMainThread)
							{
								dtc.Payload = freezeframeText2;
								App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
							}
							else
							{
								MainThreadHelper.InvokeOnMainThread(() =>
								{
									dtc.Payload = freezeframeText2;
									App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								});
							}
						}
					}
				};
				requestForCommand.ResponseReceived += Request_ResponseReceivedCheckForNegativeResponseAndForCancellation;
				list.Add(requestForCommand);
			}
		}
		if (list.Count != 0)
		{
			App.OBDReader.ReplaceQueue(list);
			await App.OBDReader.WaitForCommandQueue();
		}
	}

	private static string GetUDSDateStringFromFreezeFrame(DateTime dt)
	{
		return dt.Year.ToString("0000") + "." + dt.Month.ToString("00") + "." + dt.Day.ToString("00") + " " + dt.Hour.ToString("00") + ":" + dt.Minute.ToString("00") + ":" + dt.Second.ToString("00");
	}

	private static DateTime GetUDSDateFromFreezeFrame(byte[] data)
	{
		int second = data[3] & 0x3F;
		int num = data[2] * 256 + data[3];
		num >>= 6;
		num &= 0x3F;
		int num2 = data[1] * 256 + data[2];
		num2 >>= 4;
		num2 &= 0x1F;
		int num3 = data[1] >> 1;
		num3 &= 0x1F;
		int num4 = data[0] * 256 + data[1];
		num4 >>= 6;
		num4 &= 0xF;
		int num5 = data[0] >> 2;
		num5 += 2000;
		return new DateTime(num5, num4, num3, num2, num, second);
	}

	private void UDS_Test_request_ResponseReceived(OBDRequest request, string data)
	{
		if (data == null || data.Contains("NO DATA") || data.Contains("ERROR"))
		{
			return;
		}
		string text = OBDDataReader.FilterHexAndNewLineOnly(data);
		if (!string.IsNullOrEmpty(ResponseHeader) && data.Contains(ResponseHeader))
		{
			ECUExists = true;
			WorkingMode = WorkingModes.UDS;
			return;
		}
		if (text.Contains("7F" + request.Command.Substring(0, 2)))
		{
			ECUExists = true;
			WorkingMode = WorkingModes.UDS;
			return;
		}
		try
		{
			int num = int.Parse(request.Command.Substring(0, 2), NumberStyles.HexNumber);
			string value = (num + 64).ToString("X2");
			if (text.Contains(value))
			{
				ECUExists = true;
				WorkingMode = WorkingModes.UDS;
			}
		}
		catch (Exception)
		{
		}
	}

	protected async Task<bool> ReadDTCTP20(IEnumerable<IECU> otherECUs, CancellationToken token)
	{
		bool result = false;
		if (string.IsNullOrEmpty(ExtendedAddress) || vwTp20Worker == null)
		{
			return result;
		}
		if (!HasVWTP20Support)
		{
			return result;
		}
		bool pingSettingBefore = SharedSettings.Current.AlwaysPingECU;
		SharedSettings.Current.AlwaysPingECU = false;
		try
		{
			if (SharedSettings.Current.VWTP20OpenSessionForDTCOperations)
			{
				if (!(await vwTp20Worker.SendAndReadDataUsingRequestLoop("1089", replaceQueue: true, removeResponseMarker: false)).Item1)
				{
					return result;
				}
				ECUExists = true;
				result = true;
			}
			if (token.IsCancellationRequested)
			{
				return result;
			}
			if (ECUExists || !SharedSettings.Current.VWTP20OpenSessionForDTCOperations)
			{
				WorkingMode = WorkingModes.TP20;
				var (flag, text) = await vwTp20Worker.SendAndReadDataUsingRequestLoop("1802FF00", replaceQueue: true, removeResponseMarker: true);
				if (!SharedSettings.Current.VWTP20OpenSessionForDTCOperations && !flag)
				{
					if (ExtendedAddress == "1F")
					{
						foreach (IECU otherECU in otherECUs)
						{
							if (otherECU is VAGECU)
							{
								VAGECU vAGECU = (VAGECU)otherECU;
								if (vAGECU.WorkingMode == WorkingModes.TP20)
								{
									vAGECU.IsSelected = false;
								}
								else if (vAGECU.WorkingMode == WorkingModes.Both)
								{
									vAGECU.WorkingMode = WorkingModes.UDS;
								}
								if (string.IsNullOrEmpty(vAGECU.RequestHeader))
								{
									vAGECU.IsSelected = false;
								}
							}
						}
					}
					return result;
				}
				if (!SharedSettings.Current.VWTP20OpenSessionForDTCOperations && flag)
				{
					ECUExists = true;
					result = true;
				}
				if (!string.IsNullOrEmpty(text) && !text.StartsWith("7F18"))
				{
					List<DTCItemV2> dtcs = DTCDecoder.DecodeData(data: BitHelpers.ConvertHexToBytesX(text), request: GetRequestForCommand("1802FF00"), header: RequestHeader);
					MainThreadHelper.InvokeOnMainThread(() =>
					{
						bool flag2 = false;
						foreach (DTCItemV2 dtc in dtcs)
						{
							dtc.Code = DTCItemV2.GetVAGCode(dtc.RawCode);
							if (!DTCCollection.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code))
							{
								dtc.LoadDescription();
								dtc.ECU = Name;
								DTCCollection.Add(dtc);
								App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								flag2 = true;
							}
						}
						if (flag2)
						{
							UpdateCollection();
						}
					});
				}
				if (token.IsCancellationRequested)
				{
					return result;
				}
				string item = (await vwTp20Worker.SendAndReadDataUsingRequestLoop("1800FF00", replaceQueue: true, removeResponseMarker: true)).Item2;
				if (!string.IsNullOrEmpty(item) && !item.StartsWith("7F18"))
				{
					List<DTCItemV2> dtcs2 = DTCDecoder.DecodeData(data: BitHelpers.ConvertHexToBytesX(item), request: GetRequestForCommand("1800FF00"), header: RequestHeader);
					MainThreadHelper.InvokeOnMainThread(() =>
					{
						bool flag2 = false;
						foreach (DTCItemV2 dtc in dtcs2)
						{
							dtc.Code = DTCItemV2.GetVAGCode(dtc.RawCode);
							if (!DTCCollection.ToArray().Any((DTCItemV2 dTCItemV) => dTCItemV.Code == dtc.Code))
							{
								dtc.LoadDescription();
								dtc.ECU = Name;
								DTCCollection.Add(dtc);
								App.OBDReader.CurrentCarData.Recorder?.Record(dtc);
								flag2 = true;
							}
						}
						if (flag2)
						{
							UpdateCollection();
						}
					});
				}
				if (token.IsCancellationRequested)
				{
					return result;
				}
				await vwTp20Worker.CloseChannel(replaceQueue: true);
			}
		}
		finally
		{
			SharedSettings.Current.AlwaysPingECU = pingSettingBefore;
		}
		return result;
	}

	protected async Task<bool> ClearDTCVWTP20Async(IEnumerable<IECU> otherECUs, CancellationToken token)
	{
		bool result = false;
		if (string.IsNullOrEmpty(ExtendedAddress) || vwTp20Worker == null)
		{
			return result;
		}
		if (!HasVWTP20Support)
		{
			return result;
		}
		bool pingSettingBefore = SharedSettings.Current.AlwaysPingECU;
		SharedSettings.Current.AlwaysPingECU = false;
		try
		{
			if (!(await vwTp20Worker.SendAndReadDataUsingRequestLoop("1089", replaceQueue: true, removeResponseMarker: false)).Item1)
			{
				return result;
			}
			result = true;
			ECUExists = true;
			WorkingMode = WorkingModes.TP20;
			if (token.IsCancellationRequested)
			{
				return result;
			}
			if (ECUExists)
			{
				await vwTp20Worker.SendAndReadDataUsingRequestLoop("14FF00", replaceQueue: true, removeResponseMarker: false);
			}
			if (token.IsCancellationRequested)
			{
				return result;
			}
			await vwTp20Worker.CloseChannel(replaceQueue: true);
		}
		finally
		{
			SharedSettings.Current.AlwaysPingECU = pingSettingBefore;
		}
		return result;
	}

	public static string BoolToIntString(bool value)
	{
		if (value)
		{
			return "1";
		}
		return "0";
	}

	public override async Task<string> GetECUInformationReportAsync(CancellationToken token)
	{
		if (!string.IsNullOrEmpty(ExtendedAddress) && (string.IsNullOrEmpty(RequestHeader) || !ECUExists) && (WorkingMode == WorkingModes.Both || WorkingMode == WorkingModes.TP20))
		{
			string text = await GetECUInformationReportAsync_VWTP20(token);
			if (!string.IsNullOrEmpty(text))
			{
				WorkingMode = WorkingModes.TP20;
				cancellationToken = CancellationToken.None;
				return text;
			}
		}
		if (WorkingMode == WorkingModes.Both || WorkingMode == WorkingModes.UDS)
		{
			string result = await GetECUInformationReportAsync_UDS(token);
			cancellationToken = CancellationToken.None;
			return result;
		}
		return "";
	}

	private async Task<string> GetECUInformationReportAsync_VWTP20(CancellationToken token)
	{
		IdentsASCII.TryAdd("1A9B", "Part number");
		IdentsASCII.TryAdd("1A9A", "Version");
		IdentsASCII.TryAdd("1A91", Translate.GetString("PID_1A91"));
		cancellationToken = token;
		StringBuilder sb = new StringBuilder(8);
		List<OBDRequest> requests = new List<OBDRequest>(IdentsASCII.Count + IdentsHEX.Count + 1);
		OBDRequest vWTPRequestForCommand = GetVWTPRequestForCommand("1089");
		requests.Add(vWTPRequestForCommand);
		foreach (KeyValuePair<string, string> item in IdentsASCII)
		{
			string key = item.Key;
			string requestTitle = item.Value;
			OBDRequest vWTPRequestForCommand2 = GetVWTPRequestForCommand(key);
			vWTPRequestForCommand2.ResponseDecoded += (OBDRequest decodedRequest, byte[] data, bool decodeResult, string decodedHeader) =>
			{
				string text2 = DecodeAsASCII(decodedRequest.Command, data, filterPrintable: true);
				if (!string.IsNullOrEmpty(text2))
				{
					sb.AppendLine(requestTitle + ": " + text2);
				}
				ECUExists = true;
			};
			requests.Add(vWTPRequestForCommand2);
		}
		foreach (KeyValuePair<string, string> item2 in IdentsHEX)
		{
			string key2 = item2.Key;
			string requestTitle2 = item2.Value;
			OBDRequest vWTPRequestForCommand3 = GetVWTPRequestForCommand(key2);
			vWTPRequestForCommand3.ResponseDecoded += (OBDRequest decodedRequest, byte[] data, bool decodeResult, string decodedHeader) =>
			{
				string text2 = DecodeAsHEX(decodedRequest.Command, data);
				if (!string.IsNullOrEmpty(text2))
				{
					sb.AppendLine(requestTitle2 + ": " + text2);
				}
				ECUExists = true;
			};
			requests.Add(vWTPRequestForCommand3);
		}
		vWTPRequestForCommand.ResponseReceived += (OBDRequest openSessionReq2, string data) =>
		{
			if (data == null || data == "" || data.Contains("NO DATA"))
			{
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.RemoveAll((OBDRequest item) => requests.Contains(item));
				App.OBDReader.ReplaceQueue(queueCopy);
			}
		};
		App.OBDReader.ReplaceQueue(requests);
		await App.OBDReader.WaitForCommandQueue();
		string text = sb.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			_ = "Protocol: VW TP 2.0\n" + text;
		}
		return sb.ToString();
	}

	public async Task<string> GetECUInformationReportAsync_UDS(CancellationToken token)
	{
		if (RequestHeader == "710" || RequestHeader == "773" || RequestHeader == "757")
		{
			string report = await base.GetECUInformationReportAsync(token);
			if (!string.IsNullOrEmpty(report))
			{
				OBDRequest requestForCommand = GetRequestForCommand("223C00");
				requestForCommand.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
				{
					if (data != null && data.Length != 0)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("SWaP list (Unlock code: available/Cancelled/Individualization valid/Prerequisites met/Configuration normal/Functionality available/Authentification valid):\n");
						for (int num = 0; num < data.Length; num += 5)
						{
							try
							{
								if (num + 5 <= data.Length && data[num] + data[num + 1] + data[num + 2] + data[num + 3] != 0)
								{
									string value = data[num].ToString("X2") + data[num + 1].ToString("X2") + data[num + 2].ToString("X2") + data[num + 3].ToString("X2");
									byte b2 = data[num + 4];
									bool bit_0_ = BitHelpers.GetBit_0_7(b2, 0);
									bool value2 = !BitHelpers.GetBit_0_7(b2, 1);
									bool bit_0_2 = BitHelpers.GetBit_0_7(b2, 2);
									bool bit_0_3 = BitHelpers.GetBit_0_7(b2, 3);
									bool bit_0_4 = BitHelpers.GetBit_0_7(b2, 4);
									bool bit_0_5 = BitHelpers.GetBit_0_7(b2, 5);
									bool bit_0_6 = BitHelpers.GetBit_0_7(b2, 6);
									string value3 = $"{value}: {BoolToIntString(bit_0_)}/{BoolToIntString(value2)}/{BoolToIntString(bit_0_2)}/{BoolToIntString(bit_0_3)}/{BoolToIntString(bit_0_4)}/{BoolToIntString(bit_0_5)}/{BoolToIntString(bit_0_6)}\n";
									stringBuilder.Append(value3);
								}
							}
							catch (Exception)
							{
							}
						}
						report = report + "\n" + stringBuilder.ToString();
					}
				};
				App.OBDReader.ReplaceQueue(requestForCommand);
				await App.OBDReader.WaitForCommandQueue();
			}
			return report;
		}
		return await base.GetECUInformationReportAsync(token);
	}

	protected override string DecodeAsASCII(string command, byte[] data, bool filterPrintable)
	{
		if (command == "22F1B1")
		{
			if (data == null || data.Length == 0 || data.Length < 7)
			{
				return "";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int num = 0; num < data.Length; num += 7)
			{
				string value = data[num].ToString("X2") + data[num + 1].ToString("X2");
				string value2 = Encoding.ASCII.GetString(data, num + 2, 4);
				byte b2 = data[num + 6];
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 5, stringBuilder2);
				handler.AppendFormatted(value);
				handler.AppendLiteral("/");
				handler.AppendFormatted(value2);
				handler.AppendLiteral("/");
				handler.AppendFormatted(BoolToIntString(BitHelpers.GetBit_0_7(b2, 0)));
				handler.AppendLiteral("/");
				handler.AppendFormatted(BoolToIntString(BitHelpers.GetBit_0_7(b2, 1)));
				handler.AppendLiteral("/");
				handler.AppendFormatted(BoolToIntString(BitHelpers.GetBit_0_7(b2, 2)));
				handler.AppendLiteral("; ");
				stringBuilder2.Append(ref handler);
			}
			string text = stringBuilder.ToString();
			if (text[text.Length - 1] == '\n')
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text;
		}
		return base.DecodeAsASCII(command, data, filterPrintable);
	}

	private string SwapIDToSwapName(string swapid)
	{
		if (RequestHeader == "710")
		{
			switch (swapid)
			{
			case "10000100":
				swapid += " (MKE)";
				break;
			case "10000300":
				swapid += " (GRA)";
				break;
			case "10001100":
				swapid += " (FPA #1)";
				break;
			case "10001200":
				swapid += " (FPA #2)";
				break;
			case "10001300":
				swapid += " (FPA #3)";
				break;
			case "10001400":
				swapid += " (FPA #4)";
				break;
			case "10001500":
				swapid += " (FPA #5)";
				break;
			case "10001600":
				swapid += " (FPA #6)";
				break;
			case "10001700":
				swapid += " (FPA #7)";
				break;
			case "10001800":
				swapid += " (FPA #9)";
				break;
			}
		}
		return swapid;
	}
}
