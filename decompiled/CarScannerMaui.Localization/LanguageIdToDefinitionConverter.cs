using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Localization;

public sealed class LanguageIdToDefinitionConverter : IValueConverter
{
	public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		return LanguageCatalog.GetById((value is int num) ? num : 0);
	}

	public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (!(value is LanguageDefinition languageDefinition))
		{
			return Binding.DoNothing;
		}
		return languageDefinition.Id;
	}
}
