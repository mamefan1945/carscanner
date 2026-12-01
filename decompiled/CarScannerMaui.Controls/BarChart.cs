using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace CarScannerMaui.Controls;

public class BarChart : SKCanvasView, IDisposable
{
	public static readonly BindableProperty ViewModelProperty = BindableProperty.Create("ViewModel", typeof(DashboardItemViewModel), typeof(BarChart), null, BindingMode.OneWay, null, OnViewModelChanged);

	public static readonly BindableProperty StrokeThicknessProperty = BindableProperty.Create("StrokeThickness", typeof(double), typeof(BarChart), 2.0, BindingMode.OneWay, (BindableObject _, object value) => value is double num && double.IsFinite(num) && num >= 0.0, (BindableObject bindable, object _, object _) =>
	{
		((BarChart)bindable).RequestRedraw(invalidateGrid: true);
	});

	public static readonly BindableProperty GapRatioProperty = BindableProperty.Create("GapRatio", typeof(double), typeof(BarChart), 0.2, BindingMode.OneWay, (BindableObject _, object value) => value is double num && double.IsFinite(num) && num >= 0.0 && num < 1.0, (BindableObject bindable, object _, object _) =>
	{
		((BarChart)bindable).RequestRedraw(invalidateGrid: false);
	});

	private bool _isDisposed;

	private DashboardItemViewModel? _attachedViewModel;

	private INotifyCollectionChanged? _attachedCollection;

	private readonly HashSet<LiveDataChartModelV2> _subscribedModels = new HashSet<LiveDataChartModelV2>();

	private readonly SKPaint _axisPaint = new SKPaint
	{
		Style = SKPaintStyle.Stroke,
		IsAntialias = true
	};

	private readonly SKPaint _gridPaint = new SKPaint
	{
		Style = SKPaintStyle.Stroke,
		IsAntialias = true
	};

	private readonly SKPaint _labelPaint = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKPaint _barPaint = new SKPaint
	{
		Style = SKPaintStyle.Fill,
		IsAntialias = true
	};

	private readonly SKFont _labelFont = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private SKPicture? _gridPicture;

	private double _cachedMin = double.NaN;

	private double _cachedMax = double.NaN;

	private double _cachedInterval = double.NaN;

	private int _cachedWidth;

	private int _cachedHeight;

	public DashboardItemViewModel ViewModel
	{
		get
		{
			return (DashboardItemViewModel)GetValue(ViewModelProperty);
		}
		set
		{
			SetValue(ViewModelProperty, value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)GetValue(StrokeThicknessProperty);
		}
		set
		{
			SetValue(StrokeThicknessProperty, value);
		}
	}

	public double GapRatio
	{
		get
		{
			return (double)GetValue(GapRatioProperty);
		}
		set
		{
			SetValue(GapRatioProperty, value);
		}
	}

	public BarChart()
	{
		EnableTouchEvents = false;
		PaintSurface += OnPaintSurface;
	}

	protected override void OnHandlerChanged()
	{
		base.OnHandlerChanged();
		if (!_isDisposed && Handler != null)
		{
			RebindViewModel();
			RequestRedraw(invalidateGrid: true);
		}
	}

	protected override void OnHandlerChanging(HandlerChangingEventArgs args)
	{
		DetachViewModel();
		InvalidateGridCache();
		base.OnHandlerChanging(args);
	}

	private static void OnViewModelChanged(BindableObject bindable, object oldValue, object newValue)
	{
		BarChart chart = (BarChart)bindable;
		chart.RunOnMainThread(() =>
		{
			if (!chart._isDisposed && chart.ViewModel == newValue)
			{
				chart.RebindViewModel();
				chart.InvalidateGridCache();
				if (chart.Handler != null)
				{
					chart.InvalidateSurface();
				}
			}
		});
	}

	private void RunOnMainThread(Action action)
	{
		if (MainThread.IsMainThread)
		{
			action();
		}
		else
		{
			MainThread.BeginInvokeOnMainThread(action);
		}
	}

	private void RebindViewModel()
	{
		if (_isDisposed || Handler == null)
		{
			DetachViewModel();
			return;
		}
		DashboardItemViewModel viewModel = ViewModel;
		if (_attachedViewModel != viewModel)
		{
			DetachViewModel();
			_attachedViewModel = viewModel;
			if (_attachedViewModel != null)
			{
				_attachedViewModel.PropertyChanged += VmOnPropertyChanged;
			}
		}
		RefreshCollectionSubscription();
	}

