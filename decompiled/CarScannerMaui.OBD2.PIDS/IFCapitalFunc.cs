using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class IFCapitalFunc : FunctionExtension
{
	private double A;

	private double B;

	private double C;

	public double calculate()
	{
		if (A == 1.0)
		{
			return B;
		}
		return C;
	}

	public FunctionExtension clone()
	{
		return new IFCapitalFunc();
	}

	public int getParametersNumber()
	{
		return 3;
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
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
