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

[XamlFilePath("Controls\\SettingsVerticalItemBase.xaml")]
public class SettingsVerticalItemBase : SettingsGestureGrid
{
	private View? _mainContent;

	private EventHandler? _longPressed;

	public static readonly BindableProperty CommandProperty = BindableProperty.Create("Command", typeof(ICommand), typeof(SettingsVerticalItemBase));

	public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create("CommandParameter", typeof(object), typeof(SettingsVerticalItemBase));

	public static readonly BindableProperty TitleProperty = BindableProperty.Create("Title", typeof(string), typeof(SettingsVerticalItemBase), null, BindingMode.OneWay, null, OnTitleChanged);

	public static readonly BindableProperty TitleColorProperty = BindableProperty.Create("TitleColor", typeof(Color), typeof(SettingsVerticalItemBase), Colors.Black, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty TitleFontSizeProperty = BindableProperty.Create("TitleFontSize", typeof(double), typeof(SettingsVerticalItemBase), 16.0, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty TitleFontAttributesProperty = BindableProperty.Create("TitleFontAttributes", typeof(FontAttributes), typeof(SettingsVerticalItemBase), FontAttributes.None, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty TitleAlignmentProperty = BindableProperty.Create("TitleAlignment", typeof(TextAlignment), typeof(SettingsVerticalItemBase), TextAlignment.Start, BindingMode.OneWay, null, OnTitleAppearanceChanged);

	public static readonly BindableProperty DescriptionProperty = BindableProperty.Create("Description", typeof(string), typeof(SettingsVerticalItemBase), null, BindingMode.OneWay, null, OnDescriptionChanged);

	public static readonly BindableProperty DescriptionColorProperty = BindableProperty.Create("DescriptionColor", typeof(Color), typeof(SettingsVerticalItemBase), Colors.Gray, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty DescriptionFontSizeProperty = BindableProperty.Create("DescriptionFontSize", typeof(double), typeof(SettingsVerticalItemBase), 14.0, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty DescriptionFontAttributesProperty = BindableProperty.Create("DescriptionFontAttributes", typeof(FontAttributes), typeof(SettingsVerticalItemBase), FontAttributes.None, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty DescriptionAlignmentProperty = BindableProperty.Create("DescriptionAlignment", typeof(TextAlignment), typeof(SettingsVerticalItemBase), TextAlignment.Start, BindingMode.OneWay, null, OnDescriptionAppearanceChanged);

	public static readonly BindableProperty LongPressCommandProperty = BindableProperty.Create("LongPressCommand", typeof(ICommand), typeof(SettingsVerticalItemBase));

	public static readonly BindableProperty LongPressCommandParameterProperty = BindableProperty.Create("LongPressCommandParameter", typeof(object), typeof(SettingsVerticalItemBase));

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label TitleLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label DescriptionLabel;

	protected bool ContentTouch
	{
		get
		{
			return !IgnoreInteractiveChildren;
		}
		set
		{
			IgnoreInteractiveChildren = !value;
		}
	}

	protected View? MainContent => _mainContent;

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

	public TextAlignment TitleAlignment
	{
		get
		{
			return (TextAlignment)GetValue(TitleAlignmentProperty);
		}
		set
		{
			SetValue(TitleAlignmentProperty, value);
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

	public SettingsVerticalItemBase()
	{
		InitializeComponent();
		ConfigureGesture(ExecuteTapGestureAsync, HasLongPressAction, ExecuteLongPressGestureAsync);
		ApplyTitle();
		ApplyDescription();
	}

	protected void SetMainContent(View view)
	{
		if (_mainContent != null)
		{
			Children.Remove(_mainContent);
		}
		_mainContent = view;
		Grid.SetRow((BindableObject)view, 1);
		Grid.SetColumn((BindableObject)view, 0);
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
		((SettingsVerticalItemBase)bindable).ApplyTitle();
	}

	private static void OnTitleAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsVerticalItemBase)bindable).ApplyTitle();
	}

	private static void OnDescriptionChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsVerticalItemBase)bindable).ApplyDescription();
	}

	private static void OnDescriptionAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsVerticalItemBase)bindable).ApplyDescription();
	}

	private void ApplyTitle()
	{
		if (TitleLabel != null)
		{
			TitleLabel.Text = Title;
			TitleLabel.TextColor = TitleColor;
			TitleLabel.FontSize = TitleFontSize;
			TitleLabel.FontAttributes = TitleFontAttributes;
			TitleLabel.HorizontalTextAlignment = TitleAlignment;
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

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("TitleLabel")]
	[MemberNotNull("DescriptionLabel")]
	private void InitializeComponent()
	{
		Label label = new Label();
		Label label2 = new Label();
		SettingsVerticalItemBase settingsVerticalItemBase;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsVerticalItemBase = this) ?? new NameScope());
		NameScope.SetNameScope(settingsVerticalItemBase, nameScope);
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
		settingsVerticalItemBase.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
		settingsVerticalItemBase.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(20.0));
		settingsVerticalItemBase.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star)));
		settingsVerticalItemBase.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		settingsVerticalItemBase.SetValue(Grid.RowSpacingProperty, 6.0);
		label.SetValue(Grid.RowProperty, 0);
		settingsVerticalItemBase.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 2);
		label2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsVerticalItemBase.Children.Add(label2);
	}
}
