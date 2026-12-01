using SQLite;

namespace CarScannerMaui.DriveCyclesV2;

[Table("trips")]
public sealed class TripRow
{
	[PrimaryKey]
	[AutoIncrement]
	[Column("id")]
	public long Id { get; set; }

	[Indexed("ix_trips_car_start", 0)]
	[Column("car_id")]
	public long CarId { get; set; }

	[Indexed("ix_trips_car_start", 1)]
	[Indexed("ix_trips_started", 2)]
	[Column("started_utc_ms")]
	public long StartedUtcMs { get; set; }

	[Column("finished_utc_ms")]
	public long FinishedUtcMs { get; set; }

	[Column("distance_total_mm")]
	public long DistanceTotalMm { get; set; }

	[Column("distance_ice_mm")]
	public long DistanceIceMm { get; set; }

	[Column("distance_ev_mm")]
	public long DistanceEvMm { get; set; }

	[Column("distance_combined_mm")]
	public long DistanceCombinedMm { get; set; }

	[Column("distance_unknown_mm")]
	public long DistanceUnknownMm { get; set; }

	[Column("energy_recup_mwh")]
	public long EnergyRecupMWh { get; set; }

	[Column("energy_used_mwh")]
	public long EnergyUsedMWh { get; set; }

	[Column("fuel_used_ul")]
	public long FuelUsedUl { get; set; }

	[Column("fuel_price_per_l_real")]
	public double FuelPricePerL_Real { get; set; }

	[Column("energy_price_per_kwh_real")]
	public double EnergyPricePerKWh_Real { get; set; }

	[Column("driving_ticks")]
	public long DrivingTicks { get; set; }

	[Column("standing_ticks")]
	public long StandingTicks { get; set; }

	[Column("total_ticks")]
	public long TotalTicks { get; set; }
}
