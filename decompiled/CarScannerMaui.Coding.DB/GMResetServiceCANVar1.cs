using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB;

internal class GMResetServiceCANVar1 : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public GMResetServiceCANVar1()
	{
		Name = "Reset service reminder";
		Description = "Compatibility confirmed with: Chevrolet Captiva/Opel Antara/Daewoo Windstorm/Holden Captiva gen. 1 (2006-2018). Other GM-Opel based models not tested, but could be compatible too.";
		Translations.Add(new TranslationItem("ru", "Сброс межсервисного интервала", "Совместимость подтверждена с Chevrolet Captiva, Opel Antara первого поколения (2006-2018). Может подойти и для других моделей на платформах GM-Opel."));
		RequestHeader = "";
		ResponseHeader = "";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset full length (100%)", "FF", new TranslationItem("ru", "Сбросить интервал на 100%")));
		Options.Add(new MQBAdaptationOption("Reset 1/2 length (50%)", "80", new TranslationItem("ru", "Сбросить на 1/2 (50%)")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
		Group = CodingGroup.ServiceProcedures;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATSP6;ATSH7DF";
		AfterCommands = "";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest("1A6D", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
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
		if (requestResult == CodingRequestResult.Success && result != null && result.Length != 0)
		{
			double num = (int)result[0];
			CurrentState = (num * 100.0 / 255.0).ToString("0");
		}
		else
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(requestResult);
		}
		return requestResult;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest("3B6D" + value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("1A6D", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		byte[] result = null;
		oBDRequest2.ResponseDecoded += (OBDRequest request, byte[] data, bool decodeResult, string responseHeader) =>
		{
			if (data != null && data.Length != 0 && data[0] == int.Parse(value, NumberStyles.HexNumber))
			{
				result = data;
				requestResult = CodingRequestResult.Success;
			}
			else
			{
				requestResult = CodingRequestResult.NotSupported;
			}
			semaphore.Release();
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[2] { oBDRequest, oBDRequest2 });
		await semaphore.WaitAsync();
		if (requestResult == CodingRequestResult.Success && result != null && result.Length != 0)
		{
			double num = (int)result[0];
			CurrentState = (num * 100.0 / 255.0).ToString("0");
		}
		else
		{
			CurrentState = MQBAdaptationTemplate.CodingRequestResultToString(requestResult);
		}
		return requestResult;
	}
}
