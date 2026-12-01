using System;
using System.Globalization;
using System.Linq;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

internal class SelectedProfileToBoolConverter : IValueConverter
{
	public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		if (value is ProfileCatalogFitmentV8 profileCatalogFitmentV)
		{
			if (profileCatalogFitmentV.HasAlias(SharedSettings.Current.ProfileUpdateAlias) && string.Equals(profileCatalogFitmentV.Brand, SharedSettings.Current.SelectedBrand, StringComparison.OrdinalIgnoreCase) && string.Equals(profileCatalogFitmentV.Name, SharedSettings.Current.SelectedProfileV2Name, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
		if (value is OBDReaderProfileV2 oBDReaderProfileV)
		{
			return oBDReaderProfileV.UpdateAliases != null && oBDReaderProfileV.UpdateAliases.Any((string text) => text == SharedSettings.Current.ProfileUpdateAlias);
		}
		return false;
	}

	public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
