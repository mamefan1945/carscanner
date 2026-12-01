using System;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Common;

public class JsonColorConverter : JsonColorConverterBase
{
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		uint result = 0u;
		if (uint.TryParse(reader.Value as string, out result))
		{
			return Color.FromUint(result);
		}
		return null;
	}

	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (value is Color)
		{
			string value2 = ToUint((Color)value);
			writer.WriteValue(value2);
		}
	}

	public static string ToHex(Color color)
	{
		int value = (int)(color.Red * 255f);
		int value2 = (int)(color.Green * 255f);
		int value3 = (int)(color.Blue * 255f);
		int value4 = (int)(color.Alpha * 255f);
		return $"#{value4:X2}{value:X2}{value2:X2}{value3:X2}";
	}

	public static string ToUint(Color color)
	{
		return (((uint)(color.Alpha * 255f) << 24) | ((uint)(color.Red * 255f) << 16) | ((uint)(color.Green * 255f) << 8) | (uint)(color.Blue * 255f)).ToString();
	}
}
