using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal static class Assistance
{
	public static ICodingContainer PQ26_SpeedLimiter()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0AEA", "17", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		});
		mQBEasyCodingItem.PostWriteCommands = "ATST16";
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "01", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 2, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Assistance, "Speed limiter", "", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация ограничителя скорости")
			}
		};
	}
}
