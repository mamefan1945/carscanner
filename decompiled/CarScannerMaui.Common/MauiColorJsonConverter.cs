using System;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Common;

internal class MauiColorJsonConverter : JsonConverter<Color>
{
	public override Color? ReadJson(JsonReader reader, Type objectType, Color? existingValue, bool hasExistingValue, JsonSerializer serializer)
	{
		string text = (reader.Value as string)?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (text[0] == '#')
		{
			text = text.Substring(1);
		}
		if (text.Length == 3)
		{
			text = $"{text[0]}{text[0]}{text[1]}{text[1]}{text[2]}{text[2]}FF";
		}
		else if (text.Length == 4)
		{
			text = $"{text[0]}{text[0]}{text[1]}{text[1]}{text[2]}{text[2]}{text[3]}{text[3]}";
		}
		else if (text.Length == 6)
		{
			text += "FF";
		}
		else if (text.Length != 8)
		{
			throw new JsonSerializationException("Unsupported color format: #" + text);
		}
		byte b = Convert.ToByte(text.Substring(0, 2), 16);
		byte b2 = Convert.ToByte(text.Substring(2, 2), 16);
		byte b3 = Convert.ToByte(text.Substring(4, 2), 16);
		return new Color(alpha: (float)(int)Convert.ToByte(text.Substring(6, 2), 16) / 255f, red: (float)(int)b / 255f, green: (float)(int)b2 / 255f, blue: (float)(int)b3 / 255f);
	}

	public override void WriteJson(JsonWriter writer, Color? value, JsonSerializer serializer)
	{
		byte value2 = (byte)Math.Round(value.Red * 255f);
		byte value3 = (byte)Math.Round(value.Green * 255f);
		byte value4 = (byte)Math.Round(value.Blue * 255f);
		byte value5 = (byte)Math.Round(value.Alpha * 255f);
		writer.WriteValue($"#{value2:X2}{value3:X2}{value4:X2}{value5:X2}");
	}
}
