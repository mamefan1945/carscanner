using System.Globalization;
using System.Reflection;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Controls;

internal static class SettingsPickerDisplayHelper
{
	public static BindingBase CreateBinding(BindingBase? itemDisplayBinding, string? itemDisplayProperty, IValueConverter? converter, string? stringFormat)
	{
		if (itemDisplayBinding != null)
		{
			return itemDisplayBinding;
		}
		return new Binding(string.IsNullOrEmpty(itemDisplayProperty) ? "." : itemDisplayProperty)
		{
			Converter = converter,
			StringFormat = stringFormat
		};
	}

	public static string GetDisplayString(object? item, BindingBase? itemDisplayBinding, string? itemDisplayProperty, IValueConverter? converter, string? stringFormat)
	{
		if (item == null)
		{
			return string.Empty;
		}
		object obj = item;
		object parameter = null;
		string text = stringFormat;
		if (itemDisplayBinding is Binding binding)
		{
			obj = GetPropertyValue(item, binding.Path);
			converter = binding.Converter;
			parameter = binding.ConverterParameter;
			text = binding.StringFormat;
		}
		else if (!string.IsNullOrEmpty(itemDisplayProperty))
		{
			obj = GetPropertyValue(item, itemDisplayProperty);
		}
		if (converter != null)
		{
			obj = converter.Convert(obj, typeof(string), parameter, CultureInfo.CurrentUICulture);
		}
		if (!string.IsNullOrEmpty(text))
		{
			return string.Format(CultureInfo.CurrentUICulture, text, obj);
		}
		return obj?.ToString() ?? string.Empty;
	}

	private static object? GetPropertyValue(object item, string? path)
	{
		if (string.IsNullOrEmpty(path) || path == ".")
		{
			return item;
		}
		return item.GetType().GetProperty(path, BindingFlags.Instance | BindingFlags.Public)?.GetValue(item);
	}
}
