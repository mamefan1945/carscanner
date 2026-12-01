using System;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.PlatformAdapters;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;

namespace CarScannerMaui.Controls;

public sealed class AutoFitTwoLinesBehavior : Behavior<Label>
{
	public static readonly BindableProperty MinFontSizeProperty = BindableProperty.Create("MinFontSize", typeof(double), typeof(AutoFitTwoLinesBehavior), 10.0, BindingMode.OneWay, null, OnSettingsChanged);

	public static readonly BindableProperty MaxFontSizeProperty = BindableProperty.Create("MaxFontSize", typeof(double), typeof(AutoFitTwoLinesBehavior), 28.0, BindingMode.OneWay, null, OnSettingsChanged);

	public static readonly BindableProperty PrecisionProperty = BindableProperty.Create("Precision", typeof(double), typeof(AutoFitTwoLinesBehavior), 0.25, BindingMode.OneWay, null, OnSettingsChanged);

	private const double WidthTolerance = 0.75;

	private const double IosWidthSafetyMargin = 3.0;

	private Label? _label;

	private int _recalcVersion;

	private bool _internalSet;

	private double _lastObservedWidth = double.NaN;

	private double _lastMeasuredWidth = double.NaN;

	private string? _lastContextKey;

	private bool _hasMeasuredForContext;

	private double _fallbackMaxFontSize = 28.0;

	public double MinFontSize
	{
		get
		{
			return (double)GetValue(MinFontSizeProperty);
		}
		set
		{
			SetValue(MinFontSizeProperty, value);
		}
	}

	public double MaxFontSize
	{
		get
		{
			return (double)GetValue(MaxFontSizeProperty);
		}
		set
		{
			SetValue(MaxFontSizeProperty, value);
		}
	}

	public double Precision
	{
		get
		{
			return (double)GetValue(PrecisionProperty);
		}
		set
		{
			SetValue(PrecisionProperty, value);
		}
	}

