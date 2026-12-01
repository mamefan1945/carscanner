using System.Threading.Tasks;

namespace CarScannerMaui.PlatformAdapters;

public interface IAndroidHelperImplementation
{
	void StartService();

	void StopService();

	Task RequestBluetoothPowerOn();

	Task RequestBluetoothPowerOff();
}
