using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Settings;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard.ProxySettings;

public static class ProxyDashboardItemConverter
{
	public static void Convert()
	{
		if (string.IsNullOrEmpty(SharedSettings.Current.Dashboard) || SharedSettings.Current.Dashboard == "[]" || !string.IsNullOrEmpty(SharedSettings.Current.DashboardV2))
		{
			return;
		}
		try
		{
			string dashboardV = Convert(SharedSettings.Current.Dashboard);
			SharedSettings.Current.DashboardV2 = dashboardV;
			SharedSettings.Current.Dashboard = "";
		}
		catch (Exception)
		{
			SharedSettings.Current.Dashboard = "";
		}
	}

	public static string Convert(string proxyJson)
	{
		List<ProxyPage>? list = JsonConvert.DeserializeObject<List<ProxyPage>>(proxyJson);
		List<DashboardPageModel> list2 = new List<DashboardPageModel>(list.Count);
		foreach (ProxyPage item2 in list)
		{
			DashboardPageModel item = FromProxyPage(item2);
			list2.Add(item);
		}
		JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
		jsonSerializerSettings.Converters.Add(new MauiColorJsonConverter());
		return JsonConvert.SerializeObject(list2, jsonSerializerSettings);
	}

	public static DashboardPageModel FromProxyPage(ProxyPage proxy)
	{
		return new DashboardPageModel
		{
			DashboardType = proxy.DashboardType,
			Title = proxy.Title,
			UpdateInBackground = proxy.UpdateInBackground,
			ItemsCount = proxy.ItemsCount,
			Items = proxy.Items.Select((ProxyItem proxyItem) => FromProxyItem(proxyItem)).ToList()
		};
	}

