namespace CarScannerMaui.GPS;

public enum GpsTrackingState
{
	Stopped,
	Starting,
	Running,
	PermissionDenied,
	LocationServicesDisabled,
	TemporarilyUnavailable,
	Failed
}
