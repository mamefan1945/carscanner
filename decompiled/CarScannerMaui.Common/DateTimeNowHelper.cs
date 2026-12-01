using System;
using System.Linq;
using CarScannerMaui.PlatformAdapters;

namespace CarScannerMaui.Common;

public static class DateTimeNowHelper
{
	public static DateTime NowSafe
	{
		get
		{
			try
			{
				return DateTime.Now;
			}
			catch (Exception)
			{
				return PlatformHelper.CommonService.PlatformNowDateTime;
			}
		}
	}

	public static DateTime SafeConvertTimeToUtc(DateTime sourceTime, TimeZoneInfo sourceTimeZone)
	{
		if (sourceTimeZone == null)
		{
			throw new ArgumentNullException("sourceTimeZone");
		}
		DateTime dateTime = DateTime.SpecifyKind(sourceTime, DateTimeKind.Unspecified);
		if (sourceTimeZone.IsInvalidTime(dateTime))
		{
			DateTime dateTime2 = dateTime;
			for (int i = 0; i < 6; i++)
			{
				if (!sourceTimeZone.IsInvalidTime(dateTime2))
				{
					break;
				}
				dateTime2 = dateTime2.AddMinutes(30.0);
			}
			dateTime = dateTime2;
		}
		if (sourceTimeZone.IsAmbiguousTime(dateTime))
		{
			TimeSpan offset = sourceTimeZone.GetAmbiguousTimeOffsets(dateTime).Max();
			return new DateTimeOffset(dateTime, offset).UtcDateTime;
		}
		TimeSpan utcOffset = sourceTimeZone.GetUtcOffset(dateTime);
		return new DateTimeOffset(dateTime, utcOffset).UtcDateTime;
	}
}