	private static void OnSettingsChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is AutoFitTwoLinesBehavior autoFitTwoLinesBehavior)
		{
			autoFitTwoLinesBehavior.InvalidateContext();
		}
	}

	protected override void OnAttachedTo(Label bindable)
	{
		base.OnAttachedTo(bindable);
		_label = bindable;
		_fallbackMaxFontSize = (IsPositiveFinite(bindable.FontSize) ? bindable.FontSize : 28.0);
		ResetMeasurement();
		bindable.SizeChanged += OnSizeChanged;
		bindable.PropertyChanged += OnLabelPropertyChanged;
		bindable.Loaded += OnLoaded;
		bindable.Unloaded += OnUnloaded;
		bindable.HandlerChanging += OnHandlerChanging;
		bindable.HandlerChanged += OnHandlerChanged;
		if (bindable.IsLoaded)
		{
			RequestRecalc();
		}
	}

	protected override void OnDetachingFrom(Label bindable)
	{
		CancelPending();
		bindable.SizeChanged -= OnSizeChanged;
		bindable.PropertyChanged -= OnLabelPropertyChanged;
		bindable.Loaded -= OnLoaded;
		bindable.Unloaded -= OnUnloaded;
		bindable.HandlerChanging -= OnHandlerChanging;
		bindable.HandlerChanged -= OnHandlerChanged;
		_label = null;
		ResetMeasurement();
		base.OnDetachingFrom(bindable);
	}

	private void OnLoaded(object? sender, EventArgs e)
	{
		ResetMeasurement();
		RequestRecalc();
	}

	private void OnUnloaded(object? sender, EventArgs e)
	{
		CancelPending();
	}

	private void OnHandlerChanging(object? sender, HandlerChangingEventArgs e)
	{
		if (e.OldHandler != null)
		{
			CancelPending();
		}
	}

	private void OnHandlerChanged(object? sender, EventArgs e)
	{
		ResetMeasurement();
		RequestRecalc();
	}

	private void OnLabelPropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (_internalSet)
		{
			return;
		}
		if (e.PropertyName == Label.FontSizeProperty.PropertyName)
		{
			if (_label != null && IsPositiveFinite(_label.FontSize))
			{
				_fallbackMaxFontSize = _label.FontSize;
			}
			InvalidateContext();
		}
		else if (e.PropertyName == Label.TextProperty.PropertyName || e.PropertyName == Label.FormattedTextProperty.PropertyName || e.PropertyName == Label.FontFamilyProperty.PropertyName || e.PropertyName == Label.FontAttributesProperty.PropertyName || e.PropertyName == Label.CharacterSpacingProperty.PropertyName || e.PropertyName == Label.LineHeightProperty.PropertyName || e.PropertyName == VisualElement.FlowDirectionProperty.PropertyName || e.PropertyName == Label.HorizontalTextAlignmentProperty.PropertyName || e.PropertyName == "FontAutoScalingEnabled")
		{
			InvalidateContext();
		}
	}

	private void OnSizeChanged(object? sender, EventArgs e)
	{
		Label label = _label;
		if (label != null)
		{
			double width = label.Width;
			if (double.IsFinite(width) && !(width <= 1.0) && (!double.IsFinite(_lastObservedWidth) || !(Math.Abs(_lastObservedWidth - width) < 0.75)))
			{
				_lastObservedWidth = width;
				RequestRecalc();
			}
		}
	}

	private void InvalidateContext()
	{
		_lastContextKey = null;
		_hasMeasuredForContext = false;
		_lastMeasuredWidth = double.NaN;
		RequestRecalc();
	}

	private void ResetMeasurement()
	{
		_lastContextKey = null;
		_hasMeasuredForContext = false;
		_lastMeasuredWidth = double.NaN;
		_lastObservedWidth = double.NaN;
	}

	private void CancelPending()
	{
		_recalcVersion++;
	}

	private void RequestRecalc()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(RequestRecalc);
			return;
		}
		Label label = _label;
		if (label != null)
		{
			int version = ++_recalcVersion;
			MainThread.BeginInvokeOnMainThread(() =>
			{
				DelayedRecalculateAsync(label, version);
			});
		}
	}

	private async Task DelayedRecalculateAsync(Label label, int version)
	{
		try
		{
			await Task.Delay(60);
			if (CanUpdate(label, version))
			{
				Recalculate(label, version);
			}
		}
		catch (ObjectDisposedException)
		{
			if (version == _recalcVersion)
			{
				CancelPending();
			}
		}
		catch (Exception)
		{
		}
	}

	private bool CanUpdate(Label label, int version)
	{
		if (version == _recalcVersion && _label == label && label.IsLoaded)
		{
			return label.Handler != null;
		}
		return false;
	}

	private void Recalculate(Label label, int version)
	{
		if (!CanUpdate(label, version))
		{
			return;
		}
		double num = label.Width;
		if (!double.IsFinite(num) || num <= 1.0)
		{
			return;
		}
		try
		{
			if (typeof(Label).GetProperty("Padding")?.GetValue(label) is Thickness thickness)
			{
				num -= thickness.Left + thickness.Right;
			}
		}
		catch (Exception ex) when (ex is TargetInvocationException || ex is InvalidCastException)
		{
		}
		if (OperatingSystem.IsIOS())
		{
			num -= 3.0;
		}
		if (!double.IsFinite(num) || num <= 1.0)
		{
			return;
		}
		string text = GetText(label);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		double num2 = (IsPositiveFinite(MinFontSize) ? Math.Max(1.0, MinFontSize) : 10.0);
		double max = (IsPositiveFinite(MaxFontSize) ? Math.Max(num2, MaxFontSize) : Math.Max(num2, _fallbackMaxFontSize));
		double precision = (IsPositiveFinite(Precision) ? Precision : 0.25);
		string lastContextKey = CreateContextKey(label, text, num2, max, precision);
		bool flag = _hasMeasuredForContext && string.Equals(_lastContextKey, lastContextKey, StringComparison.Ordinal);
		if (flag && double.IsFinite(_lastMeasuredWidth) && Math.Abs(num - _lastMeasuredWidth) < 0.75)
		{
			return;
		}
		double num3 = FindBestFontSize(text, num, label, num2, max, precision, version);
		if (double.IsFinite(num3) && CanUpdate(label, version))
		{
			if (flag && IsPositiveFinite(label.FontSize))
			{
				num3 = Math.Min(num3, label.FontSize);
			}
			_lastContextKey = lastContextKey;
			_hasMeasuredForContext = true;
			_lastMeasuredWidth = num;
			ApplyFontSize(label, num3, version);
		}
	}

	private double FindBestFontSize(string text, double width, Label label, double min, double max, double precision, int version)
	{
		if (GetLineCountNative(text, max, width, label) <= 2)
		{
			return max;
		}
		if (GetLineCountNative(text, min, width, label) > 2)
		{
			return min;
		}
		double num = min;
		double num2 = max;
		double result = min;
		while (num2 - num > precision)
		{
			if (!CanUpdate(label, version))
			{
				return double.NaN;
			}
			double num3 = (num + num2) * 0.5;
			if (num3 <= num || num3 >= num2)
			{
				break;
			}
			if (GetLineCountNative(text, num3, width, label) <= 2)
			{
				result = num3;
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		return result;
	}

	private void ApplyFontSize(Label label, double size, int version)
	{
		if (!CanUpdate(label, version) || !double.IsFinite(size) || Math.Abs(label.FontSize - size) <= 0.1)
		{
			return;
		}
		_internalSet = true;
		try
		{
			label.FontSize = size;
		}
		finally
		{
			_internalSet = false;
		}
	}

	private static string GetText(Label label)
	{
		if (label.FormattedText == null)
		{
			return label.Text ?? string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Span span in label.FormattedText.Spans)
		{
			stringBuilder.Append(span.Text);
		}
		return stringBuilder.ToString();
	}

	private static string CreateContextKey(Label label, string text, double min, double max, double precision)
	{
		DisplayInfo mainDisplayInfo = DeviceDisplay.MainDisplayInfo;
		Window window = label.Window;
		double value = window?.Width ?? (-1.0);
		double value2 = window?.Height ?? (-1.0);
		return $"{text}|{label.FontFamily}|{label.FontAttributes}|{label.CharacterSpacing}|{label.LineHeight}|{label.FlowDirection}|{label.HorizontalTextAlignment}|{label.FontAutoScalingEnabled}|{min}|{max}|{precision}|screen={mainDisplayInfo.Width}x{mainDisplayInfo.Height}@{mainDisplayInfo.Density}|window={Math.Round(value, 1)}x{Math.Round(value2, 1)}";
	}

	private static bool IsPositiveFinite(double value)
	{
		if (double.IsFinite(value))
		{
			return value > 0.0;
		}
		return false;
	}

	private static int GetLineCountNative(string text, double fontSize, double width, Label label)
	{
		return PlatformHelper.CommonService.LineCount(text, fontSize, width, label);
	}
}
