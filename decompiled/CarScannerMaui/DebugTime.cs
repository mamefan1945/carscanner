using System.Diagnostics;
using System.Globalization;

namespace CarScannerMaui;

public static class DebugTime
{
	private static readonly object Sync = new object();

	private static Stopwatch _totalStopwatch = new Stopwatch();

	private static long _previousElapsedMilliseconds;

	public static void Reset()
	{
		lock (Sync)
		{
			_totalStopwatch.Restart();
			_previousElapsedMilliseconds = 0L;
		}
	}

	public static void WriteLine(string input)
	{
		lock (Sync)
		{
			if (!_totalStopwatch.IsRunning)
			{
				Reset();
			}
			long elapsedMilliseconds = _totalStopwatch.ElapsedMilliseconds;
			long milliseconds = elapsedMilliseconds - _previousElapsedMilliseconds;
			_previousElapsedMilliseconds = elapsedMilliseconds;
			FormatSeconds(elapsedMilliseconds);
			FormatSeconds(milliseconds);
		}
	}

	private static string FormatSeconds(long milliseconds)
	{
		return ((double)milliseconds / 1000.0).ToString("0.000", CultureInfo.InvariantCulture);
	}
}
