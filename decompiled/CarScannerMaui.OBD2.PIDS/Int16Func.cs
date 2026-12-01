using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class Int16Func : FunctionExtension
{
	private double A;

	private double B;

	public double calculate()
	{
		return A * 256.0 + B;
	}

	public FunctionExtension clone()
	{
		return new Int16Func();
	}

	public int getParametersNumber()
	{
		return 2;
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
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
