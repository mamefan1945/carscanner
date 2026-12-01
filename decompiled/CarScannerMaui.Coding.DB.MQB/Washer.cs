using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Washer
{
	public static ICodingContainer ReduceWasherDelay()
	{
		return new MQBEasyCodingItem(CodingGroup.Washer, Translate.GetString("codingDB_ReduceWasherDelay_Name"), "", "0A72", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[3] = 0;
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
			}
			else
			{
				array[3] = 0;
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static ICodingContainer DropsTear_FrontWiper()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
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
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Washer, "", "", "6001", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Washer, Translate.GetString("codingDB_TeardropModeAdditionalWipersPassOnTheWindshield_Name"), "", false, mQBAlternativeCoding, mQBEasyCodingItem);
	}

	public static ICodingContainer DropsTear_RearWiper()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D20", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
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
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D20", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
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
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Washer, "", "", "6001", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Washer, Translate.GetString("codingDB_TeardropModeAdditionalWipersPassOnTheRearGlass_Name"), "", false, mQBAlternativeCoding, mQBEasyCodingItem);
	}

	public static ICodingContainer MQB_09_ComfortRearWiper()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D20", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D20", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_RearWiperComfortFunction_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_09_AutoRearWiper()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D20", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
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
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D20", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_RearWiperAutomaticFunction_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer ParkWipersAfterIgnitionTurnedOff()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 3, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_ParkWindshieldWipersAfterIgnitionTurnedOff_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer MQB_HeadlightWasherInterval()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A73", "31347", 1, 1, 1.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", "31347", 0, 1, 1.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_HeadlightWasherInterval_Name"), Translate.GetString("codingDB_HeadlightWasherInterval_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static ICodingContainer MQB_DelayBeforeHeadlightWasher()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A73", "31347", 2, 1, 10.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", "31347", 1, 1, 10.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_TurnOnHeadlightWasherAfterHoldingWasherLeverForXxMs_Name"), Translate.GetString("codingDB_MinimumStep10Ms_Name"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static ICodingContainer MQB_HeadlightWasherDutyDuration()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A73", "31347", 3, 1, 10.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", "31347", 2, 1, 10.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_HeadlightWasherDutyDuration_Name"), Translate.GetString("codingDB_MinimumStep10Ms_Name"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static ICodingContainer MQB_HeadlightWasher_DelayBetweenFirstAndSecondWash()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A73", "31347", 4, 1, 10.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", "31347", 3, 1, 10.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_MQB_HeadlightWasher_DelayBetweenFirstAndSecondWash"), Translate.GetString("codingDB_MinimumStep10Ms_Name"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static ICodingContainer MQB_HeadlightWasher_SecondWashDuration()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A73", "31347", 5, 1, 10.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D05", "31347", 4, 1, 10.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_MQB_HeadlightWasher_SecondWashDuration"), Translate.GetString("codingDB_MinimumStep10Ms_Name"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static ICodingContainer MQB_HeadlightWasher_UseWasherWithLowLevel()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Washer, Translate.GetString("codingDB_MQB_HeadlightWasher_DisableWasherWithLowLevel"), Translate.GetString("codingDB_MinimumStep10Ms_Name"), "0A73", 0, 1, "0D05", 6, 0);
	}

	public static ICodingContainer MQB_StopWiperWhenHoodOpened()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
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
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_StopWipersWhenOpeningHood_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_ParkWiperWhenHoodOpened()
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
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_ParkWipersWhenOpeningHood_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer WipersServicePositionMenu()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A72", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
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
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_WindshieldWiperServicePositionActivationThroughMenuOption_Name"), Translate.GetString("codingDB_WindshieldWiperServicePositionActivationThroughMenuOption_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer MIB3_DisplayWiperMenu()
	{
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB3("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[12] = 160;
			}
			else
			{
				array[12] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Washer, "", "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[12] = 99;
			}
			else
			{
				array[12] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding(CodingGroup.Washer, "", "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB2);
		return new MQBMultipleCoding(CodingGroup.Washer, Translate.GetString("codingDB_WipersMenuInMultimediaSystemMib3Only_Name"), "", false, mQBAlternativeCoding, mQBAlternativeCoding2);
	}

	public static ICodingContainer MQB_09_RearCameraWashHMI()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "11EA", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_RearCameraWasherButton_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer LowWasherLevelSensorInstalled()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Washer, Translate.GetString("codingDB_LowWasherLevelSensorInstalled_Name"), Translate.GetString("codingDB_LowWasherLevelSensorInstalled_ShortName"), "0A55", 0, 5, "0600", 14, 2);
	}
}
