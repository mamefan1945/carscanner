using System;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal static class Brakes
{
	public static MQBEasyCodingItem PQ26_2020_HillHoldControlActivation()
	{
		return new MQBEasyCodingItem(CodingGroup.Brakes, "Hill Hold Control activation", "HCC prevents roll-back", "0600", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[47] = 66;
				array[51] = 66;
			}
			else
			{
				array[47] = 2;
				array[51] = 64;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Ассистент движения на подъеме (активация)", "Предотвращает скатывание автомобиля")
			},
			PostWriteCommands = "1102"
		};
	}
}
