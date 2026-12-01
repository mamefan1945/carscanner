using System.Collections.Generic;
using CarScannerMaui.DTC;
using CarScannerMaui.ECUModels;

namespace CarScannerMaui.DTCv2;

public sealed class DTCv3ResultGroup : List<DTCItemV2>
{
	public IECU SourceECU { get; }

	public string Name => SourceECU.Name;

	public DTCv3ResultGroup(IECU sourceECU, IEnumerable<DTCItemV2> items)
		: base(items)
	{
		SourceECU = sourceECU;
	}
}
