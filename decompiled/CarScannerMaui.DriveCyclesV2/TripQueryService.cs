using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace CarScannerMaui.DriveCyclesV2;

public sealed class TripQueryService
{
	private sealed class _BucketRow
	{
		[Column("Bucket")]
		public string? Bucket { get; set; }

		[Column("SumDistanceTotalMm")]
		public long SumDistanceTotalMm { get; set; }

		[Column("SumEnergyUsedMWh")]
		public long SumEnergyUsedMWh { get; set; }

		[Column("SumEnergyRecupMWh")]
		public long SumEnergyRecupMWh { get; set; }

		[Column("SumFuelUsedUl")]
		public long SumFuelUsedUl { get; set; }

		[Column("SumFuelCost")]
		public double SumFuelCost { get; set; }

		[Column("SumEnergyCost")]
		public double SumEnergyCost { get; set; }

		[Column("SumDrivingTicks")]
		public long SumDrivingTicks { get; set; }
	}

	private sealed class _CatsRow
	{
		[Column("Ice")]
		public long Ice { get; set; }

		[Column("Ev")]
		public long Ev { get; set; }

		[Column("Comb")]
		public long Comb { get; set; }

		[Column("Unk")]
		public long Unk { get; set; }
	}

	private readonly IDriveCycleRepository _repo;

	private SQLiteAsyncConnection Conn => DriveCycleDatabase.Instance.Connection;

	public TripQueryService(IDriveCycleRepository repo)
	{
		_repo = repo;
	}

	public async Task<TripPageResult> GetTripPageAsync(TripFilter filter, TripSort sort, PagingOptions paging)
	{
		Task<IReadOnlyList<TripDto>> itemsTask = _repo.GetTripsAsync(filter, sort, paging);
		Task<int> countTask = _repo.CountTripsAsync(filter);
		Task<TripAggregates> aggrTask = _repo.GetAggregatesAsync(filter);
		InlineArray3<Task> buffer = default;
		buffer[0] = itemsTask;
		buffer[1] = countTask;
		buffer[2] = aggrTask;
		await Task.WhenAll(buffer).ConfigureAwait(continueOnCapturedContext: false);
		return new TripPageResult
		{
			Items = itemsTask.Result,
			TotalCount = countTask.Result,
			Totals = aggrTask.Result
		};
	}

	public Task<TripAggregates> GetSummaryAsync(TripFilter filter)
	{
		return _repo.GetAggregatesAsync(filter);
	}

