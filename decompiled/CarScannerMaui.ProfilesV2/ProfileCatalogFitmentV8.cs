using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

namespace CarScannerMaui.ProfilesV2;

public sealed class ProfileCatalogFitmentV8
{
	[JsonProperty("n")]
	public string Name { get; set; } = "";

	[JsonProperty("d")]
	public string Description { get; set; } = "";

	[JsonProperty("a")]
	public List<string> Aliases { get; set; } = new List<string>();

	[JsonProperty("s")]
	public int Shard { get; set; }

	[JsonProperty("e")]
	public bool IsExperimental { get; set; }

	[JsonIgnore]
	public string Brand { get; set; } = "";

	public bool HasAlias(string? alias)
	{
		if (!string.IsNullOrEmpty(alias) && Aliases != null)
		{
			return Aliases.Contains(alias, StringComparer.OrdinalIgnoreCase);
		}
		return false;
	}
}
