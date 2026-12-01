using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Doors
{
	public static ICodingContainer PQ26_ElectricWindowsComfort()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A69", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("5F", mQBAlternativeContainer, mQBAlternativeContainer2);
		return new MQBMultipleCoding(CodingGroup.Doors, "Electric window on driver door comfort control using key fob", "", false, mQBAlternativeCoding, mQBAlternativeCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Комфортное управление стеклоподъемником двери водителя со штатного ключа", "PQ26: Skoda Rapid")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_AutolockRear()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutolockRear();
	}

	public static ICodingContainer Lock_AutoUnlock()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutoUnlock();
	}

	public static ICodingContainer Lock_AutolockAtSpeed()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutolockAtSpeed();
	}

	public static ICodingContainer Lock_AutoUnlockWhenSelectorInParking_NAR()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.Lock_AutoUnlockWhenSelectorInParking_NAR();
	}

	public static ICodingContainer Lock_LockMenu()
	{
		return CarScannerMaui.Coding.DB.MQB.Doors.Lock_LockMenu();
	}

	public static ICodingContainer Lock_UnlockDoorsVariantsNewBCM()
	{
		MQBAdaptationOption opt_all = new MQBAdaptationOption("All doors", "01", new TranslationItem("ru", "Все двери"));
		MQBAdaptationOption opt_driver = new MQBAdaptationOption("Driver door only", "10", new TranslationItem("ru", "Только водительская дверь"));
		MQBAdaptationOption opt_one_side = new MQBAdaptationOption("Doors on one side", "10", new TranslationItem("ru", "Двери на одной стороне"));
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A65", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_all.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			else if (value == opt_driver.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
			}
			else if (value == opt_one_side.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, "Unlock doors options (new gen. BCM)", "", "70E", "778", "31347", opt_all, opt_driver, opt_one_side)
		{
			Alternatives = { (MQBAlternativeContainer)item },
			Translations = 
			{
				new TranslationItem("ru", "Варианты разблокировки дверей (блок 09 нового поколения)")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer Lock_UnlockDoorsVariantsOldBCM()
	{
		MQBAdaptationOption opt_all = new MQBAdaptationOption("All doors", "01", new TranslationItem("ru", "Все двери"));
		MQBAdaptationOption opt_driver = new MQBAdaptationOption("Driver door only", "10", new TranslationItem("ru", "Только водительская дверь"));
		MQBAdaptationOption opt_one_side = new MQBAdaptationOption("Doors on one side", "10", new TranslationItem("ru", "Двери на одной стороне"));
		MQBAdaptationOption opt_kessy = new MQBAdaptationOption("Kessy opening", "11", new TranslationItem("ru", "Открытие через Kessy"));
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D08", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_all.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			else if (value == opt_driver.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else if (value == opt_one_side.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			else if (value == opt_kessy.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Doors, "Unlock doors options (old gen. BCM)", "", "70E", "778", "31347", opt_all, opt_driver, opt_one_side)
		{
			Alternatives = { (MQBAlternativeContainer)item },
			Translations = 
			{
				new TranslationItem("ru", "Варианты разблокировки дверей (блок 09 старого поколения)")
			},
			RequiresPro = false
		};
	}
}
