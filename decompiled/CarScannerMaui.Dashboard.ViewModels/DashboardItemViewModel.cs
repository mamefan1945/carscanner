using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using CarScannerMaui.Controls;
using CarScannerMaui.Controls.FastChart;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using ZLinq;
using ZLinq.Linq;

namespace CarScannerMaui.Dashboard.ViewModels;

public class DashboardItemViewModel : INotifyPropertyChanged, IDisposable
{
	private enum SoundStates
	{
		Normal,
		High,
		Low
	}

	private enum ValueColorState
	{
		Default,
		Low,
		High
	}

	public static PropertyChangedEventArgs PCEA_MainYAxisMaximum = new PropertyChangedEventArgs("MainYAxisMaximum");

	public static PropertyChangedEventArgs PCEA_SecondaryYAxisMaximum = new PropertyChangedEventArgs("SecondaryYAxisMaximum");

	public static PropertyChangedEventArgs PCEA_MainYAxisMinimum = new PropertyChangedEventArgs("MainYAxisMinimum");

	public static PropertyChangedEventArgs PCEA_SecondaryYAxisMinimum = new PropertyChangedEventArgs("SecondaryYAxisMinimum");

	public static PropertyChangedEventArgs PCEA_LastChangedFloatValue = new PropertyChangedEventArgs("LastChangedFloatValue");

	public static PropertyChangedEventArgs PCEA_ActualMinFloatValue = new PropertyChangedEventArgs("ActualMinFloatValue");

	public static PropertyChangedEventArgs PCEA_ActualMaxFloatValue = new PropertyChangedEventArgs("ActualMaxFloatValue");

	public static PropertyChangedEventArgs PCEA_AvgText = new PropertyChangedEventArgs("AvgText");

	public static PropertyChangedEventArgs PCEA_MinText = new PropertyChangedEventArgs("MinText");

	public static PropertyChangedEventArgs PCEA_MaxText = new PropertyChangedEventArgs("MaxText");

	public static PropertyChangedEventArgs PCEA_MainYAxisUnits = new PropertyChangedEventArgs("MainYAxisUnits");

	public static PropertyChangedEventArgs PCEA_SecondaryUnits = new PropertyChangedEventArgs("SecondaryUnits");

	public static PropertyChangedEventArgs PCEA_AgregateMaximum = new PropertyChangedEventArgs("AgregateMaximum");

	public static PropertyChangedEventArgs PCEA_AgregateMinimum = new PropertyChangedEventArgs("AgregateMinimum");

	public static PropertyChangedEventArgs PCEA_ChartLines = new PropertyChangedEventArgs("ChartLines");

	public static PropertyChangedEventArgs PCEA_EffectiveBackgroundColor = new PropertyChangedEventArgs("EffectiveBackgroundColor");

	private readonly DashboardItemViewModelMode _mode;

	private readonly DashboardItem _item;

	private SoundStates _soundState;

	private double _aggregateFloatValue = double.NaN;

	private ValueColorState _valueColorCurrentState;

	private bool _isSelected;

	private string _MainYAxisUnits = "";

	private string _AdditionalYAxisUnits = "";

	public DashboardItemViewModelMode Mode => _mode;

	public bool IsCarPlayMode => _mode == DashboardItemViewModelMode.CarPlay;

	public ObservableCollection<LiveDataChartModelV2> LiveDataModels { get; private set; }

	public LiveDataChartModelV2 FirstLiveDataModel
	{
		get
		{
			if (LiveDataModels.Count > 0)
			{
				return LiveDataModels[0];
			}
			return null;
		}
	}

	public DashboardItemTypes ItemType
	{
		get
		{
			return _item.ItemType;
		}
		set
		{
			if (_item.ItemType == value)
			{
				return;
			}
			_item.ItemType = value;
			OnPropertyChanged("ItemType");
			if ((uint)(value - 2) > 3u)
			{
				while (LiveDataModels.Count > 1)
				{
					LiveDataModels.RemoveAt(1);
				}
			}
		}
	}

	public double Maximum
	{
		get
		{
			return _item.Maximum;
		}
		set
		{
			if (_item.Maximum != value)
			{
				_item.Maximum = value;
				OnPropertyChanged("Maximum");
				OnPropertyChanged(PCEA_MainYAxisMaximum);
				OnPropertyChanged(PCEA_SecondaryYAxisMaximum);
			}
		}
	}

	public double Minimum
	{
		get
		{
			return _item.Minimum;
		}
		set
		{
			if (_item.Minimum != value)
			{
				_item.Minimum = value;
				OnPropertyChanged("Minimum");
				OnPropertyChanged(PCEA_MainYAxisMinimum);
				OnPropertyChanged(PCEA_SecondaryYAxisMinimum);
			}
		}
	}

	public string CustomName
	{
		get
		{
			return _item.CustomName;
		}
		set
		{
			if (_item.CustomName != value)
			{
				_item.CustomName = value;
				OnPropertyChanged("CustomName");
				OnPropertyChanged("Title");
			}
		}
	}

	public bool OverrideName
	{
		get
		{
			return _item.OverrideName;
		}
		set
		{
			if (_item.OverrideName != value)
			{
				_item.OverrideName = value;
				OnPropertyChanged("OverrideName");
				OnPropertyChanged("Title");
			}
		}
	}

	public bool UseCustomMinMax
	{
		get
		{
			return _item.UseCustomMinMax;
		}
		set
		{
			if (_item.UseCustomMinMax != value)
			{
				_item.UseCustomMinMax = value;
				OnPropertyChanged("UseCustomMinMax");
				NotifyChartSeriesRelatedPropertiesChanged();
			}
		}
	}

	public bool ShowValue
	{
		get
		{
			return _item.ShowValue;
		}
		set
		{
			if (_item.ShowValue != value)
			{
				_item.ShowValue = value;
				OnPropertyChanged("ShowValue");
			}
		}
	}

	public bool PlaySoundHigh
	{
		get
		{
			return _item.PlaySoundHigh;
		}
		set
		{
			if (_item.PlaySoundHigh != value)
			{
				_item.PlaySoundHigh = value;
				OnPropertyChanged("PlaySoundHigh");
			}
		}
	}

	public string SoundNameHigh
	{
		get
		{
			return _item.SoundNameHigh;
		}
		set
		{
			if (_item.SoundNameHigh != value)
			{
				_item.SoundNameHigh = value;
				OnPropertyChanged("SoundNameHigh");
			}
		}
	}

	public double SoundStartHigh
	{
		get
		{
			return _item.SoundStart;
		}
		set
		{
			if (_item.SoundStart != value)
			{
				_item.SoundStart = value;
				OnPropertyChanged("SoundStartHigh");
			}
		}
	}

	public bool PlaySoundLow
	{
		get
		{
			return _item.PlaySoundLow;
		}
		set
		{
			if (_item.PlaySoundLow != value)
			{
				_item.PlaySoundLow = value;
				OnPropertyChanged("PlaySoundLow");
			}
		}
	}

	public string SoundNameLow
	{
		get
		{
			return _item.SoundNameLow;
		}
		set
		{
			if (_item.SoundNameLow != value)
			{
				_item.SoundNameLow = value;
				OnPropertyChanged("SoundNameLow");
			}
		}
	}

	public double SoundStartLow
	{
		get
		{
			return _item.SoundStartLow;
		}
		set
		{
			if (_item.SoundStartLow != value)
			{
				_item.SoundStartLow = value;
				OnPropertyChanged("SoundStartLow");
			}
		}
	}

	public bool ShowGradientBackground
	{
		get
		{
			return _item.ShowGradientBackground;
		}
		set
		{
			if (_item.ShowGradientBackground != value)
			{
				_item.ShowGradientBackground = value;
				OnPropertyChanged("ShowGradientBackground");
			}
		}
	}

	public double FrameSize
	{
		get
		{
			return _item.FrameSize;
		}
		set
		{
			if (_item.FrameSize != value)
			{
				_item.FrameSize = value;
				OnPropertyChanged("FrameSize");
			}
		}
	}

	public Color BackgroundColor
	{
		get
		{
			return _item.BackgroundColor;
		}
		set
		{
			if (_item.BackgroundColor != value)
			{
				_item.BackgroundColor = value;
				OnPropertyChanged("BackgroundColor");
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			}
		}
	}

	public Color FrameColor
	{
		get
		{
			return _item.FrameColor;
		}
		set
		{
			if (_item.FrameColor != value)
			{
				_item.FrameColor = value;
				OnPropertyChanged("FrameColor");
			}
		}
	}

	public Color TitleTextColor
	{
		get
		{
			return _item.TitleTextColor;
		}
		set
		{
			if (_item.TitleTextColor != value)
			{
				_item.TitleTextColor = value;
				OnPropertyChanged("TitleTextColor");
				OnPropertyChanged("IsTitleVisible");
				OnPropertyChanged("IsTitleVisibleOnTop");
				OnPropertyChanged("IsTitleVisibleOnTopOrInside");
				OnPropertyChanged("IsTitleVisibleBottom");
				OnPropertyChanged("IsTitleVisibleInside");
			}
		}
	}

	public double TitleFontSize
	{
		get
		{
			return _item.TitleFontSize;
		}
		set
		{
			if (_item.TitleFontSize != value)
			{
				_item.TitleFontSize = value;
				OnPropertyChanged("TitleFontSize");
				OnPropertyChanged("IsTitleVisible");
				OnPropertyChanged("IsTitleVisibleOnTop");
				OnPropertyChanged("IsTitleVisibleOnTopOrInside");
				OnPropertyChanged("IsTitleVisibleBottom");
				OnPropertyChanged("IsTitleVisibleInside");
			}
		}
	}

