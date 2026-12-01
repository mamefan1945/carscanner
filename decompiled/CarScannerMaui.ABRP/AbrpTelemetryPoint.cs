namespace CarScannerMaui.ABRP;

public readonly struct AbrpTelemetryPoint
{
	public readonly long TimestampMs;

	public readonly ABRPRoles PointType;

	public readonly AbrpTelemetryValueKind ValueKind;

	public readonly double DoubleValue;

	public readonly int IntValue;

	public readonly double Latitude;

	public readonly double Longitude;

	private AbrpTelemetryPoint(long timestampMs, ABRPRoles pointType, AbrpTelemetryValueKind valueKind, double doubleValue, int intValue, double latitude, double longitude)
	{
		TimestampMs = timestampMs;
		PointType = pointType;
		ValueKind = valueKind;
		DoubleValue = doubleValue;
		IntValue = intValue;
		Latitude = latitude;
		Longitude = longitude;
	}

	public static AbrpTelemetryPoint FromDouble(long timestampMs, ABRPRoles pointType, double value)
	{
		return new AbrpTelemetryPoint(timestampMs, pointType, AbrpTelemetryValueKind.Double, value, 0, 0.0, 0.0);
	}

	public static AbrpTelemetryPoint FromInt(long timestampMs, ABRPRoles pointType, int value)
	{
		return new AbrpTelemetryPoint(timestampMs, pointType, AbrpTelemetryValueKind.Int, 0.0, value, 0.0, 0.0);
	}

	public static AbrpTelemetryPoint FromLocation(long timestampMs, double latitude, double longitude)
	{
		return new AbrpTelemetryPoint(timestampMs, ABRPRoles.location, AbrpTelemetryValueKind.Location, 0.0, 0, latitude, longitude);
	}
}
