using System;
using System.Collections;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public class SettingsPicker : SettingsItemBase
{
	private readonly Label _valueLabel;

	private readonly Label _arrowLabel;

	private readonly Grid _container;

	private CustomPicker? _picker;

	private IList _items = Array.Empty<object>();

	private bool _updating;

	private bool _openPickerWhenLoaded;

	public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create("ItemsSource", typeof(IEnumerable), typeof(SettingsPicker), null, BindingMode.OneWay, null, OnItemsSourceChanged);

	public static readonly BindableProperty ItemDisplayBindingProperty = BindableProperty.Create("ItemDisplayBinding", typeof(BindingBase), typeof(SettingsPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ItemDisplayPropertyProperty = BindableProperty.Create("ItemDisplayProperty", typeof(string), typeof(SettingsPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ItemDisplayConverterProperty = BindableProperty.Create("ItemDisplayConverter", typeof(IValueConverter), typeof(SettingsPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ItemStringFormatProperty = BindableProperty.Create("ItemStringFormat", typeof(string), typeof(SettingsPicker), null, BindingMode.OneWay, null, OnItemPresentationChanged);

	public static readonly BindableProperty ValueProperty = BindableProperty.Create("Value", typeof(object), typeof(SettingsPicker), null, BindingMode.TwoWay, null, OnValueChanged);

	public static readonly BindableProperty ValueFontSizeProperty = BindableProperty.Create("ValueFontSize", typeof(double), typeof(SettingsPicker), 14.0, BindingMode.OneWay, null, OnValueStyleChanged);

	public static readonly BindableProperty ValueFontAttributesProperty = BindableProperty.Create("ValueFontAttributes", typeof(FontAttributes), typeof(SettingsPicker), FontAttributes.None, BindingMode.OneWay, null, OnValueStyleChanged);

	public static readonly BindableProperty ValueTextColorProperty = BindableProperty.Create("ValueTextColor", typeof(Color), typeof(SettingsPicker), Colors.Black, BindingMode.OneWay, null, OnValueStyleChanged);

	public static readonly BindableProperty ArrowColorProperty = BindableProperty.Create("ArrowColor", typeof(Color), typeof(SettingsPicker), Colors.Gray, BindingMode.OneWay, null, OnArrowStyleChanged);

	public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create("SelectedIndex", typeof(int), typeof(SettingsPicker), -1, BindingMode.TwoWay, null, OnSelectedIndexChanged);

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

	public event EventHandler? SelectedChanged;

	public event EventHandler? SelectedIndexChanged;

	public SettingsPicker()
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
		_container = new Grid
		{
			ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition(GridLength.Star),
				new ColumnDefinition(GridLength.Auto)
			},
			ColumnSpacing = 1.0,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.Fill
		};
		GridExtensions.Add(_container, _valueLabel);
		_container.Add(_arrowLabel, 1);
		SetContent(_container);
		ApplyValueStyle();
		ApplyArrowStyle();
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
		_container.Children.Add(_picker);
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
		SettingsPicker settingsPicker = (SettingsPicker)bindable;
		object obj = newValue as IList;
		if (obj == null)
		{
			IEnumerable obj2 = newValue as IEnumerable;
			IList list = ((obj2 != null) ? obj2.Cast<object>().ToList() : null);
			obj = list ?? Array.Empty<object>();
		}
		settingsPicker._items = (IList)obj;
		if (settingsPicker._picker != null)
		{
			settingsPicker._picker.ItemsSource = settingsPicker._items;
		}
		if (settingsPicker.Value != null)
		{
			settingsPicker.SyncFromValue();
		}
		else if (settingsPicker.SelectedIndex >= 0)
		{
			settingsPicker.SyncFromIndex(settingsPicker.SelectedIndex, updateValue: true);
		}
		else
		{
			settingsPicker.RefreshValueText();
		}
	}

	private static void OnItemPresentationChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsPicker settingsPicker = (SettingsPicker)bindable;
		if (settingsPicker._picker != null)
		{
			settingsPicker._picker.ItemDisplayBinding = SettingsPickerDisplayHelper.CreateBinding(settingsPicker.ItemDisplayBinding, settingsPicker.ItemDisplayProperty, settingsPicker.ItemDisplayConverter, settingsPicker.ItemStringFormat);
		}
		settingsPicker.RefreshValueText();
	}

	private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsPicker settingsPicker = (SettingsPicker)bindable;
		if (!settingsPicker._updating)
		{
			settingsPicker.SyncFromValue();
			settingsPicker.SelectedChanged?.Invoke(settingsPicker, EventArgs.Empty);
		}
	}

	private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
	{
		SettingsPicker settingsPicker = (SettingsPicker)bindable;
		if (!settingsPicker._updating)
		{
			settingsPicker.SyncFromIndex((int)newValue, updateValue: true);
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
		SettingsPicker settingsPicker = (SettingsPicker)bindable;
		settingsPicker.ApplyValueStyle();
		settingsPicker.ApplyArrowStyle();
	}

	private static void OnArrowStyleChanged(BindableObject bindable, object oldValue, object newValue)
	{
		((SettingsPicker)bindable).ApplyArrowStyle();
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
}