	public Color ValueNormalTextColor
	{
		get
		{
			return _item.ValueNormalTextColor;
		}
		set
		{
			if (_item.ValueNormalTextColor != value)
			{
				_item.ValueNormalTextColor = value;
				OnPropertyChanged("ValueNormalTextColor");
				UpdateValueColor(force: true);
			}
		}
	}

	public double ValueFontSize
	{
		get
		{
			return _item.ValueFontSize;
		}
		set
		{
			if (_item.ValueFontSize != value)
			{
				_item.ValueFontSize = value;
				OnPropertyChanged("ValueFontSize");
				OnPropertyChanged("IsValueVisible");
			}
		}
	}

	public Color UnitsTextColor
	{
		get
		{
			return _item.UnitsTextColor;
		}
		set
		{
			if (_item.UnitsTextColor != value)
			{
				_item.UnitsTextColor = value;
				OnPropertyChanged("UnitsTextColor");
				OnPropertyChanged("IsUnitsVisible");
			}
		}
	}

	public double UnitsFontSize
	{
		get
		{
			return _item.UnitsFontSize;
		}
		set
		{
			if (_item.UnitsFontSize != value)
			{
				_item.UnitsFontSize = value;
				OnPropertyChanged("UnitsFontSize");
				OnPropertyChanged("IsUnitsVisible");
			}
		}
	}

	public double GaugeLabelFontSize
	{
		get
		{
			return _item.GaugeLabelFontSize;
		}
		set
		{
			if (_item.GaugeLabelFontSize != value)
			{
				_item.GaugeLabelFontSize = value;
				OnPropertyChanged("GaugeLabelFontSize");
			}
		}
	}

	public Color GaugeLabelColor
	{
		get
		{
			return _item.GaugeLabelColor;
		}
		set
		{
			if (_item.GaugeLabelColor != value)
			{
				_item.GaugeLabelColor = value;
				OnPropertyChanged("GaugeLabelColor");
			}
		}
	}

	public Color GaugeRimColor
	{
		get
		{
			return _item.GaugeRimColor;
		}
		set
		{
			if (_item.GaugeRimColor != value)
			{
				_item.GaugeRimColor = value;
				OnPropertyChanged("GaugeRimColor");
			}
		}
	}

	public Color GaugeTickColor
	{
		get
		{
			return _item.GaugeTickColor;
		}
		set
		{
			if (_item.GaugeTickColor != value)
			{
				_item.GaugeTickColor = value;
				OnPropertyChanged("GaugeTickColor");
			}
		}
	}

	public Color LowWarningValueColor
	{
		get
		{
			return _item.LowWarningValueColor;
		}
		set
		{
			if (_item.LowWarningValueColor != value)
			{
				_item.LowWarningValueColor = value;
				OnPropertyChanged("LowWarningValueColor");
				UpdateValueColor(force: true);
			}
		}
	}

	public bool LowWarningValueChangeColor
	{
		get
		{
			return _item.LowWarningValueChangeColor;
		}
		set
		{
			if (_item.LowWarningValueChangeColor != value)
			{
				_item.LowWarningValueChangeColor = value;
				OnPropertyChanged("LowWarningValueChangeColor");
				UpdateValueColor(force: true);
			}
		}
	}

	public bool LowWarningBackgroundChangeColor
	{
		get
		{
			return _item.LowWarningBackgroundChangeColor;
		}
		set
		{
			if (_item.LowWarningBackgroundChangeColor != value)
			{
				_item.LowWarningBackgroundChangeColor = value;
				OnPropertyChanged("LowWarningBackgroundChangeColor");
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
				UpdateValueColor(force: true);
			}
		}
	}

	public double LowWarningValueStart
	{
		get
		{
			return _item.LowWarningValueStart;
		}
		set
		{
			if (_item.LowWarningValueStart != value)
			{
				_item.LowWarningValueStart = value;
				OnPropertyChanged("LowWarningValueStart");
				UpdateValueColor(force: true);
			}
		}
	}

	public double LowWarningBackgroundStart
	{
		get
		{
			return _item.LowWarningBackgroundStart;
		}
		set
		{
			if (_item.LowWarningBackgroundStart != value)
			{
				_item.LowWarningBackgroundStart = value;
				OnPropertyChanged("LowWarningBackgroundStart");
				UpdateValueColor(force: true);
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			}
		}
	}

	public Color HighWarningValueColor
	{
		get
		{
			return _item.HighWarningValueColor;
		}
		set
		{
			if (_item.HighWarningValueColor != value)
			{
				_item.HighWarningValueColor = value;
				OnPropertyChanged("HighWarningValueColor");
				UpdateValueColor(force: true);
			}
		}
	}

	public bool HighWarningValueChangeColor
	{
		get
		{
			return _item.HighWarningValueChangeColor;
		}
		set
		{
			if (_item.HighWarningValueChangeColor != value)
			{
				_item.HighWarningValueChangeColor = value;
				OnPropertyChanged("HighWarningValueChangeColor");
				UpdateValueColor(force: true);
			}
		}
	}

	public bool HighWarningBackgroundChangeColor
	{
		get
		{
			return _item.HighWarningBackgroundChangeColor;
		}
		set
		{
			if (_item.HighWarningBackgroundChangeColor != value)
			{
				_item.HighWarningBackgroundChangeColor = value;
				OnPropertyChanged("HighWarningBackgroundChangeColor");
				UpdateValueColor(force: true);
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			}
		}
	}

	public double HighWarningValueStart
	{
		get
		{
			return _item.HighWarningValueStart;
		}
		set
		{
			if (_item.HighWarningValueStart != value)
			{
				_item.HighWarningValueStart = value;
				OnPropertyChanged("HighWarningValueStart");
				UpdateValueColor(force: true);
			}
		}
	}

	public double HighWarningBackgroundStart
	{
		get
		{
			return _item.HighWarningBackgroundStart;
		}
		set
		{
			if (_item.HighWarningBackgroundStart != value)
			{
				_item.HighWarningBackgroundStart = value;
				OnPropertyChanged("HighWarningBackgroundStart");
				UpdateValueColor(force: true);
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			}
		}
	}

	public Color LowWarningBackgroundColor
	{
		get
		{
			return _item.LowWarningBackgroundColor;
		}
		set
		{
			if (_item.LowWarningBackgroundColor != value)
			{
				_item.LowWarningBackgroundColor = value;
				OnPropertyChanged("LowWarningBackgroundColor");
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			}
		}
	}

	public Color HighWarningBackgroundColor
	{
		get
		{
			return _item.HighWarningBackgroundColor;
		}
		set
		{
			if (_item.HighWarningBackgroundColor != value)
			{
				_item.HighWarningBackgroundColor = value;
				OnPropertyChanged("HighWarningBackgroundColor");
				OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			}
		}
	}

	public double PositionX
	{
		get
		{
			return _item.PositionX;
		}
		set
		{
			if (_item.PositionX != value)
			{
				_item.PositionX = value;
				OnPropertyChanged("PositionX");
			}
		}
	}

	public double PositionY
	{
		get
		{
			return _item.PositionY;
		}
		set
		{
			if (_item.PositionY != value)
			{
				_item.PositionY = value;
				OnPropertyChanged("PositionY");
			}
		}
	}

	public double DesiredWidth
	{
		get
		{
			return _item.DesiredWidth;
		}
		set
		{
			if (_item.DesiredWidth != value)
			{
				_item.DesiredWidth = value;
				OnPropertyChanged("DesiredWidth");
			}
		}
	}

	public double DesiredHeight
	{
		get
		{
			return _item.DesiredHeight;
		}
		set
		{
			if (_item.DesiredHeight != value)
			{
				_item.DesiredHeight = value;
				OnPropertyChanged("DesiredHeight");
			}
		}
	}

	public double LinearScaleSize
	{
		get
		{
			return _item.LinearScaleSize;
		}
		set
		{
			if (_item.LinearScaleSize != value)
			{
				_item.LinearScaleSize = value;
				OnPropertyChanged("LinearScaleSize");
			}
		}
	}

	public LinearGaugeIndicatorStyle LinearGaugeIndicatorStyle
	{
		get
		{
			return _item.LinearGaugeIndicatorStyle;
		}
		set
		{
			if (_item.LinearGaugeIndicatorStyle != value)
			{
				_item.LinearGaugeIndicatorStyle = value;
				OnPropertyChanged("LinearGaugeIndicatorStyle");
			}
		}
	}

	public double LinearLineIndicatorThickness
	{
		get
		{
			return _item.LinearLineIndicatorThickness;
		}
		set
		{
			if (_item.LinearLineIndicatorThickness != value)
			{
				_item.LinearLineIndicatorThickness = value;
				OnPropertyChanged("LinearLineIndicatorThickness");
			}
		}
	}

	public int ValueFormat
	{
		get
		{
			return _item.ValueFormat;
		}
		set
		{
			if (_item.ValueFormat == value)
			{
				return;
			}
			_item.ValueFormat = value;
			OnPropertyChanged("ValueFormat");
			foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
			{
				liveDataModel.DoubleFormatIdx = value;
			}
		}
	}

	public Color GaugeKnobColor
	{
		get
		{
			return _item.GaugeKnobColor;
		}
		set
		{
			if (_item.GaugeKnobColor != value)
			{
				_item.GaugeKnobColor = value;
				OnPropertyChanged("GaugeKnobColor");
			}
		}
	}

