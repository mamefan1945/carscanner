using System;

namespace CarScannerMaui.GPS;

public sealed record GpsLocation
{
	public DateTimeOffset TimestampUtc { get; init; }

	public double Latitude { get; init; }

	public double Longitude { get; init; }

	public double? AltitudeMeters { get; init; }

	public double? SpeedMetersPerSecond { get; init; }

	public double? SpeedKmH
	{
		get
		{
			double? speedMetersPerSecond = SpeedMetersPerSecond;
			if (speedMetersPerSecond.HasValue)
			{
				double valueOrDefault = speedMetersPerSecond.GetValueOrDefault();
				return valueOrDefault * 3.6;
			}
			return null;
		}
	}

	public double? CourseDegrees { get; init; }

	public double? HorizontalAccuracyMeters { get; init; }

	public double? VerticalAccuracyMeters { get; init; }

	public double? SpeedAccuracyMetersPerSecond { get; init; }

	public SpeedSourceKind SpeedSource { get; init; }
}
