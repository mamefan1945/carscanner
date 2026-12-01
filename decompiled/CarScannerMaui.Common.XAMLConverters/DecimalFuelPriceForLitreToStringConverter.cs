using System;
using System.Globalization;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class DecimalFuelPriceForLitreToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		decimal num = (decimal)value;
		if (SharedSettings.Current.UseLitersForVolume)
		{
			return num.ToString("0.####");
		}
		decimal num2 = (SharedSettings.Current.UseUSGallon ? 0.264172m : 0.2199692m);
		return (num / num2).ToString("0.####");
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = (string)value;
		text = text.Replace(".", CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator).Replace(",", CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator);
		if (string.IsNullOrEmpty(text) || text.EndsWith(CultureInfo.CurrentUICulture.NumberFormat.NumberDecimalSeparator))
		{
			return Binding.DoNothing;
		}
		if (decimal.TryParse(text, out var result))
		{
			decimal num = result;
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return num;
			}
			decimal num2 = (SharedSettings.Current.UseUSGallon ? 0.264172m : 0.2199692m);
			return num * num2;
		}
		return Binding.DoNothing;
	}
}
