using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CarScannerMaui.Common;
using CarScannerMaui.Controls.FastChart;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CarScannerMaui.ViewModels;

public class LiveDataChartModelV2 : LiveDataBaseModel
{
	protected static PropertyChangedEventArgs PCEA_Minimum = new PropertyChangedEventArgs("Minimum");

	protected static PropertyChangedEventArgs PCEA_Maximum = new PropertyChangedEventArgs("Maximum");

	protected static PropertyChangedEventArgs PCEA_Average = new PropertyChangedEventArgs("Average");

	protected static PropertyChangedEventArgs PCEA_MinimumTotal = new PropertyChangedEventArgs("MinimumTotal");

	protected static PropertyChangedEventArgs PCEA_MaximumTotal = new PropertyChangedEventArgs("MaximumTotal");

	protected static PropertyChangedEventArgs PCEA_AverageTotal = new PropertyChangedEventArgs("AverageTotal");

	protected static PropertyChangedEventArgs PCEA_MinimumVisible = new PropertyChangedEventArgs("MinimumVisible");

	protected static PropertyChangedEventArgs PCEA_MaximumVisible = new PropertyChangedEventArgs("MaximumVisible");

	protected static PropertyChangedEventArgs PCEA_AverageVisible = new PropertyChangedEventArgs("AverageVisible");

	private ObservableRingBuffer<DoubleValueItem> _Values = new ObservableRingBuffer<DoubleValueItem>();

	private int _LiveDataShowTime = SharedSettings.Current.LiveDataShowTime;

	private bool _SetMinMaxAvgOnlyVisibleArea;

	private double _Minimum = double.NaN;

	private double _Maximum = double.NaN;

	private double _Average = double.NaN;

	private double _MinimumTotal = double.NaN;

	private double _MaximumTotal = double.NaN;

	private double _AverageTotal = double.NaN;

	private double _MinimumVisible = double.NaN;

	private double _MaximumVisible = double.NaN;

	private double _AverageVisible = double.NaN;

	private double _totalMin = double.NaN;

	private double _totalMax = double.NaN;

	private double _totalSum;

	private int _totalCount;

	private Color _ItemColor = Colors.Blue;

	public ObservableRingBuffer<DoubleValueItem> Values => _Values;

	public ObservableCollection<ChartLineSource> ChartLines
	{
		get
		{
			Application? current = Application.Current;
			Color lineColor = ((current == null || current.RequestedTheme != AppTheme.Dark) ? ((Color)Application.Current.Resources["LightChartLinePrimary"]) : ((Color)Application.Current.Resources["DarkChartLinePrimary"]));
			ChartLineSource item = new ChartLineSource
			{
				Items = Values,
				LineColor = lineColor,
				YAxis = ChartLineSource.YAxisType.Main
			};
			return new ObservableCollection<ChartLineSource> { item };
		}
	}

	public int LiveDataShowTime
	{
		get
		{
			return _LiveDataShowTime;
		}
		set
		{
			if (_LiveDataShowTime != value)
			{
				_LiveDataShowTime = value;
				NotifyPropertyChanged("LiveDataShowTime");
				TrimOldValues();
				UpdateStats();
			}
		}
	}

	public bool SetMinMaxAvgOnlyVisibleArea
	{
		get
		{
			return _SetMinMaxAvgOnlyVisibleArea;
		}
		set
		{
			if (_SetMinMaxAvgOnlyVisibleArea != value)
			{
				_SetMinMaxAvgOnlyVisibleArea = value;
				NotifyPropertyChanged("SetMinMaxAvgOnlyVisibleArea");
				UpdateStats();
			}
		}
	}

	public double Minimum
	{
		get
		{
			return _Minimum;
		}
		private set
		{
			if (_Minimum != value)
			{
				_Minimum = value;
				NotifyPropertyChanged(PCEA_Minimum);
			}
		}
	}

	public double Maximum
	{
		get
		{
			return _Maximum;
		}
		private set
		{
			if (_Maximum != value)
			{
				_Maximum = value;
				NotifyPropertyChanged(PCEA_Maximum);
			}
		}
	}

	public double Average
	{
		get
		{
			return _Average;
		}
		private set
		{
			if (_Average != value)
			{
				_Average = value;
				NotifyPropertyChanged(PCEA_Average);
			}
		}
	}

	public double MinimumTotal
	{
		get
		{
			return _MinimumTotal;
		}
		private set
		{
			if (_MinimumTotal != value)
			{
				_MinimumTotal = value;
				NotifyPropertyChanged(PCEA_MinimumTotal);
			}
		}
	}

