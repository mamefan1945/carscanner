using System;

namespace CarScannerMaui.ABRP;

public static class AbrpTest
{
	public static AbrpTelemetryBuffer CreateBuffer()
	{
		return new AbrpTelemetryBuffer();
	}

	public static void AddTestPoints(AbrpTelemetryBuffer buffer)
	{
		if (buffer == null)
		{
			throw new ArgumentNullException("buffer");
		}
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		buffer.Add(AbrpTelemetryPoint.FromDouble(num, ABRPRoles.soc, 0.732));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 100, ABRPRoles.speed, 13.89));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 200, ABRPRoles.voltage, 360.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 200, ABRPRoles.current, 42.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 200, ABRPRoles.power, 15120.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 300, ABRPRoles.batteryTemperature, 25.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 400, ABRPRoles.externalTemperature, 18.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 500, ABRPRoles.odometer, 123456000.0));
		buffer.Add(AbrpTelemetryPoint.FromInt(num + 600, ABRPRoles.chargingState, 3));
		buffer.Add(AbrpTelemetryPoint.FromInt(num + 700, ABRPRoles.drivingState, 3));
		buffer.Add(AbrpTelemetryPoint.FromLocation(num + 800, 55.7047, 13.191));
		num += 1000;
		buffer.Add(AbrpTelemetryPoint.FromDouble(num, ABRPRoles.soc, 0.65));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 100, ABRPRoles.speed, 18.44));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 200, ABRPRoles.voltage, 350.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 200, ABRPRoles.current, 55.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 200, ABRPRoles.power, 16240.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 300, ABRPRoles.batteryTemperature, 28.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 400, ABRPRoles.externalTemperature, 15.0));
		buffer.Add(AbrpTelemetryPoint.FromDouble(num + 500, ABRPRoles.odometer, 123499000.0));
		buffer.Add(AbrpTelemetryPoint.FromInt(num + 600, ABRPRoles.chargingState, 3));
		buffer.Add(AbrpTelemetryPoint.FromInt(num + 700, ABRPRoles.drivingState, 3));
		buffer.Add(AbrpTelemetryPoint.FromLocation(num + 800, 55.7049, 13.1911));
	}
}
