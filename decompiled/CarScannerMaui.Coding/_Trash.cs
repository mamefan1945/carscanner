using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding;

internal static class _Trash
{
	public static MQBEasyCodingItem MQB_09_ActivateFogLightsWhenRearGearEngaged()
	{
		return new MQBEasyCodingItem(CodingGroup.Washer, "Activate fog lights when rear gear is engaged", "", "0D1D", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => BitHelpers.GetBit_0_7(data[0], 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Автоматическое включение заднего стеклоочистителя")
			},
			RequiresPro = true
		};
	}
}
