using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal class SoundsAndAlarm
{
	public static MQBEasyCodingItem MQB_6D_TailgateSound()
	{
		return new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, Translate.GetString("codingDB_SoundBeepWhenClosingOpeningTailgateWithElectricActuator_Name"), "By default it's enabled", "0502", "723", "78D", "12345", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}
}
