using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class SportageQLThrottleAdaptationReset : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public SportageQLThrottleAdaptationReset()
	{
		Name = "Reset throttle adaptation";
		Description = "Compatibility confirmed with: Kia Sportage QL (gasoline)";
		InnerDescription = "With high possibility this would be compatible with most of Hyundai/Kia cars from ~2009 to ~2015." + SupportedItemsDetectorBase.GetAccessKeyWarning;
		Translations.Add(new TranslationItem("ru", "Сброс адаптации дроссельной заслонки", "Совместимость подтверждена с Kia Sportage QL", "С большой долей вероятности совместимо с большинством моделей Hyundai/Kia ~2009 .. ~2015 гг." + SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7E0";
		ResponseHeader = "7E8";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Reset adaptations", "", new TranslationItem("ru", "Сброс адаптаций")));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.EngineAndPowertrain;
		HasCurrentState = false;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		byte[] array = new byte[33]
		{
			177, 178, 179, 180, 181, 182, 183, 184, 186, 187,
			188, 189, 190, 191, 192, 193, 194, 195, 196, 197,
			198, 199, 200, 201, 202, 204, 205, 206, 207, 208,
			209, 210, 211
		};
		List<OBDRequest> list = new List<OBDRequest>(array.Length + 1);
		OBDRequest item = new OBDRequest("1090", "7E0", "", "", Repeat: false);
		list.Add(item);
		byte[] array2 = array;
		foreach (byte b2 in array2)
		{
			OBDRequest item2 = new OBDRequest("30" + b2.ToString("X2") + "04", "7E0", "", "", Repeat: false);
			list.Add(item2);
		}
		App.OBDReader.ReplaceQueue(list);
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.Success;
	}
}
