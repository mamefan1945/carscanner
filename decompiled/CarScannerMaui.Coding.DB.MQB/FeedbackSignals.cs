using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class FeedbackSignals
{
	public static ICodingContainer OpticalFeedbackWhenLocking()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_OpticalFeedbackWhenLocking_Name"), "", "0D0E", 0, 0, "0D0E", 0, 3);
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("codingDB_Decelerate_Name"), MQBAdaptationTemplate.EnableOption.Value);
		MQBAdaptationOption item2 = new MQBAdaptationOption(Translate.GetString("codingDB_Normal_Name"), MQBAdaptationTemplate.DisableOption.Value);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(item);
		mQBAlternativeCoding.Options.Add(item2);
		return mQBAlternativeCoding;
	}

	public static ICodingContainer AcousticFeedbackWhenUnlocking()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackWhenUnlocking_Name"), "", "0D0E", 0, 4, "0D0E", 0, 0);
	}

	public static ICodingContainer AcousticFeedbackGlobal()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackActivationOrDeactivationGlobalSetting_Name"), "", "0D0E", 0, 3, "0D0E", 0, 7);
	}

	public static ICodingContainer AcousticFeedbackSignalHorn()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackUseSignalHorn_Name"), "", "0D0E", 1, 2, "0D0E", 1, 0);
	}

	public static ICodingContainer AcousticFeedbackLockAcousticFeedback()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackWhenLocking_Name"), "", "0D0E", 0, 6, "0D0E", 0, 1);
	}

	public static ICodingContainer AcousticFeedbackDurationOfAcousticFeedbackFromSimpleHorn()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackDurationWhenUsingSignalHorn_Name"), "", "0D0E", 0, 6, "0D0E", 0, 1);
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("codingDB_Short_Name"), MQBAdaptationTemplate.EnableOption.Value);
		MQBAdaptationOption item2 = new MQBAdaptationOption(Translate.GetString("codingDB_Normal_Name"), MQBAdaptationTemplate.DisableOption.Value);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(item);
		mQBAlternativeCoding.Options.Add(item2);
		return mQBAlternativeCoding;
	}

	public static ICodingContainer AcousticFeedbackMenu()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackMenuInMmi_Name"), "", "0D0E", 1, 0, "0D0E", 0, 6);
	}

	public static ICodingContainer OpticalFeedback3rdBrakeLight()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_OpticalFeedbackUse3RdBrakeLight_Name"), "", "0D0E", 0, 2, "0D0E", 0, 5);
	}

	public static ICodingContainer OpticalFeedbackComfortClosing()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_OpticalFeedbackWhenComfortClosingWindows_Name"), "", "0D0E", 0, 1, "0D0E", 0, 4);
	}

	public static ICodingContainer AcousticFeedbackForTheSecondCloseCommand()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_AcousticFeedbackWhenSecondCloseCommand_Name"), "Quittierton bei zweitem ZV-ZU-Befehl", "0D0E", 0, 7, "", 9999, 0);
	}

	public static ICodingContainer MQB_09_SoundConfirmationOfLockAndUnlock()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.FeedbackSignals, Translate.GetString("codingDB_ConfirmationSoundWhenLockingAndUnlockingCentralLock_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}
}
