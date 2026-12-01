using CarScannerMaui.Coding.DB.MQB;

namespace CarScannerMaui.Coding.DB.VAG_OTHER;

internal class MLB_DPF_ServiceReset : DPFServiceRegeneration
{
	public MLB_DPF_ServiceReset()
	{
		Name = "Resettings of DPF learned values";
		InnerDescription = "Use this feature wisely!";
		startOption = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Start"), "31010302040000");
		cancelOption = new MQBAdaptationOption(Translate.GetString("common_Cancel"), "31020302");
		Options.Clear();
		Options.Add(startOption);
		Options.Add(cancelOption);
	}
}
