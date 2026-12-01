using System;

namespace CarScannerMaui;

public static class DoubleExtensions
{
	private const double _3 = 0.001;

	private const double _4 = 0.0001;

	private const double _5 = 1E-05;

	private const double _6 = 1E-06;

	private const double _7 = 1E-07;

	public static bool Equals3DigitPrecision(this double left, double right)
	{
		return Math.Abs(left - right) < 0.001;
	}

	public static bool Equals4DigitPrecision(this double left, double right)
	{
		return Math.Abs(left - right) < 0.0001;
	}
}
