using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsNumericSlider : SettingsNumericEntry
{
	private Slider? _slider;

	private bool _sliderInternalUpdate;

	private readonly TimeSpan _debounceDelay = TimeSpan.FromMilliseconds(300L);

	private CancellationTokenSource? _debounceCts;

	public static readonly BindableProperty SliderStepProperty = BindableProperty.Create("SliderStep", typeof(double?), typeof(SettingsNumericSlider));

	public static readonly BindableProperty SliderMinimumTrackColorProperty = BindableProperty.Create("SliderMinimumTrackColor", typeof(Color), typeof(SettingsNumericSlider), Colors.Blue, BindingMode.OneWay, null, OnSliderAppearanceChanged);

	public static readonly BindableProperty SliderMaximumTrackColorProperty = BindableProperty.Create("SliderMaximumTrackColor", typeof(Color), typeof(SettingsNumericSlider), Colors.Gray, BindingMode.OneWay, null, OnSliderAppearanceChanged);

	public static readonly BindableProperty SliderThumbColorProperty = BindableProperty.Create("SliderThumbColor", typeof(Color), typeof(SettingsNumericSlider), Colors.White, BindingMode.OneWay, null, OnSliderAppearanceChanged);

	public double? SliderStep
	{
		get
		{
			return (double?)GetValue(SliderStepProperty);
		}
		set
		{
			SetValue(SliderStepProperty, value);
		}
	}

	public Color SliderMinimumTrackColor
	{
		get
		{
			return (Color)GetValue(SliderMinimumTrackColorProperty);
		}
		set
		{
			SetValue(SliderMinimumTrackColorProperty, value);
		}
	}

	public Color SliderMaximumTrackColor
	{
		get
		{
			return (Color)GetValue(SliderMaximumTrackColorProperty);
		}
		set
		{
			SetValue(SliderMaximumTrackColorProperty, value);
		}
	}

	public Color SliderThumbColor
	{
		get
		{
			return (Color)GetValue(SliderThumbColorProperty);
		}
		set
		{
			SetValue(SliderThumbColorProperty, value);
		}
	}

	private double EffectiveStep
	{
		get
		{
			double? sliderStep = SliderStep;
			if (!sliderStep.HasValue)
			{
				if (!DecimalPlaces.HasValue)
				{
					return 0.0;
				}
				return 1.0 / Math.Pow(10.0, DecimalPlaces.Value);
			}
			return sliderStep.GetValueOrDefault();
		}
	}

	protected override void OnTapped()
	{
		base.OnTapped();
		ShowSlider();
	}

	protected override void OnEntryFocused(object? sender, FocusEventArgs e)
	{
		base.OnEntryFocused(sender, e);
		ShowSlider();
	}

	protected override void OnUnfocused()
	{
		base.OnUnfocused();
		HideSlider();
	}

	protected override void OnValueChanged(object? oldValue, object? newValue)
	{
		base.OnValueChanged(oldValue, newValue);
		UpdateSliderValue();
	}

	protected override void OnRangeChanged()
	{
		base.OnRangeChanged();
		UpdateSliderLimits();
	}

	protected override void OnDecimalPlacesChanged()
	{
		base.OnDecimalPlacesChanged();
		UpdateSliderValue();
	}

	protected override void OnParentSet()
	{
		base.OnParentSet();
		if (Parent == null)
		{
			_debounceCts?.Cancel();
			_debounceCts?.Dispose();
			_debounceCts = null;
		}
	}

	private Slider EnsureSlider()
	{
		if (_slider != null)
		{
			return _slider;
		}
		while (MainGrid.RowDefinitions.Count < 3)
		{
			MainGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		}
		_slider = new Slider
		{
			IsVisible = false,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Center
		};
		Grid.SetRow((BindableObject)_slider, 2);
		Grid.SetColumn((BindableObject)_slider, 0);
		Grid.SetColumnSpan((BindableObject)_slider, 3);
		MainGrid.Children.Add(_slider);
		_slider.ValueChanged += HandleSliderValueChanged;
		ApplySliderAppearance();
		UpdateSliderLimits();
		UpdateSliderValue();
		return _slider;
	}

	private void ShowSlider()
	{
		EnsureSlider().IsVisible = true;
	}

	private void HideSlider()
	{
		if (_slider != null)
		{
			_slider.IsVisible = false;
		}
	}

	private void HandleSliderValueChanged(object? sender, ValueChangedEventArgs e)
	{
		if (!_sliderInternalUpdate)
		{
			double effectiveStep = EffectiveStep;
			double entryPreview = ((effectiveStep > 0.0) ? (Math.Round(e.NewValue / effectiveStep) * effectiveStep) : e.NewValue);
			SetEntryPreview(entryPreview);
			_debounceCts?.Cancel();
			_debounceCts?.Dispose();
			_debounceCts = new CancellationTokenSource();
			CommitSliderValueDelayedAsync(_debounceCts.Token);
		}
	}

	private async Task CommitSliderValueDelayedAsync(CancellationToken token)
	{
		try
		{
			await Task.Delay(_debounceDelay, token);
			if (!token.IsCancellationRequested)
			{
				CommitSliderValue();
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void CommitSliderValue()
	{
		if (_slider != null)
		{
			double effectiveStep = EffectiveStep;
			double num = ((effectiveStep > 0.0) ? (Math.Round(_slider.Value / effectiveStep) * effectiveStep) : _slider.Value);
			decimal value = (DecimalPlaces.HasValue ? Math.Round((decimal)num, DecimalPlaces.Value) : ((decimal)num));
			Value = ConvertValueToOriginalType(value);
		}
	}

	private void UpdateSliderValue()
	{
		if (_slider != null && Value != null)
		{
			double value = Convert.ToDouble(Value, CultureInfo.InvariantCulture);
			value = Math.Clamp(value, _slider.Minimum, _slider.Maximum);
			_sliderInternalUpdate = true;
			_slider.Value = value;
			_sliderInternalUpdate = false;
		}
	}

	private void UpdateSliderLimits()
	{
		if (_slider != null)
		{
			double num = (Minimum.HasValue ? ((double)Minimum.Value) : 0.0);
			double num2 = (Maximum.HasValue ? ((double)Maximum.Value) : 1.0);
			if (num2 < num)
			{
				num2 = num;
			}
			_sliderInternalUpdate = true;
			_slider.Minimum = num;
			_slider.Maximum = num2;
			_sliderInternalUpdate = false;
			UpdateSliderValue();
		}
	}

	private static void OnSliderAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsNumericSlider)bindable).ApplySliderAppearance();
	}

	private void ApplySliderAppearance()
	{
		if (_slider != null)
		{
			_slider.MinimumTrackColor = SliderMinimumTrackColor;
			_slider.MaximumTrackColor = SliderMaximumTrackColor;
			_slider.ThumbColor = SliderThumbColor;
		}
	}
}
