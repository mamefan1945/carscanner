using System.Collections.Generic;

namespace CarScannerMaui.DTC;

internal class VagCodeNode
{
	public Dictionary<string, string> Models { get; set; } = new Dictionary<string, string>(3);

	public string SAE { get; set; }
}
