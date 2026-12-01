namespace CarScannerMaui.OBD2.PIDS;

internal class PID_ATRV : PIDWithFloatValueFormula
{
	public override bool IsAvailable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public PID_ATRV()
		: base("ATRV", (byte[] data) =>
		{
			double num = (int)data[1];
			num /= 10.0;
			double num2 = (int)data[2];
			num2 /= 100.0;
			return (double)(int)data[0] + num + num2;
		}, UnitsHelper.Units.volts)
	{
		Minimum = 9.0;
		Maximum = 15.0;
		Id = 0;
	}
}
