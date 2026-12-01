using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class BinaryRelations
{
	public static readonly double DEFAULT_COMPARISON_EPSILON = 1E-14;

	internal static double epsilon = DEFAULT_COMPARISON_EPSILON;

	internal static bool epsilonComparison = true;

	public static void setExactComparison()
	{
		epsilonComparison = false;
	}

	public static void setEpsilonComparison()
	{
		epsilonComparison = true;
	}

	public static void setEpsilon(double epsilon)
	{
		if (epsilon > 0.0)
		{
			BinaryRelations.epsilon = epsilon;
		}
	}

	public static void setDefaultEpsilon()
	{
		epsilon = DEFAULT_COMPARISON_EPSILON;
	}

	public static double getEpsilon()
	{
		return epsilon;
	}

	public static bool checkIfEpsilonMode()
	{
		return epsilonComparison;
	}

	public static bool checkIfExactMode()
	{
		return !epsilonComparison;
	}

	public static double eq(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double num = NumberTheory.max(epsilon, MathFunctions.ulp(b));
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			num = 0.0;
		}
		double result = 0.0;
		if (epsilonComparison)
		{
			if (MathFunctions.abs(a - b) <= num)
			{
				result = 1.0;
			}
		}
		else if (a == b)
		{
			result = 1.0;
		}
		return result;
	}

	public static double neq(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double num = NumberTheory.max(epsilon, MathFunctions.ulp(b));
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			num = 0.0;
		}
		double result = 0.0;
		if (epsilonComparison)
		{
			if (MathFunctions.abs(a - b) > num)
			{
				result = 1.0;
			}
		}
		else if (a != b)
		{
			result = 1.0;
		}
		return result;
	}

	public static double lt(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double num = NumberTheory.max(epsilon, MathFunctions.ulp(b));
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			num = 0.0;
		}
		double result = 0.0;
		if (epsilonComparison)
		{
			if (a < b - num)
			{
				result = 1.0;
			}
		}
		else if (a < b)
		{
			result = 1.0;
		}
		return result;
	}

	public static double gt(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double num = NumberTheory.max(epsilon, MathFunctions.ulp(b));
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			num = 0.0;
		}
		double result = 0.0;
		if (epsilonComparison)
		{
			if (a > b + num)
			{
				result = 1.0;
			}
		}
		else if (a > b)
		{
			result = 1.0;
		}
		return result;
	}

	public static double leq(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double num = NumberTheory.max(epsilon, MathFunctions.ulp(b));
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			num = 0.0;
		}
		double result = 0.0;
		if (epsilonComparison)
		{
			if (a <= b + num)
			{
				result = 1.0;
			}
		}
		else if (a <= b)
		{
			result = 1.0;
		}
		return result;
	}

	public static double geq(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double num = NumberTheory.max(epsilon, MathFunctions.ulp(b));
		if (double.IsInfinity(a) || double.IsInfinity(b))
		{
			num = 0.0;
		}
		double result = 0.0;
		if (epsilonComparison)
		{
			if (a >= b - num)
			{
				result = 1.0;
			}
		}
		else if (a >= b)
		{
			result = 1.0;
		}
		return result;
	}
}
