using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MLB_A4B9;

internal static class Multimedia
{
	internal static ICodingContainer UserSelectionScreen_MMI_MIB3()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0B1D", "5F", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 82, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 82, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 82, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 82, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 82, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 82, 6, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0B1B", "5F", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 67, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 67, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 67, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 67, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 67, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 67, 5, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Multimedia, "MMI User profile selection screen display [MIB3]", "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	internal static ICodingContainer PrivacyWarningScreen_MMI_MIB3()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0B1D", "5F", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 55, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 55, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 55, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 55, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 55, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 55, 6, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0B1B", "5F", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 51, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 51, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 51, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 51, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 51, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 51, 5, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Multimedia, "MMI Online services privacy warning screen display [MIB3]", "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MIB2SoundDataset_audio_parameter_sound_0x3000()
	{
		return new MQBAudioDataSetBase("vag.dataset0x3000mlbevo")
		{
			Address = 12288,
			DataLength = 1330,
			DataLengthFormatLength = 3,
			AddressFormatLength = 3,
			Group = CodingGroup.MultimediaSoundQuality,
			Name = Translate.GetString("codingDB_SoundProcessingPreset_Name") + " (MIB2)",
			Description = Translate.GetString("codingDB_SoundProcessingPreset_Description"),
			InnerDescription = Translate.GetString("codingDB_SoundProcessingPreset_InnerDescription") + "\n" + Translate.GetString("codingDB_SoundProcessingPreset_InnerDescriptionWarningMIB2"),
			ValueType = AdaptationValueTypes.OptionType,
			RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F"),
			ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F")
		};
	}
}