	public bool LinearOrientationHorizontal
	{
		get
		{
			return _item.LinearOrientationHorizontal;
		}
		set
		{
			if (_item.LinearOrientationHorizontal != value)
			{
				_item.LinearOrientationHorizontal = value;
				OnPropertyChanged("LinearOrientationHorizontal");
			}
		}
	}

	public int SegmentCount
	{
		get
		{
			return _item.SegmentCount;
		}
		set
		{
			if (_item.SegmentCount != value)
			{
				_item.SegmentCount = value;
				OnPropertyChanged("SegmentCount");
			}
		}
	}

	public double CustomInterval
	{
		get
		{
			return _item.CustomInterval;
		}
		set
		{
			if (_item.CustomInterval != value)
			{
				_item.CustomInterval = value;
				OnPropertyChanged("CustomInterval");
			}
		}
	}

	public bool UseCustomInterval
	{
		get
		{
			return _item.UseCustomInterval;
		}
		set
		{
			if (_item.UseCustomInterval != value)
			{
				_item.UseCustomInterval = value;
				OnPropertyChanged("UseCustomInterval");
				OnPropertyChanged("CustomInterval");
			}
		}
	}

	public double CornerRadius
	{
		get
		{
			return _item.CornerRadius;
		}
		set
		{
			if (_item.CornerRadius != value)
			{
				_item.CornerRadius = value;
				OnPropertyChanged("CornerRadius");
			}
		}
	}

	public double MinMaxAvgFontSize
	{
		get
		{
			return _item.MinMaxAvgFontSize;
		}
		set
		{
			if (_item.MinMaxAvgFontSize != value)
			{
				_item.MinMaxAvgFontSize = value;
				OnPropertyChanged("MinMaxAvgFontSize");
			}
		}
	}

	public bool ShowMinMax
	{
		get
		{
			return _item.ShowMinMax;
		}
		set
		{
			if (_item.ShowMinMax != value)
			{
				_item.ShowMinMax = value;
				OnPropertyChanged("ShowMinMax");
				OnPropertyChanged(PCEA_MinText);
				OnPropertyChanged(PCEA_MaxText);
			}
		}
	}

	public bool ShowAvg
	{
		get
		{
			return _item.ShowAvg;
		}
		set
		{
			if (_item.ShowAvg != value)
			{
				_item.ShowAvg = value;
				OnPropertyChanged("ShowAvg");
				OnPropertyChanged(PCEA_AvgText);
			}
		}
	}

	public Color MinMaxAvgColor
	{
		get
		{
			return _item.MinMaxAvgColor;
		}
		set
		{
			if (_item.MinMaxAvgColor != value)
			{
				_item.MinMaxAvgColor = value;
				OnPropertyChanged("MinMaxAvgColor");
			}
		}
	}

	public bool SetMinMaxAvgOnlyVisibleArea
	{
		get
		{
			return _item.SetMinMaxAvgOnlyVisibleArea;
		}
		set
		{
			if (_item.SetMinMaxAvgOnlyVisibleArea != value)
			{
				_item.SetMinMaxAvgOnlyVisibleArea = value;
				OnPropertyChanged("SetMinMaxAvgOnlyVisibleArea");
			}
		}
	}

	public Color GradientColor1
	{
		get
		{
			return _item.GradientColor1;
		}
		set
		{
			if (_item.GradientColor1 != value)
			{
				_item.GradientColor1 = value;
				OnPropertyChanged("GradientColor1");
			}
		}
	}

	public Color GradientColor2
	{
		get
		{
			return _item.GradientColor2;
		}
		set
		{
			if (_item.GradientColor2 != value)
			{
				_item.GradientColor2 = value;
				OnPropertyChanged("GradientColor2");
			}
		}
	}

	public double GradientOffsetPoint1
	{
		get
		{
			return _item.GradientOffsetPoint1;
		}
		set
		{
			if (_item.GradientOffsetPoint1 != value)
			{
				_item.GradientOffsetPoint1 = value;
				OnPropertyChanged("GradientOffsetPoint1");
			}
		}
	}

	public double GradientOffsetPoint2
	{
		get
		{
			return _item.GradientOffsetPoint2;
		}
		set
		{
			if (_item.GradientOffsetPoint2 != value)
			{
				_item.GradientOffsetPoint2 = value;
				OnPropertyChanged("GradientOffsetPoint2");
			}
		}
	}

	public Point GradientStartPoint
	{
		get
		{
			return _item.GradientStartPoint;
		}
		set
		{
			if (_item.GradientStartPoint != value)
			{
				_item.GradientStartPoint = value;
				OnPropertyChanged("GradientStartPoint");
			}
		}
	}

	public Point GradientEndPoint
	{
		get
		{
			return _item.GradientEndPoint;
		}
		set
		{
			if (_item.GradientEndPoint != value)
			{
				_item.GradientEndPoint = value;
				OnPropertyChanged("GradientEndPoint");
			}
		}
	}

	public bool IsGradientRadial
	{
		get
		{
			return _item.GradientRadial;
		}
		set
		{
			if (_item.GradientRadial != value)
			{
				_item.GradientRadial = value;
				OnPropertyChanged("IsGradientRadial");
			}
		}
	}

	public double GradientRadialRadius
	{
		get
		{
			return _item.GradientRadialRadius;
		}
		set
		{
			if (_item.GradientRadialRadius != value)
			{
				_item.GradientRadialRadius = value;
				OnPropertyChanged("GradientRadialRadius");
			}
		}
	}

	public double CiruclarGaugePointerWidth
	{
		get
		{
			return _item.CiruclarGaugePointerWidth;
		}
		set
		{
			if (_item.CiruclarGaugePointerWidth != value)
			{
				_item.CiruclarGaugePointerWidth = value;
				OnPropertyChanged("CiruclarGaugePointerWidth");
			}
		}
	}

	public double CiruclarGaugeRimWidth
	{
		get
		{
			return _item.CiruclarGaugeRimWidth;
		}
		set
		{
			if (_item.CiruclarGaugeRimWidth != value)
			{
				_item.CiruclarGaugeRimWidth = value;
				OnPropertyChanged("CiruclarGaugeRimWidth");
			}
		}
	}

	public double GaugeTickLength
	{
		get
		{
			return _item.GaugeTickLength;
		}
		set
		{
			if (_item.GaugeTickLength != value)
			{
				_item.GaugeTickLength = value;
				OnPropertyChanged("GaugeTickLength");
			}
		}
	}

	public double GaugeTickThickness
	{
		get
		{
			return _item.GaugeTickThickness;
		}
		set
		{
			if (_item.GaugeTickThickness != value)
			{
				_item.GaugeTickThickness = value;
				OnPropertyChanged("GaugeTickThickness");
			}
		}
	}

	public double GaugeLabelGapFactor
	{
		get
		{
			return _item.GaugeLabelGapFactor;
		}
		set
		{
			if (_item.GaugeLabelGapFactor != value)
			{
				_item.GaugeLabelGapFactor = value;
				OnPropertyChanged("GaugeLabelGapFactor");
			}
		}
	}

	public double GaugeRangesThickness
	{
		get
		{
			return _item.GaugeRangesThickness;
		}
		set
		{
			if (_item.GaugeRangesThickness != value)
			{
				_item.GaugeRangesThickness = value;
				OnPropertyChanged("GaugeRangesThickness");
			}
		}
	}

	public bool GaugeBlueRangeVisible
	{
		get
		{
			return _item.GaugeBlueRangeVisible;
		}
		set
		{
			if (_item.GaugeBlueRangeVisible != value)
			{
				_item.GaugeBlueRangeVisible = value;
				OnPropertyChanged("GaugeBlueRangeVisible");
				OnPropertyChanged("GaugeAnyRangeEnabled");
			}
		}
	}

	public Color GaugeBlueRangeColor
	{
		get
		{
			return _item.GaugeBlueLineColor;
		}
		set
		{
			if (_item.GaugeBlueLineColor != value)
			{
				_item.GaugeBlueLineColor = value;
				OnPropertyChanged("GaugeBlueRangeColor");
			}
		}
	}

	public double GaugeBlueRangeStartValue
	{
		get
		{
			return _item.GaugeBlueRangeStartValue;
		}
		set
		{
			if (_item.GaugeBlueRangeStartValue != value)
			{
				_item.GaugeBlueRangeStartValue = value;
				OnPropertyChanged("GaugeBlueRangeStartValue");
			}
		}
	}

	public double GaugeBlueRangeEndValue
	{
		get
		{
			return _item.GaugeBlueRangeEndValue;
		}
		set
		{
			if (_item.GaugeBlueRangeEndValue != value)
			{
				_item.GaugeBlueRangeEndValue = value;
				OnPropertyChanged("GaugeBlueRangeEndValue");
			}
		}
	}

	public bool GaugeGreenRangeVisible
	{
		get
		{
			return _item.GaugeGreenRangeVisible;
		}
		set
		{
			if (_item.GaugeGreenRangeVisible != value)
			{
				_item.GaugeGreenRangeVisible = value;
				OnPropertyChanged("GaugeGreenRangeVisible");
				OnPropertyChanged("GaugeAnyRangeEnabled");
			}
		}
	}

	public Color GaugeGreenRangeColor
	{
		get
		{
			return _item.GaugeGreenRangeColor;
		}
		set
		{
			if (_item.GaugeGreenRangeColor != value)
			{
				_item.GaugeGreenRangeColor = value;
				OnPropertyChanged("GaugeGreenRangeColor");
			}
		}
	}

