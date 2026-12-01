using System.ComponentModel;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class ElectricParkingBrakeService_OptimaTF : CustomizableCodingTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public ElectricParkingBrakeService_OptimaTF()
	{
		Name = "Electric parking brake service (Kia Optima TF, Hyundai I40 VF)";
		Description = "Compatibility: Kia Optima TF, Hyundai I40 VF";
		InnerDescription = "Experimental feature, not confirmed" + SupportedItemsDetectorBase.GetAccessKeyWarning;
		RequestHeader = "7D5";
		ResponseHeader = "7DD";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "30";
		Group = CodingGroup.Brakes;
		PreReadCommands = "";
		PreWriteCommands = "20;1090";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Open", "0107"));
		Options.Add(new MQBAdaptationOption("Close", "0207"));
		PasswordVisible = false;
		MakeChangesToInitialData = false;
	}
}
