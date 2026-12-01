using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsLongTextEditor : SettingsVerticalItemBase
{
	private readonly Grid _editorLayout;

	private readonly Label _valueLabel;

	private readonly BoxView _underline;

	private Editor? _editor;

	private bool _internalUpdate;

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(string), typeof(SettingsLongTextEditor), null, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty EntryPlaceholderProperty = BindableProperty.Create("EntryPlaceholder", typeof(string), typeof(SettingsLongTextEditor), null, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryPlaceholderColorProperty = BindableProperty.Create("EntryPlaceholderColor", typeof(Color), typeof(SettingsLongTextEditor), Colors.Gray, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryTextColorProperty = BindableProperty.Create("EntryTextColor", typeof(Color), typeof(SettingsLongTextEditor), Colors.Black, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryFontSizeProperty = BindableProperty.Create("EntryFontSize", typeof(double), typeof(SettingsLongTextEditor), 14.0, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryFontAttributesProperty = BindableProperty.Create("EntryFontAttributes", typeof(FontAttributes), typeof(SettingsLongTextEditor), FontAttributes.None, BindingMode.OneWay, null, OnAppearanceChanged);

	public static readonly BindableProperty EntryUnderlineColorProperty = BindableProperty.Create("EntryUnderlineColor", typeof(Color), typeof(SettingsLongTextEditor), Colors.Gray, BindingMode.OneWay, null, OnAppearanceChanged);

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

	public SettingsLongTextEditor()
	{
		_valueLabel = new Label
		{
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start,
			LineBreakMode = LineBreakMode.WordWrap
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
		_editorLayout = new Grid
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
		GridExtensions.Add(_editorLayout, _valueLabel);
		_editorLayout.Add(_underline, 0, 1);
		SetMainContent(_editorLayout);
		ContentTouch = false;
		ApplyAppearance();
		RefreshValueLabel();
	}

	protected override void OnTapped()
	{
		base.OnTapped();
		FocusEditor();
	}

	private void FocusEditor()
	{
		if (IsEnabled)
		{
			EnsureEditor().Focus();
		}
	}

	private Editor EnsureEditor()
	{
		if (_editor != null)
		{
			return _editor;
		}
		_editor = new Editor
		{
			BackgroundColor = Colors.Transparent,
			AutoSize = EditorAutoSizeOption.TextChanges,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start
		};
		_editor.TextChanged += HandleTextChanged;
		_editor.Unfocused += HandleUnfocused;
		ApplyAppearance();
		SetEditorText(Value);
		_editorLayout.Children.Remove(_valueLabel);
		GridExtensions.Add(_editorLayout, _editor);
		return _editor;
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
		Dispatcher.Dispatch(ReleaseEditor);
	}

	private void ReleaseEditor()
	{
		if (_editor != null && !_editor.IsFocused)
		{
			Editor editor = _editor;
			editor.TextChanged -= HandleTextChanged;
			editor.Unfocused -= HandleUnfocused;
			_editorLayout.Children.Remove(editor);
			_editor = null;
			if (!_editorLayout.Children.Contains(_valueLabel))
			{
				GridExtensions.Add(_editorLayout, _valueLabel);
			}
			RefreshValueLabel();
		}
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongTextEditor settingsLongTextEditor = (SettingsLongTextEditor)bindable;
		settingsLongTextEditor.RefreshValueLabel();
		if (settingsLongTextEditor._editor != null && !settingsLongTextEditor._editor.IsFocused)
		{
			settingsLongTextEditor.SetEditorText((string)newValue);
		}
	}

	private static void OnAppearanceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsLongTextEditor)bindable).ApplyAppearance();
	}

	private void SetEditorText(string? text)
	{
		if (_editor != null && !(_editor.Text == text))
		{
			_internalUpdate = true;
			_editor.Text = text;
			_internalUpdate = false;
		}
	}

	private void RefreshValueLabel()
	{
		if (_valueLabel != null)
		{
			bool flag = !string.IsNullOrEmpty(Value);
			_valueLabel.Text = (flag ? Value : EntryPlaceholder);
			_valueLabel.TextColor = (flag ? EntryTextColor : EntryPlaceholderColor);
		}
	}

	private void ApplyAppearance()
	{
		if (_valueLabel != null)
		{
			_valueLabel.FontSize = EntryFontSize;
			_valueLabel.FontAttributes = EntryFontAttributes;
		}
		if (_underline != null)
		{
			_underline.BackgroundColor = EntryUnderlineColor;
		}
		RefreshValueLabel();
		if (_editor != null)
		{
			_editor.FontSize = EntryFontSize;
			_editor.FontAttributes = EntryFontAttributes;
			_editor.TextColor = EntryTextColor;
			_editor.Placeholder = EntryPlaceholder;
			_editor.PlaceholderColor = EntryPlaceholderColor;
		}
	}
}
