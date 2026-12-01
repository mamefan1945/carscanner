using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB;

internal class VagUnitDetector
{
	public async Task Detect()
	{
		List<VagUnit> list = new string[22]
		{
			"01", "03", "05", "08", "09", "10", "13", "17", "18", "19",
			"22", "36", "42", "44", "47", "52", "5F", "65", "6C", "6D",
			"75", "A5"
		}.Select((string text) => new VagUnit
		{
			UnitID = text,
			RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit(text),
			ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit(text)
		}).ToList();
		new List<OBDRequest>();
		foreach (VagUnit item in list)
		{
			_ = item;
		}
	}
}
