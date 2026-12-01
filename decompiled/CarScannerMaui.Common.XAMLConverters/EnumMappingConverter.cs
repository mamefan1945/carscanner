using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class EnumMappingConverter : IValueConverter
{
	public IList<EnumMapping> Mappings { get; } = new List<EnumMapping>();

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value == null)
		{
			return string.Empty;
		}
		EnumMapping enumMapping = Mappings.FirstOrDefault((EnumMapping enumMapping2) => object.Equals(enumMapping2.From, value));
		if (enumMapping != null)
		{
			return enumMapping.To.ToString();
		}
		return value.ToString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotSupportedException("Обратное преобразование не поддерживается");
	}
}
