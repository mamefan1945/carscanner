using System.Collections.Generic;
using System.Threading.Tasks;
using CarScannerMaui.ECUModels;

namespace CarScannerMaui.DTCv2;

internal interface ISupportedUnitsDetector
{
	Task<List<IECU>> DetectSupported(IEnumerable<IECU> allUnits);
}
