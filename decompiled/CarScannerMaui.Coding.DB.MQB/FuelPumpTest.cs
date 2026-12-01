using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.MQB;

internal class FuelPumpTest : MQBServiceProcedure
{
	protected MQBAdaptationOption startOption1;

	protected MQBAdaptationOption startOption2;

	protected MQBAdaptationOption stopOption1;

	protected MQBAdaptationOption stopOption2;

	private string status_string_0102;

	private string status_string_0104;

	public FuelPumpTest()
	{
		Name = Translate.GetString("codingDB_TransferFuelPumpTest_Name");
		Description = Translate.GetString("codingDB_TransferFuelPumpTest_Description");
		InnerDescription = Translate.GetString("codingDB_TransferFuelPumpTest_InnerDescription");
		Unit = "01";
		startOption1 = new MQBAdaptationOption(Translate.GetString("coding_Start") + " (var.1)", "3101030D040000");
		stopOption1 = new MQBAdaptationOption(Translate.GetString("coding_Stop") + " (var.1)", "3102030D");
		startOption2 = new MQBAdaptationOption(Translate.GetString("coding_Start") + " (var.1)", "310104000464FF");
		stopOption2 = new MQBAdaptationOption(Translate.GetString("coding_Stop") + " (var.1)", "31020400");
		Options.Add(startOption1);
		Options.Add(stopOption1);
		Options.Add(startOption2);
		Options.Add(stopOption2);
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
			OBDRequest oBDRequest5 = new OBDRequest(stopOption1.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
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
		if (optionValue == startOption1.Value || optionValue == startOption2.Value)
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
		if (optionValue == stopOption1.Value || optionValue == stopOption2.Value)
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
