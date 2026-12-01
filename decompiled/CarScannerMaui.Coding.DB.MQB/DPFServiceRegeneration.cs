using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class DPFServiceRegeneration : MQBServiceProcedure
{
	protected MQBAdaptationOption startOption;

	protected new MQBAdaptationOption cancelOption;

	protected string status_string_0102;

	protected string status_string_0104;

	public DPFServiceRegeneration()
	{
		Name = Translate.GetString("codingDB_DpfServiceRegenerationWhileStanding_Name");
		InnerDescription = Translate.GetString("codingDB_DpfServiceRegenerationWhileStanding_InnerDescription");
		Unit = "01";
		startOption = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Start"), "31010305040000");
		cancelOption = new MQBAdaptationOption(Translate.GetString("common_Cancel"), "31020305");
		Options.Add(startOption);
		Options.Add(cancelOption);
		status_string_0102 = "";
		status_string_0104 = "";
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
			OBDRequest oBDRequest5 = new OBDRequest(cancelOption.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest5 });
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest5 });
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
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest5 });
					semaphore.Release();
				}
			}
		};
		if (optionValue == startOption.Value)
		{
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest2 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			OBDRequest oBDRequest3 = new OBDRequest("220104", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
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
					progress.Report(status_string_0102 + "\n" + status_string_0104);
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
					progress.Report(status_string_0102 + "\n" + status_string_0104);
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest, oBDRequest2, oBDRequest3 });
			await semaphore.WaitAsync();
		}
		if (optionValue == cancelOption.Value)
		{
			OBDRequest oBDRequest4 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest4.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest4.ResponseReceived += (OBDRequest request, string data) =>
			{
				progress.Report(Translate.GetString("coding_OperationFinished"));
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				App.OBDReader.ClearRequestQueue();
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}
}
