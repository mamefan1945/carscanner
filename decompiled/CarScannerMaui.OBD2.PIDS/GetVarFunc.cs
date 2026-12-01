using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class GetVarFunc : FunctionExtension
{
	private int key;

	private double value;

	public double calculate()
	{
		lock (SetVarFunc.sync)
		{
			if (SetVarFunc.dict.TryGetValue(key, out var result))
			{
				return result;
			}
		}
		return value;
	}

	public FunctionExtension clone()
	{
		return new GetVarFunc();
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
