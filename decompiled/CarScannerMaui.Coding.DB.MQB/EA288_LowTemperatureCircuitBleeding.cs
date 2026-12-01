namespace CarScannerMaui.Coding.DB.MQB;

internal class EA288_LowTemperatureCircuitBleeding : DPFServiceRegeneration
{
	public EA288_LowTemperatureCircuitBleeding()
	{
		Name = "EA288 Bleeding of Low Temperature Circuit Cooling (255 sec.)";
		InnerDescription = "Compatibility: EA288 Diesel";
		Unit = "01";
		startOption = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Start"), "310103FD0400FF");
		cancelOption = new MQBAdaptationOption(Translate.GetString("common_Cancel"), "310203FD");
		Options.Add(startOption);
		Options.Add(cancelOption);
		status_string_0102 = "";
		status_string_0104 = "";
		Password = "27971";
		PasswordVisible = true;
	}
}
