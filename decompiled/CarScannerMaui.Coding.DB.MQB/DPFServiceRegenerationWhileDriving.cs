namespace CarScannerMaui.Coding.DB.MQB;

internal class DPFServiceRegenerationWhileDriving : DPFServiceRegeneration
{
	public DPFServiceRegenerationWhileDriving(string addTextToName = "")
	{
		startOption.Value = "3101053D040000";
		cancelOption.Value = "3102053D";
		Name = Translate.GetString("codingDB_DpfServiceRegenerationWhileDriving_Name") + addTextToName;
		InnerDescription = Translate.GetString("codingDB_DpfServiceRegenerationWhileDriving_InnerDescription");
	}
}
