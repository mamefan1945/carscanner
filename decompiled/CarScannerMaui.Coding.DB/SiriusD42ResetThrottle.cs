using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Coding.DB;

internal class SiriusD42ResetThrottle : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public SiriusD42ResetThrottle()
	{
		Name = "Reset throttle adaptation";
		Description = "Operation conditions: ignition: ON, engine: not started. Sometimes it requires several attempts to perform it";
		Translations.Add(new TranslationItem("ru", "Сброс адаптации дросселя", "Условие для проведения операции: зажигание включено, двигатель не запущен. В некоторых случаях процедура срабатывает не с первого раза."));
		RequestHeader = "8111F1";
		ResponseHeader = "";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset", "00", new TranslationItem("ru", "Сбросить")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.ServiceProcedures;
		HasCurrentState = false;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATSP5;ATSH8111F1";
		AfterCommands = "ATSH" + App.OBDReader.GetDefaultHeader();
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		OBDRequest req_sendKey = new OBDRequest("2702", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.KWP
		};
		OBDRequest oBDRequest = new OBDRequest("2701", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.KWP
		};
		oBDRequest.ResponseDecoded += (OBDRequest req_getSeed2, byte[] getSeedData, bool getSeedDataResults, string responseHeader) =>
		{
			try
			{
				string siriusD42Seed_Signed = GetSiriusD42Seed_Signed(getSeedData);
				req_sendKey.Command += siriusD42Seed_Signed;
				progress?.Report(Translate.GetString("coding_progress_SendingPassword"));
			}
			catch (Exception)
			{
				if (!SharedSettings.Current.IgnoreCodingErrors)
				{
					codingResult = CodingRequestResult.WrongSeed;
					App.OBDReader.ReplaceQueue(new OBDRequest[0]);
					semaphore.Release();
				}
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
		OBDRequest oBDRequest2 = new OBDRequest("305004", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.KWP
		};
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("7050") || data.Contains("037F7078"))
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
					if (data.Length >= 12 && data.Contains("7F30"))
					{
						int num = data.IndexOf("7F30");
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

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = "";
		return CodingRequestResult.Success;
	}

	private string GetSiriusD42Seed_Signed(byte[] seed)
	{
		byte b2 = seed[0];
		byte b3 = seed[1];
		int num = (b3 << 3) & 0xFF;
		num += (b3 >> 5) & 0xFE;
		if (((b3 & 0x60) == 0 || (b3 & 0x60) == 96) && (b3 & 1) == 1)
		{
			num++;
		}
		if ((b3 & 0x60) == 32 && (b3 & 1) == 0)
		{
			num++;
		}
		if ((b3 & 0xF0) == 64 || (b3 & 0xF0) == 80 || (b3 & 0xF0) == 192 || (b3 & 0xF0) == 208)
		{
			num += 1 - (b3 & 1);
		}
		int num2 = (b2 << 2) & 0xFF;
		num2 += ((b2 & 0xFF) >> 6) & 0xFE;
		if ((b2 & 0xF) == 8 || (b2 & 0xF) == 10 || (b2 & 0xF) == 12 || (b2 & 0xF) == 14)
		{
			num2++;
		}
		if ((b3 & 0x80) == 128)
		{
			num2 ^= 1;
		}
		if ((b2 & 0xF) == 4 || (b2 & 0xF) == 6 || (b2 & 0xF) == 8 || (b2 & 0xF) == 10)
		{
			num ^= 1;
		}
		if ((b2 & 0x10) == 16)
		{
			num ^= 1;
		}
		if ((b3 & 8) == 8)
		{
			num2 ^= 1;
		}
		string text = (num2 & 0xFF).ToString("X2");
		string text2 = (num & 0xFF).ToString("X2");
		return text + text2;
	}
}