	private void RefreshCollectionSubscription()
	{
		INotifyCollectionChanged notifyCollectionChanged = _attachedViewModel?.LiveDataModels;
		if (_attachedCollection != notifyCollectionChanged)
		{
			if (_attachedCollection != null)
			{
				_attachedCollection.CollectionChanged -= LiveDataModelsOnCollectionChanged;
			}
			_attachedCollection = notifyCollectionChanged;
			if (_attachedCollection != null)
			{
				_attachedCollection.CollectionChanged += LiveDataModelsOnCollectionChanged;
			}
		}
		SyncModelSubscriptions();
	}

	private void SyncModelSubscriptions()
	{
		HashSet<LiveDataChartModelV2> hashSet = new HashSet<LiveDataChartModelV2>();
		if (_attachedViewModel?.LiveDataModels != null)
		{
			foreach (LiveDataChartModelV2 liveDataModel in _attachedViewModel.LiveDataModels)
			{
				if (liveDataModel != null)
				{
					hashSet.Add(liveDataModel);
				}
			}
		}
		foreach (LiveDataChartModelV2 subscribedModel in _subscribedModels)
		{
			if (!hashSet.Contains(subscribedModel))
			{
				subscribedModel.PropertyChanged -= ModelOnPropertyChanged;
			}
		}
		foreach (LiveDataChartModelV2 item in hashSet)
		{
			if (!_subscribedModels.Contains(item))
			{
				item.PropertyChanged += ModelOnPropertyChanged;
			}
		}
		_subscribedModels.Clear();
		_subscribedModels.UnionWith(hashSet);
	}

	private void DetachViewModel()
	{
		if (_attachedViewModel != null)
		{
			_attachedViewModel.PropertyChanged -= VmOnPropertyChanged;
			_attachedViewModel = null;
		}
		if (_attachedCollection != null)
		{
			_attachedCollection.CollectionChanged -= LiveDataModelsOnCollectionChanged;
			_attachedCollection = null;
		}
		foreach (LiveDataChartModelV2 subscribedModel in _subscribedModels)
		{
			subscribedModel.PropertyChanged -= ModelOnPropertyChanged;
		}
		_subscribedModels.Clear();
	}

