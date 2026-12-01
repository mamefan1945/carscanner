using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.Renault;

internal class ESPConfigAutoRestore : CustomizableCodingTemplate
{
	private ESPConfig currentConfig;

	public ESPConfigAutoRestore()
	{
		Group = CodingGroup.Other;
		Name = "EPS Configuration automatic resoration";
		InnerDescription = "This item supports only a limited number of ESP configurations for automatic restoration. You can use change settings manually if your vehicle configuration is not supported";
		TranslationItem item = new TranslationItem("ru", "Автоматическое восстановление конфигурации EPS (ЭУР)", "", "Этот пункт поддерживает ограниченное число конфигураций автомобилей. Если конфигурация Вашего автомобиля не поддерживается, воспользуйтесь ручным изменением параметров конфигурации EPS (ЭУР)");
		Translations.Add(item);
		ValueType = AdaptationValueTypes.OptionType;
		RequestHeader = "742";
		ResponseHeader = "762";
		Protocol = "6";
		PasswordVisible = false;
		MakeChangesToInitialData = false;
		OpenSessionCommand = "1003";
		ReadModeAndAddress = "22F188";
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		Options.Clear();
		CurrentState = "";
		if (string.IsNullOrEmpty(ReadModeAndAddress))
		{
			return CodingRequestResult.Success;
		}
		Tuple<byte[], CodingRequestResult> tuple = await GetCurrentStateRawData(password);
		CodingRequestResult item = tuple.Item2;
		byte[] item2 = tuple.Item1;
		if (item != CodingRequestResult.Success)
		{
			CurrentState = CustomizableCodingTemplate.CodingRequestResultToString(item);
			return item;
		}
		string ident = Encoding.ASCII.GetString(item2);
		ESPConfig eSPConfig = BuildDB().FirstOrDefault((ESPConfig eSPConfig2) => eSPConfig2.Ident == ident);
		if (eSPConfig != null)
		{
			CurrentState = ident;
			currentConfig = eSPConfig;
			Options.Add(new MQBAdaptationOption("START", ident));
			return CodingRequestResult.Success;
		}
		Options.Clear();
		CurrentState = "Config not supported";
		return CodingRequestResult.NotSupported;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		BuildDefaultBeforeAndAfterCommands();
		if (currentConfig == null)
		{
			return CodingRequestResult.NotSupported;
		}
		int counter = 1;
		Progress<string> internalProgress = new Progress<string>((string str) =>
		{
			string format = Translate.GetString("coding_progress_step");
			format = string.Format(format, counter, currentConfig.Data.Count);
			progress?.Report(format + "\n" + str);
		});
		foreach (KeyValuePair<string, string> kvp in currentConfig.Data)
		{
			CodingRequestResult step_result = await new CustomizableCodingTemplate
			{
				Name = "EPS Config $" + kvp.Key,
				ValueType = AdaptationValueTypes.InputHexDataType,
				Protocol = Protocol,
				RequestHeader = RequestHeader,
				ResponseHeader = ResponseHeader,
				MakeChangesToInitialData = true,
				ReadModeAndAddress = "22" + kvp.Key,
				WriteModeAndAddress = "2E" + kvp.Key,
				OpenSessionCommand = "1003"
			}.Execute("", kvp.Value, kvp.Value, internalProgress);
			if (step_result != CodingRequestResult.Success)
			{
				await (App.GetCurrentPage()?.DisplayAlert("Error!", "Error in $" + kvp.Value + ": " + MQBAdaptationTemplate.CodingRequestResultToString(step_result), "OK"));
				return step_result;
			}
			counter++;
		}
		OBDRequest pid = new OBDRequest("1101", "742", BeforeCommands, AfterCommands, Repeat: false);
		App.OBDReader.ReplaceQueue(pid);
		await App.OBDReader.WaitForCommandQueue();
		return CodingRequestResult.Success;
	}

	private List<ESPConfig> BuildDB()
	{
		List<ESPConfig> list = new List<ESPConfig>();
		list.Add(new ESPConfig("285043733R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "01"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("85048908R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "01"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285049726R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "01"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285043733R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "01"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285047876R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "02"), ("01D0", "01"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285048594R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "02"), ("01D0", "01"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285042167R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "00"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "00"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285044180R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "00"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "00"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285040084R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "00"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		list.Add(new ESPConfig("285048999R", ("01C7", "00"), ("01E7", "00"), ("01C6", "00"), ("01C3", "01"), ("017D", "00"), ("01D0", "00"), ("01CE", "00"), ("01CF", "0F"), ("012A", "01"), ("01CB", "00"), ("0168", "05"), ("C000", "01"), ("C200", "01"), ("01CD", "01")));
		return list;
	}
}
