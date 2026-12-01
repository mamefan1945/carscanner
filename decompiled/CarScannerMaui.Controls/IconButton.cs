using System;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class IconButton : ContentView
{
	public static readonly BindableProperty IconSourceProperty = BindableProperty.Create("IconSource", typeof(ImageSource), typeof(IconButton), null, BindingMode.OneWay, null, OnIconSourceChanged);

	public static readonly BindableProperty DisabledIconSourceProperty = BindableProperty.Create("DisabledIconSource", typeof(ImageSource), typeof(IconButton), null, BindingMode.OneWay, null, OnIconSourceChanged);

	public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(IconButton), null, BindingMode.OneWay, null, OnTextChanged);

	public static readonly BindableProperty TextColorProperty = BindableProperty.Create("TextColor", typeof(Color), typeof(IconButton), Colors.Black);

	public static readonly BindableProperty DisabledTextColorProperty = BindableProperty.Create("DisabledTextColor", typeof(Color), typeof(IconButton), Colors.Gray);

	public static readonly BindableProperty TextFontSizeProperty = BindableProperty.Create("TextFontSize", typeof(double), typeof(IconButton), 14.0);

	public static readonly BindableProperty DisabledTextFontSizeProperty = BindableProperty.Create("DisabledTextFontSize", typeof(double), typeof(IconButton), 14.0);

	public static readonly BindableProperty TextFontAttributesProperty = BindableProperty.Create("TextFontAttributes", typeof(FontAttributes), typeof(IconButton), FontAttributes.None);

	public static readonly BindableProperty DisabledTextFontAttributesProperty = BindableProperty.Create("DisabledTextFontAttributes", typeof(FontAttributes), typeof(IconButton), FontAttributes.None);

	public static readonly BindableProperty IsAnimationEnabledProperty = BindableProperty.Create("IsAnimationEnabled", typeof(bool), typeof(IconButton), true);

	public static readonly BindableProperty IconWidthProperty = BindableProperty.Create("IconWidth", typeof(double), typeof(IconButton), 40.0);

	public static readonly BindableProperty IconHeightProperty = BindableProperty.Create("IconHeight", typeof(double), typeof(IconButton), 40.0);

	public static readonly BindableProperty OrientationProperty = BindableProperty.Create("Orientation", typeof(StackOrientation), typeof(IconButton), StackOrientation.Vertical, BindingMode.OneWay, null, OnOrientationChanged);

	public static readonly BindableProperty SpacingProperty = BindableProperty.Create("Spacing", typeof(double), typeof(IconButton), 5.0, BindingMode.OneWay, null, OnSpacingChanged);

	public static readonly BindableProperty CommandProperty = BindableProperty.Create("Command", typeof(ICommand), typeof(IconButton));

	public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create("CommandParameter", typeof(object), typeof(IconButton));

	public new static readonly BindableProperty PaddingProperty = BindableProperty.Create("Padding", typeof(Thickness), typeof(IconButton), new Thickness(8.0), BindingMode.OneWay, null, OnPaddingChanged);

	public static readonly BindableProperty BorderColorProperty = BindableProperty.Create("BorderColor", typeof(Color), typeof(IconButton), Colors.Transparent, BindingMode.OneWay, null, OnBorderChanged);

	public static readonly BindableProperty BorderThicknessProperty = BindableProperty.Create("BorderThickness", typeof(double), typeof(IconButton), 0.0, BindingMode.OneWay, null, OnBorderChanged);

	public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create("CornerRadius", typeof(float), typeof(IconButton), 12f, BindingMode.OneWay, null, OnBorderChanged);

	private static readonly BindablePropertyKey CurrentIconSourcePropertyKey = BindableProperty.CreateReadOnly("CurrentIconSource", typeof(ImageSource), typeof(IconButton), null);

	public static readonly BindableProperty CurrentIconSourceProperty = CurrentIconSourcePropertyKey.BindableProperty;

	private readonly Image _icon;

	private readonly Label _label;

	private readonly StackLayout _layout;

	private readonly TapGestureRecognizer _tapRecognizer;

	private readonly ContentView _contentWrapper;

	private readonly Border _border;

	public ImageSource IconSource
	{
		get
		{
			return (ImageSource)GetValue(IconSourceProperty);
		}
		set
		{
			SetValue(IconSourceProperty, value);
		}
	}

	public ImageSource DisabledIconSource
	{
		get
		{
			return (ImageSource)GetValue(DisabledIconSourceProperty);
		}
		set
		{
			SetValue(DisabledIconSourceProperty, value);
		}
	}

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public Color TextColor
	{
		get
		{
			return (Color)GetValue(TextColorProperty);
		}
		set
		{
			SetValue(TextColorProperty, value);
		}
	}

	public Color DisabledTextColor
	{
		get
		{
			return (Color)GetValue(DisabledTextColorProperty);
		}
		set
		{
			SetValue(DisabledTextColorProperty, value);
		}
	}

	public double TextFontSize
	{
		get
		{
			return (double)GetValue(TextFontSizeProperty);
		}
		set
		{
			SetValue(TextFontSizeProperty, value);
		}
	}

	public double DisabledTextFontSize
	{
		get
		{
			return (double)GetValue(DisabledTextFontSizeProperty);
		}
		set
		{
			SetValue(DisabledTextFontSizeProperty, value);
		}
	}

	public FontAttributes TextFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(TextFontAttributesProperty);
		}
		set
		{
			SetValue(TextFontAttributesProperty, value);
		}
	}

	public FontAttributes DisabledTextFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(DisabledTextFontAttributesProperty);
		}
		set
		{
			SetValue(DisabledTextFontAttributesProperty, value);
		}
	}

	public bool IsAnimationEnabled
	{
		get
		{
			return (bool)GetValue(IsAnimationEnabledProperty);
		}
		set
		{
			SetValue(IsAnimationEnabledProperty, value);
		}
	}

	public double IconWidth
	{
		get
		{
			return (double)GetValue(IconWidthProperty);
		}
		set
		{
			SetValue(IconWidthProperty, value);
		}
	}

	public double IconHeight
	{
		get
		{
			return (double)GetValue(IconHeightProperty);
		}
		set
		{
			SetValue(IconHeightProperty, value);
		}
	}

	public StackOrientation Orientation
	{
		get
		{
			return (StackOrientation)GetValue(OrientationProperty);
		}
		set
		{
			SetValue(OrientationProperty, value);
		}
	}

	public double Spacing
	{
		get
		{
			return (double)GetValue(SpacingProperty);
		}
		set
		{
			SetValue(SpacingProperty, value);
		}
	}

	public ICommand Command
	{
		get
		{
			return (ICommand)GetValue(CommandProperty);
		}
		set
		{
			SetValue(CommandProperty, value);
		}
	}

	public object CommandParameter
	{
		get
		{
			return GetValue(CommandParameterProperty);
		}
		set
		{
			SetValue(CommandParameterProperty, value);
		}
	}

	public new Thickness Padding
	{
		get
		{
			return (Thickness)GetValue(PaddingProperty);
		}
		set
		{
			SetValue(PaddingProperty, value);
		}
	}

	public Color BorderColor
	{
		get
		{
			return (Color)GetValue(BorderColorProperty);
		}
		set
		{
			SetValue(BorderColorProperty, value);
		}
	}

	public double BorderThickness
	{
		get
		{
			return (double)GetValue(BorderThicknessProperty);
		}
		set
		{
			SetValue(BorderThicknessProperty, value);
		}
	}

	public float CornerRadius
	{
		get
		{
			return (float)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	public ImageSource CurrentIconSource
	{
		get
		{
			return (ImageSource)GetValue(CurrentIconSourceProperty);
		}
		private set
		{
			SetValue(CurrentIconSourcePropertyKey, value);
		}
	}

	public event EventHandler Tapped;

	public event EventHandler DisabledTapped;

	public IconButton()
	{
		_icon = new Image();
		_label = new Label
		{
			HorizontalTextAlignment = TextAlignment.Center,
			VerticalTextAlignment = TextAlignment.Center
		};
		_layout = new StackLayout
		{
			Children = 
			{
				(IView)_icon,
				(IView)_label
			},
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.Center
		};
		_contentWrapper = new ContentView
		{
			Content = _layout,
			Padding = Padding
		};
		_border = new Border
		{
			Stroke = BorderColor,
			StrokeThickness = BorderThickness,
			StrokeShape = new RoundRectangle
			{
				CornerRadius = CornerRadius
			},
			Content = _contentWrapper
		};
		Content = _border;
		_label.SetBinding(Label.TextProperty, new Binding("Text", BindingMode.Default, null, null, null, this));
		_icon.SetBinding(Image.SourceProperty, new Binding("CurrentIconSource", BindingMode.Default, null, null, null, this));
		_icon.SetBinding(VisualElement.WidthRequestProperty, new Binding("IconWidth", BindingMode.Default, null, null, null, this));
		_icon.SetBinding(VisualElement.HeightRequestProperty, new Binding("IconHeight", BindingMode.Default, null, null, null, this));
		_tapRecognizer = new TapGestureRecognizer();
		_tapRecognizer.Tapped += OnTapped;
		GestureRecognizers.Add(_tapRecognizer);
		UpdateVisualState();
	}

	private static void OnIconSourceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((IconButton)bindable).UpdateVisualState();
	}

	private static void OnOrientationChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconButton iconButton = (IconButton)bindable;
		iconButton._layout.Orientation = iconButton.Orientation;
	}

	private static void OnSpacingChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconButton iconButton = (IconButton)bindable;
		iconButton._layout.Spacing = iconButton.Spacing;
	}

	private static void OnPaddingChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconButton iconButton = (IconButton)bindable;
		iconButton._contentWrapper.Padding = iconButton.Padding;
	}

	private static void OnBorderChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconButton iconButton = (IconButton)bindable;
		iconButton._border.Stroke = iconButton.BorderColor;
		iconButton._border.StrokeThickness = iconButton.BorderThickness;
		iconButton._border.StrokeShape = new RoundRectangle
		{
			CornerRadius = iconButton.CornerRadius
		};
	}

	protected override void OnPropertyChanged(string propertyName = null)
	{
		base.OnPropertyChanged(propertyName);
		switch (propertyName)
		{
		case "IsEnabled":
		case "IconSource":
		case "DisabledIconSource":
		case "TextColor":
		case "DisabledTextColor":
		case "TextFontSize":
		case "DisabledTextFontSize":
		case "TextFontAttributes":
		case "DisabledTextFontAttributes":
			UpdateVisualState();
			break;
		}
	}

	private void UpdateVisualState()
	{
		CurrentIconSource = (IsEnabled ? IconSource : (DisabledIconSource ?? IconSource));
		_icon.Opacity = (IsEnabled ? 1.0 : 0.5);
		_label.TextColor = (IsEnabled ? TextColor : DisabledTextColor);
		_label.FontSize = (IsEnabled ? TextFontSize : DisabledTextFontSize);
		_label.FontAttributes = (IsEnabled ? TextFontAttributes : DisabledTextFontAttributes);
		_layout.Orientation = Orientation;
		_layout.Spacing = Spacing;
	}

	private async void OnTapped(object sender, EventArgs e)
	{
		if (IsEnabled)
		{
			if (IsAnimationEnabled)
			{
				await AnimateTouch();
			}
			Command?.Execute(CommandParameter);
			Tapped?.Invoke(this, EventArgs.Empty);
		}
		else
		{
			DisabledTapped?.Invoke(this, EventArgs.Empty);
		}
	}

	private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is IconButton iconButton && newValue is string text)
		{
			iconButton._label.Text = text;
		}
	}

	private async Task AnimateTouch()
	{
		double originalScale = Scale;
		if (SharedSettings.Current.UIAnimations)
		{
			try
			{
				await this.ScaleTo(1.1, 50u, Easing.CubicOut).TimeoutAfter(TimeSpan.FromMilliseconds(100L));
				await this.ScaleTo(originalScale, 50u, Easing.CubicIn).TimeoutAfter(TimeSpan.FromMilliseconds(100L));
			}
			catch (TimeoutException)
			{
				Scale = 1.0;
			}
		}
	}
}
