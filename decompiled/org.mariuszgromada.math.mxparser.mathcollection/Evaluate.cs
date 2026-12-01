using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class Evaluate
{
	public static double polynomial(double x, double[] coefficients)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (coefficients == null)
		{
			return double.NaN;
		}
		if (coefficients.Length == 0)
		{
			return double.NaN;
		}
		if (coefficients.Length == 1)
		{
			return coefficients[0];
		}
		double num = coefficients[^1];
		if (double.IsNaN(num))
		{
			return double.NaN;
		}
		for (int num2 = coefficients.Length - 2; num2 >= 0; num2--)
		{
			if (double.IsNaN(coefficients[num2]))
			{
				return double.NaN;
			}
			num *= x;
			num += coefficients[num2];
		}
		return num;
	}

	public static double p1evl(double x, double[] coef, int n)
	{
		double num = x + coef[0];
		for (int i = 1; i < n; i++)
		{
			num = num * x + coef[i];
		}
		return num;
	}

	public static double polevl(double x, double[] coef, int n)
	{
		double num = coef[0];
		for (int i = 1; i <= n; i++)
		{
			num = num * x + coef[i];
		}
		return num;
	}
}
