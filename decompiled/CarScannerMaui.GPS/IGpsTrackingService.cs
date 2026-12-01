using System;
using System.Threading.Tasks;

namespace CarScannerMaui.GPS;

public interface IGpsTrackingService
{
	ServiceRunningStates CurrentStatus { get; }

	GpsLocation? LastLocation { get; }

	event EventHandler<GpsLocation>? LocationReceived;

	event EventHandler<GpsTrackingStatusChangedEventArgs>? StatusChanged;

	event EventHandler<Exception>? ErrorOccurred;

	Task AddConsumer(IGpsLocationConsumer consumer);

	Task RemoveConsumer(IGpsLocationConsumer consumer);
}
