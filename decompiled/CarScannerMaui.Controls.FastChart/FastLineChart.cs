using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using CarScannerMaui.Dashboard.Models;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace CarScannerMaui.Controls.FastChart;

public class FastLineChart : SKCanvasView, IDisposable
{
	public static readonly BindableProperty LinesProperty = BindableProperty.Create("Lines", typeof(ObservableCollection<ChartLineSource>), typeof(FastLineChart), null, BindingMode.OneWay, null, OnLinesChanged, null, null, (BindableObject _) => new ObservableCollection<ChartLineSource>());

	public static readonly BindableProperty ChartTypeProperty = BindableProperty.Create("ChartType", typeof(ChartItemTypes), typeof(FastLineChart), ChartItemTypes.Line, BindingMode.OneWay, null, OnDataChanged);

	public static readonly BindableProperty DisplayedTimeRangeSecondsProperty = BindableProperty.Create("DisplayedTimeRangeSeconds", typeof(double?), typeof(FastLineChart), null, BindingMode.OneWay, null, OnDataChanged);

	public static readonly BindableProperty TopPaddingProperty = BindableProperty.Create("TopPadding", typeof(double), typeof(FastLineChart), 3.0, BindingMode.OneWay, null, OnDataChanged);

	public static readonly BindableProperty BottomPaddingProperty = BindableProperty.Create("BottomPadding", typeof(double), typeof(FastLineChart), 0.0, BindingMode.OneWay, null, OnDataChanged);

	private FastLineChartDrawable _drawable;

	private volatile bool _needsRecalculation;

	private Timer _recalcTimer;

	private readonly int _recalcIntervalMs = 33;

	private int _recalcDispatchScheduled;

	private bool _disposed;

	private ObservableCollection<ChartLineSource> _attachedLines;

	private readonly HashSet<INotifyCollectionChanged> _subscriptions = new HashSet<INotifyCollectionChanged>();

