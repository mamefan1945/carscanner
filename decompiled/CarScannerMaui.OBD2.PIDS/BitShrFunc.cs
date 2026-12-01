using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class BitShrFunc : FunctionExtension
{
	private double b;

	private double bitNumber;

	public double calculate()
	{
		return (int)b >> (int)bitNumber;
	}

	public FunctionExtension clone()
	{
		return new BitShrFunc();
	}

	public int getParametersNumber()
	{
		return 2;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			b = parameterValue;
		}
		if (parameterIndex == 1)
		{
			bitNumber = parameterValue;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
