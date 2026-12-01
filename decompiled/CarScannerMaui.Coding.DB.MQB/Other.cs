using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Other
{
	public static ICodingContainer CloseWindowsWhenRainy()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A69", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 6, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Other, Translate.GetString("codingDB_AutomaticallyCloseWindowsWhenRainy_Name"), Translate.GetString("codingDB_AutomaticallyCloseWindowsWhenRainy_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer LightsSwitchWithFogLightsInstalled()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0600", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Other, Translate.GetString("codingDB_LightSwitchWithFogLightsSwitchInstalled_Name"), "", "70E", "778", "", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer PersonalizationActivation()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("16F0", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 0, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0600", "08", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 15, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 15, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 3, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Other, Translate.GetString("codingDB_PersonalizationActivation_Name"), Translate.GetString("codingDB_PersonalizationActivation_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3)
		{
			InnerDescription = string.Format(Translate.GetString("codingDB_PersonalizationActivation_InnerDescription"), Translate.GetString("codingDB_PersonalizationPatchForDriverSeatWithMemoryFunction_Name"))
		};
	}

	public static ICodingContainer PersonalizationSeatsPatch()
	{
		return new MQBEasyCodingItem(CodingGroup.Other, Translate.GetString("codingDB_PersonalizationPatchForDriverSeatWithMemoryFunction_Name"), "", "0600", VagUnitHelper.GetRequestHeaderForMQBUnit("36"), VagUnitHelper.GetResponseHeaderForMQBUnit("36"), "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}
}
