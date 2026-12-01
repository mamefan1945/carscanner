using System.Collections.Generic;
using Newtonsoft.Json;

namespace CarScannerMaui.ProfilesV2;

public sealed class ProfileCatalogV8
{
	[JsonProperty("v")]
	public int SchemaVersion { get; set; }

	[JsonProperty("sc")]
	public int ShardCount { get; set; }

	[JsonProperty("b")]
	public List<ProfileCatalogBrandV8> Brands { get; set; } = new List<ProfileCatalogBrandV8>();
}
