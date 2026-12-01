using System;

namespace CarScannerMaui.GPS;

public sealed class GpsTrackingStatusChangedEventArgs : EventArgs
{
	public GpsTrackingState State { get; init; }

	public string? Message { get; init; }
}
