using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Common;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs;

internal class DoubleValueTimeLimitedList
{
	public readonly TimeSpan TimeLimit;

	private LinkedList<DoubleValueItem> list = new LinkedList<DoubleValueItem>();

	private object lockObj = new object();

	public DoubleValueTimeLimitedList(TimeSpan timeLimit)
	{
		TimeLimit = timeLimit;
	}

	public void AddLast(DoubleValueItem item)
	{
		lock (lockObj)
		{
			list.AddLast(item);
			UpdateForTimeLimit();
		}
	}

	public DoubleValueItem[] GetItems()
	{
		return list.ToArray();
	}

	private void UpdateForTimeLimit()
	{
		TimeSpan timeSpan = App.OBDReader.stopwatch.Elapsed - TimeLimit;
		lock (lockObj)
		{
			while (list.Count > 0 && Enumerable.First(list).TimeAdded < timeSpan)
			{
				list.RemoveFirst();
			}
		}
	}

	public double GetAverage()
	{
		double num = 0.0;
		lock (lockObj)
		{
			foreach (DoubleValueItem item in list)
			{
				num += item.Value;
			}
		}
		return num / (double)list.Count;
	}

	public double GetMinimum()
	{
		if (list.Count == 0)
		{
			return double.NaN;
		}
		double num = double.NaN;
		lock (lockObj)
		{
			num = list.First.Value.Value;
			foreach (DoubleValueItem item in list)
			{
				if (item.Value < num)
				{
					num = item.Value;
				}
			}
			return num;
		}
	}

	public double GetMaximum()
	{
		if (list.Count == 0)
		{
			return double.NaN;
		}
		double num = double.NaN;
		lock (lockObj)
		{
			num = list.First.Value.Value;
			foreach (DoubleValueItem item in list)
			{
				if (item.Value > num)
				{
					num = item.Value;
				}
			}
			return num;
		}
	}
}
