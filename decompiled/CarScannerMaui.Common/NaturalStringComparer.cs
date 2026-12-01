using System;
using System.Collections.Generic;

namespace CarScannerMaui.Common;

public sealed class NaturalStringComparer : IComparer<string>
{
	public static readonly NaturalStringComparer Instance = new NaturalStringComparer();

	private NaturalStringComparer()
	{
	}

	public int Compare(string? x, string? y)
	{
		if ((object)x == y)
		{
			return 0;
		}
		if (x == null)
		{
			return -1;
		}
		if (y == null)
		{
			return 1;
		}
		int i = 0;
		int j = 0;
		while (i < x.Length && j < y.Length)
		{
			char c = x[i];
			char c2 = y[j];
			bool flag = char.IsDigit(c);
			bool flag2 = char.IsDigit(c2);
			if (flag & flag2)
			{
				int num = i;
				for (; i < x.Length && char.IsDigit(x[i]); i++)
				{
				}
				int num2 = j;
				for (; j < y.Length && char.IsDigit(y[j]); j++)
				{
				}
				ReadOnlySpan<char> readOnlySpan = x.AsSpan(num, i - num);
				ReadOnlySpan<char> readOnlySpan2 = y.AsSpan(num2, j - num2);
				int k;
				for (k = 0; k < readOnlySpan.Length - 1 && readOnlySpan[k] == '0'; k++)
				{
				}
				int l;
				for (l = 0; l < readOnlySpan2.Length - 1 && readOnlySpan2[l] == '0'; l++)
				{
				}
				readOnlySpan = readOnlySpan.Slice(k);
				readOnlySpan2 = readOnlySpan2.Slice(l);
				if (readOnlySpan.Length != readOnlySpan2.Length)
				{
					return readOnlySpan.Length.CompareTo(readOnlySpan2.Length);
				}
				for (int m = 0; m < readOnlySpan.Length; m++)
				{
					int num3 = readOnlySpan[m] - readOnlySpan2[m];
					if (num3 != 0)
					{
						return num3;
					}
				}
			}
			else
			{
				if (c != c2)
				{
					return c.CompareTo(c2);
				}
				i++;
				j++;
			}
		}
		return x.Length.CompareTo(y.Length);
	}
}
