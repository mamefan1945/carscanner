using System.IO;
using Newtonsoft.Json;

namespace CarScannerMaui.Common;

public static class Json
{
	public static string SerializeObject(object obj)
	{
		return JsonConvert.SerializeObject(obj);
	}

	public static T DeserializeObject<T>(string value)
	{
		return JsonConvert.DeserializeObject<T>(value);
	}

	public static void SerializeToStream(Stream stream, object obj)
	{
		JsonSerializer jsonSerializer = new JsonSerializer();
		using StreamWriter textWriter = new StreamWriter(stream);
		using JsonTextWriter jsonWriter = new JsonTextWriter(textWriter);
		jsonSerializer.Serialize(jsonWriter, obj);
	}

	public static T DeserializeFromStream<T>(Stream stream)
	{
		JsonSerializer jsonSerializer = new JsonSerializer();
		using StreamReader reader = new StreamReader(stream);
		using JsonTextReader reader2 = new JsonTextReader(reader);
		return jsonSerializer.Deserialize<T>(reader2);
	}
}
