using System.ComponentModel;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class ElectricParkingBrakeService_OptimaJF : CustomizableCodingTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public ElectricParkingBrakeService_OptimaJF()
	{
		Name = "Electric parking brake service (Kia Optima JF)";
		Description = "Compatibility: Kia Optima JF";
		InnerDescription = "Experimental feature, not confirmed" + SupportedItemsDetectorBase.GetAccessKeyWarning;
		RequestHeader = "7D5";
		ResponseHeader = "7DD";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "2FF0";
		OpenSessionCommand = "1003";
		Group = CodingGroup.Brakes;
		PreReadCommands = "";
		PreWriteCommands = "20;1003;2FF01002";
		PostWriteCommands = "";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Start open right", "1103"));
		Options.Add(new MQBAdaptationOption("Stop open right", "1100"));
		Options.Add(new MQBAdaptationOption("Start close right", "1203"));
		Options.Add(new MQBAdaptationOption("Stop close right", "1200"));
		Options.Add(new MQBAdaptationOption("Start open left", "1303"));
		Options.Add(new MQBAdaptationOption("Stop open left", "1300"));
		Options.Add(new MQBAdaptationOption("Start close left", "1403"));
		Options.Add(new MQBAdaptationOption("Stop close left", "1400"));
		Options.Add(new MQBAdaptationOption("Start open (service mode)", "1503"));
		Options.Add(new MQBAdaptationOption("Stop open (service mode)", "1500"));
		Options.Add(new MQBAdaptationOption("Start close (service mode)", "1603"));
		Options.Add(new MQBAdaptationOption("Stop close (service mode)", "1600"));
		Options.Add(new MQBAdaptationOption("Start actuator control - effect", "1703"));
		Options.Add(new MQBAdaptationOption("Stop actuator control - effect", "1700"));
		Options.Add(new MQBAdaptationOption("Start actuator control - lift", "1803"));
		Options.Add(new MQBAdaptationOption("Stop actuator control - lift", "1800"));
		PasswordVisible = false;
		MakeChangesToInitialData = false;
	}
}