	public double MaximumTotal
	{
		get
		{
			return _MaximumTotal;
		}
		private set
		{
			if (_MaximumTotal != value)
			{
				_MaximumTotal = value;
				NotifyPropertyChanged(PCEA_MaximumTotal);
			}
		}
	}

	public double AverageTotal
	{
		get
		{
			return _AverageTotal;
		}
		private set
		{
			if (_AverageTotal != value)
			{
				_AverageTotal = value;
				NotifyPropertyChanged(PCEA_AverageTotal);
			}
		}
	}

	public double MinimumVisible
	{
		get
		{
			return _MinimumVisible;
		}
		private set
		{
			if (_MinimumVisible != value)
			{
				_MinimumVisible = value;
				NotifyPropertyChanged(PCEA_MinimumVisible);
			}
		}
	}

	public double MaximumVisible
	{
		get
		{
			return _MaximumVisible;
		}
		private set
		{
			if (_MaximumVisible != value)
			{
				_MaximumVisible = value;
				NotifyPropertyChanged(PCEA_MaximumVisible);
			}
		}
	}

	public double AverageVisible
	{
		get
		{
			return _AverageVisible;
		}
		private set
		{
			if (_AverageVisible != value)
			{
				_AverageVisible = value;
				NotifyPropertyChanged(PCEA_AverageVisible);
			}
		}
	}

	public bool ShowMinMax
	{
		get
		{
			if (IsFloatPID)
			{
				return SharedSettings.Current.ShowMinMaxValues;
			}
			return false;
		}
		set
		{
			if (IsFloatPID && value != ShowMinMax)
			{
				SharedSettings.Current.ShowMinMaxValues = value;
				NotifyPropertyChanged("ShowMinMax");
			}
		}
	}

	public bool ShowAvg
	{
		get
		{
			if (IsFloatPID)
			{
				return SharedSettings.Current.ChartShowAverageValue;
			}
			return false;
		}
		set
		{
			if (IsFloatPID && value != ShowAvg)
			{
				SharedSettings.Current.ChartShowAverageValue = value;
				NotifyPropertyChanged("ShowAvg");
			}
		}
	}

	public string ModelName { get; set; } = "";

	public override IPID SelectedPID
	{
		get
		{
			return base.SelectedPID;
		}
		set
		{
			if (base.SelectedPID != value)
			{
				base.SelectedPID = value;
				Values.Clear();
				Values.NotifyCollectionReset();
				ResetStats();
				NotifyPropertyChanged("ShowMinMax");
				NotifyPropertyChanged("ShowAvg");
				NotifyPropertyChanged("ChartLines");
			}
		}
	}

	public override string Units
	{
		get
		{
			return base.Units;
		}
		set
		{
			if (!(base.Units == value))
			{
				base.Units = value;
				Values.Clear();
				ResetStats();
			}
		}
	}

	public Color ItemColor
	{
		get
		{
			return _ItemColor;
		}
		set
		{
			if (_ItemColor != value)
			{
				if (value == null)
				{
					value = Colors.Transparent;
				}
				_ItemColor = value;
				try
				{
					ItemSKColor = value.ToSKColor();
				}
				catch (NullReferenceException)
				{
					_ItemColor = Colors.Transparent;
					ItemSKColor = Colors.Transparent.ToSKColor();
				}
				NotifyPropertyChanged("ItemColor");
			}
		}
	}

	public SKColor ItemSKColor { get; private set; }

	public LiveDataChartModelV2()
	{
		if (Application.Current != null)
		{
			Application.Current.RequestedThemeChanged += App_RequestedThemeChanged;
		}
		ItemSKColor = ItemColor.ToSKColor();
		SetMinMaxAvgOnlyVisibleArea = SharedSettings.Current.SetChartMinMaxOnlyVisibleArea;
	}

	public override void Dispose()
	{
		if (Application.Current != null)
		{
			Application.Current.RequestedThemeChanged -= App_RequestedThemeChanged;
		}
		base.Dispose();
	}

	private void App_RequestedThemeChanged(object? sender, AppThemeChangedEventArgs e)
	{
		NotifyPropertyChanged("ChartLines");
	}

	protected override void CalculateFloatPid(IPIDFloatValue fpid)
	{
		if (SelectedPID == fpid)
		{
			base.CalculateFloatPid(fpid);
			if (!double.IsInfinity(FloatValue))
			{
				AddValueItem(FloatValue, LastReadTime);
			}
		}
	}

