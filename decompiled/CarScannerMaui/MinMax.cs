using System;

namespace CarScannerMaui;

public static class MinMax
{
	public static double GetMax(double ActualMaximum)
	{
		return Math.Ceiling(ActualMaximum);
	}
}
