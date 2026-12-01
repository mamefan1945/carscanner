using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class SignedFunc : FunctionExtension
{
	private double x;

	public double calculate()
	{
		return (sbyte)(byte)x;
	}

	public FunctionExtension clone()
	{
		return new SignedFunc();
	}

	public int getParametersNumber()
	{
		return 1;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			x = parameterValue;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return CustomPID.DICT_LETTERS[parameterIndex];
	}
}
