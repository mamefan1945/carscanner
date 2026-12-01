using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;

namespace CarScannerMaui.InApp;

internal static class InAppManager
{
	public static PageRoute GetInAppPage()
	{
		if (PlatformHelper.AppMarket == Markets.RUS)
		{
			return AppRoutes.MainPages.InAppPurchasePageRUS;
		}
		return AppRoutes.MainPages.InAppPurchasePageV2;
	}

	public static ICustomInAppManager GetInstance()
	{
		return PlatformHelper.CommonService.GetNewInAppManagerInstance();
	}
}
