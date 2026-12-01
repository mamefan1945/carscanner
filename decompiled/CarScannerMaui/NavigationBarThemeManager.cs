using System;
using CarScannerMaui.Dashboard;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui;

public static class NavigationBarThemeManager
{
	public static void Apply(Page? page = null)
	{
		if (!OperatingSystem.IsAndroid())
		{
			return;
		}
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				Apply(page);
			});
			return;
		}
		Page currentPage = App.GetCurrentPage();
		if (page != null && currentPage != null && page != currentPage)
		{
			return;
		}
		if (page == null)
		{
			page = currentPage;
		}
		if (page != null)
		{
			bool num = page is DashboardXamlPage && SharedSettings.Current.AndroidRecolorNavBar;
			bool flag = page is DashboardXamlPage dashboardXamlPage && dashboardXamlPage.EffectiveNavigationFullscreen;
			AppTheme appTheme = SharedSettings.Current.InterfaceTheme;
			if (appTheme == AppTheme.Unspecified)
			{
				appTheme = Application.Current?.PlatformAppTheme ?? AppTheme.Light;
			}
			if (num)
			{
				appTheme = ((SharedSettings.Current.DashboardTheme == DashboardThemes.Light) ? AppTheme.Light : AppTheme.Dark);
			}
			bool flag2 = appTheme == AppTheme.Light;
			Color backgroundColor;
			if (flag)
			{
				backgroundColor = Colors.Transparent;
			}
			else
			{
				backgroundColor = (flag2 ? Colors.White : Colors.Black);
			}
			PlatformHelper.DroidService?.ApplyNavigationBarAppearance(backgroundColor, flag2);
		}
	}
}
