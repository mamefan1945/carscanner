using System.Collections.Generic;
using Newtonsoft.Json;

namespace CarScannerMaui.ProfilesV2;

public sealed class ProfileCatalogBrandV8
{
	[JsonProperty("n")]
	public string Name { get; set; } = "";

	[JsonProperty("m")]
	public List<ProfileCatalogFitmentV8> Models { get; set; } = new List<ProfileCatalogFitmentV8>();
}
