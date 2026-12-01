using System;
using System.Globalization;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace CarScannerMaui.ProfilesV2;

internal static class ProfilePidsV8Codec
{
	private const string Prefix = "v8:";

	private const string MaskKey = "~";

	private static readonly (string Key, JToken Value)[] Restore = new (string, JToken)[7]
	{
		("SNM", new JValue("")),
		("FR", new JValue("")),
		("MUL", new JValue(1.0)),
		("DIV", new JValue(1.0)),
		("MAX", new JValue(100.0)),
		("OFS", new JValue(0.0)),
		("DL", new JValue(1L))
	};

	private static readonly (string Key, JToken Value)[] Omit = new (string, JToken)[17]
	{
		("HDR", new JValue("")),
		("BCM", new JValue("")),
		("ACM", new JValue("")),
		("TRNS", new JArray()),
		("SBI", new JValue(0L)),
		("SIG", new JValue(value: false)),
		("TP", new JValue(0L)),
		("BIT", new JValue(0L)),
		("FHID", new JValue(value: false)),
		("RBS", new JValue(value: false)),
		("ORD", new JValue(-1L)),
		("UN", new JValue(0L)),
		("RL", new JValue(0L)),
		("MIN", new JValue(0L)),
		("VIS", new JValue(value: true)),
		("ABRPRole", new JValue(0L)),
		("SkipCycles", new JValue(0L))
	};

	private static readonly string[] BooleanKeys = new string[4] { "SIG", "FHID", "RBS", "VIS" };

