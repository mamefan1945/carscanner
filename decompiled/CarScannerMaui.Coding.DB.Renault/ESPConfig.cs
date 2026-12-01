using System.Collections.Generic;

namespace CarScannerMaui.Coding.DB.Renault;

internal class ESPConfig
{
	public string Ident;

	public Dictionary<string, string> Data = new Dictionary<string, string>();

	public ESPConfig(string ident, params (string, string)[] values)
	{
		Ident = ident;
		for (int i = 0; i < values.Length; i++)
		{
			(string, string) tuple = values[i];
			Data[tuple.Item1] = tuple.Item2;
		}
	}
}
