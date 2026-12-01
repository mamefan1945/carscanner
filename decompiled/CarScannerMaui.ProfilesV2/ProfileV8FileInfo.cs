using System.Text.Json.Serialization;

namespace CarScannerMaui.ProfilesV2;

internal sealed class ProfileV8FileInfo
{
	[JsonPropertyName("name")]
	public string Name { get; set; } = "";

	[JsonPropertyName("size")]
	public long Size { get; set; }

	[JsonPropertyName("sha256")]
	public string Sha256 { get; set; } = "";
}
