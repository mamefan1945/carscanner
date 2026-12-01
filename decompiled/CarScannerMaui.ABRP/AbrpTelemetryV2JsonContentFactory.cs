using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace CarScannerMaui.ABRP;

internal static class AbrpTelemetryV2JsonContentFactory
{
	public static HttpContent CreateBatchContent(List<AbrpTelemetryPoint> points)
	{
		return new StringContent(BuildBatchJson(points), Encoding.UTF8, "application/json");
	}

	private static string BuildBatchJson(List<AbrpTelemetryPoint> points)
	{
		using MemoryStream memoryStream = new MemoryStream(EstimateInitialCapacity(points.Count));
		using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream, new JsonWriterOptions
		{
			SkipValidation = false
		}))
		{
			utf8JsonWriter.WriteStartArray();
			for (int i = 0; i < points.Count; i++)
			{
				WriteInputPointObject(utf8JsonWriter, points[i]);
			}
			utf8JsonWriter.WriteEndArray();
		}
		return Encoding.UTF8.GetString(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
	}

	private static int EstimateInitialCapacity(int pointCount)
	{
		if (pointCount <= 0)
		{
			return 256;
		}
		int num = pointCount * 96;
		if (num < 512)
		{
			return 512;
		}
		if (num > 524288)
		{
			return 524288;
		}
		return num;
	}

	private static void WriteInputPointObject(Utf8JsonWriter writer, AbrpTelemetryPoint point)
	{
		writer.WriteStartObject();
		switch (point.ValueKind)
		{
		case AbrpTelemetryValueKind.Double:
			WriteDoubleField(writer, point.PointType, point.DoubleValue, point.TimestampMs);
			writer.WriteString("provider", "APP_OBD");
			break;
		case AbrpTelemetryValueKind.Int:
			WriteIntField(writer, point.PointType, point.IntValue, point.TimestampMs);
			writer.WriteString("provider", "APP_OBD");
			break;
		case AbrpTelemetryValueKind.Location:
			WriteLocationField(writer, point.Latitude, point.Longitude, point.TimestampMs);
			writer.WriteString("provider", "APP_LOCATION");
			break;
		}
		writer.WriteEndObject();
	}

	private static void WriteDoubleField(Utf8JsonWriter writer, ABRPRoles field, double value, long timestampMs)
	{
		switch (field)
		{
		case ABRPRoles.batteryCapacity:
			WriteWrappedNumber(writer, "batteryCapacity", "wh", value, timestampMs);
			break;
		case ABRPRoles.batteryTemperature:
			WriteWrappedNumber(writer, "batteryTemperature", "c", value, timestampMs);
			break;
		case ABRPRoles.cabinSetPoint:
			WriteWrappedNumber(writer, "cabinSetPoint", "c", value, timestampMs);
			break;
		case ABRPRoles.cabinTemperature:
			WriteWrappedNumber(writer, "cabinTemperature", "c", value, timestampMs);
			break;
		case ABRPRoles.elevation:
			WriteWrappedNumber(writer, "elevation", "m", value, timestampMs);
			break;
		case ABRPRoles.estimatedBatteryRange:
			WriteWrappedNumber(writer, "estimatedBatteryRange", "m", value, timestampMs);
			break;
		case ABRPRoles.externalTemperature:
			WriteWrappedNumber(writer, "externalTemperature", "c", value, timestampMs);
			break;
		case ABRPRoles.hvacPower:
			WriteWrappedNumber(writer, "hvacPower", "w", value, timestampMs);
			break;
		case ABRPRoles.chargingEnergyAdded:
			WriteWrappedNumber(writer, "chargingEnergyAdded", "wh", value, timestampMs);
			break;
		case ABRPRoles.odometer:
			WriteWrappedNumber(writer, "odometer", "m", value, timestampMs);
			break;
		case ABRPRoles.power:
			WriteWrappedNumber(writer, "power", "w", value, timestampMs);
			break;
		case ABRPRoles.soc:
			WriteWrappedNumber(writer, "soc", "frac", value, timestampMs);
			break;
		case ABRPRoles.soe:
			WriteWrappedNumber(writer, "soe", "wh", value, timestampMs);
			break;
		case ABRPRoles.soh:
			WriteWrappedNumber(writer, "soh", "frac", value, timestampMs);
			break;
		case ABRPRoles.speed:
			WriteWrappedNumber(writer, "speed", "ms", value, timestampMs);
			break;
		case ABRPRoles.voltage:
			WriteWrappedNumber(writer, "voltage", "v", value, timestampMs);
			break;
		case ABRPRoles.heading:
			WriteWrappedNumber(writer, "heading", "degrees", value, timestampMs);
			break;
		case ABRPRoles.current:
			WriteWrappedNumber(writer, "current", "a", value, timestampMs);
			break;
		case ABRPRoles.chargingState:
		case ABRPRoles.drivingState:
		case ABRPRoles.location:
			break;
		}
	}

	private static void WriteIntField(Utf8JsonWriter writer, ABRPRoles field, int value, long timestampMs)
	{
		switch (field)
		{
		case ABRPRoles.chargingState:
			writer.WriteStartObject("chargingState");
			writer.WriteString("time", ToAbrpTimeString(timestampMs));
			writer.WriteString("state", ((AbrpChargingStates)value).ToAbrpString());
			writer.WriteEndObject();
			break;
		case ABRPRoles.drivingState:
			writer.WriteStartObject("drivingState");
			writer.WriteString("time", ToAbrpTimeString(timestampMs));
			writer.WriteString("state", ((AbrpDrivingStates)value).ToAbrpString());
			writer.WriteEndObject();
			break;
		}
	}

	private static void WriteLocationField(Utf8JsonWriter writer, double latitude, double longitude, long timestampMs)
	{
		if (!double.IsNaN(latitude) && !double.IsInfinity(latitude) && !double.IsNaN(longitude) && !double.IsInfinity(longitude) && !(latitude < -90.0) && !(latitude > 90.0) && !(longitude < -180.0) && !(longitude > 180.0))
		{
			writer.WriteStartObject("location");
			writer.WriteString("time", ToAbrpTimeString(timestampMs));
			writer.WriteNumber("lat", latitude);
			writer.WriteNumber("long", longitude);
			writer.WriteEndObject();
		}
	}

	private static void WriteWrappedNumber(Utf8JsonWriter writer, string objectName, string valueName, double value, long timestampMs)
	{
		if (!double.IsNaN(value) && !double.IsInfinity(value))
		{
			writer.WriteStartObject(objectName);
			writer.WriteString("time", ToAbrpTimeString(timestampMs));
			writer.WriteNumber(valueName, value);
			writer.WriteEndObject();
		}
	}

	private static string ToAbrpTimeString(long timestampMs)
	{
		return DateTimeOffset.FromUnixTimeMilliseconds(timestampMs).UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
	}
}
