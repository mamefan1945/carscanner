using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.DTC;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class DTCDescriptionCollectionToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IEnumerable<BrandAndDescription>)
		{
			BrandAndDescription[] array = (value as IEnumerable<BrandAndDescription>).ToArray();
			FormattedString formattedString = new FormattedString();
			for (int i = 0; i < array.Length; i++)
			{
				formattedString.Spans.Add(new Span
				{
					Text = array[i].Description,
					FontSize = (double)Application.Current.Resources["SubheaderFontSize"]
				});
				if (i < array.Length - 1)
				{
					formattedString.Spans.Add(new Span
					{
						Text = "\n"
					});
				}
			}
			return formattedString;
		}
		return new FormattedString();
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
