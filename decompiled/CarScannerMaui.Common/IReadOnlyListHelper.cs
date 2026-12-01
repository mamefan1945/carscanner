using System;
using System.Collections.Generic;

namespace CarScannerMaui.Common;

internal static class IReadOnlyListHelper
{
	public static int FindIndex<T>(this IReadOnlyList<T> list, Predicate<T> match)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (match == null)
		{
			throw new ArgumentNullException("match");
		}
		for (int num = 0; num < list.Count; num++)
		{
			if (match(list[num]))
			{
				return num;
			}
		}
		return -1;
	}
}
