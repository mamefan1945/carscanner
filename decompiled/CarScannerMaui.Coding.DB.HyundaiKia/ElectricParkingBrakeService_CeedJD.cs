using System.ComponentModel;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class ElectricParkingBrakeService_CeedJD : CustomizableCodingTemplate, IServiceProcedure, ICodingContainer, INotifyPropertyChanged
{
	public ElectricParkingBrakeService_CeedJD()
	{
		Name = "Electric parking brake service (Kia Ceed JD)";
		Description = "Compatibility: Kia Ceed JD";
		InnerDescription = "Experimental feature, not confirmed";
		RequestHeader = "7D5";
		ResponseHeader = "7DD";
		ReadModeAndAddress = "";
		WriteModeAndAddress = "30";
		Group = CodingGroup.Brakes;
		PreReadCommands = "";
		PreWriteCommands = "20;1090";
		ValueType = AdaptationValueTypes.OptionType;
		Options.Add(new MQBAdaptationOption("Open", "0101"));
		Options.Add(new MQBAdaptationOption("Close", "0201"));
		PasswordVisible = false;
		MakeChangesToInitialData = false;
	}
}
