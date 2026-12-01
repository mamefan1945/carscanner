using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Settings;
using SQLite;

namespace CarScannerMaui.DriveCyclesV2;

public sealed class DriveCycleRepository : IDriveCycleRepository
{
	private sealed class DuplicateKeyRow
	{
		[Column("CarId")]
		public long CarId { get; set; }

		[Column("StartedUtcMs")]
		public long StartedUtcMs { get; set; }

		[Column("Cnt")]
		public int Cnt { get; set; }
	}

	public sealed class AggregateRow
	{
		[Column("SumDistanceTotalMm")]
		public long SumDistanceTotalMm { get; set; }

		[Column("SumDrivingTicks")]
		public long SumDrivingTicks { get; set; }

		[Column("SumStandingTicks")]
		public long SumStandingTicks { get; set; }

		[Column("SumTotalTicks")]
		public long SumTotalTicks { get; set; }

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
	}

	private static Lazy<DriveCycleRepository> _lazy = new Lazy<DriveCycleRepository>(() => new DriveCycleRepository());

	public static DriveCycleRepository Instance => _lazy.Value;

	private SQLiteAsyncConnection Conn => DriveCycleDatabase.Instance.Connection;

	public static void Reset()
	{
		_lazy = new Lazy<DriveCycleRepository>(() => new DriveCycleRepository());
	}

