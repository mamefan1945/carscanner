using System.Collections.Generic;
using Newtonsoft.Json;

namespace CarScannerMaui.OBD2.PIDS;

internal interface IPIDWithRequiredPids
{
	[JsonIgnore]
	IReadOnlyList<IPID> RequiredPIDs { get; }
}
