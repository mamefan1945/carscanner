using System;
using System.Collections.Generic;
using CarScannerMaui.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.Models;

public class DashboardItem
{
	[VisualStyle]
	public DashboardItemTypes ItemType { get; set; }

	public List<DashboardItemDataSource> DataSources { get; set; } = new List<DashboardItemDataSource>();

	public string CustomName { get; set; } = "";

	public bool OverrideName { get; set; }

	public double PositionX { get; set; } = 25.0;

	public double PositionY { get; set; } = 25.0;

	[VisualStyle]
	public double DesiredWidth { get; set; } = 100.0;

	[VisualStyle]
	public double DesiredHeight { get; set; } = 100.0;

	[VisualStyle]
	public double Maximum { get; set; } = 100.0;

	[VisualStyle]
	public double Minimum { get; set; }

	[VisualStyle]
	public bool UseCustomMinMax { get; set; }

	[VisualStyle]
	public bool ShowValue { get; set; } = true;

	[VisualStyle]
	public bool PlaySoundHigh { get; set; }

	[VisualStyle]
	public string SoundNameHigh { get; set; } = "";

	[VisualStyle]
	public double SoundStart { get; set; }

	[VisualStyle]
	public bool PlaySoundLow { get; set; }

	[VisualStyle]
	public string SoundNameLow { get; set; } = "";

	[VisualStyle]
	public double SoundStartLow { get; set; }

	[VisualStyle]
	public bool ShowGradientBackground { get; set; }

	[VisualStyle]
	public double FrameSize { get; set; } = 1.0;

	[ColorStyle]
	public Color BackgroundColor { get; set; } = Colors.Transparent;

	[ColorStyle]
	public Color FrameColor { get; set; } = Colors.Transparent;

	[ColorStyle]
	public Color TitleTextColor { get; set; } = Colors.Black;

	[VisualStyle]
	public double TitleFontSize { get; set; } = 17.0;

	[ColorStyle]
	public Color ValueNormalTextColor { get; set; } = Colors.White;

	[VisualStyle]
	public double ValueFontSize { get; set; } = 19.0;

	[ColorStyle]
	[VisualStyle]
	public Color UnitsTextColor { get; set; } = Colors.White;

	[VisualStyle]
	public double UnitsFontSize { get; set; } = 17.0;

	[ColorStyle]
	[VisualStyle]
	public Color GaugeLabelColor { get; set; } = Colors.White;

	[VisualStyle]
	public double GaugeLabelFontSize { get; set; } = (Application.Current == null) ? 10.0 : ((double)Application.Current?.Resources["TinyFontSize"]);

	[ColorStyle]
	public Color GaugeRimColor { get; set; } = Colors.White;

	[ColorStyle]
	public Color GaugeTickColor { get; set; } = Colors.White;

	[Obsolete("Используйте ValueFontName вместо ValueUseLCDFont")]
	[VisualStyle]
	public bool ValueUseLCDFont { get; set; }

	[VisualStyle]
	public double LinearScaleSize { get; set; } = 25.0;

	[VisualStyle]
	public LinearGaugeIndicatorStyle LinearGaugeIndicatorStyle { get; set; }

	[VisualStyle]
	public double LinearLineIndicatorThickness { get; set; } = 5.0;

	[VisualStyle]
	public int ValueFormat { get; set; } = 2;

	[ColorStyle]
	public Color GaugeKnobColor { get; set; } = Colors.SlateGray;

	[VisualStyle]
	public bool LinearOrientationHorizontal { get; set; } = true;

	[VisualStyle]
	public int SegmentCount { get; set; }

	[VisualStyle]
	public double CustomInterval { get; set; } = 5.0;

	[VisualStyle]
	public bool UseCustomInterval { get; set; }

	[VisualStyle]
	public double CornerRadius { get; set; }

	[VisualStyle]
	public double MinMaxAvgFontSize { get; set; } = 8.0;

