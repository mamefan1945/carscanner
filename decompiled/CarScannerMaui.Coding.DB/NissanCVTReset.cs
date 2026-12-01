using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB;

internal class NissanCVTReset : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public NissanCVTReset()
	{
		Name = "Reset CVT oil degradation level";
		Description = "Experimental! Compatibility not guaranteed!\nRequired conditions: ignition: ON, engine NOT started.";
		Translations.Add(new TranslationItem("ru", "Сброс счетчика деградации масла в вариаторе (CVT)", "Экспериментальная возможность, работоспособность не гарантируется.\nУсловия для выполнения: зажигание включено, двигатель не запущен!"));
		Group = CodingGroup.ServiceProcedures;
		RequestHeader = "7E1";
		ResponseHeader = "";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset", "00", new TranslationItem("ru", "Сбросить")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		HasCurrentState = true;
		Group = CodingGroup.ServiceProcedures;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATSP6;ATSH7E1;ATFCSH7E1;ATFCSD300000;ATFCSM1;ATCRA7E9";
		AfterCommands = "ATSH7DF;ATAR;ATFCSM0;ATSPDEF";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest("2103", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		byte[] result = null;
		oBDRequest.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data == null || data.Length == 0)
			{
				requestResult = CodingRequestResult.NotSupported;
			}
			else
			{
				requestResult = CodingRequestResult.Success;
			}
			result = data;
			semaphore.Release();
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await semaphore.WaitAsync();
		if (requestResult == CodingRequestResult.Success && result != null && result.Length >= 4)
		{
			CurrentState = ((long)(result[0] * 16777216 + result[1] * 65536 + result[2] * 256 + result[3])).ToString();
		}
		else
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(requestResult);
		}
		return requestResult;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		OBDRequest oBDRequest = new OBDRequest("10C0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest oBDRequest2 = new OBDRequest("3B0200000000", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("7B02") || data.Contains("037F3178"))
			{
				progress?.Report(Translate.GetString("coding_progress_DataAccepted"));
				codingResult = CodingRequestResult.Success;
			}
			else
			{
				progress?.Report(Translate.GetString("coding_progress_DataRejected"));
				if (data == null)
				{
					codingResult = CodingRequestResult.UnknownError;
				}
				else
				{
					data = OBDDataReader.FilterHexAndNewLineOnly(data);
					if (data.Length >= 12 && data.Contains("7F2F"))
					{
						int num = data.IndexOf("7F2F");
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
					}
					else
					{
						codingResult = CodingRequestResult.UnknownError;
					}
				}
			}
			semaphore.Release();
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
		await semaphore.WaitAsync();
		await Task.Delay(500);
		return codingResult;
	}
}
