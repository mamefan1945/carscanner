using System.Threading.Tasks;

namespace CarScannerMaui.Bluetooth2;

public interface IBluetooth2Manager
{
	bool IsOn { get; }

	bool IsAvailable { get; }

	bool CanChangeState { get; }

	event DeviceDiscoveredDelegate OnDeviceDiscovered;

	event BluetoothStateChangedDelegate OnStateChanged;

	event BluetoothScanFinishedDelegate OnScanFinished;

	Task StartDiscoveringDevices();

	Task StopDiscoveringDevices();

	Task PowerOn();

	Task PowerOff();
}
