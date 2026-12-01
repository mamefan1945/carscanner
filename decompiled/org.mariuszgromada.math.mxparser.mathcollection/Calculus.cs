using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class Calculus
{
	public const int LEFT_DERIVATIVE = 1;

	public const int RIGHT_DERIVATIVE = 2;

	public const int GENERAL_DERIVATIVE = 3;

	public static double integralTrapezoid(Expression f, Argument x, double a, double b, double eps, int maxSteps)
	{
		double num = 0.5 * (b - a);
		double num2 = mXparser.getFunctionValue(f, x, a) + mXparser.getFunctionValue(f, x, b) + 2.0 * mXparser.getFunctionValue(f, x, a + num);
		double num3 = num2 * num * 0.5;
		double num4 = 0.0;
		double num5 = a;
		int num6 = 1;
		for (int i = 1; i <= maxSteps; i++)
		{
			num6 += num6;
			num5 = a + 0.5 * num;
			num4 = num3;
			for (int j = 1; j <= num6; j++)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num2 += 2.0 * mXparser.getFunctionValue(f, x, num5);
				num5 += num;
			}
			num *= 0.5;
			num3 = num2 * num * 0.5;
			if (Math.Abs(num3 - num4) <= eps)
			{
				return num3;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num3;
	}

	public static double derivative(Expression f, Argument x, double x0, int derType, double eps, int maxSteps)
	{
		int num = 0;
		double num2 = 2.0 * eps;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		num6 = ((derType != 1) ? 0.1 : (-0.1));
		if (derType == 1 || derType == 2)
		{
			num3 = mXparser.getFunctionValue(f, x, x0);
			num4 = (mXparser.getFunctionValue(f, x, x0 + num6) - num3) / num6;
		}
		else
		{
			num4 = (mXparser.getFunctionValue(f, x, x0 + num6) - mXparser.getFunctionValue(f, x, x0 - num6)) / (2.0 * num6);
		}
		do
		{
			num5 = num4;
			num6 /= 2.0;
			num4 = ((derType != 1 && derType != 2) ? ((mXparser.getFunctionValue(f, x, x0 + num6) - mXparser.getFunctionValue(f, x, x0 - num6)) / (2.0 * num6)) : ((mXparser.getFunctionValue(f, x, x0 + num6) - num3) / num6));
			num2 = Math.Abs(num4 - num5);
			num++;
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		while (num < maxSteps && (num2 > eps || double.IsNaN(num4)));
		return num4;
	}

	public static double derivativeNth(Expression f, double n, Argument x, double x0, int derType, double eps, int maxSteps)
	{
		n = Math.Round(n);
		int num = 0;
		double num2 = 2.0 * eps;
		double num3 = 0.0;
		double num4 = 0.01;
		double num5 = 0.0;
		if (derType == 2)
		{
			for (int i = 1; (double)i <= n; i++)
			{
				num5 += MathFunctions.binomCoeff(-1.0, n - (double)i) * MathFunctions.binomCoeff(n, i) * mXparser.getFunctionValue(f, x, x0 + (double)i * num4);
			}
		}
		else
		{
			for (int j = 1; (double)j <= n; j++)
			{
				num5 += MathFunctions.binomCoeff(-1.0, j) * MathFunctions.binomCoeff(n, j) * mXparser.getFunctionValue(f, x, x0 - (double)j * num4);
			}
		}
		num5 /= Math.Pow(num4, n);
		do
		{
			num3 = num5;
			num4 /= 2.0;
			num5 = 0.0;
			if (derType == 2)
			{
				for (int k = 1; (double)k <= n; k++)
				{
					num5 += MathFunctions.binomCoeff(-1.0, n - (double)k) * MathFunctions.binomCoeff(n, k) * mXparser.getFunctionValue(f, x, x0 + (double)k * num4);
				}
			}
			else
			{
				for (int l = 1; (double)l <= n; l++)
				{
					num5 += MathFunctions.binomCoeff(-1.0, l) * MathFunctions.binomCoeff(n, l) * mXparser.getFunctionValue(f, x, x0 - (double)l * num4);
				}
			}
			num5 /= Math.Pow(num4, n);
			num2 = Math.Abs(num5 - num3);
			num++;
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		while (num < maxSteps && (num2 > eps || double.IsNaN(num5)));
		return num5;
	}

	public static double forwardDifference(Expression f, Argument x, double x0)
	{
		if (double.IsNaN(x0))
		{
			return double.NaN;
		}
		double argumentValue = x.getArgumentValue();
		double result = mXparser.getFunctionValue(f, x, x0 + 1.0) - mXparser.getFunctionValue(f, x, x0);
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double forwardDifference(Expression f, Argument x)
	{
		double argumentValue = x.getArgumentValue();
		if (double.IsNaN(argumentValue))
		{
			return double.NaN;
		}
		double num = f.calculate();
		x.setArgumentValue(argumentValue + 1.0);
		double result = f.calculate() - num;
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double backwardDifference(Expression f, Argument x, double x0)
	{
		if (double.IsNaN(x0))
		{
			return double.NaN;
		}
		double argumentValue = x.getArgumentValue();
		double result = mXparser.getFunctionValue(f, x, x0) - mXparser.getFunctionValue(f, x, x0 - 1.0);
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double backwardDifference(Expression f, Argument x)
	{
		double argumentValue = x.getArgumentValue();
		if (double.IsNaN(argumentValue))
		{
			return double.NaN;
		}
		double num = f.calculate();
		x.setArgumentValue(argumentValue - 1.0);
		double result = num - f.calculate();
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double forwardDifference(Expression f, double h, Argument x, double x0)
	{
		if (double.IsNaN(x0))
		{
			return double.NaN;
		}
		double argumentValue = x.getArgumentValue();
		double result = mXparser.getFunctionValue(f, x, x0 + h) - mXparser.getFunctionValue(f, x, x0);
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double forwardDifference(Expression f, double h, Argument x)
	{
		double argumentValue = x.getArgumentValue();
		if (double.IsNaN(argumentValue))
		{
			return double.NaN;
		}
		double num = f.calculate();
		x.setArgumentValue(argumentValue + h);
		double result = f.calculate() - num;
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double backwardDifference(Expression f, double h, Argument x, double x0)
	{
		if (double.IsNaN(x0))
		{
			return double.NaN;
		}
		double argumentValue = x.getArgumentValue();
		double result = mXparser.getFunctionValue(f, x, x0) - mXparser.getFunctionValue(f, x, x0 - h);
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double backwardDifference(Expression f, double h, Argument x)
	{
		double argumentValue = x.getArgumentValue();
		if (double.IsNaN(argumentValue))
		{
			return double.NaN;
		}
		double num = f.calculate();
		x.setArgumentValue(argumentValue - h);
		double result = num - f.calculate();
		x.setArgumentValue(argumentValue);
		return result;
	}

	public static double solveBrent(Expression f, Argument x, double a, double b, double eps, double maxSteps)
	{
		if (b < a)
		{
			double num = a;
			a = b;
			b = num;
		}
		double num2 = mXparser.getFunctionValue(f, x, a);
		double num3 = mXparser.getFunctionValue(f, x, b);
		if (MathFunctions.abs(num2) <= eps)
		{
			return a;
		}
		if (MathFunctions.abs(num3) <= eps)
		{
			return b;
		}
		if (b == a)
		{
			return double.NaN;
		}
		if (num2 * num3 > 0.0)
		{
			bool flag = false;
			for (int i = 0; (double)i < maxSteps; i++)
			{
				double num4 = ProbabilityDistributions.rndUniformContinuous(a, b);
				double num5 = ProbabilityDistributions.rndUniformContinuous(a, b);
				if (num5 < num4)
				{
					double num6 = num4;
					num4 = num5;
					num5 = num6;
				}
				num2 = mXparser.getFunctionValue(f, x, num4);
				num3 = mXparser.getFunctionValue(f, x, num5);
				if (MathFunctions.abs(num2) <= eps)
				{
					return num4;
				}
				if (MathFunctions.abs(num3) <= eps)
				{
					return num5;
				}
				if (num2 * num3 < 0.0)
				{
					flag = true;
					a = num4;
					b = num5;
					break;
				}
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
			}
			if (!flag)
			{
				return double.NaN;
			}
		}
		double num7 = a;
		double num8 = num7;
		double num9 = mXparser.getFunctionValue(f, x, num7);
		if (MathFunctions.abs(num2) < MathFunctions.abs(num3))
		{
			double num10 = a;
			a = b;
			b = num10;
			double num11 = num2;
			num2 = num3;
			num3 = num11;
		}
		bool flag2 = true;
		int num12 = 0;
		while (MathFunctions.abs(num3) > eps && MathFunctions.abs(b - a) > eps && (double)num12 < maxSteps)
		{
			double num16;
			if (num2 != num9 && num3 != num9)
			{
				double num13 = a * num3 * num9 / ((num2 - num3) * (num2 - num9));
				double num14 = b * num2 * num9 / ((num3 - num2) * (num3 - num9));
				double num15 = num7 * num2 * num3 / ((num9 - num2) * (num9 - num3));
				num16 = num13 + num14 + num15;
			}
			else
			{
				num16 = b - num3 * (b - a) / (num3 - num2);
			}
			if (num16 < 3.0 * (a + b) / 4.0 || num16 > b || (flag2 && MathFunctions.abs(num16 - b) >= MathFunctions.abs(b - num7) / 2.0) || (!flag2 && MathFunctions.abs(num16 - b) >= MathFunctions.abs(num7 - num8) / 2.0))
			{
				num16 = (a + b) / 2.0;
				flag2 = true;
			}
			else
			{
				flag2 = true;
			}
			double functionValue = mXparser.getFunctionValue(f, x, num16);
			num8 = num7;
			num7 = b;
			num9 = num3;
			if (num2 * functionValue < 0.0)
			{
				b = num16;
			}
			else
			{
				a = num16;
			}
			if (MathFunctions.abs(num2) < MathFunctions.abs(num3))
			{
				double num17 = a;
				a = b;
				b = num17;
				double num18 = num2;
				num2 = num3;
				num3 = num18;
			}
			num12++;
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return MathFunctions.round(b, MathFunctions.decimalDigitsBefore(eps) - 1);
	}
}
