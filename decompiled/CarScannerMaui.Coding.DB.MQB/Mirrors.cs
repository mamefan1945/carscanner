using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Mirrors
{
	public static ICodingContainer CloseMirrorsHoldingKeylessDoor()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_CloseMirrorsByHoldingDoorKeylessSensor_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer MQB_09_OpenSideMirrorsWithUnlocking()
	{
		MQBAdaptationOption option_unlock = new MQBAdaptationOption(Translate.GetString("codingDB_Unlock_Name"), MQBAdaptationTemplate.EnableOption.Value);
		MQBAdaptationOption option_ignition = new MQBAdaptationOption(Translate.GetString("codingDB_Ignition_Name"), MQBAdaptationTemplate.DisableOption.Value);
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == option_ignition.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding coding2) => (!BitHelpers.GetBit_0_7(data[1], 0)) ? option_ignition.Title : option_unlock.Title);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == option_ignition.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 5, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 5, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding coding2) => (!BitHelpers.GetBit_0_7(data[5], 5)) ? option_ignition.Title : option_unlock.Title);
		return new MQBAlternativeCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_OpenSideMirrorsWhenUnlockingOrIgnitionStarting_Name"), "", "70E", "778", "31347", option_unlock, option_ignition)
		{
			InnerDescription = Translate.GetString("codingDB_OpenSideMirrorsWhenUnlockingOrIgnitionStarting_InnerDescription"),
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			}
		};
	}

	public static ICodingContainer MQB_09_RightMirrorGoDownWhenReversWithMemmory()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "52", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 3, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_PutRightMirrorDownWhenReversingMirrorsWithMemoryFunction_Name"), "", false, mQBAlternativeCoding, mQBEasyCodingItem);
	}

	public static ICodingContainer MQB_09_RightMirrorGoDownWhenReversWithoutMemmory()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A6E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "52", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 3, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_PutRightMirrorDownWhenReversingMirrorsWithoutMemoryFunction_Name"), "", false, mQBAlternativeCoding, mQBEasyCodingItem);
	}

	public static ICodingContainer MQB_MirrorLightsWhenFolded()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Mirrors, "", "", "0600", VagUnitHelper.GetRequestHeaderForMQBUnit("42"), VagUnitHelper.GetResponseHeaderForMQBUnit("42"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.Mirrors, "", "", "0600", VagUnitHelper.GetRequestHeaderForMQBUnit("52"), VagUnitHelper.GetResponseHeaderForMQBUnit("52"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_MirrorSideLightActiveWhenMirrorsAreFolded_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer Mirrors_FunkSpiegelanklappen()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Mirrors, Translate.GetString("codingDB_UnfoldMirrorsFunction_Name"), "Spiegelverstellung-Funk Spiegelanklappen", "0A6E", 0, 3, "0D0D", 3, 0);
	}

	public static ICodingContainer Mirrors_FoldingOptionsInMMI()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Mirrors, Translate.GetString("codingDB_MirrorFoldingOptionsInMmi_Name"), "Menuesteuerung Funk Spiegel anklappen", "0A6E", 0, 6, "0D0D", 3, 3);
	}

	public static ICodingContainer Mirrors_ProfilfunctionForFoldingMirrors()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Mirrors, Translate.GetString("codingDB_ProfileFunctionForFoldingMirrors_Name"), "Spiegelverstellung-Profilfunktion fuer Anklappung der Aussenspiegel", "0A6E", 0, 7, "0D0D", 5, 4);
	}

	public static ICodingContainer Mirrors_FoldingMirrorsWhenRepeatLocking()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Mirrors, Translate.GetString("codingDB_FoldMirrorsWhenRelocking_Name"), "Spiegelverstellung-Spiegelanklappen_bei_Wiederverriegelung", "0A6E", 1, 1, "FFFF", 99, 0);
		mQBAlternativeCoding.Alternatives.RemoveAll((MQBAlternativeContainer mQBAlternativeContainer) => !(mQBAlternativeContainer as MQBAlternativeContainerForUnit09).RequiresNewBCM);
		return mQBAlternativeCoding;
	}

	public static ICodingContainer Mirrors_SyncMenu()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Mirrors, "", "Spiegelverstellung-Menuesteuerung synchrone Spiegelverstellung", "0A6E", 0, 5, "0D0D", 3, 2);
		MQBAlternativeCoding mQBAlternativeCoding2 = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.Mirrors, "", "Spiegelverstellung-Spiegelverstellung Synchron", "0A6E", 0, 1, "0D0D", 2, 3);
		return new MQBMultipleCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_SynchronousMirrorsAdjustmentMenuInMmi_Name"), "", false, mQBAlternativeCoding2, mQBAlternativeCoding);
	}

	public static ICodingContainer Mirrors_HeatWithRearWindow()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", VagUnitHelper.GetRequestHeaderForMQBUnit("42"), VagUnitHelper.GetResponseHeaderForMQBUnit("42"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", VagUnitHelper.GetRequestHeaderForMQBUnit("52"), VagUnitHelper.GetResponseHeaderForMQBUnit("52"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBMultipleCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_ActivateMirrorsHeatersWhenRearWindowHeaterActivated_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer Mirrors_HeaterAlwasyActive()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", VagUnitHelper.GetRequestHeaderForMQBUnit("42"), VagUnitHelper.GetResponseHeaderForMQBUnit("42"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: false);
			}
			return array;
		}, null);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", VagUnitHelper.GetRequestHeaderForMQBUnit("52"), VagUnitHelper.GetResponseHeaderForMQBUnit("52"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBMultipleCoding(CodingGroup.Mirrors, Translate.GetString("codingDB_MirrorsHeatersAlwaysActive_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}
}
