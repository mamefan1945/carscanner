using System;
using System.Threading.Tasks;

namespace CarScannerMaui.Common;

public static class OnlineTime
{
	private static DateTime? _LastUtcTime;

	public static DateTime LastUtcTime
	{
		get
		{
			if (!_LastUtcTime.HasValue)
			{
				return DateTimeNowHelper.NowSafe;
			}
			return _LastUtcTime.Value;
		}
	}

	public static async Task<DateTime> GetCurrentTimeUTC()
	{
		Func<string, string, bool> verifyData = (string uri, string verifyResult) => long.TryParse(verifyResult, out var _) ? true : false;
		string text = await HttpDownloader.Get(new string[2] { "https://currentmillis.com/time/seconds-since-unix-epoch.php", "https://www.carscanner.info/time.php" }, 10, verifyData);
		if (text == null || text == "")
		{
			return DateTimeNowHelper.NowSafe.ToUniversalTime();
		}
		if (long.TryParse(text, out var result))
		{
			DateTime utcDateTime = DateTimeOffset.FromUnixTimeSeconds(result).UtcDateTime;
			_LastUtcTime = utcDateTime;
			return utcDateTime;
		}
		return DateTimeNowHelper.NowSafe.ToUniversalTime();
	}
}