	private static bool IsDefaultValue(string key, JToken actual, JToken expected)
	{
		bool flag;
		switch (key)
		{
		case "MUL":
		case "DIV":
		case "OFS":
		case "DL":
		case "MIN":
		case "MAX":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool flag2 = flag;
		if (flag2)
		{
			JTokenType type = actual.Type;
			bool flag3 = (uint)(type - 6) <= 1u;
			flag2 = flag3;
		}
		bool flag4 = flag2;
		if (flag4)
		{
			JTokenType type = expected.Type;
			bool flag3 = (uint)(type - 6) <= 1u;
			flag4 = flag3;
		}
		if (flag4)
		{
			return actual.Value<double>() == expected.Value<double>();
		}
		return JToken.DeepEquals(actual, expected);
	}

	public static string Compact(string? json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			return json ?? "";
		}
		if (json.StartsWith("v8:", StringComparison.Ordinal))
		{
			throw new InvalidDataException("Source ProfilePIDs must contain normal JSON, not compact v8 data");
		}
		if (!(JToken.Parse(json) is JArray jArray))
		{
			throw new InvalidDataException("ProfilePIDs must be a JSON array");
		}
		bool flag = false;
		JProperty jProperty = default;
		foreach (JToken item3 in jArray)
		{
			if (!(item3 is JObject jObject))
			{
				throw new InvalidDataException("ProfilePIDs contains non-object PID");
			}
			if (jObject.Property("~") != null)
			{
				throw new InvalidDataException("Reserved v8 PID property ~ found in source");
			}
			if (jObject.Property("TRNS")?.Value is JArray jArray2)
			{
				foreach (JToken item4 in jArray2)
				{
					int num;
					if (item4 is JObject jObject2)
					{
						jProperty = jObject2.Property("SN");
						num = ((jProperty != null) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					bool flag2 = (byte)num != 0;
					if (flag2)
					{
						JTokenType type = jProperty.Value.Type;
						bool flag3 = ((type == JTokenType.String || type == JTokenType.Null) ? true : false);
						flag2 = !flag3;
					}
					if (flag2)
					{
						throw new InvalidDataException("Source translation SN must be a string or null");
					}
				}
			}
			JProperty jProperty2 = jObject.Property("ACT");
			if (jProperty2 != null)
			{
				if (jProperty2.Value.Type != JTokenType.Boolean)
				{
					throw new InvalidDataException("ACT must be boolean; normalize source PIDs using Temp");
				}
				if (jProperty2.Value.Value<bool>() && (jObject["TP"] == null || jObject["TP"].Type != JTokenType.Integer || jObject["TP"].Value<int>() != 3))
				{
					throw new InvalidDataException("Legacy ACT=true contradicts TP; run Temp / Normalize PIDs before publishing");
				}
				jProperty2.Remove();
				flag = true;
			}
			ulong num2 = 0uL;
			for (int i = 0; i < Restore.Length; i++)
			{
				JProperty jProperty3 = jObject.Property(Restore[i].Key);
				if (jProperty3 != null && IsDefaultValue(Restore[i].Key, jProperty3.Value, Restore[i].Value))
				{
					num2 |= (ulong)(1L << i);
					jProperty3.Remove();
					flag = true;
				}
			}
			JProperty jProperty4 = jObject.Property("SNM");
			if (jProperty4 != null)
			{
				JProperty jProperty5 = jObject.Property("NM");
				if (jProperty5 != null && jProperty5.Value.Type == JTokenType.String && jProperty4.Value.Type == JTokenType.String)
				{
					string text = jProperty5.Value.Value<string>() ?? "";
					string a = jProperty4.Value.Value<string>() ?? "";
					if (string.Equals(a, text, StringComparison.Ordinal) || string.Equals(a, PidShortNamePrefixV8.TryStrip(text), StringComparison.Ordinal))
					{
						jProperty4.Remove();
						flag = true;
					}
				}
			}
			if (jObject.Property("TRNS")?.Value is JArray jArray3)
			{
				foreach (JToken item5 in jArray3)
				{
					if (!(item5 is JObject jObject3))
					{
						continue;
					}
					JProperty jProperty6 = jObject3.Property("SN");
					if (jProperty6 == null)
					{
						continue;
					}
					JProperty jProperty7 = jObject3.Property("NM");
					if (jProperty7 != null && jProperty6.Value.Type == JTokenType.String && jProperty7.Value.Type == JTokenType.String)
					{
						string text2 = jProperty7.Value.Value<string>() ?? "";
						string text3 = PidShortNamePrefixV8.TryStrip(text2);
						if (text3 != null && (string.Equals(jProperty6.Value.Value<string>(), text2, StringComparison.Ordinal) || string.Equals(jProperty6.Value.Value<string>(), text3, StringComparison.Ordinal)))
						{
							jProperty6.Value = new JValue(1L);
							flag = true;
						}
					}
				}
			}
			(string, JToken)[] omit = Omit;
			for (int j = 0; j < omit.Length; j++)
			{
				(string, JToken) tuple = omit[j];
				string item = tuple.Item1;
				JToken item2 = tuple.Item2;
				JProperty jProperty8 = jObject.Property(item);
				if (jProperty8 != null && IsDefaultValue(item, jProperty8.Value, item2))
				{
					jProperty8.Remove();
					flag = true;
				}
			}
			JProperty jProperty9 = jObject.Property("TVV");
			if (jProperty9 != null && (jProperty9.Value.Type == JTokenType.Null || (jProperty9.Value.Type == JTokenType.String && jProperty9.Value.Value<string>() == "")))
			{
				jProperty9.Remove();
				flag = true;
			}
			JProperty[] array = jObject.Properties().ToArray();
			foreach (JProperty jProperty10 in array)
			{
				if (jProperty10.Value.Type == JTokenType.Boolean)
				{
					if (!BooleanKeys.Contains(jProperty10.Name, StringComparer.Ordinal))
					{
						throw new InvalidDataException("Unknown boolean PID property '" + jProperty10.Name + "'; extend v8 boolean decoder before publishing");
					}
					jProperty10.Value = (jProperty10.Value.Value<bool>() ? new JValue(1L) : new JValue(0L));
					flag = true;
				}
			}
			if (num2 != 0L)
			{
				jObject["~"] = num2.ToString("X", CultureInfo.InvariantCulture);
			}
		}
		if (!flag)
		{
			return json;
		}
		return "v8:" + jArray.ToString(Formatting.None);
	}

	public static string Expand(string? json)
	{
		if (string.IsNullOrEmpty(json) || !json.StartsWith("v8:", StringComparison.Ordinal))
		{
			return json ?? "";
		}
		if (!(JToken.Parse(json.Substring("v8:".Length)) is JArray jArray))
		{
			throw new FormatException("Invalid compact v8 PID array");
		}
		foreach (JToken item in jArray)
		{
			if (!(item is JObject jObject))
			{
				throw new FormatException("Invalid compact v8 PID object");
			}
			ulong result = 0uL;
			JProperty jProperty = jObject.Property("~");
			if (jProperty != null)
			{
				if (jProperty.Value.Type != JTokenType.String || !ulong.TryParse(jProperty.Value.Value<string>(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result) || result == 0L || result >> Restore.Length != 0L)
				{
					throw new FormatException("Invalid v8 PID restoration mask");
				}
				jProperty.Remove();
			}
			for (int i = 0; i < Restore.Length; i++)
			{
				if ((result & (ulong)(1L << i)) != 0L)
				{
					if (jObject.Property(Restore[i].Key) != null)
					{
						throw new FormatException("v8 PID restored-field collision: " + Restore[i].Key);
					}
					jObject[Restore[i].Key] = Restore[i].Value.DeepClone();
				}
			}
			if (jObject.Property("SNM") == null)
			{
				JProperty jProperty2 = jObject.Property("NM");
				if (jProperty2 != null)
				{
					if (jProperty2.Value.Type == JTokenType.String)
					{
						jObject["SNM"] = PidShortNamePrefixV8.StripOrOriginal(jProperty2.Value.Value<string>());
					}
					else
					{
						jObject["SNM"] = jProperty2.Value.DeepClone();
					}
				}
			}
			if (jObject.Property("TRNS")?.Value is JArray jArray2)
			{
				foreach (JToken item2 in jArray2)
				{
					if (!(item2 is JObject jObject2))
					{
						continue;
					}
					JProperty jProperty3 = jObject2.Property("SN");
					if (jProperty3 == null || jProperty3.Value.Type != JTokenType.Integer)
					{
						continue;
					}
					if (jProperty3.Value.Value<int>() == 1)
					{
						JProperty? jProperty4 = jObject2.Property("NM");
						if (jProperty4 != null && jProperty4.Value.Type == JTokenType.String)
						{
							string text = PidShortNamePrefixV8.TryStrip(jObject2["NM"].Value<string>());
							if (text == null)
							{
								throw new FormatException("Invalid v8 translation short-name marker");
							}
							jProperty3.Value = new JValue(text);
							continue;
						}
					}
					throw new FormatException("Invalid compact v8 translation short-name marker");
				}
			}
			string[] booleanKeys = BooleanKeys;
			foreach (string text2 in booleanKeys)
			{
				JProperty jProperty5 = jObject.Property(text2);
				if (jProperty5 != null && jProperty5.Value.Type == JTokenType.Integer)
				{
					int num = jProperty5.Value.Value<int>();
					if ((uint)num > 1u)
					{
						throw new FormatException("Invalid compact boolean value in " + text2);
					}
					jProperty5.Value = new JValue(num == 1);
				}
			}
			if (jObject.Property("ACT") != null)
			{
				throw new FormatException("Unexpected ACT in compact v8 PID");
			}
		}
		return jArray.ToString(Formatting.None);
	}

	public static bool Equivalent(string? left, string? right)
	{
		if (string.Equals(left, right, StringComparison.Ordinal))
		{
			return true;
		}
		if (string.IsNullOrWhiteSpace(left) || string.IsNullOrWhiteSpace(right))
		{
			return false;
		}
		try
		{
			string json = Compact(left);
			return JToken.DeepEquals(t2: Normalize(Compact(right)), t1: Normalize(json));
		}
		catch (Exception ex) when ((ex is JsonException || ex is InvalidDataException || ex is FormatException) ? true : false)
		{
			return false;
		}
		static JToken Normalize(string text)
		{
			return JToken.Parse(text.StartsWith("v8:", StringComparison.Ordinal) ? text.Substring("v8:".Length) : text);
		}
	}
}
