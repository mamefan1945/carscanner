using System;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2;

internal static class BluetoothHelper
{
	public static bool BluetoothWasTurnedOnByTheApp;

	public static void TurnOffBluetoothIfNeedTo()
	{
		if (OperatingSystem.IsAndroid() && App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected && BluetoothWasTurnedOnByTheApp && SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth && SharedSettings.Current.TurnOffBluetoothIfWasTurnedOn)
		{
			PlatformHelper.DroidService?.AndroidHelper_RequestBluetoothPowerOff();
			BluetoothWasTurnedOnByTheApp = false;
		}
	}
}