	public async Task<long> AddTripAsync(DriveCycleV2 trip)
	{
		try
		{
			ValidateTrip(trip);
		}
		catch (Exception ex)
		{
			App.OBDReader?.DebugWriteSync($"\r\n[ValidateTripError. Error={ex.Message} Trip={trip.ToString()}]\r\n");
			return trip.Id;
		}
		try
		{
			TripRow row = TripMapper.ToRow(trip);
			await Conn.InsertAsync(row).ConfigureAwait(continueOnCapturedContext: false);
			return row.Id;
		}
		catch (SQLiteException ex2) when (IsDiskFull(ex2))
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddTripAsyncError.DiskFull Error={ex2.Message} Trip={trip}]\r\n");
			return trip.Id;
		}
		catch (SQLiteException ex3) when (IsDbCorrupted(ex3))
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddTripAsyncError.DB_CORRUPTED Error={ex3.Message} Trip={trip}]\r\n");
			await DriveCycleDatabase.Instance.RecreateAsync().ConfigureAwait(continueOnCapturedContext: false);
			return trip.Id;
		}
		catch (Exception ex4)
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddTripAsyncError.DB_OTHER_ERROR Error={ex4.Message} Trip={trip}]\r\n");
			return trip.Id;
		}
	}

	public async Task UpdateTripAsync(long id, DriveCycleV2 trip)
	{
		if (id <= 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
		try
		{
			ValidateTrip(trip);
		}
		catch (Exception ex)
		{
			App.OBDReader?.DebugWriteSync($"\r\n[ValidateTripError. Error={ex.Message} Trip={trip.ToString()}]\r\n");
			return;
		}
		try
		{
			TripRow tripRow = TripMapper.ToRow(trip, id);
			await Conn.UpdateAsync(tripRow).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (SQLiteException ex2) when (IsDiskFull(ex2))
		{
			App.OBDReader?.DebugWriteSync($"\r\n[UpdateTripAsyncError. Error={ex2.Message} Trip={trip.ToString()}]\r\n");
		}
		catch (SQLiteException ex3) when (IsDbCorrupted(ex3))
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddTripAsyncError.DB_CORRUPTED Error={ex3.Message} Trip={trip}]\r\n");
			await DriveCycleDatabase.Instance.RecreateAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex4)
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddTripAsyncError.DB_OTHER_ERROR Error={ex4.Message} Trip={trip}]\r\n");
		}
	}

	private static bool IsDiskFull(SQLiteException ex)
	{
		if (ex.Result != SQLite3.Result.Full)
		{
			string message = ex.Message;
			if (message == null)
			{
				return false;
			}
			return message.IndexOf("database or disk is full", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	private static bool IsDbCorrupted(SQLiteException ex)
	{
		if (ex.Result != SQLite3.Result.NonDBFile)
		{
			string message = ex.Message;
			if (message == null)
			{
				return false;
			}
			return message.IndexOf("file is not a database", StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return true;
	}

	public Task DeleteTripAsync(long id)
	{
		if (id <= 0)
		{
			throw new ArgumentOutOfRangeException("id");
		}
		return Conn.DeleteAsync<TripRow>(id);
	}

	public async Task<TripDto?> GetTripByIdAsync(long id)
	{
		TripRow tripRow = await Conn.FindAsync<TripRow>(id).ConfigureAwait(continueOnCapturedContext: false);
		return (tripRow == null) ? null : TripMapper.ToDto(tripRow);
	}

	public async Task<IReadOnlyList<TripDto>> GetTripsAsync(TripFilter filter, TripSort sort, PagingOptions paging)
	{
		var (text, list) = BuildSelectSql(filter, sort, paging);
		return (await Conn.QueryAsync<TripRow>(text, list.ToArray()).ConfigureAwait(continueOnCapturedContext: false)).Select(TripMapper.ToDto).ToList();
	}

	public async Task<int> CountTripsAsync(TripFilter filter)
	{
		(string whereClause, List<object> args) tuple = BuildWhereClause(filter);
		string item = tuple.whereClause;
		List<object> item2 = tuple.args;
		string text = "SELECT COUNT(1) FROM trips " + item + ";";
		return await Conn.ExecuteScalarAsync<int>(text, item2.ToArray()).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<int> DeleteAllTripsAsync(CancellationToken ct = default(CancellationToken))
	{
		_ = 1;
		try
		{
			await Conn.ExecuteAsync("PRAGMA foreign_keys = ON;").ConfigureAwait(continueOnCapturedContext: false);
			return await Conn.ExecuteAsync("DELETE FROM trips").ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public async Task<int> DeleteTripsForCarAsync(long carId, CancellationToken ct = default(CancellationToken))
	{
		_ = 1;
		try
		{
			await Conn.ExecuteAsync("PRAGMA foreign_keys = ON;").ConfigureAwait(continueOnCapturedContext: false);
			return await Conn.ExecuteAsync("DELETE FROM trips WHERE car_id = ?", carId).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public Task<int> DeleteCurrentCarTripsAsync(CancellationToken ct = default(CancellationToken))
	{
		return DeleteTripsForCarAsync(SharedSettings.Current.CurrentCarId, ct);
	}

	public async Task<TripAggregates> GetAggregatesAsync(TripFilter filter)
	{
		(string whereClause, List<object> args) tuple = BuildWhereClause(filter);
		string item = tuple.whereClause;
		List<object> item2 = tuple.args;
		string text = "\r\nSELECT\r\n  IFNULL(SUM(distance_total_mm), 0)   AS SumDistanceTotalMm,\r\n  IFNULL(SUM(driving_ticks), 0)       AS SumDrivingTicks,\r\n  IFNULL(SUM(standing_ticks), 0)      AS SumStandingTicks,\r\n  IFNULL(SUM(total_ticks), 0)         AS SumTotalTicks,\r\n\r\n  IFNULL(SUM(energy_used_mwh), 0)     AS SumEnergyUsedMWh,\r\n  IFNULL(SUM(energy_recup_mwh), 0)    AS SumEnergyRecupMWh,\r\n  IFNULL(SUM(fuel_used_ul), 0)        AS SumFuelUsedUl,\r\n\r\n  IFNULL(SUM((fuel_used_ul / 1000000.0) * fuel_price_per_l_real), 0.0)   AS SumFuelCost,\r\n  IFNULL(SUM((energy_used_mwh / 1000.0) * energy_price_per_kwh_real), 0.0) AS SumEnergyCost\r\nFROM trips\r\n" + item + ";";
		AggregateRow aggregateRow = (await Conn.QueryAsync<AggregateRow>(text, item2.ToArray()).ConfigureAwait(continueOnCapturedContext: false)).FirstOrDefault() ?? new AggregateRow();
		double num = (double)aggregateRow.SumDistanceTotalMm / 1000000.0;
		double num2 = (double)aggregateRow.SumEnergyUsedMWh / 1000.0;
		double num3 = (double)aggregateRow.SumFuelUsedUl / 1000000.0;
		double num4 = (double)aggregateRow.SumDrivingTicks / 36000000000.0;
		return new TripAggregates
		{
			SumDistanceTotalMm = aggregateRow.SumDistanceTotalMm,
			SumDrivingTicks = aggregateRow.SumDrivingTicks,
			SumStandingTicks = aggregateRow.SumStandingTicks,
			SumTotalTicks = aggregateRow.SumTotalTicks,
			SumEnergyUsedMWh = aggregateRow.SumEnergyUsedMWh,
			SumEnergyRecupMWh = aggregateRow.SumEnergyRecupMWh,
			SumFuelUsedUl = aggregateRow.SumFuelUsedUl,
			SumFuelCost = aggregateRow.SumFuelCost,
			SumEnergyCost = aggregateRow.SumEnergyCost,
			KWhPer100Km = ((num > 0.0) ? (num2 / num * 100.0) : 0.0),
			LPer100Km = ((num > 0.0) ? (num3 / num * 100.0) : 0.0),
			AvgDrivingSpeedKmh = ((num4 > 0.0) ? (num / num4) : 0.0)
		};
	}

	private static void ValidateTrip(DriveCycleV2 d)
	{
		if (d.DateTimeFinishedUtc < d.DateTimeStartedUtc)
		{
			throw new ArgumentException("FinishedUtc must be >= StartedUtc.");
		}
		if (d.DistanceICE_mm + d.DistanceEV_mm + d.DistanceCombined_mm + d.DistanceUnknown_mm != d.DistanceTotal_mm)
		{
			throw new ArgumentException("Sum of distance parts must equal DistanceTotal_mm.");
		}
		if (d.DrivingTimeTicks + d.TimeStandingTicks != d.TotalTimeTicks)
		{
			throw new ArgumentException("Driving + Standing must equal TotalTimeTicks.");
		}
	}

	private static (string whereClause, List<object> args) BuildWhereClause(TripFilter filter)
	{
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
		list2.Add("finished_utc_ms >= started_utc_ms");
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
		return (whereClause: (list2.Count > 0) ? ("WHERE " + string.Join(" AND ", list2)) : string.Empty, args: list);
	}

	private static (string sql, List<object> args) BuildSelectSql(TripFilter filter, TripSort sort, PagingOptions paging)
	{
		(string whereClause, List<object> args) tuple = BuildWhereClause(filter);
		string item = tuple.whereClause;
		List<object> item2 = tuple.args;
		string value = sort switch
		{
			TripSort.StartedAsc => "ORDER BY started_utc_ms ASC", 
			TripSort.FinishedDesc => "ORDER BY finished_utc_ms DESC", 
			TripSort.FinishedAsc => "ORDER BY finished_utc_ms ASC", 
			_ => "ORDER BY started_utc_ms DESC", 
		};
		int value2 = Math.Max(1, paging.Limit);
		int value3 = Math.Max(0, paging.Offset);
		return (sql: $"\r\nSELECT\r\n  id, car_id, started_utc_ms, finished_utc_ms,\r\n  distance_total_mm, distance_ice_mm, distance_ev_mm, distance_combined_mm, distance_unknown_mm,\r\n  energy_recup_mwh, energy_used_mwh, fuel_used_ul,\r\n  fuel_price_per_l_real, energy_price_per_kwh_real,\r\n  driving_ticks, standing_ticks, total_ticks\r\nFROM trips\r\n{item}\r\n{value}\r\nLIMIT {value2} OFFSET {value3};", args: item2);
	}

	public async Task<int> RemoveExactDuplicateTripsAsync(long carId, CancellationToken ct = default(CancellationToken))
	{
		try
		{
			return await Conn.ExecuteAsync("\r\nDELETE FROM trips\r\nWHERE car_id = ?\r\n  AND id NOT IN (\r\n    SELECT MIN(id)\r\n    FROM trips\r\n    WHERE car_id = ?\r\n    GROUP BY\r\n      car_id, started_utc_ms, finished_utc_ms,\r\n      distance_total_mm, distance_ice_mm, distance_ev_mm, distance_combined_mm, distance_unknown_mm,\r\n      energy_recup_mwh, energy_used_mwh, fuel_used_ul,\r\n      fuel_price_per_l_real, energy_price_per_kwh_real,\r\n      driving_ticks, standing_ticks, total_ticks\r\n  );", carId, carId).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public async Task<int> RemoveExactDuplicateTripsForAllCarsAsync(CancellationToken ct = default(CancellationToken))
	{
		try
		{
			return await Conn.ExecuteAsync("\r\nDELETE FROM trips\r\nWHERE id IN (\r\n    SELECT t1.id\r\n    FROM trips t1\r\n    JOIN trips t2\r\n      ON t1.car_id = t2.car_id\r\n     AND t1.started_utc_ms = t2.started_utc_ms\r\n     AND t1.finished_utc_ms = t2.finished_utc_ms\r\n     AND t1.distance_total_mm = t2.distance_total_mm\r\n     AND t1.distance_ice_mm = t2.distance_ice_mm\r\n     AND t1.distance_ev_mm = t2.distance_ev_mm\r\n     AND t1.distance_combined_mm = t2.distance_combined_mm\r\n     AND t1.distance_unknown_mm = t2.distance_unknown_mm\r\n     AND t1.energy_recup_mwh = t2.energy_recup_mwh\r\n     AND t1.energy_used_mwh = t2.energy_used_mwh\r\n     AND t1.fuel_used_ul = t2.fuel_used_ul\r\n     AND t1.fuel_price_per_l_real = t2.fuel_price_per_l_real\r\n     AND t1.energy_price_per_kwh_real = t2.energy_price_per_kwh_real\r\n     AND t1.driving_ticks = t2.driving_ticks\r\n     AND t1.standing_ticks = t2.standing_ticks\r\n     AND t1.total_ticks = t2.total_ticks\r\n     AND t1.id > t2.id\r\n);\r\n").ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public async Task<int> DeleteEmptyTripsAsync(long carId, CancellationToken ct = default(CancellationToken))
	{
		try
		{
			return await Conn.ExecuteAsync("\r\nDELETE FROM trips\r\nWHERE car_id = ?\r\n  AND distance_total_mm = 0\r\n  AND distance_ice_mm = 0\r\n  AND distance_ev_mm = 0\r\n  AND distance_combined_mm = 0\r\n  AND distance_unknown_mm = 0\r\n  AND energy_recup_mwh = 0\r\n  AND energy_used_mwh = 0\r\n  AND fuel_used_ul = 0\r\n  AND fuel_price_per_l_real = 0\r\n  AND energy_price_per_kwh_real = 0;\r\n", carId).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public async Task<int> DeleteEmptyTripsAsync(CancellationToken ct = default(CancellationToken))
	{
		try
		{
			return await Conn.ExecuteAsync("\r\nDELETE FROM trips\r\nWHERE distance_total_mm = 0\r\n  AND distance_ice_mm = 0\r\n  AND distance_ev_mm = 0\r\n  AND distance_combined_mm = 0\r\n  AND distance_unknown_mm = 0\r\n  AND energy_recup_mwh = 0\r\n  AND energy_used_mwh = 0\r\n  AND fuel_used_ul = 0\r\n  AND fuel_price_per_l_real = 0\r\n  AND energy_price_per_kwh_real = 0;\r\n").ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception)
		{
			return 0;
		}
	}

	public async Task FixDatabase()
	{
		await DeleteEmptyTripsAsync();
		await RemoveExactDuplicateTripsForAllCarsAsync();
	}

	public async Task<IReadOnlyList<TripRow>> GetTripsWithSameCarAndStartAsync(long carId, long startedUtcMs)
	{
		return await Conn.QueryAsync<TripRow>("\r\nSELECT *\r\nFROM trips\r\nWHERE car_id = ?\r\n  AND started_utc_ms = ?\r\nORDER BY id;", new object[2] { carId, startedUtcMs }).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<IReadOnlyList<(long carId, long startedUtcMs, int count)>> FindDuplicateStartsAsync()
	{
		return (await Conn.QueryAsync<DuplicateKeyRow>("\r\nSELECT\r\n  car_id AS CarId,\r\n  started_utc_ms AS StartedUtcMs,\r\n  COUNT(*) AS Cnt\r\nFROM trips\r\nGROUP BY car_id, started_utc_ms\r\nHAVING COUNT(*) > 1\r\nORDER BY Cnt DESC, car_id, started_utc_ms;", Array.Empty<object>()).ConfigureAwait(continueOnCapturedContext: false)).Select((DuplicateKeyRow duplicateKeyRow) => (CarId: duplicateKeyRow.CarId, StartedUtcMs: duplicateKeyRow.StartedUtcMs, Cnt: duplicateKeyRow.Cnt)).ToList();
	}

	public async Task<long> AddOrUpdateTripIfFinishedLaterAsync(DriveCycleV2 trip)
	{
		try
		{
			ValidateTrip(trip);
		}
		catch (Exception ex)
		{
			App.OBDReader?.DebugWriteSync($"\r\n[ValidateTripError. Error={ex.Message} Trip={trip}]\r\n");
			return trip.Id;
		}
		try
		{
			TripRow row = TripMapper.ToRow(trip);
			long resultId = 0L;
			await Conn.RunInTransactionAsync((SQLiteConnection conn) =>
			{
				TripRow tripRow = conn.FindWithQuery<TripRow>("SELECT *\r\n                  FROM trips\r\n                  WHERE car_id = ? AND started_utc_ms = ?\r\n                  ORDER BY id\r\n                  LIMIT 1;", new object[2] { row.CarId, row.StartedUtcMs });
				if (tripRow == null)
				{
					conn.Insert(row);
					resultId = row.Id;
				}
				else if (row.FinishedUtcMs > tripRow.FinishedUtcMs)
				{
					row.Id = tripRow.Id;
					conn.Update(row);
					resultId = tripRow.Id;
				}
				else
				{
					resultId = tripRow.Id;
				}
			}).ConfigureAwait(continueOnCapturedContext: false);
			return resultId;
		}
		catch (SQLiteException ex2) when (IsDiskFull(ex2))
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddOrUpdateTripIfFinishedLaterAsync.DiskFull Error={ex2.Message} Trip={trip}]\r\n");
			return trip.Id;
		}
		catch (SQLiteException ex3) when (IsDbCorrupted(ex3))
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddOrUpdateTripIfFinishedLaterAsync.DB_CORRUPTED Error={ex3.Message} Trip={trip}]\r\n");
			await DriveCycleDatabase.Instance.RecreateAsync().ConfigureAwait(continueOnCapturedContext: false);
			return trip.Id;
		}
		catch (Exception ex4)
		{
			App.OBDReader?.DebugWriteSync($"\r\n[AddOrUpdateTripIfFinishedLaterAsync.DB_OTHER_ERROR Error={ex4.Message} Trip={trip}]\r\n");
			return trip.Id;
		}
	}
}