	public double GaugeGreenRangeStartValue
	{
		get
		{
			return _item.GaugeGreenRangeStartValue;
		}
		set
		{
			if (_item.GaugeGreenRangeStartValue != value)
			{
				_item.GaugeGreenRangeStartValue = value;
				OnPropertyChanged("GaugeGreenRangeStartValue");
			}
		}
	}

	public double GaugeGreenRangeEndValue
	{
		get
		{
			return _item.GaugeGreenRangeEndValue;
		}
		set
		{
			if (_item.GaugeGreenRangeEndValue != value)
			{
				_item.GaugeGreenRangeEndValue = value;
				OnPropertyChanged("GaugeGreenRangeEndValue");
			}
		}
	}

	public bool GaugeRedRangeVisible
	{
		get
		{
			return _item.GaugeRedRangeVisible;
		}
		set
		{
			if (_item.GaugeRedRangeVisible != value)
			{
				_item.GaugeRedRangeVisible = value;
				OnPropertyChanged("GaugeRedRangeVisible");
				OnPropertyChanged("GaugeAnyRangeEnabled");
			}
		}
	}

	public Color GaugeRedRangeColor
	{
		get
		{
			return _item.GaugeRedRangeColor;
		}
		set
		{
			if (_item.GaugeRedRangeColor != value)
			{
				_item.GaugeRedRangeColor = value;
				OnPropertyChanged("GaugeRedRangeColor");
			}
		}
	}

	public double GaugeRedRangeStartValue
	{
		get
		{
			return _item.GaugeRedRangeStartValue;
		}
		set
		{
			if (_item.GaugeRedRangeStartValue != value)
			{
				_item.GaugeRedRangeStartValue = value;
				OnPropertyChanged("GaugeRedRangeStartValue");
			}
		}
	}

	public double GaugeRedRangeEndValue
	{
		get
		{
			return _item.GaugeRedRangeEndValue;
		}
		set
		{
			if (_item.GaugeRedRangeEndValue != value)
			{
				_item.GaugeRedRangeEndValue = value;
				OnPropertyChanged("GaugeRedRangeEndValue");
			}
		}
	}

	public bool ShowMinMaxPointers
	{
		get
		{
			return _item.ShowMinMaxPointers;
		}
		set
		{
			if (_item.ShowMinMaxPointers != value)
			{
				_item.ShowMinMaxPointers = value;
				OnPropertyChanged("ShowMinMaxPointers");
			}
		}
	}

	public Color MinMaxPointersColor
	{
		get
		{
			return _item.MinMaxPointersColor;
		}
		set
		{
			if (_item.MinMaxPointersColor != value)
			{
				_item.MinMaxPointersColor = value;
				OnPropertyChanged("MinMaxPointersColor");
			}
		}
	}

	public ChartItemTypes ChartItemType
	{
		get
		{
			return _item.ChartItemType;
		}
		set
		{
			if (_item.ChartItemType != value)
			{
				_item.ChartItemType = value;
				OnPropertyChanged("ChartItemType");
			}
		}
	}

	public int LiveDataShowTime
	{
		get
		{
			return _item.LiveDataShowTime;
		}
		set
		{
			if (_item.LiveDataShowTime == value)
			{
				return;
			}
			_item.LiveDataShowTime = value;
			foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
			{
				liveDataModel.LiveDataShowTime = value;
			}
			OnPropertyChanged("LiveDataShowTime");
		}
	}

	public bool ChartValuePositionCenter
	{
		get
		{
			return _item.ChartValuePositionCenter;
		}
		set
		{
			if (_item.ChartValuePositionCenter != value)
			{
				_item.ChartValuePositionCenter = value;
				OnPropertyChanged("ShowSingleChartValueNotCenter");
				OnPropertyChanged("ShowMultiChartValueNotCenter");
				OnPropertyChanged("ShowSingleChartValueCenter");
				OnPropertyChanged("ShowMultiChartValueCenter");
				OnPropertyChanged("ChartValuePositionCenter");
			}
		}
	}

	public int ChartLineWidth
	{
		get
		{
			return _item.ChartLineWidth;
		}
		set
		{
			if (_item.ChartLineWidth != value)
			{
				_item.ChartLineWidth = value;
				OnPropertyChanged("ChartLineWidth");
				UpdateChartLines();
			}
		}
	}

	public double ChartGridLinesThickness
	{
		get
		{
			return _item.ChartGridLinesThickness;
		}
		set
		{
			if (_item.ChartGridLinesThickness != value)
			{
				_item.ChartGridLinesThickness = value;
				OnPropertyChanged("ChartGridLinesThickness");
				UpdateChartLines();
			}
		}
	}

	public double ChartAxisLineThickness
	{
		get
		{
			return _item.ChartAxisLineThickness;
		}
		set
		{
			if (_item.ChartAxisLineThickness != value)
			{
				_item.ChartAxisLineThickness = value;
				OnPropertyChanged("ChartAxisLineThickness");
				UpdateChartLines();
			}
		}
	}

	public Color ChartGridLinesColor
	{
		get
		{
			return _item.ChartGridLinesColor;
		}
		set
		{
			if (_item.ChartGridLinesColor != value)
			{
				_item.ChartGridLinesColor = value;
				OnPropertyChanged("ChartGridLinesColor");
			}
		}
	}

	public Color ChartAxisLinesColor
	{
		get
		{
			return _item.ChartAxisLinesColor;
		}
		set
		{
			if (_item.ChartAxisLinesColor != value)
			{
				_item.ChartAxisLinesColor = value;
				OnPropertyChanged("ChartAxisLinesColor");
			}
		}
	}

	public GaugeShapeType GaugeShapeType
	{
		get
		{
			return _item.GaugeShapeType;
		}
		set
		{
			if (_item.GaugeShapeType != value)
			{
				_item.GaugeShapeType = value;
				OnPropertyChanged("GaugeShapeType");
			}
		}
	}

	public GaugeNeedleStyle GaugeNeedleStyle
	{
		get
		{
			return _item.GaugeNeedleStyle;
		}
		set
		{
			if (_item.GaugeNeedleStyle != value)
			{
				_item.GaugeNeedleStyle = value;
				OnPropertyChanged("GaugeNeedleStyle");
			}
		}
	}

	public double GaugeNeedleKnobWidthRatio
	{
		get
		{
			return _item.GaugeNeedleKnobWidthRatio;
		}
		set
		{
			if (_item.GaugeNeedleKnobWidthRatio != value)
			{
				_item.GaugeNeedleKnobWidthRatio = value;
				OnPropertyChanged("GaugeNeedleKnobWidthRatio");
			}
		}
	}

	public double AnimationSpeedMs
	{
		get
		{
			double num = _item.AnimationSpeedMs;
			if (double.IsFinite(num) || num < 100.0)
			{
				num = 100.0;
			}
			return num;
		}
		set
		{
			if (_item.AnimationSpeedMs != value)
			{
				_item.AnimationSpeedMs = value;
				OnPropertyChanged("AnimationSpeedMs");
			}
		}
	}

	public bool AnimateNeedle
	{
		get
		{
			return SharedSettings.Current.DashboardCircularGaugeAnimation;
		}
		set
		{
			if (_item.AnimateNeedle != value)
			{
				_item.AnimateNeedle = value;
				OnPropertyChanged("AnimateNeedle");
			}
		}
	}

	public Color MultichartSharedColor
	{
		get
		{
			return _item.MultichartSharedColor;
		}
		set
		{
			if (_item.MultichartSharedColor != value)
			{
				_item.MultichartSharedColor = value;
				OnPropertyChanged("MultichartSharedColor");
			}
		}
	}

	public bool MultichartUseSharedColor
	{
		get
		{
			return _item.MultichartUseSharedColor;
		}
		set
		{
			if (_item.MultichartUseSharedColor != value)
			{
				_item.MultichartUseSharedColor = value;
				OnPropertyChanged("MultichartUseSharedColor");
			}
		}
	}

	public ShadersCollection GaugeRimShader
	{
		get
		{
			return _item.GaugeRimShader;
		}
		set
		{
			if (_item.GaugeRimShader != value)
			{
				_item.GaugeRimShader = value;
				OnPropertyChanged("GaugeRimShader");
			}
		}
	}

	public ShadersCollection GaugeNeedleShader
	{
		get
		{
			return _item.GaugeNeedleShader;
		}
		set
		{
			if (_item.GaugeNeedleShader != value)
			{
				_item.GaugeNeedleShader = value;
				OnPropertyChanged("GaugeNeedleShader");
			}
		}
	}

	public ShadersCollection GaugeInnerBackgroundShader
	{
		get
		{
			return _item.GaugeInnerBackgroundShader;
		}
		set
		{
			if (_item.GaugeInnerBackgroundShader != value)
			{
				_item.GaugeInnerBackgroundShader = value;
				OnPropertyChanged("GaugeInnerBackgroundShader");
			}
		}
	}

	public Color GaugeInnerBackgroundColor
	{
		get
		{
			return _item.GaugeInnerBackgroundColor;
		}
		set
		{
			if (_item.GaugeInnerBackgroundColor != value)
			{
				_item.GaugeInnerBackgroundColor = value;
				OnPropertyChanged("GaugeInnerBackgroundColor");
			}
		}
	}

	public ShadersCollection GaugeKnobShader
	{
		get
		{
			return _item.GaugeKnobShader;
		}
		set
		{
			if (_item.GaugeKnobShader != value)
			{
				_item.GaugeKnobShader = value;
				OnPropertyChanged("GaugeKnobShader");
			}
		}
	}

