using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Engine
{
	public static MQBEasyCodingItem MQB_01_AcceleratorPedalSensivity()
	{
		return new MQBEasyCodingItem(CodingGroup.EngineAndPowertrain, "Accelerator pedal high sensivity", "Not recommended for cars with cruise control", "0600", "7E0", "7E8", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Изменение отклика на педаль акселератора", "Не рекомендуется для автомобилей с круиз-контролем, возможны глюки")
			}
		};
	}
}
