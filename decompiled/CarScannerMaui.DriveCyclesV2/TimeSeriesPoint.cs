namespace CarScannerMaui.DriveCyclesV2;

public sealed class TimeSeriesPoint
{
	public string BucketKey { get; init; } = string.Empty;

	public long SumDistanceTotalMm { get; init; }

	public long SumEnergyUsedMWh { get; init; }

	public long SumEnergyRecupMWh { get; init; }

	public long SumFuelUsedUl { get; init; }

	public double SumFuelCost { get; init; }

	public double SumEnergyCost { get; init; }

	public long SumDrivingTicks { get; init; }

	public double KWhPer100Km { get; init; }

	public double LPer100Km { get; init; }

	public double AvgDrivingSpeedKmh { get; init; }
}
