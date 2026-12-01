using CarScannerMaui.PlatformAdapters;

namespace CarScannerMaui.Common;

public sealed record DeviceHardwareInfo(string Platform, string PrimaryId, string Manufacturer, string Model)
{
	public static DeviceHardwareInfo GetAsync()
	{
		return PlatformHelper.CommonService.GetDeviceHardwareInfo();
	}
}
