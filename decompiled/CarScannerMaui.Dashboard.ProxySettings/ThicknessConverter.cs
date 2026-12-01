using System;
using Microsoft.Maui;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard.ProxySettings;

public class ThicknessConverter : JsonConverter<Thickness>
{
	public override Thickness ReadJson(JsonReader reader, Type objectType, Thickness existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.StartObject)
		{
			double left = 0.0;
			double top = 0.0;
			double right = 0.0;
			double bottom = 0.0;
			while (reader.Read() && reader.TokenType != JsonToken.EndObject)
			{
				if (reader.TokenType == JsonToken.PropertyName)
				{
					string text = (string)reader.Value;
					reader.Read();
					switch (text)
					{
					case "Left":
						left = Convert.ToDouble(reader.Value);
						break;
					case "Top":
						top = Convert.ToDouble(reader.Value);
						break;
					case "Right":
						right = Convert.ToDouble(reader.Value);
						break;
					case "Bottom":
						bottom = Convert.ToDouble(reader.Value);
						break;
					}
				}
			}
			return new Thickness(left, top, right, bottom);
		}
		throw new JsonSerializationException($"Unexpected token {reader.TokenType} when parsing Thickness.");
	}

	public override void WriteJson(JsonWriter writer, Thickness value, JsonSerializer serializer)
	{
		writer.WriteStartObject();
		writer.WritePropertyName("Left");
		writer.WriteValue(value.Left);
		writer.WritePropertyName("Top");
		writer.WriteValue(value.Top);
		writer.WritePropertyName("Right");
		writer.WriteValue(value.Right);
		writer.WritePropertyName("Bottom");
		writer.WriteValue(value.Bottom);
		writer.WritePropertyName("HorizontalThickness");
		writer.WriteValue(value.HorizontalThickness);
		writer.WritePropertyName("VerticalThickness");
		writer.WriteValue(value.VerticalThickness);
		writer.WritePropertyName("IsEmpty");
		writer.WriteValue(value.IsEmpty);
		writer.WriteEndObject();
	}
}
