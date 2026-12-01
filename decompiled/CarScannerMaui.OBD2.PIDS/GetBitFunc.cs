using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class GetBitFunc : FunctionExtension
{
	private double x;

	private double y;

	public static bool GetBit0_7(byte b, int bitNumber)
	{
		return (b & (1 << bitNumber)) != 0;
	}

	public double calculate()
	{
		if (GetBit0_7((byte)x, (int)y))
		{
			return 1.0;
		}
		return 0.0;
	}

	public FunctionExtension clone()
	{
		return new GetBitFunc();
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}

	public int getParametersNumber()
	{
		return 2;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			x = parameterValue;
		}
		if (parameterIndex == 1)
		{
			y = parameterValue;
		}
	}
}