	private void AddValueItem(double value, TimeSpan time)
	{
		Values.AddLastItem(new DoubleValueItem(value, time));
		UpdateTotalStatsOnAdd(value);
		TrimOldValues();
		Values.NotifyCollectionReset();
		UpdateStats();
	}

	private void TrimOldValues()
	{
		if (Values.Count == 0)
		{
			return;
		}
		TimeSpan timeSpan = LastReadTime - TimeSpan.FromSeconds(LiveDataShowTime);
		while (Values.Count > 0 && Values.GetFirstItem().TimeAdded < timeSpan)
		{
			_ = Values.GetFirstItem().Value;
			Values.RemoveFirstItem();
		}
		if (Values.Count > 0 && (Values.GetLastItem().TimeAdded - Values.GetFirstItem().TimeAdded).TotalSeconds + 1.0 < (double)LiveDataShowTime)
		{
			TimeSpan timeAdded = Values.GetLastItem().TimeAdded - TimeSpan.FromSeconds(LiveDataShowTime);
			if (timeAdded.TotalSeconds < 0.0)
			{
				timeAdded = TimeSpan.Zero;
			}
			Values.InsertFirstItem(new DoubleValueItem(double.NaN, timeAdded));
		}
	}

	private void ResetStats()
	{
		Minimum = double.NaN;
		Maximum = double.NaN;
		Average = double.NaN;
		_totalMin = double.NaN;
		_totalMax = double.NaN;
		_totalSum = 0.0;
		_totalCount = 0;
		MinimumTotal = double.NaN;
		MaximumTotal = double.NaN;
		AverageTotal = double.NaN;
		MinimumVisible = double.NaN;
		MaximumVisible = double.NaN;
		AverageVisible = double.NaN;
	}

	private void UpdateTotalStatsOnAdd(double value)
	{
		if (!double.IsFinite(value))
		{
			return;
		}
		if (_totalCount == 0)
		{
			_totalMin = value;
			_totalMax = value;
		}
		else
		{
			if (value < _totalMin)
			{
				_totalMin = value;
			}
			if (value > _totalMax)
			{
				_totalMax = value;
			}
		}
		_totalSum += value;
		_totalCount++;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void ComputeVisibleStats(out double min, out double max, out double avg, out int validCount)
	{
		int count = Values.Count;
		if (count == 0)
		{
			min = double.NaN;
			max = double.NaN;
			avg = double.NaN;
			validCount = 0;
			return;
		}
		TimeSpan timeSpan = LastReadTime - TimeSpan.FromSeconds(LiveDataShowTime);
		int num;
		for (num = 0; num < count && Values[num].TimeAdded < timeSpan; num++)
		{
		}
		if (num >= count)
		{
			min = double.NaN;
			max = double.NaN;
			avg = double.NaN;
			validCount = 0;
			return;
		}
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = 0.0;
		int num5 = 0;
		for (int num6 = num; num6 < count; num6++)
		{
			double value = Values[num6].Value;
			if (double.IsFinite(value))
			{
				if (value < num2)
				{
					num2 = value;
				}
				if (value > num3)
				{
					num3 = value;
				}
				num4 += value;
				num5++;
			}
		}
		if (num5 == 0)
		{
			min = double.NaN;
			max = double.NaN;
			avg = double.NaN;
			validCount = 0;
		}
		else
		{
			min = num2;
			max = num3;
			avg = num4 / (double)num5;
			validCount = num5;
		}
	}

	private void UpdateStats()
	{
		if (!(SelectedPID is IPIDFloatValue))
		{
			ResetStats();
			return;
		}
		if (_totalCount == 0)
		{
			MinimumTotal = double.NaN;
			MaximumTotal = double.NaN;
			AverageTotal = double.NaN;
		}
		else
		{
			MinimumTotal = _totalMin;
			MaximumTotal = _totalMax;
			AverageTotal = _totalSum / (double)_totalCount;
		}
		ComputeVisibleStats(out var min, out var max, out var avg, out var validCount);
		MinimumVisible = ((validCount == 0) ? double.NaN : min);
		MaximumVisible = ((validCount == 0) ? double.NaN : max);
		AverageVisible = ((validCount == 0) ? double.NaN : avg);
		if (!SetMinMaxAvgOnlyVisibleArea)
		{
			Minimum = MinimumTotal;
			Maximum = MaximumTotal;
			Average = AverageTotal;
		}
		else
		{
			Minimum = MinimumVisible;
			Maximum = MaximumVisible;
			Average = AverageVisible;
		}
	}
}
