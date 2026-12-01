using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

[XamlFilePath("Controls\\SettingsItemBase.xaml")]
public class SettingsItemBase : SettingsGestureGrid
{
	private Image? _iconImage;

	private EventHandler? _longPressed;

	public static readonly BindableProperty CommandProperty = BindableProperty.Create("Command", typeof(ICommand), typeof(SettingsItemBase));

	public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create("CommandParameter", typeof(object), typeof(SettingsItemBase));

	public static readonly BindableProperty LongPressCommandProperty = BindableProperty.Create("LongPressCommand", typeof(ICommand), typeof(SettingsItemBase));

	public static readonly BindableProperty LongPressCommandParameterProperty = BindableProperty.Create("LongPressCommandParameter", typeof(object), typeof(SettingsItemBase));

	public static readonly BindableProperty TitleProperty = BindableProperty.Create("Title", typeof(string), typeof(SettingsItemBase), null, BindingMode.OneWay, null, OnTitleChanged);

	public static readonly BindableProperty TitleColorProperty = BindableProperty.Create("TitleColor", typeof(Color), typeof(SettingsItemBase), Colors.Black, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty TitleFontSizeProperty = BindableProperty.Create("TitleFontSize", typeof(double), typeof(SettingsItemBase), 16.0, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty TitleFontAttributesProperty = BindableProperty.Create("TitleFontAttributes", typeof(FontAttributes), typeof(SettingsItemBase), FontAttributes.None, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty DescriptionProperty = BindableProperty.Create("Description", typeof(string), typeof(SettingsItemBase), null, BindingMode.OneWay, null, OnDescriptionChanged);

	public static readonly BindableProperty DescriptionColorProperty = BindableProperty.Create("DescriptionColor", typeof(Color), typeof(SettingsItemBase), Colors.Gray, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty DescriptionFontSizeProperty = BindableProperty.Create("DescriptionFontSize", typeof(double), typeof(SettingsItemBase), 14.0, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty DescriptionFontAttributesProperty = BindableProperty.Create("DescriptionFontAttributes", typeof(FontAttributes), typeof(SettingsItemBase), FontAttributes.None, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty IconSourceProperty = BindableProperty.Create("IconSource", typeof(ImageSource), typeof(SettingsItemBase), null, BindingMode.OneWay, null, OnIconSourceChanged);

	public static readonly BindableProperty IconVerticalAlignmentProperty = BindableProperty.Create("IconVerticalAlignment", typeof(LayoutOptions), typeof(SettingsItemBase), LayoutOptions.Center, BindingMode.OneWay, null, OnIconAppearanceChanged);

	public static readonly BindableProperty IconWidthProperty = BindableProperty.Create("IconWidth", typeof(double), typeof(SettingsItemBase), 32.0, BindingMode.OneWay, null, OnIconAppearanceChanged);

	public static readonly BindableProperty IconHeightProperty = BindableProperty.Create("IconHeight", typeof(double), typeof(SettingsItemBase), 32.0, BindingMode.OneWay, null, OnIconAppearanceChanged);

	public static readonly BindableProperty DescriptionAlignmentProperty = BindableProperty.Create("DescriptionAlignment", typeof(TextAlignment), typeof(SettingsItemBase), TextAlignment.Start, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty ValueVerticalAlignmentProperty = BindableProperty.Create("ValueVerticalAlignment", typeof(LayoutOptions), typeof(SettingsItemBase), LayoutOptions.Start);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label TitleLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label DescriptionLabel;

	protected Image IconImage => EnsureIconImage();

	protected Label _TitleLabel => TitleLabel;

	protected Label _DescriptionLabel => DescriptionLabel;

	protected Grid _MainGrid => this;

	public ICommand? Command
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

	public object? CommandParameter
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

	public ICommand? LongPressCommand
	{
		get
		{
			return (ICommand)GetValue(LongPressCommandProperty);
		}
		set
		{
			SetValue(LongPressCommandProperty, value);
		}
	}

	public object? LongPressCommandParameter
	{
		get
		{
			return GetValue(LongPressCommandParameterProperty);
		}
		set
		{
			SetValue(LongPressCommandParameterProperty, value);
		}
	}

	public string? Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
		}
	}

	public Color TitleColor
	{
		get
		{
			return (Color)GetValue(TitleColorProperty);
		}
		set
		{
			SetValue(TitleColorProperty, value);
		}
	}

	public double TitleFontSize
	{
		get
		{
			return (double)GetValue(TitleFontSizeProperty);
		}
		set
		{
			SetValue(TitleFontSizeProperty, value);
		}
	}

	public FontAttributes TitleFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(TitleFontAttributesProperty);
		}
		set
		{
			SetValue(TitleFontAttributesProperty, value);
		}
	}

	public string? Description
	{
		get
		{
			return (string)GetValue(DescriptionProperty);
		}
		set
		{
			SetValue(DescriptionProperty, value);
		}
	}

	public Color DescriptionColor
	{
		get
		{
			return (Color)GetValue(DescriptionColorProperty);
		}
		set
		{
			SetValue(DescriptionColorProperty, value);
		}
	}

	public double DescriptionFontSize
	{
		get
		{
			return (double)GetValue(DescriptionFontSizeProperty);
		}
		set
		{
			SetValue(DescriptionFontSizeProperty, value);
		}
	}

	public FontAttributes DescriptionFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(DescriptionFontAttributesProperty);
		}
		set
		{
			SetValue(DescriptionFontAttributesProperty, value);
		}
	}

	public ImageSource? IconSource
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

	public LayoutOptions IconVerticalAlignment
	{
		get
		{
			return (LayoutOptions)GetValue(IconVerticalAlignmentProperty);
		}
		set
		{
			SetValue(IconVerticalAlignmentProperty, value);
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

	public TextAlignment DescriptionAlignment
	{
		get
		{
			return (TextAlignment)GetValue(DescriptionAlignmentProperty);
		}
		set
		{
			SetValue(DescriptionAlignmentProperty, value);
		}
	}

	public LayoutOptions ValueVerticalAlignment
	{
		get
		{
			return (LayoutOptions)GetValue(ValueVerticalAlignmentProperty);
		}
		set
		{
			SetValue(ValueVerticalAlignmentProperty, value);
		}
	}

	public event EventHandler? Tapped;

	public event EventHandler? LongPressed
	{
		add
		{
			_longPressed = (EventHandler)Delegate.Combine(_longPressed, value);
		}
		remove
		{
			_longPressed = (EventHandler)Delegate.Remove(_longPressed, value);
		}
	}

	public SettingsItemBase()
	{
		InitializeComponent();
		ConfigureGesture(ExecuteTapGestureAsync, HasLongPressAction, ExecuteLongPressGestureAsync);
		ApplyTitle();
		ApplyDescription();
		ApplyIcon();
	}

	protected void BuildImage()
	{
		EnsureIconImage();
	}

	private Image EnsureIconImage()
	{
		if (_iconImage != null)
		{
			return _iconImage;
		}
		_iconImage = new Image();
		Grid.SetRow((BindableObject)_iconImage, 0);
		Grid.SetColumn((BindableObject)_iconImage, 0);
		Children.Add(_iconImage);
		ApplyIcon();
		return _iconImage;
	}

	protected void SetContent(View view)
	{
		Grid.SetRow((BindableObject)view, 0);
		Grid.SetColumn((BindableObject)view, 2);
		Children.Add(view);
	}

	protected virtual void OnTapped()
	{
		ICommand? command = Command;
		if (command != null && command.CanExecute(CommandParameter))
		{
			Command.Execute(CommandParameter);
		}
		Tapped?.Invoke(this, EventArgs.Empty);
	}

	protected virtual void OnLongPressed()
	{
		ICommand? longPressCommand = LongPressCommand;
		if (longPressCommand != null && longPressCommand.CanExecute(LongPressCommandParameter))
		{
			LongPressCommand.Execute(LongPressCommandParameter);
		}
		_longPressed?.Invoke(this, EventArgs.Empty);
	}

	private new bool HasLongPressAction()
	{
		ICommand? longPressCommand = LongPressCommand;
		if (longPressCommand == null || !longPressCommand.CanExecute(LongPressCommandParameter))
		{
			return _longPressed != null;
		}
		return true;
	}

	private Task ExecuteTapGestureAsync()
	{
		OnTapped();
		return Task.CompletedTask;
	}

	private Task ExecuteLongPressGestureAsync()
	{
		OnLongPressed();
		return Task.CompletedTask;
	}

	private static void OnTitleChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsItemBase)bindable).ApplyTitle();
	}