	private void VmOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		RunOnMainThread(() =>
		{
			if (!_isDisposed && Handler != null && sender == _attachedViewModel)
			{
				if (string.IsNullOrEmpty(propertyName) || propertyName == "LiveDataModels")
				{
					RefreshCollectionSubscription();
				}
				bool flag = string.IsNullOrEmpty(propertyName);
				if (!flag)
				{
					bool flag2;
					switch (propertyName)
					{
					case "Maximum":
					case "Minimum":
					case "CustomInterval":
					case "LiveDataModels":
					case "GaugeLabelColor":
					case "UseCustomMinMax":
					case "UseCustomInterval":
					case "GaugeLabelFontSize":
					case "ChartGridLinesColor":
					case "DoubleFormat":
						flag2 = true;
						break;
					default:
						flag2 = false;
						break;
					}
					flag = flag2;
				}
				if (flag)
				{
					InvalidateGridCache();
				}
				InvalidateSurface();
			}
		});
	}

	private void ModelOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		string propertyName = e.PropertyName;
		if (!string.IsNullOrEmpty(propertyName) && propertyName != "FloatValue" && propertyName != "ItemColor")
		{
			return;
		}
		RunOnMainThread(() =>
		{
			if (!_isDisposed && Handler != null && sender is LiveDataChartModelV2 item && _subscribedModels.Contains(item))
			{
				InvalidateSurface();
			}
		});
	}

	private void LiveDataModelsOnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		RunOnMainThread(() =>
		{
			if (!_isDisposed && Handler != null && sender == _attachedCollection)
			{
				SyncModelSubscriptions();
				InvalidateGridCache();
				InvalidateSurface();
			}
		});
	}

	private void RequestRedraw(bool invalidateGrid)
	{
		RunOnMainThread(() =>
		{
			if (!_isDisposed)
			{
				if (invalidateGrid)
				{
					InvalidateGridCache();
				}
				if (Handler != null)
				{
					InvalidateSurface();
				}
			}
		});
	}

	public void Dispose()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(Dispose);
		}
		else if (!_isDisposed)
		{
			_isDisposed = true;
			DetachViewModel();
			PaintSurface -= OnPaintSurface;
			InvalidateGridCache();
			_barPaint.Dispose();
			_axisPaint.Dispose();
			_gridPaint.Dispose();
			_labelPaint.Dispose();
			_labelFont.Dispose();
			GC.SuppressFinalize(this);
		}
	}

	private void InvalidateGridCache()
	{
		_gridPicture?.Dispose();
		_gridPicture = null;
	}

	private void OnPaintSurface(object? sender, SKPaintSurfaceEventArgs e)
	{
		if (_isDisposed || Handler == null)
		{
			return;
		}
		try
		{
			SKImageInfo info = e.Info;
			if (info.Width <= 0 || info.Height <= 0 || (long)info.Width * (long)info.Height > 16777216)
			{
				return;
			}
			SKCanvas canvas = e.Surface.Canvas;
			canvas.Clear(SKColors.Transparent);
			DashboardItemViewModel viewModel = ViewModel;
			ObservableCollection<LiveDataChartModelV2> observableCollection = viewModel?.LiveDataModels;
			if (viewModel == null || observableCollection == null || observableCollection.Count == 0)
			{
				return;
			}
			float num = (float)DeviceDisplay.MainDisplayInfo.Density;
			if (!float.IsFinite(num) || num <= 0f)
			{
				num = 1f;
			}
			float strokeWidth = (float)(StrokeThickness * (double)num);
			_axisPaint.StrokeWidth = strokeWidth;
			_gridPaint.StrokeWidth = strokeWidth;
			SKColor color = viewModel.ChartGridLinesColor.ToSKColor();
			_axisPaint.Color = color;
			_gridPaint.Color = color.WithAlpha(80);
			_labelPaint.Color = viewModel.GaugeLabelColor.ToSKColor();
			_labelFont.Size = Math.Max(1f, (float)(viewModel.GaugeLabelFontSize * (double)num));
			float num2 = _labelFont.MeasureText("-0000.0", _labelPaint) + 6f * num;
			float num3 = 4f * num;
			float num4 = (float)info.Width - 4f * num;
			float num5 = (float)info.Height - _labelFont.Size - 6f * num;
			if (num4 <= num2 || num5 <= num3)
			{
				return;
			}
			GetMinMax(viewModel, out var min, out var max);
			double num6 = max - min;
			if (!double.IsFinite(num6) || num6 <= 0.0)
			{
				min = 0.0;
				max = 1.0;
				num6 = 1.0;
			}
			double num7 = (viewModel.UseCustomInterval ? viewModel.CustomInterval : CalcNiceInterval(num6));
			if (!double.IsFinite(num7) || num7 <= 0.0)
			{
				num7 = CalcNiceInterval(num6);
			}
			if (num6 / num7 > 200.0)
			{
				num7 = CalcNiceInterval(num6);
			}
			if (_gridPicture == null || _cachedMin != min || _cachedMax != max || _cachedInterval != num7 || _cachedWidth != info.Width || _cachedHeight != info.Height)
			{
				using SKPictureRecorder sKPictureRecorder = new SKPictureRecorder();
				SKCanvas canvas2 = sKPictureRecorder.BeginRecording(new SKRect(0f, 0f, info.Width, info.Height));
				DrawAxesAndGrid(canvas2, viewModel, num2, num3, num4, num5, min, max, num7);
				SKPicture gridPicture = sKPictureRecorder.EndRecording();
				_gridPicture?.Dispose();
				_gridPicture = gridPicture;
				_cachedMin = min;
				_cachedMax = max;
				_cachedInterval = num7;
				_cachedWidth = info.Width;
				_cachedHeight = info.Height;
			}
			canvas.DrawPicture(_gridPicture);
			int count = observableCollection.Count;
			float num8 = num4 - num2;
			float num9 = num5 - num3;
			float num10 = num8 / (float)count;
			float num11 = (float)((double)num10 * GapRatio);
			float num12 = num10 - num11;
			float num13;
			if (min <= 0.0 && max >= 0.0)
			{
				num13 = num5 - (float)((0.0 - min) / num6 * (double)num9);
			}
			else
			{
				num13 = ((min > 0.0) ? num5 : num3);
			}
			canvas.Save();
			try
			{
				canvas.ClipRect(new SKRect(num2, num3, num4, num5));
				for (int num14 = 0; num14 < count; num14++)
				{
					LiveDataChartModelV2 liveDataChartModelV = observableCollection[num14];
					if (liveDataChartModelV == null)
					{
						continue;
					}
					double floatValue = liveDataChartModelV.FloatValue;
					if (!double.IsFinite(floatValue))
					{
						continue;
					}
					float num15 = num2 + (float)num14 * num10 + num11 / 2f;
					float value = num5 - (float)((floatValue - min) / num6 * (double)num9);
					if (float.IsFinite(value))
					{
						value = Math.Clamp(value, num3, num5);
						float num16 = Math.Clamp((floatValue >= 0.0) ? value : num13, num3, num5);
						float num17 = Math.Clamp((floatValue >= 0.0) ? num13 : value, num3, num5);
						if (!(num17 - num16 < 0.5f))
						{
							Color color2 = (viewModel.MultichartUseSharedColor ? viewModel.MultichartSharedColor : liveDataChartModelV.ItemColor);
							_barPaint.Color = color2.ToSKColor();
							canvas.DrawRect(num15, num16, num12, num17 - num16, _barPaint);
						}
					}
				}
			}
			finally
			{
				canvas.Restore();
			}
			canvas.DrawLine(num2, num5, num4, num5, _axisPaint);
			DrawXLabels(canvas, num2, num5, num10, count);
		}
		catch (Exception)
		{
		}
	}

	private void DrawAxesAndGrid(SKCanvas canvas, DashboardItemViewModel vm, float left, float top, float right, float bottom, double min, double max, double interval)
	{
		canvas.DrawLine(left, top, left, bottom, _axisPaint);
		canvas.DrawLine(left, bottom, right, bottom, _axisPaint);
		if (min <= 0.0 && max >= 0.0)
		{
			float num = bottom - (float)((0.0 - min) / (max - min) * (double)(bottom - top));
			canvas.DrawLine(left, num, right, num, _axisPaint);
		}
		double num2 = Math.Floor(min / interval) * interval;
		float num3 = bottom - top;
		for (int num4 = 0; num4 < 200; num4++)
		{
			double num5 = num2 + (double)num4 * interval;
			if (double.IsFinite(num5) && !(num5 > max + interval / 2.0))
			{
				float num6 = bottom - (float)((num5 - min) / (max - min) * (double)num3);
				if (float.IsFinite(num6))
				{
					canvas.DrawLine(left, num6, right, num6, _gridPaint);
					canvas.DrawText(num5.ToString(vm.DoubleFormat), left - 4f, num6 + _labelFont.Size / 2f - 2f, SKTextAlign.Right, _labelFont, _labelPaint);
				}
				continue;
			}
			break;
		}
	}

	private void DrawXLabels(SKCanvas canvas, float left, float bottom, float slotWidth, int n)
	{
		int num = (int)Math.Clamp(Math.Ceiling(_labelFont.MeasureText(n.ToString(), _labelPaint) / Math.Max(slotWidth, 0.001f)), 1.0, n);
		for (int num2 = 0; num2 < n; num2++)
		{
			if (num2 % num == 0 || num2 == n - 1)
			{
				float num3 = left + (float)num2 * slotWidth + slotWidth / 2f;
				canvas.DrawText((num2 + 1).ToString(), num3, bottom + _labelFont.Size + 2f, SKTextAlign.Center, _labelFont, _labelPaint);
			}
		}
	}

	private static double CalcNiceInterval(double range)
	{
		if (!double.IsFinite(range) || range <= 0.0)
		{
			return 1.0;
		}
		double num = range / 5.0;
		double num2 = Math.Pow(10.0, Math.Floor(Math.Log10(num)));
		double num3 = num / num2;
		int num4 = ((num3 < 1.5) ? 1 : ((num3 < 3.0) ? 2 : ((!(num3 < 7.0)) ? 10 : 5)));
		double num5 = (double)num4 * num2;
		if (!double.IsFinite(num5) || !(num5 > 0.0))
		{
			return 1.0;
		}
		return num5;
	}

	private static void GetMinMax(DashboardItemViewModel vm, out double min, out double max)
	{
		min = double.PositiveInfinity;
		max = double.NegativeInfinity;
		if (vm.LiveDataModels != null)
		{
			foreach (LiveDataChartModelV2 liveDataModel in vm.LiveDataModels)
			{
				if (liveDataModel == null)
				{
					continue;
				}
				double floatValue = liveDataModel.FloatValue;
				if (double.IsFinite(floatValue))
				{
					if (floatValue < min)
					{
						min = floatValue;
					}
					if (floatValue > max)
					{
						max = floatValue;
					}
				}
			}
		}
		if (vm.UseCustomMinMax && double.IsFinite(vm.Minimum))
		{
			min = vm.Minimum;
		}
		if (vm.UseCustomMinMax && double.IsFinite(vm.Maximum))
		{
			max = vm.Maximum;
		}
		if (!double.IsFinite(min))
		{
			min = 0.0;
		}
		if (!double.IsFinite(max))
		{
			max = 1.0;
		}
		if (max < min)
		{
			double num = max;
			double num2 = min;
			min = num;
			max = num2;
		}
		if (max == min)
		{
			min--;
			max++;
		}
	}
}
