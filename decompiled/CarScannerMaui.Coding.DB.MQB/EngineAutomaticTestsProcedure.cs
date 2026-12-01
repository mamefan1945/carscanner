using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB.MQB;

internal class EngineAutomaticTestsProcedure : MQBServiceProcedure
{
	protected MQBAdaptationOption startOption;

	protected new MQBAdaptationOption cancelOption;

	private string status_string_0102;

	private string status_string_0104;

	private string status_string_0106;

	public EngineAutomaticTestsProcedure()
	{
		Name = Translate.GetString("coding_mqb_engine_automatic_tests_Title");
		Description = Translate.GetString("coding_mqb_engine_automatic_tests_Description");
		InnerDescription = Translate.GetString("coding_mqb_engine_automatic_tests_InnerDescription");
		Unit = "01";
		startOption = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Start"), "31010311040000");
		cancelOption = new MQBAdaptationOption(Translate.GetString("common_Cancel"), "31020311");
		Options.Add(startOption);
		Options.Add(cancelOption);
		status_string_0102 = "";
		status_string_0104 = "";
		status_string_0106 = "";
		Password = "27971";
		PasswordVisible = true;
	}

	protected override async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		ResponseReceivedDelegate checkReceivedResponseForNegativeResult = (OBDRequest request, string data) =>
		{
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
			else
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Length >= 11 && data.Contains("037F" + request.Command.Substring(0, 2)) && !data.Contains("037F" + request.Command.Substring(0, 2) + "78"))
				{
					int num = data.IndexOf("7F2E");
					int num2 = int.Parse(data.Substring(num + 4, 2), NumberStyles.HexNumber);
					if (num2 >= 128 || num2 == 34)
					{
						codingResult = CodingRequestResult.WrongConditions;
					}
					else
					{
						switch (num2)
						{
						case 51:
							codingResult = CodingRequestResult.WrongAccessKey;
							break;
						case 49:
							codingResult = CodingRequestResult.NotSupported;
							break;
						default:
							codingResult = CodingRequestResult.UnknownError;
							break;
						}
					}
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					semaphore.Release();
				}
			}
		};
		ResponseReceivedDelegate value = (OBDRequest request, string data) =>
		{
			OBDRequest oBDRequest9 = new OBDRequest(cancelOption.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest9 });
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest9 });
				semaphore.Release();
			}
			else
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Length >= 11 && data.Contains("037F" + request.Command.Substring(0, 2)) && !data.Contains("037F" + request.Command.Substring(0, 2) + "78"))
				{
					int num = data.IndexOf("7F2E");
					int num2 = int.Parse(data.Substring(num + 4, 2), NumberStyles.HexNumber);
					if (num2 >= 128 || num2 == 34)
					{
						codingResult = CodingRequestResult.WrongConditions;
					}
					else
					{
						switch (num2)
						{
						case 51:
							codingResult = CodingRequestResult.WrongAccessKey;
							break;
						case 49:
							codingResult = CodingRequestResult.NotSupported;
							break;
						default:
							codingResult = CodingRequestResult.UnknownError;
							break;
						}
					}
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest9 });
					semaphore.Release();
				}
			}
		};
		if (optionValue == startOption.Value)
		{
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest2 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			OBDRequest oBDRequest3 = new OBDRequest("220104", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			OBDRequest oBDRequest4 = new OBDRequest("220106", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest.ResponseReceived += value;
			oBDRequest2.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest3.ResponseReceived += checkReceivedResponseForNegativeResult;
			bool status0102_finished = false;
			oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					status_string_0102 = MQBServiceProcedure.Status0102ByteToString(data[0]);
					progress.Report(status_string_0102 + "\n" + status_string_0104 + "\nTest steps to be perfomed: " + status_string_0106);
					if (data[0] == 16)
					{
						status0102_finished = true;
						progress.Report(Translate.GetString("coding_OperationFinished"));
						codingResult = CodingRequestResult.Success;
						semaphore.Release();
						App.OBDReader.ClearRequestQueue();
					}
				}
			};
			oBDRequest3.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					status_string_0104 = StatusFrom0104ToString(data);
					progress.Report(status_string_0102 + "\n" + status_string_0104 + "\nTest steps to be perfomed: " + status_string_0106);
				}
			};
			oBDRequest4.ResponseDecoded += (OBDRequest check_result_request_0106_2, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data != null && data.Length != 0)
				{
					status_string_0106 = data[0].ToString();
				}
			};
			OBDRequest req_setDate = new OBDRequest($"2EF199{DateTimeNowHelper.NowSafe.Year - 2000}{DateTimeNowHelper.NowSafe.Month.ToString("00")}{DateTimeNowHelper.NowSafe.Day.ToString("00")}", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			req_setDate.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				if (data != null && !data.Contains("6EF199"))
				{
					App.OBDReader.DebugWrite("\n2EF199_error\n");
				}
			};
			OBDRequest oBDRequest5 = new OBDRequest("22F199", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
			{
				ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations
			};
			oBDRequest5.ResponseDecoded += (OBDRequest req_getDate2, byte[] getDateData, bool getDateDecodeResult, string responseHeader) =>
			{
				if (getDateData != null && getDateData.Length >= 3)
				{
					string command = "2EF199" + getDateData[0].ToString("X2") + getDateData[1].ToString("X2") + getDateData[2].ToString("X2");
					req_setDate.Command = command;
				}
			};
			OBDRequest req_setCodingSequence = new OBDRequest("2EF198", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			req_setCodingSequence.ResponseReceived += (OBDRequest request, string data) =>
			{
				if (data != null)
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
				}
				if (data != null && data.Contains("6EF198"))
				{
					progress?.Report(Translate.GetString("coding_progress_ApplyingNewData"));
				}
				else
				{
					App.OBDReader.DebugWrite("\n2EF198_error\n");
					progress?.Report(Translate.GetString("coding_progress_ApplyingNewData"));
				}
			};
			OBDRequest oBDRequest6 = new OBDRequest("22F1A5", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
			{
				ForceManualFlowControl = SharedSettings.Current.ForceUseManualFlowControlForCodingOperations,
				CheckLength = true
			};
			oBDRequest6.ResponseDecoded += (OBDRequest req_getCoding2, byte[] getCodingData, bool getCodingDataResult, string responseHeader) =>
			{
				if (getCodingData != null && getCodingData.Length != 0)
				{
					string text = BitHelpers.ByteArrayToHexString(getCodingData);
					if (getCodingData.All((byte b2) => b2 == 0))
					{
						text = "0181C8F63039";
					}
					if (text.Length == 6 && req_getCoding2.ForceManualFlowControl)
					{
						req_getCoding2.ForceManualFlowControl = false;
						App.OBDReader.InsertRequestInQueue(req_getCoding2);
						text = "0181C8F63039";
					}
					if (text.Length == 6)
					{
						text = "0181C8F63039";
					}
					string command = "2EF198" + text;
					req_setCodingSequence.Command = command;
				}
				else
				{
					string command2 = "2EF1980181C8F63039";
					req_setCodingSequence.Command = command2;
					if (req_getCoding2.ForceManualFlowControl == SharedSettings.Current.ForceUseManualFlowControlForCodingOperations)
					{
						req_getCoding2.ForceManualFlowControl = !SharedSettings.Current.ForceUseManualFlowControlForCodingOperations;
						App.OBDReader.InsertRequestInQueue(req_getCoding2);
					}
				}
			};
			OBDRequest oBDRequest7 = new OBDRequest("1003", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			App.OBDReader.ReplaceQueue(new OBDRequest[9] { oBDRequest7, oBDRequest5, oBDRequest6, req_setDate, req_setCodingSequence, oBDRequest, oBDRequest2, oBDRequest3, oBDRequest4 });
			await semaphore.WaitAsync();
		}
		if (optionValue == cancelOption.Value)
		{
			OBDRequest oBDRequest8 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest8.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest8.ResponseReceived += (OBDRequest request, string data) =>
			{
				progress.Report(Translate.GetString("coding_OperationFinished"));
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				App.OBDReader.ClearRequestQueue();
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest8 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}
}
