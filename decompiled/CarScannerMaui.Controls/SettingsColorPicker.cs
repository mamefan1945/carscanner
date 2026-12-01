using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using CarScannerMaui.Dashboard.ItemEditor;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsColorPicker : SettingsItemBase
{
	private readonly Label _valueLabel;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(Color), typeof(SettingsColorPicker), Colors.Black, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty ValueFontSizeProperty = BindableProperty.Create("ValueFontSize", typeof(double), typeof(SettingsColorPicker), 40.0, BindingMode.OneWay, null, OnValueAppearanceChanged);

	public static readonly BindableProperty ValueFontAttributesProperty = BindableProperty.Create("ValueFontAttributes", typeof(FontAttributes), typeof(SettingsColorPicker), FontAttributes.None, BindingMode.OneWay, null, OnValueAppearanceChanged);

	public Color Value
	{
		get
		{
			return (Color)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public double ValueFontSize
	{
		get
		{
			return (double)GetValue(ValueFontSizeProperty);
		}
		set
		{
			SetValue(ValueFontSizeProperty, value);
		}
	}

	public FontAttributes ValueFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(ValueFontAttributesProperty);
		}
		set
		{
			SetValue(ValueFontAttributesProperty, value);
		}
	}

	public SettingsColorPicker()
	{
		_valueLabel = new Label
		{
			Text = "■",
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			InputTransparent = true
		};
		SetContent(_valueLabel);
		ApplyValueAppearance();
		ApplyValue(Value);
	}

	protected override async void OnTapped()
	{
		base.OnTapped();
		Color color = await ColorPickerPage.PickColorAsync(Value);
		if (Value != color)
		{
			Value = color;
		}
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsColorPicker settingsColorPicker = (SettingsColorPicker)bindable;
		if (newValue is Color color)
		{
			settingsColorPicker.ApplyValue(color);
			return;
		}
		settingsColorPicker._valueLabel.TextColor = Colors.Transparent;
		settingsColorPicker.Description = string.Empty;
	}

	private static void OnValueAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsColorPicker)bindable).ApplyValueAppearance();
	}

	private void ApplyValue(Color color)
	{
		_valueLabel.TextColor = color;
		Description = ColorToHexString(color);
	}

	private void ApplyValueAppearance()
	{
		_valueLabel.FontSize = ValueFontSize;
		_valueLabel.FontAttributes = ValueFontAttributes;
	}

	private static string ColorToHexString(Color color)
	{
		int value = (int)(color.Alpha * 255f);
		int value2 = (int)(color.Red * 255f);
		int value3 = (int)(color.Green * 255f);
		int value4 = (int)(color.Blue * 255f);
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		DefaultInterpolatedStringHandler handler = new DefaultInterpolatedStringHandler(0, 4, invariantCulture);
		handler.AppendFormatted(value, "X2");
		handler.AppendFormatted(value2, "X2");
		handler.AppendFormatted(value3, "X2");
		handler.AppendFormatted(value4, "X2");
		return string.Create(invariantCulture, ref handler);
	}
}
