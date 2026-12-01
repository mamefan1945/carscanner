using System;
using Microsoft.Extensions.DependencyInjection;

namespace CarScannerMaui.PlatformAdapters;

public static class PlatformHelper
{
	private static IPlatformCommonService _CommonService;

	private static IPlatformSpecificServiceDroid _DroidService;

	private static IPlatformSpecificServiceIOS _IOSService;

	public static Markets AppMarket { get; set; }

	public static string AppMarketTitle => AppMarket switch
	{
		Markets.AppStore => "App Store", 
		Markets.GooglePlay => "Google Play", 
		Markets.HMS => "Huawei AppGallery", 
		Markets.Rustore => "Rustore", 
		Markets.RUS => "Car Scanner Rus", 
		_ => "", 
	};

	public static string AppMarketTag => AppMarket switch
	{
		Markets.AppStore => "iOS", 
		Markets.GooglePlay => "GP", 
		Markets.HMS => "HMS", 
		Markets.Rustore => "RUSTORE", 
		Markets.RUS => "RUS", 
		_ => "", 
	};

	public static string AppVersion => CommonService.AppVersion;

	public static string AppBuild => CommonService.AppBuild;

	public static IPlatformCommonService CommonService
	{
		get
		{
			if (_CommonService == null)
			{
				_CommonService = App.ServiceProvider.GetService<IPlatformCommonService>();
			}
			return _CommonService;
		}
	}

	public static IPlatformSpecificServiceDroid DroidService
	{
		get
		{
			if (_DroidService == null)
			{
				_DroidService = App.ServiceProvider.GetService<IPlatformSpecificServiceDroid>();
			}
			return _DroidService;
		}
	}

	public static IPlatformSpecificServiceIOS IOSService
	{
		get
		{
			if (_IOSService == null)
			{
				_IOSService = App.ServiceProvider.GetService<IPlatformSpecificServiceIOS>();
			}
			return _IOSService;
		}
	}

	public static bool IsPlatformVersionNewerOrEqual(int major, int minor)
	{
		if (OperatingSystem.IsIOS())
		{
			return OperatingSystem.IsIOSVersionAtLeast(major, minor);
		}
		if (OperatingSystem.IsAndroid())
		{
			return OperatingSystem.IsAndroidVersionAtLeast(major, minor);
		}
		throw new NotSupportedException();
	}
}
