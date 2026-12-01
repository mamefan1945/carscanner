using System.ComponentModel;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class ElectricParkingBrakeService_SportageQL : CustomizableCodingTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public ElectricParkingBrakeService_SportageQL()
	{
		Name = "Electric parking brake service (Kia Sportage QL)";
		Description = "Compatibility: Kia Sportage QL";
		InnerDescription = "Experimental feature, not confirmed" + SupportedItemsDetectorBase.GetAccessKeyWarning;
		RequestHeader = "7D1";
		ResponseHeader = "7D9";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "2FF0";
		Group = CodingGroup.Brakes;
		PreReadCommands = "";
		PreWriteCommands = "20;1003";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Open (Sportage QL)", "4103"));
		Options.Add(new MQBAdaptationOption("Close (Sportage QL)", "4203"));
		PasswordVisible = false;
		MakeChangesToInitialData = false;
	}
}
