using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class Statistics
{
	public static double avg(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		double num = 0.0;
		int num2 = 0;
		if (to >= from && delta > 0.0)
		{
			double num3;
			for (num3 = from; num3 < to; num3 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num += mXparser.getFunctionValue(f, index, num3);
				num2++;
			}
			if (delta - (num3 - to) > 0.5 * delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num += mXparser.getFunctionValue(f, index, to);
				num2++;
			}
		}
		else if (to <= from && delta < 0.0)
		{
			double num4;
			for (num4 = from; num4 > to; num4 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num += mXparser.getFunctionValue(f, index, num4);
				num2++;
			}
			if (0.0 - delta - (to - num4) > -0.5 * delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num += mXparser.getFunctionValue(f, index, to);
				num2++;
			}
		}
		else if (from == to)
		{
			return mXparser.getFunctionValue(f, index, from);
		}
		return num / (double)num2;
	}

	public static double var(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		return var(mXparser.getFunctionValues(f, index, from, to, delta));
	}

	public static double std(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		return std(mXparser.getFunctionValues(f, index, from, to, delta));
	}

	public static double avg(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		if (numbers.Length == 1)
		{
			return numbers[0];
		}
		double num = 0.0;
		foreach (double num2 in numbers)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			num += num2;
		}
		return num / (double)numbers.Length;
	}

	public static double var(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		if (numbers.Length == 1)
		{
			if (double.IsNaN(numbers[0]))
			{
				return double.NaN;
			}
			return 0.0;
		}
		double num = avg(numbers);
		double num2 = 0.0;
		foreach (double num3 in numbers)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			if (double.IsNaN(num3))
			{
				return double.NaN;
			}
			num2 += (num3 - num) * (num3 - num);
		}
		return num2 / (double)(numbers.Length - 1);
	}

	public static double std(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		if (numbers.Length == 1)
		{
			if (double.IsNaN(numbers[0]))
			{
				return double.NaN;
			}
			return 0.0;
		}
		return MathFunctions.sqrt(var(numbers));
	}

	public static double median(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		if (numbers.Length == 1)
		{
			return numbers[0];
		}
		if (numbers.Length == 2)
		{
			return (numbers[0] + numbers[1]) / 2.0;
		}
		foreach (double d in numbers)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			if (double.IsNaN(d))
			{
				return double.NaN;
			}
		}
		NumberTheory.sortAsc(numbers);
		if (numbers.Length % 2 == 1)
		{
			int num = (numbers.Length - 1) / 2;
			return numbers[num];
		}
		int num2 = numbers.Length / 2 - 1;
		return (numbers[num2] + numbers[num2 + 1]) / 2.0;
	}

	public static double mode(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		if (numbers.Length == 1)
		{
			return numbers[0];
		}
		foreach (double d in numbers)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			if (double.IsNaN(d))
			{
				return double.NaN;
			}
		}
		return NumberTheory.getDistValues(numbers, returnOrderByDescFreqAndAscOrigPos: true)[0, 0];
	}
}
