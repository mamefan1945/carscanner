using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Plugin.BLE.Abstractions.Contracts;

namespace CarScannerMaui.ViewModels;

internal interface IBTLEDeviceSelectorViewModel
{
	BluetoothState CurrentState { get; }

	BTLEDeviceDescription DeviceForTest { get; }

	ObservableCollection<IDevice> DeviceList { get; }

	ICommand DiscoverDevices { get; }

	string ErrorMessage { get; }

	bool IsBluetoothOn { get; }

	bool IsTestingDevice { get; set; }

	string TestingDeviceString { get; set; }

	event PropertyChangedEventHandler PropertyChanged;

	Task<string> GetDeviceInfo(IDevice device);

	Task StopDiscovering();

	Task<bool> TestDevice(IDevice device);
}
