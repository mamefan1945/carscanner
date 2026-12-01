using System;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard.ProxySettings;

public class PointConverter : JsonConverter<Point>
{
	public override Point ReadJson(JsonReader reader, Type objectType, Point existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.StartObject)
		{
			double x = 0.0;
			double y = 0.0;
			while (reader.Read() && reader.TokenType != JsonToken.EndObject)
			{
				if (reader.TokenType == JsonToken.PropertyName)
				{
					string text = (string)reader.Value;
					reader.Read();
					switch (text)
					{
					case "X":
						x = Convert.ToDouble(reader.Value);
						break;
					case "Y":
						y = Convert.ToDouble(reader.Value);
						break;
					}
				}
			}
			return new Point(x, y);
		}
		throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing Point.");
	}

	public override void WriteJson(JsonWriter writer, Point value, JsonSerializer serializer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("X");
		writer.WriteValue(value.X);
		writer.WritePropertyName("Y");
		writer.WriteValue(value.Y);
		writer.WritePropertyName("IsEmpty");
		writer.WriteValue(value.IsEmpty);
		writer.WriteEndObject();
	}
}
