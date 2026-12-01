using System;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class MQBMultimediaRestart : MQBServiceProcedure
{
	public MQBMultimediaRestart()
	{
		Name = "Restart mutltimedia system";
		Description = "After applying some codings you need to restart your multimedia system for changes to take effect";
		Unit = "5F";
		MQBAdaptationOption item = new MQBAdaptationOption("Restart", "1102", new TranslationItem("ru", "Перезагрузка"));
		Translations.Add(new TranslationItem("ru", "Перезагрузить мультимедийную систему", "После применения некоторых кодировок необходимо перезагрузить мультимедийную систему, чтобы изменения вступили в силу."));
		Group = CodingGroup.Multimedia;
		Options.Add(item);
	}

	protected override async Task<CodingRequestResult> OptionExecute(string optionValue, IProgress<string> progress)
	{
		SemaphoreSlim semaphore = new SemaphoreSlim(0, 1);
		CodingRequestResult codingResult = CodingRequestResult.UnknownError;
		OBDRequest oBDRequest = new OBDRequest(optionValue, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data != null)
			{
				data = OBDDataReader.FilterHexAndNewLineOnly(data);
				if (data.Contains("7F1178") || data.Contains("51"))
				{
					progress.Report(MQBAdaptationTemplate.CodingRequestResultToString(CodingRequestResult.Success));
					codingResult = CodingRequestResult.Success;
				}
			}
			semaphore.Release();
		};
		App.OBDReader.AddRequestToQueue(oBDRequest);
		await semaphore.WaitAsync();
		return codingResult;
	}
}
