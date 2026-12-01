using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class TPMSResetRoutine : MQBServiceProcedure
{
	private MQBAdaptationOption ResetOption1;

	private MQBAdaptationOption ResetOption2;

	public TPMSResetRoutine()
	{
		Name = "Reset TPMS adaptation (for TPMS based on ABS sensors)";
		InnerDescription = "This is the same as SET button, but some multimedia systems doesn't have it";
		Unit = "03";
		ResetOption1 = new MQBAdaptationOption("Reset var.1", "31010413", new TranslationItem("ru", "Сброс (вариант 1)"));
		ResetOption2 = new MQBAdaptationOption("Reset var.2", "31010413040000", new TranslationItem("ru", "Сброс  (вариант 2)"));
		Group = CodingGroup.TPMS;
		Options.Add(ResetOption1);
		Options.Add(ResetOption2);
		Translations.Add(new TranslationItem("ru", "Сброс адаптаций системы контроля давления в шинах (для косвенной TPMS, работающей по датчикам ABS)")
		{
			AdditionalText = "Функция предназначена для тех, у кого в мультимедийной системе нет кнопки SET"
		});
		Password = "20103";
		PasswordHint = "40168, 20103";
		PasswordVisible = true;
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
		if (optionValue == ResetOption1.Value || optionValue == ResetOption2.Value)
		{
			OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
			OBDRequest oBDRequest2 = new OBDRequest("220102", RequestHeader, BeforeCommands, AfterCommands, Repeat: true);
			oBDRequest.ResponseReceived += value;
			oBDRequest2.ResponseReceived += value;
			oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
			{
				if (data == null || data.Length == 0)
				{
					codingResult = CodingRequestResult.UnknownError;
					semaphore.Release();
				}
				else
				{
					ReportCurrentState(progress, data);
					byte b2 = data[0];
					if (b2 == 16 || b2 == 128)
					{
						codingResult = CodingRequestResult.Success;
						semaphore.Release();
						App.OBDReader.ClearRequestQueue();
					}
				}
			};
			App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
			await semaphore.WaitAsync();
		}
		return codingResult;
	}

	private static void ReportCurrentState(IProgress<string> progress, byte[] data)
	{
		string value = MQBServiceProcedure.Status0102ByteToString(data[0]);
		progress.Report(value);
	}
}
