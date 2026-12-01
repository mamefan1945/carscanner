using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CarScannerMaui.Common;

public static class ListPool<T>
{
	private static readonly ConcurrentBag<List<T>> _pool = new ConcurrentBag<List<T>>();

	private static int _newListCounter = 0;

	private static int _rentCounter = 0;

	public static int NewListCounter => _newListCounter;

	public static int RentCounter => _rentCounter;

	public static List<T> Rent(int capacity = 0)
	{
		if (_pool.TryTake(out List<T> result))
		{
			if (capacity > 0 && result.Capacity < capacity)
			{
				result.Capacity = capacity;
			}
			result.Clear();
			return result;
		}
		if (capacity > 0)
		{
			return new List<T>(capacity);
		}
		return new List<T>();
	}

	public static void Return(List<T> list)
	{
		if (list != null)
		{
			list.Clear();
			_pool.Add(list);
		}
	}

	public static void Clear()
	{
		List<T> result;
		while (_pool.TryTake(out result))
		{
		}
	}
}
