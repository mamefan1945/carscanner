using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class MinFunc : FunctionExtension
{
	private double a;

	private double b;

	public double calculate()
	{
		if (!(a < b))
		{
			return b;
		}
		return a;
	}

	public FunctionExtension clone()
	{
		return new MinFunc();
	}

	public int getParametersNumber()
	{
		return 2;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			a = parameterValue;
		}
		if (parameterIndex == 1)
		{
			b = parameterValue;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
