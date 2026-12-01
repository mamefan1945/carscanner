using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB;

internal class MitsuCVTOilReset : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public MitsuCVTOilReset()
	{
		Name = "Reset CVT oil degradation level";
		Description = "Compatibility: Mitsubishi Outlander II, XL, may be other Mitsubishi CVT models too.\nOperation conditions: ignition: ON, engine: not started.";
		Translations.Add(new TranslationItem("ru", "Сброс счетчика деградации масла в вариаторе (CVT)", "Совместимость: Mitsubishi Outlander II, XL. Возможно подходит и для других моделей Mitsubishi с CVT, не проверено.\nУсловия для проведения операции: зажигание включено, двигатель не запущен."));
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
		BeforeCommands = "1092";
		AfterCommands = "1081";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest("2110", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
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
		if (requestResult == CodingRequestResult.Success && result != null && result.Length >= 30)
		{
			CurrentState = (result[28] * 256 + result[29]).ToString();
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
		OBDRequest req_sendKey = new OBDRequest("2702", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest oBDRequest = new OBDRequest("2701", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
		{
			try
			{
				string mitsuSeed = GetMitsuSeed(getSeedData);
				req_sendKey.Command += mitsuSeed;
				progress?.Report(Translate.GetString("coding_progress_SendingPassword"));
			}
			catch (Exception)
			{
				_ = SharedSettings.Current.IgnoreCodingErrors;
				codingResult = CodingRequestResult.WrongSeed;
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
		};
		req_sendKey.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("6702") || SharedSettings.Current.IgnoreCodingErrors)
			{
				progress?.Report(Translate.GetString("coding_progress_SuccessPassword"));
			}
			else if (!SharedSettings.Current.IgnoreCodingErrors)
			{
				codingResult = CodingRequestResult.WrongAccessKey;
				progress?.Report(Translate.GetString("coding_progress_WrongPassword"));
				App.OBDReader.ReplaceQueue(new OBDRequest[0]);
				semaphore.Release();
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("3103", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		new OBDRequest("2110", RequestHeader, BeforeCommands, AfterCommands, Repeat: false).ELMFormat = ELMFormat.CAN11bit;
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("7103") || data.Contains("037F7078"))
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
					if (data.Length >= 12 && data.Contains("7F31"))
					{
						int num = data.IndexOf("7F31");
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
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest, req_sendKey, oBDRequest2 });
		await semaphore.WaitAsync();
		return codingResult;
	}

	private static string GetMitsuSeed(byte[] seed)
	{
		int num = (((seed[0] * 256) | seed[1]) << 3) & 0xFFFF;
		int num2 = (((seed[2] * 256) | seed[3]) << 3) & 0xFFFF;
		int num3 = (num * 16) & 0xFFFF;
		int num4 = (num2 * 16) & 0xFFFF;
		return ((num + 4617 + num3) & 0xFFFF).ToString("X4") + ((num2 + 4617 + num4) & 0xFFFF).ToString("X4");
	}
}