	public async Task<IReadOnlyList<TimeSeriesPoint>> GetTimeSeriesAsync(TripFilter filter, TimeBucket bucket, int tzOffsetMinutes = 0)
	{
		(string whereClause, List<object> args) tuple = BuildWhereClause(filter);
		string item = tuple.whereClause;
		List<object> item2 = tuple.args;
		string text = ((tzOffsetMinutes == 0) ? string.Empty : $"{((tzOffsetMinutes >= 0) ? "+" : "-")}{Math.Abs(tzOffsetMinutes)} minutes");
		string value = bucket switch
		{
			TimeBucket.Day => "strftime('%Y-%m-%d', started_utc_ms/1000, 'unixepoch'" + ((text != string.Empty) ? (", '" + text + "'") : "") + ")", 
			TimeBucket.Week => $"strftime('%Y', started_utc_ms/1000, 'unixepoch'{((text != string.Empty) ? (", '" + text + "'") : "")}) || '-W' || printf('%02d', CAST(strftime('%W', started_utc_ms/1000, 'unixepoch'{((text != string.Empty) ? (", '" + text + "'") : "")}) AS INTEGER))", 
			_ => "strftime('%Y-%m', started_utc_ms/1000, 'unixepoch'" + ((text != string.Empty) ? (", '" + text + "'") : "") + ")", 
		};
		string text2 = $"\r\nSELECT\r\n  {value} AS Bucket,\r\n  IFNULL(SUM(distance_total_mm), 0)        AS SumDistanceTotalMm,\r\n  IFNULL(SUM(energy_used_mwh), 0)          AS SumEnergyUsedMWh,\r\n  IFNULL(SUM(energy_recup_mwh), 0)         AS SumEnergyRecupMWh,\r\n  IFNULL(SUM(fuel_used_ul), 0)             AS SumFuelUsedUl,\r\n  IFNULL(SUM((fuel_used_ul / 1000000.0) * fuel_price_per_l_real), 0.0)    AS SumFuelCost,\r\n  IFNULL(SUM((energy_used_mwh / 1000.0) * energy_price_per_kwh_real), 0.0) AS SumEnergyCost,\r\n  IFNULL(SUM(driving_ticks), 0)            AS SumDrivingTicks\r\nFROM trips\r\n{item}\r\nGROUP BY Bucket\r\nORDER BY Bucket;";
		List<_BucketRow> list = await Conn.QueryAsync<_BucketRow>(text2, item2.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		List<TimeSeriesPoint> list2 = new List<TimeSeriesPoint>(list.Count);
		foreach (_BucketRow item3 in list)
		{
			double num = (double)item3.SumDistanceTotalMm / 1000000.0;
			double num2 = (double)item3.SumEnergyUsedMWh / 1000.0;
			double num3 = (double)item3.SumFuelUsedUl / 1000000.0;
			double num4 = (double)item3.SumDrivingTicks / 36000000000.0;
			list2.Add(new TimeSeriesPoint
			{
				BucketKey = (item3.Bucket ?? string.Empty),
				SumDistanceTotalMm = item3.SumDistanceTotalMm,
				SumEnergyUsedMWh = item3.SumEnergyUsedMWh,
				SumEnergyRecupMWh = item3.SumEnergyRecupMWh,
				SumFuelUsedUl = item3.SumFuelUsedUl,
				SumFuelCost = item3.SumFuelCost,
				SumEnergyCost = item3.SumEnergyCost,
				SumDrivingTicks = item3.SumDrivingTicks,
				KWhPer100Km = ((num > 0.0) ? (num2 / num * 100.0) : 0.0),
				LPer100Km = ((num > 0.0) ? (num3 / num * 100.0) : 0.0),
				AvgDrivingSpeedKmh = ((num4 > 0.0) ? (num / num4) : 0.0)
			});
		}
		return list2;
	}

	public async Task<(long iceMm, long evMm, long combinedMm, long unknownMm, double iceShare, double evShare, double combinedShare, double unknownShare)> GetCategoryBreakdownAsync(TripFilter filter)
	{
		(string whereClause, List<object> args) tuple = BuildWhereClause(filter);
		string item = tuple.whereClause;
		List<object> item2 = tuple.args;
		string text = "\r\nSELECT\r\n  IFNULL(SUM(distance_ice_mm), 0)      AS Ice,\r\n  IFNULL(SUM(distance_ev_mm), 0)       AS Ev,\r\n  IFNULL(SUM(distance_combined_mm), 0) AS Comb,\r\n  IFNULL(SUM(distance_unknown_mm), 0)  AS Unk\r\nFROM trips\r\n" + item + ";";
		_CatsRow catsRow = (await Conn.QueryAsync<_CatsRow>(text, item2.ToArray()).ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault() ?? new _CatsRow();
		double total = catsRow.Ice + catsRow.Ev + catsRow.Comb + catsRow.Unk;
		return (iceMm: catsRow.Ice, evMm: catsRow.Ev, combinedMm: catsRow.Comb, unknownMm: catsRow.Unk, iceShare: s2(catsRow.Ice), evShare: s2(catsRow.Ev), combinedShare: s2(catsRow.Comb), unknownShare: s2(catsRow.Unk));
		double s2(long mm)
		{
			if (!(total > 0.0))
			{
				return 0.0;
			}
			return (double)mm / total;
		}
	}

	private static (string whereClause, List<object> args) BuildWhereClause(TripFilter filter)
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<object> list = new List<object>();
		List<string> list2 = new List<string>();
		IReadOnlyList<long> carIds = filter.CarIds;
		if (carIds != null && carIds.Count > 0)
		{
			string text = string.Join(",", from _ in Enumerable.Range(0, filter.CarIds.Count)
				select "?");
			list2.Add("car_id IN (" + text + ")");
			foreach (long carId in filter.CarIds)
			{
				list.Add(carId);
			}
		}
		if (filter.FromUtcMs.HasValue)
		{
			list2.Add("started_utc_ms >= ?");
			list.Add(filter.FromUtcMs.Value);
		}
		if (filter.ToUtcMs.HasValue)
		{
			list2.Add("finished_utc_ms <= ?");
			list.Add(filter.ToUtcMs.Value);
		}
		list2.Add("started_utc_ms >= ?");
		list.Add(946684800000L);
		list2.Add("finished_utc_ms > 0");
		if (filter.Categories != TripCategoryFlags.Any && filter.Categories != TripCategoryFlags.None)
		{
			List<string> list3 = new List<string>();
			if (filter.Categories.HasFlag(TripCategoryFlags.ICE))
			{
				list3.Add("distance_ice_mm > 0");
			}
			if (filter.Categories.HasFlag(TripCategoryFlags.EV))
			{
				list3.Add("distance_ev_mm > 0");
			}
			if (filter.Categories.HasFlag(TripCategoryFlags.Combined))
			{
				list3.Add("distance_combined_mm > 0");
			}
			if (filter.Categories.HasFlag(TripCategoryFlags.Unknown))
			{
				list3.Add("distance_unknown_mm > 0");
			}
			if (list3.Count > 0)
			{
				list2.Add("(" + string.Join(" OR ", list3) + ")");
			}
		}
		if (filter.MinDistanceTotalMm.HasValue)
		{
			list2.Add("distance_total_mm >= ?");
			list.Add(filter.MinDistanceTotalMm.Value);
		}
		if (filter.MaxDistanceTotalMm.HasValue)
		{
			list2.Add("distance_total_mm <= ?");
			list.Add(filter.MaxDistanceTotalMm.Value);
		}
		if (list2.Count > 0)
		{
			stringBuilder.Append("WHERE ").Append(string.Join(" AND ", list2));
		}
		return (whereClause: stringBuilder.ToString(), args: list);
	}
}
