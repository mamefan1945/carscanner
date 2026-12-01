using System.Collections;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Common.XAMLConverters;

public class FuelTypeConverter : EnumOptionValueConverter<FuelTypes>
{
	public override IList Source
	{
		get
		{
			return StaticLists.FuelTypesList;
		}
		set
		{
			base.Source = value;
		}
	}
}