	public DashboardItemTitlePositions DashboardItemTitlePosition
	{
		get
		{
			return _item.DashboardItemTitlePosition;
		}
		set
		{
			if (_item.DashboardItemTitlePosition != value)
			{
				_item.DashboardItemTitlePosition = value;
				OnPropertyChanged("DashboardItemTitlePosition");
				OnPropertyChanged("IsTitleVisibleOnTop");
				OnPropertyChanged("IsTitleVisibleOnTopOrInside");
				OnPropertyChanged("IsTitleVisibleBottom");
				OnPropertyChanged("IsTitleVisibleInside");
			}
		}
	}

	public double ProgressFillWithPointerLength
	{
		get
		{
			return _item.ProgressFillWithPointerLength;
		}
		set
		{
			if (_item.ProgressFillWithPointerLength != value)
			{
				_item.ProgressFillWithPointerLength = value;
				OnPropertyChanged("ProgressFillWithPointerLength");
			}
		}
	}

	public FontAttributes ValueFontAttributes
	{
		get
		{
			return _item.ValueFontAttributes;
		}
		set
		{
			if (_item.ValueFontAttributes != value)
			{
				_item.ValueFontAttributes = value;
				OnPropertyChanged("ValueFontAttributes");
				OnPropertyChanged("ValueFontAttributesBold");
				OnPropertyChanged("ValueFontAttributesItalic");
			}
		}
	}

	public bool ValueFontAttributesBold
	{
		get
		{
			return ValueFontAttributes.HasFlag(FontAttributes.Bold);
		}
		set
		{
			if (value)
			{
				ValueFontAttributes |= FontAttributes.Bold;
			}
			else
			{
				ValueFontAttributes &= ~FontAttributes.Bold;
			}
			OnPropertyChanged("ValueFontAttributesBold");
		}
	}

	public bool ValueFontAttributesItalic
	{
		get
		{
			return ValueFontAttributes.HasFlag(FontAttributes.Italic);
		}
		set
		{
			if (value)
			{
				ValueFontAttributes |= FontAttributes.Italic;
			}
			else
			{
				ValueFontAttributes &= ~FontAttributes.Italic;
			}
			OnPropertyChanged("ValueFontAttributesItalic");
		}
	}

	public FontAttributes TitleFontAttributes
	{
		get
		{
			return _item.TitleFontAttributes;
		}
		set
		{
			if (_item.TitleFontAttributes != value)
			{
				_item.TitleFontAttributes = value;
				OnPropertyChanged("TitleFontAttributes");
				OnPropertyChanged("TitleFontAttributesBold");
				OnPropertyChanged("TitleFontAttributesItalic");
			}
		}
	}

	public bool TitleFontAttributesBold
	{
		get
		{
			return TitleFontAttributes.HasFlag(FontAttributes.Bold);
		}
		set
		{
			if (value)
			{
				TitleFontAttributes |= FontAttributes.Bold;
			}
			else
			{
				TitleFontAttributes &= ~FontAttributes.Bold;
			}
			OnPropertyChanged("TitleFontAttributesBold");
		}
	}

	public bool TitleFontAttributesItalic
	{
		get
		{
			return TitleFontAttributes.HasFlag(FontAttributes.Italic);
		}
		set
		{
			if (value)
			{
				TitleFontAttributes |= FontAttributes.Italic;
			}
			else
			{
				TitleFontAttributes &= ~FontAttributes.Italic;
			}
			OnPropertyChanged("TitleFontAttributesItalic");
		}
	}

	public double GaugeTextXOffset
	{
		get
		{
			return _item.GaugeTextXOffset;
		}
		set
		{
			if (_item.GaugeTextXOffset != value)
			{
				_item.GaugeTextXOffset = value;
				OnPropertyChanged("GaugeTextXOffset");
			}
		}
	}

	public double GaugeTextYOffset
	{
		get
		{
			return _item.GaugeTextYOffset;
		}
		set
		{
			if (_item.GaugeTextYOffset != value)
			{
				_item.GaugeTextYOffset = value;
				OnPropertyChanged("GaugeTextYOffset");
			}
		}
	}

	public FontAttributes UnitsFontAttributes
	{
		get
		{
			return _item.UnitsFontAttributes;
		}
		set
		{
			if (_item.UnitsFontAttributes != value)
			{
				_item.UnitsFontAttributes = value;
				OnPropertyChanged("UnitsFontAttributes");
				OnPropertyChanged("UnitsFontAttributesBold");
				OnPropertyChanged("UnitsFontAttributesItalic");
			}
		}
	}

	public bool UnitsFontAttributesBold
	{
		get
		{
			return UnitsFontAttributes.HasFlag(FontAttributes.Bold);
		}
		set
		{
			if (value)
			{
				UnitsFontAttributes |= FontAttributes.Bold;
			}
			else
			{
				UnitsFontAttributes &= ~FontAttributes.Bold;
			}
			OnPropertyChanged("UnitsFontAttributesBold");
		}
	}

	public bool UnitsFontAttributesItalic
	{
		get
		{
			return UnitsFontAttributes.HasFlag(FontAttributes.Italic);
		}
		set
		{
			if (value)
			{
				UnitsFontAttributes |= FontAttributes.Italic;
			}
			else
			{
				UnitsFontAttributes &= ~FontAttributes.Italic;
			}
			OnPropertyChanged("UnitsFontAttributesItalic");
		}
	}

	public FontNames ValueFontName
	{
		get
		{
			return _item.ValueFontName;
		}
		set
		{
			if (_item.ValueFontName != value)
			{
				_item.ValueFontName = value;
				OnPropertyChanged("ValueFontName");
				OnPropertyChanged("ValueFontFamily");
			}
		}
	}

	public FontNames TitleFontName
	{
		get
		{
			return _item.TitleFontName;
		}
		set
		{
			if (_item.TitleFontName != value)
			{
				_item.TitleFontName = value;
				OnPropertyChanged("TitleFontName");
				OnPropertyChanged("TitleFontFamily");
			}
		}
	}

	public FontNames UnitsFontName
	{
		get
		{
			return _item.UnitsFontName;
		}
		set
		{
			if (_item.UnitsFontName != value)
			{
				_item.UnitsFontName = value;
				OnPropertyChanged("UnitsFontName");
				OnPropertyChanged("UnitsFontFamily");
			}
		}
	}

	public string TitleFontFamily
	{
		get
		{
			switch (TitleFontName)
			{
			case FontNames.LCD:
				return SkiaFonts.LCDFontName;
			case FontNames.Monospace:
				if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
				{
					return "Menlo";
				}
				if (OperatingSystem.IsAndroid())
				{
					return "monospace";
				}
				return null;
			default:
				return null;
			}
		}
	}

	public string UnitsFontFamily
	{
		get
		{
			switch (UnitsFontName)
			{
			case FontNames.LCD:
				return SkiaFonts.LCDFontName;
			case FontNames.Monospace:
				if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
				{
					return "Menlo";
				}
				if (OperatingSystem.IsAndroid())
				{
					return "monospace";
				}
				return null;
			default:
				return null;
			}
		}
	}

	public string ValueFontFamily
	{
		get
		{
			switch (ValueFontName)
			{
			case FontNames.LCD:
				return SkiaFonts.LCDFontName;
			case FontNames.Monospace:
				if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
				{
					return "Menlo";
				}
				if (OperatingSystem.IsAndroid())
				{
					return "monospace";
				}
				return null;
			default:
				return null;
			}
		}
	}

	public int GaugeMinorTicksCount
	{
		get
		{
			return _item.GaugeMinorTicksCount;
		}
		set
		{
			if (_item.GaugeMinorTicksCount != value)
			{
				_item.GaugeMinorTicksCount = value;
				OnPropertyChanged("GaugeMinorTicksCount");
			}
		}
	}

	public bool ListDisplaySeparators
	{
		get
		{
			return _item.ListDisplaySeparators;
		}
		set
		{
			if (_item.ListDisplaySeparators != value)
			{
				_item.ListDisplaySeparators = value;
				OnPropertyChanged("ListDisplaySeparators");
			}
		}
	}

	public Color ListSeparatorColor
	{
		get
		{
			return _item.ListSeparatorColor;
		}
		set
		{
			if (_item.ListSeparatorColor != value)
			{
				_item.ListSeparatorColor = value;
				OnPropertyChanged("ListSeparatorColor");
			}
		}
	}

	public double ListItemFontSize
	{
		get
		{
			return _item.ListItemFontSize;
		}
		set
		{
			if (_item.ListItemFontSize != value)
			{
				_item.ListItemFontSize = value;
				OnPropertyChanged("ListItemFontSize");
			}
		}
	}

	public bool ListDisplayTitle
	{
		get
		{
			return _item.ListDisplayTitle;
		}
		set
		{
			if (_item.ListDisplayTitle != value)
			{
				_item.ListDisplayTitle = value;
				OnPropertyChanged("ListDisplayTitle");
			}
		}
	}

	public FontAttributes ListItemFontAttributes
	{
		get
		{
			return _item.ListItemFontAttributes;
		}
		set
		{
			if (_item.ListItemFontAttributes != value)
			{
				_item.ListItemFontAttributes = value;
				OnPropertyChanged("ListItemFontAttributes");
				OnPropertyChanged("ListItemFontAttributesBold");
				OnPropertyChanged("ListItemFontAttributesItalic");
			}
		}
	}

	public bool ListItemFontAttributesBold
	{
		get
		{
			return ListItemFontAttributes.HasFlag(FontAttributes.Bold);
		}
		set
		{
			if (value)
			{
				ListItemFontAttributes |= FontAttributes.Bold;
			}
			else
			{
				ListItemFontAttributes &= ~FontAttributes.Bold;
			}
			OnPropertyChanged("ListItemFontAttributesBold");
		}
	}

