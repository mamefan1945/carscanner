using System.Collections.Generic;

namespace CarScannerMaui.DTC;

internal class VagCode
{
	public int Code { get; set; }

	public List<VagCodeNode> Nodes { get; private set; } = new List<VagCodeNode>(1);
}
