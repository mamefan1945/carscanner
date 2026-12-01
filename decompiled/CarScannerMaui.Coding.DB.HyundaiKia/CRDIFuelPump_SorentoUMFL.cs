using System;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class CRDIFuelPump_SorentoUMFL : MQBAdaptationTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	protected volatile bool stopRequested;

	protected TimeSpan targetFinishTime = TimeSpan.Zero;

	protected string openSessionCmd = "1003";

	protected string startPumpCmd = "310102860201";

	protected string continuePumpCmd = "3101028601";

	public CRDIFuelPump_SorentoUMFL()
	{
		Name = "Fuel system air remove (gen.3)";
		Description = "Compatibility: Hyundai/KIA with CRDI ~2016 .. ~2018";
		InnerDescription = "Use this with ignition turned ON, engine NOT started." + SupportedItemsDetectorBase.GetAccessKeyWarning;
		Translations.Add(new TranslationItem("ru", "Удаление воздуха из топливой системы (прокачка топливной системы). Поколение 3", "Совместимость: Hyundai/Kia с дизельными двигателями ~2016 .. ~2018", SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		RequestHeader = "7E0";
		ResponseHeader = "7E8";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Start") + " var.1", "01"));
		Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Start") + " var.2", "02"));
		Options.Add(new MQBAdaptationOption(Translate.GetString("coding_Stop"), "03"));
		PasswordVisible = false;
		PasswordHint = "";
		CurrentState = "";
		Group = CodingGroup.EngineAndPowertrain;
		HasCurrentState = false;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		CodingRequestResult result = CodingRequestResult.Success;
		OBDRequest oBDRequest = new OBDRequest(startPumpCmd, "7E0", "", "", Repeat: false);
		OBDRequest oBDRequest2 = new OBDRequest(continuePumpCmd, "7E0", "", "", Repeat: false);
		OBDRequest oBDRequest3 = new OBDRequest("2701", "7E0", "", "", Repeat: false);
		OBDRequest oBDRequest4 = new OBDRequest("2702", "7E0", "", "", Repeat: false);
		KiaUMCRDI27Generator.SetPasswordDecodeFor2701(oBDRequest3);
		oBDRequest2.ResponseReceived += (OBDRequest request, string data) =>
		{
			if (data == null || data.Contains("NO DATA") || OBDDataReader.FilterHexAndNewLineOnly(data).Contains("037F" + continuePumpCmd.Substring(0, 2)))
			{
				result = CodingRequestResult.UnknownError;
			}
			else if (!stopRequested && !(App.OBDReader.stopwatch.Elapsed > targetFinishTime))
			{
				App.OBDReader.AddRequestToQueue(request);
			}
		};
		switch (value)
		{
		case "01":
		case "02":
		{
			if (value == "01")
			{
				openSessionCmd = "1081";
			}
			else if (value == "02")
			{
				openSessionCmd = "1003";
			}
			OBDRequest oBDRequest5 = new OBDRequest(openSessionCmd, "7E0", "", "", Repeat: false);
			stopRequested = false;
			OBDRequest[] new_queue = new OBDRequest[5] { oBDRequest5, oBDRequest3, oBDRequest4, oBDRequest, oBDRequest2 };
			targetFinishTime = App.OBDReader.stopwatch.Elapsed + TimeSpan.FromSeconds(30L);
			App.OBDReader.ReplaceQueue(new_queue);
			await App.OBDReader.WaitForCommandQueue();
			return result;
		}
		case "03":
			stopRequested = true;
			break;
		}
		return result;
	}
}