	public bool ListItemFontAttributesItalic
	{
		get
		{
			return ListItemFontAttributes.HasFlag(FontAttributes.Italic);
		}
		set
		{
			if (value)
			{
				ListItemFontAttributes |= FontAttributes.Italic;
			}
			else
			{
				ListItemFontAttributes &= ~FontAttributes.Italic;
			}
			OnPropertyChanged("ListItemFontAttributesItalic");
		}
	}

	public string ListItemFontFamily
	{
		get
		{
			switch (ListItemFontName)
			{
			case FontNames.LCD:
				return SkiaFonts.LCDFontName;
			case FontNames.Monospace:
				if (OperatingSystem.IsIOS() || OperatingSystem.IsMacCatalyst())
				{
					return "Menlo";
				}
				if (OperatingSystem.IsAndroid())
				{
					return "monospace";
				}
				return null;
			default:
				return null;
			}
		}
	}

	public FontNames ListItemFontName
	{
		get
		{
			return _item.ListItemFontName;
		}
		set
		{
			if (_item.ListItemFontName != value)
			{
				_item.ListItemFontName = value;
				OnPropertyChanged("ListItemFontName");
				OnPropertyChanged("ListItemFontFamily");
			}
		}
	}

	public int ContentPadding
	{
		get
		{
			return _item.ContentPadding;
		}
		set
		{
			if (_item.ContentPadding != value)
			{
				_item.ContentPadding = value;
				OnPropertyChanged("ContentPadding");
			}
		}
	}

	public int TitleMaxLines
	{
		get
		{
			return _item.TitleMaxLines;
		}
		set
		{
			if (_item.TitleMaxLines != value)
			{
				_item.TitleMaxLines = value;
				OnPropertyChanged("TitleMaxLines");
			}
		}
	}

	public DashboardItem Item => _item;

	public string Title
	{
		get
		{
			if (OverrideName)
			{
				return CustomName ?? string.Empty;
			}
			return FirstLiveDataModel?.ShortName ?? string.Empty;
		}
	}

	public string AvgText
	{
		get
		{
			if (!ShowAvg)
			{
				return "";
			}
			switch (LiveDataModels.Count)
			{
			case 0:
				return "Avg: n/a";
			case 1:
				if (!ShowAvg || FirstLiveDataModel == null)
				{
					return string.Empty;
				}
				if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
				{
					if (double.IsNaN(FirstLiveDataModel.AverageVisible))
					{
						return string.Empty;
					}
					return "Avg: " + FirstLiveDataModel.AverageVisible.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
				}
				if (double.IsNaN(FirstLiveDataModel.AverageTotal))
				{
					return string.Empty;
				}
				return "Avg: " + FirstLiveDataModel.AverageTotal.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
			default:
			{
				int num = 0;
				double num2 = 0.0;
				if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
				{
					foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
					{
						if (liveDataModel != null && double.IsFinite(liveDataModel.AverageVisible))
						{
							num++;
							num2 += liveDataModel.AverageVisible;
						}
					}
				}
				else
				{
					foreach (LiveDataChartModelV2 liveDataModel2 in LiveDataModels)
					{
						if (liveDataModel2 != null && double.IsFinite(liveDataModel2.AverageTotal))
						{
							num++;
							num2 += liveDataModel2.AverageTotal;
						}
					}
				}
				if (num == 0 || !double.IsFinite(num2))
				{
					return string.Empty;
				}
				return "Avg: " + (num2 / (double)num).ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
			}
			}
		}
	}

	public string MaxText
	{
		get
		{
			if (!ShowMinMax)
			{
				return "";
			}
			switch (LiveDataModels.Count)
			{
			case 0:
				return "Max: n/a";
			case 1:
				if (!ShowMinMax || FirstLiveDataModel == null)
				{
					return string.Empty;
				}
				if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
				{
					if (double.IsNaN(FirstLiveDataModel.MaximumVisible))
					{
						return string.Empty;
					}
					return "Max: " + FirstLiveDataModel.MaximumVisible.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
				}
				if (double.IsNaN(FirstLiveDataModel.MaximumTotal))
				{
					return string.Empty;
				}
				return "Max: " + FirstLiveDataModel.MaximumTotal.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
			default:
			{
				if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
				{
					double num = double.NegativeInfinity;
					bool flag = false;
					foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
					{
						if (liveDataModel != null && double.IsFinite(liveDataModel.MaximumVisible) && liveDataModel.MaximumVisible > num)
						{
							num = liveDataModel.MaximumVisible;
							flag = true;
						}
					}
					if (flag)
					{
						return "Max: " + num.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
					}
					return "Max: n/a";
				}
				double num2 = double.NegativeInfinity;
				bool flag2 = false;
				foreach (LiveDataChartModelV2 liveDataModel2 in LiveDataModels)
				{
					if (liveDataModel2 != null && double.IsFinite(liveDataModel2.MaximumTotal) && liveDataModel2.MaximumTotal > num2)
					{
						num2 = liveDataModel2.MaximumTotal;
						flag2 = true;
					}
				}
				if (flag2)
				{
					return "Max: " + num2.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
				}
				return "Max: n/a";
			}
			}
		}
	}

	public string MinText
	{
		get
		{
			if (!ShowMinMax)
			{
				return "";
			}
			switch (LiveDataModels.Count)
			{
			case 0:
				return "Min: n/a";
			case 1:
				if (!ShowMinMax || FirstLiveDataModel == null)
				{
					return string.Empty;
				}
				if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
				{
					if (double.IsNaN(FirstLiveDataModel.MinimumVisible))
					{
						return string.Empty;
					}
					return "Min: " + FirstLiveDataModel.MinimumVisible.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
				}
				if (double.IsNaN(FirstLiveDataModel.MinimumTotal))
				{
					return string.Empty;
				}
				return "Min: " + FirstLiveDataModel.MinimumTotal.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
			default:
			{
				if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
				{
					double num = double.PositiveInfinity;
					bool flag = false;
					foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
					{
						if (liveDataModel != null && double.IsFinite(liveDataModel.MinimumVisible) && liveDataModel.MinimumVisible < num)
						{
							num = liveDataModel.MinimumVisible;
							flag = true;
						}
					}
					if (flag)
					{
						return "Min: " + num.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
					}
					return "Min: n/a";
				}
				double num2 = double.PositiveInfinity;
				bool flag2 = false;
				foreach (LiveDataChartModelV2 liveDataModel2 in LiveDataModels)
				{
					if (liveDataModel2 != null && double.IsFinite(liveDataModel2.MinimumTotal) && liveDataModel2.MinimumTotal < num2)
					{
						num2 = liveDataModel2.MinimumTotal;
						flag2 = true;
					}
				}
				if (flag2)
				{
					return "Min: " + num2.ToString(DoubleFormat, CultureInfo.InvariantCulture.NumberFormat);
				}
				return "Min: n/a";
			}
			}
		}
	}

	public bool ShowPing => SharedSettings.Current.ShowPing;

	public string DoubleFormat => StaticLists.DoubleFormats[ValueFormat] ?? "#.00";

