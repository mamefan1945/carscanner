using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class MathFunctions
{
	public static double bellNumber(int n)
	{
		double result = double.NaN;
		if (n > 1)
		{
			n--;
			long[,] array = new long[n + 1, n + 1];
			array[0, 0] = 1L;
			array[1, 0] = 1L;
			for (int i = 1; i <= n; i++)
			{
				for (int j = 0; j < i; j++)
				{
					array[i, j + 1] = array[i - 1, j] + array[i, j];
				}
				if (i < n)
				{
					array[i + 1, 0] = array[i, i];
				}
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
			}
			result = array[n, n];
		}
		else if (n >= 0)
		{
			result = 1.0;
		}
		return result;
	}

	public static double bellNumber(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		return bellNumber((int)Math.Round(n));
	}

	public static double eulerNumber(int n, int k)
	{
		if (n < 0)
		{
			return double.NaN;
		}
		if (k < 0)
		{
			return 0.0;
		}
		if (n == 0)
		{
			if (k == 0)
			{
				return 1.0;
			}
			return 0.0;
		}
		return (double)(k + 1) * eulerNumber(n - 1, k) + (double)(n - k) * eulerNumber(n - 1, k - 1);
	}

	public static double eulerNumber(double n, double k)
	{
		if (double.IsNaN(n) || double.IsNaN(k))
		{
			return double.NaN;
		}
		return eulerNumber((int)Math.Round(n), (int)Math.Round(k));
	}

	public static double factorial(int n)
	{
		double num = double.NaN;
		if (n >= 0)
		{
			if (n < 2)
			{
				num = 1.0;
			}
			else
			{
				num = 1.0;
				for (int i = 1; i <= n; i++)
				{
					num *= (double)i;
				}
			}
		}
		return num;
	}

	public static double factorial(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		return factorial((int)Math.Round(n));
	}

	public static double binomCoeff(double n, long k)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (k >= 0)
		{
			double num = 1.0;
			if (k > 0)
			{
				for (long num2 = 0L; num2 <= k - 1; num2++)
				{
					num *= n - (double)num2;
				}
			}
			double num3 = 1.0;
			if (k > 1)
			{
				for (long num4 = 1L; num4 <= k; num4++)
				{
					num3 *= (double)num4;
				}
			}
			result = num / num3;
		}
		return result;
	}

	public static double binomCoeff(double n, double k)
	{
		if (double.IsNaN(n) || double.IsNaN(k))
		{
			return double.NaN;
		}
		return binomCoeff(n, (long)Math.Round(k));
	}

	public static double numberOfPermutations(double n, long k)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (k >= 0)
		{
			double num = 1.0;
			if (k > 0)
			{
				for (long num2 = 0L; num2 <= k - 1; num2++)
				{
					num *= n - (double)num2;
				}
			}
			result = num;
		}
		return result;
	}

	public static double numberOfPermutations(double n, double k)
	{
		if (double.IsNaN(n) || double.IsNaN(k))
		{
			return double.NaN;
		}
		return numberOfPermutations(n, (long)Math.Round(k));
	}

	public static double bernoulliNumber(int m, int n)
	{
		double num = double.NaN;
		if (m >= 0 && n >= 0)
		{
			num = 0.0;
			for (int i = 0; i <= m; i++)
			{
				for (int j = 0; j <= i; j++)
				{
					num += Math.Pow(-1.0, j) * binomCoeff(i, j) * (Math.Pow(n + j, m) / (double)(i + 1));
					if (mXparser.isCurrentCalculationCancelled())
					{
						return double.NaN;
					}
				}
			}
		}
		return num;
	}

	public static double bernoulliNumber(double m, double n)
	{
		if (double.IsNaN(m) || double.IsNaN(n))
		{
			return double.NaN;
		}
		return bernoulliNumber((int)Math.Round(m), (int)Math.Round(n));
	}

	public static double Stirling1Number(int n, int k)
	{
		if (k > n)
		{
			return 0.0;
		}
		if (n == 0)
		{
			if (k == 0)
			{
				return 1.0;
			}
			return 0.0;
		}
		if (k == 0)
		{
			if (n == 0)
			{
				return 1.0;
			}
			return 0.0;
		}
		return (double)(n - 1) * Stirling1Number(n - 1, k) + Stirling1Number(n - 1, k - 1);
	}

	public static double Stirling1Number(double n, double k)
	{
		if (double.IsNaN(n) || double.IsNaN(k))
		{
			return double.NaN;
		}
		return Stirling1Number((int)Math.Round(n), (int)Math.Round(k));
	}

	public static double Stirling2Number(int n, int k)
	{
		if (k > n)
		{
			return 0.0;
		}
		if (n == 0)
		{
			if (k == 0)
			{
				return 1.0;
			}
			return 0.0;
		}
		if (k == 0)
		{
			if (n == 0)
			{
				return 1.0;
			}
			return 0.0;
		}
		if (mXparser.isCurrentCalculationCancelled())
		{
			return double.NaN;
		}
		return (double)k * Stirling2Number(n - 1, k) + Stirling2Number(n - 1, k - 1);
	}

	public static double Stirling2Number(double n, double k)
	{
		if (double.IsNaN(n) || double.IsNaN(k))
		{
			return double.NaN;
		}
		return Stirling2Number((int)Math.Round(n), (int)Math.Round(k));
	}

	public static double worpitzkyNumber(int n, int k)
	{
		double num = double.NaN;
		if (n >= 0 && k >= 0 && k <= n)
		{
			num = 0.0;
			for (int i = 0; i <= k; i++)
			{
				num += Math.Pow(-1.0, i + k) * Math.Pow(i + 1, n) * binomCoeff(k, i);
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
			}
		}
		return num;
	}

	public static double worpitzkyNumber(double n, double k)
	{
		if (double.IsNaN(n) || double.IsNaN(k))
		{
			return double.NaN;
		}
		return worpitzkyNumber((int)Math.Round(n), (int)Math.Round(k));
	}

	public static double harmonicNumber(int n)
	{
		if (n <= 0)
		{
			return 0.0;
		}
		if (n == 1)
		{
			return 1.0;
		}
		double num = 1.0;
		for (double num2 = 2.0; num2 <= (double)n; num2++)
		{
			num += 1.0 / num2;
		}
		return num;
	}

	public static double harmonicNumber(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		return harmonicNumber((int)Math.Round(n));
	}

	public static double harmonicNumber(double x, int n)
	{
		if (double.IsNaN(x) || x < 0.0)
		{
			return double.NaN;
		}
		if (n <= 0)
		{
			return 0.0;
		}
		if (n == 1)
		{
			return x;
		}
		double num = 1.0;
		for (double num2 = 2.0; num2 <= (double)n; num2++)
		{
			num += 1.0 / power(num2, x);
		}
		return num;
	}

	public static double harmonicNumber(double x, double n)
	{
		if (double.IsNaN(x) || double.IsNaN(n))
		{
			return double.NaN;
		}
		return harmonicNumber(x, (int)Math.Round(n));
	}

	public static double catalanNumber(int n)
	{
		return binomCoeff(2 * n, n) * div(1.0, n + 1);
	}

	public static double catalanNumber(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		return catalanNumber((int)Math.Round(n));
	}

	public static double fibonacciNumber(int n)
	{
		if (n < 0)
		{
			return double.NaN;
		}
		switch (n)
		{
		case 0:
			return 0.0;
		case 1:
			return 1.0;
		default:
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			return fibonacciNumber(n - 1) + fibonacciNumber(n - 2);
		}
	}

	public static double fibonacciNumber(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		return fibonacciNumber((int)Math.Round(n));
	}

	public static double lucasNumber(int n)
	{
		if (n < 0)
		{
			return double.NaN;
		}
		switch (n)
		{
		case 0:
			return 2.0;
		case 1:
			return 1.0;
		default:
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			return lucasNumber(n - 1) + lucasNumber(n - 2);
		}
	}

	public static double lucasNumber(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		return lucasNumber((int)Math.Round(n));
	}

	public static double kroneckerDelta(double i, double j)
	{
		if (double.IsNaN(i) || double.IsNaN(j))
		{
			return double.NaN;
		}
		if (i == j)
		{
			return 1.0;
		}
		return 0.0;
	}

	public static double kroneckerDelta(int i, int j)
	{
		if (i == j)
		{
			return 1.0;
		}
		return 0.0;
	}

	public static double continuedFraction(params double[] sequence)
	{
		if (sequence == null)
		{
			return double.NaN;
		}
		if (sequence.Length == 0)
		{
			return double.NaN;
		}
		double num = 0.0;
		if (sequence.Length == 1)
		{
			return sequence[0];
		}
		int num2 = sequence.Length - 1;
		for (int num3 = num2; num3 >= 0; num3--)
		{
			double num4 = sequence[num3];
			if (double.IsNaN(num4))
			{
				return double.NaN;
			}
			if (num3 == num2)
			{
				num = num4;
			}
			else
			{
				if (num == 0.0)
				{
					return double.NaN;
				}
				num = num4 + 1.0 / num;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num;
	}

	private static double continuedPolynomial(int n, double[] x)
	{
		if (x == null)
		{
			return double.NaN;
		}
		if (x.Length == 0)
		{
			return double.NaN;
		}
		switch (n)
		{
		case 0:
			return 1.0;
		case 1:
			return x[0];
		default:
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			return x[n - 1] * continuedPolynomial(n - 1, x) + continuedPolynomial(n - 2, x);
		}
	}

	public static double continuedPolynomial(params double[] x)
	{
		if (x == null)
		{
			return double.NaN;
		}
		if (x.Length == 0)
		{
			return double.NaN;
		}
		for (int i = 0; i < x.Length; i++)
		{
			if (double.IsNaN(x[i]))
			{
				return double.NaN;
			}
		}
		return continuedPolynomial(x.Length, x);
	}

	public static double eulerPolynomial(int m, double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		double num = double.NaN;
		if (m >= 0)
		{
			num = 0.0;
			for (int i = 0; i <= m; i++)
			{
				for (int j = 0; j <= i; j++)
				{
					num += Math.Pow(-1.0, j) * binomCoeff(i, j) * Math.Pow(x + (double)j, m);
					if (mXparser.isCurrentCalculationCancelled())
					{
						return double.NaN;
					}
				}
				num /= Math.Pow(2.0, i);
			}
		}
		return num;
	}

	public static double eulerPolynomial(double m, double x)
	{
		if (double.IsNaN(m) || double.IsNaN(x))
		{
			return double.NaN;
		}
		return eulerPolynomial((int)Math.Round(m), (int)Math.Round(x));
	}

	public static double chi(double x, double a, double b)
	{
		if (double.IsNaN(x) || double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (!double.IsNaN(x) && !double.IsNaN(a) && !double.IsNaN(b))
		{
			result = ((!(x > a) || !(x < b)) ? 0.0 : 1.0);
		}
		return result;
	}

	public static double chi_LR(double x, double a, double b)
	{
		if (double.IsNaN(x) || double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (!double.IsNaN(x) && !double.IsNaN(a) && !double.IsNaN(b))
		{
			result = ((!(x >= a) || !(x <= b)) ? 0.0 : 1.0);
		}
		return result;
	}

	public static double chi_L(double x, double a, double b)
	{
		if (double.IsNaN(x) || double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (!double.IsNaN(x) && !double.IsNaN(a) && !double.IsNaN(b))
		{
			result = ((!(x >= a) || !(x < b)) ? 0.0 : 1.0);
		}
		return result;
	}

	public static double chi_R(double x, double a, double b)
	{
		if (double.IsNaN(x) || double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (!double.IsNaN(x) && !double.IsNaN(a) && !double.IsNaN(b))
		{
			result = ((!(x > a) || !(x <= b)) ? 0.0 : 1.0);
		}
		return result;
	}

	public static double power(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		if (a >= 0.0)
		{
			return Math.Pow(a, b);
		}
		if (abs(b) >= 1.0)
		{
			return Math.Pow(a, b);
		}
		if (b == 0.0)
		{
			return Math.Pow(a, b);
		}
		double num = 1.0 / abs(b);
		double num2 = Math.Round(num);
		if (abs(num - num2) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			if ((long)num2 % 2 == 1)
			{
				if (b > 0.0)
				{
					return 0.0 - Math.Pow(abs(a), 1.0 / num);
				}
				return 0.0 - Math.Pow(abs(a), -1.0 / num);
			}
			return double.NaN;
		}
		return double.NaN;
	}

	public static double root(double n, double x)
	{
		if (double.IsNaN(n) || double.IsNaN(n))
		{
			return double.NaN;
		}
		if (double.IsInfinity(n) || double.IsInfinity(n))
		{
			return double.NaN;
		}
		if (n < 0.0 - BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (abs(n) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			if (abs(x) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return 0.0;
			}
			if (abs(x - 1.0) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return 1.0;
			}
			return double.NaN;
		}
		long num = (long)floor(n);
		switch (num)
		{
		case 1L:
			return x;
		case 2L:
			return sqrt(x);
		default:
			if (num % 2 == 1)
			{
				if (x >= 0.0)
				{
					return Math.Pow(x, 1.0 / (double)num);
				}
				return 0.0 - Math.Pow(abs(x), 1.0 / (double)num);
			}
			if (x >= 0.0)
			{
				return Math.Pow(x, 1.0 / (double)num);
			}
			return double.NaN;
		}
	}

	public static double tetration(double a, double n)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		if (double.IsPositiveInfinity(n))
		{
			if (abs(a - MathConstants.EXP_MINUS_E) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return 1.0 / Math.E;
			}
			if (abs(a - MathConstants.EXP_1_OVER_E) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return Math.E;
			}
			if (a > MathConstants.EXP_MINUS_E && a < MathConstants.EXP_1_OVER_E)
			{
				return SpecialFunctions.lambertW(0.0 - ln(a), 0.0) / (0.0 - ln(a));
			}
			if (a > MathConstants.EXP_1_OVER_E)
			{
				return double.PositiveInfinity;
			}
			if (a < MathConstants.EXP_MINUS_E)
			{
				return double.NaN;
			}
		}
		if (n < 0.0 - BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (abs(n) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			if (abs(a) > BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return 1.0;
			}
			return double.NaN;
		}
		n = floor(n);
		if (n == 0.0)
		{
			if (abs(a) > BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return 1.0;
			}
			return double.NaN;
		}
		if (abs(a) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return 0.0;
		}
		if (n == 1.0)
		{
			return a;
		}
		double num = a;
		for (double num2 = 2.0; num2 <= n; num2++)
		{
			num = Math.Pow(a, num);
		}
		return num;
	}

	public static double mod(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		return a % b;
	}

	public static double div(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (b != 0.0)
		{
			result = a / b;
		}
		return result;
	}

	public static double sin(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (mXparser.checkIfDegreesMode())
		{
			a *= Math.PI / 180.0;
		}
		return Math.Sin(a);
	}

	public static double cos(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (mXparser.checkIfDegreesMode())
		{
			a *= Math.PI / 180.0;
		}
		return Math.Cos(a);
	}

	public static double tan(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (mXparser.checkIfDegreesMode())
		{
			a *= Math.PI / 180.0;
		}
		return Math.Tan(a);
	}

	public static double ctan(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (mXparser.checkIfDegreesMode())
		{
			a *= Math.PI / 180.0;
		}
		double result = double.NaN;
		double num = Math.Tan(a);
		if (num != 0.0)
		{
			result = 1.0 / num;
		}
		return result;
	}

	public static double sec(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (mXparser.checkIfDegreesMode())
		{
			a *= Math.PI / 180.0;
		}
		double result = double.NaN;
		double num = Math.Cos(a);
		if (num != 0.0)
		{
			result = 1.0 / num;
		}
		return result;
	}

	public static double cosec(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (mXparser.checkIfDegreesMode())
		{
			a *= Math.PI / 180.0;
		}
		double result = double.NaN;
		double num = Math.Sin(a);
		if (num != 0.0)
		{
			result = 1.0 / num;
		}
		return result;
	}

	public static double asin(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.Asin(a);
		if (mXparser.checkIfDegreesMode())
		{
			return num / (Math.PI / 180.0);
		}
		return num;
	}

	public static double acos(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.Acos(a);
		if (mXparser.checkIfDegreesMode())
		{
			return num / (Math.PI / 180.0);
		}
		return num;
	}

	public static double atan(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.Atan(a);
		if (mXparser.checkIfDegreesMode())
		{
			return num / (Math.PI / 180.0);
		}
		return num;
	}

	public static double actan(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.Atan(1.0 / a);
		if (mXparser.checkIfDegreesMode())
		{
			return num / (Math.PI / 180.0);
		}
		return num;
	}

	public static double asec(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.Acos(1.0 / a);
		if (mXparser.checkIfDegreesMode())
		{
			return num / (Math.PI / 180.0);
		}
		return num;
	}

	public static double acosec(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.Asin(1.0 / a);
		if (mXparser.checkIfDegreesMode())
		{
			return num / (Math.PI / 180.0);
		}
		return num;
	}

	public static double ln(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Log(a);
	}

	public static double log2(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Log(a) / Math.Log(2.0);
	}

	public static double log10(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Log10(a);
	}

	public static double rad(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return a * (Math.PI / 180.0);
	}

	public static double exp(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Exp(a);
	}

	public static double sqrt(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Sqrt(a);
	}

	public static double sinh(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Sinh(a);
	}

	public static double cosh(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Cosh(a);
	}

	public static double tanh(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Tanh(a);
	}

	public static double coth(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		double num = Math.Tanh(a);
		if (num != 0.0)
		{
			result = 1.0 / num;
		}
		return result;
	}

	public static double sech(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		double num = Math.Cosh(a);
		if (num != 0.0)
		{
			result = 1.0 / num;
		}
		return result;
	}

	public static double csch(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		double num = Math.Sinh(a);
		if (num != 0.0)
		{
			result = 1.0 / num;
		}
		return result;
	}

	public static double deg(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return a * (180.0 / Math.PI);
	}

	public static double abs(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Abs(a);
	}

	public static double sgn(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Sign(a);
	}

	public static double floor(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Floor(a);
	}

	public static double ceil(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Ceiling(a);
	}

	public static double arsinh(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Log(a + Math.Sqrt(a * a + 1.0));
	}

	public static double arcosh(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		return Math.Log(a + Math.Sqrt(a * a - 1.0));
	}

	public static double artanh(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (1.0 - a != 0.0)
		{
			result = 0.5 * Math.Log((1.0 + a) / (1.0 - a));
		}
		return result;
	}

	public static double arcoth(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (a - 1.0 != 0.0)
		{
			result = 0.5 * Math.Log((a + 1.0) / (a - 1.0));
		}
		return result;
	}

	public static double arsech(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (a != 0.0)
		{
			result = Math.Log((1.0 + Math.Sqrt(1.0 - a * a)) / a);
		}
		return result;
	}

	public static double arcsch(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double result = double.NaN;
		if (a != 0.0)
		{
			result = Math.Log(1.0 / a + Math.Sqrt(1.0 + a * a) / Math.Abs(a));
		}
		return result;
	}

	public static double sa(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = Math.PI * a;
		double result = double.NaN;
		if (num != 0.0)
		{
			result = Math.Sin(num) / num;
		}
		return result;
	}

	public static double sinc(double a)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		double num = double.NaN;
		if (a != 0.0)
		{
			if (mXparser.checkIfDegreesMode())
			{
				return Math.Sin(a * (Math.PI / 180.0)) / a;
			}
			return Math.Sin(a) / a;
		}
		return 1.0;
	}

	public static double log(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		double result = double.NaN;
		double num = Math.Log(b);
		if (num != 0.0)
		{
			result = Math.Log(a) / num;
		}
		return result;
	}

	public static double round(double value, int places)
	{
		if (double.IsNaN(value))
		{
			return double.NaN;
		}
		if (double.IsInfinity(value))
		{
			return value;
		}
		if (places < 0)
		{
			return double.NaN;
		}
		try
		{
			return Convert.ToDouble(Math.Round(Convert.ToDecimal(value), places, MidpointRounding.AwayFromZero));
		}
		catch (Exception)
		{
			return value;
		}
	}

	public static double roundHalfUp(double value, int places)
	{
		if (double.IsNaN(value))
		{
			return double.NaN;
		}
		if (places < 0)
		{
			return double.NaN;
		}
		if (double.IsNegativeInfinity(value))
		{
			return double.NegativeInfinity;
		}
		if (double.IsPositiveInfinity(value))
		{
			return double.PositiveInfinity;
		}
		if (value == 0.0)
		{
			return 0.0;
		}
		double num = 1.0;
		double result = value;
		if (value < 0.0)
		{
			num = -1.0;
			value = 0.0 - value;
		}
		int num2 = ulpDecimalDigitsBefore(value);
		if (num2 <= 0)
		{
			return num * Math.Floor(value);
		}
		if (places > num2)
		{
			return result;
		}
		double num3 = 1.0;
		for (int i = 0; i < places; i++)
		{
			num3 = Math.Floor(num3 * 10.0);
		}
		double num4 = value * num3;
		double num5 = Math.Floor(num4);
		if (Math.Abs(num4 - num5) >= 0.5)
		{
			num5 = Math.Floor(num5 + 1.0);
		}
		return Math.Floor(num * num5) / num3;
	}

	public static double roundDown(double value, int places)
	{
		if (double.IsNaN(value))
		{
			return double.NaN;
		}
		if (places < 0)
		{
			return double.NaN;
		}
		if (value == double.NegativeInfinity)
		{
			return double.NegativeInfinity;
		}
		if (value == double.PositiveInfinity)
		{
			return double.PositiveInfinity;
		}
		if (value == 0.0)
		{
			return 0.0;
		}
		double num = 1.0;
		double result = value;
		if (value < 0.0)
		{
			num = -1.0;
			value = 0.0 - value;
		}
		int num2 = ulpDecimalDigitsBefore(value);
		if (num2 <= 0)
		{
			return num * Math.Floor(value);
		}
		if (places > num2)
		{
			return result;
		}
		double num3 = 1.0;
		for (int i = 0; i < places; i++)
		{
			num3 = Math.Floor(num3 * 10.0);
		}
		double num4 = Math.Floor(value * num3);
		return Math.Floor(num * num4) / num3;
	}

	public static double roundUlp(double number)
	{
		if (double.IsNaN(number) || double.IsInfinity(number) || number == 0.0)
		{
			return number;
		}
		int num = ulpDecimalDigitsBefore(number);
		if (num >= 1)
		{
			return round(number, num - 5);
		}
		if (num == 0)
		{
			return round(number, 0);
		}
		return number;
	}

	public static double integerPart(double x)
	{
		if (x > 0.0)
		{
			return Math.Floor(x);
		}
		if (x < 0.0)
		{
			return 0.0 - Math.Floor(0.0 - x);
		}
		return 0.0;
	}

	public static int decimalDigitsBefore(double value)
	{
		if (value == 0.0)
		{
			return -1;
		}
		if (value <= 1E-322)
		{
			return 322;
		}
		if (value <= 1E-321)
		{
			return 321;
		}
		if (value <= 1E-320)
		{
			return 320;
		}
		if (value <= 1E-319)
		{
			return 319;
		}
		if (value <= 1E-318)
		{
			return 318;
		}
		if (value <= 1E-317)
		{
			return 317;
		}
		if (value <= 1E-316)
		{
			return 316;
		}
		if (value <= 1E-315)
		{
			return 315;
		}
		if (value <= 1E-314)
		{
			return 314;
		}
		if (value <= 1E-313)
		{
			return 313;
		}
		if (value <= 1E-312)
		{
			return 312;
		}
		if (value <= 1E-311)
		{
			return 311;
		}
		if (value <= 1E-310)
		{
			return 310;
		}
		if (value <= 1E-309)
		{
			return 309;
		}
		if (value <= 1E-308)
		{
			return 308;
		}
		if (value <= 1E-307)
		{
			return 307;
		}
		if (value <= 1E-306)
		{
			return 306;
		}
		if (value <= 1E-305)
		{
			return 305;
		}
		if (value <= 1E-304)
		{
			return 304;
		}
		if (value <= 1E-303)
		{
			return 303;
		}
		if (value <= 1E-302)
		{
			return 302;
		}
		if (value <= 1E-301)
		{
			return 301;
		}
		if (value <= 1E-300)
		{
			return 300;
		}
		if (value <= 1E-299)
		{
			return 299;
		}
		if (value <= 1E-298)
		{
			return 298;
		}
		if (value <= 1E-297)
		{
			return 297;
		}
		if (value <= 1E-296)
		{
			return 296;
		}
		if (value <= 1E-295)
		{
			return 295;
		}
		if (value <= 1E-294)
		{
			return 294;
		}
		if (value <= 1E-293)
		{
			return 293;
		}
		if (value <= 1E-292)
		{
			return 292;
		}
		if (value <= 1E-291)
		{
			return 291;
		}
		if (value <= 1E-290)
		{
			return 290;
		}
		if (value <= 1E-289)
		{
			return 289;
		}
		if (value <= 1E-288)
		{
			return 288;
		}
		if (value <= 1E-287)
		{
			return 287;
		}
		if (value <= 1E-286)
		{
			return 286;
		}
		if (value <= 1E-285)
		{
			return 285;
		}
		if (value <= 1E-284)
		{
			return 284;
		}
		if (value <= 1E-283)
		{
			return 283;
		}
		if (value <= 1E-282)
		{
			return 282;
		}
		if (value <= 1E-281)
		{
			return 281;
		}
		if (value <= 1E-280)
		{
			return 280;
		}
		if (value <= 1E-279)
		{
			return 279;
		}
		if (value <= 1E-278)
		{
			return 278;
		}
		if (value <= 1E-277)
		{
			return 277;
		}
		if (value <= 1E-276)
		{
			return 276;
		}
		if (value <= 1E-275)
		{
			return 275;
		}
		if (value <= 1E-274)
		{
			return 274;
		}
		if (value <= 1E-273)
		{
			return 273;
		}
		if (value <= 1E-272)
		{
			return 272;
		}
		if (value <= 1E-271)
		{
			return 271;
		}
		if (value <= 1E-270)
		{
			return 270;
		}
		if (value <= 1E-269)
		{
			return 269;
		}
		if (value <= 1E-268)
		{
			return 268;
		}
		if (value <= 1E-267)
		{
			return 267;
		}
		if (value <= 1E-266)
		{
			return 266;
		}
		if (value <= 1E-265)
		{
			return 265;
		}
		if (value <= 1E-264)
		{
			return 264;
		}
		if (value <= 1E-263)
		{
			return 263;
		}
		if (value <= 1E-262)
		{
			return 262;
		}
		if (value <= 1E-261)
		{
			return 261;
		}
		if (value <= 1E-260)
		{
			return 260;
		}
		if (value <= 1E-259)
		{
			return 259;
		}
		if (value <= 1E-258)
		{
			return 258;
		}
		if (value <= 1E-257)
		{
			return 257;
		}
		if (value <= 1E-256)
		{
			return 256;
		}
		if (value <= 1E-255)
		{
			return 255;
		}
		if (value <= 1E-254)
		{
			return 254;
		}
		if (value <= 1E-253)
		{
			return 253;
		}
		if (value <= 1E-252)
		{
			return 252;
		}
		if (value <= 1E-251)
		{
			return 251;
		}
		if (value <= 1E-250)
		{
			return 250;
		}
		if (value <= 1E-249)
		{
			return 249;
		}
		if (value <= 1E-248)
		{
			return 248;
		}
		if (value <= 1E-247)
		{
			return 247;
		}
		if (value <= 1E-246)
		{
			return 246;
		}
		if (value <= 1E-245)
		{
			return 245;
		}
		if (value <= 1E-244)
		{
			return 244;
		}
		if (value <= 1E-243)
		{
			return 243;
		}
		if (value <= 1E-242)
		{
			return 242;
		}
		if (value <= 1E-241)
		{
			return 241;
		}
		if (value <= 1E-240)
		{
			return 240;
		}
		if (value <= 1E-239)
		{
			return 239;
		}
		if (value <= 1E-238)
		{
			return 238;
		}
		if (value <= 1E-237)
		{
			return 237;
		}
		if (value <= 1E-236)
		{
			return 236;
		}
		if (value <= 1E-235)
		{
			return 235;
		}
		if (value <= 1E-234)
		{
			return 234;
		}
		if (value <= 1E-233)
		{
			return 233;
		}
		if (value <= 1E-232)
		{
			return 232;
		}
		if (value <= 1E-231)
		{
			return 231;
		}
		if (value <= 1E-230)
		{
			return 230;
		}
		if (value <= 1E-229)
		{
			return 229;
		}
		if (value <= 1E-228)
		{
			return 228;
		}
		if (value <= 1E-227)
		{
			return 227;
		}
		if (value <= 1E-226)
		{
			return 226;
		}
		if (value <= 1E-225)
		{
			return 225;
		}
		if (value <= 1E-224)
		{
			return 224;
		}
		if (value <= 1E-223)
		{
			return 223;
		}
		if (value <= 1E-222)
		{
			return 222;
		}
		if (value <= 1E-221)
		{
			return 221;
		}
		if (value <= 1E-220)
		{
			return 220;
		}
		if (value <= 1E-219)
		{
			return 219;
		}
		if (value <= 1E-218)
		{
			return 218;
		}
		if (value <= 1E-217)
		{
			return 217;
		}
		if (value <= 1E-216)
		{
			return 216;
		}
		if (value <= 1E-215)
		{
			return 215;
		}
		if (value <= 1E-214)
		{
			return 214;
		}
		if (value <= 1E-213)
		{
			return 213;
		}
		if (value <= 1E-212)
		{
			return 212;
		}
		if (value <= 1E-211)
		{
			return 211;
		}
		if (value <= 1E-210)
		{
			return 210;
		}
		if (value <= 1E-209)
		{
			return 209;
		}
		if (value <= 1E-208)
		{
			return 208;
		}
		if (value <= 1E-207)
		{
			return 207;
		}
		if (value <= 1E-206)
		{
			return 206;
		}
		if (value <= 1E-205)
		{
			return 205;
		}
		if (value <= 1E-204)
		{
			return 204;
		}
		if (value <= 1E-203)
		{
			return 203;
		}
		if (value <= 1E-202)
		{
			return 202;
		}
		if (value <= 1E-201)
		{
			return 201;
		}
		if (value <= 1E-200)
		{
			return 200;
		}
		if (value <= 1E-199)
		{
			return 199;
		}
		if (value <= 1E-198)
		{
			return 198;
		}
		if (value <= 1E-197)
		{
			return 197;
		}
		if (value <= 1E-196)
		{
			return 196;
		}
		if (value <= 1E-195)
		{
			return 195;
		}
		if (value <= 1E-194)
		{
			return 194;
		}
		if (value <= 1E-193)
		{
			return 193;
		}
		if (value <= 1E-192)
		{
			return 192;
		}
		if (value <= 1E-191)
		{
			return 191;
		}
		if (value <= 1E-190)
		{
			return 190;
		}
		if (value <= 1E-189)
		{
			return 189;
		}
		if (value <= 1E-188)
		{
			return 188;
		}
		if (value <= 1E-187)
		{
			return 187;
		}
		if (value <= 1E-186)
		{
			return 186;
		}
		if (value <= 1E-185)
		{
			return 185;
		}
		if (value <= 1E-184)
		{
			return 184;
		}
		if (value <= 1E-183)
		{
			return 183;
		}
		if (value <= 1E-182)
		{
			return 182;
		}
		if (value <= 1E-181)
		{
			return 181;
		}
		if (value <= 1E-180)
		{
			return 180;
		}
		if (value <= 1E-179)
		{
			return 179;
		}
		if (value <= 1E-178)
		{
			return 178;
		}
		if (value <= 1E-177)
		{
			return 177;
		}
		if (value <= 1E-176)
		{
			return 176;
		}
		if (value <= 1E-175)
		{
			return 175;
		}
		if (value <= 1E-174)
		{
			return 174;
		}
		if (value <= 1E-173)
		{
			return 173;
		}
		if (value <= 1E-172)
		{
			return 172;
		}
		if (value <= 1E-171)
		{
			return 171;
		}
		if (value <= 1E-170)
		{
			return 170;
		}
		if (value <= 1E-169)
		{
			return 169;
		}
		if (value <= 1E-168)
		{
			return 168;
		}
		if (value <= 1E-167)
		{
			return 167;
		}
		if (value <= 1E-166)
		{
			return 166;
		}
		if (value <= 1E-165)
		{
			return 165;
		}
		if (value <= 1E-164)
		{
			return 164;
		}
		if (value <= 1E-163)
		{
			return 163;
		}
		if (value <= 1E-162)
		{
			return 162;
		}
		if (value <= 1E-161)
		{
			return 161;
		}
		if (value <= 1E-160)
		{
			return 160;
		}
		if (value <= 1E-159)
		{
			return 159;
		}
		if (value <= 1E-158)
		{
			return 158;
		}
		if (value <= 1E-157)
		{
			return 157;
		}
		if (value <= 1E-156)
		{
			return 156;
		}
		if (value <= 1E-155)
		{
			return 155;
		}
		if (value <= 1E-154)
		{
			return 154;
		}
		if (value <= 1E-153)
		{
			return 153;
		}
		if (value <= 1E-152)
		{
			return 152;
		}
		if (value <= 1E-151)
		{
			return 151;
		}
		if (value <= 1E-150)
		{
			return 150;
		}
		if (value <= 1E-149)
		{
			return 149;
		}
		if (value <= 1E-148)
		{
			return 148;
		}
		if (value <= 1E-147)
		{
			return 147;
		}
		if (value <= 1E-146)
		{
			return 146;
		}
		if (value <= 1E-145)
		{
			return 145;
		}
		if (value <= 1E-144)
		{
			return 144;
		}
		if (value <= 1E-143)
		{
			return 143;
		}
		if (value <= 1E-142)
		{
			return 142;
		}
		if (value <= 1E-141)
		{
			return 141;
		}
		if (value <= 1E-140)
		{
			return 140;
		}
		if (value <= 1E-139)
		{
			return 139;
		}
		if (value <= 1E-138)
		{
			return 138;
		}
		if (value <= 1E-137)
		{
			return 137;
		}
		if (value <= 1E-136)
		{
			return 136;
		}
		if (value <= 1E-135)
		{
			return 135;
		}
		if (value <= 1E-134)
		{
			return 134;
		}
		if (value <= 1E-133)
		{
			return 133;
		}
		if (value <= 1E-132)
		{
			return 132;
		}
		if (value <= 1E-131)
		{
			return 131;
		}
		if (value <= 1E-130)
		{
			return 130;
		}
		if (value <= 1E-129)
		{
			return 129;
		}
		if (value <= 1E-128)
		{
			return 128;
		}
		if (value <= 1E-127)
		{
			return 127;
		}
		if (value <= 1E-126)
		{
			return 126;
		}
		if (value <= 1E-125)
		{
			return 125;
		}
		if (value <= 1E-124)
		{
			return 124;
		}
		if (value <= 1E-123)
		{
			return 123;
		}
		if (value <= 1E-122)
		{
			return 122;
		}
		if (value <= 1E-121)
		{
			return 121;
		}
		if (value <= 1E-120)
		{
			return 120;
		}
		if (value <= 1E-119)
		{
			return 119;
		}
		if (value <= 1E-118)
		{
			return 118;
		}
		if (value <= 1E-117)
		{
			return 117;
		}
		if (value <= 1E-116)
		{
			return 116;
		}
		if (value <= 1E-115)
		{
			return 115;
		}
		if (value <= 1E-114)
		{
			return 114;
		}
		if (value <= 1E-113)
		{
			return 113;
		}
		if (value <= 1E-112)
		{
			return 112;
		}
		if (value <= 1E-111)
		{
			return 111;
		}
		if (value <= 1E-110)
		{
			return 110;
		}
		if (value <= 1E-109)
		{
			return 109;
		}
		if (value <= 1E-108)
		{
			return 108;
		}
		if (value <= 1E-107)
		{
			return 107;
		}
		if (value <= 1E-106)
		{
			return 106;
		}
		if (value <= 1E-105)
		{
			return 105;
		}
		if (value <= 1E-104)
		{
			return 104;
		}
		if (value <= 1E-103)
		{
			return 103;
		}
		if (value <= 1E-102)
		{
			return 102;
		}
		if (value <= 1E-101)
		{
			return 101;
		}
		if (value <= 1E-100)
		{
			return 100;
		}
		if (value <= 1E-99)
		{
			return 99;
		}
		if (value <= 1E-98)
		{
			return 98;
		}
		if (value <= 1E-97)
		{
			return 97;
		}
		if (value <= 1E-96)
		{
			return 96;
		}
		if (value <= 1E-95)
		{
			return 95;
		}
		if (value <= 1E-94)
		{
			return 94;
		}
		if (value <= 1E-93)
		{
			return 93;
		}
		if (value <= 1E-92)
		{
			return 92;
		}
		if (value <= 1E-91)
		{
			return 91;
		}
		if (value <= 1E-90)
		{
			return 90;
		}
		if (value <= 1E-89)
		{
			return 89;
		}
		if (value <= 1E-88)
		{
			return 88;
		}
		if (value <= 1E-87)
		{
			return 87;
		}
		if (value <= 1E-86)
		{
			return 86;
		}
		if (value <= 1E-85)
		{
			return 85;
		}
		if (value <= 1E-84)
		{
			return 84;
		}
		if (value <= 1E-83)
		{
			return 83;
		}
		if (value <= 1E-82)
		{
			return 82;
		}
		if (value <= 1E-81)
		{
			return 81;
		}
		if (value <= 1E-80)
		{
			return 80;
		}
		if (value <= 1E-79)
		{
			return 79;
		}
		if (value <= 1E-78)
		{
			return 78;
		}
		if (value <= 1E-77)
		{
			return 77;
		}
		if (value <= 1E-76)
		{
			return 76;
		}
		if (value <= 1E-75)
		{
			return 75;
		}
		if (value <= 1E-74)
		{
			return 74;
		}
		if (value <= 1E-73)
		{
			return 73;
		}
		if (value <= 1E-72)
		{
			return 72;
		}
		if (value <= 1E-71)
		{
			return 71;
		}
		if (value <= 1E-70)
		{
			return 70;
		}
		if (value <= 1E-69)
		{
			return 69;
		}
		if (value <= 1E-68)
		{
			return 68;
		}
		if (value <= 1E-67)
		{
			return 67;
		}
		if (value <= 1E-66)
		{
			return 66;
		}
		if (value <= 1E-65)
		{
			return 65;
		}
		if (value <= 1E-64)
		{
			return 64;
		}
		if (value <= 1E-63)
		{
			return 63;
		}
		if (value <= 1E-62)
		{
			return 62;
		}
		if (value <= 1E-61)
		{
			return 61;
		}
		if (value <= 1E-60)
		{
			return 60;
		}
		if (value <= 1E-59)
		{
			return 59;
		}
		if (value <= 1E-58)
		{
			return 58;
		}
		if (value <= 1E-57)
		{
			return 57;
		}
		if (value <= 1E-56)
		{
			return 56;
		}
		if (value <= 1E-55)
		{
			return 55;
		}
		if (value <= 1E-54)
		{
			return 54;
		}
		if (value <= 1E-53)
		{
			return 53;
		}
		if (value <= 1E-52)
		{
			return 52;
		}
		if (value <= 1E-51)
		{
			return 51;
		}
		if (value <= 1E-50)
		{
			return 50;
		}
		if (value <= 1E-49)
		{
			return 49;
		}
		if (value <= 1E-48)
		{
			return 48;
		}
		if (value <= 1E-47)
		{
			return 47;
		}
		if (value <= 1E-46)
		{
			return 46;
		}
		if (value <= 1E-45)
		{
			return 45;
		}
		if (value <= 1E-44)
		{
			return 44;
		}
		if (value <= 1E-43)
		{
			return 43;
		}
		if (value <= 1E-42)
		{
			return 42;
		}
		if (value <= 1E-41)
		{
			return 41;
		}
		if (value <= 1E-40)
		{
			return 40;
		}
		if (value <= 1E-39)
		{
			return 39;
		}
		if (value <= 1E-38)
		{
			return 38;
		}
		if (value <= 1E-37)
		{
			return 37;
		}
		if (value <= 1E-36)
		{
			return 36;
		}
		if (value <= 1E-35)
		{
			return 35;
		}
		if (value <= 1E-34)
		{
			return 34;
		}
		if (value <= 1E-33)
		{
			return 33;
		}
		if (value <= 1E-32)
		{
			return 32;
		}
		if (value <= 1E-31)
		{
			return 31;
		}
		if (value <= 1E-30)
		{
			return 30;
		}
		if (value <= 1E-29)
		{
			return 29;
		}
		if (value <= 1E-28)
		{
			return 28;
		}
		if (value <= 1E-27)
		{
			return 27;
		}
		if (value <= 1E-26)
		{
			return 26;
		}
		if (value <= 1E-25)
		{
			return 25;
		}
		if (value <= 1E-24)
		{
			return 24;
		}
		if (value <= 1E-23)
		{
			return 23;
		}
		if (value <= 1E-22)
		{
			return 22;
		}
		if (value <= 1E-21)
		{
			return 21;
		}
		if (value <= 1E-20)
		{
			return 20;
		}
		if (value <= 1E-19)
		{
			return 19;
		}
		if (value <= 1E-18)
		{
			return 18;
		}
		if (value <= 1E-17)
		{
			return 17;
		}
		if (value <= 1E-16)
		{
			return 16;
		}
		if (value <= 1E-15)
		{
			return 15;
		}
		if (value <= 1E-14)
		{
			return 14;
		}
		if (value <= 1E-13)
		{
			return 13;
		}
		if (value <= 1E-12)
		{
			return 12;
		}
		if (value <= 1E-11)
		{
			return 11;
		}
		if (value <= 1E-10)
		{
			return 10;
		}
		if (value <= 1E-09)
		{
			return 9;
		}
		if (value <= 1E-08)
		{
			return 8;
		}
		if (value <= 1E-07)
		{
			return 7;
		}
		if (value <= 1E-06)
		{
			return 6;
		}
		if (value <= 1E-05)
		{
			return 5;
		}
		if (value <= 0.0001)
		{
			return 4;
		}
		if (value <= 0.001)
		{
			return 3;
		}
		if (value <= 0.01)
		{
			return 2;
		}
		if (value <= 0.1)
		{
			return 1;
		}
		if (value <= 1.0)
		{
			return 0;
		}
		return -1;
	}

	public static double ulp(double value)
	{
		double num = abs(value);
		return BitConverter.Int64BitsToDouble((BitConverter.DoubleToInt64Bits(num) & 0x7FFFFFFFFFFFFFFFL) + 1) - num;
	}

	public static int ulpDecimalDigitsBefore(double value)
	{
		if (double.IsNaN(value))
		{
			return -2;
		}
		return decimalDigitsBefore(ulp(value));
	}

	public static double coalesce(double[] values)
	{
		if (values == null)
		{
			return double.NaN;
		}
		if (values.Length == 0)
		{
			return double.NaN;
		}
		foreach (double num in values)
		{
			if (!double.IsNaN(num))
			{
				return num;
			}
		}
		return double.NaN;
	}

	public static bool isInteger(double x)
	{
		if (double.IsNaN(x))
		{
			return false;
		}
		if (double.IsPositiveInfinity(x))
		{
			return false;
		}
		if (double.IsNegativeInfinity(x))
		{
			return false;
		}
		if (x < 0.0)
		{
			x = 0.0 - x;
		}
		double num = Math.Round(x);
		if (Math.Abs(x - num) < BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return true;
		}
		return false;
	}

	public static bool almostEqual(double a, double b)
	{
		if (double.IsNaN(a))
		{
			return false;
		}
		if (double.IsNaN(b))
		{
			return false;
		}
		if (a == b)
		{
			return true;
		}
		if (Math.Abs(a - b) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return true;
		}
		return false;
	}
}
