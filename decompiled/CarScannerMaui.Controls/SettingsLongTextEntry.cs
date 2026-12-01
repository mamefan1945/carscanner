using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsLongTextEntry : SettingsVerticalItemBase
{
	private readonly Grid _entryLayout;

	private readonly Label _valueLabel;

	private readonly BoxView _underline;

	private CustomEntry? _entry;

	private bool _internalUpdate;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(string), typeof(SettingsLongTextEntry), null, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty EntryPlaceholderProperty = BindableProperty.Create("EntryPlaceholder", typeof(string), typeof(SettingsLongTextEntry), null, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryPlaceholderColorProperty = BindableProperty.Create("EntryPlaceholderColor", typeof(Color), typeof(SettingsLongTextEntry), Colors.Gray, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryTextColorProperty = BindableProperty.Create("EntryTextColor", typeof(Color), typeof(SettingsLongTextEntry), Colors.Black, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryFontSizeProperty = BindableProperty.Create("EntryFontSize", typeof(double), typeof(SettingsLongTextEntry), 14.0, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryFontAttributesProperty = BindableProperty.Create("EntryFontAttributes", typeof(FontAttributes), typeof(SettingsLongTextEntry), FontAttributes.None, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryUnderlineColorProperty = BindableProperty.Create("EntryUnderlineColor", typeof(Color), typeof(SettingsLongTextEntry), Colors.Gray, BindingMode.OneWay, null, OnAppearanceChanged);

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

	public string? EntryPlaceholder
	{
		get
		{
			return (string)GetValue(EntryPlaceholderProperty);
		}
		set
		{
			SetValue(EntryPlaceholderProperty, value);
		}
	}

	public Color EntryPlaceholderColor
	{
		get
		{
			return (Color)GetValue(EntryPlaceholderColorProperty);
		}
		set
		{
			SetValue(EntryPlaceholderColorProperty, value);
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

	public SettingsLongTextEntry()
	{
		_valueLabel = new Label
		{
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start
		};
		_underline = new BoxView
		{
			HeightRequest = 1.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start
		};
		if (OperatingSystem.IsAndroid())
		{
			_underline.IsVisible = false;
		}
		_entryLayout = new Grid
		{
			RowDefinitions = new RowDefinitionCollection
			{
				new RowDefinition(GridLength.Auto),
				new RowDefinition(GridLength.Auto)
			},
			RowSpacing = 2.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start
		};
		GridExtensions.Add(_entryLayout, _valueLabel);
		_entryLayout.Add(_underline, 0, 1);
		SetMainContent(_entryLayout);
		ContentTouch = false;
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
			BackgroundColor = Colors.Transparent,
			IOS_BorderStyle = EntryBorderStyle.None,
			HorizontalTextAlignment = TextAlignment.Start,
			VerticalOptions = LayoutOptions.Start,
			HorizontalOptions = LayoutOptions.Fill
		};
		_entry.TextChanged += HandleTextChanged;
		_entry.Unfocused += HandleUnfocused;
		ApplyAppearance();
		SetEntryText(Value);
		_entryLayout.Children.Remove(_valueLabel);
		GridExtensions.Add(_entryLayout, _entry);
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
			_entryLayout.Children.Remove(entry);
			_entry = null;
			if (!_entryLayout.Children.Contains(_valueLabel))
			{
				GridExtensions.Add(_entryLayout, _valueLabel);
			}
			RefreshValueLabel();
		}
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongTextEntry settingsLongTextEntry = (SettingsLongTextEntry)bindable;
		settingsLongTextEntry.RefreshValueLabel();
		if (settingsLongTextEntry._entry != null && !settingsLongTextEntry._entry.IsFocused)
		{
			settingsLongTextEntry.SetEntryText((string)newValue);
		}
	}

	private static void OnAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsLongTextEntry)bindable).ApplyAppearance();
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
		bool flag = !string.IsNullOrEmpty(Value);
		_valueLabel.Text = (flag ? Value : EntryPlaceholder);
		_valueLabel.TextColor = (flag ? EntryTextColor : EntryPlaceholderColor);
	}

	private void ApplyAppearance()
	{
		if (_valueLabel != null)
		{
			_valueLabel.FontSize = EntryFontSize;
			_valueLabel.FontAttributes = EntryFontAttributes;
			_underline.BackgroundColor = EntryUnderlineColor;
			RefreshValueLabel();
		}
		if (_entry != null)
		{
			_entry.FontSize = EntryFontSize;
			_entry.FontAttributes = EntryFontAttributes;
			_entry.TextColor = EntryTextColor;
			_entry.Placeholder = EntryPlaceholder;
			_entry.PlaceholderColor = EntryPlaceholderColor;
		}
	}
}
