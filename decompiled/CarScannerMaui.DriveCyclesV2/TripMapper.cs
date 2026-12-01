using System;

namespace CarScannerMaui.DriveCyclesV2;

public static class TripMapper
{
	public static TripRow ToRow(DriveCycleV2 d, long? id = null)
	{
		return new TripRow
		{
			Id = id.GetValueOrDefault(),
			CarId = d.CarId,
			StartedUtcMs = d.DateTimeStartedUtc,
			FinishedUtcMs = d.DateTimeFinishedUtc,
			DistanceTotalMm = d.DistanceTotal_mm,
			DistanceIceMm = d.DistanceICE_mm,
			DistanceEvMm = d.DistanceEV_mm,
			DistanceCombinedMm = d.DistanceCombined_mm,
			DistanceUnknownMm = d.DistanceUnknown_mm,
			EnergyRecupMWh = d.EnergyRecuperated_mWh,
			EnergyUsedMWh = d.EnergyUsed_mWh,
			FuelUsedUl = d.FuelUsed_ul,
			FuelPricePerL_Real = decimal.ToDouble(d.FuelPricePerL),
			EnergyPricePerKWh_Real = decimal.ToDouble(d.EnergyPricePerKWh),
			DrivingTicks = d.DrivingTimeTicks,
			StandingTicks = d.TimeStandingTicks,
			TotalTicks = d.TotalTimeTicks
		};
	}

	public static TripDto ToDto(TripRow r)
	{
		DriveCycleV2 data = new DriveCycleV2
		{
			CarId = r.CarId,
			DateTimeStartedUtc = r.StartedUtcMs,
			DateTimeFinishedUtc = r.FinishedUtcMs,
			DistanceTotal_mm = r.DistanceTotalMm,
			DistanceICE_mm = r.DistanceIceMm,
			DistanceEV_mm = r.DistanceEvMm,
			DistanceCombined_mm = r.DistanceCombinedMm,
			DistanceUnknown_mm = r.DistanceUnknownMm,
			EnergyRecuperated_mWh = r.EnergyRecupMWh,
			EnergyUsed_mWh = r.EnergyUsedMWh,
			FuelUsed_ul = r.FuelUsedUl,
			FuelPricePerL = Convert.ToDecimal(r.FuelPricePerL_Real),
			EnergyPricePerKWh = Convert.ToDecimal(r.EnergyPricePerKWh_Real),
			DrivingTimeTicks = r.DrivingTicks,
			TimeStandingTicks = r.StandingTicks,
			TotalTimeTicks = r.TotalTicks,
			Id = r.Id
		};
		return new TripDto
		{
			Id = r.Id,
			Data = data
		};
	}
}
