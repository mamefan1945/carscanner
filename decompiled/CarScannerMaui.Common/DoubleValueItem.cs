using System;
using System.Globalization;

namespace CarScannerMaui.Common;

public readonly record struct DoubleValueItem(double Value, TimeSpan TimeAdded, double SecondsAdded) : IDoubleValueItem
{
	public DoubleValueItem(double value, TimeSpan timeAdded)
		: this(value, timeAdded, timeAdded.TotalSeconds)
	{
	}

	public override string ToString()
	{
		return Value.ToString(CultureInfo.InvariantCulture) + " (" + TimeAdded.ToString("c", CultureInfo.InvariantCulture) + ")";
	}
}
