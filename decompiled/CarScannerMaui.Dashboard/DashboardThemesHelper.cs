using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Settings;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard;

internal static class DashboardThemesHelper
{
	public static void ApplyCurrentTheme(this DashboardItem item)
	{
		switch (SharedSettings.Current.DashboardTheme)
		{
		case DashboardThemes.Light:
			item.ApplyLightTheme();
			break;
		case DashboardThemes.Dark:
			item.ApplyDarkTheme();
			break;
		case DashboardThemes.CarScanner:
			item.ApplyCarScannerTheme();
			break;
		default:
			item.ApplyLightTheme();
			break;
		}
	}

	public static void ApplyCarScannerTheme(this DashboardItem item)
	{
		item.FrameColor = Colors.Black;
		item.BackgroundColor = Colors.Black;
		item.GaugeRimColor = Colors.White;
		item.GaugeTickColor = item.GaugeRimColor;
		item.GaugeLabelColor = item.GaugeRimColor;
		if (item.DataSources.Count > 0)
		{
			if (item.ItemType == DashboardItemTypes.Gauge || item.ItemType == DashboardItemTypes.LinearGauge)
			{
				item.DataSources[0].ItemColor = Color.FromArgb("DB0000");
			}
			else
			{
				item.DataSources[0].ItemColor = Colors.White;
			}
			_ = item.DataSources.Count;
			_ = 1;
		}
		item.TitleTextColor = Colors.White;
		item.UnitsTextColor = Colors.White;
		item.ValueNormalTextColor = Colors.White;
		item.ShowGradientBackground = true;
		item.GradientColor1 = Color.FromArgb("#FF124AA0");
		item.GradientColor2 = Color.FromArgb("#FF072A72");
		item.GradientOffsetPoint1 = 0.153;
		item.GradientOffsetPoint2 = 0.984;
		item.FrameSize = 1.0;
	}

	public static void ApplyLightTheme(this DashboardItem item)
	{
		item.FrameColor = Colors.Black;
		item.BackgroundColor = Colors.White;
		item.TitleTextColor = Colors.Black;
		item.UnitsTextColor = Colors.Black;
		item.ValueNormalTextColor = Colors.Black;
		item.GaugeRimColor = Colors.Black;
		item.GaugeTickColor = Colors.DarkGray;
		item.GaugeLabelColor = item.GaugeRimColor;
		if (item.DataSources.Count > 0)
		{
			if (item.ItemType == DashboardItemTypes.Gauge || item.ItemType == DashboardItemTypes.LinearGauge)
			{
				item.DataSources[0].ItemColor = Colors.DarkRed;
			}
			else if (item.ItemType == DashboardItemTypes.Chart)
			{
				item.DataSources[0].ItemColor = Color.FromHex("007aff");
			}
			else
			{
				item.DataSources[0].ItemColor = Colors.White;
			}
			_ = item.DataSources.Count;
			_ = 1;
		}
		item.ShowGradientBackground = false;
		item.FrameSize = 1.0;
	}

	public static void ApplyDarkTheme(this DashboardItem item)
	{
		item.FrameColor = Colors.White;
		item.BackgroundColor = Colors.Black;
		item.TitleTextColor = Colors.White;
		item.UnitsTextColor = Colors.White;
		item.ValueNormalTextColor = Colors.White;
		item.GaugeRimColor = Colors.White;
		item.GaugeTickColor = item.GaugeRimColor;
		item.GaugeLabelColor = item.GaugeRimColor;
		if (item.DataSources.Count > 0)
		{
			if (item.ItemType == DashboardItemTypes.Gauge || item.ItemType == DashboardItemTypes.LinearGauge)
			{
				item.DataSources[0].ItemColor = Colors.Red;
			}
			else if (item.ItemType == DashboardItemTypes.Chart)
			{
				item.DataSources[0].ItemColor = Colors.White;
			}
			else
			{
				item.DataSources[0].ItemColor = Colors.White;
			}
			_ = item.DataSources.Count;
			_ = 1;
		}
		item.ShowGradientBackground = false;
		item.FrameSize = 1.0;
	}
}
