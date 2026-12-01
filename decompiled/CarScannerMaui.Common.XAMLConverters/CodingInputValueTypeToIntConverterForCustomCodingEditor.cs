using System;
using System.Globalization;
using CarScannerMaui.Coding;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class CodingInputValueTypeToIntConverterForCustomCodingEditor : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (AdaptationValueTypes)value switch
		{
			AdaptationValueTypes.OptionType => (object)0, 
			AdaptationValueTypes.InputValueType => 1, 
			AdaptationValueTypes.InputFloatIEEE754 => 2, 
			AdaptationValueTypes.InputHexDataType => 3, 
			AdaptationValueTypes.InputTextType => 4, 
			_ => 0, 
		};
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		try
		{
			return (int)value switch
			{
				0 => (object)AdaptationValueTypes.OptionType, 
				1 => AdaptationValueTypes.InputValueType, 
				2 => AdaptationValueTypes.InputFloatIEEE754, 
				3 => AdaptationValueTypes.InputHexDataType, 
				4 => AdaptationValueTypes.InputTextType, 
				_ => AdaptationValueTypes.OptionType, 
			};
		}
		catch
		{
			return AdaptationValueTypes.OptionType;
		}
	}
}