	public bool IsMultiModelAvailable
	{
		get
		{
			if (ItemType == DashboardItemTypes.Chart || ItemType == DashboardItemTypes.Gauge || ItemType == DashboardItemTypes.LinearGauge || ItemType == DashboardItemTypes.MultiPidBarChart)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsMultiModelSelected
	{
		get
		{
			if (LiveDataModels.Count > 1)
			{
				return true;
			}
			return false;
		}
	}

	public Color EffectiveBackgroundColor
	{
		get
		{
			LiveDataChartModelV2 firstLiveDataModel = FirstLiveDataModel;
			if (firstLiveDataModel == null)
			{
				return BackgroundColor;
			}
			if (HighWarningBackgroundChangeColor && firstLiveDataModel.IsFloatPID && ActualMaxFloatValue > HighWarningBackgroundStart)
			{
				return HighWarningBackgroundColor;
			}
			if (LowWarningBackgroundChangeColor && firstLiveDataModel.IsFloatPID && ActualMinFloatValue < LowWarningBackgroundStart)
			{
				return LowWarningBackgroundColor;
			}
			return BackgroundColor;
		}
	}

	public double LastChangedFloatValue
	{
		get
		{
			return _aggregateFloatValue;
		}
		set
		{
			if (_aggregateFloatValue != value)
			{
				_aggregateFloatValue = value;
				OnPropertyChanged(PCEA_LastChangedFloatValue);
			}
		}
	}

	public double ActualMaxFloatValue
	{
		get
		{
			if (LiveDataModels == null)
			{
				return double.NaN;
			}
			int count = LiveDataModels.Count;
			if (count == 0)
			{
				return FirstLiveDataModel.FloatValue;
			}
			if (count > 0)
			{
				double num = double.NegativeInfinity;
				bool flag = false;
				foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
				{
					if (liveDataModel == null)
					{
						continue;
					}
					double floatValue = liveDataModel.FloatValue;
					if (double.IsFinite(floatValue))
					{
						if (!flag || floatValue > num)
						{
							num = floatValue;
						}
						flag = true;
					}
				}
				if (!flag)
				{
					return double.NaN;
				}
				return num;
			}
			return double.NaN;
		}
	}

	public double ActualMinFloatValue
	{
		get
		{
			if (LiveDataModels == null)
			{
				return double.NaN;
			}
			int count = LiveDataModels.Count;
			if (count == 0)
			{
				return FirstLiveDataModel.FloatValue;
			}
			if (count > 0)
			{
				double num = double.PositiveInfinity;
				bool flag = false;
				foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
				{
					if (liveDataModel == null)
					{
						continue;
					}
					double floatValue = liveDataModel.FloatValue;
					if (double.IsFinite(floatValue))
					{
						if (!flag || floatValue < num)
						{
							num = floatValue;
						}
						flag = true;
					}
				}
				if (!flag)
				{
					return double.NaN;
				}
				return num;
			}
			return double.NaN;
		}
	}

	public double AgregateMaximum
	{
		get
		{
			if (LiveDataModels.Count == 0)
			{
				return double.NaN;
			}
			if (LiveDataModels.Count == 1)
			{
				return LiveDataModels[0].Maximum;
			}
			if (LiveDataModels.Count > 1)
			{
				double num = double.NaN;
				{
					foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
					{
						if (double.IsFinite(liveDataModel.Maximum) && (double.IsNaN(num) || liveDataModel.Maximum > num))
						{
							num = liveDataModel.Maximum;
						}
					}
					return num;
				}
			}
			return double.NaN;
		}
	}

	public double AgregateMinimum
	{
		get
		{
			if (LiveDataModels.Count == 0)
			{
				return double.NaN;
			}
			if (LiveDataModels.Count == 1)
			{
				return LiveDataModels[0].Minimum;
			}
			if (LiveDataModels.Count > 1)
			{
				double num = double.NaN;
				{
					foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
					{
						if (double.IsFinite(liveDataModel.Minimum) && (double.IsNaN(num) || liveDataModel.Maximum < num))
						{
							num = liveDataModel.Minimum;
						}
					}
					return num;
				}
			}
			return double.NaN;
		}
	}

	public Brush[] ChartColorPallete => (from liveDataChartModelV in LiveDataModels.AsValueEnumerable()
		select new SolidColorBrush(liveDataChartModelV.ItemColor)).ToArray<FromEnumerable<LiveDataChartModelV2>, LiveDataChartModelV2, SolidColorBrush>();

	public double MainYAxisMinimum
	{
		get
		{
			if (!UseCustomMinMax)
			{
				return double.NaN;
			}
			if (UseCustomMinMax)
			{
				return Minimum;
			}
			if (LiveDataModels.Count == 1)
			{
				return FirstLiveDataModel?.Minimum ?? double.NaN;
			}
			List<string> list = LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units).Distinct().ToList();
			if (list.Count == 1 || list.Count > 2)
			{
				return AgregateMinimum;
			}
			if (list.Count == 2)
			{
				return double.NaN;
			}
			return AgregateMinimum;
		}
	}

	public double MainYAxisMaximum
	{
		get
		{
			if (!UseCustomMinMax)
			{
				return double.NaN;
			}
			if (UseCustomMinMax)
			{
				return Maximum;
			}
			if (LiveDataModels.Count == 1)
			{
				return FirstLiveDataModel?.Maximum ?? double.NaN;
			}
			List<string> list = LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units).Distinct().ToList();
			if (list.Count == 1 || list.Count > 2)
			{
				return AgregateMaximum;
			}
			if (list.Count == 2)
			{
				return double.NaN;
			}
			return AgregateMaximum;
		}
	}