	[VisualStyle]
	public bool ShowMinMax { get; set; }

	[VisualStyle]
	public bool ShowAvg { get; set; }

	[ColorStyle]
	public Color MinMaxAvgColor { get; set; } = Color.FromArgb("#FFA500");

	[VisualStyle]
	public bool SetMinMaxAvgOnlyVisibleArea { get; set; }

	[ColorStyle]
	public Color GradientColor1 { get; set; } = Color.FromArgb("#FF124AA0");

	[ColorStyle]
	public Color GradientColor2 { get; set; } = Color.FromArgb("#FF072A72");

	[ColorStyle]
	public double GradientOffsetPoint1 { get; set; } = 0.153;

	[ColorStyle]
	public double GradientOffsetPoint2 { get; set; } = 0.984;

	[VisualStyle]
	public bool GaugeShowMinMaxMarkers { get; set; }

	[ColorStyle]
	public Point GradientStartPoint { get; set; } = new Point(0.0, 0.0);

	[ColorStyle]
	public Point GradientEndPoint { get; set; } = new Point(1.0, 1.0);

	[VisualStyle]
	public double CiruclarGaugePointerWidth { get; set; } = 12.0;

	[VisualStyle]
	public double CiruclarGaugeRimWidth { get; set; } = 25.0;

	[VisualStyle]
	public bool GaugeBlueRangeVisible { get; set; }

	[ColorStyle]
	public Color GaugeBlueLineColor { get; set; } = Colors.Blue;

	[VisualStyle]
	public double GaugeBlueRangeStartValue { get; set; }

	[VisualStyle]
	public double GaugeBlueRangeEndValue { get; set; }

	[VisualStyle]
	public bool ShowMinMaxPointers { get; set; }

	[ColorStyle]
	public Color MinMaxPointersColor { get; set; } = Color.FromArgb("#FFA500");

	[VisualStyle]
	public ChartItemTypes ChartItemType { get; set; }

	[VisualStyle]
	public int LiveDataShowTime { get; set; } = 10;

	[VisualStyle]
	public bool ChartValuePositionCenter { get; set; }

	[VisualStyle]
	public int ChartLineWidth { get; set; } = 2;

	[ColorStyle]
	public Color LowWarningValueColor { get; set; } = Colors.Blue;

	[ColorStyle]
	public Color HighWarningValueColor { get; set; } = Colors.Red;

	[VisualStyle]
	public bool LowWarningValueChangeColor { get; set; }

	[VisualStyle]
	public bool HighWarningValueChangeColor { get; set; }

	[VisualStyle]
	public double LowWarningValueStart { get; set; } = 10.0;

	[VisualStyle]
	public double HighWarningValueStart { get; set; } = 50.0;

	[ColorStyle]
	public Color LowWarningBackgroundColor { get; set; } = Colors.Transparent;

	[ColorStyle]
	public Color HighWarningBackgroundColor { get; set; } = Colors.Transparent;

	[VisualStyle]
	public bool LowWarningBackgroundChangeColor { get; set; }

	[VisualStyle]
	public bool HighWarningBackgroundChangeColor { get; set; }

	[VisualStyle]
	public double LowWarningBackgroundStart { get; set; } = 10.0;

	[VisualStyle]
	public double HighWarningBackgroundStart { get; set; } = 50.0;

	[ColorStyle]
	public Color ChartGridLinesColor { get; set; } = Colors.Gray;

	[VisualStyle]
	public double ChartGridLinesThickness { get; set; } = 0.75;

	[VisualStyle]
	public double ChartAxisLineThickness { get; set; } = 1.5;

	[ColorStyle]
	public Color ChartAxisLinesColor { get; set; } = Colors.DarkGray;

	[VisualStyle]
	public GaugeShapeType GaugeShapeType { get; set; }

	[ColorStyle]
	public bool GaugeGreenRangeVisible { get; set; }

