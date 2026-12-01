using System;
using System.Collections.Generic;
using System.Reflection;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Settings;
using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard.ProxySettings;

public class ProxyItem
{
	private int _PID_Id;

	public ProxyDashboardItemTypes ItemType { get; set; }

	public double Maximum { get; set; } = 100.0;

	public double Minimum { get; set; }

	public int PID_Id
	{
		get
		{
			return _PID_Id;
		}
		set
		{
			switch (value)
			{
			case 544:
				_PID_Id = 231;
				break;
			case 545:
				_PID_Id = 234;
				break;
			default:
				_PID_Id = value;
				break;
			}
		}
	}

	public bool ShowDefaultBackground { get; set; }

	public double FrameSize { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color BackgroundColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color FrameColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color TitleTextColor { get; set; }

	public double TitleFontSize { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color ValueNormalTextColor { get; set; }

	public double ValueFontSize { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color UnitsTextColor { get; set; }

	public double UnitsFontSize { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugeLabelColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugeRimColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugeTickColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugePointerColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color ChartLineColor { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugeRedLineColor { get; set; } = Colors.Red;

	public bool GaugeShowRedLine { get; set; }

	public double GaugeRedLineStart { get; set; }

	public double GaugeRedLineFinish { get; set; }

	public bool ValueUseLCDFont { get; set; }

	public double PositionX { get; set; }

	public double PositionY { get; set; }

	public double DesiredWidth { get; set; }

	public double DesiredHeight { get; set; }

	public double LinearScaleSize { get; set; } = 25.0;

	public bool PlaySound { get; set; }

	public string SoundName { get; set; } = StaticLists.SoundsList[0];

	public double SoundStart { get; set; }

	public int ValueFormat { get; set; } = 2;

	[JsonConverter(typeof(JsonColorConverter))]
	public Color LowWarningColor { get; set; } = Colors.Blue;

	public bool ShowLowWarning { get; set; }

	public double LowWarningStart { get; set; }

	public bool PlaySoundLow { get; set; }

	public string SoundNameLow { get; set; } = StaticLists.SoundsList[0];

	public double SoundStartLow { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugeKnobColor { get; set; } = Colors.SlateGray;

	public string CustomName { get; set; } = "";

	public bool OverrideName { get; set; }

	public bool UseCustomMinMax { get; set; }

	public bool ShowValue { get; set; } = true;

	public bool LinearOrientationHorizontal { get; set; } = true;

	public int SegmentCount { get; set; }

	public double CustomInterval { get; set; } = 5.0;

	public bool UseCustomInterval { get; set; }

	[JsonConverter(typeof(ThicknessConverter))]
	public Thickness CornerRadius { get; set; } = new Thickness(0.0);

	public double MinMaxAvgFontSize { get; set; } = 9.0;

	public bool ShowMinMax { get; set; } = SharedSettings.Current.ShowMinMaxValues;

	public bool ShowAvg { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color MinMaxAvgColor { get; set; } = Color.FromHex("FFA500");

	public bool SetMinMaxAvgOnlyVisibleArea { get; set; } = SharedSettings.Current.SetChartMinMaxOnlyVisibleArea;

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GradientColor1 { get; set; } = Color.FromHex("FF124AA0");

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GradientColor2 { get; set; } = Color.FromHex("FF072A72");

	public double GradientOffsetPoint1 { get; set; } = 0.153;

	public double GradientOffsetPoint2 { get; set; } = 0.984;

	public bool GaugeShowMinMaxMarkers { get; set; } = SharedSettings.Current.ShowMinMaxValues;

	[JsonConverter(typeof(PointConverter))]
	public Point GradientStartPoint { get; set; } = new Point(0.0, 0.0);

	[JsonConverter(typeof(PointConverter))]
	public Point GradientEndPoint { get; set; } = new Point(1.0, 1.0);

	public double CiruclarGaugeWidth { get; set; } = 12.0;

	[JsonConverter(typeof(JsonColorConverter))]
	public Color GaugeBlueLineColor { get; set; } = Colors.Blue;

	public bool GaugeShowBlueLine { get; set; }

	public double GaugeBlueLineStart { get; set; }

	public double GaugeBlueLineFinish { get; set; }

	public bool ShowMinMaxPointers { get; set; } = SharedSettings.Current.ShowMinMaxValues;

	[JsonConverter(typeof(JsonColorConverter))]
	public Color MinMaxPointersColor { get; set; } = Color.FromHex("FFA500");

	public ChartItemTypes ChartItemType { get; set; }

	public int LiveDataShowTime { get; set; } = SharedSettings.Current.LiveDataShowTime;

	public bool ChartValuePositionCenter { get; set; }

	public int ChartLineWidth { get; set; } = 1;

	public List<int> PID_IDs { get; set; } = new List<int>(0);

	[JsonConverter(typeof(JsonColorConverter))]
	public Color HighWarningColor { get; set; } = Colors.Red;

	public double HighWarningStart { get; set; } = 6000.0;

	public bool ShowHighWarning { get; set; }

	[JsonConverter(typeof(JsonColorConverter))]
	public Color IndicatorBackgroundLowColor { get; set; } = Colors.Transparent;

	[JsonConverter(typeof(JsonColorConverter))]
	public Color IndicatorBackgroundHighColor { get; set; } = Colors.Transparent;

	public ProxyItem()
	{
	}

	public ProxyItem(DashboardItem item)
	{
		ApplySettingsFromRealItem(item);
	}

	public void ApplyColorSettingsToProxyItem(ProxyItem targetItem)
	{
		PropertyInfo[] properties = GetType().GetProperties();
		Type typeFromHandle = typeof(Color);
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.PropertyType == typeFromHandle || propertyInfo.Name == "ShowDefaultBackground" || propertyInfo.Name == "GradientOffsetPoint1" || propertyInfo.Name == "GradientOffsetPoint2" || propertyInfo.Name == "GradientStartPoint" || propertyInfo.Name == "GradientEndPoint")
			{
				object value = propertyInfo.GetValue(this);
				propertyInfo.SetValue(targetItem, value);
			}
		}
	}

	public void ApplySettingsFromRealItem(DashboardItem realItem)
	{
		Type type = realItem.GetType();
		PropertyInfo[] properties = GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			PropertyInfo property = type.GetProperty(propertyInfo.Name);
			if (property != null)
			{
				object value = property.GetValue(realItem);
				propertyInfo.SetValue(this, value);
			}
		}
	}
}
