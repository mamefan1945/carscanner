using System;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class SportageQL_ESP_Wheel_Calibration : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public SportageQL_ESP_Wheel_Calibration()
	{
		Name = "SAS (steering wheel position sensor) calibration in ESP system";
		Description = "Compatibility confirmed with: Kia Sportage QL";
		InnerDescription = "With high possibility this would be compatible with many other Hyundai/Kia cars from ~2009 to ~2018WARNING! Experimental feature! If it's not compatible with your car you'll get uncalibrated power steering and different DTC! Think twice before using it!\n" + SupportedItemsDetectorBase.GetAccessKeyWarning;
		Translations.Add(new TranslationItem("ru", "Калибровка SAS (датчик угла поворота руля) в системе ESP", "Совместимость подтверждена с Kia Sportage QL", "С большой долей вероятности совместимо и с другими моделями Hyundai/Kia ~2009 .. ~2018 гг.\nВНИМАНИЕ! Функция экспериментальная и если она не подходит к вашему автомобилю - будет плохо. Подумайте, прежде чем использовать." + SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7D1";
		ResponseHeader = "7D9";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Start", "", new TranslationItem("ru", "Запуск")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.EngineAndPowertrain;
		HasCurrentState = false;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult result = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("1003", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("3101AC01", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseReceived += (OBDRequest req, string data) =>
		{
			if (CheckForSuccessfullResponse(req, data))
			{
				result = CodingRequestResult.Success;
			}
		};
		oBDRequest2.ResponseMarker = "7101";
		OBDRequest oBDRequest3 = new OBDRequest("3101AC02", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest3.ResponseReceived += (OBDRequest req, string data) =>
		{
			if (CheckForSuccessfullResponse(req, data))
			{
				result = CodingRequestResult.Success;
			}
		};
		oBDRequest3.ResponseMarker = "7101";
		OBDRequest oBDRequest4 = new OBDRequest("14FFFFFF", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest5 = new OBDRequest("20", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		App.OBDReader.ReplaceQueue(new OBDRequest[5] { oBDRequest, oBDRequest2, oBDRequest3, oBDRequest4, oBDRequest5 });
		await App.OBDReader.WaitForCommandQueue();
		return result;
	}
}