	public double SecondaryYAxisMinimum
	{
		get
		{
			if (!IsSecondaryYAxisVisible)
			{
				return double.NaN;
			}
			string secondaryUnit = SecondaryUnits;
			IEnumerable<LiveDataChartModelV2> source = LiveDataModels.Where((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units == secondaryUnit);
			if (!source.Any())
			{
				return double.NaN;
			}
			return source.Min((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Minimum);
		}
	}

	public double SecondaryYAxisMaximum
	{
		get
		{
			if (!IsSecondaryYAxisVisible)
			{
				return double.NaN;
			}
			string secondaryUnit = SecondaryUnits;
			IEnumerable<LiveDataChartModelV2> source = LiveDataModels.Where((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units == secondaryUnit);
			if (!source.Any())
			{
				return double.NaN;
			}
			return source.Max((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Maximum);
		}
	}

	public bool IsSecondaryYAxisVisible
	{
		get
		{
			if (UseCustomMinMax || LiveDataModels.Count < 2)
			{
				return false;
			}
			return LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units).Distinct().ToList()
				.Count == 2;
		}
	}

	public string SecondaryUnits
	{
		get
		{
			List<string> list = LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units).Distinct().ToList();
			if (list.Count == 2)
			{
				return list[1];
			}
			return null;
		}
	}

	public Color ValueColor => _valueColorCurrentState switch
	{
		ValueColorState.High => HighWarningValueColor, 
		ValueColorState.Low => LowWarningValueColor, 
		_ => ValueNormalTextColor, 
	};

	public bool GaugeAnyRangeEnabled
	{
		get
		{
			if (GaugeRedRangeVisible || GaugeBlueRangeVisible || GaugeGreenRangeVisible)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			if (_isSelected != value)
			{
				_isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public SmartCollection<ChartLineSource> ChartLines { get; } = new SmartCollection<ChartLineSource>();

	public string MainYAxisUnits
	{
		get
		{
			return _MainYAxisUnits;
		}
		set
		{
			if (_MainYAxisUnits != value)
			{
				_MainYAxisUnits = value;
				OnPropertyChanged(PCEA_MainYAxisUnits);
			}
		}
	}

	public string AdditionalYAxisUnits
	{
		get
		{
			return _AdditionalYAxisUnits;
		}
		set
		{
			if (_AdditionalYAxisUnits != value)
			{
				_AdditionalYAxisUnits = value;
				OnPropertyChanged("AdditionalYAxisUnits");
			}
		}
	}

	public bool FontAutoScalingDashboard => SharedSettings.Current.FontAutoScalingDashboard;

	public bool HasOnlyOneModel
	{
		get
		{
			ObservableCollection<LiveDataChartModelV2> liveDataModels = LiveDataModels;
			if (liveDataModels == null)
			{
				return false;
			}
			return liveDataModels.Count == 1;
		}
	}

	public bool HasMultipleModels
	{
		get
		{
			ObservableCollection<LiveDataChartModelV2> liveDataModels = LiveDataModels;
			if (liveDataModels == null)
			{
				return false;
			}
			return liveDataModels.Count > 1;
		}
	}

	public bool ShowSingleChartValueNotCenter
	{
		get
		{
			if (HasOnlyOneModel)
			{
				return !ChartValuePositionCenter;
			}
			return false;
		}
	}

	public bool ShowMultiChartValueNotCenter
	{
		get
		{
			if (HasMultipleModels)
			{
				return !ChartValuePositionCenter;
			}
			return false;
		}
	}

	public bool ShowSingleChartValueCenter
	{
		get
		{
			if (HasOnlyOneModel)
			{
				return ChartValuePositionCenter;
			}
			return false;
		}
	}

	public bool ShowMultiChartValueCenter
	{
		get
		{
			if (HasMultipleModels)
			{
				return ChartValuePositionCenter;
			}
			return false;
		}
	}

	public bool IsTitleVisibleOnTop
	{
		get
		{
			if (TitleFontSize <= 0.0 || TitleTextColor == Colors.Transparent)
			{
				return false;
			}
			if (DashboardItemTitlePosition != DashboardItemTitlePositions.Top)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsTitleVisibleOnTopOrInside
	{
		get
		{
			if (TitleFontSize <= 0.0 || TitleTextColor == Colors.Transparent)
			{
				return false;
			}
			if (DashboardItemTitlePosition == DashboardItemTitlePositions.Bottom)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsTitleVisibleInside
	{
		get
		{
			if (TitleFontSize <= 0.0 || TitleTextColor == Colors.Transparent)
			{
				return false;
			}
			if (DashboardItemTitlePosition != DashboardItemTitlePositions.Inside)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsTitleVisibleBottom
	{
		get
		{
			if (TitleFontSize <= 0.0 || TitleTextColor == Colors.Transparent)
			{
				return false;
			}
			if (DashboardItemTitlePosition != DashboardItemTitlePositions.Bottom)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsTitleVisible
	{
		get
		{
			if (TitleFontSize <= 0.0 || TitleTextColor == Colors.Transparent)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsUnitsVisible
	{
		get
		{
			if (UnitsFontSize <= 0.0 || UnitsTextColor == Colors.Transparent)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsValueVisible => ValueFontSize > 0.0;

	public event PropertyChangedEventHandler PropertyChanged;

	public DashboardItemViewModel(DashboardItem item)
		: this(item, DashboardItemViewModelMode.Default)
	{
	}

	public DashboardItemViewModel(DashboardItem item, DashboardItemViewModelMode mode)
	{
		_item = item ?? throw new ArgumentNullException("item");
		_mode = mode;
		if (_item.DataSources == null || _item.DataSources.Count == 0)
		{
			_item.DataSources = new List<DashboardItemDataSource>
			{
				new DashboardItemDataSource
				{
					PID_Id = PID.Empty.Id,
					ItemColor = Colors.Blue
				}
			};
		}
		LiveDataModels = new ObservableCollection<LiveDataChartModelV2>(_item.DataSources.Select((DashboardItemDataSource dashboardItemDataSource) =>
		{
			IPID selectedPID = App.OBDReader?.CurrentCarData?.FindPIDById(dashboardItemDataSource.PID_Id) ?? PID.Empty;
			return new LiveDataChartModelV2
			{
				SelectedPID = selectedPID,
				ItemColor = dashboardItemDataSource.ItemColor,
				LiveDataShowTime = LiveDataShowTime,
				DoubleFormatIdx = ValueFormat
			};
		}));
		UpdateChartLines();
		LiveDataModels.CollectionChanged += LiveDataModels_CollectionChanged;
		SubscribeToLiveDataModels(LiveDataModels);
	}

	protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	protected void OnPropertyChanged(PropertyChangedEventArgs args)
	{
		PropertyChanged?.Invoke(this, args);
	}

	private void LiveDataModels_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		_item.DataSources.Clear();
		_item.DataSources.AddRange(LiveDataModels.Select((LiveDataChartModelV2 vm) => new DashboardItemDataSource
		{
			ItemColor = vm.ItemColor,
			PID_Id = vm.SelectedPID.Id
		}));
		if (e.OldItems != null)
		{
			foreach (LiveDataChartModelV2 oldItem in e.OldItems)
			{
				oldItem.PropertyChanged -= DataSourceModel_PropertyChanged;
			}
		}
		if (e.NewItems != null)
		{
			foreach (LiveDataChartModelV2 newItem in e.NewItems)
			{
				newItem.PropertyChanged += DataSourceModel_PropertyChanged;
				newItem.DoubleFormatIdx = ValueFormat;
				newItem.LiveDataShowTime = LiveDataShowTime;
			}
		}
		UpdateChartLines();
		NotifyChartSeriesRelatedPropertiesChanged();
		NotifyLiveDataModelsChanged();
	}

	private void DataSourceModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "FloatValue" && sender is LiveDataChartModelV2 liveDataChartModelV)
		{
			LastChangedFloatValue = liveDataChartModelV.FloatValue;
			OnPropertyChanged(PCEA_ActualMinFloatValue);
			OnPropertyChanged(PCEA_ActualMaxFloatValue);
			UpdateValueColor(force: false);
			OnPropertyChanged(PCEA_EffectiveBackgroundColor);
			if (!IsCarPlayMode)
			{
				PlaySound(liveDataChartModelV.FloatValue);
			}
		}
		else if (e.PropertyName == "SelectedPID")
		{
			_item.DataSources.Clear();
			_item.DataSources.AddRange(LiveDataModels.Select((LiveDataChartModelV2 vm) => new DashboardItemDataSource
			{
				ItemColor = vm.ItemColor,
				PID_Id = vm.SelectedPID.Id
			}));
			NotifyChartSeriesRelatedPropertiesChanged();
			OnPropertyChanged("FirstLiveDataModel");
			OnPropertyChanged("Title");
		}
		else if (e.PropertyName == "ItemColor")
		{
			_item.DataSources.Clear();
			_item.DataSources.AddRange(LiveDataModels.Select((LiveDataChartModelV2 vm) => new DashboardItemDataSource
			{
				ItemColor = vm.ItemColor,
				PID_Id = vm.SelectedPID.Id
			}));
			DashboardItemTypes itemType = ItemType;
			if ((itemType == DashboardItemTypes.Chart || itemType == DashboardItemTypes.MultiPidBarChart) ? true : false)
			{
				UpdateChartLines();
			}
			OnPropertyChanged("ChartColorPallete");
		}
		else if (e.PropertyName == "Units")
		{
			NotifyChartSeriesRelatedPropertiesChanged();
		}
		else if (ItemType == DashboardItemTypes.Chart && SetMinMaxAvgOnlyVisibleArea)
		{
			if (e.PropertyName == "AverageVisible")
			{
				OnPropertyChanged(PCEA_AvgText);
			}
			else if (e.PropertyName == "MinimumVisible")
			{
				OnPropertyChanged(PCEA_MinText);
				OnPropertyChanged(PCEA_MainYAxisMinimum);
				OnPropertyChanged(PCEA_SecondaryYAxisMinimum);
			}
			else if (e.PropertyName == "MaximumVisible")
			{
				OnPropertyChanged(PCEA_MaxText);
				OnPropertyChanged(PCEA_MainYAxisMaximum);
				OnPropertyChanged(PCEA_SecondaryYAxisMaximum);
			}
		}
		else if (e.PropertyName == "AverageTotal")
		{
			OnPropertyChanged(PCEA_AvgText);
		}
		else if (e.PropertyName == "MinimumTotal")
		{
			OnPropertyChanged(PCEA_MinText);
			OnPropertyChanged(PCEA_MainYAxisMinimum);
			OnPropertyChanged(PCEA_SecondaryYAxisMinimum);
		}
		else if (e.PropertyName == "MaximumTotal")
		{
			OnPropertyChanged(PCEA_MaxText);
			OnPropertyChanged(PCEA_MainYAxisMaximum);
			OnPropertyChanged(PCEA_SecondaryYAxisMaximum);
		}
	}

	private void PlaySound(double floatValue)
	{
		if (!double.IsFinite(floatValue) || (!PlaySoundHigh && !PlaySoundLow))
		{
			return;
		}
		SoundStates soundStates = SoundStates.Normal;
		soundStates = ((PlaySoundHigh && double.IsFinite(SoundStartHigh) && floatValue > SoundStartHigh) ? SoundStates.High : ((PlaySoundLow && double.IsFinite(SoundStartLow) && floatValue < SoundStartLow) ? SoundStates.Low : SoundStates.Normal));
		if (soundStates != _soundState)
		{
			_soundState = soundStates;
			switch (soundStates)
			{
			case SoundStates.High:
				PlatformHelper.CommonService.PlaySound(SoundNameHigh);
				break;
			case SoundStates.Low:
				PlatformHelper.CommonService.PlaySound(SoundNameLow);
				break;
			}
		}
	}

	private void NotifyChartSeriesRelatedPropertiesChanged()
	{
		OnPropertyChanged(PCEA_MainYAxisMinimum);
		OnPropertyChanged(PCEA_MainYAxisMaximum);
		OnPropertyChanged(PCEA_SecondaryYAxisMinimum);
		OnPropertyChanged(PCEA_SecondaryYAxisMaximum);
		OnPropertyChanged("IsSecondaryYAxisVisible");
		OnPropertyChanged(PCEA_MainYAxisUnits);
		OnPropertyChanged(PCEA_SecondaryUnits);
	}

	private void SubscribeToLiveDataModels(ObservableCollection<LiveDataChartModelV2> liveDataModels)
	{
		foreach (LiveDataChartModelV2 liveDataModel in liveDataModels)
		{
			liveDataModel.PropertyChanged -= DataSourceModel_PropertyChanged;
			liveDataModel.PropertyChanged += DataSourceModel_PropertyChanged;
		}
	}

	private void UnsubscribeFromDataSources(ObservableCollection<LiveDataChartModelV2> liveDataModels)
	{
		foreach (LiveDataChartModelV2 liveDataModel in liveDataModels)
		{
			liveDataModel.Unsubscribe();
			liveDataModel.PropertyChanged -= DataSourceModel_PropertyChanged;
		}
	}

	private void UpdateValueColor(bool force)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				UpdateValueColor(force);
			});
		}
		else if (FirstLiveDataModel != null)
		{
			ValueColorState valueColorState = ValueColorState.Default;
			if (HighWarningValueChangeColor && FirstLiveDataModel.IsFloatPID && ActualMaxFloatValue > HighWarningValueStart)
			{
				valueColorState = ValueColorState.High;
			}
			else if (LowWarningValueChangeColor && FirstLiveDataModel.IsFloatPID && ActualMinFloatValue < LowWarningValueStart)
			{
				valueColorState = ValueColorState.Low;
			}
			if (force || valueColorState != _valueColorCurrentState)
			{
				_valueColorCurrentState = valueColorState;
				OnPropertyChanged("ValueColor");
			}
		}
	}

	public void Dispose()
	{
		UnsubscribeFromDataSources(LiveDataModels);
		PropertyChanged = null;
	}

	private void UpdateChartLines()
	{
		ChartLines.Clear();
		List<string> list = LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.Units).Distinct().ToList();
		bool flag = list.Count == 2;
		foreach (LiveDataChartModelV2 liveDataModel in LiveDataModels)
		{
			ChartLineSource.YAxisType yAxis = ChartLineSource.YAxisType.Main;
			if (flag && liveDataModel.Units == list[1])
			{
				yAxis = ChartLineSource.YAxisType.Additional;
			}
			ChartLines.Add(new ChartLineSource
			{
				Items = liveDataModel.Values,
				LineColor = liveDataModel.ItemColor,
				YAxis = yAxis
			});
		}
		if (flag)
		{
			MainYAxisUnits = list[0];
			AdditionalYAxisUnits = list[1];
		}
		else
		{
			MainYAxisUnits = "";
			AdditionalYAxisUnits = "";
		}
		OnPropertyChanged(PCEA_ChartLines);
	}

	public void MoveTo(double x, double y)
	{
		PositionX = x;
		PositionY = y;
	}

	public void ResizeTo(double width, double height)
	{
		DesiredWidth = width;
		DesiredHeight = height;
	}

	public void ResizeWidth(double width)
	{
		DesiredWidth = width;
	}

	public void ResizeHeight(double height)
	{
		DesiredHeight = height;
	}

	private void NotifyLiveDataModelsChanged()
	{
		OnPropertyChanged("FirstLiveDataModel");
		OnPropertyChanged("HasOnlyOneModel");
		OnPropertyChanged("HasMultipleModels");
		OnPropertyChanged("IsMultiModelSelected");
		OnPropertyChanged("ShowSingleChartValueNotCenter");
		OnPropertyChanged("ShowMultiChartValueNotCenter");
		OnPropertyChanged("ShowSingleChartValueCenter");
		OnPropertyChanged("ShowMultiChartValueCenter");
	}
}
