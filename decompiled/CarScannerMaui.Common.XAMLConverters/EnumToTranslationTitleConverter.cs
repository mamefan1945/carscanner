using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class EnumToTranslationTitleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is Enum)
		{
			Type type = value.GetType();
			string name = type.Name;
			string text = Enum.GetName(type, value).ToString();
			string text2 = Translate.GetString(name + "." + text);
			if (string.IsNullOrEmpty(text2))
			{
				return text;
			}
			return text2;
		}
		return value.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
