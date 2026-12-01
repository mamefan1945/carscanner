using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class SpecialFunctions
{
	private static readonly double EI_DBL_EPSILON = MathFunctions.ulp(1.0);

	private static readonly double EI_EPSILON = 10.0 * EI_DBL_EPSILON;

	private const int doubleWidth = 53;

	private static readonly double doublePrecision = Math.Pow(2.0, -53.0);

	private const double GSL_DBL_EPSILON = 2.220446049250313E-16;

	public static double exponentialIntegralEi(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x < -5.0)
		{
			return continuedFractionEi(x);
		}
		if (x == 0.0)
		{
			return double.MinValue;
		}
		if (x < 6.8)
		{
			return powerSeriesEi(x);
		}
		if (x < 50.0)
		{
			return argumentAdditionSeriesEi(x);
		}
		return continuedFractionEi(x);
	}

	private static double continuedFractionEi(double x)
	{
		double num = 1.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 1.0;
		double num5 = Math.Exp(x);
		double num6 = 0.0 - x + 1.0;
		double num7 = num6 * num2 + num5 * num;
		double num8 = num6 * num4 + num5 * num3;
		int num9 = 1;
		num5 = 1.0;
		while (Math.Abs(num7 * num4 - num2 * num8) > EI_EPSILON * Math.Abs(num2 * num8))
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			if (Math.Abs(num8) > 1.0)
			{
				num = num2 / num8;
				num2 = num7 / num8;
				num3 = num4 / num8;
				num4 = 1.0;
			}
			else
			{
				num = num2;
				num2 = num7;
				num3 = num4;
				num4 = num8;
			}
			num5 = -num9 * num9;
			num6 += 2.0;
			num7 = num6 * num2 + num5 * num;
			num8 = num6 * num4 + num5 * num3;
			num9++;
		}
		return (0.0 - num7) / num8;
	}

	private static double powerSeriesEi(double x)
	{
		double num = 0.0 - x;
		double num2 = 0.0 - x;
		double num3 = 0.0;
		double num4 = 1.0;
		double num5 = 0.5772156649015329;
		double num6 = 1.0;
		double num7 = 1.0;
		if (x == 0.0)
		{
			return double.MinValue;
		}
		for (; Math.Abs(num2 - num3) > EI_EPSILON * Math.Abs(num3); num2 += num4 * num / num7)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			num3 = num2;
			num6++;
			num *= 0.0 - x;
			num7 *= num6;
			num4 += 1.0 / num6;
		}
		return num5 + Math.Log(Math.Abs(x)) - Math.Exp(x) * num2;
	}

	private static double argumentAdditionSeriesEi(double x)
	{
		int num = (int)(x + 0.5);
		int num2 = 0;
		double num3 = num;
		double num4 = x - num3;
		double num5 = num3;
		double num6 = Math.Exp(num4);
		double num7 = 1.0;
		double num8 = (num6 - 1.0) / num5;
		double num9 = double.MaxValue;
		double num10 = 1.0;
		double num11 = 1.0;
		for (; Math.Abs(num9) > EI_EPSILON * Math.Abs(num8); num8 += num9)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			num2++;
			num10 *= (double)num2;
			num5 *= num3;
			num11 *= 0.0 - num4;
			num7 += num11 / num10;
			num9 = num10 * (num6 * num7 - 1.0) / num5;
		}
		return Coefficients.EI[num - 7] + num8 * Math.Exp(num3);
	}

	public static double logarithmicIntegralLi(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x < 0.0)
		{
			return double.NaN;
		}
		if (x == 0.0)
		{
			return 0.0;
		}
		if (x == 2.0)
		{
			return 1.045163780117493;
		}
		return exponentialIntegralEi(MathFunctions.ln(x));
	}

	public static double offsetLogarithmicIntegralLi(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x < 0.0)
		{
			return double.NaN;
		}
		if (x == 0.0)
		{
			return -1.045163780117493;
		}
		return logarithmicIntegralLi(x) - 1.045163780117493;
	}

	public static double erf(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x == 0.0)
		{
			return 0.0;
		}
		if (x == double.PositiveInfinity)
		{
			return 1.0;
		}
		if (x == double.NegativeInfinity)
		{
			return -1.0;
		}
		return erfImp(x, invert: false);
	}

	public static double erfc(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x == 0.0)
		{
			return 1.0;
		}
		if (x == double.PositiveInfinity)
		{
			return 0.0;
		}
		if (x == double.NegativeInfinity)
		{
			return 2.0;
		}
		return erfImp(x, invert: true);
	}

	public static double erfInv(double x)
	{
		if (x == 0.0)
		{
			return 0.0;
		}
		if (x >= 1.0)
		{
			return double.PositiveInfinity;
		}
		if (x <= -1.0)
		{
			return double.NegativeInfinity;
		}
		double num;
		double q;
		double s;
		if (x < 0.0)
		{
			num = 0.0 - x;
			q = 1.0 - num;
			s = -1.0;
		}
		else
		{
			num = x;
			q = 1.0 - x;
			s = 1.0;
		}
		return erfInvImpl(num, q, s);
	}

	private static double erfImp(double z, bool invert)
	{
		if (z < 0.0)
		{
			if (!invert)
			{
				return 0.0 - erfImp(0.0 - z, invert: false);
			}
			if (z < -0.5)
			{
				return 2.0 - erfImp(0.0 - z, invert: true);
			}
			return 1.0 + erfImp(0.0 - z, invert: false);
		}
		double num;
		if (z < 0.5)
		{
			num = ((!(z < 1E-10)) ? (z * 1.125 + z * Evaluate.polynomial(z, Coefficients.erfImpAn) / Evaluate.polynomial(z, Coefficients.erfImpAd)) : (z * 1.125 + z * 0.0033791670955125737));
		}
		else if (z < 110.0 || ((z < 110.0) & invert))
		{
			invert = !invert;
			double num2;
			double num3;
			if (z < 0.75)
			{
				num2 = Evaluate.polynomial(z - 0.5, Coefficients.erfImpBn) / Evaluate.polynomial(z - 0.5, Coefficients.erfImpBd);
				num3 = 0.3440242111682892;
			}
			else if (z < 1.25)
			{
				num2 = Evaluate.polynomial(z - 0.75, Coefficients.erfImpCn) / Evaluate.polynomial(z - 0.75, Coefficients.erfImpCd);
				num3 = 0.4199909269809723;
			}
			else if (z < 2.25)
			{
				num2 = Evaluate.polynomial(z - 1.25, Coefficients.erfImpDn) / Evaluate.polynomial(z - 1.25, Coefficients.erfImpDd);
				num3 = 0.48986250162124634;
			}
			else if (z < 3.5)
			{
				num2 = Evaluate.polynomial(z - 2.25, Coefficients.erfImpEn) / Evaluate.polynomial(z - 2.25, Coefficients.erfImpEd);
				num3 = 0.5317370891571045;
			}
			else if (z < 5.25)
			{
				num2 = Evaluate.polynomial(z - 3.5, Coefficients.erfImpFn) / Evaluate.polynomial(z - 3.5, Coefficients.erfImpFd);
				num3 = 0.5489973425865173;
			}
			else if (z < 8.0)
			{
				num2 = Evaluate.polynomial(z - 5.25, Coefficients.erfImpGn) / Evaluate.polynomial(z - 5.25, Coefficients.erfImpGd);
				num3 = 0.5571740865707397;
			}
			else if (z < 11.5)
			{
				num2 = Evaluate.polynomial(z - 8.0, Coefficients.erfImpHn) / Evaluate.polynomial(z - 8.0, Coefficients.erfImpHd);
				num3 = 0.5609807968139648;
			}
			else if (z < 17.0)
			{
				num2 = Evaluate.polynomial(z - 11.5, Coefficients.erfImpIn) / Evaluate.polynomial(z - 11.5, Coefficients.erfImpId);
				num3 = 0.5626493692398071;
			}
			else if (z < 24.0)
			{
				num2 = Evaluate.polynomial(z - 17.0, Coefficients.erfImpJn) / Evaluate.polynomial(z - 17.0, Coefficients.erfImpJd);
				num3 = 0.5634598135948181;
			}
			else if (z < 38.0)
			{
				num2 = Evaluate.polynomial(z - 24.0, Coefficients.erfImpKn) / Evaluate.polynomial(z - 24.0, Coefficients.erfImpKd);
				num3 = 0.5638477802276611;
			}
			else if (z < 60.0)
			{
				num2 = Evaluate.polynomial(z - 38.0, Coefficients.erfImpLn) / Evaluate.polynomial(z - 38.0, Coefficients.erfImpLd);
				num3 = 0.5640528202056885;
			}
			else if (z < 85.0)
			{
				num2 = Evaluate.polynomial(z - 60.0, Coefficients.erfImpMn) / Evaluate.polynomial(z - 60.0, Coefficients.erfImpMd);
				num3 = 0.5641309022903442;
			}
			else
			{
				num2 = Evaluate.polynomial(z - 85.0, Coefficients.erfImpNn) / Evaluate.polynomial(z - 85.0, Coefficients.erfImpNd);
				num3 = 0.5641584396362305;
			}
			double num4 = MathFunctions.exp((0.0 - z) * z) / z;
			num = num4 * num3 + num4 * num2;
		}
		else
		{
			num = 0.0;
			invert = !invert;
		}
		if (invert)
		{
			num = 1.0 - num;
		}
		return num;
	}

	public static double erfcInv(double z)
	{
		if (z <= 0.0)
		{
			return double.PositiveInfinity;
		}
		if (z >= 2.0)
		{
			return double.NegativeInfinity;
		}
		double num;
		double p;
		double s;
		if (z > 1.0)
		{
			num = 2.0 - z;
			p = 1.0 - num;
			s = -1.0;
		}
		else
		{
			p = 1.0 - z;
			num = z;
			s = 1.0;
		}
		return erfInvImpl(p, num, s);
	}

	private static double erfInvImpl(double p, double q, double s)
	{
		double num4;
		if (p <= 0.5)
		{
			float num = 0.089131474f;
			double num2 = p * (p + 10.0);
			double num3 = Evaluate.polynomial(p, Coefficients.ervInvImpAn) / Evaluate.polynomial(p, Coefficients.ervInvImpAd);
			num4 = num2 * (double)num + num2 * num3;
		}
		else if (q >= 0.25)
		{
			float num5 = 2.2494812f;
			double num6 = MathFunctions.sqrt(-2.0 * MathFunctions.ln(q));
			double x = q - 0.25;
			double num7 = Evaluate.polynomial(x, Coefficients.ervInvImpBn) / Evaluate.polynomial(x, Coefficients.ervInvImpBd);
			num4 = num6 / ((double)num5 + num7);
		}
		else
		{
			double num8 = MathFunctions.sqrt(0.0 - MathFunctions.ln(q));
			if (num8 < 3.0)
			{
				double x2 = num8 - 1.125;
				double num9 = Evaluate.polynomial(x2, Coefficients.ervInvImpCn) / Evaluate.polynomial(x2, Coefficients.ervInvImpCd);
				num4 = 26451.0 / 32768.0 * num8 + num9 * num8;
			}
			else if (num8 < 6.0)
			{
				double x3 = num8 - 3.0;
				double num10 = Evaluate.polynomial(x3, Coefficients.ervInvImpDn) / Evaluate.polynomial(x3, Coefficients.ervInvImpDd);
				num4 = 0.9399557113647461 * num8 + num10 * num8;
			}
			else if (num8 < 18.0)
			{
				double x4 = num8 - 6.0;
				double num11 = Evaluate.polynomial(x4, Coefficients.ervInvImpEn) / Evaluate.polynomial(x4, Coefficients.ervInvImpEd);
				num4 = 0.9836282730102539 * num8 + num11 * num8;
			}
			else if (num8 < 44.0)
			{
				double x5 = num8 - 18.0;
				double num12 = Evaluate.polynomial(x5, Coefficients.ervInvImpFn) / Evaluate.polynomial(x5, Coefficients.ervInvImpFd);
				num4 = 0.9971456527709961 * num8 + num12 * num8;
			}
			else
			{
				double x6 = num8 - 44.0;
				double num13 = Evaluate.polynomial(x6, Coefficients.ervInvImpGn) / Evaluate.polynomial(x6, Coefficients.ervInvImpGd);
				num4 = 0.9994134902954102 * num8 + num13 * num8;
			}
		}
		return s * num4;
	}

	private static double gammaInt(long n)
	{
		if (n == 0L)
		{
			return 0.5772156649015329;
		}
		if (n == 1)
		{
			return 1.0;
		}
		if (n == 2)
		{
			return 1.0;
		}
		if (n == 3)
		{
			return 2.0;
		}
		if (n == 4)
		{
			return 6.0;
		}
		if (n == 5)
		{
			return 24.0;
		}
		if (n == 6)
		{
			return 120.0;
		}
		if (n == 7)
		{
			return 720.0;
		}
		if (n == 8)
		{
			return 5040.0;
		}
		if (n == 9)
		{
			return 40320.0;
		}
		if (n == 10)
		{
			return 362880.0;
		}
		if (n >= 11)
		{
			return MathFunctions.factorial(n - 1);
		}
		if (n <= -1)
		{
			long num = -n;
			double num2 = MathFunctions.factorial(num);
			double num3 = -1.0;
			if (num % 2 == 0L)
			{
				num3 = 1.0;
			}
			return num3 / ((double)num * num2) - 1.0 / (double)num * gammaInt(n + 1);
		}
		return double.NaN;
	}

	public static double gamma(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsPositiveInfinity(x))
		{
			return double.PositiveInfinity;
		}
		if (double.IsNegativeInfinity(x))
		{
			return double.NaN;
		}
		double num = MathFunctions.abs(x);
		double num2 = Math.Round(num);
		if (MathFunctions.abs(num - num2) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			long num3 = (long)num2;
			if (x < 0.0)
			{
				num3 = -num3;
			}
			return gammaInt(num3);
		}
		return lanchosGamma(x);
	}

	public static double lanchosGamma(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		double num = MathFunctions.abs(x);
		double num2 = Math.Round(num);
		if (x > BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			if (MathFunctions.abs(num - num2) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return MathFunctions.factorial(num2 - 1.0);
			}
		}
		else
		{
			if (!(x < 0.0 - BinaryRelations.DEFAULT_COMPARISON_EPSILON))
			{
				return double.NaN;
			}
			if (MathFunctions.abs(num - num2) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return double.NaN;
			}
		}
		if (x < 0.5)
		{
			return Math.PI / (MathFunctions.sin(Math.PI * x) * lanchosGamma(1.0 - x));
		}
		int num3 = 7;
		x--;
		double num4 = Coefficients.lanchosGamma[0];
		double num5 = x + (double)num3 + 0.5;
		for (int i = 1; i < Coefficients.lanchosGamma.Length; i++)
		{
			num4 += Coefficients.lanchosGamma[i] / (x + (double)i);
		}
		return MathFunctions.sqrt(Math.PI * 2.0) * MathFunctions.power(num5, x + 0.5) * MathFunctions.exp(0.0 - num5) * num4;
	}

	public static double logGamma(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsPositiveInfinity(x))
		{
			return double.PositiveInfinity;
		}
		if (double.IsNegativeInfinity(x))
		{
			return double.NaN;
		}
		if (MathFunctions.isInteger(x))
		{
			if (x >= 0.0)
			{
				return MathFunctions.ln(Math.Abs(gammaInt((long)Math.Round(x))));
			}
			return MathFunctions.ln(Math.Abs(gammaInt(-(long)Math.Round(0.0 - x))));
		}
		double num;
		double num3;
		if (x < -34.0)
		{
			num = 0.0 - x;
			double num2 = logGamma(num);
			num3 = Math.Floor(num);
			if (Math.Abs(num3 - num) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return double.NaN;
			}
			double num4 = num - num3;
			if (num4 > 0.5)
			{
				num3++;
				num4 = num3 - num;
			}
			num4 = num * Math.Sin(Math.PI * num4);
			if (Math.Abs(num4) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
			{
				return double.NaN;
			}
			return MathConstants.LNPI - Math.Log(num4) - num2;
		}
		if (x < 13.0)
		{
			double num4 = 1.0;
			while (x >= 3.0)
			{
				x--;
				num4 *= x;
			}
			while (x < 2.0)
			{
				if (Math.Abs(x) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
				{
					return double.NaN;
				}
				num4 /= x;
				x++;
			}
			if (num4 < 0.0)
			{
				num4 = 0.0 - num4;
			}
			if (x == 2.0)
			{
				return Math.Log(num4);
			}
			x -= 2.0;
			num3 = x * Evaluate.polevl(x, Coefficients.logGammaB, 5) / Evaluate.p1evl(x, Coefficients.logGammaC, 6);
			return Math.Log(num4) + num3;
		}
		if (x > 2.556348E+305)
		{
			return double.NaN;
		}
		num = (x - 0.5) * Math.Log(x) - x + 0.9189385332046728;
		if (x > 100000000.0)
		{
			return num;
		}
		num3 = 1.0 / (x * x);
		if (x >= 1000.0)
		{
			return num + ((0.0007936507936507937 * num3 - 1.0 / 360.0) * num3 + 1.0 / 12.0) / x;
		}
		return num + Evaluate.polevl(num3, Coefficients.logGammaA, 4) / x;
	}

	public static double sgnGamma(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsPositiveInfinity(x))
		{
			return 1.0;
		}
		if (double.IsNegativeInfinity(x))
		{
			return double.NaN;
		}
		if (x > 0.0)
		{
			return 1.0;
		}
		if (MathFunctions.isInteger(x))
		{
			return MathFunctions.sgn(gammaInt(-(long)Math.Round(0.0 - x)));
		}
		x = 0.0 - x;
		if (Math.Floor(Math.Floor(x) % 2.0) == 0.0)
		{
			return -1.0;
		}
		return 1.0;
	}

	public static double regularizedGammaLowerP(double s, double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(s))
		{
			return double.NaN;
		}
		if (MathFunctions.almostEqual(x, 0.0))
		{
			return 0.0;
		}
		if (MathFunctions.almostEqual(s, 0.0))
		{
			return 1.0 + exponentialIntegralEi(0.0 - x) / 0.5772156649015329;
		}
		if (MathFunctions.almostEqual(s, 1.0))
		{
			return 1.0 - Math.Exp(0.0 - x);
		}
		if (x < 0.0)
		{
			return double.NaN;
		}
		if (s < 0.0)
		{
			return regularizedGammaLowerP(s + 1.0, x) + Math.Pow(x, s) * Math.Exp(0.0 - x) / (s * gamma(s));
		}
		double num = s * Math.Log(x) - x - logGamma(s);
		if (num < -709.782712893384)
		{
			return 1.0;
		}
		if (x <= 1.0 || x <= s)
		{
			double num2 = s;
			double num3 = 1.0;
			double num4 = 1.0;
			do
			{
				num2++;
				num3 = num3 * x / num2;
				num4 += num3;
			}
			while (num3 / num4 > 1E-15);
			return Math.Exp(num) * num4 / s;
		}
		int num5 = 0;
		double num6 = 1.0 - s;
		double num7 = x + num6 + 1.0;
		double num8 = 1.0;
		double num9 = x;
		double num10 = x + 1.0;
		double num11 = num7 * x;
		double num12 = num10 / num11;
		double num17;
		do
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			num5++;
			num6++;
			num7 += 2.0;
			double num13 = num6 * (double)num5;
			double num14 = num10 * num7 - num8 * num13;
			double num15 = num11 * num7 - num9 * num13;
			if (num15 != 0.0)
			{
				double num16 = num14 / num15;
				num17 = Math.Abs((num12 - num16) / num16);
				num12 = num16;
			}
			else
			{
				num17 = 1.0;
			}
			num8 = num10;
			num10 = num14;
			num9 = num11;
			num11 = num15;
			if (Math.Abs(num14) > 4503599627370496.0)
			{
				num8 *= 2.220446049250313E-16;
				num10 *= 2.220446049250313E-16;
				num9 *= 2.220446049250313E-16;
				num11 *= 2.220446049250313E-16;
			}
		}
		while (num17 > 1E-15);
		return 1.0 - Math.Exp(num) * num12;
	}

	public static double incompleteGammaLower(double s, double x)
	{
		return gamma(s) * regularizedGammaLowerP(s, x);
	}

	public static double regularizedGammaUpperQ(double s, double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(s))
		{
			return double.NaN;
		}
		if (MathFunctions.almostEqual(x, 0.0))
		{
			return 1.0;
		}
		if (MathFunctions.almostEqual(s, 0.0))
		{
			return (0.0 - exponentialIntegralEi(0.0 - x)) / 0.5772156649015329;
		}
		if (MathFunctions.almostEqual(s, 1.0))
		{
			return Math.Exp(0.0 - x);
		}
		if (x < 0.0)
		{
			return double.NaN;
		}
		if (s < 0.0)
		{
			return regularizedGammaUpperQ(s + 1.0, x) - Math.Pow(x, s) * Math.Exp(0.0 - x) / (s * gamma(s));
		}
		double num = s * Math.Log(x) - x - logGamma(s);
		if (num < -709.782712893384)
		{
			return 0.0;
		}
		num = Math.Exp(num);
		double num2 = 1.0 - s;
		double num3 = x + num2 + 1.0;
		double num4 = 0.0;
		double num5 = 1.0;
		double num6 = x;
		double num7 = x + 1.0;
		double num8 = num3 * x;
		double num9 = num7 / num8;
		double num14;
		do
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			num4++;
			num2++;
			num3 += 2.0;
			double num10 = num2 * num4;
			double num11 = num7 * num3 - num5 * num10;
			double num12 = num8 * num3 - num6 * num10;
			if (num12 != 0.0)
			{
				double num13 = num11 / num12;
				num14 = Math.Abs((num9 - num13) / num13);
				num9 = num13;
			}
			else
			{
				num14 = 1.0;
			}
			num5 = num7;
			num7 = num11;
			num6 = num8;
			num8 = num12;
			if (Math.Abs(num11) > 4503599627370496.0)
			{
				num5 *= 2.220446049250313E-16;
				num7 *= 2.220446049250313E-16;
				num6 *= 2.220446049250313E-16;
				num8 *= 2.220446049250313E-16;
			}
		}
		while (num14 > 1E-15);
		return num9 * num;
	}

	public static double incompleteGammaUpper(double s, double x)
	{
		return gamma(s) * regularizedGammaUpperQ(s, x);
	}

	public static double diGamma(double x)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNegativeInfinity(x))
		{
			return double.NaN;
		}
		if (x <= 0.0 && MathFunctions.isInteger(x))
		{
			return double.NaN;
		}
		if (x < 0.0)
		{
			return diGamma(1.0 - x) + Math.PI / Math.Tan(-Math.PI * x);
		}
		if (x <= 1E-06)
		{
			return -0.5772156649015329 - 1.0 / x + 1.6449340668482264 * x;
		}
		double num = 0.0;
		while (x < 12.0)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			num -= 1.0 / x;
			x++;
		}
		if (x >= 12.0)
		{
			double num2 = 1.0 / x;
			num += Math.Log(x) - 0.5 * num2;
			num2 *= num2;
			num -= num2 * (1.0 / 12.0 - num2 * (1.0 / 120.0 - num2 * (1.0 / 252.0 - num2 * (1.0 / 240.0 - num2 * (1.0 / 132.0)))));
		}
		return num;
	}

	public static double logBeta(double x, double y)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(y))
		{
			return double.NaN;
		}
		if (x <= 0.0 || y <= 0.0)
		{
			return double.NaN;
		}
		double num = logGamma(x);
		if (double.IsNaN(num))
		{
			num = Math.Log(Math.Abs(gamma(x)));
		}
		double num2 = logGamma(y);
		if (double.IsNaN(num2))
		{
			num2 = Math.Log(Math.Abs(gamma(y)));
		}
		double num3 = logGamma(x + y);
		if (double.IsNaN(num2))
		{
			num3 = Math.Log(Math.Abs(gamma(x + y)));
		}
		if (!double.IsNaN(num) && !double.IsNaN(num2) && !double.IsNaN(num3))
		{
			return num + num2 - num3;
		}
		return double.NaN;
	}

	public static double beta(double x, double y)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(y))
		{
			return double.NaN;
		}
		if (x <= 0.0 || y <= 0.0)
		{
			return double.NaN;
		}
		if (x > 99.0 || y > 99.0)
		{
			return Math.Exp(logBeta(x, y));
		}
		return gamma(x) * gamma(y) / gamma(x + y);
	}

	public static double incompleteBeta(double a, double b, double x)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (x < 0.0 - BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (x > 1.0 + BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (a <= 0.0 || b <= 0.0)
		{
			return double.NaN;
		}
		if (MathFunctions.almostEqual(x, 0.0))
		{
			return 0.0;
		}
		if (MathFunctions.almostEqual(x, 1.0))
		{
			return beta(a, b);
		}
		bool flag = MathFunctions.almostEqual(a, 0.0);
		bool flag2 = MathFunctions.almostEqual(b, 0.0);
		bool flag3 = MathFunctions.isInteger(a);
		bool flag4 = MathFunctions.isInteger(b);
		long num = 0L;
		long num2 = 0L;
		if (flag3)
		{
			num = (long)MathFunctions.integerPart(a);
		}
		if (flag4)
		{
			num2 = (long)MathFunctions.integerPart(b);
		}
		if (flag & flag2)
		{
			return Math.Log(x / (1.0 - x));
		}
		if (flag & flag4)
		{
			long num3 = num2;
			if (num3 >= 1)
			{
				switch (num3)
				{
				case 1L:
					return Math.Log(x);
				case 2L:
					return Math.Log(x) + x;
				default:
				{
					double num4 = Math.Log(x);
					for (long num5 = 1L; num5 <= num3 - 1; num5++)
					{
						num4 -= MathFunctions.binomCoeff(num3 - 1, num5) * Math.Pow(-1.0, num5) * (Math.Pow(x, num5) / (double)num5);
					}
					return num4;
				}
				}
			}
			if (num3 <= -1)
			{
				switch (num3)
				{
				case -1L:
					return Math.Log(x / (1.0 - x)) + 1.0 / (1.0 - x) - 1.0;
				case -2L:
					return Math.Log(x / (1.0 - x)) - 1.0 / x - 1.0 / (2.0 * x * x);
				default:
				{
					double num6 = 0.0 - Math.Log(x / (1.0 - x));
					for (long num7 = 1L; num7 <= -num3 - 1; num7++)
					{
						num6 -= Math.Pow(x, -num7) / (double)num7;
					}
					return num6;
				}
				}
			}
		}
		if (flag3 & flag2)
		{
			long num3 = num;
			if (num3 >= 1)
			{
				switch (num3)
				{
				case 1L:
					return 0.0 - Math.Log(1.0 - x);
				case 2L:
					return 0.0 - Math.Log(1.0 - x) - x;
				default:
				{
					double num8 = 0.0 - Math.Log(1.0 - x);
					for (long num9 = 1L; num9 <= num3 - 1; num9++)
					{
						num8 -= Math.Pow(x, num9) / (double)num9;
					}
					return num8;
				}
				}
			}
			if (num3 <= -1)
			{
				if (num3 == -1)
				{
					return Math.Log(x / (1.0 - x)) - 1.0 / x;
				}
				double num10 = 0.0 - Math.Log(x / (1.0 - x));
				for (long num11 = 1L; num11 <= -num3; num11++)
				{
					num10 += Math.Pow(1.0 - x, -num11) / (double)num11;
				}
				for (long num12 = 1L; num12 <= -num3; num12++)
				{
					num10 -= Math.Pow(MathFunctions.factorial(num12 - 1), 2.0) / (double)num12;
				}
				return num10;
			}
		}
		if (flag3)
		{
			long num3 = num;
			if (MathFunctions.almostEqual(b, 1.0) && num3 <= -1)
			{
				return (double)(-(1 / -num3)) * Math.Pow(x, num3);
			}
		}
		return regularizedBeta(a, b, x) * beta(a, b);
	}

	private static double nextUp(double d)
	{
		if (double.IsPositiveInfinity(d) || double.IsNegativeInfinity(d))
		{
			return d;
		}
		if (double.IsNaN(d))
		{
			return d;
		}
		ulong num = (ulong)BitConverter.DoubleToInt64Bits(d);
		num &= 0xFFF0000000000000uL;
		num = (((num & 0x7FF0000000000000L) <= 238690780250636288L) ? 1 : (num - 238690780250636288L));
		return BitConverter.Int64BitsToDouble((long)num);
	}

	public static double regularizedBeta(double a, double b, double x)
	{
		if (double.IsNaN(a))
		{
			return double.NaN;
		}
		if (double.IsNaN(b))
		{
			return double.NaN;
		}
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (a <= 0.0 || b <= 0.0)
		{
			return double.NaN;
		}
		if (x < 0.0 - BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (x > 1.0 + BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (MathFunctions.almostEqual(x, 0.0))
		{
			return 0.0;
		}
		if (MathFunctions.almostEqual(x, 1.0))
		{
			return 1.0;
		}
		double num = ((x == 0.0 || x == 1.0) ? 0.0 : Math.Exp(logGamma(a + b) - logGamma(a) - logGamma(b) + a * Math.Log(x) + b * Math.Log(1.0 - x)));
		bool flag = x >= (a + 1.0) / (a + b + 2.0);
		double num2 = doublePrecision;
		double num3 = nextUp(0.0) / num2;
		if (flag)
		{
			x = 1.0 - x;
			double num4 = a;
			a = b;
			b = num4;
		}
		double num5 = a + b;
		double num6 = a + 1.0;
		double num7 = a - 1.0;
		double num8 = 1.0;
		double num9 = 1.0 - num5 * x / num6;
		if (Math.Abs(num9) < num3)
		{
			num9 = num3;
		}
		num9 = 1.0 / num9;
		double num10 = num9;
		int num11 = 1;
		int num12 = 2;
		while (num11 <= 50000)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			double num13 = (double)num11 * (b - (double)num11) * x / ((num7 + (double)num12) * (a + (double)num12));
			num9 = 1.0 + num13 * num9;
			if (Math.Abs(num9) < num3)
			{
				num9 = num3;
			}
			num8 = 1.0 + num13 / num8;
			if (Math.Abs(num8) < num3)
			{
				num8 = num3;
			}
			num9 = 1.0 / num9;
			num10 *= num9 * num8;
			num13 = (0.0 - (a + (double)num11)) * (num5 + (double)num11) * x / ((a + (double)num12) * (num6 + (double)num12));
			num9 = 1.0 + num13 * num9;
			if (Math.Abs(num9) < num3)
			{
				num9 = num3;
			}
			num8 = 1.0 + num13 / num8;
			if (Math.Abs(num8) < num3)
			{
				num8 = num3;
			}
			num9 = 1.0 / num9;
			double num14 = num9 * num8;
			num10 *= num14;
			if (Math.Abs(num14 - 1.0) <= num2)
			{
				if (!flag)
				{
					return num * num10 / a;
				}
				return 1.0 - num * num10 / a;
			}
			num11++;
			num12 += 2;
		}
		if (!flag)
		{
			return num * num10 / a;
		}
		return 1.0 - num * num10 / a;
	}

	private static double halleyIteration(double x, double wInitial, int maxIter)
	{
		double num = wInitial;
		for (int i = 0; i < maxIter; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			double num2 = Math.Exp(num);
			double num3 = num + 1.0;
			double num4 = num * num2 - x;
			num4 = ((!(num > 0.0)) ? (num4 / (num2 * num3 - 0.5 * (num3 + 1.0) * num4 / num3)) : (num4 / num3 / num2));
			num -= num4;
			double num5 = 2.220446049250313E-16 * Math.Max(Math.Abs(num), 1.0 / (Math.Abs(num3) * num2));
			if (Math.Abs(num4) < num5)
			{
				return num;
			}
		}
		return double.NaN;
	}

	private static double seriesEval(double r)
	{
		double num = Coefficients.lambertWqNearZero[8] + r * (Coefficients.lambertWqNearZero[9] + r * (Coefficients.lambertWqNearZero[10] + r * Coefficients.lambertWqNearZero[11]));
		double num2 = Coefficients.lambertWqNearZero[5] + r * (Coefficients.lambertWqNearZero[6] + r * (Coefficients.lambertWqNearZero[7] + r * num));
		double num3 = Coefficients.lambertWqNearZero[1] + r * (Coefficients.lambertWqNearZero[2] + r * (Coefficients.lambertWqNearZero[3] + r * (Coefficients.lambertWqNearZero[4] + r * num2)));
		return Coefficients.lambertWqNearZero[0] + r * num3;
	}

	private static double lambertW0(double x)
	{
		if (Math.Abs(x) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return 0.0;
		}
		if (Math.Abs(x + 1.0 / Math.E) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return -1.0;
		}
		if (Math.Abs(x - 1.0) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return 0.5671432904097838;
		}
		if (Math.Abs(x - Math.E) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return 1.0;
		}
		if (Math.Abs(x + MathConstants.LN_SQRT2) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return -2.0 * MathConstants.LN_SQRT2;
		}
		if (x < -1.0 / Math.E)
		{
			return double.NaN;
		}
		double num = x + 1.0 / Math.E;
		if (num < 0.001)
		{
			return seriesEval(Math.Sqrt(num));
		}
		double num3;
		if (x < 1.0)
		{
			double num2 = Math.Sqrt(Math.E * 2.0 * num);
			num3 = -1.0 + num2 * (1.0 + num2 * (-1.0 / 3.0 + num2 * 11.0 / 72.0));
		}
		else
		{
			num3 = Math.Log(x);
			if (x > 3.0)
			{
				num3 -= Math.Log(num3);
			}
		}
		return halleyIteration(x, num3, 100);
	}

	private static double lambertW1(double x)
	{
		if (x >= 0.0 - BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return double.NaN;
		}
		if (x < -1.0 / Math.E)
		{
			return double.NaN;
		}
		if (Math.Abs(x + 1.0 / Math.E) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return -1.0;
		}
		double num = 0.3361;
		double num2 = -0.0042;
		double num3 = -0.0201;
		double num4 = -1.0 - MathFunctions.ln(0.0 - x);
		return -1.0 - num4 - 2.0 / num * (1.0 - 1.0 / (1.0 + num * Math.Sqrt(num4 / 2.0) / (1.0 + num2 * num4 * Math.Exp(num3 * Math.Sqrt(num4)))));
	}

	public static double lambertW(double x, double branch)
	{
		if (double.IsNaN(x))
		{
			return double.NaN;
		}
		if (double.IsNaN(branch))
		{
			return double.NaN;
		}
		if (Math.Abs(branch) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return lambertW0(x);
		}
		if (Math.Abs(branch + 1.0) <= BinaryRelations.DEFAULT_COMPARISON_EPSILON)
		{
			return lambertW1(x);
		}
		return double.NaN;
	}
}
