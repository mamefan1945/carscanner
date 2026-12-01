using System;
using Microsoft.Maui.Graphics;
using Newtonsoft.Json;

namespace CarScannerMaui.Common;

public abstract class JsonColorConverterBase : JsonConverter
{
	public override bool CanConvert(Type objectType)
	{
		if (objectType == typeof(Color))
		{
			return true;
		}
		return false;
	}
}
