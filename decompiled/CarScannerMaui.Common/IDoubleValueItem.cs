using System;

namespace CarScannerMaui.Common;

public interface IDoubleValueItem
{
	double Value { get; }

	TimeSpan TimeAdded { get; }

	double SecondsAdded { get; }
}
