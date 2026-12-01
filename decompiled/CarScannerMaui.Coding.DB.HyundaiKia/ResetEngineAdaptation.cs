using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class ResetEngineAdaptation : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public ResetEngineAdaptation()
	{
		Name = "Reset engine control unit adaptations";
		Description = "Compatibility confirmed with: Kia Picanto TA.";
		InnerDescription = "With high possibility this would be compatible with most of Hyundai/Kia cars from ~2009 to ~2015." + SupportedItemsDetectorBase.GetAccessKeyWarning;
		Translations.Add(new TranslationItem("ru", "Сброс адаптаций блока управления двигателем", "Совместимость подтверждена с Kia Picanto TA", "С большой долей вероятности совместимо с большинством моделей Hyundai/Kia ~2009 .. ~2015 гг." + SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7E0";
		ResponseHeader = "7E8";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset adaptations (var.1)", "11FA", new TranslationItem("ru", "Сброс адаптаций (вар.1)")));
		Options.Add(new MQBAdaptationOption("Reset adaptations (var.2)", "117A", new TranslationItem("ru", "Сброс адаптаций (вар.2)")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.EngineAndPowertrain;
		HasCurrentState = false;
	}

	protected override void BuildDefaultBeforeAndAfterCommands()
	{
		BeforeCommands = "ATSP6;ATSH7E0;ATCRA7E8";
		AfterCommands = "ATAR;ATSH7DF";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		return CodingRequestResult.Success;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult requestResult = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		new SemaphoreSlim(0, 1);
		OBDRequest oBDRequest = new OBDRequest(value, RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest.ResponseMarker = "51";
		oBDRequest.ResponseReceived += (OBDRequest request2, string data) =>
		{
			if (data == null)
			{
				requestResult = CodingRequestResult.NoData;
			}
			if (data.Contains("NO DATA"))
			{
				requestResult = CodingRequestResult.NoData;
			}
			string text = OBDDataReader.FilterHexAndNewLineOnly(data);
			if (text.Contains("7F1178") || text.Contains("51"))
			{
				requestResult = CodingRequestResult.Success;
			}
		};
		OBDRequest oBDRequest2 = new OBDRequest("1003", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		OBDRequest req_openSession1090 = new OBDRequest("1090", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			ELMFormat = ELMFormat.CAN11bit
		};
		oBDRequest2.ResponseMarker = "50";
		req_openSession1090.ResponseMarker = "50";
		oBDRequest2.ResponseReceived += (OBDRequest req1, string data1) =>
		{
			if (!CAN11bitHelper.IsNoDataOrNegativeResponse(req1, data1))
			{
				List<OBDRequest> queueCopy = App.OBDReader.GetQueueCopy();
				queueCopy.Remove(req_openSession1090);
				App.OBDReader.ReplaceQueue(queueCopy);
			}
		};
		App.OBDReader.ReplaceQueue(new OBDRequest[3] { oBDRequest2, req_openSession1090, oBDRequest });
		await App.OBDReader.WaitForCommandQueue();
		return requestResult;
	}
}
