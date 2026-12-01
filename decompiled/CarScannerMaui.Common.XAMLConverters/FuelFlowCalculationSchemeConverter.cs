using System.Collections;
using CarScannerMaui.Settings;

namespace CarScannerMaui.Common.XAMLConverters;

public class FuelFlowCalculationSchemeConverter : EnumOptionValueConverter<FuelFlowCalculationSchemes>
{
	public override IList Source
	{
		get
		{
			return StaticLists.FuelFlowCalculationSchemesList;
		}
		set
		{
			base.Source = value;
		}
	}
}
