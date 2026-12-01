using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.DTC;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class DTCStatusCollectionToStringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value is IEnumerable<DTCStatusHelper.DTCStatus>)
		{
			new Label();
			DTCStatusHelper.DTCStatus[] array = (value as IEnumerable<DTCStatusHelper.DTCStatus>).ToArray();
			FormattedString formattedString = new FormattedString();
			formattedString.Spans.Add(new Span
			{
				Text = Translate.GetString("dtc_Status") + " ",
				FontAttributes = FontAttributes.None,
				FontSize = (double)Application.Current.Resources["NormalFontSize"]
			});
			for (int i = 0; i < array.Length; i++)
			{
				if (i < array.Length - 1)
				{
					formattedString.Spans.Add(new Span
					{
						Text = DTCStatusHelper.GetTitle(array[i]) + ", ",
						FontAttributes = FontAttributes.Italic,
						FontSize = (double)Application.Current.Resources["NormalFontSize"]
					});
				}
				else
				{
					formattedString.Spans.Add(new Span
					{
						Text = DTCStatusHelper.GetTitle(array[i]),
						FontAttributes = FontAttributes.Italic,
						FontSize = (double)Application.Current.Resources["NormalFontSize"]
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
