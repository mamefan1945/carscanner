using System;
using System.Threading.Tasks;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.Common;

internal static class PermissionHelper
{
	public static void OpenPermissionsSettings()
	{
		PlatformHelper.CommonService.OpenPermissionsSettings();
	}

	public static async Task CheckLocationPermissionStatus(Action<PermissionStatus> callback)
	{
		callback(await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>());
	}
}
