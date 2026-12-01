using System;
using System.Collections.Generic;
using System.Globalization;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DriveCyclesV2;

public static class DriveStats
{
	private static TripStats _Today;

	private static TripStats _ThisWeek;

	private static TripStats _AllTime;

	private static TripStats _TodayExceptCurrent;

	private static TripStats _ThisWeekExceptCurrent;

	private static TripStats _AllTimeExceptCurrent;

	public static TripStats Today
	{
		get
		{
			if (_Today == null)
			{
				ComputeToday();
			}
			return _Today;
		}
	}

	public static TripStats ThisWeek
	{
		get
		{
			if (_ThisWeek == null)
			{
				ComputeThisWeek();
			}
			return _ThisWeek;
		}
	}

	public static TripStats AllTime
	{
		get
		{
			if (_AllTime == null)
			{
				ComputeAllTime();
			}
			return _AllTime;
		}
	}

	public static TripStats TodayExceptCurrent
	{
		get
		{
			if (_TodayExceptCurrent == null)
			{
				ComputeToday();
			}
			return _TodayExceptCurrent;
		}
	}

	public static TripStats ThisWeekExceptCurrent
	{
		get
		{
			if (_ThisWeekExceptCurrent == null)
			{
				ComputeThisWeek();
			}
			return _ThisWeekExceptCurrent;
		}
	}

	public static TripStats AllTimeExceptCurrent
	{
		get
		{
			if (_AllTimeExceptCurrent == null)
			{
				ComputeAllTime();
			}
			return _AllTimeExceptCurrent;
		}
	}

	public static void Update()
	{
		ComputeToday();
		ComputeThisWeek();
		ComputeAllTime();
	}

	private static void ComputeThisWeek()
	{
		DateTime date = DateTime.Now.Date;
		DayOfWeek firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;
		int num = (7 + (date.DayOfWeek - firstDayOfWeek)) % 7;
		DateTime fromLocal = date.AddDays(-num);
		DateTime toLocal = date;
		ComputeForPeriod(fromLocal, toLocal, out _ThisWeek, out _ThisWeekExceptCurrent);
	}

	private static void ComputeToday()
	{
		ComputeForPeriod(DateTime.Now.Date, DateTime.Now.Date, out _Today, out _TodayExceptCurrent);
	}

	private static void ComputeAllTime()
	{
		ComputeForPeriod(new DateTime(1970, 1, 1), DateTime.Now, out _AllTime, out _AllTimeExceptCurrent);
	}

	public static TripStats ForPeriod(DateTime fromLocal, DateTime toLocal)
	{
		ComputeForPeriod(fromLocal, toLocal, out TripStats fullStats, out TripStats _);
		return fullStats;
	}

	private static void ComputeForPeriod(DateTime fromLocal, DateTime toLocal, out TripStats fullStats, out TripStats exceptCurrentStats)
	{
		DriveCycleV2 driveCycleV = DriveCycleRecorderV2.Instance?.CurrentDriveCycle;
		long num = ((driveCycleV != null && driveCycleV.HasValues) ? driveCycleV.Id : (-1));
		long currentCarId = SharedSettings.Current.CurrentCarId;
		(long fromUtcMs, long toUtcMs) tuple = BuildUtcRangeFromLocal(fromLocal, toLocal);
		long item = tuple.fromUtcMs;
		long item2 = tuple.toUtcMs;
		TripQueryService tripQueryService = new TripQueryService(DriveCycleRepository.Instance);
		TripFilter filter = new TripFilter
		{
			CarIds = new List<long> { currentCarId },
			FromUtcMs = item,
			ToUtcMs = item2
		};
		TripPageResult result = tripQueryService.GetTripPageAsync(filter, TripSort.StartedAsc, new PagingOptions
		{
			Limit = int.MaxValue,
			Offset = 0
		}).GetAwaiter().GetResult();
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		double num9 = 0.0;
		double num10 = 0.0;
		double num11 = 0.0;
		foreach (TripDto item3 in result.Items)
		{
			DriveCycleV2 data = item3.Data;
			num2 += data.DistanceTotal_km;
			num3 += data.FuelUsed_L;
			num4 += data.EnergyUsed_kWh;
			num5 += data.FuelUsed_L * (double)data.FuelPricePerL;
			num6 += data.EnergyUsed_kWh * (double)data.EnergyPricePerKWh;
			if (data.Id == num)
			{
				num7 = data.DistanceTotal_km;
				num8 = data.FuelUsed_L;
				num9 = data.EnergyUsed_kWh;
				num10 = data.FuelUsed_L * (double)data.FuelPricePerL;
				num11 = data.EnergyUsed_kWh * (double)data.EnergyPricePerKWh;
			}
		}
		fullStats = new TripStats(num2, num3, num4, num5, num6);
		exceptCurrentStats = new TripStats(num2 - num7, num3 - num8, num4 - num9, num5 - num10, num6 - num11);
	}

	private static (long fromUtcMs, long toUtcMs) BuildUtcRangeFromLocal(DateTime fromLocal, DateTime toLocal)
	{
		DateTime sourceTime = DateTime.SpecifyKind(fromLocal.Date, DateTimeKind.Unspecified);
		DateTime sourceTime2 = DateTime.SpecifyKind(toLocal.Date.AddDays(1.0).AddMilliseconds(-1.0), DateTimeKind.Unspecified);
		DateTime dateTime = DateTimeNowHelper.SafeConvertTimeToUtc(sourceTime, TimeZoneInfo.Local);
		return new ValueTuple<long, long>(item2: new DateTimeOffset(DateTimeNowHelper.SafeConvertTimeToUtc(sourceTime2, TimeZoneInfo.Local)).ToUnixTimeMilliseconds(), item1: new DateTimeOffset(dateTime).ToUnixTimeMilliseconds());
	}
}
