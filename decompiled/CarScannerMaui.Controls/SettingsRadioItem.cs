using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsRadioItem : SettingsItemBase
{
	private sealed class SelectionDrawable : IDrawable
	{
		private readonly SettingsRadioItem _owner;

		public SelectionDrawable(SettingsRadioItem owner)
		{
			_owner = owner;
		}

		public void Draw(ICanvas canvas, RectF dirtyRect)
		{
			if (_owner.IsSelected)
			{
				float num = (dirtyRect.Width - 24f) / 2f;
				float num2 = (dirtyRect.Height - 24f) / 2f;
				canvas.StrokeColor = _owner.CheckmarkColor;
				canvas.StrokeSize = 2f;
				canvas.StrokeLineCap = LineCap.Round;
				canvas.StrokeLineJoin = LineJoin.Round;
				PathF pathF = new PathF();
				pathF.MoveTo(num + 3f, num2 + 12.5f);
				pathF.LineTo(num + 9f, num2 + 18.5f);
				pathF.LineTo(num + 21f, num2 + 5.5f);
				canvas.DrawPath(pathF);
			}
		}
	}

	private readonly GraphicsView _selectionView;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(object), typeof(SettingsRadioItem), null, BindingMode.OneWay, null, OnValueChanged);

	public static readonly BindableProperty GroupValueProperty = BindableProperty.Create("GroupValue", typeof(object), typeof(SettingsRadioItem), null, BindingMode.TwoWay, null, OnGroupValueChanged);

	public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create("IsSelected", typeof(bool), typeof(SettingsRadioItem), false, BindingMode.OneWay, null, OnIsSelectedChanged);

	public static readonly BindableProperty CheckmarkColorProperty = BindableProperty.Create("CheckmarkColor", typeof(Color), typeof(SettingsRadioItem), Colors.Blue, BindingMode.OneWay, null, OnCheckmarkAppearanceChanged);

	public static readonly BindableProperty CheckmarkWidthProperty = BindableProperty.Create("CheckmarkWidth", typeof(double), typeof(SettingsRadioItem), 30.0, BindingMode.OneWay, null, OnCheckmarkAppearanceChanged);

	public object? Value
	{
		get
		{
			return GetValue(ValueProperty);
		}
		set
		{
			SetValue(ValueProperty, value);
		}
	}

	public object? GroupValue
	{
		get
		{
			return GetValue(GroupValueProperty);
		}
		set
		{
			SetValue(GroupValueProperty, value);
		}
	}

	public bool IsSelected
	{
		get
		{
			return (bool)GetValue(IsSelectedProperty);
		}
		set
		{
			SetValue(IsSelectedProperty, value);
		}
	}

	public Color CheckmarkColor
	{
		get
		{
			return (Color)GetValue(CheckmarkColorProperty);
		}
		set
		{
			SetValue(CheckmarkColorProperty, value);
		}
	}

	public double CheckmarkWidth
	{
		get
		{
			return (double)GetValue(CheckmarkWidthProperty);
		}
		set
		{
			SetValue(CheckmarkWidthProperty, value);
		}
	}

	public SettingsRadioItem()
	{
		_selectionView = new GraphicsView
		{
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			InputTransparent = true
		};
		_selectionView.Drawable = new SelectionDrawable(this);
		SetContent(_selectionView);
		ApplySelectionAppearance();
		UpdateIsSelectedFromGroup();
	}

	protected override void OnTapped()
	{
		if (!object.Equals(GroupValue, Value))
		{
			GroupValue = Value;
		}
		base.OnTapped();
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		UpdateIsSelectedFromGroup();
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsRadioItem)bindable).UpdateIsSelectedFromGroup();
	}

	private static void OnGroupValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsRadioItem)bindable).UpdateIsSelectedFromGroup();
	}

	private static void OnIsSelectedChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsRadioItem)bindable).UpdateVisualState();
	}

	private static void OnCheckmarkAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsRadioItem)bindable).ApplySelectionAppearance();
	}

	private void UpdateIsSelectedFromGroup()
	{
		IsSelected = (Value != null || GroupValue != null) && object.Equals(Value, GroupValue);
	}

	private void ApplySelectionAppearance()
	{
		if (_selectionView != null)
		{
			_selectionView.WidthRequest = CheckmarkWidth;
			_selectionView.HeightRequest = 30.0;
			UpdateVisualState();
		}
	}

	private void UpdateVisualState()
	{
		_selectionView?.Invalidate();
	}
}
