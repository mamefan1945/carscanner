using System;
using System.Collections;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsLongPicker : SettingsVerticalItemBase
{
	private readonly Label _valueLabel;

	private readonly Label _arrowLabel;

	private readonly Grid _valueAndArrowLayout;

	private readonly BoxView _underline;

	private readonly VerticalStackLayout _contentLayout;

	private CustomPicker? _picker;

	private IList _items = Array.Empty<object>();

	private bool _updating;

	private bool _openPickerWhenLoaded;

	public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable), typeof(SettingsLongPicker), null, BindingMode.OneWay, null, OnItemsSourceChanged);

	public static readonly BindableProperty ItemDisplayBindingProperty = BindableProperty.Create("ItemDisplayBinding", typeof(BindingBase), typeof(SettingsLongPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ItemDisplayPropertyProperty = BindableProperty.Create("ItemDisplayProperty", typeof(string), typeof(SettingsLongPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ItemDisplayConverterProperty = BindableProperty.Create("ItemDisplayConverter", typeof(IValueConverter), typeof(SettingsLongPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ItemStringFormatProperty = BindableProperty.Create("ItemStringFormat", typeof(string), typeof(SettingsLongPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(object), typeof(SettingsLongPicker), null, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create("SelectedIndex", typeof(int), typeof(SettingsLongPicker), -1, BindingMode.TwoWay, null, OnSelectedIndexChanged);

	public static readonly BindableProperty ValueFontSizeProperty = BindableProperty.Create("ValueFontSize", typeof(double), typeof(SettingsLongPicker), 14.0, BindingMode.OneWay, null, OnValueStyleChanged);

	public static readonly BindableProperty ValueFontAttributesProperty = BindableProperty.Create("ValueFontAttributes", typeof(FontAttributes), typeof(SettingsLongPicker), FontAttributes.None, BindingMode.OneWay, null, OnValueStyleChanged);

	public static readonly BindableProperty ValueTextColorProperty = BindableProperty.Create("ValueTextColor", typeof(Color), typeof(SettingsLongPicker), Colors.Black, BindingMode.OneWay, null, OnValueStyleChanged);

	public static readonly BindableProperty ArrowColorProperty = BindableProperty.Create("ArrowColor", typeof(Color), typeof(SettingsLongPicker), Colors.Gray, BindingMode.OneWay, null, OnArrowStyleChanged);

	public static readonly BindableProperty UnderlineColorProperty = BindableProperty.Create("UnderlineColor", typeof(Color), typeof(SettingsLongPicker), Colors.Gray, BindingMode.OneWay, null, OnUnderlineStyleChanged);

	public IEnumerable? ItemsSource
	{
		get
		{
			return (IEnumerable)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
		}
	}

	public BindingBase? ItemDisplayBinding
	{
		get
		{
			return (BindingBase)GetValue(ItemDisplayBindingProperty);
		}
		set
		{
			SetValue(ItemDisplayBindingProperty, value);
		}
	}

	public string? ItemDisplayProperty
	{
		get
		{
			return (string)GetValue(ItemDisplayPropertyProperty);
		}
		set
		{
			SetValue(ItemDisplayPropertyProperty, value);
		}
	}

	public IValueConverter? ItemDisplayConverter
	{
		get
		{
			return (IValueConverter)GetValue(ItemDisplayConverterProperty);
		}
		set
		{
			SetValue(ItemDisplayConverterProperty, value);
		}
	}

	public string? ItemStringFormat
	{
		get
		{
			return (string)GetValue(ItemStringFormatProperty);
		}
		set
		{
			SetValue(ItemStringFormatProperty, value);
		}
	}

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

	public int SelectedIndex
	{
		get
		{
			return (int)GetValue(SelectedIndexProperty);
		}
		set
		{
			SetValue(SelectedIndexProperty, value);
		}
	}

	public object? SelectedItem
	{
		get
		{
			if (SelectedIndex < 0 || SelectedIndex >= _items.Count)
			{
				return null;
			}
			return _items[SelectedIndex];
		}
	}

	public double ValueFontSize
	{
		get
		{
			return (double)GetValue(ValueFontSizeProperty);
		}
		set
		{
			SetValue(ValueFontSizeProperty, value);
		}
	}

	public FontAttributes ValueFontAttributes
	{
		get
		{
			return (FontAttributes)GetValue(ValueFontAttributesProperty);
		}
		set
		{
			SetValue(ValueFontAttributesProperty, value);
		}
	}

	public Color ValueTextColor
	{
		get
		{
			return (Color)GetValue(ValueTextColorProperty);
		}
		set
		{
			SetValue(ValueTextColorProperty, value);
		}
	}

	public Color ArrowColor
	{
		get
		{
			return (Color)GetValue(ArrowColorProperty);
		}
		set
		{
			SetValue(ArrowColorProperty, value);
		}
	}

	public Color UnderlineColor
	{
		get
		{
			return (Color)GetValue(UnderlineColorProperty);
		}
		set
		{
			SetValue(UnderlineColorProperty, value);
		}
	}

	public event EventHandler? SelectedChanged;

	public event EventHandler? SelectedIndexChanged;

	public SettingsLongPicker()
	{
		_valueLabel = new Label
		{
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.StartAndExpand,
			InputTransparent = true
		};
		_arrowLabel = new Label
		{
			Text = "▼",
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End,
			InputTransparent = true
		};
		_valueAndArrowLayout = new Grid
		{
			ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition(GridLength.Star),
				new ColumnDefinition(GridLength.Auto)
			},
			ColumnSpacing = 4.0,
			VerticalOptions = LayoutOptions.Start,
			HorizontalOptions = LayoutOptions.Fill
		};
		GridExtensions.Add(_valueAndArrowLayout, _valueLabel);
		_valueAndArrowLayout.Add(_arrowLabel, 1);
		_underline = new BoxView
		{
			HeightRequest = 1.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start
		};
		_contentLayout = new VerticalStackLayout
		{
			Spacing = 2.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start,
			Children = 
			{
				(IView)_valueAndArrowLayout,
				(IView)_underline
			}
		};
		SetMainContent(_contentLayout);
		ApplyValueStyle();
		ApplyArrowStyle();
		ApplyUnderlineStyle();
	}

	protected override void OnTapped()
	{
		base.OnTapped();
		OpenPicker();
	}

	private CustomPicker EnsurePicker()
	{
		if (_picker != null)
		{
			return _picker;
		}
		_picker = new CustomPicker
		{
			Opacity = 0.0,
			WidthRequest = 1.0,
			HeightRequest = 1.0,
			HorizontalOptions = LayoutOptions.End,
			VerticalOptions = LayoutOptions.End,
			ItemsSource = _items,
			ItemDisplayBinding = SettingsPickerDisplayHelper.CreateBinding(ItemDisplayBinding, ItemDisplayProperty, ItemDisplayConverter, ItemStringFormat),
			SelectedIndex = SelectedIndex
		};
		_picker.SelectedIndexChanged += HandlePickerSelectedIndexChanged;
		_picker.Loaded += HandlePickerLoaded;
		Grid.SetColumnSpan((BindableObject)_picker, 2);
		_valueAndArrowLayout.Children.Add(_picker);
		return _picker;
	}

	private void OpenPicker()
	{
		CustomPicker customPicker = EnsurePicker();
		if (customPicker.IsLoaded)
		{
			_openPickerWhenLoaded = false;
			customPicker.IsOpen = true;
		}
		else
		{
			_openPickerWhenLoaded = true;
		}
	}

	private void HandlePickerLoaded(object? sender, EventArgs e)
	{
		if (_openPickerWhenLoaded && _picker != null)
		{
			_openPickerWhenLoaded = false;
			if (_picker.IsEnabled)
			{
				_picker.IsOpen = true;
			}
		}
	}

	private static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongPicker settingsLongPicker = (SettingsLongPicker)bindable;
		object obj = newValue as IList;
		if (obj == null)
		{
			IEnumerable obj2 = newValue as IEnumerable;
			IList list = ((obj2 != null) ? obj2.Cast<object>().ToList() : null);
			obj = list ?? Array.Empty<object>();
		}
		settingsLongPicker._items = (IList)obj;
		if (settingsLongPicker._picker != null)
		{
			settingsLongPicker._picker.ItemsSource = settingsLongPicker._items;
		}
		if (settingsLongPicker.Value != null)
		{
			settingsLongPicker.SyncFromValue();
		}
		else if (settingsLongPicker.SelectedIndex >= 0)
		{
			settingsLongPicker.SyncFromIndex(settingsLongPicker.SelectedIndex, updateValue: true);
		}
		else
		{
			settingsLongPicker.RefreshValueText();
		}
	}

	private static void OnItemPresentationChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongPicker settingsLongPicker = (SettingsLongPicker)bindable;
		if (settingsLongPicker._picker != null)
		{
			settingsLongPicker._picker.ItemDisplayBinding = SettingsPickerDisplayHelper.CreateBinding(settingsLongPicker.ItemDisplayBinding, settingsLongPicker.ItemDisplayProperty, settingsLongPicker.ItemDisplayConverter, settingsLongPicker.ItemStringFormat);
		}
		settingsLongPicker.RefreshValueText();
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongPicker settingsLongPicker = (SettingsLongPicker)bindable;
		if (!settingsLongPicker._updating)
		{
			settingsLongPicker.SyncFromValue();
			settingsLongPicker.SelectedChanged?.Invoke(settingsLongPicker, EventArgs.Empty);
		}
	}

	private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongPicker settingsLongPicker = (SettingsLongPicker)bindable;
		if (!settingsLongPicker._updating)
		{
			settingsLongPicker.SyncFromIndex((int)newValue, updateValue: true);
		}
	}

	private void HandlePickerSelectedIndexChanged(object? sender, EventArgs e)
	{
		if (!_updating && _picker != null)
		{
			int selectedIndex = _picker.SelectedIndex;
			_updating = true;
			SelectedIndex = selectedIndex;
			Value = ((selectedIndex >= 0 && selectedIndex < _items.Count) ? _items[selectedIndex] : null);
			RefreshValueText();
			_updating = false;
			SelectedChanged?.Invoke(this, EventArgs.Empty);
			SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
		}
	}

	private void SyncFromValue()
	{
		int num = ((Value == null) ? (-1) : _items.IndexOf(Value));
		_updating = true;
		SelectedIndex = num;
		if (_picker != null && _picker.SelectedIndex != num)
		{
			_picker.SelectedIndex = num;
		}
		RefreshValueText();
		_updating = false;
	}

	private void SyncFromIndex(int index, bool updateValue)
	{
		if (_items.Count == 0 && index >= 0)
		{
			if (_picker != null)
			{
				_picker.SelectedIndex = -1;
			}
			_valueLabel.Text = string.Empty;
			return;
		}
		int num = ((index >= 0 && index < _items.Count) ? index : (-1));
		object obj = ((num >= 0) ? _items[num] : null);
		bool flag = !object.Equals(Value, obj);
		_updating = true;
		if (SelectedIndex != num)
		{
			SelectedIndex = num;
		}
		if (_picker != null && _picker.SelectedIndex != num)
		{
			_picker.SelectedIndex = num;
		}
		if (updateValue)
		{
			Value = obj;
		}
		RefreshValueText();
		_updating = false;
		if (flag)
		{
			SelectedChanged?.Invoke(this, EventArgs.Empty);
		}
	}

	private void RefreshValueText()
	{
		_valueLabel.Text = SettingsPickerDisplayHelper.GetDisplayString(SelectedItem, ItemDisplayBinding, ItemDisplayProperty, ItemDisplayConverter, ItemStringFormat);
	}

	private static void OnValueStyleChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsLongPicker settingsLongPicker = (SettingsLongPicker)bindable;
		settingsLongPicker.ApplyValueStyle();
		settingsLongPicker.ApplyArrowStyle();
	}

	private static void OnArrowStyleChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsLongPicker)bindable).ApplyArrowStyle();
	}

	private static void OnUnderlineStyleChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsLongPicker)bindable).ApplyUnderlineStyle();
	}

	private void ApplyValueStyle()
	{
		if (_valueLabel != null)
		{
			_valueLabel.FontSize = ValueFontSize;
			_valueLabel.FontAttributes = ValueFontAttributes;
			_valueLabel.TextColor = ValueTextColor;
		}
	}

	private void ApplyArrowStyle()
	{
		if (_arrowLabel != null)
		{
			_arrowLabel.FontSize = ValueFontSize;
			_arrowLabel.TextColor = ArrowColor;
		}
	}

	private void ApplyUnderlineStyle()
	{
		_underline.BackgroundColor = UnderlineColor;
	}
}
