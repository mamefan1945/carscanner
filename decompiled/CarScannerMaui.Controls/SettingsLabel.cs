using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsLabel : SettingsItemBase
{
	private readonly Label _valueLabel;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(string), typeof(SettingsLabel), null, BindingMode.OneWay, null, OnValueChanged);

	public static readonly BindableProperty ValueFontSizeProperty = BindableProperty.Create("ValueFontSize", typeof(double), typeof(SettingsLabel), 14.0, BindingMode.OneWay, null, OnValueAppearanceChanged);

	public static readonly BindableProperty ValueFontColorProperty = BindableProperty.Create("ValueFontColor", typeof(Color), typeof(SettingsLabel), Colors.Gray, BindingMode.OneWay, null, OnValueAppearanceChanged);

	public static readonly BindableProperty ValueFontAttributesProperty = BindableProperty.Create("ValueFontAttributes", typeof(FontAttributes), typeof(SettingsLabel), FontAttributes.None, BindingMode.OneWay, null, OnValueAppearanceChanged);

	public string? Value
	{
		get
		{
			return (string)GetValue(ValueProperty);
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

	public Color ValueFontColor
	{
		get
		{
			return (Color)GetValue(ValueFontColorProperty);
		}
		set
		{
			SetValue(ValueFontColorProperty, value);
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

	public SettingsLabel()
	{
		_valueLabel = new Label
		{
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			InputTransparent = true
		};
		SetContent(_valueLabel);
		ApplyValue();
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsLabel)bindable)._valueLabel.Text = (string)newValue;
	}

	private static void OnValueAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsLabel)bindable).ApplyValue();
	}

	private void ApplyValue()
	{
		if (_valueLabel != null)
		{
			_valueLabel.Text = Value;
			_valueLabel.FontSize = ValueFontSize;
			_valueLabel.TextColor = ValueFontColor;
			_valueLabel.FontAttributes = ValueFontAttributes;
		}
	}
}
