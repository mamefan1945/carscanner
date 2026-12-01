namespace CarScannerMaui.Coding.DB.Renault;

internal class RenaultFapVer3 : RenaultFapVer2
{
	public RenaultFapVer3()
	{
		opt_start.Value = "3101020D00";
		opt_stop.Value = "3102020D00";
		regenStateCommand = "3103020D00";
	}
}
