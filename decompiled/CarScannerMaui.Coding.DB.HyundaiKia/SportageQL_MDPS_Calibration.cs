using System;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class SportageQL_MDPS_Calibration : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public SportageQL_MDPS_Calibration()
	{
		Name = "ASP (steering wheel position sensor) calibration  in power steering unit for Mando C-Type and R-Type";
		Description = "Compatibility confirmed with: Kia Sportage QL";
		InnerDescription = "With high possibility this would be compatible with many other Hyundai/Kia cars from ~2009 to ~2018WARNING! Experimental feature! If it's not compatible with your car you'll get uncalibrated power steering and different DTC! Think twice before using it!\n" + SupportedItemsDetectorBase.GetAccessKeyWarning;
		Translations.Add(new TranslationItem("ru", "Калибровка ASP (датчик угла поворота руля) в системе ЭУР (для Mando C-Type и R-Type)", "Совместимость подтверждена с Kia Sportage QL", "С большой долей вероятности совместимо и с другими моделями Hyundai/Kia ~2009 .. ~2018 гг.\nВНИМАНИЕ! Функция экспериментальная и если она не подходит к вашему автомобилю - будет плохо. Подумайте, прежде чем использовать." + SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7D4";
		ResponseHeader = "7DC";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Start", "", new TranslationItem("ru", "Запуск")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.ServiceProcedures;
		HasCurrentState = false;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult result = CodingRequestResult.UnknownError;
		BuildDefaultBeforeAndAfterCommands();
		OBDRequest oBDRequest = new OBDRequest("1090", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest("31010000", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest2.ResponseReceived += (OBDRequest req, string data) =>
		{
			if (CheckForSuccessfullResponse(req, data))
			{
				result = CodingRequestResult.Success;
			}
		};
		oBDRequest2.ResponseMarker = "7101";
		OBDRequest oBDRequest3 = new OBDRequest("310100FF", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		oBDRequest3.ResponseReceived += (OBDRequest req, string data) =>
		{
			if (CheckForSuccessfullResponse(req, data))
			{
				result = CodingRequestResult.Success;
			}
		};
		oBDRequest3.ResponseMarker = "7101";
		OBDRequest oBDRequest4 = new OBDRequest("1101", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest5 = new OBDRequest("3E00", RequestHeader, BeforeCommands, AfterCommands, Repeat: false)
		{
			DoNotDecode = true
		};
		OBDRequest oBDRequest6 = new OBDRequest("144000", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest oBDRequest7 = new OBDRequest("20", RequestHeader, BeforeCommands, AfterCommands, Repeat: false);
		OBDRequest request = new SeedKeySteeringDB().GetRequest(BeforeCommands, AfterCommands);
		App.OBDReader.ReplaceQueue(new OBDRequest[16]
		{
			oBDRequest, oBDRequest2, oBDRequest3, request, oBDRequest4, oBDRequest5, oBDRequest5, oBDRequest5, oBDRequest5, oBDRequest5,
			oBDRequest5, oBDRequest5, oBDRequest5, oBDRequest5, oBDRequest6, oBDRequest7
		});
		await App.OBDReader.WaitForCommandQueue();
		return result;
	}
}
