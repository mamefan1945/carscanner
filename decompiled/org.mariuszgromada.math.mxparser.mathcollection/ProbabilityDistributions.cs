using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public class ProbabilityDistributions
{
	public static Random randomGenerator = new Random();

	public static double rndUniformContinuous(double a, double b, Random rnd)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (b < a)
		{
			return double.NaN;
		}
		if (a == b)
		{
			return a;
		}
		return a + rnd.NextDouble() * (b - a);
	}

	public static double rndUniformContinuous(double a, double b)
	{
		return rndUniformContinuous(a, b, randomGenerator);
	}

	public static double rndUniformContinuous(Random rnd)
	{
		return rnd.NextDouble();
	}

	public static double randomUniformContinuous()
	{
		return rndUniformContinuous(randomGenerator);
	}

	public static double pdfUniformContinuous(double x, double a, double b)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (b < a)
		{
			return double.NaN;
		}
		if (a == b)
		{
			if (x == a)
			{
				return 1.0;
			}
			return 0.0;
		}
		if (x < a || x > b)
		{
			return 0.0;
		}
		if (x == double.NegativeInfinity)
		{
			return 0.0;
		}
		if (x == double.PositiveInfinity)
		{
			return 0.0;
		}
		return 1.0 / (b - a);
	}

	public static double cdfUniformContinuous(double x, double a, double b)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (b < a)
		{
			return double.NaN;
		}
		if (a == b)
		{
			if (x < a)
			{
				return 0.0;
			}
			return 1.0;
		}
		if (x < a)
		{
			return 0.0;
		}
		if (x >= b)
		{
			return 1.0;
		}
		if (x == double.NegativeInfinity)
		{
			return 0.0;
		}
		if (x == double.PositiveInfinity)
		{
			return 1.0;
		}
		return (x - a) / (b - a);
	}

	public static double qntUniformContinuous(double q, double a, double b)
	{
		if (double.IsNaN(q))
		{
			return double.NaN;
		}
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (q < 0.0 || q > 1.0)
		{
			return double.NaN;
		}
		if (b < a)
		{
			return double.NaN;
		}
		if (a == b)
		{
			if (q == 1.0)
			{
				return b;
			}
			return double.NaN;
		}
		if (q == 0.0)
		{
			return a;
		}
		if (q == 1.0)
		{
			return b;
		}
		return a + q * (b - a);
	}

	public static double rndInteger(int a, int b, Random rnd)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (b < a)
		{
			return double.NaN;
		}
		if (a == b)
		{
			return a;
		}
		int maxValue = b - a + 1;
		return a + rnd.Next(maxValue);
	}

	public static double rndInteger(int a, int b)
	{
		return rndInteger(a, b, randomGenerator);
	}

	public static int rndInteger(Random rnd)
	{
		return rnd.Next(int.MinValue, int.MaxValue);
	}

	public static int rndIndex(int n, Random rnd)
	{
		if (n < 0)
		{
			return -1;
		}
		return rnd.Next(n);
	}

	public static int rndIndex(int n)
	{
		if (n < 0)
		{
			return -1;
		}
		return randomGenerator.Next(n);
	}

	public static int rndInteger()
	{
		return rndInteger(randomGenerator);
	}

	public static double rndNormal(double mean, double stddev, Random rnd)
	{
		if (double.IsNaN(mean))
		{
			return double.NaN;
		}
		if (double.IsNaN(stddev))
		{
			return double.NaN;
		}
		if (rnd == null)
		{
			return double.NaN;
		}
		if (stddev < 0.0)
		{
			return double.NaN;
		}
		if (stddev == 0.0)
		{
			return mean;
		}
		double num6;
		bool flag;
		do
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			double num = rnd.NextDouble();
			double num2 = rnd.NextDouble();
			double num3 = 2.0 * num - 1.0;
			double num4 = 2.0 * num2 - 1.0;
			double num5 = num3 * num3 + num4 * num4;
			if (num5 >= 1.0 || num5 == 0.0)
			{
				num6 = 0.0;
				flag = false;
			}
			else
			{
				double num7 = MathFunctions.sqrt(-2.0 * MathFunctions.ln(num5) / num5);
				num6 = num3 * num7;
				flag = true;
			}
		}
		while (!flag);
		return mean + stddev * num6;
	}

	public static double rndNormal(double mean, double stddev)
	{
		return rndNormal(mean, stddev, randomGenerator);
	}

	public static double pdfNormal(double x, double mean, double stddev)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(mean))
		{
			return double.NaN;
		}
		if (double.IsNaN(stddev))
		{
			return double.NaN;
		}
		if (stddev < 0.0)
		{
			return double.NaN;
		}
		if (stddev == 0.0)
		{
			if (x == mean)
			{
				return 1.0;
			}
			return 0.0;
		}
		if (x == double.NegativeInfinity)
		{
			return 0.0;
		}
		if (x == double.PositiveInfinity)
		{
			return 0.0;
		}
		double num = (x - mean) / stddev;
		return MathFunctions.exp(-0.5 * num * num) / (2.5066282746310007 * stddev);
	}

	public static double cdfNormal(double x, double mean, double stddev)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(mean))
		{
			return double.NaN;
		}
		if (double.IsNaN(stddev))
		{
			return double.NaN;
		}
		if (stddev < 0.0)
		{
			return double.NaN;
		}
		if (stddev == 0.0)
		{
			if (x < mean)
			{
				return 0.0;
			}
			return 1.0;
		}
		if (x == double.NegativeInfinity)
		{
			return 0.0;
		}
		if (x == double.PositiveInfinity)
		{
			return 1.0;
		}
		return 0.5 * SpecialFunctions.erfc((mean - x) / (stddev * 1.4142135623730951));
	}

	public static double qntNormal(double q, double mean, double stddev)
	{
		if (double.IsNaN(q))
		{
			return double.NaN;
		}
		if (double.IsNaN(mean))
		{
			return double.NaN;
		}
		if (double.IsNaN(stddev))
		{
			return double.NaN;
		}
		if (q < 0.0 || q > 1.0)
		{
			return double.NaN;
		}
		if (stddev < 0.0)
		{
			return double.NaN;
		}
		if (stddev == 0.0)
		{
			if (q == 1.0)
			{
				return mean;
			}
			return double.NaN;
		}
		if (q == 0.0)
		{
			return double.NegativeInfinity;
		}
		if (q == 1.0)
		{
			return double.PositiveInfinity;
		}
		return mean - stddev * 1.4142135623730951 * SpecialFunctions.erfcInv(2.0 * q);
	}
}
