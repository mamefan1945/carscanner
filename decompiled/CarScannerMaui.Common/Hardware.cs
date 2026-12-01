using CarScannerMaui.PlatformAdapters;

namespace CarScannerMaui.Common;

public static class Hardware
{
	public static string DeviceID => PlatformHelper.CommonService.DeviceID;
}
