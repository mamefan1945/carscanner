namespace CarScannerMaui.ABRP;

internal static class AbrpEnumExtensions
{
	public static string ToAbrpString(this AbrpProvider provider)
	{
		return provider switch
		{
			AbrpProvider.APP_LOCATION => "APP_LOCATION", 
			AbrpProvider.APP_OBD => "APP_OBD", 
			AbrpProvider.APP_AUTOMOTIVE => "APP_AUTOMOTIVE", 
			AbrpProvider.APP_AUTO => "APP_AUTO", 
			_ => "APP_OBD", 
		};
	}

	public static string ToAbrpString(this AbrpChargingStates state)
	{
		return state switch
		{
			AbrpChargingStates.CHARGING_AC => "CHARGING_AC", 
			AbrpChargingStates.CHARGING_DC => "CHARGING_DC", 
			AbrpChargingStates.CHARGING_UNKNOWN => "CHARGING_UNKNOWN", 
			AbrpChargingStates.NOT_CHARGING => "NOT_CHARGING", 
			AbrpChargingStates.PLUGGED_IN => "PLUGGED_IN", 
			_ => "CHARGING_UNKNOWN", 
		};
	}

	public static string ToAbrpString(this AbrpDrivingStates state)
	{
		return state switch
		{
			AbrpDrivingStates.PARK => "PARK", 
			AbrpDrivingStates.REVERSE => "REVERSE", 
			AbrpDrivingStates.NEUTRAL => "NEUTRAL", 
			AbrpDrivingStates.DRIVE => "DRIVE", 
			_ => "PARK", 
		};
	}
}
