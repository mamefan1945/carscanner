using System.Collections.Generic;
using System.Threading.Tasks;
using CarScannerMaui.ECUModels;

namespace CarScannerMaui.DTCv2;

internal sealed class BaseSupportedUnitsDetector : ISupportedUnitsDetector
{
	public async Task<List<IECU>> DetectSupported(IEnumerable<IECU> allUnits)
	{
		return new List<IECU>(allUnits);
	}
}
