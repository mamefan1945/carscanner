namespace CarScannerMaui.OBD2;

public enum OBDDataReaderStatus
{
	Disconnected,
	ConnectingToELM,
	ConnectedToELM,
	ConnectingToECU,
	ConnectedToECU,
	Disconnecting
}
