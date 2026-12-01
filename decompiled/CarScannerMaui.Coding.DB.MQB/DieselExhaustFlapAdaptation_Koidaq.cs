namespace CarScannerMaui.Coding.DB.MQB;

internal class DieselExhaustFlapAdaptation_Koidaq : DPFServiceRegeneration
{
	public DieselExhaustFlapAdaptation_Koidaq()
	{
		Name = "Exhaust flap adaptation (Diesel)";
		InnerDescription = "Warning! Not tested!\nCompatibility: Kodiaq (2016-), Tiguan (2016-), etc. 2.0 Diesel";
		Unit = "01";
		startOption = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Start"), "31010433040000");
		cancelOption = new MQBAdaptationOption(Translate.GetString("common_Cancel"), "31020433");
		Options.Add(startOption);
		Options.Add(cancelOption);
		status_string_0102 = "";
		status_string_0104 = "";
		Password = "27971";
		PasswordVisible = true;
	}
}
