using System;
using System.Globalization;
using System.Text;
using CommunityToolkit.Maui.Core.Platform;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsNumericEntry : SettingsEntryItemBase
{
	protected CustomEntry? _entry;

	protected readonly Label _valueLabel;

	protected readonly BoxView _underline;

	protected readonly Grid _entryContainer;

	protected bool _internalUpdate;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(object), typeof(SettingsNumericEntry), null, BindingMode.TwoWay, null, OnValuePropertyChanged);

	public static readonly BindableProperty DecimalPlacesProperty = BindableProperty.Create("DecimalPlaces", typeof(int?), typeof(SettingsNumericEntry), null, BindingMode.OneWay, null, OnNumericConfigurationChanged);

	public static readonly BindableProperty MinimumProperty = BindableProperty.Create("Minimum", typeof(decimal?), typeof(SettingsNumericEntry), null, BindingMode.OneWay, null, OnRangePropertyChanged);

	public static readonly BindableProperty MaximumProperty = BindableProperty.Create("Maximum", typeof(decimal?), typeof(SettingsNumericEntry), null, BindingMode.OneWay, null, OnRangePropertyChanged);

	public static readonly BindableProperty EntryTextColorProperty = BindableProperty.Create("EntryTextColor", typeof(Color), typeof(SettingsNumericEntry), Colors.Black, BindingMode.OneWay, null, OnEntryAppearanceChanged);

	public static readonly BindableProperty EntryFontSizeProperty = BindableProperty.Create("EntryFontSize", typeof(double), typeof(SettingsNumericEntry), 14.0, BindingMode.OneWay, null, OnEntryAppearanceChanged);

	public static readonly BindableProperty EntryFontAttributesProperty = BindableProperty.Create("EntryFontAttributes", typeof(FontAttributes), typeof(SettingsNumericEntry), FontAttributes.None, BindingMode.OneWay, null, OnEntryAppearanceChanged);

	public static readonly BindableProperty EntryUnderlineColorProperty = BindableProperty.Create("EntryUnderlineColor", typeof(Color), typeof(SettingsNumericEntry), Colors.Gray, BindingMode.OneWay, null, OnEntryAppearanceChanged);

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

	public int? DecimalPlaces
	{
		get
		{
			return (int?)GetValue(DecimalPlacesProperty);
		}
		set
		{
			SetValue(DecimalPlacesProperty, value);
		}
	}

	public decimal? Minimum
	{
		get
		{
			return (decimal?)GetValue(MinimumProperty);
		}
		set
		{
			SetValue(MinimumProperty, value);
		}
	}

	public decimal? Maximum
	{
		get
		{
			return (decimal?)GetValue(MaximumProperty);
		}
		set
		{
			SetValue(MaximumProperty, value);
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

	public SettingsNumericEntry()
	{
		_valueLabel = new Label
		{
			HorizontalTextAlignment = TextAlignment.End,
			VerticalTextAlignment = TextAlignment.Center,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			MinimumWidthRequest = 100.0,
			FlowDirection = FlowDirection.LeftToRight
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
		ApplyEntryAppearance();
		RefreshValueLabel();
	}

	protected override void OnTapped()
	{
		base.OnTapped();
		FocusEntry();
	}

	protected CustomEntry EnsureEntry()
	{
		if (_entry != null)
		{
			return _entry;
		}
		_entry = new CustomEntry
		{
			Keyboard = Keyboard.Text,
			HorizontalTextAlignment = TextAlignment.End,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			WidthRequest = 100.0,
			IOS_BorderStyle = EntryBorderStyle.None,
			FlowDirection = FlowDirection.LeftToRight
		};
		_entry.TextChanged += OnTextChanged;
		_entry.Completed += HandleCompleted;
		_entry.Unfocused += HandleUnfocused;
		_entry.Focused += HandleFocused;
		ApplyEntryAppearance();
		UpdateEntryText();
		_entryContainer.Children.Remove(_valueLabel);
		GridExtensions.Add(_entryContainer, _entry);
		return _entry;
	}

	protected void FocusEntry()
	{
		if (IsEnabled)
		{
			EnsureEntry().Focus();
		}
	}

	public void ShowKeyboard()
	{
		CustomEntry customEntry = EnsureEntry();
		customEntry.Focus();
		customEntry.ShowKeyboardAsync();
	}

	protected virtual void OnEntryFocused(object? sender, FocusEventArgs e)
	{
	}

	protected virtual void OnUnfocused()
	{
	}

	protected virtual void OnValueChanged(object? oldValue, object? newValue)
	{
		RefreshValueLabel();
		if (_entry != null && !_entry.IsFocused)
		{
			UpdateEntryText();
		}
	}

	protected virtual void OnRangeChanged()
	{
	}

	protected virtual void OnDecimalPlacesChanged()
	{
	}

	protected virtual void OnTextChanged(object? sender, TextChangedEventArgs e)
	{
		if (_internalUpdate)
		{
			return;
		}
		if (string.IsNullOrWhiteSpace(e.NewTextValue))
		{
			Value = null;
			return;
		}
		string text = FilterNumericInput(e.NewTextValue);
		decimal result;
		if (text != e.NewTextValue)
		{
			SetEntryPreview(text);
		}
		else if (TryParseNumericValue(text, out result))
		{
			if (Minimum.HasValue && result < Minimum.Value)
			{
				result = Minimum.Value;
			}
			if (Maximum.HasValue && result > Maximum.Value)
			{
				result = Maximum.Value;
			}
			Value = ConvertValueToOriginalType(result);
		}
	}

	protected virtual void UpdateEntryText()
	{
		SetEntryPreview(FormatValue(Value));
	}

	protected void SetEntryPreview(string text)
	{
		if (_entry != null && !(_entry.Text == text))
		{
			_internalUpdate = true;
			_entry.Text = text;
			_internalUpdate = false;
		}
	}

	protected void SetEntryPreview(double value)
	{
		decimal num = (decimal)value;
		SetEntryPreview(FormatValue(num));
	}

	protected string FormatValue(object? value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		string text = (DecimalPlaces.HasValue ? ("0." + new string('#', DecimalPlaces.Value)) : "G");
		string text2;
		if (!(value is IFormattable formattable))
		{
			text2 = value.ToString();
			if (text2 == null)
			{
				return string.Empty;
			}
		}
		else
		{
			text2 = formattable.ToString(text, CultureInfo.InvariantCulture);
		}
		return text2;
	}

	protected string FilterNumericInput(string? input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder(input.Length);
		bool flag = false;
		bool flag2 = false;
		foreach (char c2 in input)
		{
			if (char.IsDigit(c2))
			{
				stringBuilder.Append(c2);
			}
			else if (c2 == '-' && stringBuilder.Length == 0 && !flag2)
			{
				stringBuilder.Append(c2);
				flag2 = true;
			}
			else if ((c2 == '.' || c2 == ',') && !flag)
			{
				stringBuilder.Append('.');
				flag = true;
			}
		}
		return stringBuilder.ToString();
	}

	protected void FormatEntry()
	{
		if (_entry != null)
		{
			UpdateEntryText();
		}
	}

	protected bool TryParseNumericValue(string text, out decimal result)
	{
		return decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out result);
	}

	protected object ConvertValueToOriginalType(decimal value)
	{
		object value2 = Value;
		if (value2 is int)
		{
			return (int)Math.Clamp(value, -2147483648m, 2147483647m);
		}
		if (value2 is long)
		{
			return (long)Math.Clamp(value, -9223372036854775808m, 9223372036854775807m);
		}
		if (value2 is double)
		{
			return (double)value;
		}
		if (value2 is float)
		{
			return (float)value;
		}
		return value;
	}

	private void HandleCompleted(object? sender, EventArgs e)
	{
		FormatEntry();
		if (_entry != null)
		{
			_entry.HideKeyboardAsync();
		}
	}

	private void HandleFocused(object? sender, FocusEventArgs e)
	{
		OnEntryFocused(sender, e);
	}

	private void HandleUnfocused(object? sender, FocusEventArgs e)
	{
		FormatEntry();
		if (_entry != null)
		{
			_entry.HideKeyboardAsync();
		}
		OnUnfocused();
		Dispatcher.Dispatch(ReleaseEntry);
	}

	private void ReleaseEntry()
	{
		if (_entry != null && !_entry.IsFocused)
		{
			CustomEntry entry = _entry;
			entry.TextChanged -= OnTextChanged;
			entry.Completed -= HandleCompleted;
			entry.Unfocused -= HandleUnfocused;
			entry.Focused -= HandleFocused;
			_entryContainer.Children.Remove(entry);
			_entry = null;
			if (!_entryContainer.Children.Contains(_valueLabel))
			{
				GridExtensions.Add(_entryContainer, _valueLabel);
			}
			RefreshValueLabel();
		}
	}

	private static void OnValuePropertyChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsNumericEntry)bindable).OnValueChanged(oldValue, newValue);
	}

	private static void OnNumericConfigurationChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsNumericEntry settingsNumericEntry = (SettingsNumericEntry)bindable;
		settingsNumericEntry.RefreshValueLabel();
		settingsNumericEntry.UpdateEntryText();
		settingsNumericEntry.OnDecimalPlacesChanged();
	}

	private static void OnRangePropertyChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsNumericEntry)bindable).OnRangeChanged();
	}

	private static void OnEntryAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsNumericEntry)bindable).ApplyEntryAppearance();
	}

	private void RefreshValueLabel()
	{
		_valueLabel.Text = FormatValue(Value);
		_valueLabel.TextColor = EntryTextColor;
	}

	private void ApplyEntryAppearance()
	{
		if (_valueLabel != null)
		{
			_valueLabel.TextColor = EntryTextColor;
			_valueLabel.FontSize = EntryFontSize;
			_valueLabel.FontAttributes = EntryFontAttributes;
		}
		if (_underline != null)
		{
			_underline.BackgroundColor = (IsSet(EntryUnderlineColorProperty) ? EntryUnderlineColor : EntryTextColor);
		}
		if (_entry != null)
		{
			_entry.TextColor = EntryTextColor;
			_entry.FontSize = EntryFontSize;
			_entry.FontAttributes = EntryFontAttributes;
		}
	}
}
