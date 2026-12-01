using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace CarScannerMaui.Common;

internal static class ArrayHelpers
{
	public static bool ArrayEquals<T>(T[] arr1, T[] arr2)
	{
		if (arr1 == null && arr2 == null)
		{
			return true;
		}
		if ((arr1 == null) | (arr2 == null))
		{
			return false;
		}
		if (arr1.Length != arr2.Length)
		{
			return false;
		}
		for (int num = 0; num < arr1.Length; num++)
		{
			T val = arr1[num];
			T val2 = arr2[num];
			if (val != null || val2 != null)
			{
				if ((arr1[num] == null) | (arr2[num] == null))
				{
					return false;
				}
				if (!val.Equals(val2))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool ArrayEquals<T>(Collection<T> arr1, Collection<T> arr2)
	{
		if (arr1 == null && arr2 == null)
		{
			return true;
		}
		if ((arr1 == null) | (arr2 == null))
		{
			return false;
		}
		if (arr1.Count != arr2.Count)
		{
			return false;
		}
		for (int num = 0; num < arr1.Count; num++)
		{
			T val = arr1[num];
			T val2 = arr2[num];
			if (val != null || val2 != null)
			{
				if ((arr1[num] == null) | (arr2[num] == null))
				{
					return false;
				}
				if (!val.Equals(val2))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool ListEquals<T>(List<T> arr1, List<T> arr2)
	{
		if (arr1 == null && arr2 == null)
		{
			return true;
		}
		if ((arr1 == null) | (arr2 == null))
		{
			return false;
		}
		if (arr1.Count != arr2.Count)
		{
			return false;
		}
		for (int num = 0; num < arr1.Count; num++)
		{
			T val = arr1[num];
			T val2 = arr2[num];
			if (val != null || val2 != null)
			{
				if ((arr1[num] == null) | (arr2[num] == null))
				{
					return false;
				}
				if (!val.Equals(val2))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static IEnumerable<IEnumerable<T>> Split<T>(this T[] array, int size)
	{
		for (int num = 0; (float)num < (float)array.Length / (float)size; num++)
		{
			yield return array.Skip(num * size).Take(size);
		}
	}

	public static IEnumerable<T[]> SplitToArray<T>(this T[] array, int size)
	{
		for (int num = 0; (float)num < (float)array.Length / (float)size; num++)
		{
			yield return array.Skip(num * size).Take(size).ToArray();
		}
	}
}
