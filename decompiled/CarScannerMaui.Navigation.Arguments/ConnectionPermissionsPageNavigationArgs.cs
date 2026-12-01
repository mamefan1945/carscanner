namespace CarScannerMaui.Navigation.Arguments;

public sealed record ConnectionPermissionsPageNavigationArgs(PageRoute NextPage, bool DisplayBluetooth, bool DisplayGPS, bool DisplayBatteryOptimization);
