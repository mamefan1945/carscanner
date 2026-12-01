namespace CarScannerMaui.Coding.DB.MQB;

internal class DPFServiceRegenerationCVMD : DPFServiceRegeneration
{
	public DPFServiceRegenerationCVMD()
	{
		startOption.Value = "31010305040000";
		cancelOption.Value = "31020305";
		Name += " (EA839: CVMD, etc.)";
	}
}
