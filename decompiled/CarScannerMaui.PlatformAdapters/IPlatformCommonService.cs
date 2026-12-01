using System;
using System.IO;
using System.Threading.Tasks;
using CarScannerMaui.Bluetooth2;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.GPS;
using Microsoft.Maui.Controls;
using Plugin.BLE.Abstractions.Contracts;
using Sounds.FormsPlugin.Abstractions;

namespace CarScannerMaui.PlatformAdapters;

public interface IPlatformCommonService
{
	string AppVersion { get; }

	string AppBuild { get; }

	string DeviceID { get; }

	DateTime PlatformNowDateTime { get; }

	ISoundManager SoundManager { get; }

	bool IsScreenForcedOn { get; }

	IBluetoothLE Ble { get; }

	bool IsAppResumed { get; }

	IGpsTrackingService GPSService { get; }

	bool IsVersionEqualsOrHigher(int major, int minor);

	void HideKeyboard();

	void OpenPermissionsSettings();

	string[] GetAvailableSounds();

	ICustomInAppManager GetNewInAppManagerInstance();

	void QuitApp();

	IBluetooth2Manager GetNewBluetooth2Manager();

	void KeepScreenOn();

	void LetScreenOff();

	string GetWiFiName();

	Task<bool> ConnectToNetwork(string SSID);

	void HideStatusBar();

	void ShowStatusBar();

	Task<Stream> PickImageStreamAsync();

	void PlaySound(string soundName);

	IAdmobView CreateBanner();

	void DisplayUMPConsentRequest();

	IKeyPairStorage GetIKeyPairStorage();

	void RequestRating(bool forceOpenMarket);

	int LineCount(string text, double fontSize, double width, Label label);

	DeviceHardwareInfo GetDeviceHardwareInfo();

	Stream GetShiftStream(Stream stream);

	Stream GetShiftStream2(Stream stream);

	Stream GetShiftStream3(Stream stream, byte[] key);
}
