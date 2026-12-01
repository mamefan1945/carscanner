using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Climate
{
	public static MQBEasyCodingItem PQ26_08_RememberLastRecyrculationPositionClimate()
	{
		return new MQBEasyCodingItem(CodingGroup.Climate, "Remember last air recyrculation position (with Climate control)", "", "0600", "746", "7B0", "", "5JA907", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Запоминание последнего состояния рециркуляции (комплектация с климат-контролем)")
			}
		};
	}

	public static MQBEasyCodingItem PQ26_08_RememberLastRecyrculationPositionAC()
	{
		return new MQBEasyCodingItem(CodingGroup.Climate, "Remember last air recyrculation position (without Climate control)", "", "0600", "746", "7B0", "", "5JA820", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => BitHelpers.GetBit_0_7(data[4], 4) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Запоминание последнего состояния рециркуляции (комплектация без климат-контроля)")
			}
		};
	}
}
