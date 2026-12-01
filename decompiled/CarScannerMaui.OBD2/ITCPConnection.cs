namespace CarScannerMaui.OBD2;

public interface ITCPConnection : IOBDConnection
{
	bool Bind { get; set; }
}
