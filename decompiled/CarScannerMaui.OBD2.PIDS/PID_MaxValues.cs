namespace CarScannerMaui.OBD2.PIDS;

public abstract class PID_MaxValues : PID
{
	public PID_MaxValues(string name, string command)
		: base(name, command)
	{
	}
}
