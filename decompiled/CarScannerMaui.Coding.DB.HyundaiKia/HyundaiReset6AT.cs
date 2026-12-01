using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class HyundaiReset6AT : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	private const string GEN1 = "gen1";

	private const string GEN2 = "gen2";

	public HyundaiReset6AT()
	{
		Name = "Reset automatic transmission adaptation (6/8-speed AT)";
		Description = "Compatibility: Hyundai/Kia with 6-speed Automatic Transmission (A6MF1/2/3, A6GF1/2/3, A6LF1/2/3). Compatibility depends on installed transmission control unit.\nRequired conditions: ignition: ON, engine NOT started.";
		Translations.Add(new TranslationItem("ru", "Сброс адаптации АКПП (6-ступенчатая АКПП)", "Совместимость: 6АКПП Hyundai/Kia (A6MF1/2/3, A6GF1/2/3, A6LF1/2/3). Совместимость зависит от установленного блока управления АКПП, поэтому данная функция работает не на всех автомобилях.\nУсловия для выполнения: зажигание включено, двигатель не запущен!", SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7E1";
		ResponseHeader = "";
		BeforeCommands = "";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset", "00", new TranslationItem("ru", "Сбросить")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		HasCurrentState = false;
		InnerDescription = SupportedItemsDetectorBase.GetAccessKeyWarning;
		Group = CodingGroup.EngineAndPowertrain;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "";
		AfterCommands = "20";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CurrentState = "";
		HasCurrentState = false;
		BuildDefaultBeforeAndAfterCommands();
		bool gen1_supported = false;
		bool gen2_supported = false;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest("21A0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("61A0"))
			{
				gen1_supported = true;
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("2201A0", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("6201A0"))
			{
				gen2_supported = true;
			}
			semaphore.Release();
		};
		CurrentState = "";
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
		await semaphore.WaitAsync();
		if (!gen1_supported && !gen2_supported)
		{
			CurrentState = Translate.GetString("coding_NotSupported");
			HasCurrentState = true;
			return CodingRequestResult.NotSupported;
		}
		HasCurrentState = false;
		if (gen1_supported)
		{
			CurrentState = "gen1";
		}
		if (gen2_supported)
		{
			CurrentState = "gen2";
		}
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		codingResult = await UpdateCurrentState("");
		if (codingResult != CodingRequestResult.Success)
		{
			return codingResult;
		}
		OBDRequest oBDRequest = new OBDRequest("30E600", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("70E6") || data.Contains("037F7078"))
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
		OBDRequest oBDRequest2 = new OBDRequest("2FF03101", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data.Contains("6FF031") || data.Contains("037F2F78"))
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
		OBDRequest req_openSession1003 = new OBDRequest("1003", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest oBDRequest3 = new OBDRequest("1090", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		req_openSession1003.ResponseMarker = "50";
		oBDRequest3.ResponseMarker = "50";
		oBDRequest3.ResponseReceived += (OBDRequest req2, string data2) =>
		{
			if (data2 != null && data2.Contains("NO DATA"))
			{
				App.OBDReader.InsertRequestInQueue(req_openSession1003);
			}
		};
		if (CurrentState == "gen1")
		{
			App.OBDReader.ReplaceQueue(new OBDRequest[3] { req_openSession1003, oBDRequest3, oBDRequest });
		}
		else if (CurrentState == "gen2")
		{
			App.OBDReader.ReplaceQueue(new OBDRequest[3] { req_openSession1003, oBDRequest3, oBDRequest2 });
		}
		await semaphore.WaitAsync();
		return codingResult;
	}
}