	[ColorStyle]
	public Color GaugeGreenRangeColor { get; set; } = Colors.Green;

	[VisualStyle]
	public double GaugeGreenRangeStartValue { get; set; }

	[VisualStyle]
	public double GaugeGreenRangeEndValue { get; set; }

	[VisualStyle]
	public bool GaugeRedRangeVisible { get; set; }

	[ColorStyle]
	public Color GaugeRedRangeColor { get; set; } = Colors.Red;

	[VisualStyle]
	public double GaugeRedRangeStartValue { get; set; }

	[VisualStyle]
	public double GaugeRedRangeEndValue { get; set; }

	[VisualStyle]
	public GaugeNeedleStyle GaugeNeedleStyle { get; set; } = GaugeNeedleStyle.SwallowTail;

	[VisualStyle]
	public double GaugeNeedleKnobWidthRatio { get; set; } = 100.0;

	[VisualStyle]
	public bool AnimateNeedle { get; set; } = true;

	[VisualStyle]
	public double AnimationSpeedMs { get; set; } = 100.0;

	[ColorStyle]
	public Color MultichartSharedColor { get; set; } = Colors.Yellow;

	[ColorStyle]
	public bool MultichartUseSharedColor { get; set; } = true;

	[ColorStyle]
	public bool GradientRadial { get; set; }

	[ColorStyle]
	public double GradientRadialRadius { get; set; } = 1.0;

	[ColorStyle]
	public ShadersCollection GaugeRimShader { get; set; }

	[ColorStyle]
	public ShadersCollection GaugeNeedleShader { get; set; }

	[ColorStyle]
	public Color GaugeInnerBackgroundColor { get; set; } = Colors.Transparent;

	[ColorStyle]
	public ShadersCollection GaugeInnerBackgroundShader { get; set; }

	[ColorStyle]
	public ShadersCollection GaugeKnobShader { get; set; }

	public DashboardItemTitlePositions DashboardItemTitlePosition { get; set; }

	public double ProgressFillWithPointerLength { get; set; } = 0.5;

	[VisualStyle]
	public FontAttributes ValueFontAttributes { get; set; } = FontAttributes.Bold;

	[VisualStyle]
	public FontAttributes TitleFontAttributes { get; set; }

	[VisualStyle]
	public FontAttributes UnitsFontAttributes { get; set; }

	[VisualStyle]
	public double GaugeTextXOffset { get; set; }

	[VisualStyle]
	public double GaugeTextYOffset { get; set; }

	[VisualStyle]
	public double GaugeTickLength { get; set; }

	[VisualStyle]
	public double GaugeTickThickness { get; set; }

	[VisualStyle]
	public double GaugeRangesThickness { get; set; }

	[VisualStyle]
	public double GaugeLabelGapFactor { get; set; }

	[VisualStyle]
	public FontNames ValueFontName { get; set; }

	[VisualStyle]
	public FontNames TitleFontName { get; set; }

	[VisualStyle]
	public FontNames UnitsFontName { get; set; }

	[VisualStyle]
	public int GaugeMinorTicksCount { get; set; } = 4;

	[VisualStyle]
	public bool ListDisplaySeparators { get; set; } = true;

	[VisualStyle]
	public Color ListSeparatorColor { get; set; } = Colors.Gray;

	[VisualStyle]
	public double ListItemFontSize { get; set; } = 17.0;

	[VisualStyle]
	public bool ListDisplayTitle { get; set; } = true;

	[VisualStyle]
	public FontAttributes ListItemFontAttributes { get; set; }

	[VisualStyle]
	public FontNames ListItemFontName { get; set; }

	[VisualStyle]
	public int ContentPadding { get; set; } = 1;

	[VisualStyle]
	public int TitleMaxLines { get; set; } = 2;

	public bool ShouldSerializeValueUseLCDFont()
	{
		return false;
	}
}