	public static readonly BindableProperty XAxisLabelColorProperty = BindableProperty.Create("XAxisLabelColor", typeof(Color), typeof(FastLineChart), Colors.Black, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.LabelColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty XAxisLabelFontSizeProperty = BindableProperty.Create("XAxisLabelFontSize", typeof(double), typeof(FastLineChart), 11.0, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.LabelFontSize = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty XAxisLabelFormatProperty = BindableProperty.Create("XAxisLabelFormat", typeof(string), typeof(FastLineChart), "m\\:ss", BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.LabelFormat = (string)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty XAxisLineColorProperty = BindableProperty.Create("XAxisLineColor", typeof(Color), typeof(FastLineChart), Colors.Gray, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.AxisLineColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty XAxisLineThicknessProperty = BindableProperty.Create("XAxisLineThickness", typeof(double), typeof(FastLineChart), 1.0, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.AxisLineThickness = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty XAxisGridLineColorProperty = BindableProperty.Create("XAxisGridLineColor", typeof(Color), typeof(FastLineChart), Colors.LightGray, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.GridLineColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty XAxisGridLineThicknessProperty = BindableProperty.Create("XAxisGridLineThickness", typeof(double), typeof(FastLineChart), 0.5, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.XAxis.GridLineThickness = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisLabelColorProperty = BindableProperty.Create("MainYAxisLabelColor", typeof(Color), typeof(FastLineChart), Colors.Black, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.LabelColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisLabelFontSizeProperty = BindableProperty.Create("MainYAxisLabelFontSize", typeof(double), typeof(FastLineChart), 11.0, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.LabelFontSize = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisLabelFormatProperty = BindableProperty.Create("MainYAxisLabelFormat", typeof(string), typeof(FastLineChart), "F1", BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.LabelFormat = (string)obj;
		fastLineChart._drawable.InvalidateYAxisCache();
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisLineColorProperty = BindableProperty.Create("MainYAxisLineColor", typeof(Color), typeof(FastLineChart), Colors.Gray, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.AxisLineColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisLineThicknessProperty = BindableProperty.Create("MainYAxisLineThickness", typeof(double), typeof(FastLineChart), 1.0, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.AxisLineThickness = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisGridLineColorProperty = BindableProperty.Create("MainYAxisGridLineColor", typeof(Color), typeof(FastLineChart), Colors.LightGray, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.GridLineColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisGridLineThicknessProperty = BindableProperty.Create("MainYAxisGridLineThickness", typeof(double), typeof(FastLineChart), 0.5, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.GridLineThickness = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisVisibilityProperty = BindableProperty.Create("AdditionalYAxisVisibility", typeof(bool), typeof(FastLineChart), false, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.IsVisible = (bool)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisLabelColorProperty = BindableProperty.Create("AdditionalYAxisLabelColor", typeof(Color), typeof(FastLineChart), Colors.Black, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.LabelColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisLabelFontSizeProperty = BindableProperty.Create("AdditionalYAxisLabelFontSize", typeof(double), typeof(FastLineChart), 11.0, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.LabelFontSize = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisLabelFormatProperty = BindableProperty.Create("AdditionalYAxisLabelFormat", typeof(string), typeof(FastLineChart), "F1", BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.LabelFormat = (string)obj;
		fastLineChart._drawable.InvalidateYAxisCache();
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisLineColorProperty = BindableProperty.Create("AdditionalYAxisLineColor", typeof(Color), typeof(FastLineChart), Colors.Gray, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.AxisLineColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisLineThicknessProperty = BindableProperty.Create("AdditionalYAxisLineThickness", typeof(double), typeof(FastLineChart), 1.0, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.AxisLineThickness = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisGridLineColorProperty = BindableProperty.Create("AdditionalYAxisGridLineColor", typeof(Color), typeof(FastLineChart), Colors.LightGray, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.GridLineColor = (Color)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisGridLineThicknessProperty = BindableProperty.Create("AdditionalYAxisGridLineThickness", typeof(double), typeof(FastLineChart), 0.5, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.GridLineThickness = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisManualMinProperty = BindableProperty.Create("MainYAxisManualMin", typeof(double), typeof(FastLineChart), double.NaN, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.ManualMin = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisManualMaxProperty = BindableProperty.Create("MainYAxisManualMax", typeof(double), typeof(FastLineChart), double.NaN, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.ManualMax = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisManualMinProperty = BindableProperty.Create("AdditionalYAxisManualMin", typeof(double), typeof(FastLineChart), double.NaN, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.ManualMin = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty AdditionalYAxisManualMaxProperty = BindableProperty.Create("AdditionalYAxisManualMax", typeof(double), typeof(FastLineChart), double.NaN, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.ManualMax = (double)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty ChartLineWidthProperty = BindableProperty.Create("ChartLineWidth", typeof(double), typeof(FastLineChart), 2.0);

	public static readonly BindableProperty YAxisUseCustomIntervalProperty = BindableProperty.Create("YAxisUseCustomInterval", typeof(bool), typeof(FastLineChart), false, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		((FastLineChart)bindableObject).UpdateYAxisManualStep();
	});

	public static readonly BindableProperty YAxisCustomIntervalProperty = BindableProperty.Create("YAxisCustomInterval", typeof(double), typeof(FastLineChart), double.NaN, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		((FastLineChart)bindableObject).UpdateYAxisManualStep();
	});

	public static readonly BindableProperty AdditionalYAxisUnitsProperty = BindableProperty.Create("AdditionalYAxisUnits", typeof(string), typeof(FastLineChart), "", BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.AdditionalYAxis.Units = (string)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty MainYAxisUnitsProperty = BindableProperty.Create("MainYAxisUnits", typeof(string), typeof(FastLineChart), "", BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart.MainYAxis.Units = (string)obj;
		fastLineChart.DebouncedRequestRecalculation();
	});

	public static readonly BindableProperty ShowUnitsOnYAxesProperty = BindableProperty.Create("ShowUnitsOnYAxes", typeof(bool), typeof(FastLineChart), true, BindingMode.OneWay, null, (BindableObject bindableObject, object obj2, object obj) =>
	{
		FastLineChart fastLineChart = (FastLineChart)bindableObject;
		fastLineChart._drawable.ShowUnitsOnYAxes = (bool)obj;
		fastLineChart._drawable.InvalidateYAxisCache();
		fastLineChart.DebouncedRequestRecalculation();
	});

	public ObservableCollection<ChartLineSource> Lines
	{
		get
		{
			return (ObservableCollection<ChartLineSource>)GetValue(LinesProperty);
		}
		set
		{
			SetValue(LinesProperty, value);
		}
	}

	public ChartItemTypes ChartType
	{
		get
		{
			return (ChartItemTypes)GetValue(ChartTypeProperty);
		}
		set
		{
			SetValue(ChartTypeProperty, value);
		}
	}

	public double? DisplayedTimeRangeSeconds
	{
		get
		{
			return (double?)GetValue(DisplayedTimeRangeSecondsProperty);
		}
		set
		{
			SetValue(DisplayedTimeRangeSecondsProperty, value);
		}
	}

	public double TopPadding
	{
		get
		{
			return (double)GetValue(TopPaddingProperty);
		}
		set
		{
			SetValue(TopPaddingProperty, value);
		}
	}

	public double BottomPadding
	{
		get
		{
			return (double)GetValue(BottomPaddingProperty);
		}
		set
		{
			SetValue(BottomPaddingProperty, value);
		}
	}

	public FastLineChartYAxis MainYAxis { get; }

	public FastLineChartYAxis AdditionalYAxis { get; }

	public FastLineChartXAxis XAxis { get; }

	public Color XAxisLabelColor
	{
		get
		{
			return (Color)GetValue(XAxisLabelColorProperty);
		}
		set
		{
			SetValue(XAxisLabelColorProperty, value);
		}
	}

	public double XAxisLabelFontSize
	{
		get
		{
			return (double)GetValue(XAxisLabelFontSizeProperty);
		}
		set
		{
			SetValue(XAxisLabelFontSizeProperty, value);
		}
	}

	public string XAxisLabelFormat
	{
		get
		{
			return (string)GetValue(XAxisLabelFormatProperty);
		}
		set
		{
			SetValue(XAxisLabelFormatProperty, value);
		}
	}

	public Color XAxisLineColor
	{
		get
		{
			return (Color)GetValue(XAxisLineColorProperty);
		}
		set
		{
			SetValue(XAxisLineColorProperty, value);
		}
	}

	public double XAxisLineThickness
	{
		get
		{
			return (double)GetValue(XAxisLineThicknessProperty);
		}
		set
		{
			SetValue(XAxisLineThicknessProperty, value);
		}
	}

	public Color XAxisGridLineColor
	{
		get
		{
			return (Color)GetValue(XAxisGridLineColorProperty);
		}
		set
		{
			SetValue(XAxisGridLineColorProperty, value);
		}
	}

	public double XAxisGridLineThickness
	{
		get
		{
			return (double)GetValue(XAxisGridLineThicknessProperty);
		}
		set
		{
			SetValue(XAxisGridLineThicknessProperty, value);
		}
	}

	public Color MainYAxisLabelColor
	{
		get
		{
			return (Color)GetValue(MainYAxisLabelColorProperty);
		}
		set
		{
			SetValue(MainYAxisLabelColorProperty, value);
		}
	}

	public double MainYAxisLabelFontSize
	{
		get
		{
			return (double)GetValue(MainYAxisLabelFontSizeProperty);
		}
		set
		{
			SetValue(MainYAxisLabelFontSizeProperty, value);
		}
	}

	public string MainYAxisLabelFormat
	{
		get
		{
			return (string)GetValue(MainYAxisLabelFormatProperty);
		}
		set
		{
			SetValue(MainYAxisLabelFormatProperty, value);
		}
	}

	public Color MainYAxisLineColor
	{
		get
		{
			return (Color)GetValue(MainYAxisLineColorProperty);
		}
		set
		{
			SetValue(MainYAxisLineColorProperty, value);
		}
	}

	public double MainYAxisLineThickness
	{
		get
		{
			return (double)GetValue(MainYAxisLineThicknessProperty);
		}
		set
		{
			SetValue(MainYAxisLineThicknessProperty, value);
		}
	}

	public Color MainYAxisGridLineColor
	{
		get
		{
			return (Color)GetValue(MainYAxisGridLineColorProperty);
		}
		set
		{
			SetValue(MainYAxisGridLineColorProperty, value);
		}
	}

	public double MainYAxisGridLineThickness
	{
		get
		{
			return (double)GetValue(MainYAxisGridLineThicknessProperty);
		}
		set
		{
			SetValue(MainYAxisGridLineThicknessProperty, value);
		}
	}

	public bool AdditionalYAxisVisibility
	{
		get
		{
			return (bool)GetValue(AdditionalYAxisVisibilityProperty);
		}
		set
		{
			SetValue(AdditionalYAxisVisibilityProperty, value);
		}
	}

	public Color AdditionalYAxisLabelColor
	{
		get
		{
			return (Color)GetValue(AdditionalYAxisLabelColorProperty);
		}
		set
		{
			SetValue(AdditionalYAxisLabelColorProperty, value);
		}
	}

	public double AdditionalYAxisLabelFontSize
	{
		get
		{
			return (double)GetValue(AdditionalYAxisLabelFontSizeProperty);
		}
		set
		{
			SetValue(AdditionalYAxisLabelFontSizeProperty, value);
		}
	}

	public string AdditionalYAxisLabelFormat
	{
		get
		{
			return (string)GetValue(AdditionalYAxisLabelFormatProperty);
		}
		set
		{
			SetValue(AdditionalYAxisLabelFormatProperty, value);
		}
	}

	public Color AdditionalYAxisLineColor
	{
		get
		{
			return (Color)GetValue(AdditionalYAxisLineColorProperty);
		}
		set
		{
			SetValue(AdditionalYAxisLineColorProperty, value);
		}
	}

	public double AdditionalYAxisLineThickness
	{
		get
		{
			return (double)GetValue(AdditionalYAxisLineThicknessProperty);
		}
		set
		{
			SetValue(AdditionalYAxisLineThicknessProperty, value);
		}
	}

	public Color AdditionalYAxisGridLineColor
	{
		get
		{
			return (Color)GetValue(AdditionalYAxisGridLineColorProperty);
		}
		set
		{
			SetValue(AdditionalYAxisGridLineColorProperty, value);
		}
	}

	public double AdditionalYAxisGridLineThickness
	{
		get
		{
			return (double)GetValue(AdditionalYAxisGridLineThicknessProperty);
		}
		set
		{
			SetValue(AdditionalYAxisGridLineThicknessProperty, value);
		}
	}

	public double MainYAxisManualMin
	{
		get
		{
			return MainYAxis.ManualMin;
		}
		set
		{
			SetValue(MainYAxisManualMinProperty, value);
		}
	}

	public double MainYAxisManualMax
	{
		get
		{
			return MainYAxis.ManualMax;
		}
		set
		{
			SetValue(MainYAxisManualMaxProperty, value);
		}
	}

	public double AdditionalYAxisManualMin
	{
		get
		{
			return AdditionalYAxis.ManualMin;
		}
		set
		{
			SetValue(AdditionalYAxisManualMinProperty, value);
		}
	}

	public double AdditionalYAxisManualMax
	{
		get
		{
			return AdditionalYAxis.ManualMax;
		}
		set
		{
			SetValue(AdditionalYAxisManualMaxProperty, value);
		}
	}

	public double ChartLineWidth
	{
		get
		{
			return (double)GetValue(ChartLineWidthProperty);
		}
		set
		{
			SetValue(ChartLineWidthProperty, value);
		}
	}

	public bool YAxisUseCustomInterval
	{
		get
		{
			return (bool)GetValue(YAxisUseCustomIntervalProperty);
		}
		set
		{
			SetValue(YAxisUseCustomIntervalProperty, value);
		}
	}

	public double YAxisCustomInterval
	{
		get
		{
			return (double)GetValue(YAxisCustomIntervalProperty);
		}
		set
		{
			SetValue(YAxisCustomIntervalProperty, value);
		}
	}

	public string AdditionalYAxisUnits
	{
		get
		{
			return (string)GetValue(AdditionalYAxisUnitsProperty);
		}
		set
		{
			SetValue(AdditionalYAxisUnitsProperty, value);
		}
	}

	public string MainYAxisUnits
	{
		get
		{
			return (string)GetValue(MainYAxisUnitsProperty);
		}
		set
		{
			SetValue(MainYAxisUnitsProperty, value);
		}
	}

	public bool ShowUnitsOnYAxes
	{
		get
		{
			return (bool)GetValue(ShowUnitsOnYAxesProperty);
		}
		set
		{
			SetValue(ShowUnitsOnYAxesProperty, value);
		}
	}

	public FastLineChart()
	{
		MainYAxis = new FastLineChartYAxis();
		AdditionalYAxis = new FastLineChartYAxis
		{
			IsVisible = false
		};
		XAxis = new FastLineChartXAxis();
		MainYAxis.OnChanged += DebouncedRequestRecalculation;
		AdditionalYAxis.OnChanged += DebouncedRequestRecalculation;
		XAxis.OnChanged += DebouncedRequestRecalculation;
		_drawable = new FastLineChartDrawable();
		_drawable.OnPrepared += InvalidateGraphicsView;
	}

	protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
	{
		if (_disposed || Handler == null || e.Info.Width <= 0 || e.Info.Height <= 0 || (long)e.Info.Width * (long)e.Info.Height > 16777216)
		{
			return;
		}
		_drawable.Draw(e, Width, Height);
		if (_drawable._data == null)
		{
			ObservableCollection<ChartLineSource> lines = Lines;
			if (lines != null && lines.Count > 0)
			{
				MarkNeedsRecalculation();
			}
		}
	}

	private void MarkNeedsRecalculation()
	{
		if (!_disposed)
		{
			_needsRecalculation = true;
		}
	}

	private void RecalcTimerCallback(object state)
	{
		if (_disposed || !_needsRecalculation || Interlocked.CompareExchange(ref _recalcDispatchScheduled, 1, 0) != 0)
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			try
			{
				if (!_disposed && Handler != null && IsVisible && _needsRecalculation)
				{
					_needsRecalculation = false;
					RequestRecalculation();
				}
			}
			finally
			{
				Interlocked.Exchange(ref _recalcDispatchScheduled, 0);
			}
		});
	}

	private void DebouncedRequestRecalculation()
	{
		MarkNeedsRecalculation();
	}

	protected override void OnHandlerChanged()
	{
		base.OnHandlerChanged();
		if (!_disposed && Handler != null)
		{
			AttachLinesHandlers(Lines);
			if (_recalcTimer == null)
			{
				_recalcTimer = new Timer(RecalcTimerCallback, null, _recalcIntervalMs, _recalcIntervalMs);
			}
			MarkNeedsRecalculation();
		}
	}

	protected override void OnHandlerChanging(HandlerChangingEventArgs args)
	{
		StopRecalcTimer();
		DetachLinesHandlers(_attachedLines);
		base.OnHandlerChanging(args);
	}

	private void StopRecalcTimer()
	{
		Timer recalcTimer = _recalcTimer;
		_recalcTimer = null;
		recalcTimer?.Dispose();
	}

	private static void OnDataChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is FastLineChart fastLineChart)
		{
			fastLineChart.DebouncedRequestRecalculation();
		}
	}

	private static void OnLinesChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is FastLineChart { _disposed: false } fastLineChart)
		{
			fastLineChart.DetachLinesHandlers(fastLineChart._attachedLines);
			if (fastLineChart.Handler != null)
			{
				fastLineChart.AttachLinesHandlers(newValue as ObservableCollection<ChartLineSource>);
			}
			fastLineChart.DebouncedRequestRecalculation();
		}
	}

	private void RequestRecalculation()
	{
		if (!_disposed && Handler != null)
		{
			_drawable.Lines = Lines;
			_drawable.ChartType = ChartType;
			_drawable.DisplayedTimeRangeSeconds = DisplayedTimeRangeSeconds;
			_drawable.MainYAxis = MainYAxis;
			_drawable.AdditionalYAxis = AdditionalYAxis;
			_drawable.XAxis = XAxis;
			_drawable.TopPadding = TopPadding;
			_drawable.BottomPadding = BottomPadding;
			_drawable.ChartLineWidth = (float)ChartLineWidth;
			_drawable.PrepareChartData();
		}
	}

	private void InvalidateGraphicsView()
	{
		if (_disposed)
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			if (!_disposed && Handler != null)
			{
				InvalidateSurface();
			}
		});
	}

	public void UnsubscribeAndClear()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(Dispose);
		}
		else if (!_disposed)
		{
			_disposed = true;
			StopRecalcTimer();
			DetachLinesHandlers(_attachedLines);
			MainYAxis.OnChanged -= DebouncedRequestRecalculation;
			AdditionalYAxis.OnChanged -= DebouncedRequestRecalculation;
			XAxis.OnChanged -= DebouncedRequestRecalculation;
			_drawable.OnPrepared -= InvalidateGraphicsView;
			_drawable.Dispose();
		}
	}

	private void OnLineItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		DebouncedRequestRecalculation();
	}

	private void UpdateYAxisManualStep()
	{
		double manualStep = ((YAxisUseCustomInterval && double.IsFinite(YAxisCustomInterval) && YAxisCustomInterval > 0.0) ? YAxisCustomInterval : double.NaN);
		MainYAxis.ManualStep = manualStep;
		AdditionalYAxis.ManualStep = manualStep;
		_drawable.InvalidateYAxisCache();
		DebouncedRequestRecalculation();
	}

	private void AttachLinesHandlers(ObservableCollection<ChartLineSource> lines)
	{
		if (_disposed || lines == null || lines == _attachedLines)
		{
			return;
		}
		DetachLinesHandlers(_attachedLines);
		_attachedLines = lines;
		lines.CollectionChanged += Lines_CollectionChanged;
		foreach (ChartLineSource line in lines)
		{
			TrySubscribeLineItems(line);
		}
	}

	private void DetachLinesHandlers(ObservableCollection<ChartLineSource> lines)
	{
		if (lines == null)
		{
			return;
		}
		lines.CollectionChanged -= Lines_CollectionChanged;
		foreach (INotifyCollectionChanged subscription in _subscriptions)
		{
			subscription.CollectionChanged -= OnLineItemsChanged;
		}
		_subscriptions.Clear();
		if (_attachedLines == lines)
		{
			_attachedLines = null;
		}
	}

	private void Lines_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (_disposed || sender != _attachedLines)
		{
			return;
		}
		HashSet<INotifyCollectionChanged> hashSet = new HashSet<INotifyCollectionChanged>();
		foreach (ChartLineSource attachedLine in _attachedLines)
		{
			if (attachedLine?.Items is INotifyCollectionChanged item)
			{
				hashSet.Add(item);
			}
		}
		INotifyCollectionChanged[] array = _subscriptions.ToArray();
		foreach (INotifyCollectionChanged notifyCollectionChanged in array)
		{
			if (!hashSet.Contains(notifyCollectionChanged))
			{
				notifyCollectionChanged.CollectionChanged -= OnLineItemsChanged;
				_subscriptions.Remove(notifyCollectionChanged);
			}
		}
		foreach (INotifyCollectionChanged item2 in hashSet)
		{
			if (_subscriptions.Add(item2))
			{
				item2.CollectionChanged += OnLineItemsChanged;
			}
		}
		DebouncedRequestRecalculation();
	}

	private void TrySubscribeLineItems(ChartLineSource line)
	{
		if (line?.Items is INotifyCollectionChanged notifyCollectionChanged && _subscriptions.Add(notifyCollectionChanged))
		{
			notifyCollectionChanged.CollectionChanged += OnLineItemsChanged;
		}
	}

	private void TryUnsubscribeLineItems(ChartLineSource line)
	{
		if (line?.Items is INotifyCollectionChanged notifyCollectionChanged && _subscriptions.Remove(notifyCollectionChanged))
		{
			notifyCollectionChanged.CollectionChanged -= OnLineItemsChanged;
		}
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		if (!_disposed)
		{
			_drawable?.InvalidateYAxisCache();
		}
		base.OnSizeAllocated(width, height);
		if (!_disposed && width > 0.0 && height > 0.0)
		{
			MarkNeedsRecalculation();
		}
	}
}
