using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CarScannerMaui.Common;

public static class LinkedListPool<T>
{
	private static readonly ConcurrentBag<LinkedList<T>> _pool = new ConcurrentBag<LinkedList<T>>();

	private static int NewListCounter = 0;

	private static int RentCounter = 0;

	public static LinkedList<T> Rent()
	{
		RentCounter++;
		if (_pool.TryTake(out LinkedList<T> result))
		{
			result.Clear();
			return result;
		}
		NewListCounter++;
		return new LinkedList<T>();
	}

	public static void Return(LinkedList<T> list)
	{
		if (list != null)
		{
			list.Clear();
			_pool.Add(list);
		}
	}

	public static void Clear()
	{
		LinkedList<T> result;
		while (_pool.TryTake(out result))
		{
		}
	}
}
