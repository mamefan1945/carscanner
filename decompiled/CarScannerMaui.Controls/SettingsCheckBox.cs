using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsCheckBox : SettingsItemBase
{
	private sealed class CheckBoxDrawable : IDrawable
	{
		private readonly SettingsCheckBox _owner;

		public CheckBoxDrawable(SettingsCheckBox owner)
		{
			_owner = owner;
		}

		public void Draw(ICanvas canvas, RectF dirtyRect)
		{
			float num = (dirtyRect.Width - 24f) / 2f;
			float num2 = (dirtyRect.Height - 24f) / 2f;
			canvas.StrokeColor = _owner.CheckboxColor;
			canvas.StrokeSize = 1.5f;
			canvas.DrawRoundedRectangle(num + 0.75f, num2 + 0.75f, 22.5f, 22.5f, 3f);
			if (_owner.Value)
			{
				canvas.StrokeColor = _owner.CheckboxColor;
				canvas.StrokeSize = 2f;
				canvas.StrokeLineCap = LineCap.Round;
				canvas.StrokeLineJoin = LineJoin.Round;
				PathF pathF = new PathF();
				pathF.MoveTo(num + 5.5f, num2 + 12.5f);
				pathF.LineTo(num + 10.2f, num2 + 17f);
				pathF.LineTo(num + 18.8f, num2 + 7.5f);
				canvas.DrawPath(pathF);
			}
		}
	}

	private readonly GraphicsView _checkView;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(bool), typeof(SettingsCheckBox), false, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty CheckboxColorProperty = BindableProperty.Create("CheckboxColor", typeof(Color), typeof(SettingsCheckBox), Colors.Blue, BindingMode.OneWay, null, OnCheckboxColorChanged);

	public bool Value
	{
		get
		{
			return (bool)GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public Color CheckboxColor
	{
		get
		{
			return (Color)GetValue(CheckboxColorProperty);
		}
		set
		{
			SetValue(CheckboxColorProperty, value);
		}
	}

	public event EventHandler<CheckedChangedEventArgs>? CheckedChanged;

	public SettingsCheckBox()
	{
		_checkView = new GraphicsView
		{
			WidthRequest = 30.0,
			HeightRequest = 30.0,
			HorizontalOptions = LayoutOptions.End,
			VerticalOptions = LayoutOptions.Center,
			InputTransparent = true
		};
		_checkView.Drawable = new CheckBoxDrawable(this);
		if (OperatingSystem.IsIOS())
		{
			_checkView.Margin = new Thickness(0.0, 0.0, 0.0, 0.0);
		}
		SetContent(_checkView);
	}

	protected override void OnTapped()
	{
		base.OnTapped();
		Value = !Value;
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsCheckBox settingsCheckBox = (SettingsCheckBox)bindable;
		settingsCheckBox.UpdateVisualState();
		settingsCheckBox.CheckedChanged?.Invoke(settingsCheckBox, new CheckedChangedEventArgs((bool)newValue));
	}

	private static void OnCheckboxColorChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsCheckBox)bindable).UpdateVisualState();
	}

	private void UpdateVisualState()
	{
		_checkView?.Invalidate();
	}
}
