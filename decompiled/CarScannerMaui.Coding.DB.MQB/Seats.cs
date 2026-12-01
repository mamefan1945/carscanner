using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Seats
{
	public static ICodingContainer MQB_36_ComfortEntryDriverSide()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Seats, "", "", "0600", "74C", "7B6", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 9, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 9, 6, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[16] = 99;
				}
				else
				{
					array[16] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("773", "7DD", "", mQBAlternativeContainer3, mQBAlternativeContainer4);
		return new MQBMultipleCoding(CodingGroup.Seats, Translate.GetString("codingDB_ComfortEntryDriverSeat_Name"), Translate.GetString("codingDB_RequiresDriverSeatWithMemoryFunction_Name"), false, mQBEasyCodingItem, mQBAlternativeCoding, mQBAlternativeCoding2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_06_ComfortEntryPassengerSide()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Seats, "", "", "0600", "74D", "7B7", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 9, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 9, 6, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 14, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 32, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 32, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 32, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[32] = 99;
				}
				else
				{
					array[32] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 32, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 32, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 32, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 32, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("773", "7DD", "", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.Seats, "Comfort entry driver seat", "Requires driver seat with memory function", "0600", "74C", "7B6", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 4, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Seats, Translate.GetString("codingDB_ComfortEntryPassengerSeat_Name"), Translate.GetString("codingDB_RequiresDriverSeatWithMemoryFunction_Name"), false, mQBEasyCodingItem, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer BasicSettingsDriverSeat()
	{
		return new MQBSimpleOperationWith0102StatusCheck("Basic setting - driver seat", "", "", "36", "31010483040000", "31020483", "", PasswordVisible: false)
		{
			Group = CodingGroup.Climate,
			Translations = 
			{
				new TranslationItem("ru", "Базовая установка - сиденье водителя")
			}
		};
	}

	public static ICodingContainer BasicSettingsPassengerSeat()
	{
		return new MQBSimpleOperationWith0102StatusCheck("Basic setting - passenger seat", "", "", "06", "31010483040000", "31020483", "", PasswordVisible: false)
		{
			Group = CodingGroup.Climate,
			Translations = 
			{
				new TranslationItem("ru", "Базовая установка - сиденье пассажира")
			}
		};
	}
}
