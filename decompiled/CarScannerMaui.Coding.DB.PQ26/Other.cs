using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Other
{
	public static ICodingContainer PQ26_AutomaticLockUnlockDoorsForLowTrims()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Other, "Automaticaly lock/unlock doors (for trims without color multimedia system)", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Автоматическая блокировка/разблокировка дверей для комплектаций Entry/Activ без Swing/Bolero", "PQ26: Skoda Rapid")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer PQ26_AutomaticLockkDoorsAt15kmhUnlockKeyRemoved()
	{
		MQBAdaptationOption opt_off = new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title, "OFF");
		MQBAdaptationOption opt_all_doors = new MQBAdaptationOption("All doors", "AD", new TranslationItem("ru", "Все двери"));
		MQBAdaptationOption opt_driver_door = new MQBAdaptationOption("Driver door", "DD", new TranslationItem("ru", "Дверь водителя"));
		MQBAdaptationOption opt_one_side = new MQBAdaptationOption("All doors on one side", "OS", new TranslationItem("ru", "Все двери на одной стороне"));
		MQBAdaptationOption opt_kessy = new MQBAdaptationOption("Selective opening KESSY", "OS", new TranslationItem("ru", "Выборочное открытие KESSY"));
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6A", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_all_doors.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_driver_door.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_one_side.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			else if (value == opt_kessy.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[0], 0) && !BitHelpers.GetBit_0_7(data[0], 1))
			{
				return opt_off.Title;
			}
			if (BitHelpers.GetBit_0_7(data[0], 0) && BitHelpers.GetBit_0_7(data[0], 1) && !BitHelpers.GetBit_0_7(data[1], 0) && !BitHelpers.GetBit_0_7(data[1], 1))
			{
				return opt_all_doors.Value;
			}
			if (BitHelpers.GetBit_0_7(data[0], 0) && BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[1], 0) && !BitHelpers.GetBit_0_7(data[1], 1))
			{
				return opt_driver_door.Value;
			}
			if (BitHelpers.GetBit_0_7(data[0], 0) && BitHelpers.GetBit_0_7(data[0], 1) && !BitHelpers.GetBit_0_7(data[1], 0) && BitHelpers.GetBit_0_7(data[1], 1))
			{
				return opt_one_side.Value;
			}
			return (BitHelpers.GetBit_0_7(data[0], 0) && BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[1], 0) && BitHelpers.GetBit_0_7(data[1], 1)) ? opt_kessy.Value : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D08", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			else if (value == opt_all_doors.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			else if (value == opt_driver_door.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			else if (value == opt_one_side.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else if (value == opt_kessy.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[0], 2) && !BitHelpers.GetBit_0_7(data[0], 3))
			{
				return opt_off.Title;
			}
			if (BitHelpers.GetBit_0_7(data[0], 2) && BitHelpers.GetBit_0_7(data[0], 3) && !BitHelpers.GetBit_0_7(data[0], 5) && !BitHelpers.GetBit_0_7(data[0], 6))
			{
				return opt_all_doors.Value;
			}
			if (BitHelpers.GetBit_0_7(data[0], 2) && BitHelpers.GetBit_0_7(data[0], 3) && BitHelpers.GetBit_0_7(data[0], 5) && !BitHelpers.GetBit_0_7(data[0], 6))
			{
				return opt_driver_door.Value;
			}
			if (BitHelpers.GetBit_0_7(data[0], 2) && BitHelpers.GetBit_0_7(data[0], 3) && !BitHelpers.GetBit_0_7(data[0], 5) && BitHelpers.GetBit_0_7(data[0], 6))
			{
				return opt_one_side.Value;
			}
			return (BitHelpers.GetBit_0_7(data[0], 2) && BitHelpers.GetBit_0_7(data[0], 3) && BitHelpers.GetBit_0_7(data[0], 5) && BitHelpers.GetBit_0_7(data[0], 6)) ? opt_kessy.Value : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		return new MQBAlternativeCoding(CodingGroup.Other, "Automatic close doors at 15 km/h and open them when key removing", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Автоматическое закрытие дверей при наборе скорости 15 км/ч и открытие их по извлечению ключа", "PQ26: Skoda Rapid")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer EnableKeyFobWhileEngineRunning()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.EnableKeyFobWhileEngineRunning();
	}

	public static ICodingContainer PQ26_ElectricWindowsWithoutIgnition()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A69", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Other, "Electric windows working when ignition turned off", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Работа стеклоподъемников при выключенном зажигании", "PQ26: Skoda Rapid")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer PQ26_CloseDriverWindowAfterClosingCarMY19()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A69", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) => data, (byte[] data, MQBAlternativeCoding codingItem) => MQBAdaptationTemplate.UNSUPPORTED_TITLE);
		return new MQBAlternativeCoding(CodingGroup.Other, "Automatically close driver window after locking car (only for MY2019+)", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Автозакрытие стекла двери водителя при закрывании авто (2019+ м.г.)", "PQ26: Skoda Rapid")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.MQB_DriverElectricWindowTimeAfterIgnitionTurnedOff();
	}
}
