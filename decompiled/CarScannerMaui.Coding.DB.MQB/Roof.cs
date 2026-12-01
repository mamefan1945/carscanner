using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class Roof
{
	public static ICodingContainer AutomaticallyOpenAndCloseSunroofHoldingKeyFobKeys()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A76", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Roof, Translate.GetString("codingDB_OpenAndCloseSunroofByHoldingKeyfobKeys_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer EnableRoofInteriorLights()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "50C5", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "50C5", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			throw new WrongDeviceException("not supported", ExceptionConsequences.Halt);
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("09", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0584", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[6] = 5;
			}
			else
			{
				array[6] = 4;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0584", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[6] = 5;
			}
			else
			{
				array[6] = 4;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0585", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[30] = 11;
				array[32] = 18;
				array[33] = 12;
				array[35] = 23;
				BitHelpers.SwitchBitInByte(array, 31, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 34, 7, bitValue: true);
			}
			else
			{
				array[30] = 0;
				array[32] = 0;
				array[33] = 0;
				array[35] = 0;
				BitHelpers.SwitchBitInByte(array, 31, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 34, 7, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("09DB", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[202] = 8;
			}
			else
			{
				array[202] = 0;
			}
			return array;
		});
		MQBMultipleCoding mQBMultipleCoding = new MQBMultipleCoding(CodingGroup.Roof, "Roof interior lighting installed", "", false, mQBAlternativeCoding, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4);
		TranslationItem item = new TranslationItem("ru", "Подсветка панорамной крыши установлена");
		mQBMultipleCoding.Translations.Add(item);
		mQBMultipleCoding.RequiresPro = false;
		return mQBMultipleCoding;
	}
}
