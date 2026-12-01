using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsAction : SettingsItemBase
{
	private readonly Label _arrowLabel;

	public static readonly BindableProperty ArrowColorProperty = BindableProperty.Create("ArrowColor", typeof(Color), typeof(SettingsAction), Colors.Gray, BindingMode.OneWay, null, OnArrowStyleChanged);

	public static readonly BindableProperty ArrowFontSizeProperty = BindableProperty.Create("ArrowFontSize", typeof(double), typeof(SettingsAction), 24.0, BindingMode.OneWay, null, OnArrowStyleChanged);

	public Color ArrowColor
	{
		get
		{
			return (Color)GetValue(ArrowColorProperty);
		}
		set
		{
			SetValue(ArrowColorProperty, value);
		}
	}

	public double ArrowFontSize
	{
		get
		{
			return (double)GetValue(ArrowFontSizeProperty);
		}
		set
		{
			SetValue(ArrowFontSizeProperty, value);
		}
	}

	public SettingsAction()
	{
		_arrowLabel = new Label
		{
			Text = ">",
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			Margin = new Thickness(0.0, 0.0, 10.0, 0.0)
		};
		SetContent(_arrowLabel);
		ApplyArrowStyle();
	}

	private static void OnArrowStyleChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsAction)bindable).ApplyArrowStyle();
	}

	private void ApplyArrowStyle()
	{
		if (_arrowLabel != null)
		{
			_arrowLabel.FontSize = ArrowFontSize;
			_arrowLabel.TextColor = ArrowColor;
		}
	}
}
