using System.Collections.Generic;
using System.Linq;

namespace CarScannerMaui.DTC.VagDTC;

internal class VagProject
{
	public string Name { get; set; } = "";

	public int StartYear { get; set; }

	public int EndYear { get; set; }

	public List<string> ModelCodes { get; set; } = new List<string>();

	public VagProject(string name, int startYear, int endYear, params string[] modelCodes)
	{
		Name = name;
		StartYear = startYear;
		EndYear = endYear;
		if (modelCodes != null)
		{
			ModelCodes.AddRange(modelCodes);
		}
	}

	public bool FitsModelCode(string modelCode)
	{
		if (ModelCodes.Any((string text) => text == modelCode))
		{
			return true;
		}
		return false;
	}

	public bool FitsModelYear(int year)
	{
		if (year >= StartYear && year <= EndYear)
		{
			return true;
		}
		return false;
	}
}
