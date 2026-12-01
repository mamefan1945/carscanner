using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBAisinProcedures : MQBServiceProcedure
{
	protected MQBAdaptationOption optDrivingRecordDataClear;

	protected MQBAdaptationOption optBasicSettingsClearTemperature;

	protected MQBAdaptationOption optBasicSettingsClearMileage;

	private string status_string_0102;

	private string status_string_0104;

	private string lastStartedOption;

	public MQBAisinProcedures()
	{
		Name = "AISIN automatic transmission service procedures";
		InnerDescription = "Compatibility: AISIN automatic transmissionsWARNING! This features could be dangerous! In some cases you may require to visit service station after using this. Please think twice before doing it!How to do the procedure:\n1) Apply parking brake, set AT selector to P position, turn on ignition without starting the engine (some procedures may require engine running)\n2) Follow instructions on the screen after procedure was started\n3) Wait until finished.";
		Unit = "02";
		optDrivingRecordDataClear = new MQBAdaptationOption("1. Driving record data clear (reset adaptation to driving style)", "31010364040000", new TranslationItem("ru", "1. Сброс накопленных данных (сброс адаптации к стилю вождения)"));
		optBasicSettingsClearTemperature = new MQBAdaptationOption("2. Basic setting and clear of maximum oil temperature and T/C oil", "31010318040000", new TranslationItem("ru", "2. Базовая установка АКПП и сброс данных о максимальной температуре трансмиссионной жидкости"));
		optBasicSettingsClearMileage = new MQBAdaptationOption("3. Basic setting and clear of the mileage information in DSP interface", "31010318040000", new TranslationItem("ru", "3. Базовая установка АКПП и сброс данных о пробеге в DSP-интерфейсе"));
		Options.Add(optDrivingRecordDataClear);
		Options.Add(optBasicSettingsClearMileage);
		Options.Add(optBasicSettingsClearTemperature);
		Translations.Add(new TranslationItem("ru", "Сервисные процедуры для АКПП AISIN")
		{
			AdditionalText = "ВНИМАНИЕ! Использование этих возможностей может быть опасно! В некоторых случаях может потребоваться обслуживание в условиях полноценного сервисного центра. Пожалуйста, подумайте дважды, прежде чем запускать эти процедуры!Порядок проведения:\n1) Поднимите (активируйте) стояночный тормоз, переведите селектор АКПП в положение P, включите зажигание, не запуская двигатель (для некоторых процедур может потребоваться запуск двигателя)Запустите двигатель, нажмите запуск.\n2) Следуйте инструкциям на экране после запуска процедуры.\n3) Дождитесь окончания."
		});
		status_string_0102 = "";
		status_string_0104 = "";
		lastStartedOption = "";
		Password = "";
		PasswordVisible = false;
	}

	protected override async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		ResponseReceivedDelegate value = (OBDRequest request, string data) =>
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
		ResponseReceivedDelegate value2 = (OBDRequest request, string data) =>
		{
			string command = "3102";
			switch (lastStartedOption)
			{
			case "31010364040000":
				command = "31020364";
				break;
			case "31010318040000":
				command = "31020318";
				break;
			case "31010319040000":
				command = "31020319";
				break;
			}
			OBDRequest oBDRequest4 = new OBDRequest(command, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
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
		if (optionValue == optBasicSettingsClearMileage.Value || optionValue == optBasicSettingsClearTemperature.Value || optionValue == optDrivingRecordDataClear.Value)
		{
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			lastStartedOption = optionValue;
			OBDRequest oBDRequest2 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			OBDRequest oBDRequest3 = new OBDRequest("220104", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest.ResponseReceived += value2;
			oBDRequest2.ResponseReceived += value;
			oBDRequest3.ResponseReceived += value;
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
		return codingResult;
	}
}