	private static void OnTitleAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsItemBase)bindable).ApplyTitle();
	}

	private static void OnDescriptionChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsItemBase)bindable).ApplyDescription();
	}

	private static void OnDescriptionAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsItemBase)bindable).ApplyDescription();
	}

	private void ApplyTitle()
	{
		if (TitleLabel != null)
		{
			TitleLabel.Text = Title;
			TitleLabel.TextColor = TitleColor;
			TitleLabel.FontSize = TitleFontSize;
			TitleLabel.FontAttributes = TitleFontAttributes;
		}
	}

	private void ApplyDescription()
	{
		if (DescriptionLabel != null)
		{
			DescriptionLabel.Text = Description;
			DescriptionLabel.TextColor = DescriptionColor;
			DescriptionLabel.FontSize = DescriptionFontSize;
			DescriptionLabel.FontAttributes = DescriptionFontAttributes;
			DescriptionLabel.HorizontalTextAlignment = DescriptionAlignment;
			DescriptionLabel.IsVisible = !string.IsNullOrWhiteSpace(Description);
		}
	}

	private static void OnIconSourceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsItemBase settingsItemBase = (SettingsItemBase)bindable;
		if (newValue != null)
		{
			settingsItemBase.EnsureIconImage();
		}
		settingsItemBase.ApplyIcon();
	}

	private static void OnIconAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsItemBase)bindable).ApplyIcon();
	}

	private void ApplyIcon()
	{
		if (_iconImage != null)
		{
			_iconImage.Source = IconSource;
			_iconImage.IsVisible = IconSource != null;
			_iconImage.VerticalOptions = IconVerticalAlignment;
			_iconImage.WidthRequest = IconWidth;
			_iconImage.HeightRequest = IconHeight;
		}
	}

	public static Layout? FindRootLayout(Element element)
	{
		Layout result = null;
		for (Element element2 = element; element2 != null; element2 = element2.Parent)
		{
			if (element2 is Layout layout)
			{
				result = layout;
			}
		}
		return result;
	}

	public void SetTitleLineBrakeMode(LineBreakMode mode)
	{
		TitleLabel.LineBreakMode = mode;
	}

	public void SetPadding(Thickness padding)
	{
		Padding = padding;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("TitleLabel")]
	[MemberNotNull("DescriptionLabel")]
	private void InitializeComponent()
	{
		Label label = new Label();
		Label label2 = new Label();
		SettingsItemBase settingsItemBase;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsItemBase = this) ?? new NameScope());
		NameScope.SetNameScope(settingsItemBase, nameScope);
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("TitleLabel", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "TitleLabel";
		}
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("DescriptionLabel", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "DescriptionLabel";
		}
		TitleLabel = label;
		DescriptionLabel = label2;
		settingsItemBase.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
		settingsItemBase.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		settingsItemBase.SetValue(Grid.ColumnSpacingProperty, 10.0);
		settingsItemBase.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(Grid.ColumnProperty, 1);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
		settingsItemBase.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 1);
		label2.SetValue(Grid.ColumnProperty, 1);
		label2.SetValue(View.MarginProperty, new Thickness(0.0, 4.0, 0.0, 0.0));
		label2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		settingsItemBase.Children.Add(label2);
	}
}
