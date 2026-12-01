using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class ThrottleAdaptationRoutine : MQBServiceProcedure
{
	protected MQBAdaptationOption startOption;

	protected new MQBAdaptationOption cancelOption;

	public ThrottleAdaptationRoutine()
	{
		Name = Translate.GetString("codingDB_ThrottleAdaptation_Name");
		Description = Translate.GetString("codingDB_ThrottleAdaptation_Description");
		InnerDescription = "";
		Unit = "01";
		startOption = new MQBAdaptationOption(Translate.GetString("coding_Start"), "3101032E040000");
		cancelOption = new MQBAdaptationOption(Translate.GetString("coding_Stop"), "3102032E");
		Options.Add(startOption);
		Options.Add(cancelOption);
		Translations.Add(new TranslationItem("ru", "Адаптация дроссельной заслонки")
		{
			ShortName = "Эта процедура может улучшить реакцию на педаль акселератора на некоторое время"
		});
		Group = CodingGroup.EngineAndPowertrain;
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
			OBDRequest oBDRequest4 = new OBDRequest(cancelOption.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			if (data == null)
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
				semaphore.Release();
			}
			else if (data.Contains("NO DATA"))
			{
				codingResult = CodingRequestResult.UnknownError;
				App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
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
					App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest4 });
					semaphore.Release();
				}
			}
		};
		if (optionValue == startOption.Value)
		{
			bool waitingForFinishedState = true;
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest break_routine_request = new OBDRequest(cancelOption.Value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest2 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest.ResponseReceived += value;
			oBDRequest2.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					progress.Report(MQBServiceProcedure.Status0102ByteToString(data[0]));
					if (waitingForFinishedState && data[0] == 16)
					{
						progress.Report(Translate.GetString("coding_OperationFinished"));
						codingResult = CodingRequestResult.Success;
						App.OBDReader.ReplaceQueue(new OBDRequest[1] { break_routine_request });
						semaphore.Release();
					}
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
			await semaphore.WaitAsync();
		}
		if (optionValue == cancelOption.Value)
		{
			OBDRequest oBDRequest3 = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			oBDRequest3.ResponseReceived += checkReceivedResponseForNegativeResult;
			oBDRequest3.ResponseReceived += (OBDRequest request, string data) =>
			{
				progress.Report(Translate.GetString("coding_OperationFinished"));
				codingResult = CodingRequestResult.Success;
				semaphore.Release();
				App.OBDReader.ClearRequestQueue();
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest3 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}
}
