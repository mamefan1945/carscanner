using System;
using org.mariuszgromada.math.mxparser;

namespace CarScannerMaui.OBD2.PIDS;

internal class GetTimestampMsFunc : FunctionExtension
{
	public double calculate()
	{
		return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
	}

	public FunctionExtension clone()
	{
		return new GetTimestampMsFunc();
	}

	public string getParameterName(int parameterIndex)
	{
		return "";
	}

	public int getParametersNumber()
	{
		return 1;
	}

	public void setParameterValue(int parameterIndex, double parameterValue)
	{
	}
}
