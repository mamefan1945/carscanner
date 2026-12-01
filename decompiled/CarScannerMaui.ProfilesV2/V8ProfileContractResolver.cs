using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace CarScannerMaui.ProfilesV2;

internal sealed class V8ProfileContractResolver : DefaultContractResolver
{
	private static readonly IReadOnlyDictionary<string, string> Keys = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["BrandForDTC"] = "bd",
		["UpdateAliases"] = "a",
		["TesterPresentCommand"] = "tc",
		["SendTesterPresent"] = "tp",
		["InitSequence"] = "i",
		["CheckConnectionCommand"] = "cc",
		["UseOBD2"] = "o",
		["DefaultHeader"] = "h",
		["ProfilePIDs"] = "p",
		["DTCReadingModeV2"] = "drm",
		["DTCReadingSequence"] = "drs",
		["DTCClearingModeV2"] = "dcm",
		["DTCClearingSequence"] = "dcs",
		["UseCustomInit"] = "ci",
		["DefaultProtocolSelected"] = "dp",
		["ShouldCheckProfilePIDs"] = "cp",
		["ForceOnlyOneProtocol"] = "op",
		["DaihatsuMode"] = "dh",
		["Mode01Prefix"] = "mp",
		["ResponseMarkerLength"] = "rm",
		["RequestECUInfo"] = "ri",
		["PIDsIndexStart"] = "pi",
		["Tweaks"] = "t"
	};

	protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
	{
		IList<JsonProperty> list = base.CreateProperties(type, memberSerialization);
		if (type != typeof(OBDReaderProfileV2))
		{
			return list;
		}
		foreach (JsonProperty item in list)
		{
			if (item.UnderlyingName != null && Keys.TryGetValue(item.UnderlyingName, out string value))
			{
				item.PropertyName = value;
			}
		}
		return list;
	}
}
