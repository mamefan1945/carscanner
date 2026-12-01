using System;
using System.Collections.Generic;

namespace CarScannerMaui.DriveCyclesV2;

public sealed class TripPageResult
{
	public IReadOnlyList<TripDto> Items { get; init; } = Array.Empty<TripDto>();

	public int TotalCount { get; init; }

	public TripAggregates Totals { get; init; } = new TripAggregates();
}
