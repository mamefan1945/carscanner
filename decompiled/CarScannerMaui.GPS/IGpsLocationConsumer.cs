using System;

namespace CarScannerMaui.GPS;

public interface IGpsLocationConsumer
{
	void LocationChanged(GpsLocation location);

	void StatusChanged(GpsTrackingState State, string message);

	void ErrorOccurred(Exception exc);
}
