namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class FunExt : FunctionExtension
{
	private double x;

	private double y;

	public FunExt()
	{
		x = double.NaN;
		y = double.NaN;
	}

	public FunExt(double x, double y)
	{
		this.x = x;
		this.y = y;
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

	public string getParameterName(int parameterIndex)
	{
		return parameterIndex switch
		{
			0 => "x", 
			1 => "y", 
			_ => "", 
		};
	}

	public double calculate()
	{
		return x * y;
	}

	public FunctionExtension clone()
	{
		return new FunExt(x, y);
	}
}
