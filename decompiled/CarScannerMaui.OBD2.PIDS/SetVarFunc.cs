using System.Collections.Generic;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class SetVarFunc : FunctionExtension
{
	internal static readonly Dictionary<int, double> dict = new Dictionary<int, double>();

	internal static readonly object sync = new object();

	private int key;

	private double value;

	public double calculate()
	{
		lock (sync)
		{
			dict[key] = value;
		}
		return value;
	}

	public FunctionExtension clone()
	{
		return new SetVarFunc();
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
			key = (int)parameterValue;
		}
		if (parameterIndex == 1)
		{
			value = parameterValue;
		}
	}
}
