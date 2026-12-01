using System;
using System.Globalization;
using CommunityToolkit.Maui.Converters;

namespace CarScannerMaui.Common.XAMLConverters;

internal class GPSStateNotGrantedToTrueConverter : EnumToBoolConverter
{
	public override bool ConvertFrom(Enum value, Enum? parameter = null, CultureInfo? culture = null)
	{
		return base.ConvertFrom(value, parameter, culture);
	}
}
