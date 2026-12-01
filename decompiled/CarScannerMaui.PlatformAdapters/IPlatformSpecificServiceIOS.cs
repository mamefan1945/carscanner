using System;
using System.Threading.Tasks;
using CarScannerMaui.Bluetooth2;
using CarScannerMaui.Controls;

namespace CarScannerMaui.PlatformAdapters;

public interface IPlatformSpecificServiceIOS
{
	bool IsiOSApplicationOnMac { get; }

	bool IgnoreSafeArea { get; set; }

	bool PopGestureEnabled { get; set; }

	Task<Tuple<bool, string>> StoreReceiptParser_LoadReceipt();

	bool IsCoreBluetoothAuthorizationStatusDeniedOrRestricted();

	void OpenSystemSettings();

	void LocalNetworkPermissionService_EasyWayRequest();

	Task<bool> SendDebugEmail(string path, string text, string address, string subject);

	bool TrackingRequestHelper_ShouldRequestTracking();

	Task<bool> TrackingRequestHelper_DisplayTrackingRequest();

	void SetStatusBarStyle_DarkContent();

	void SetStatusBarStyle_LightContent();

	IBluetooth2Device MFIDevicesManager_FindFirstSupportedMFIDevice();

	void InitAds();

	IFrameTicker CreateFrameTicker();
}
