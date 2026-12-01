using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class HyundaiReset4AT : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public HyundaiReset4AT()
	{
		Name = "Reset automatic transmission adaptation (4-speed AT)";
		Description = "Compatibility: Hyundai/Kia with 4-speed Automatic Transmission with CAN bus (A4CF0, A4CF1, A4CF2). Compatibility depends on installed transmission control unit.\nRequired conditions: ignition: ON, engine NOT started.";
		Translations.Add(new TranslationItem("ru", "Сброс адаптации АКПП (4-ступенчатая АКПП)", "Совместимость: 4АКПП Hyundai/Kia (A4CF0, A4CF1, A4CF2) c CAN шиной. Совместимость зависит от установленного блока управления АКПП, поэтому данная функция работает не на всех автомобилях.\nУсловия для выполнения: зажигание включено, двигатель не запущен!"));
		RequestHeader = "7E1";
		ResponseHeader = "";
		BeforeCommands = "1090";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset", "00", new TranslationItem("ru", "Сбросить")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		HasCurrentState = false;
		Group = CodingGroup.EngineAndPowertrain;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "1090";
		AfterCommands = "20";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest("21A0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("61A0"))
			{
				CurrentState = "";
				HasCurrentState = false;
			}
			else
			{
				CurrentState = Translate.GetString("coding_NotSupported");
				HasCurrentState = true;
			}
			semaphore.Release();
		};
		CurrentState = "";
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await semaphore.WaitAsync();
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		OBDRequest oBDRequest = new OBDRequest("30E200", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("70E2") || data.Contains("037F7078"))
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
		App.OBDReader.ReplaceQueue(new OBDRequest[1] { oBDRequest });
		await semaphore.WaitAsync();
		return codingResult;
	}
}
