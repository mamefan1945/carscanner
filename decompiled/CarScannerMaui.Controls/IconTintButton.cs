using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.Settings;
using CommunityToolkit.Maui.Behaviors;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class IconTintButton : ContentView
{
	public static readonly BindableProperty IconSourceProperty = BindableProperty.Create("IconSource", typeof(ImageSource), typeof(IconTintButton), null, BindingMode.OneWay, null, OnIconSourceChanged);

	public static readonly BindableProperty TextProperty = BindableProperty.Create("Text", typeof(string), typeof(IconTintButton), null, BindingMode.OneWay, null, OnTextChanged);

	public static readonly BindableProperty TextColorProperty = BindableProperty.Create("TextColor", typeof(Color), typeof(IconTintButton), Colors.Black);

	public static readonly BindableProperty DisabledTextColorProperty = BindableProperty.Create("DisabledTextColor", typeof(Color), typeof(IconTintButton), Colors.Gray);

	public static readonly BindableProperty EnabledTintColorProperty = BindableProperty.Create("EnabledTintColor", typeof(Color), typeof(IconTintButton), Colors.Black);

	public static readonly BindableProperty DisabledTintColorProperty = BindableProperty.Create("DisabledTintColor", typeof(Color), typeof(IconTintButton), Colors.Gray);

	public static readonly BindableProperty TextFontSizeProperty = BindableProperty.Create("TextFontSize", typeof(double), typeof(IconTintButton), 14.0);

	public static readonly BindableProperty TextFontAttributesProperty = BindableProperty.Create("TextFontAttributes", typeof(FontAttributes), typeof(IconTintButton), FontAttributes.None);

	public static readonly BindableProperty IsAnimationEnabledProperty = BindableProperty.Create("IsAnimationEnabled", typeof(bool), typeof(IconTintButton), true);

	public static readonly BindableProperty IconWidthProperty = BindableProperty.Create("IconWidth", typeof(double), typeof(IconTintButton), 40.0);

	public static readonly BindableProperty IconHeightProperty = BindableProperty.Create("IconHeight", typeof(double), typeof(IconTintButton), 40.0);

	public static readonly BindableProperty OrientationProperty = BindableProperty.Create("Orientation", typeof(StackOrientation), typeof(IconTintButton), StackOrientation.Vertical, BindingMode.OneWay, null, OnOrientationChanged);

	public static readonly BindableProperty SpacingProperty = BindableProperty.Create("Spacing", typeof(double), typeof(IconTintButton), 5.0, BindingMode.OneWay, null, OnSpacingChanged);

	public static readonly BindableProperty CommandProperty = BindableProperty.Create("Command", typeof(ICommand), typeof(IconTintButton));

	public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create("CommandParameter", typeof(object), typeof(IconTintButton));

	public new static readonly BindableProperty PaddingProperty = BindableProperty.Create("Padding", typeof(Thickness), typeof(IconTintButton), new Thickness(8.0), BindingMode.OneWay, null, OnPaddingChanged);

	public static readonly BindableProperty BorderColorProperty = BindableProperty.Create("BorderColor", typeof(Color), typeof(IconTintButton), Colors.Transparent, BindingMode.OneWay, null, OnBorderChanged);

	public static readonly BindableProperty BorderThicknessProperty = BindableProperty.Create("BorderThickness", typeof(double), typeof(IconTintButton), 0.0, BindingMode.OneWay, null, OnBorderChanged);

	public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create("CornerRadius", typeof(float), typeof(IconTintButton), 12f, BindingMode.OneWay, null, OnBorderChanged);

	public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create("FontAutoScalingEnabled", typeof(bool), typeof(IconTintButton), true, BindingMode.OneWay, null, OnFontAutoScalingEnabledChanged);

	private readonly Image _icon;

	private readonly Label _label;

	private readonly StackLayout _layout;

	private readonly TapGestureRecognizer _tapRecognizer;

	private readonly ContentView _contentWrapper;

	private readonly Border _border;

	private readonly IconTintColorBehavior _tintBehavior;

	private int _animating;

	public bool FontAutoScalingEnabled
	{
		get
		{
			return (bool)GetValue(FontAutoScalingEnabledProperty);
		}
		set
		{
			SetValue(FontAutoScalingEnabledProperty, value);
		}
	}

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

	public Color EnabledTintColor
	{
		get
		{
			return (Color)GetValue(EnabledTintColorProperty);
		}
		set
		{
			SetValue(EnabledTintColorProperty, value);
		}
	}

	public Color DisabledTintColor
	{
		get
		{
			return (Color)GetValue(DisabledTintColorProperty);
		}
		set
		{
			SetValue(DisabledTintColorProperty, value);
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

	public event EventHandler Tapped;

	public event EventHandler DisabledTapped;

	private static void OnFontAutoScalingEnabledChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is IconTintButton iconTintButton && newValue is bool fontAutoScalingEnabled && iconTintButton != null && iconTintButton._label != null)
		{
			iconTintButton._label.FontAutoScalingEnabled = fontAutoScalingEnabled;
		}
	}

	public IconTintButton()
	{
		_icon = new Image();
		_tintBehavior = new IconTintColorBehavior();
		_icon.Behaviors.Add(_tintBehavior);
		_label = new Label
		{
			HorizontalTextAlignment = TextAlignment.Center,
			VerticalTextAlignment = TextAlignment.Center,
			LineBreakMode = LineBreakMode.WordWrap,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.StartAndExpand,
			FontAutoScalingEnabled = FontAutoScalingEnabled
		};
		_layout = new StackLayout
		{
			Children = 
			{
				(IView)_icon,
				(IView)_label
			},
			VerticalOptions = LayoutOptions.Fill,
			HorizontalOptions = LayoutOptions.Fill
		};
		_contentWrapper = new ContentView
		{
			Content = _layout,
			Padding = Padding,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Fill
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
		SizeChanged += IconTintButton_SizeChanged;
		Content = _border;
		_label.SetBinding(Label.TextProperty, new Binding("Text", BindingMode.Default, null, null, null, this));
		_icon.SetBinding(Image.SourceProperty, new Binding("IconSource", BindingMode.Default, null, null, null, this));
		_icon.SetBinding(VisualElement.WidthRequestProperty, new Binding("IconWidth", BindingMode.Default, null, null, null, this));
		_icon.SetBinding(VisualElement.HeightRequestProperty, new Binding("IconHeight", BindingMode.Default, null, null, null, this));
		_tapRecognizer = new TapGestureRecognizer();
		_tapRecognizer.Tapped += OnTapped;
		GestureRecognizers.Add(_tapRecognizer);
		UpdateVisualState();
	}

	private void IconTintButton_SizeChanged(object? sender, EventArgs e)
	{
	}

	protected override void OnPropertyChanged(string propertyName = null)
	{
		base.OnPropertyChanged(propertyName);
		switch (propertyName)
		{
		case "IsEnabled":
		case "TextColor":
		case "DisabledTextColor":
		case "TextFontSize":
		case "TextFontAttributes":
		case "EnabledTintColor":
		case "DisabledTintColor":
			UpdateVisualState();
			break;
		}
	}

	private static void OnIconSourceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((IconTintButton)bindable)._icon.Source = (ImageSource)newValue;
	}

	private static void OnTextChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is IconTintButton iconTintButton && newValue is string text)
		{
			iconTintButton._label.Text = text;
		}
	}

	private static void OnOrientationChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconTintButton iconTintButton = (IconTintButton)bindable;
		iconTintButton._layout.Orientation = iconTintButton.Orientation;
	}

	private static void OnSpacingChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconTintButton iconTintButton = (IconTintButton)bindable;
		iconTintButton._layout.Spacing = iconTintButton.Spacing;
	}

	private static void OnPaddingChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconTintButton iconTintButton = (IconTintButton)bindable;
		iconTintButton._contentWrapper.Padding = iconTintButton.Padding;
	}

	private static void OnBorderChanged(BindableObject bindable, object oldValue, object newValue)
	{
		IconTintButton iconTintButton = (IconTintButton)bindable;
		iconTintButton._border.Stroke = iconTintButton.BorderColor;
		iconTintButton._border.StrokeThickness = iconTintButton.BorderThickness;
		iconTintButton._border.StrokeShape = new RoundRectangle
		{
			CornerRadius = iconTintButton.CornerRadius
		};
	}

	private void UpdateVisualState()
	{
		_icon.Opacity = (IsEnabled ? 1.0 : 0.5);
		_label.TextColor = (IsEnabled ? TextColor : DisabledTextColor);
		_label.FontSize = TextFontSize;
		_label.FontAttributes = TextFontAttributes;
		_layout.Orientation = Orientation;
		_layout.Spacing = Spacing;
		_tintBehavior.TintColor = (IsEnabled ? EnabledTintColor : DisabledTintColor);
	}

	private async void OnTapped(object sender, EventArgs e)
	{
		if (!IsEnabled)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				DisabledTapped?.Invoke(this, EventArgs.Empty);
			});
		}
		else
		{
			if (Interlocked.Exchange(ref _animating, 1) == 1)
			{
				return;
			}
			try
			{
				if (IsAnimationEnabled && SharedSettings.Current.UIAnimations && Handler != null)
				{
					await MainThread.InvokeOnMainThreadAsync(async () =>
					{
						_ = 1;
						try
						{
							this.CancelAnimations();
							Task<bool> task = this.ScaleTo(1.1, 100u, Easing.CubicOut);
							try
							{
								await task.WaitAsync(TimeSpan.FromMilliseconds(250L));
							}
							catch (TimeoutException)
							{
								Scale = 1.1;
							}
							Task<bool> task2 = this.ScaleTo(1.0, 50u, Easing.CubicIn);
							try
							{
								await task2.WaitAsync(TimeSpan.FromMilliseconds(250L));
							}
							catch (TimeoutException)
							{
								Scale = 1.0;
							}
						}
						catch
						{
							if (Handler != null)
							{
								Scale = 1.0;
							}
						}
					});
				}
				await MainThread.InvokeOnMainThreadAsync(() =>
				{
					ICommand command = Command;
					if (command == null || command.CanExecute(CommandParameter))
					{
						Command?.Execute(CommandParameter);
					}
					Tapped?.Invoke(this, EventArgs.Empty);
				});
			}
			finally
			{
				Interlocked.Exchange(ref _animating, 0);
			}
		}
	}
}
