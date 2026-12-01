using System;
using System.Collections.Generic;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public sealed class NumberTheory
{
	public static long DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE = 10000L;

	private static long TO_FRACTION_INIT_SEARCH_SIZE = DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE;

	public static void setToFractionInitSearchSize(long n)
	{
		if (n >= 0)
		{
			TO_FRACTION_INIT_SEARCH_SIZE = n;
		}
	}

	public static long getToFractionInitSearchSize()
	{
		return TO_FRACTION_INIT_SEARCH_SIZE;
	}

	public static double min(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		return Math.Min(a, b);
	}

	public static double min(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		double num = double.PositiveInfinity;
		foreach (double num2 in numbers)
		{
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			if (num2 < num)
			{
				num = num2;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num;
	}

	public static double argmin(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		double b = double.PositiveInfinity;
		double num = -1.0;
		for (int i = 0; i < numbers.Length; i++)
		{
			double num2 = numbers[i];
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			if (BinaryRelations.lt(num2, b) == 1.0)
			{
				b = num2;
				num = i;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num + 1.0;
	}

	public static double max(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(b))
		{
			return double.NaN;
		}
		return Math.Max(a, b);
	}

	public static double max(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		double num = double.NegativeInfinity;
		foreach (double num2 in numbers)
		{
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			if (num2 > num)
			{
				num = num2;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num;
	}

	public static double argmax(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return double.NaN;
		}
		double b = double.NegativeInfinity;
		double num = -1.0;
		for (int i = 0; i < numbers.Length; i++)
		{
			double num2 = numbers[i];
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			if (BinaryRelations.gt(num2, b) == 1.0)
			{
				b = num2;
				num = i;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num + 1.0;
	}

	private static void sortAsc(double[] array, int[] initOrder, int leftIndex, int rightIndex)
	{
		int num = leftIndex;
		int num2 = rightIndex;
		double b = array[(leftIndex + rightIndex) / 2];
		while (true)
		{
			if (BinaryRelations.lt(array[num], b) == 1.0)
			{
				num++;
				continue;
			}
			while (BinaryRelations.gt(array[num2], b) == 1.0)
			{
				num2--;
			}
			if (num <= num2)
			{
				double num3 = array[num];
				array[num] = array[num2];
				array[num2] = num3;
				int num4 = initOrder[num];
				initOrder[num] = initOrder[num2];
				initOrder[num2] = num4;
				num++;
				num2--;
			}
			if (mXparser.isCurrentCalculationCancelled() || num > num2)
			{
				break;
			}
		}
		if (leftIndex < num2)
		{
			sortAsc(array, initOrder, leftIndex, num2);
		}
		if (num < rightIndex)
		{
			sortAsc(array, initOrder, num, rightIndex);
		}
	}

	public static int[] sortAsc(double[] array)
	{
		if (array == null)
		{
			return null;
		}
		int[] array2 = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = i;
		}
		if (array.Length < 2)
		{
			return array2;
		}
		sortAsc(array, array2, 0, array.Length - 1);
		return array2;
	}

	public static double[,] getDistValues(double[] array, bool returnOrderByDescFreqAndAscOrigPos)
	{
		if (array == null)
		{
			return null;
		}
		double[,] array2 = new double[array.Length, 3];
		if (array.Length == 0)
		{
			return array2;
		}
		if (array.Length == 1)
		{
			array2[0, 0] = array[0];
			array2[0, 1] = 1.0;
			array2[0, 2] = 0.0;
			return array2;
		}
		int[] array3 = sortAsc(array);
		double num = array[0];
		int num2 = 1;
		int num3 = array3[0];
		int num4 = 0;
		for (int i = 1; i < array.Length; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			if (BinaryRelations.eq(num, array[i]) == 1.0)
			{
				num2++;
				if (array3[i] < num3)
				{
					num3 = array3[i];
				}
			}
			if (BinaryRelations.eq(num, array[i]) == 0.0 && i < array.Length - 1)
			{
				array2[num4, 0] = num;
				array2[num4, 1] = num2;
				array2[num4, 2] = num3;
				num4++;
				num = array[i];
				num2 = 1;
				num3 = array3[i];
			}
			else if (BinaryRelations.eq(num, array[i]) == 0.0 && i == array.Length - 1)
			{
				array2[num4, 0] = num;
				array2[num4, 1] = num2;
				array2[num4, 2] = num3;
				num4++;
				array2[num4, 0] = array[i];
				array2[num4, 1] = 1.0;
				array2[num4, 2] = array3[i];
				num4++;
			}
			else if (i == array.Length - 1)
			{
				array2[num4, 0] = num;
				array2[num4, 1] = num2;
				array2[num4, 2] = num3;
				num4++;
			}
		}
		double[,] array4 = new double[num4, 3];
		double num5 = 0.0;
		for (int j = 0; j < num4; j++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			array4[j, 0] = array2[j, 0];
			array4[j, 1] = array2[j, 1];
			array4[j, 2] = array2[j, 2];
			if (array2[j, 1] > num5)
			{
				num5 = array2[j, 1];
			}
			if (array2[j, 2] > num5)
			{
				num5 = array2[j, 2];
			}
		}
		if (!returnOrderByDescFreqAndAscOrigPos)
		{
			return array4;
		}
		num5++;
		double[] array5 = new double[num4];
		for (int k = 0; k < num4; k++)
		{
			array5[k] = (num5 - array2[k, 1] - 1.0) * num5 + array2[k, 2];
		}
		int[] array6 = sortAsc(array5);
		for (int l = 0; l < num4; l++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			array4[l, 0] = array2[array6[l], 0];
			array4[l, 1] = array2[array6[l], 1];
			array4[l, 2] = array2[array6[l], 2];
		}
		return array4;
	}

	public static double numberOfDistValues(params double[] numbers)
	{
		if (numbers == null)
		{
			return double.NaN;
		}
		if (numbers.Length == 0)
		{
			return 0.0;
		}
		for (int i = 0; i < numbers.Length; i++)
		{
			if (double.IsNaN(numbers[i]))
			{
				return double.NaN;
			}
		}
		if (numbers.Length == 1)
		{
			return 1.0;
		}
		return getDistValues(numbers, returnOrderByDescFreqAndAscOrigPos: false).GetLength(0);
	}

	public static long gcd(long a, long b)
	{
		if (a < 0)
		{
			a = -a;
		}
		if (b < 0)
		{
			b = -b;
		}
		if (a == 0L && b != 0L)
		{
			return b;
		}
		if (a != 0L && b == 0L)
		{
			return a;
		}
		if (a == 0L)
		{
			return -1L;
		}
		if (b == 0L)
		{
			return -1L;
		}
		if (a == b)
		{
			return a;
		}
		double num = double.NaN;
		while (b != 0L)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return (long)num;
			}
			if (a > b)
			{
				long num2 = a / b - 1;
				a = ((num2 <= 0) ? (a - b) : (a - b * num2));
			}
			else
			{
				long num2 = b / a - 1;
				b = ((num2 <= 0) ? (b - a) : (b - a * num2));
			}
		}
		return a;
	}

	public static double gcd(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(a))
		{
			return double.NaN;
		}
		if (a < 0.0)
		{
			a = 0.0 - a;
		}
		if (b < 0.0)
		{
			b = 0.0 - b;
		}
		a = MathFunctions.floor(MathFunctions.abs(a));
		b = MathFunctions.floor(MathFunctions.abs(b));
		if (a == 0.0 && b != 0.0)
		{
			return b;
		}
		if (a != 0.0 && b == 0.0)
		{
			return a;
		}
		if (a == 0.0)
		{
			return double.NaN;
		}
		if (b == 0.0)
		{
			return double.NaN;
		}
		if (a == b)
		{
			return a;
		}
		while (b != 0.0)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			if (a > b)
			{
				double num = Math.Floor(a / b) - 1.0;
				a = ((!(num > 0.0)) ? Math.Floor(a - b) : Math.Floor(a - b * num));
			}
			else
			{
				double num = Math.Floor(b / a) - 1.0;
				b = ((!(num > 0.0)) ? Math.Floor(b - a) : Math.Floor(b - a * num));
			}
		}
		return a;
	}

	public static long gcd(params long[] numbers)
	{
		if (numbers == null)
		{
			return -1L;
		}
		if (numbers.Length == 0)
		{
			return -1L;
		}
		if (numbers.Length == 1)
		{
			if (numbers[0] >= 0)
			{
				return numbers[0];
			}
			return -numbers[0];
		}
		if (numbers.Length == 2)
		{
			return gcd(numbers[0], numbers[1]);
		}
		double num = double.NaN;
		for (int i = 1; i < numbers.Length; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return (long)num;
			}
			numbers[i] = gcd(numbers[i - 1], numbers[i]);
		}
		return numbers[^1];
	}

	public static double gcd(params double[] numbers)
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
			return MathFunctions.floor(MathFunctions.abs(numbers[0]));
		}
		if (numbers.Length == 2)
		{
			return gcd(numbers[0], numbers[1]);
		}
		for (int i = 1; i < numbers.Length; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			numbers[i] = gcd(numbers[i - 1], numbers[i]);
		}
		return numbers[^1];
	}

	public static long lcm(long a, long b)
	{
		a = Math.Abs(a);
		b = Math.Abs(b);
		if (a == 0L || b == 0L)
		{
			return 0L;
		}
		return a * b / gcd(a, b);
	}

	public static double lcm(double a, double b)
	{
		if (double.IsNaN(a) || double.IsNaN(a))
		{
			return double.NaN;
		}
		a = MathFunctions.floor(MathFunctions.abs(a));
		b = MathFunctions.floor(MathFunctions.abs(b));
		return a * b / gcd(a, b);
	}

	public static long lcm(params long[] numbers)
	{
		if (numbers == null)
		{
			return -1L;
		}
		if (numbers.Length == 0)
		{
			return -1L;
		}
		if (numbers.Length == 1)
		{
			if (numbers[0] >= 0)
			{
				return numbers[0];
			}
			return -numbers[0];
		}
		if (numbers.Length == 2)
		{
			return lcm(numbers[0], numbers[1]);
		}
		double num = double.NaN;
		for (int i = 1; i < numbers.Length; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return (long)num;
			}
			numbers[i] = lcm(numbers[i - 1], numbers[i]);
		}
		return numbers[^1];
	}

	public static double lcm(params double[] numbers)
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
			MathFunctions.floor(MathFunctions.abs(numbers[0]));
		}
		if (numbers.Length == 2)
		{
			return lcm(numbers[0], numbers[1]);
		}
		for (int i = 1; i < numbers.Length; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			numbers[i] = lcm(numbers[i - 1], numbers[i]);
		}
		return numbers[^1];
	}

	public static double sum(params double[] numbers)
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
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			num += num2;
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num;
	}

	public static double prod(params double[] numbers)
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
		double num = 1.0;
		foreach (double num2 in numbers)
		{
			if (double.IsNaN(num2))
			{
				return double.NaN;
			}
			num *= num2;
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
		}
		return num;
	}

	public static bool primeTest(long n)
	{
		if (n == 2)
		{
			return true;
		}
		if (n % 2 == 0L)
		{
			return false;
		}
		if (n <= 1)
		{
			return false;
		}
		long num = (long)Math.Sqrt(n);
		long num2 = 3L;
		if (mXparser.primesCache != null && mXparser.primesCache.cacheStatus)
		{
			if (n <= mXparser.primesCache.maxNumInCache)
			{
				return mXparser.primesCache.isPrime[(int)n];
			}
			long num3 = Math.Min(num, mXparser.primesCache.maxNumInCache);
			long num4;
			for (num4 = 3L; num4 <= num3; num4 += 2)
			{
				if (mXparser.primesCache.isPrime[(int)num4] && n % num4 == 0L)
				{
					return false;
				}
				if (mXparser.isCurrentCalculationCancelled())
				{
					return false;
				}
			}
			num2 = num4;
		}
		for (long num5 = num2; num5 <= num; num5 += 2)
		{
			if (n % num5 == 0L)
			{
				return false;
			}
			if (mXparser.isCurrentCalculationCancelled())
			{
				return false;
			}
		}
		return true;
	}

	public static double primeTest(double n)
	{
		if (double.IsNaN(n))
		{
			return double.NaN;
		}
		if (primeTest((long)n))
		{
			return 1.0;
		}
		return 0.0;
	}

	public static long primeCount(long n)
	{
		if (n <= 1)
		{
			return 0L;
		}
		if (n == 2)
		{
			return 1L;
		}
		long num = 1L;
		double num2 = double.NaN;
		for (long num3 = 3L; num3 <= n; num3++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return (long)num2;
			}
			if (primeTest(num3))
			{
				num++;
			}
		}
		return num;
	}

	public static double primeCount(double n)
	{
		return primeCount((long)n);
	}

	public static double sigmaSummation(Expression f, Argument index, double from, double to, double delta)
	{
		double num = 0.0;
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		if (to >= from && delta > 0.0)
		{
			double num2;
			for (num2 = from; num2 < to; num2 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num += mXparser.getFunctionValue(f, index, num2);
			}
			if (delta - (num2 - to) > 0.5 * delta)
			{
				num += mXparser.getFunctionValue(f, index, to);
			}
		}
		else if (to <= from && delta < 0.0)
		{
			double num3;
			for (num3 = from; num3 > to; num3 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num += mXparser.getFunctionValue(f, index, num3);
			}
			if (0.0 - delta - (to - num3) > -0.5 * delta)
			{
				num += mXparser.getFunctionValue(f, index, to);
			}
		}
		else if (from == to)
		{
			num += mXparser.getFunctionValue(f, index, from);
		}
		return num;
	}

	public static double piProduct(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		double num = 1.0;
		if (to >= from && delta > 0.0)
		{
			double num2;
			for (num2 = from; num2 < to; num2 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num *= mXparser.getFunctionValue(f, index, num2);
			}
			if (delta - (num2 - to) > 0.5 * delta)
			{
				num *= mXparser.getFunctionValue(f, index, to);
			}
		}
		else if (to <= from && delta < 0.0)
		{
			double num3;
			for (num3 = from; num3 > to; num3 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				num *= mXparser.getFunctionValue(f, index, num3);
			}
			if (0.0 - delta - (to - num3) > -0.5 * delta)
			{
				num *= mXparser.getFunctionValue(f, index, to);
			}
		}
		else if (from == to)
		{
			num *= mXparser.getFunctionValue(f, index, from);
		}
		return num;
	}

	public static double min(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		double num = double.PositiveInfinity;
		if (to >= from && delta > 0.0)
		{
			double functionValue;
			for (double num2 = from; num2 < to; num2 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				functionValue = mXparser.getFunctionValue(f, index, num2);
				if (functionValue < num)
				{
					num = functionValue;
				}
			}
			functionValue = mXparser.getFunctionValue(f, index, to);
			if (functionValue < num)
			{
				num = functionValue;
			}
		}
		else if (to <= from && delta < 0.0)
		{
			double functionValue;
			for (double num3 = from; num3 > to; num3 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				functionValue = mXparser.getFunctionValue(f, index, num3);
				if (functionValue < num)
				{
					num = functionValue;
				}
			}
			functionValue = mXparser.getFunctionValue(f, index, to);
			if (functionValue < num)
			{
				num = functionValue;
			}
		}
		else if (from == to)
		{
			num = mXparser.getFunctionValue(f, index, from);
		}
		return num;
	}

	public static double max(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return double.NaN;
		}
		double num = double.NegativeInfinity;
		if (to >= from && delta > 0.0)
		{
			double functionValue;
			for (double num2 = from; num2 < to; num2 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				functionValue = mXparser.getFunctionValue(f, index, num2);
				if (functionValue > num)
				{
					num = functionValue;
				}
			}
			functionValue = mXparser.getFunctionValue(f, index, to);
			if (functionValue > num)
			{
				num = functionValue;
			}
		}
		else if (to <= from && delta < 0.0)
		{
			double functionValue;
			for (double num3 = from; num3 > to; num3 += delta)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return double.NaN;
				}
				functionValue = mXparser.getFunctionValue(f, index, num3);
				if (functionValue > num)
				{
					num = functionValue;
				}
			}
			functionValue = mXparser.getFunctionValue(f, index, to);
			if (functionValue > num)
			{
				num = functionValue;
			}
		}
		else if (from == to)
		{
			num = mXparser.getFunctionValue(f, index, from);
		}
		return num;
	}

	private static string getRegExpForNumeralSystem(int numeralSystemBase)
	{
		return numeralSystemBase switch
		{
			1 => "[+-]?[bB]1\\.(1)*", 
			2 => "[+-]?[bB][2]?\\.[01]([01])*", 
			3 => "[+-]?[bB]3\\.[0-2]([0-2])*", 
			4 => "[+-]?[bB]4\\.[0-3]([0-3])*", 
			5 => "[+-]?[bB]5\\.[0-4]([0-4])*", 
			6 => "[+-]?[bB]6\\.[0-5]([0-5])*", 
			7 => "[+-]?[bB]7\\.[0-6]([0-6])*", 
			8 => "[+-]?([bB]8|[oO])\\.[0-7]([0-7])*", 
			9 => "[+-]?[bB]9\\.[0-8]([0-8])*", 
			10 => "[+-]?[bB]10\\.[0-9]([0-9])*", 
			11 => "[+-]?[bB]11\\.[0-9aA]([0-9aA])*", 
			12 => "[+-]?[bB]12\\.[0-9a-bA-B]([0-9a-bA-B])*", 
			13 => "[+-]?[bB]13\\.[0-9a-cA-C]([0-9a-cA-C])*", 
			14 => "[+-]?[bB]14\\.[0-9a-dA-D]([0-9a-dA-D])*", 
			15 => "[+-]?[bB]15\\.[0-9a-eA-E]([0-9a-eA-E])*", 
			16 => "[+-]?([bB]16|[hH])\\.[0-9a-fA-F]([0-9a-fA-F])*", 
			17 => "[+-]?[bB]17\\.[0-9a-gA-G]([0-9a-gA-G])*", 
			18 => "[+-]?[bB]18\\.[0-9a-hA-H]([0-9a-hA-H])*", 
			19 => "[+-]?[bB]19\\.[0-9a-iA-I]([0-9a-iA-I])*", 
			20 => "[+-]?[bB]20\\.[0-9a-jA-J]([0-9a-jA-J])*", 
			21 => "[+-]?[bB]21\\.[0-9a-kA-K]([0-9a-kA-K])*", 
			22 => "[+-]?[bB]22\\.[0-9a-lA-L]([0-9a-lA-L])*", 
			23 => "[+-]?[bB]23\\.[0-9a-mA-M]([0-9a-mA-M])*", 
			24 => "[+-]?[bB]24\\.[0-9a-nA-N]([0-9a-nA-N])*", 
			25 => "[+-]?[bB]25\\.[0-9a-oA-O]([0-9a-oA-O])*", 
			26 => "[+-]?[bB]26\\.[0-9a-pA-P]([0-9a-pA-P])*", 
			27 => "[+-]?[bB]27\\.[0-9a-qA-Q]([0-9a-qA-Q])*", 
			28 => "[+-]?[bB]28\\.[0-9a-rA-R]([0-9a-rA-R])*", 
			29 => "[+-]?[bB]29\\.[0-9a-sA-S]([0-9a-sA-S])*", 
			30 => "[+-]?[bB]30\\.[0-9a-tA-T]([0-9a-tA-T])*", 
			31 => "[+-]?[bB]31\\.[0-9a-uA-U]([0-9a-uA-U])*", 
			32 => "[+-]?[bB]32\\.[0-9a-vA-V]([0-9a-vA-V])*", 
			33 => "[+-]?[bB]33\\.[0-9a-wA-W]([0-9a-wA-W])*", 
			34 => "[+-]?[bB]34\\.[0-9a-xA-X]([0-9a-xA-X])*", 
			35 => "[+-]?[bB]35\\.[0-9a-yA-Y]([0-9a-yA-Y])*", 
			36 => "[+-]?[bB]36\\.[0-9a-zA-Z]([0-9a-zA-Z])*", 
			_ => "\\b\\B", 
		};
	}

	public static int digitIndex(char digitChar)
	{
		return digitChar switch
		{
			'0' => 0, 
			'1' => 1, 
			'2' => 2, 
			'3' => 3, 
			'4' => 4, 
			'5' => 5, 
			'6' => 6, 
			'7' => 7, 
			'8' => 8, 
			'9' => 9, 
			'A' => 10, 
			'B' => 11, 
			'C' => 12, 
			'D' => 13, 
			'E' => 14, 
			'F' => 15, 
			'G' => 16, 
			'H' => 17, 
			'I' => 18, 
			'J' => 19, 
			'K' => 20, 
			'L' => 21, 
			'M' => 22, 
			'N' => 23, 
			'O' => 24, 
			'P' => 25, 
			'Q' => 26, 
			'R' => 27, 
			'S' => 28, 
			'T' => 29, 
			'U' => 30, 
			'V' => 31, 
			'W' => 32, 
			'X' => 33, 
			'Y' => 34, 
			'Z' => 35, 
			'a' => 10, 
			'b' => 11, 
			'c' => 12, 
			'd' => 13, 
			'e' => 14, 
			'f' => 15, 
			'g' => 16, 
			'h' => 17, 
			'i' => 18, 
			'j' => 19, 
			'k' => 20, 
			'l' => 21, 
			'm' => 22, 
			'n' => 23, 
			'o' => 24, 
			'p' => 25, 
			'q' => 26, 
			'r' => 27, 
			's' => 28, 
			't' => 29, 
			'u' => 30, 
			'v' => 31, 
			'w' => 32, 
			'x' => 33, 
			'y' => 34, 
			'z' => 35, 
			_ => -1, 
		};
	}

	public static char digitChar(int digitIndex)
	{
		return digitIndex switch
		{
			0 => '0', 
			1 => '1', 
			2 => '2', 
			3 => '3', 
			4 => '4', 
			5 => '5', 
			6 => '6', 
			7 => '7', 
			8 => '8', 
			9 => '9', 
			10 => 'A', 
			11 => 'B', 
			12 => 'C', 
			13 => 'D', 
			14 => 'E', 
			15 => 'F', 
			16 => 'G', 
			17 => 'H', 
			18 => 'I', 
			19 => 'J', 
			20 => 'K', 
			21 => 'L', 
			22 => 'M', 
			23 => 'N', 
			24 => 'O', 
			25 => 'P', 
			26 => 'Q', 
			27 => 'R', 
			28 => 'S', 
			29 => 'T', 
			30 => 'U', 
			31 => 'V', 
			32 => 'W', 
			33 => 'X', 
			34 => 'Y', 
			35 => 'Z', 
			_ => '?', 
		};
	}

	public static int getNumeralSystemBase(string numberLiteral)
	{
		for (int i = 0; i <= 36; i++)
		{
			if (mXparser.regexMatch(numberLiteral, getRegExpForNumeralSystem(i)))
			{
				return i;
			}
		}
		return -1;
	}

	public static double convOthBase2Decimal(string numberLiteral, int numeralSystemBase)
	{
		if (numberLiteral == null)
		{
			return double.NaN;
		}
		numberLiteral = numberLiteral.Trim();
		if (numberLiteral.Length == 0)
		{
			if (numeralSystemBase == 1)
			{
				return 0.0;
			}
			return double.NaN;
		}
		if (numeralSystemBase < 1)
		{
			return double.NaN;
		}
		if (numeralSystemBase > 36)
		{
			return double.NaN;
		}
		char c = numberLiteral[0];
		double num = 1.0;
		switch (c)
		{
		case '-':
			num = -1.0;
			numberLiteral = numberLiteral.Substring(1);
			break;
		case '+':
			num = 1.0;
			numberLiteral = numberLiteral.Substring(1);
			break;
		}
		int length = numberLiteral.Length;
		double num2 = 0.0;
		for (int i = 0; i < length; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			int num3 = digitIndex(numberLiteral[i]);
			if (numeralSystemBase > 1)
			{
				if (num3 < 0 || num3 >= numeralSystemBase)
				{
					return double.NaN;
				}
				num2 = (double)numeralSystemBase * num2 + (double)num3;
			}
			else
			{
				if (num3 != 1)
				{
					return double.NaN;
				}
				num2 = (double)numeralSystemBase * num2 + (double)num3;
			}
		}
		return num * num2;
	}

	public static double convOthBase2Decimal(string numberLiteral)
	{
		if (numberLiteral == null)
		{
			return double.NaN;
		}
		numberLiteral = numberLiteral.Trim();
		int length = numberLiteral.Length;
		if (length < 2)
		{
			return double.NaN;
		}
		int numeralSystemBase = getNumeralSystemBase(numberLiteral);
		if (numeralSystemBase == -1)
		{
			return double.NaN;
		}
		int num = numberLiteral.IndexOf('.');
		if (num == 0)
		{
			return double.NaN;
		}
		char c = numberLiteral[0];
		double num2 = 1.0;
		if (c == '-')
		{
			num2 = -1.0;
		}
		string numberLiteral2 = "";
		if (length > num + 1)
		{
			numberLiteral2 = numberLiteral.Substring(num + 1);
		}
		return num2 * convOthBase2Decimal(numberLiteral2, numeralSystemBase);
	}

	public static double convOthBase2Decimal(int numeralSystemBase, params int[] digits)
	{
		if (numeralSystemBase < 1)
		{
			return double.NaN;
		}
		if (digits == null)
		{
			return double.NaN;
		}
		int num = digits.Length;
		if (num == 0)
		{
			if (numeralSystemBase == 1)
			{
				return 0.0;
			}
			return double.NaN;
		}
		double num2 = 0.0;
		for (int i = 0; i < num; i++)
		{
			int num3 = digits[i];
			if (numeralSystemBase > 1)
			{
				if (num3 < 0 || num3 >= numeralSystemBase)
				{
					return double.NaN;
				}
				num2 = (double)numeralSystemBase * num2 + (double)num3;
			}
			else
			{
				if (num3 != 1)
				{
					return double.NaN;
				}
				num2 = (double)numeralSystemBase * num2 + (double)num3;
			}
		}
		return num2;
	}

	public static double convOthBase2Decimal(double numeralSystemBase, params double[] digits)
	{
		if (numeralSystemBase < 0.0)
		{
			return double.NaN;
		}
		if (double.IsNaN(numeralSystemBase))
		{
			return double.NaN;
		}
		int num = (int)MathFunctions.floor(numeralSystemBase);
		if (digits == null)
		{
			return double.NaN;
		}
		int num2 = digits.Length;
		if (num2 == 0)
		{
			if (num == 1)
			{
				return 0.0;
			}
			return double.NaN;
		}
		int[] array = new int[num2];
		for (int i = 0; i < num2; i++)
		{
			double num3 = digits[i];
			if (double.IsNaN(num3))
			{
				return double.NaN;
			}
			array[i] = (int)num3;
		}
		return convOthBase2Decimal(num, array);
	}

	public static double convOthBase2Decimal(int[] baseAndDigits)
	{
		if (baseAndDigits == null)
		{
			return double.NaN;
		}
		if (baseAndDigits.Length == 0)
		{
			return double.NaN;
		}
		int numeralSystemBase = baseAndDigits[0];
		int[] array = new int[baseAndDigits.Length - 1];
		for (int i = 1; i < baseAndDigits.Length; i++)
		{
			array[i - 1] = baseAndDigits[i];
		}
		return convOthBase2Decimal(numeralSystemBase, array);
	}

	public static double convOthBase2Decimal(double[] baseAndDigits)
	{
		if (baseAndDigits == null)
		{
			return double.NaN;
		}
		if (baseAndDigits.Length == 0)
		{
			return double.NaN;
		}
		double numeralSystemBase = baseAndDigits[0];
		double[] array = new double[baseAndDigits.Length - 1];
		for (int i = 1; i < baseAndDigits.Length; i++)
		{
			array[i - 1] = baseAndDigits[i];
		}
		return convOthBase2Decimal(numeralSystemBase, array);
	}

	public static string convDecimal2OthBase(double decimalNumber, int numeralSystemBase)
	{
		if (double.IsNaN(decimalNumber))
		{
			return "NaN";
		}
		if (numeralSystemBase < 1)
		{
			return "NaN";
		}
		if (numeralSystemBase > 36)
		{
			return "NaN";
		}
		if (decimalNumber == 0.0)
		{
			if (numeralSystemBase > 1)
			{
				return "0";
			}
			return "";
		}
		double num = MathFunctions.floor(MathFunctions.abs(decimalNumber));
		double num2 = MathFunctions.sgn(decimalNumber);
		string text = "";
		if (num2 < 0.0)
		{
			text = "-";
		}
		if (num < (double)numeralSystemBase)
		{
			return text + digitChar((int)num);
		}
		string text2 = "";
		double num3 = num;
		if (numeralSystemBase > 1)
		{
			while (num3 >= 1.0)
			{
				int num4 = (int)(num3 % (double)numeralSystemBase);
				num3 = MathFunctions.floor(num3 / (double)numeralSystemBase);
				text2 = digitChar(num4) + text2;
			}
		}
		else
		{
			char[] array = new char[(int)num];
			for (int i = 0; i < (int)num; i++)
			{
				array[i] = '1';
			}
			text2 = new string(array);
		}
		return text + text2;
	}

	public static string convDecimal2OthBase(double decimalNumber, int numeralSystemBase, int format)
	{
		if (double.IsNaN(decimalNumber))
		{
			return "NaN";
		}
		if (numeralSystemBase < 1)
		{
			return "NaN";
		}
		if (numeralSystemBase > 36)
		{
			return "NaN";
		}
		string text = "";
		if (format == 1 || format == 2)
		{
			text = "b" + numeralSystemBase + ".";
		}
		if (format == 2)
		{
			if (numeralSystemBase == 2)
			{
				text = "b.";
			}
			if (numeralSystemBase == 8)
			{
				text = "o.";
			}
			if (numeralSystemBase == 16)
			{
				text = "h.";
			}
		}
		string text2 = "";
		if (decimalNumber < 0.0)
		{
			text2 = "-";
		}
		return text2 + text + convDecimal2OthBase(MathFunctions.abs(decimalNumber), numeralSystemBase);
	}

	public static int numberOfDigits(long number)
	{
		if (number < 0)
		{
			number = -number;
		}
		if (number < 10)
		{
			return 1;
		}
		if (number < 100)
		{
			return 2;
		}
		if (number < 1000)
		{
			return 3;
		}
		if (number < 10000)
		{
			return 4;
		}
		if (number < 100000)
		{
			return 5;
		}
		if (number < 1000000)
		{
			return 6;
		}
		if (number < 10000000)
		{
			return 7;
		}
		if (number < 100000000)
		{
			return 8;
		}
		if (number < 1000000000)
		{
			return 9;
		}
		return 10;
	}

	public static double numberOfDigits(double number)
	{
		if (double.IsNaN(number))
		{
			return double.NaN;
		}
		if (double.IsInfinity(number))
		{
			return double.PositiveInfinity;
		}
		if (number < 0.0)
		{
			number = 0.0 - number;
		}
		number = MathFunctions.floor(number);
		if (number < 10.0)
		{
			return 1.0;
		}
		if (number < 100.0)
		{
			return 2.0;
		}
		if (number < 1000.0)
		{
			return 3.0;
		}
		if (number < 10000.0)
		{
			return 4.0;
		}
		if (number < 100000.0)
		{
			return 5.0;
		}
		if (number < 1000000.0)
		{
			return 6.0;
		}
		if (number < 10000000.0)
		{
			return 7.0;
		}
		if (number < 100000000.0)
		{
			return 8.0;
		}
		if (number < 1000000000.0)
		{
			return 9.0;
		}
		if (number < 10000000000.0)
		{
			return 10.0;
		}
		if (number < 100000000000.0)
		{
			return 11.0;
		}
		if (number < 1000000000000.0)
		{
			return 12.0;
		}
		if (number < 10000000000000.0)
		{
			return 13.0;
		}
		if (number < 100000000000000.0)
		{
			return 14.0;
		}
		if (number < 1000000000000000.0)
		{
			return 15.0;
		}
		if (number < 10000000000000000.0)
		{
			return 16.0;
		}
		if (number < 1E+17)
		{
			return 17.0;
		}
		if (number < 1E+18)
		{
			return 18.0;
		}
		if (number < 1E+19)
		{
			return 19.0;
		}
		if (number < 1E+20)
		{
			return 20.0;
		}
		if (number < 1E+21)
		{
			return 21.0;
		}
		if (number < 1E+22)
		{
			return 22.0;
		}
		if (number < 1E+23)
		{
			return 23.0;
		}
		if (number < 1E+24)
		{
			return 24.0;
		}
		if (number < 1E+25)
		{
			return 25.0;
		}
		if (number < 1E+26)
		{
			return 26.0;
		}
		if (number < 1E+27)
		{
			return 27.0;
		}
		if (number < 1E+28)
		{
			return 28.0;
		}
		if (number < 1E+29)
		{
			return 29.0;
		}
		if (number < 1E+30)
		{
			return 30.0;
		}
		if (number < 1E+31)
		{
			return 31.0;
		}
		if (number < 1E+32)
		{
			return 32.0;
		}
		if (number < 1E+33)
		{
			return 33.0;
		}
		if (number < 1E+34)
		{
			return 34.0;
		}
		if (number < 1E+35)
		{
			return 35.0;
		}
		if (number < 1E+36)
		{
			return 36.0;
		}
		if (number < 1E+37)
		{
			return 37.0;
		}
		if (number < 1E+38)
		{
			return 38.0;
		}
		if (number < 1E+39)
		{
			return 39.0;
		}
		if (number < 1E+40)
		{
			return 40.0;
		}
		if (number < 1E+41)
		{
			return 41.0;
		}
		if (number < 1E+42)
		{
			return 42.0;
		}
		if (number < 1E+43)
		{
			return 43.0;
		}
		if (number < 1E+44)
		{
			return 44.0;
		}
		if (number < 1E+45)
		{
			return 45.0;
		}
		if (number < 1E+46)
		{
			return 46.0;
		}
		if (number < 1E+47)
		{
			return 47.0;
		}
		if (number < 1E+48)
		{
			return 48.0;
		}
		if (number < 1E+49)
		{
			return 49.0;
		}
		if (number < 1E+50)
		{
			return 50.0;
		}
		if (number < 1E+51)
		{
			return 51.0;
		}
		if (number < 1E+52)
		{
			return 52.0;
		}
		if (number < 1E+53)
		{
			return 53.0;
		}
		if (number < 1E+54)
		{
			return 54.0;
		}
		if (number < 1E+55)
		{
			return 55.0;
		}
		if (number < 1E+56)
		{
			return 56.0;
		}
		if (number < 1E+57)
		{
			return 57.0;
		}
		if (number < 1E+58)
		{
			return 58.0;
		}
		if (number < 1E+59)
		{
			return 59.0;
		}
		if (number < 1E+60)
		{
			return 60.0;
		}
		if (number < 1E+61)
		{
			return 61.0;
		}
		if (number < 1E+62)
		{
			return 62.0;
		}
		if (number < 1E+63)
		{
			return 63.0;
		}
		if (number < 1E+64)
		{
			return 64.0;
		}
		if (number < 1E+65)
		{
			return 65.0;
		}
		if (number < 1E+66)
		{
			return 66.0;
		}
		if (number < 1E+67)
		{
			return 67.0;
		}
		if (number < 1E+68)
		{
			return 68.0;
		}
		if (number < 1E+69)
		{
			return 69.0;
		}
		if (number < 1E+70)
		{
			return 70.0;
		}
		if (number < 1E+71)
		{
			return 71.0;
		}
		if (number < 1E+72)
		{
			return 72.0;
		}
		if (number < 1E+73)
		{
			return 73.0;
		}
		if (number < 1E+74)
		{
			return 74.0;
		}
		if (number < 1E+75)
		{
			return 75.0;
		}
		if (number < 1E+76)
		{
			return 76.0;
		}
		if (number < 1E+77)
		{
			return 77.0;
		}
		if (number < 1E+78)
		{
			return 78.0;
		}
		if (number < 1E+79)
		{
			return 79.0;
		}
		if (number < 1E+80)
		{
			return 80.0;
		}
		if (number < 1E+81)
		{
			return 81.0;
		}
		if (number < 1E+82)
		{
			return 82.0;
		}
		if (number < 1E+83)
		{
			return 83.0;
		}
		if (number < 1E+84)
		{
			return 84.0;
		}
		if (number < 1E+85)
		{
			return 85.0;
		}
		if (number < 1E+86)
		{
			return 86.0;
		}
		if (number < 1E+87)
		{
			return 87.0;
		}
		if (number < 1E+88)
		{
			return 88.0;
		}
		if (number < 1E+89)
		{
			return 89.0;
		}
		if (number < 1E+90)
		{
			return 90.0;
		}
		if (number < 1E+91)
		{
			return 91.0;
		}
		if (number < 1E+92)
		{
			return 92.0;
		}
		if (number < 1E+93)
		{
			return 93.0;
		}
		if (number < 1E+94)
		{
			return 94.0;
		}
		if (number < 1E+95)
		{
			return 95.0;
		}
		if (number < 1E+96)
		{
			return 96.0;
		}
		if (number < 1E+97)
		{
			return 97.0;
		}
		if (number < 1E+98)
		{
			return 98.0;
		}
		if (number < 1E+99)
		{
			return 99.0;
		}
		if (number < 1E+100)
		{
			return 100.0;
		}
		if (number < 1E+101)
		{
			return 101.0;
		}
		if (number < 1E+102)
		{
			return 102.0;
		}
		if (number < 1E+103)
		{
			return 103.0;
		}
		if (number < 1E+104)
		{
			return 104.0;
		}
		if (number < 1E+105)
		{
			return 105.0;
		}
		if (number < 1E+106)
		{
			return 106.0;
		}
		if (number < 1E+107)
		{
			return 107.0;
		}
		if (number < 1E+108)
		{
			return 108.0;
		}
		if (number < 1E+109)
		{
			return 109.0;
		}
		if (number < 1E+110)
		{
			return 110.0;
		}
		if (number < 1E+111)
		{
			return 111.0;
		}
		if (number < 1E+112)
		{
			return 112.0;
		}
		if (number < 1E+113)
		{
			return 113.0;
		}
		if (number < 1E+114)
		{
			return 114.0;
		}
		if (number < 1E+115)
		{
			return 115.0;
		}
		if (number < 1E+116)
		{
			return 116.0;
		}
		if (number < 1E+117)
		{
			return 117.0;
		}
		if (number < 1E+118)
		{
			return 118.0;
		}
		if (number < 1E+119)
		{
			return 119.0;
		}
		if (number < 1E+120)
		{
			return 120.0;
		}
		if (number < 1E+121)
		{
			return 121.0;
		}
		if (number < 1E+122)
		{
			return 122.0;
		}
		if (number < 1E+123)
		{
			return 123.0;
		}
		if (number < 1E+124)
		{
			return 124.0;
		}
		if (number < 1E+125)
		{
			return 125.0;
		}
		if (number < 1E+126)
		{
			return 126.0;
		}
		if (number < 1E+127)
		{
			return 127.0;
		}
		if (number < 1E+128)
		{
			return 128.0;
		}
		if (number < 1E+129)
		{
			return 129.0;
		}
		if (number < 1E+130)
		{
			return 130.0;
		}
		if (number < 1E+131)
		{
			return 131.0;
		}
		if (number < 1E+132)
		{
			return 132.0;
		}
		if (number < 1E+133)
		{
			return 133.0;
		}
		if (number < 1E+134)
		{
			return 134.0;
		}
		if (number < 1E+135)
		{
			return 135.0;
		}
		if (number < 1E+136)
		{
			return 136.0;
		}
		if (number < 1E+137)
		{
			return 137.0;
		}
		if (number < 1E+138)
		{
			return 138.0;
		}
		if (number < 1E+139)
		{
			return 139.0;
		}
		if (number < 1E+140)
		{
			return 140.0;
		}
		if (number < 1E+141)
		{
			return 141.0;
		}
		if (number < 1E+142)
		{
			return 142.0;
		}
		if (number < 1E+143)
		{
			return 143.0;
		}
		if (number < 1E+144)
		{
			return 144.0;
		}
		if (number < 1E+145)
		{
			return 145.0;
		}
		if (number < 1E+146)
		{
			return 146.0;
		}
		if (number < 1E+147)
		{
			return 147.0;
		}
		if (number < 1E+148)
		{
			return 148.0;
		}
		if (number < 1E+149)
		{
			return 149.0;
		}
		if (number < 1E+150)
		{
			return 150.0;
		}
		if (number < 1E+151)
		{
			return 151.0;
		}
		if (number < 1E+152)
		{
			return 152.0;
		}
		if (number < 1E+153)
		{
			return 153.0;
		}
		if (number < 1E+154)
		{
			return 154.0;
		}
		if (number < 1E+155)
		{
			return 155.0;
		}
		if (number < 1E+156)
		{
			return 156.0;
		}
		if (number < 1E+157)
		{
			return 157.0;
		}
		if (number < 1E+158)
		{
			return 158.0;
		}
		if (number < 1E+159)
		{
			return 159.0;
		}
		if (number < 1E+160)
		{
			return 160.0;
		}
		if (number < 1E+161)
		{
			return 161.0;
		}
		if (number < 1E+162)
		{
			return 162.0;
		}
		if (number < 1E+163)
		{
			return 163.0;
		}
		if (number < 1E+164)
		{
			return 164.0;
		}
		if (number < 1E+165)
		{
			return 165.0;
		}
		if (number < 1E+166)
		{
			return 166.0;
		}
		if (number < 1E+167)
		{
			return 167.0;
		}
		if (number < 1E+168)
		{
			return 168.0;
		}
		if (number < 1E+169)
		{
			return 169.0;
		}
		if (number < 1E+170)
		{
			return 170.0;
		}
		if (number < 1E+171)
		{
			return 171.0;
		}
		if (number < 1E+172)
		{
			return 172.0;
		}
		if (number < 1E+173)
		{
			return 173.0;
		}
		if (number < 1E+174)
		{
			return 174.0;
		}
		if (number < 1E+175)
		{
			return 175.0;
		}
		if (number < 1E+176)
		{
			return 176.0;
		}
		if (number < 1E+177)
		{
			return 177.0;
		}
		if (number < 1E+178)
		{
			return 178.0;
		}
		if (number < 1E+179)
		{
			return 179.0;
		}
		if (number < 1E+180)
		{
			return 180.0;
		}
		if (number < 1E+181)
		{
			return 181.0;
		}
		if (number < 1E+182)
		{
			return 182.0;
		}
		if (number < 1E+183)
		{
			return 183.0;
		}
		if (number < 1E+184)
		{
			return 184.0;
		}
		if (number < 1E+185)
		{
			return 185.0;
		}
		if (number < 1E+186)
		{
			return 186.0;
		}
		if (number < 1E+187)
		{
			return 187.0;
		}
		if (number < 1E+188)
		{
			return 188.0;
		}
		if (number < 1E+189)
		{
			return 189.0;
		}
		if (number < 1E+190)
		{
			return 190.0;
		}
		if (number < 1E+191)
		{
			return 191.0;
		}
		if (number < 1E+192)
		{
			return 192.0;
		}
		if (number < 1E+193)
		{
			return 193.0;
		}
		if (number < 1E+194)
		{
			return 194.0;
		}
		if (number < 1E+195)
		{
			return 195.0;
		}
		if (number < 1E+196)
		{
			return 196.0;
		}
		if (number < 1E+197)
		{
			return 197.0;
		}
		if (number < 1E+198)
		{
			return 198.0;
		}
		if (number < 1E+199)
		{
			return 199.0;
		}
		if (number < 1E+200)
		{
			return 200.0;
		}
		if (number < 1E+201)
		{
			return 201.0;
		}
		if (number < 1E+202)
		{
			return 202.0;
		}
		if (number < 1E+203)
		{
			return 203.0;
		}
		if (number < 1E+204)
		{
			return 204.0;
		}
		if (number < 1E+205)
		{
			return 205.0;
		}
		if (number < 1E+206)
		{
			return 206.0;
		}
		if (number < 1E+207)
		{
			return 207.0;
		}
		if (number < 1E+208)
		{
			return 208.0;
		}
		if (number < 1E+209)
		{
			return 209.0;
		}
		if (number < 1E+210)
		{
			return 210.0;
		}
		if (number < 1E+211)
		{
			return 211.0;
		}
		if (number < 1E+212)
		{
			return 212.0;
		}
		if (number < 1E+213)
		{
			return 213.0;
		}
		if (number < 1E+214)
		{
			return 214.0;
		}
		if (number < 1E+215)
		{
			return 215.0;
		}
		if (number < 1E+216)
		{
			return 216.0;
		}
		if (number < 1E+217)
		{
			return 217.0;
		}
		if (number < 1E+218)
		{
			return 218.0;
		}
		if (number < 1E+219)
		{
			return 219.0;
		}
		if (number < 1E+220)
		{
			return 220.0;
		}
		if (number < 1E+221)
		{
			return 221.0;
		}
		if (number < 1E+222)
		{
			return 222.0;
		}
		if (number < 1E+223)
		{
			return 223.0;
		}
		if (number < 1E+224)
		{
			return 224.0;
		}
		if (number < 1E+225)
		{
			return 225.0;
		}
		if (number < 1E+226)
		{
			return 226.0;
		}
		if (number < 1E+227)
		{
			return 227.0;
		}
		if (number < 1E+228)
		{
			return 228.0;
		}
		if (number < 1E+229)
		{
			return 229.0;
		}
		if (number < 1E+230)
		{
			return 230.0;
		}
		if (number < 1E+231)
		{
			return 231.0;
		}
		if (number < 1E+232)
		{
			return 232.0;
		}
		if (number < 1E+233)
		{
			return 233.0;
		}
		if (number < 1E+234)
		{
			return 234.0;
		}
		if (number < 1E+235)
		{
			return 235.0;
		}
		if (number < 1E+236)
		{
			return 236.0;
		}
		if (number < 1E+237)
		{
			return 237.0;
		}
		if (number < 1E+238)
		{
			return 238.0;
		}
		if (number < 1E+239)
		{
			return 239.0;
		}
		if (number < 1E+240)
		{
			return 240.0;
		}
		if (number < 1E+241)
		{
			return 241.0;
		}
		if (number < 1E+242)
		{
			return 242.0;
		}
		if (number < 1E+243)
		{
			return 243.0;
		}
		if (number < 1E+244)
		{
			return 244.0;
		}
		if (number < 1E+245)
		{
			return 245.0;
		}
		if (number < 1E+246)
		{
			return 246.0;
		}
		if (number < 1E+247)
		{
			return 247.0;
		}
		if (number < 1E+248)
		{
			return 248.0;
		}
		if (number < 1E+249)
		{
			return 249.0;
		}
		if (number < 1E+250)
		{
			return 250.0;
		}
		if (number < 1E+251)
		{
			return 251.0;
		}
		if (number < 1E+252)
		{
			return 252.0;
		}
		if (number < 1E+253)
		{
			return 253.0;
		}
		if (number < 1E+254)
		{
			return 254.0;
		}
		if (number < 1E+255)
		{
			return 255.0;
		}
		if (number < 1E+256)
		{
			return 256.0;
		}
		if (number < 1E+257)
		{
			return 257.0;
		}
		if (number < 1E+258)
		{
			return 258.0;
		}
		if (number < 1E+259)
		{
			return 259.0;
		}
		if (number < 1E+260)
		{
			return 260.0;
		}
		if (number < 1E+261)
		{
			return 261.0;
		}
		if (number < 1E+262)
		{
			return 262.0;
		}
		if (number < 1E+263)
		{
			return 263.0;
		}
		if (number < 1E+264)
		{
			return 264.0;
		}
		if (number < 1E+265)
		{
			return 265.0;
		}
		if (number < 1E+266)
		{
			return 266.0;
		}
		if (number < 1E+267)
		{
			return 267.0;
		}
		if (number < 1E+268)
		{
			return 268.0;
		}
		if (number < 1E+269)
		{
			return 269.0;
		}
		if (number < 1E+270)
		{
			return 270.0;
		}
		if (number < 1E+271)
		{
			return 271.0;
		}
		if (number < 1E+272)
		{
			return 272.0;
		}
		if (number < 1E+273)
		{
			return 273.0;
		}
		if (number < 1E+274)
		{
			return 274.0;
		}
		if (number < 1E+275)
		{
			return 275.0;
		}
		if (number < 1E+276)
		{
			return 276.0;
		}
		if (number < 1E+277)
		{
			return 277.0;
		}
		if (number < 1E+278)
		{
			return 278.0;
		}
		if (number < 1E+279)
		{
			return 279.0;
		}
		if (number < 1E+280)
		{
			return 280.0;
		}
		if (number < 1E+281)
		{
			return 281.0;
		}
		if (number < 1E+282)
		{
			return 282.0;
		}
		if (number < 1E+283)
		{
			return 283.0;
		}
		if (number < 1E+284)
		{
			return 284.0;
		}
		if (number < 1E+285)
		{
			return 285.0;
		}
		if (number < 1E+286)
		{
			return 286.0;
		}
		if (number < 1E+287)
		{
			return 287.0;
		}
		if (number < 1E+288)
		{
			return 288.0;
		}
		if (number < 1E+289)
		{
			return 289.0;
		}
		if (number < 1E+290)
		{
			return 290.0;
		}
		if (number < 1E+291)
		{
			return 291.0;
		}
		if (number < 1E+292)
		{
			return 292.0;
		}
		if (number < 1E+293)
		{
			return 293.0;
		}
		if (number < 1E+294)
		{
			return 294.0;
		}
		if (number < 1E+295)
		{
			return 295.0;
		}
		if (number < 1E+296)
		{
			return 296.0;
		}
		if (number < 1E+297)
		{
			return 297.0;
		}
		if (number < 1E+298)
		{
			return 298.0;
		}
		if (number < 1E+299)
		{
			return 299.0;
		}
		if (number < 1E+300)
		{
			return 300.0;
		}
		if (number < 1E+301)
		{
			return 301.0;
		}
		if (number < 1E+302)
		{
			return 302.0;
		}
		if (number < 1E+303)
		{
			return 303.0;
		}
		if (number < 1E+304)
		{
			return 304.0;
		}
		if (number < 1E+305)
		{
			return 305.0;
		}
		if (number < 1E+306)
		{
			return 306.0;
		}
		if (number < 1E+307)
		{
			return 307.0;
		}
		if (number < 1E+308)
		{
			return 308.0;
		}
		return 309.0;
	}

	public static long numberOfDigits(long number, long numeralSystemBase)
	{
		if (numeralSystemBase < 1)
		{
			return -1L;
		}
		if (number < 0)
		{
			number = -number;
		}
		switch (numeralSystemBase)
		{
		case 10L:
			return numberOfDigits(number);
		case 1L:
			return (int)number;
		default:
		{
			if (number < numeralSystemBase)
			{
				return 1L;
			}
			long num = number;
			long num2 = 0L;
			double num3 = double.NaN;
			while (num >= 1)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return (long)num3;
				}
				num /= numeralSystemBase;
				num2++;
			}
			return num2;
		}
		}
	}

	public static double numberOfDigits(double number, double numeralSystemBase)
	{
		if (double.IsNaN(number))
		{
			return double.NaN;
		}
		if (double.IsNaN(numeralSystemBase))
		{
			return double.NaN;
		}
		if (double.IsInfinity(numeralSystemBase))
		{
			return double.NaN;
		}
		if (numeralSystemBase < 1.0)
		{
			return double.NaN;
		}
		if (double.IsInfinity(number))
		{
			return double.PositiveInfinity;
		}
		if (number < 0.0)
		{
			number = 0.0 - number;
		}
		number = MathFunctions.floor(number);
		numeralSystemBase = MathFunctions.floor(numeralSystemBase);
		if (numeralSystemBase == 10.0)
		{
			return numberOfDigits(number);
		}
		if (numeralSystemBase == 1.0)
		{
			return (int)number;
		}
		if (number < numeralSystemBase)
		{
			return 1.0;
		}
		double num = number;
		double num2 = 0.0;
		while (num >= 1.0)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			num = MathFunctions.floor(num / numeralSystemBase);
			num2++;
		}
		return num2;
	}

	public static int digitAtPosition(long number, int position, int numeralSystemBase)
	{
		if (numeralSystemBase < 1)
		{
			return -1;
		}
		if (number < 0)
		{
			number = -number;
		}
		int num = (int)numberOfDigits(number, numeralSystemBase);
		if (position <= -num)
		{
			if (numeralSystemBase > 1)
			{
				return 0;
			}
			return -1;
		}
		if (position > num)
		{
			return -1;
		}
		if (numeralSystemBase == 1)
		{
			return 1;
		}
		int[] array = new int[num];
		long num2 = number;
		int num3 = num;
		double num4 = double.NaN;
		while (num2 >= 1)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return (int)num4;
			}
			int num5 = (int)num2 % numeralSystemBase;
			num2 /= numeralSystemBase;
			num3--;
			array[num3] = num5;
		}
		if (position >= 1)
		{
			return array[position - 1];
		}
		return array[num + position - 1];
	}

	public static int digitAtPosition(long number, int position)
	{
		return digitAtPosition(number, position, 10);
	}

	public static double digitAtPosition(double number, double position, double numeralSystemBase)
	{
		if (double.IsNaN(number))
		{
			return double.NaN;
		}
		if (double.IsNaN(position))
		{
			return double.NaN;
		}
		if (double.IsNaN(numeralSystemBase))
		{
			return double.NaN;
		}
		if (double.IsInfinity(number))
		{
			return double.NaN;
		}
		if (double.IsInfinity(position))
		{
			return double.NaN;
		}
		if (double.IsInfinity(numeralSystemBase))
		{
			return double.NaN;
		}
		if (numeralSystemBase < 1.0)
		{
			return double.NaN;
		}
		if (number < 0.0)
		{
			number = 0.0 - number;
		}
		number = MathFunctions.floor(number);
		numeralSystemBase = MathFunctions.floor(numeralSystemBase);
		int num = (int)numberOfDigits(number, numeralSystemBase);
		if (position <= (double)(-num))
		{
			if (numeralSystemBase > 1.0)
			{
				return 0.0;
			}
			return double.NaN;
		}
		if (position > (double)num)
		{
			return double.NaN;
		}
		if (numeralSystemBase == 1.0)
		{
			return 1.0;
		}
		double[] array = new double[num];
		double num2 = number;
		int num3 = num;
		while (num2 >= 1.0)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				return double.NaN;
			}
			double num4 = MathFunctions.floor(num2 % numeralSystemBase);
			num2 = MathFunctions.floor(num2 / numeralSystemBase);
			num3--;
			array[num3] = num4;
		}
		if (position >= 1.0)
		{
			return array[(int)(position - 1.0)];
		}
		return array[(int)((double)num + position - 1.0)];
	}

	public static double digitAtPosition(double number, double position)
	{
		return digitAtPosition(number, position, 10.0);
	}

	public static long[] primeFactors(long number)
	{
		long[] result = new long[0];
		if (number == 0L)
		{
			return result;
		}
		if (number < 0)
		{
			number = -number;
		}
		if (number == 1)
		{
			return new long[1] { 1L };
		}
		if (mXparser.primesCache != null && mXparser.primesCache.getCacheStatus() && number <= int.MaxValue && mXparser.primesCache.primeTest((int)number) == 1)
		{
			return new long[1] { number };
		}
		long num = number;
		List<long> list = new List<long>();
		for (long num2 = 2L; num2 <= num / num2; num2++)
		{
			while (num % num2 == 0L)
			{
				list.Add(num2);
				num /= num2;
			}
		}
		if (num > 1)
		{
			list.Add(num);
		}
		int count = list.Count;
		long[] array = new long[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public static double[] primeFactors(double number)
	{
		double[] result = new double[0];
		if (double.IsNaN(number))
		{
			return result;
		}
		if (double.IsInfinity(number))
		{
			return result;
		}
		number = MathFunctions.floor(MathFunctions.abs(number));
		if (number == 0.0)
		{
			return result;
		}
		if (number == 1.0)
		{
			return new double[1] { 1.0 };
		}
		if (mXparser.primesCache != null && mXparser.primesCache.getCacheStatus() && number <= 2147483647.0 && mXparser.primesCache.primeTest((int)number) == 1)
		{
			return new double[1] { number };
		}
		double num = number;
		List<double> list = new List<double>();
		double num2 = 2.0;
		while (num2 <= MathFunctions.floor(num / num2))
		{
			while (num % num2 == 0.0)
			{
				list.Add(num2);
				num = MathFunctions.floor(num / num2);
			}
			MathFunctions.floor(num2++);
		}
		if (num > 1.0)
		{
			list.Add(num);
		}
		int count = list.Count;
		double[] array = new double[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public static double numberOfPrimeFactors(double number)
	{
		if (double.IsNaN(number))
		{
			return double.NaN;
		}
		double[] array = primeFactors(number);
		if (array.Length <= 1)
		{
			return array.Length;
		}
		return getDistValues(array, returnOrderByDescFreqAndAscOrigPos: false).GetLength(0);
	}

	public static double primeFactorValue(double number, double id)
	{
		if (double.IsNaN(number))
		{
			return double.NaN;
		}
		if (double.IsNaN(id))
		{
			return double.NaN;
		}
		if (double.IsInfinity(number))
		{
			return double.NaN;
		}
		if (double.IsInfinity(id))
		{
			return double.NaN;
		}
		number = MathFunctions.floor(MathFunctions.abs(number));
		if (number == 0.0)
		{
			return double.NaN;
		}
		if (id < 1.0)
		{
			return 1.0;
		}
		id = MathFunctions.floor(id);
		if (id > 2147483647.0)
		{
			return 1.0;
		}
		double[,] distValues = getDistValues(primeFactors(number), returnOrderByDescFreqAndAscOrigPos: false);
		int length = distValues.GetLength(0);
		if (id > (double)length)
		{
			return 1.0;
		}
		return distValues[(int)(id - 1.0), 0];
	}

	public static double primeFactorExponent(double number, double id)
	{
		if (double.IsNaN(number))
		{
			return double.NaN;
		}
		if (double.IsNaN(id))
		{
			return double.NaN;
		}
		if (double.IsInfinity(number))
		{
			return double.NaN;
		}
		if (double.IsInfinity(id))
		{
			return double.NaN;
		}
		number = MathFunctions.floor(MathFunctions.abs(number));
		if (number == 0.0)
		{
			return double.NaN;
		}
		if (id < 1.0)
		{
			return 0.0;
		}
		id = MathFunctions.floor(id);
		if (id > 2147483647.0)
		{
			return 0.0;
		}
		double[,] distValues = getDistValues(primeFactors(number), returnOrderByDescFreqAndAscOrigPos: false);
		int length = distValues.GetLength(0);
		if (id > (double)length)
		{
			return 0.0;
		}
		return distValues[(int)(id - 1.0), 1];
	}

	private static double[] fractionToDoubleArray(double sign, double numerator, double denominator)
	{
		return new double[3] { sign, numerator, denominator };
	}

	private static double[] mixedFractionToDoubleArray(double sign, double whole, double numerator, double denominator)
	{
		return new double[4] { sign, whole, numerator, denominator };
	}

	public static double[] toFraction(double value)
	{
		if (double.IsNaN(value))
		{
			return fractionToDoubleArray(double.NaN, double.NaN, double.NaN);
		}
		if (double.IsInfinity(value))
		{
			return fractionToDoubleArray(double.NaN, double.NaN, double.NaN);
		}
		if (value == 0.0)
		{
			return fractionToDoubleArray(0.0, 0.0, 1.0);
		}
		double sign = 1.0;
		if (value < 0.0)
		{
			value = 0.0 - value;
			sign = -1.0;
		}
		double num = MathFunctions.roundHalfUp(value, 0);
		double num2 = Math.Floor(value);
		double num3 = numberOfDigits(num2);
		double num4 = 1.0;
		for (int i = 1; (double)i < num3 - 1.0; i++)
		{
			num4 = Math.Floor(num4 * 10.0);
		}
		double num5 = BinaryRelations.DEFAULT_COMPARISON_EPSILON * num4;
		if (value >= 1.0 && Math.Abs(value - num) <= num5)
		{
			return fractionToDoubleArray(sign, num2, 1.0);
		}
		int num6 = MathFunctions.ulpDecimalDigitsBefore(value);
		if (num6 <= 0)
		{
			return fractionToDoubleArray(sign, num2, 1.0);
		}
		double num7 = value - num2;
		double num8 = 0.0;
		double num14;
		double num12;
		double num13;
		while (num8 <= (double)TO_FRACTION_INIT_SEARCH_SIZE && !mXparser.isCurrentCalculationCancelled())
		{
			num8++;
			double num9 = num8 / num7;
			double num10 = MathFunctions.roundHalfUp(num9, 0);
			double num11 = num8 / num10;
			if (Math.Abs(num9 - num10) <= num5 || Math.Abs(num11 - num7) <= num5)
			{
				num12 = num8;
				num13 = num10;
				num14 = gcd(num12, num13);
				num12 = Math.Floor(num12 / num14);
				num13 = Math.Floor(num13 / num14);
				return fractionToDoubleArray(sign, Math.Floor(num2 * num13 + num12), num13);
			}
		}
		double num15 = MathFunctions.roundHalfUp(value, num6);
		num4 = 1.0;
		for (int j = 1; j < num6; j++)
		{
			num4 = Math.Floor(num4 * 10.0);
		}
		double num16 = Math.Floor(num15 * num4);
		double num17 = num4;
		num14 = gcd(num16, num17);
		num12 = Math.Floor(num16 / num14);
		num13 = Math.Floor(num17 / num14);
		double num18;
		double num19;
		if (num13 > num12)
		{
			num18 = num13;
			num19 = num12;
		}
		else
		{
			num18 = num12;
			num19 = num13;
		}
		double num20 = num18 / num19;
		int num21 = MathFunctions.ulpDecimalDigitsBefore(num20);
		if (num21 > 0)
		{
			num20 = MathFunctions.roundHalfUp(num20, num21 - 1);
		}
		double num22 = Math.Floor(num20);
		if (Math.Abs(num20 - num22) <= num5)
		{
			num12 = Math.Floor(num12 / num19);
			num13 = Math.Floor(num13 / num19);
		}
		return fractionToDoubleArray(sign, num12, num13);
	}

	public static double[] toMixedFraction(double value)
	{
		double[] array = toFraction(value);
		double sign = array[0];
		double num = array[1];
		double num2 = array[2];
		if (double.IsNaN(num))
		{
			return mixedFractionToDoubleArray(double.NaN, double.NaN, double.NaN, double.NaN);
		}
		if (double.IsNaN(num2))
		{
			return mixedFractionToDoubleArray(double.NaN, double.NaN, double.NaN, double.NaN);
		}
		if (num < num2)
		{
			return mixedFractionToDoubleArray(sign, 0.0, num, num2);
		}
		double num3 = Math.Floor(num / num2);
		num = Math.Floor(num - num3 * num2);
		return mixedFractionToDoubleArray(sign, num3, num, num2);
	}

	public static string fractionToString(double[] fraction)
	{
		bool flag = false;
		if (fraction.Length != 3 && fraction.Length != 4)
		{
			return "[NaN]";
		}
		int num = 0;
		int num2 = 1;
		int num3;
		int num4;
		if (fraction.Length == 4)
		{
			flag = true;
			num3 = 2;
			num4 = 3;
		}
		else
		{
			num3 = 1;
			num4 = 2;
		}
		if (double.IsNaN(fraction[0]))
		{
			return "[NaN]";
		}
		if (double.IsNaN(fraction[1]))
		{
			return "[NaN]";
		}
		if (double.IsNaN(fraction[2]))
		{
			return "[NaN]";
		}
		if (flag && double.IsNaN(fraction[3]))
		{
			return "[NaN]";
		}
		double num5 = fraction[num];
		double num6 = fraction[num3];
		double num7 = fraction[num4];
		string text = $"{num6:0}";
		string text2 = $"{num7:0}";
		if (!flag)
		{
			if (num6 == 0.0)
			{
				return "0";
			}
			if (num7 == 1.0)
			{
				if (num5 >= 0.0)
				{
					return text;
				}
				return "-" + text;
			}
			if (num5 >= 0.0)
			{
				return text + "/" + text2;
			}
			return "-" + text + "/" + text2;
		}
		double num8 = fraction[num2];
		string text3 = $"{num8:0}";
		if (num6 == 0.0)
		{
			if (num8 == 0.0)
			{
				return "0";
			}
			if (num5 >= 0.0)
			{
				return text3;
			}
			return "-" + text3;
		}
		if (num8 == 0.0)
		{
			if (num5 >= 0.0)
			{
				return text + "/" + text2;
			}
			return "-" + text + "/" + text2;
		}
		if (num5 >= 0.0)
		{
			return text3 + "+" + text + "/" + text2;
		}
		return "-" + text3 + "-" + text + "/" + text2;
	}

	public static string toFractionString(double value)
	{
		return fractionToString(toFraction(value));
	}

	public static string toMixedFractionString(double value)
	{
		return fractionToString(toMixedFraction(value));
	}
}