	public static DashboardItem FromProxyItem(ProxyItem proxy)
	{
		if (proxy == null)
		{
			throw new ArgumentNullException("proxy");
		}
		DashboardItem dashboardItem = new DashboardItem
		{
			Maximum = proxy.Maximum,
			Minimum = proxy.Minimum,
			CustomName = proxy.CustomName,
			OverrideName = proxy.OverrideName,
			UseCustomMinMax = proxy.UseCustomMinMax,
			ShowValue = proxy.ShowValue,
			PlaySoundHigh = proxy.PlaySound,
			SoundNameHigh = proxy.SoundName,
			SoundStart = proxy.SoundStart,
			PlaySoundLow = proxy.PlaySoundLow,
			SoundNameLow = proxy.SoundNameLow,
			SoundStartLow = proxy.SoundStartLow,
			ShowGradientBackground = proxy.ShowDefaultBackground,
			FrameSize = proxy.FrameSize,
			BackgroundColor = proxy.BackgroundColor,
			FrameColor = proxy.FrameColor,
			TitleTextColor = proxy.TitleTextColor,
			TitleFontSize = proxy.TitleFontSize,
			ValueNormalTextColor = proxy.ValueNormalTextColor,
			ValueFontSize = proxy.ValueFontSize,
			UnitsTextColor = proxy.UnitsTextColor,
			UnitsFontSize = proxy.UnitsFontSize,
			GaugeLabelColor = proxy.GaugeLabelColor,
			GaugeRimColor = proxy.GaugeRimColor,
			GaugeTickColor = proxy.GaugeTickColor,
			ValueFontName = (proxy.ValueUseLCDFont ? FontNames.LCD : FontNames.Default),
			PositionX = proxy.PositionX,
			PositionY = proxy.PositionY,
			DesiredWidth = proxy.DesiredWidth,
			DesiredHeight = proxy.DesiredHeight,
			LinearScaleSize = proxy.LinearScaleSize,
			ValueFormat = proxy.ValueFormat,
			LowWarningValueColor = proxy.LowWarningColor,
			LowWarningValueChangeColor = proxy.ShowLowWarning,
			LowWarningValueStart = proxy.LowWarningStart,
			GaugeKnobColor = proxy.GaugeKnobColor,
			LinearOrientationHorizontal = proxy.LinearOrientationHorizontal,
			SegmentCount = proxy.SegmentCount,
			CustomInterval = proxy.CustomInterval,
			UseCustomInterval = proxy.UseCustomInterval,
			CornerRadius = proxy.CornerRadius.Left,
			MinMaxAvgFontSize = proxy.MinMaxAvgFontSize,
			ShowMinMax = proxy.ShowMinMax,
			ShowAvg = proxy.ShowAvg,
			MinMaxAvgColor = proxy.MinMaxAvgColor,
			SetMinMaxAvgOnlyVisibleArea = proxy.SetMinMaxAvgOnlyVisibleArea,
			GradientColor1 = proxy.GradientColor1,
			GradientColor2 = proxy.GradientColor2,
			GradientOffsetPoint1 = proxy.GradientOffsetPoint1,
			GradientOffsetPoint2 = proxy.GradientOffsetPoint2,
			GradientStartPoint = proxy.GradientStartPoint,
			GradientEndPoint = proxy.GradientEndPoint,
			CiruclarGaugePointerWidth = proxy.CiruclarGaugeWidth,
			GaugeBlueLineColor = proxy.GaugeBlueLineColor,
			GaugeBlueRangeVisible = proxy.GaugeShowBlueLine,
			GaugeBlueRangeStartValue = proxy.GaugeBlueLineStart,
			GaugeBlueRangeEndValue = proxy.GaugeBlueLineFinish,
			ShowMinMaxPointers = proxy.GaugeShowMinMaxMarkers,
			MinMaxPointersColor = proxy.MinMaxPointersColor,
			ChartItemType = proxy.ChartItemType,
			LiveDataShowTime = proxy.LiveDataShowTime,
			ChartValuePositionCenter = proxy.ChartValuePositionCenter,
			ChartLineWidth = proxy.ChartLineWidth,
			HighWarningValueColor = proxy.HighWarningColor,
			HighWarningValueStart = proxy.HighWarningStart,
			HighWarningValueChangeColor = proxy.ShowHighWarning,
			HighWarningBackgroundChangeColor = (proxy.ShowHighWarning && proxy.IndicatorBackgroundHighColor != Colors.Transparent),
			HighWarningBackgroundStart = proxy.HighWarningStart,
			LowWarningBackgroundChangeColor = (proxy.ShowLowWarning && proxy.IndicatorBackgroundLowColor != Colors.Transparent),
			LowWarningBackgroundStart = proxy.LowWarningStart,
			LowWarningBackgroundColor = (proxy.IndicatorBackgroundLowColor ?? Colors.Transparent),
			HighWarningBackgroundColor = (proxy.IndicatorBackgroundHighColor ?? Colors.Transparent),
			GaugeRedRangeVisible = proxy.GaugeShowRedLine,
			GaugeRedRangeStartValue = proxy.GaugeRedLineStart,
			GaugeRedRangeEndValue = proxy.GaugeRedLineFinish,
			GaugeRedRangeColor = proxy.GaugeRedLineColor
		};
		dashboardItem.DataSources = new List<DashboardItemDataSource>();
		if (proxy.PID_IDs != null && proxy.PID_IDs.Count > 0)
		{
			foreach (int pID_ID in proxy.PID_IDs)
			{
				dashboardItem.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = pID_ID,
					ItemColor = proxy.ChartLineColor
				});
			}
		}
		else
		{
			dashboardItem.DataSources.Add(new DashboardItemDataSource
			{
				PID_Id = proxy.PID_Id,
				ItemColor = proxy.ChartLineColor
			});
		}
		switch (proxy.ItemType)
		{
		case ProxyDashboardItemTypes.Action:
			dashboardItem.ItemType = DashboardItemTypes.Action;
			break;
		case ProxyDashboardItemTypes.Text:
			dashboardItem.ItemType = DashboardItemTypes.TextVertical;
			break;
		case ProxyDashboardItemTypes.Chart:
			dashboardItem.ItemType = DashboardItemTypes.Chart;
			if (dashboardItem.DataSources.Count > 0)
			{
				dashboardItem.DataSources[0].ItemColor = proxy.ChartLineColor;
			}
			break;
		case ProxyDashboardItemTypes.Gauge:
			dashboardItem.ItemType = DashboardItemTypes.Gauge;
			if (dashboardItem.DataSources.Count > 0)
			{
				dashboardItem.DataSources[0].ItemColor = proxy.GaugePointerColor;
			}
			dashboardItem.DashboardItemTitlePosition = DashboardItemTitlePositions.Bottom;
			break;
		case ProxyDashboardItemTypes.GaugeVar2:
			dashboardItem.ItemType = DashboardItemTypes.Gauge;
			dashboardItem.GaugeShapeType = GaugeShapeType.DefaultCircle;
			dashboardItem.GaugeNeedleStyle = GaugeNeedleStyle.ProgressFill;
			dashboardItem.GaugeTickColor = Colors.Transparent;
			dashboardItem.GaugeLabelColor = Colors.Transparent;
			dashboardItem.DashboardItemTitlePosition = DashboardItemTitlePositions.Inside;
			dashboardItem.GaugeKnobColor = Colors.Transparent;
			if (dashboardItem.DataSources.Count > 0)
			{
				dashboardItem.DataSources[0].ItemColor = proxy.GaugePointerColor;
			}
			break;
		case ProxyDashboardItemTypes.GaugeVar3:
			dashboardItem.ItemType = DashboardItemTypes.Gauge;
			dashboardItem.GaugeShapeType = GaugeShapeType.HalfTop;
			dashboardItem.GaugeNeedleStyle = GaugeNeedleStyle.ProgressFillWithPointer;
			dashboardItem.GaugeRimColor = Colors.Transparent;
			dashboardItem.GaugeTickColor = Colors.Transparent;
			dashboardItem.GaugeLabelColor = Colors.Transparent;
			dashboardItem.ProgressFillWithPointerLength = 0.5;
			dashboardItem.DashboardItemTitlePosition = DashboardItemTitlePositions.Bottom;
			dashboardItem.CiruclarGaugePointerWidth = 35.0;
			dashboardItem.GaugeKnobColor = Colors.Transparent;
			if (dashboardItem.DataSources.Count > 0)
			{
				dashboardItem.DataSources[0].ItemColor = proxy.GaugePointerColor;
			}
			break;
		case ProxyDashboardItemTypes.TextHorizontal:
			dashboardItem.ItemType = DashboardItemTypes.TextHorizontal;
			break;
		case ProxyDashboardItemTypes.MultiPidBarChart:
		case ProxyDashboardItemTypes.MultiChart:
			dashboardItem.ItemType = DashboardItemTypes.MultiPidBarChart;
			dashboardItem.MultichartUseSharedColor = true;
			dashboardItem.MultichartSharedColor = proxy.ChartLineColor;
			dashboardItem.DataSources = proxy.PID_IDs.Select((int pID_Id) => new DashboardItemDataSource
			{
				ItemColor = proxy.ChartLineColor,
				PID_Id = pID_Id
			}).ToList();
			break;
		case ProxyDashboardItemTypes.LinearGauge:
			dashboardItem.ItemType = DashboardItemTypes.LinearGauge;
			dashboardItem.LinearOrientationHorizontal = proxy.LinearOrientationHorizontal;
			if (dashboardItem.DataSources.Count > 0)
			{
				dashboardItem.DataSources[0].ItemColor = proxy.GaugePointerColor;
			}
			break;
		}
		return dashboardItem;
	}
}
