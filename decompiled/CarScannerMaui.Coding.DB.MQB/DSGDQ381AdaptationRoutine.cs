namespace CarScannerMaui.Coding.DB.MQB;

internal class DSGDQ381AdaptationRoutine : DSGAdaptationRoutine
{
	public DSGDQ381AdaptationRoutine()
	{
		startOption.Value = "310103800000";
		Name = Translate.GetString("codingDB_DsgAdaptationDq200Dq250Dq500_Name").Replace("(DQ200, DQ250, DQ500)", "(DQ381)");
	}
}
