using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace CarScannerMaui.Controls;

public sealed class LinearGaugeView : SKCanvasView, IDisposable
{
	private struct GaugeLayout
	{
		public float ScaleStartX;

		public float ScaleStartY;

		public float ScaleEndX;

		public float ScaleEndY;

		public float ScaleLength;

		public float ScaleThickness;

		public float TickLength;

		public float TickThickness;

		public float LabelFontSize;

		public float LabelMargin;

		public float IndicatorMargin;

		public float LineIndicatorThicknessPx;

		public bool IsHorizontal;

		public float Margin;
	}

	private sealed class PointerState
	{
		public double Current;

		public double Target;

		public double Start;

		public double Duration;

		public DateTime StartTime;
	}

	public static readonly BindableProperty ViewModelProperty = BindableProperty.Create("ViewModel", typeof(DashboardItemViewModel), typeof(LinearGaugeView), null, BindingMode.OneWay, null, OnViewModelChanged);

	private readonly float _density;

	private readonly SKPaint _scalePaint = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke
	};

	private readonly SKPaint _tickPaint = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke
	};

	private readonly SKPaint _labelPaint = new SKPaint
	{
		IsAntialias = true
	};

	private readonly SKFont _labelFont = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKPaint _indicatorPaint = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Stroke
	};

	private readonly SKPaint _minMaxPointerPaint = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Fill
	};

	private readonly SKPath _minMaxPointerPath = new SKPath();

	private readonly SKPaint _rangePaint = new SKPaint
	{
		IsAntialias = true,
		Style = SKPaintStyle.Fill
	};

	private SKColorFilter? _scaleColorFilter;

	private ShadersCollection? _appliedRimShaderType;

	private SKColor _appliedRimShaderColor;

	private bool _isDisposed;

	private double _lastAllocatedWidth = double.NaN;

	private double _lastAllocatedHeight = double.NaN;

	private SKColor _scaleColorCache;

	private SKColor _tickColorCache;

	private SKColor _labelColorCache;

	private bool _paintsDirty = true;

	private bool _layoutDirty = true;

	private DashboardItemViewModel _lastViewModel;

	private INotifyCollectionChanged? _subscribedCollection;

	private readonly Dictionary<LiveDataChartModelV2, PointerState> _pointerStates = new Dictionary<LiveDataChartModelV2, PointerState>();

	private IFrameTicker _ticker;

	private bool _ownsTicker;

	private static readonly HashSet<string> _affectsLayout = new HashSet<string>
	{
		"LinearOrientationHorizontal", "Minimum", "Maximum", "LinearScaleSize", "UseCustomInterval", "CustomInterval", "LinearLineIndicatorThickness", "GaugeLabelFontSize", "GaugeTickLength", "GaugeTickThickness",
		"GaugeLabelGapFactor", "GaugeRangesThickness"
	};

	private static readonly HashSet<string> _affectsPaints = new HashSet<string>
	{
		"GaugeRimColor", "GaugeTickColor", "GaugeLabelColor", "GaugeLabelFontSize", "LinearScaleSize", "LinearLineIndicatorThickness", "GaugeRimShader", "GaugeNeedleShader", "GaugeTickThickness", "MinMaxPointersColor",
		"ShowMinMaxPointers"
	};

	private GaugeLayout? _lastLayout;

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

	public LinearGaugeIndicatorStyle IndicatorStyle => ViewModel?.LinearGaugeIndicatorStyle ?? LinearGaugeIndicatorStyle.Fill;

	public LinearGaugeView()
	{
		EnableTouchEvents = false;
		_density = (float)DeviceDisplay.MainDisplayInfo.Density;
	}

	private static void OnViewModelChanged(BindableObject bindable, object oldVal, object newVal)
	{
		if (!(bindable is LinearGaugeView linearGaugeView))
		{
			return;
		}
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnViewModelChanged(bindable, oldVal, newVal);
			});
		}
		else if (!linearGaugeView._isDisposed && linearGaugeView.ViewModel == newVal)
		{
			linearGaugeView.SubscribeViewModel((linearGaugeView.Handler != null) ? (newVal as DashboardItemViewModel) : null);
			linearGaugeView.MarkAllDirty();
			if (linearGaugeView.Handler != null)
			{
				linearGaugeView.InvalidateSurface();
			}
		}
	}

	private void SubscribeViewModel(DashboardItemViewModel? vm)
	{
		IFrameTicker ticker = _ticker;
		if (ticker != null && ticker.IsRunning)
		{
			_ticker.Stop();
		}
		if (_lastViewModel != null)
		{
			_lastViewModel.PropertyChanged -= OnViewModelPropertyChanged;
		}
		if (_subscribedCollection != null)
		{
			_subscribedCollection.CollectionChanged -= OnLiveDataModelsCollectionChanged;
			_subscribedCollection = null;
		}
		foreach (LiveDataChartModelV2 key in _pointerStates.Keys)
		{
			key.PropertyChanged -= OnModelValueChanged;
		}
		_pointerStates.Clear();
		_lastViewModel = vm;
		if (vm == null)
		{
			return;
		}
		vm.PropertyChanged += OnViewModelPropertyChanged;
		if (vm.LiveDataModels == null)
		{
			return;
		}
		_subscribedCollection = vm.LiveDataModels;
		_subscribedCollection.CollectionChanged += OnLiveDataModelsCollectionChanged;
		foreach (LiveDataChartModelV2 liveDataModel in vm.LiveDataModels)
		{
			AttachLiveDataModel(liveDataModel);
		}
	}

	private void AttachLiveDataModel(LiveDataChartModelV2 model)
	{
		if (model != null)
		{
			model.PropertyChanged -= OnModelValueChanged;
			model.PropertyChanged += OnModelValueChanged;
			double num = model.FloatValue;
			if (!double.IsFinite(num))
			{
				num = ViewModel?.Minimum ?? 0.0;
			}
			_pointerStates[model] = new PointerState
			{
				Current = num,
				Target = num,
				Start = num,
				StartTime = DateTime.UtcNow,
				Duration = 1.0
			};
		}
	}

	private void DetachLiveDataModel(LiveDataChartModelV2 model)
	{
		if (model != null)
		{
			model.PropertyChanged -= OnModelValueChanged;
			_pointerStates.Remove(model);
		}
	}

	private void OnLiveDataModelsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnLiveDataModelsCollectionChanged(sender, e);
			});
		}
		else
		{
			if (_isDisposed || Handler == null || sender != _subscribedCollection)
			{
				return;
			}
			if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				foreach (LiveDataChartModelV2 key in _pointerStates.Keys)
				{
					key.PropertyChanged -= OnModelValueChanged;
				}
				_pointerStates.Clear();
				if (ViewModel?.LiveDataModels != null)
				{
					foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
					{
						AttachLiveDataModel(liveDataModel);
					}
				}
			}
			else
			{
				if (e.OldItems != null)
				{
					foreach (object oldItem in e.OldItems)
					{
						if (oldItem is LiveDataChartModelV2 model)
						{
							DetachLiveDataModel(model);
						}
					}
				}
				if (e.NewItems != null)
				{
					foreach (object newItem in e.NewItems)
					{
						if (newItem is LiveDataChartModelV2 model2)
						{
							AttachLiveDataModel(model2);
						}
					}
				}
			}
			InvalidateSurface();
		}
	}

	private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnViewModelPropertyChanged(sender, e);
			});
		}
		else
		{
			if (_isDisposed || Handler == null || sender != _lastViewModel)
			{
				return;
			}
			if (e.PropertyName == "LiveDataModels")
			{
				SubscribeViewModel(ViewModel);
				InvalidateSurface();
				return;
			}
			if (_affectsLayout.Contains(e.PropertyName))
			{
				_layoutDirty = true;
			}
			if (_affectsPaints.Contains(e.PropertyName))
			{
				_paintsDirty = true;
			}
			if (e.PropertyName == "AnimateNeedle")
			{
				DashboardItemViewModel viewModel = ViewModel;
				if (viewModel != null && !viewModel.AnimateNeedle)
				{
					if (ViewModel.LiveDataModels != null)
					{
						foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
						{
							if (!_pointerStates.TryGetValue(liveDataModel, out PointerState value))
							{
								value = (_pointerStates[liveDataModel] = new PointerState());
							}
							double target = liveDataModel.FloatValue;
							if (!double.IsFinite(target))
							{
								target = (double.IsFinite(ViewModel.Minimum) ? ViewModel.Minimum : 0.0);
							}
							value.Current = (value.Target = target);
						}
					}
					IFrameTicker ticker = _ticker;
					if (ticker != null && ticker.IsRunning)
					{
						_ticker.Stop();
					}
				}
			}
			InvalidateSurface();
		}
	}

	private void OnModelValueChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnModelValueChanged(sender, e);
			});
		}
		else
		{
			if (_isDisposed || Handler == null || _lastViewModel == null || !(sender is LiveDataChartModelV2 liveDataChartModelV) || !_pointerStates.TryGetValue(liveDataChartModelV, out PointerState value))
			{
				return;
			}
			if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == "FloatValue")
			{
				double target = liveDataChartModelV.FloatValue;
				if (!double.IsFinite(target))
				{
					target = ViewModel?.Minimum ?? 0.0;
				}
				if (!double.IsFinite(target))
				{
					target = 0.0;
				}
				DashboardItemViewModel viewModel = ViewModel;
				if (viewModel == null || viewModel.AnimateNeedle)
				{
					value.Target = target;
					if (Math.Abs(value.Target - value.Current) >= 0.0001 && _ticker != null && !_ticker.IsRunning)
					{
						_ticker.Start();
					}
				}
				else
				{
					value.Current = (value.Target = target);
					IFrameTicker ticker = _ticker;
					if (ticker != null && ticker.IsRunning)
					{
						_ticker.Stop();
					}
				}
				InvalidateSurface();
			}
			else if (e.PropertyName == "MinimumTotal" || e.PropertyName == "MaximumTotal" || e.PropertyName == "ItemColor")
			{
				InvalidateSurface();
			}
		}
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (!_isDisposed && (_lastAllocatedWidth != width || _lastAllocatedHeight != height))
		{
			_lastAllocatedWidth = width;
			_lastAllocatedHeight = height;
			MarkAllDirty();
		}
	}

	private void MarkAllDirty()
	{
		_layoutDirty = (_paintsDirty = true);
	}

	private static float Clamp(float v, float lo, float hi)
	{
		if (!(v < lo))
		{
			if (!(v > hi))
			{
				return v;
			}
			return hi;
		}
		return lo;
	}

	private GaugeLayout EnsureLayout(float w, float h)
	{
		if (!_layoutDirty && _lastLayout.HasValue)
		{
			return _lastLayout.Value;
		}
		GaugeLayout gaugeLayout = default;
		float density = _density;
		float num = Math.Min(w, h);
		Math.Max(w, h);
		gaugeLayout.ScaleThickness = (float)ViewModel.LinearScaleSize * density;
		gaugeLayout.LabelFontSize = (float)((ViewModel.GaugeLabelFontSize > 2.0) ? ViewModel.GaugeLabelFontSize : 14.0) * density;
		float num2 = gaugeLayout.ScaleThickness * 0.7f;
		double num3 = ViewModel?.GaugeLabelGapFactor ?? 0.0;
		gaugeLayout.LabelMargin = ((num3 > 0.0) ? (gaugeLayout.LabelFontSize * (float)num3) : num2);
		gaugeLayout.IndicatorMargin = gaugeLayout.ScaleThickness / 6.5f;
		gaugeLayout.LineIndicatorThicknessPx = (float)(ViewModel?.LinearLineIndicatorThickness ?? 3.0) * density;
		gaugeLayout.IsHorizontal = ViewModel.LinearOrientationHorizontal;
		gaugeLayout.Margin = num * 0.025f;
		if (gaugeLayout.IsHorizontal)
		{
			gaugeLayout.ScaleLength = w - gaugeLayout.Margin * 2f;
			gaugeLayout.ScaleStartX = gaugeLayout.Margin;
			gaugeLayout.ScaleEndX = gaugeLayout.ScaleStartX + gaugeLayout.ScaleLength;
			gaugeLayout.ScaleStartY = h / 2f;
			gaugeLayout.ScaleEndY = gaugeLayout.ScaleStartY;
		}
		else
		{
			gaugeLayout.ScaleLength = h - gaugeLayout.Margin * 2f;
			gaugeLayout.ScaleStartY = h - gaugeLayout.Margin;
			gaugeLayout.ScaleEndY = gaugeLayout.Margin;
			gaugeLayout.ScaleStartX = w / 2f;
			gaugeLayout.ScaleEndX = gaugeLayout.ScaleStartX;
		}
		float num4 = Clamp((gaugeLayout.ScaleThickness * 0.6f + gaugeLayout.LabelFontSize * 0.85f) * 0.5f, 2f * density, Math.Min(gaugeLayout.ScaleThickness, gaugeLayout.LabelFontSize * 1.25f));
		float fallback = Clamp(num4 * 0.18f, 1f, Math.Min(3f * density, gaugeLayout.ScaleThickness * 0.25f));
		gaugeLayout.TickLength = FromPerMille(ViewModel.GaugeTickLength, num, num4);
		gaugeLayout.TickThickness = FromPerMille(ViewModel.GaugeTickThickness, num, fallback);
		_layoutDirty = false;
		_paintsDirty = true;
		_lastLayout = gaugeLayout;
		return gaugeLayout;
	}

	private void UpdatePaints(GaugeLayout l)
	{
		if (_paintsDirty)
		{
			SKColor colorOrDefault = GetColorOrDefault(ViewModel.GaugeRimColor, 4291611852u);
			if (colorOrDefault != _scaleColorCache || (double)Math.Abs(_scalePaint.StrokeWidth - l.ScaleThickness) > 0.1)
			{
				_scalePaint.Color = colorOrDefault;
				_scalePaint.StrokeWidth = l.ScaleThickness;
				_scaleColorCache = colorOrDefault;
			}
			ShadersCollection gaugeRimShader = ViewModel.GaugeRimShader;
			if (_appliedRimShaderType != gaugeRimShader || _appliedRimShaderColor != colorOrDefault)
			{
				SKShader shader = SKShadersCollection.GetShader(gaugeRimShader);
				SKColorFilter sKColorFilter = ((shader == null) ? null : SKColorFilter.CreateBlendMode(colorOrDefault, SKBlendMode.Multiply));
				SKColorFilter? scaleColorFilter = _scaleColorFilter;
				_scalePaint.Shader = shader;
				_scalePaint.ColorFilter = sKColorFilter;
				_scaleColorFilter = sKColorFilter;
				scaleColorFilter?.Dispose();
				_appliedRimShaderType = gaugeRimShader;
				_appliedRimShaderColor = colorOrDefault;
			}
			SKColor colorOrDefault2 = GetColorOrDefault(ViewModel.GaugeTickColor, 4293848814u);
			if (colorOrDefault2 != _tickColorCache || (double)Math.Abs(_tickPaint.StrokeWidth - l.TickThickness) > 0.1)
			{
				_tickPaint.Color = colorOrDefault2;
				_tickPaint.StrokeWidth = l.TickThickness;
				_tickColorCache = colorOrDefault2;
			}
			SKColor colorOrDefault3 = GetColorOrDefault(ViewModel.GaugeLabelColor, 4293848576u);
			if (colorOrDefault3 != _labelColorCache || Math.Abs(_labelFont.Size - l.LabelFontSize) > 0.1f)
			{
				_labelPaint.Color = colorOrDefault3;
				_labelFont.Size = l.LabelFontSize;
				_labelColorCache = colorOrDefault3;
			}
			_paintsDirty = false;
		}
	}

	protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
	{
		if (!_isDisposed)
		{
			base.OnPaintSurface(e);
			SKImageInfo info = e.Info;
			if (info.Width > 0 && info.Height > 0 && (long)info.Width * (long)info.Height <= 16777216 && ViewModel != null)
			{
				SKCanvas canvas = e.Surface.Canvas;
				canvas.Clear();
				GaugeLayout gaugeLayout = EnsureLayout(e.Info.Width, e.Info.Height);
				UpdatePaints(gaugeLayout);
				double minimum = ViewModel.Minimum;
				double maximum = ViewModel.Maximum;
				DrawLinearGaugeRanges(canvas, gaugeLayout, minimum, maximum);
				DrawScale(canvas, gaugeLayout);
				DrawTicksAndLabels(canvas, gaugeLayout, minimum, maximum);
				DrawLinearIndicators(canvas, gaugeLayout, minimum, maximum);
				DrawLinearMinMaxPointers(canvas, gaugeLayout, minimum, maximum);
			}
		}
	}

	private void DrawScale(SKCanvas c, GaugeLayout l)
	{
		if (l.IsHorizontal)
		{
			c.DrawLine(l.ScaleStartX, l.ScaleStartY, l.ScaleEndX, l.ScaleEndY, _scalePaint);
		}
		else
		{
			c.DrawLine(l.ScaleStartX, l.ScaleStartY, l.ScaleEndX, l.ScaleEndY, _scalePaint);
		}
	}

	private void DrawTicksAndLabels(SKCanvas c, GaugeLayout l, double min, double max)
	{
		double num = (ViewModel.UseCustomInterval ? ViewModel.CustomInterval : CalculateAutoInterval(min, max, l.ScaleLength, l.LabelFontSize));
		if (num <= 0.0)
		{
			return;
		}
		int num2 = (int)Math.Floor((max - min) / num);
		double num3 = min;
		for (int num4 = 0; num4 <= num2; num4++)
		{
			double num5 = min + num * (double)num4;
			if (num5 > max + 1E-08)
			{
				break;
			}
			DrawTickAndLabel(c, l, num5, min, max);
			num3 = num5;
		}
		if (Math.Abs(num3 - max) > 1E-06)
		{
			DrawTickAndLabel(c, l, max, min, max);
		}
	}

	private void DrawTickAndLabel(SKCanvas c, GaugeLayout l, double value, double min, double max)
	{
		float num = (float)((value - min) / (max - min));
		float num2 = l.ScaleStartX + (l.ScaleEndX - l.ScaleStartX) * num;
		float num3 = l.ScaleStartY + (l.ScaleEndY - l.ScaleStartY) * num;
		if (l.IsHorizontal)
		{
			if (Math.Abs(value - min) < 9.999999974752427E-07)
			{
				num2 = l.ScaleStartX + l.TickThickness / 2f;
			}
			else if (Math.Abs(value - max) < 9.999999974752427E-07)
			{
				num2 = l.ScaleEndX - l.TickThickness / 2f;
			}
			float num4 = l.ScaleStartY + l.ScaleThickness / 2f;
			float num5 = num4 + l.TickLength;
			c.DrawLine(num2, num4, num2, num5, _tickPaint);
			string text = value.ToString(ViewModel.DoubleFormat, CultureInfo.InvariantCulture);
			float num6 = num5 + l.LabelMargin + l.LabelFontSize / 2f;
			c.DrawText(text, num2, num6, SKTextAlign.Center, _labelFont, _labelPaint);
			return;
		}
		if (Math.Abs(value - min) < 9.999999974752427E-07)
		{
			num3 = l.ScaleStartY - l.TickThickness / 2f;
		}
		else if (Math.Abs(value - max) < 9.999999974752427E-07)
		{
			num3 = l.ScaleEndY + l.TickThickness / 2f;
		}
		float num7 = l.ScaleStartX + l.ScaleThickness / 2f;
		float num8 = num7 + l.TickLength;
		c.DrawLine(num7, num3, num8, num3, _tickPaint);
		string text2 = value.ToString(ViewModel.DoubleFormat);
		float num9 = num8 + l.LabelMargin;
		float num10 = _labelFont.MeasureText(text2, _labelPaint);
		if (Math.Abs(value - min) < 9.999999974752427E-07)
		{
			num9 = Math.Max(num9, num10 / 2f + l.Margin);
		}
		c.DrawText(text2, num9, num3 + l.LabelFontSize / 2.5f, SKTextAlign.Center, _labelFont, _labelPaint);
	}

	private void DrawLinearGaugeRanges(SKCanvas c, GaugeLayout l, double min, double max)
	{
		float total = l.ScaleLength;
		float fallback = l.ScaleThickness * 1.44f;
		float val = FromPerMille(ViewModel.GaugeRangesThickness * 2.0, (float)Math.Min(Width, Height), fallback);
		val = Math.Max(1f, val);
		float half = val * 0.5f;
		DrawZone(ViewModel.GaugeBlueRangeVisible, ViewModel.GaugeBlueRangeStartValue, ViewModel.GaugeBlueRangeEndValue, ViewModel.GaugeBlueRangeColor);
		DrawZone(ViewModel.GaugeGreenRangeVisible, ViewModel.GaugeGreenRangeStartValue, ViewModel.GaugeGreenRangeEndValue, ViewModel.GaugeGreenRangeColor);
		DrawZone(ViewModel.GaugeRedRangeVisible, ViewModel.GaugeRedRangeStartValue, ViewModel.GaugeRedRangeEndValue, ViewModel.GaugeRedRangeColor);
		void DrawZone(bool vis, double num, double num2, Color col)
		{
			if (vis)
			{
				num = Math.Max(min, Math.Min(max, num));
				num2 = Math.Max(min, Math.Min(max, num2));
				if (num2 < num)
				{
					double num3 = num2;
					num2 = num;
					num = num3;
				}
				float num4 = (float)((num - min) / (max - min));
				float num5 = (float)((num2 - min) / (max - min));
				_rangePaint.Color = GetColorOrDefault(col, 2151992388u);
				if (l.IsHorizontal)
				{
					float num6 = l.ScaleStartX + num4 * total;
					float num7 = l.ScaleStartX + num5 * total;
					float num8 = l.ScaleStartY - half;
					float num9 = l.ScaleStartY + half;
					c.DrawRect(SKRect.Create(num6, num8, Math.Max(0f, num7 - num6), Math.Max(0f, num9 - num8)), _rangePaint);
				}
				else
				{
					float num10 = l.ScaleStartY - num4 * total;
					float num11 = l.ScaleStartY - num5 * total;
					float num12 = l.ScaleStartX - half;
					float num13 = l.ScaleStartX + half;
					c.DrawRect(SKRect.Create(num12, Math.Min(num10, num11), Math.Max(0f, num13 - num12), Math.Abs(num10 - num11)), _rangePaint);
				}
			}
		}
	}

	private void DrawLinearGaugeRanges_old(SKCanvas c, GaugeLayout l, double min, double max)
	{
		float zoneMargin = l.ScaleThickness * 0.22f;
		float total = l.ScaleLength;
		DrawZone(ViewModel.GaugeBlueRangeVisible, ViewModel.GaugeBlueRangeStartValue, ViewModel.GaugeBlueRangeEndValue, ViewModel.GaugeBlueRangeColor);
		DrawZone(ViewModel.GaugeGreenRangeVisible, ViewModel.GaugeGreenRangeStartValue, ViewModel.GaugeGreenRangeEndValue, ViewModel.GaugeGreenRangeColor);
		DrawZone(ViewModel.GaugeRedRangeVisible, ViewModel.GaugeRedRangeStartValue, ViewModel.GaugeRedRangeEndValue, ViewModel.GaugeRedRangeColor);
		void DrawZone(bool vis, double num, double num2, Color col)
		{
			if (!vis)
			{
				return;
			}
			num = Math.Max(min, Math.Min(max, num));
			num2 = Math.Max(min, Math.Min(max, num2));
			if (num2 < num)
			{
				double num3 = num2;
				num2 = num;
				num = num3;
			}
			float num4 = (float)((num - min) / (max - min));
			float num5 = (float)((num2 - min) / (max - min));
			using SKPaint sKPaint = new SKPaint
			{
				IsAntialias = true,
				Style = SKPaintStyle.Fill,
				Color = GetColorOrDefault(col, 2151992388u)
			};
			if (l.IsHorizontal)
			{
				float num6 = l.ScaleStartX + num4 * total;
				float num7 = l.ScaleStartX + num5 * total;
				float num8 = l.ScaleStartY - l.ScaleThickness / 2f - zoneMargin;
				float num9 = l.ScaleStartY + l.ScaleThickness / 2f + zoneMargin;
				c.DrawRect(SKRect.Create(num6, num8, num7 - num6, num9 - num8), sKPaint);
			}
			else
			{
				float num10 = l.ScaleStartY - num4 * total;
				float num11 = l.ScaleStartY - num5 * total;
				float num12 = l.ScaleStartX - l.ScaleThickness / 2f - zoneMargin;
				float num13 = l.ScaleStartX + l.ScaleThickness / 2f + zoneMargin;
				c.DrawRect(SKRect.Create(num12, num11, num13 - num12, num10 - num11), sKPaint);
			}
		}
	}

	protected override void OnHandlerChanged()
	{
		base.OnHandlerChanged();
		if (_isDisposed || Handler == null)
		{
			return;
		}
		if (_ticker == null)
		{
			if (OperatingSystem.IsAndroid())
			{
				_ticker = PlatformHelper.DroidService.CreateFrameTicker();
			}
			else if (OperatingSystem.IsIOS())
			{
				_ticker = PlatformHelper.IOSService.CreateFrameTicker();
			}
			else
			{
				IDispatcher dispatcher = Dispatcher ?? Application.Current?.Dispatcher;
				if (dispatcher != null)
				{
					_ticker = new DispatcherTicker(dispatcher);
				}
			}
			if (_ticker != null)
			{
				_ownsTicker = true;
				_ticker.Tick += OnFrameTick;
			}
		}
		SubscribeViewModel(ViewModel);
		MarkAllDirty();
		InvalidateSurface();
	}

	private void DisposeTicker()
	{
		IFrameTicker ticker = _ticker;
		_ticker = null;
		if (ticker == null)
		{
			_ownsTicker = false;
			return;
		}
		try
		{
			ticker.Tick -= OnFrameTick;
		}
		catch
		{
		}
		try
		{
			ticker.Stop();
		}
		catch
		{
		}
		if (_ownsTicker)
		{
			try
			{
				ticker.Dispose();
			}
			catch
			{
			}
		}
		_ownsTicker = false;
	}

	private void OnFrameTick(double dt)
	{
		if (!MainThread.IsMainThread)
		{
			IFrameTicker ticker = _ticker;
			MainThread.BeginInvokeOnMainThread(() =>
			{
				if (_ticker == ticker)
				{
					OnFrameTick(dt);
				}
			});
		}
		else if (!_isDisposed && Handler != null && _lastViewModel != null)
		{
			StepAnimation(dt);
			InvalidateSurface();
		}
	}

	private void StepAnimation(double dt)
	{
		if (dt < 0.0)
		{
			dt = 0.0;
		}
		if (dt > 1.0 / 15.0)
		{
			dt = 1.0 / 15.0;
		}
		bool flag = ViewModel?.AnimateNeedle ?? true;
		if (ViewModel?.LiveDataModels != null)
		{
			foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
			{
				if (!_pointerStates.TryGetValue(liveDataModel, out PointerState value))
				{
					double num = (double.IsFinite(liveDataModel.FloatValue) ? liveDataModel.FloatValue : ViewModel.Minimum);
					if (!double.IsFinite(num))
					{
						num = 0.0;
					}
					value = (_pointerStates[liveDataModel] = new PointerState
					{
						Current = num,
						Target = num
					});
				}
				double target = liveDataModel.FloatValue;
				if (!double.IsFinite(target))
				{
					target = (double.IsFinite(ViewModel.Minimum) ? ViewModel.Minimum : 0.0);
				}
				if (flag)
				{
					value.Target = target;
				}
				else
				{
					value.Current = (value.Target = target);
				}
			}
		}
		if (!flag)
		{
			return;
		}
		double num2 = Math.Max((ViewModel?.AnimationSpeedMs ?? 180.0) / 1000.0, 0.06);
		double num3 = 1.0 - Math.Exp((0.0 - dt) / num2);
		bool flag2 = false;
		foreach (PointerState value2 in _pointerStates.Values)
		{
			double num4 = value2.Target - value2.Current;
			if (!(Math.Abs(num4) < 0.0001))
			{
				value2.Current += num4 * num3;
				if (Math.Abs(value2.Target - value2.Current) >= 0.0001)
				{
					flag2 = true;
				}
				else
				{
					value2.Current = value2.Target;
				}
			}
		}
		if (!flag2)
		{
			_ticker?.Stop();
		}
	}

	protected override void OnHandlerChanging(HandlerChangingEventArgs args)
	{
		SubscribeViewModel(null);
		DisposeTicker();
		base.OnHandlerChanging(args);
	}

	private void DrawLinearIndicators(SKCanvas c, GaugeLayout l, double min, double max)
	{
		ObservableCollection<LiveDataChartModelV2> liveDataModels = ViewModel.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0)
		{
			return;
		}
		int count = liveDataModels.Count;
		float num = l.ScaleThickness - l.IndicatorMargin * 2f;
		float num2 = Math.Max(2f, num / (float)count);
		float num3 = l.LabelFontSize * 1.35f;
		for (int num4 = 0; num4 < count; num4++)
		{
			LiveDataChartModelV2 liveDataChartModelV = liveDataModels[num4];
			double val = ((!_pointerStates.TryGetValue(liveDataChartModelV, out PointerState value)) ? liveDataChartModelV.FloatValue : value.Current);
			val = Math.Min(max, Math.Max(min, val));
			float num5 = (float)((val - min) / (max - min));
			float num6 = l.IndicatorMargin + num2 * (float)num4 + num2 / 2f;
			SKColor colorOrDefault = GetColorOrDefault(liveDataChartModelV.ItemColor, 4294936576u);
			LinearGaugeIndicatorStyle indicatorStyle = IndicatorStyle;
			if ((indicatorStyle == LinearGaugeIndicatorStyle.Fill || indicatorStyle == LinearGaugeIndicatorStyle.FillAndLine) ? true : false)
			{
				_indicatorPaint.Style = SKPaintStyle.Stroke;
				_indicatorPaint.StrokeCap = SKStrokeCap.Butt;
				_indicatorPaint.StrokeWidth = num2 * 0.92f;
				_indicatorPaint.Color = colorOrDefault;
				if (l.IsHorizontal)
				{
					float num7 = l.ScaleStartY - l.ScaleThickness / 2f + num6;
					c.DrawLine(l.ScaleStartX, num7, l.ScaleStartX + num5 * l.ScaleLength, num7, _indicatorPaint);
				}
				else
				{
					float num8 = l.ScaleStartX - l.ScaleThickness / 2f + num6;
					c.DrawLine(num8, l.ScaleStartY, num8, l.ScaleStartY - num5 * l.ScaleLength, _indicatorPaint);
				}
			}
			indicatorStyle = IndicatorStyle;
			if ((uint)(indicatorStyle - 1) <= 1u)
			{
				_indicatorPaint.StrokeWidth = l.LineIndicatorThicknessPx;
				_indicatorPaint.Style = SKPaintStyle.Stroke;
				_indicatorPaint.Color = colorOrDefault;
				if (l.IsHorizontal)
				{
					float num9 = l.ScaleStartX + num5 * l.ScaleLength;
					float num10 = l.ScaleStartY - l.ScaleThickness / 2f + num6 - num3 / 2f;
					c.DrawLine(num9, num10, num9, num10 + num3, _indicatorPaint);
				}
				else
				{
					float num11 = l.ScaleStartY - num5 * l.ScaleLength;
					float num12 = l.ScaleStartX - l.ScaleThickness / 2f + num6 - num3 / 2f;
					c.DrawLine(num12, num11, num12 + num3, num11, _indicatorPaint);
				}
			}
		}
	}

	private void DrawLinearMinMaxPointers(SKCanvas c, GaugeLayout l, double min, double max)
	{
		DashboardItemViewModel viewModel = ViewModel;
		if (viewModel == null || !viewModel.ShowMinMaxPointers)
		{
			return;
		}
		ObservableCollection<LiveDataChartModelV2> liveDataModels = ViewModel.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0 || !double.IsFinite(min) || !double.IsFinite(max))
		{
			return;
		}
		double num = max - min;
		if (!double.IsFinite(num) || Math.Abs(num) <= double.Epsilon)
		{
			return;
		}
		bool flag = liveDataModels.Count == 1;
		float num2 = Clamp(l.TickLength * 1.25f, 6f * _density, Math.Max(6f * _density, l.LabelFontSize * 0.95f));
		float markerHalfWidth = num2 * 0.6f;
		for (int num3 = 0; num3 < liveDataModels.Count; num3++)
		{
			LiveDataChartModelV2 liveDataChartModelV = liveDataModels[num3];
			if (liveDataChartModelV != null)
			{
				SKColor color = (flag ? GetColorOrDefault(ViewModel.MinMaxPointersColor, 4294936576u) : GetColorOrDefault(liveDataChartModelV.ItemColor, 4294936576u));
				if (color.Alpha != 0)
				{
					DrawLinearMinMaxPointerValue(c, l, liveDataChartModelV.MinimumTotal, min, max, num, num2, markerHalfWidth, color);
					DrawLinearMinMaxPointerValue(c, l, liveDataChartModelV.MaximumTotal, min, max, num, num2, markerHalfWidth, color);
				}
			}
		}
	}

	private void DrawLinearMinMaxPointerValue(SKCanvas c, GaugeLayout l, double value, double min, double max, double range, float markerLength, float markerHalfWidth, SKColor color)
	{
		if (double.IsFinite(value))
		{
			float num = (float)((ClampToRange(value, min, max) - min) / range);
			num = Clamp(num, 0f, 1f);
			_minMaxPointerPaint.Color = color;
			_minMaxPointerPath.Reset();
			if (l.IsHorizontal)
			{
				float num2 = l.ScaleStartX + num * l.ScaleLength;
				float num3 = l.ScaleStartY - l.ScaleThickness * 0.5f;
				float num4 = num3 - markerLength;
				_minMaxPointerPath.MoveTo(num2, num3);
				_minMaxPointerPath.LineTo(num2 - markerHalfWidth, num4);
				_minMaxPointerPath.LineTo(num2 + markerHalfWidth, num4);
				_minMaxPointerPath.Close();
			}
			else
			{
				float num5 = l.ScaleStartY - num * l.ScaleLength;
				float num6 = l.ScaleStartX - l.ScaleThickness * 0.5f;
				float num7 = num6 - markerLength;
				_minMaxPointerPath.MoveTo(num6, num5);
				_minMaxPointerPath.LineTo(num7, num5 - markerHalfWidth);
				_minMaxPointerPath.LineTo(num7, num5 + markerHalfWidth);
				_minMaxPointerPath.Close();
			}
			c.DrawPath(_minMaxPointerPath, _minMaxPointerPaint);
		}
	}

	private static double ClampToRange(double value, double min, double max)
	{
		if (min <= max)
		{
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}
		if (value < max)
		{
			return max;
		}
		if (value > min)
		{
			return min;
		}
		return value;
	}

	private double CalculateAutoInterval(double min, double max, float px, float font)
	{
		float num = font * 2f;
		int num2 = Math.Max(2, (int)(px / num));
		double num3 = Math.Abs(max - min);
		if (num3 <= 0.0 || num2 < 2)
		{
			return 1.0;
		}
		double num4 = num3 / (double)(num2 - 1);
		double num5 = Math.Pow(10.0, Math.Floor(Math.Log10(num4)));
		return Math.Ceiling(num4 / num5) * num5;
	}

	private static SKColor GetColorOrDefault(Color c, uint fallback)
	{
		return c?.ToSKColor() ?? new SKColor(fallback);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float FromPerMille(double perMille, float basis, float fallback)
	{
		if (!(perMille > 0.0))
		{
			return fallback;
		}
		return basis * (float)(perMille / 1000.0);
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
			DisposeTicker();
			SubscribeViewModel(null);
			_scalePaint.ColorFilter = null;
			_scalePaint.Shader = null;
			_scaleColorFilter?.Dispose();
			_scaleColorFilter = null;
			_scalePaint.Dispose();
			_tickPaint.Dispose();
			_labelPaint.Dispose();
			_labelFont.Dispose();
			_indicatorPaint.Dispose();
			_minMaxPointerPaint.Dispose();
			_minMaxPointerPath.Dispose();
			_rangePaint.Dispose();
		}
	}
}
