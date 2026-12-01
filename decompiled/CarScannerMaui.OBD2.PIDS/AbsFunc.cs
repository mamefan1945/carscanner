using System;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class AbsFunc : FunctionExtension
{
	private double a;

	public double calculate()
	{
		return Math.Abs(a);
	}

	public FunctionExtension clone()
	{
		return new AbsFunc();
	}

	public int getParametersNumber()
	{
		return 1;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
		if (parameterIndex == 0)
		{
			a = parameterValue;
		}
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}
}
