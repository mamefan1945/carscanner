using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class Int32Func : FunctionExtension
{
	private double A;

	private double B;

	private double C;

	private double D;

	public double calculate()
	{
		return A * 16777216.0 + B * 65536.0 + C * 256.0 + D;
	}

	public FunctionExtension clone()
	{
		return new Int32Func();
	}

	public int getParametersNumber()
	{
		return 4;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		switch (parameterIndex)
		{
		case 0:
			A = parameterValue;
			break;
		case 1:
			B = parameterValue;
			break;
		case 2:
			C = parameterValue;
			break;
		case 3:
			D = parameterValue;
			break;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
