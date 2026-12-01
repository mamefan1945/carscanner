using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsShortTextEntry : SettingsEntryItemBase
{
	private readonly Grid _entryContainer;

	private readonly Label _valueLabel;

	private readonly BoxView _underline;

	private CustomEntry? _entry;

	private bool _internalUpdate;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(string), typeof(SettingsShortTextEntry), null, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create("Placeholder", typeof(string), typeof(SettingsShortTextEntry), null, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty PlaceholderColorProperty = BindableProperty.Create("PlaceholderColor", typeof(Color), typeof(SettingsShortTextEntry), Colors.Gray, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryTextColorProperty = BindableProperty.Create("EntryTextColor", typeof(Color), typeof(SettingsShortTextEntry), Colors.Black, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryMinWidthProperty = BindableProperty.Create("EntryMinWidth", typeof(double), typeof(SettingsShortTextEntry), 100.0, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryFontSizeProperty = BindableProperty.Create("EntryFontSize", typeof(double), typeof(SettingsShortTextEntry), 14.0, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryFontAttributesProperty = BindableProperty.Create("EntryFontAttributes", typeof(FontAttributes), typeof(SettingsShortTextEntry), FontAttributes.None, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty KeyboardTypeProperty = BindableProperty.Create("KeyboardType", typeof(Keyboard), typeof(SettingsShortTextEntry), Keyboard.Default, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryUnderlineColorProperty = BindableProperty.Create("EntryUnderlineColor", typeof(Color), typeof(SettingsShortTextEntry), Colors.Gray, BindingMode.OneWay, null, OnAppearanceChanged);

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

	public string? Placeholder
	{
		get
		{
			return (string)GetValue(PlaceholderProperty);
		}
		set
		{
			SetValue(PlaceholderProperty, value);
		}
	}

	public Color PlaceholderColor
	{
		get
		{
			return (Color)GetValue(PlaceholderColorProperty);
		}
		set
		{
			SetValue(PlaceholderColorProperty, value);
		}
	}

	public Color EntryTextColor
	{
		get
		{
			return (Color)GetValue(EntryTextColorProperty);
		}
		set
		{
			SetValue(EntryTextColorProperty, value);
		}
	}

	public double EntryMinWidth
	{
		get
		{
			return (double)GetValue(EntryMinWidthProperty);
		}
		set
		{
			SetValue(EntryMinWidthProperty, value);
		}
	}

	public double EntryFontSize
	{
		get
		{
			return (double)GetValue(EntryFontSizeProperty);
		}
		set
		{
			SetValue(EntryFontSizeProperty, value);
		}
	}

	public FontAttributes EntryFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(EntryFontAttributesProperty);
		}
		set
		{
			SetValue(EntryFontAttributesProperty, value);
		}
	}

	public Keyboard KeyboardType
	{
		get
		{
			return (Keyboard)GetValue(KeyboardTypeProperty);
		}
		set
		{
			SetValue(KeyboardTypeProperty, value);
		}
	}

	public Color EntryUnderlineColor
	{
		get
		{
			return (Color)GetValue(EntryUnderlineColorProperty);
		}
		set
		{
			SetValue(EntryUnderlineColorProperty, value);
		}
	}

	public SettingsShortTextEntry()
	{
		_valueLabel = new Label
		{
			HorizontalTextAlignment = TextAlignment.End,
			VerticalTextAlignment = TextAlignment.Center,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End
		};
		_underline = new BoxView
		{
			HeightRequest = 1.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.End
		};
		if (OperatingSystem.IsAndroid())
		{
			_underline.IsVisible = false;
		}
		_entryContainer = new Grid
		{
			RowDefinitions = new RowDefinitionCollection
			{
				new RowDefinition(GridLength.Auto),
				new RowDefinition(GridLength.Auto)
			},
			RowSpacing = 2.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Center
		};
		GridExtensions.Add(_entryContainer, _valueLabel);
		_entryContainer.Add(_underline, 0, 1);
		SetContent(_entryContainer);
		ApplyAppearance();
		RefreshValueLabel();
	}

	protected override void OnTapped()
	{
		base.OnTapped();
		FocusEntry();
	}

	private void FocusEntry()
	{
		if (IsEnabled)
		{
			EnsureEntry().Focus();
		}
	}

	private CustomEntry EnsureEntry()
	{
		if (_entry != null)
		{
			return _entry;
		}
		_entry = new CustomEntry
		{
			HorizontalTextAlignment = TextAlignment.End,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			IOS_BorderStyle = EntryBorderStyle.None
		};
		_entry.TextChanged += HandleTextChanged;
		_entry.Unfocused += HandleUnfocused;
		ApplyAppearance();
		SetEntryText(Value);
		_entryContainer.Children.Remove(_valueLabel);
		GridExtensions.Add(_entryContainer, _entry);
		return _entry;
	}

	private void HandleTextChanged(object? sender, TextChangedEventArgs e)
	{
		if (!_internalUpdate)
		{
			Value = e.NewTextValue;
		}
	}

	private void HandleUnfocused(object? sender, FocusEventArgs e)
	{
		Dispatcher.Dispatch(ReleaseEntry);
	}

	private void ReleaseEntry()
	{
		if (_entry != null && !_entry.IsFocused)
		{
			CustomEntry entry = _entry;
			entry.TextChanged -= HandleTextChanged;
			entry.Unfocused -= HandleUnfocused;
			_entryContainer.Children.Remove(entry);
			_entry = null;
			if (!_entryContainer.Children.Contains(_valueLabel))
			{
				GridExtensions.Add(_entryContainer, _valueLabel);
			}
			RefreshValueLabel();
		}
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsShortTextEntry settingsShortTextEntry = (SettingsShortTextEntry)bindable;
		settingsShortTextEntry.RefreshValueLabel();
		if (settingsShortTextEntry._entry != null && !settingsShortTextEntry._entry.IsFocused)
		{
			settingsShortTextEntry.SetEntryText((string)newValue);
		}
	}

	private static void OnAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsShortTextEntry)bindable).ApplyAppearance();
	}

	private void SetEntryText(string? text)
	{
		if (_entry != null && !(_entry.Text == text))
		{
			_internalUpdate = true;
			_entry.Text = text;
			_internalUpdate = false;
		}
	}

	private void RefreshValueLabel()
	{
		if (_valueLabel != null)
		{
			bool flag = !string.IsNullOrEmpty(Value);
			_valueLabel.Text = (flag ? Value : Placeholder);
			_valueLabel.TextColor = (flag ? EntryTextColor : PlaceholderColor);
		}
	}

	private void ApplyAppearance()
	{
		if (_valueLabel != null)
		{
			_valueLabel.MinimumWidthRequest = EntryMinWidth;
			_valueLabel.FontSize = EntryFontSize;
			_valueLabel.FontAttributes = EntryFontAttributes;
		}
		if (_underline != null)
		{
			_underline.BackgroundColor = EntryUnderlineColor;
		}
		RefreshValueLabel();
		if (_entry != null)
		{
			_entry.MinimumWidthRequest = EntryMinWidth;
			_entry.FontSize = EntryFontSize;
			_entry.FontAttributes = EntryFontAttributes;
			_entry.TextColor = EntryTextColor;
			_entry.Placeholder = Placeholder;
			_entry.PlaceholderColor = PlaceholderColor;
			_entry.Keyboard = KeyboardType;
		}
	}
}
