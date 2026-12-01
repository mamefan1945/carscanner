using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class ShortSignedFunc : FunctionExtension
{
	private double A;

	private double B;

	public double calculate()
	{
		return (short)((int)A * 256 + (int)B);
	}

	public FunctionExtension clone()
	{
		return new ShortSignedFunc();
	}

	public int getParametersNumber()
	{
		return 2;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			A = parameterValue;
		}
		if (parameterIndex == 1)
		{
			B = parameterValue;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
