using System;

namespace CarScannerMaui.Coding.DB.MLB;

internal static class TouaregNF
{
	public static ICodingContainer TouaregNF_BrakeDiskDrying()
	{
		return new MQBEasyCodingItem(CodingGroup.Brakes, Translate.GetString("codingDB_BrakeDiskDrying_Name"), Translate.GetString("codingDB_BrakeDiskDrying_Description"), "0603", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 1;
			}
			else
			{
				array[0] = 0;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}
}
