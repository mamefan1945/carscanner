using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class SetVarOnceFunc : FunctionExtension
{
	private int key;

	private double value;

	public double calculate()
	{
		lock (SetVarFunc.sync)
		{
			SetVarFunc.dict.TryAdd(key, value);
		}
		return value;
	}

	public FunctionExtension clone()
	{
		return new SetVarOnceFunc();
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
