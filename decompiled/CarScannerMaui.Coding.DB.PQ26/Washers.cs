using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Washers
{
	public static ICodingContainer WipersServicePositionMenu()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding coding1) =>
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
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 6, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, "Windshield wiper service position activation through menu option", "Compatibility depends on installed MMI device.", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация сервисного положения дворников через меню", "Совместимо не со всеми мультимедийными устройствами!")
			}
		};
	}

	public static ICodingContainer ParkWipersAfterIgnitionTurnedOff()
	{
		return Washer.ParkWipersAfterIgnitionTurnedOff();
	}

	public static ICodingContainer TearDropWindshield()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, "Teardrop mode (additional wipers pass) on the windshield", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Режим дотирки капель для лобового стекла")
			}
		};
	}

	public static ICodingContainer TearDropRearGlass()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D20", (byte[] data, string value, MQBAlternativeCoding coding1) =>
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
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D20", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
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
		return new MQBAlternativeCoding(CodingGroup.Washer, "Teardrop mode (additional wipers pass) on the rear glass", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Режим дотирки капель для заднего стекла")
			}
		};
	}

	public static ICodingContainer MQB_09_ComfortRearWiper()
	{
		return Washer.MQB_09_ComfortRearWiper();
	}

	public static ICodingContainer MQB_09_AutoRearWiper()
	{
		return Washer.MQB_09_AutoRearWiper();
	}

	public static ICodingContainer MQB_HeadlightWasherInterval()
	{
		return Washer.MQB_HeadlightWasherInterval();
	}

	public static ICodingContainer MQB_DelayBeforeHeadlightWasher()
	{
		return Washer.MQB_DelayBeforeHeadlightWasher();
	}

	public static ICodingContainer MQB_HeadlightWasherDutyDuration()
	{
		return Washer.MQB_HeadlightWasherDutyDuration();
	}

	public static ICodingContainer PQ26_WipersDefrostPosition()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, "Windshield wipers defrost position", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Положение размораживания дворников")
			}
		};
	}

	public static ICodingContainer PQ26_StopWiperWhenHoodOpened()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 8, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 8, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, "Stop wipers when opening hood", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Остановка стеклоочистителей при открытии капота")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer PQ26_ParkWiperWhenHoodOpened()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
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
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, "Stop wipers when opening hood", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Остановка стеклоочистителей при открытии капота")
			},
			RequiresPro = false
		};
	}
}
