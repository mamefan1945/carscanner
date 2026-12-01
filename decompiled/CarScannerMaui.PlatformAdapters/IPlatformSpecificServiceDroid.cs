using System;
using System.Net.Http;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.OBD2;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.PlatformAdapters;

public interface IPlatformSpecificServiceDroid
{
	int NavigationBarColor { get; }

	string GetExternalStoragePath { get; }

	string Android_OS_Environment_MediaMounted { get; }

	string Android_OS_Environment_ExternalStorageState { get; }

	int Window_NavigationBarColor { get; }

	int Window_StatusBarColor { get; }

	string DevicePermanentID_DeviceID { get; }

	string Resources_Configuration_Locale_Country { get; }

	bool HasLocationPermission { get; }

	bool HasStoragePermission { get; }

	bool HasBluetoothPermission { get; }

	void SetNavigationBarColor(Color forms_color);

	void SetNavigationBarColor(int icolor);

	void FileMigrator_MigrateBackups(IProgress<string> progress);

	void FileMigrator_MigrateRecords(IProgress<string> progress);

	void Log_Debug(string tag, string message);

	void AndroidHelper_StopService();

	void AndroidHelper_StartService();

	void BackgroundService_UpdateStatus(OBDDataReaderStatus status);

	void KillApp();

	Task<PermissionStatus> GetBluetoothStatusAndroid12Async();

	Task<PermissionStatus> RequestBluetoothPermissionAndroid12Async();

	Task AndroidHelper_RequestBluetoothPowerOn();

	Task AndroidHelper_RequestBluetoothPowerOff();

	void Window_SetNavigationBarColor(Color xfcolor);

	void Window_SetFullscreenOn();

	void Window_SetFullscreenOff();

	void Window_SetStatusBarColor(Color xfcolor);

	void Window_SetStatusBarColor(int icolor);

	void Droid_InApp_RuKeyActivator_CheckKeyAsync(string key, bool register);

	Task<RuKeyV2Result> RuKeyActivatorV2_CheckAsync(string key, RuKeyV2Action action, string? confirmationCode = null);

	bool PowerHacks_CanShowPowerManagerActivity();

	void PowerHacks_LaunchPowerManagerActivity();

	bool PowerHacks_IsIgnoringPowerOptimization();

	void CheckLocationPermission();

	Task CustomKeyActivator_CheckKeyAsync(string key, Action success, Action fail);

	void SetNavigationBarColor(object originalNavBarColor);

	string[] GetSignaturesStrings();

	IFrameTicker CreateFrameTicker();

	string GetInstallSourceString();

	void Rustore_OpenInstallationInstructions();

	void Rustore_OpenUserAuthorization();

	void DumpAndroidLayout(string reason, Page page);

	void Debug_StartLayoutTrace(int durationMs, params (string Name, VisualElement Element)[] elements);

	void Debug_StopLayoutTrace();

	bool TryGetSafeAreaOverlap(VisualElement element, out SafeAreaOverlap overlap);

	void ApplyGWMFullscreen(bool fullscreen);

	void ReapplyGWMFullscreen();

	void StartPageTrace(VisualElement element, string reason);

	void StopPageTrace(VisualElement element, string reason);

	void DumpInsetsDiagnostic(VisualElement element, string reason);

	void StartBluetoothDeviceBonding(object _device);

	bool CheckBluetoothDeviceBonded(object _device);

	HttpClient GetNewHttpClient();

	bool IsDnsResolutionException(Exception? ex);

	void ApplyDashboardStatusBar(bool lightTheme);

	void RestoreDashboardStatusBar();

	void ReleaseDashboardStatusBar();

	void ApplyNavigationBarAppearance(Color backgroundColor, bool lightBackground);
}
