namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class FunExtVar : FunctionExtensionVariadic
{
	public double calculate(params double[] parameters)
	{
		if (parameters == null)
		{
			return double.NaN;
		}
		if (parameters.Length == 0)
		{
			return double.NaN;
		}
		double num = 0.0;
		foreach (double num2 in parameters)
		{
			num += num2;
		}
		return num;
	}

	public FunctionExtensionVariadic clone()
	{
		return new FunExtVar();
	}
}
