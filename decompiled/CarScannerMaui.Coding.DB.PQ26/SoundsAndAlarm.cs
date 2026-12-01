using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class SoundsAndAlarm
{
	public static ICodingContainer PQ26_SignalWhenIgnitionOff()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A55", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D10", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.SoundsAndAlarms, "Horn working when ignition turned off", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Работа сигнала при выключенном зажигании", "PQ26: Skoda Rapid")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer ActivateAntiTheftAlarm()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D07", "31347", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D07", "31347", (byte[] data, string value, MQBAlternativeCoding coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("09", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit3 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0600", "31347", (byte[] data, string value, MQBAlternativeCoding coding3) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 12, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 12, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("09", mQBAlternativeContainerForUnit3);
		mQBAlternativeCoding2.CodingResultWhenNoSuitableAlternativeFound = CodingRequestResult.Success;
		return new MQBMultipleCoding(CodingGroup.SoundsAndAlarms, "Activate anti-theft alarm system", "", false, mQBAlternativeCoding, mQBAlternativeCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация заводской охранной системы")
			}
		};
	}
}
