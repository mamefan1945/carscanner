using System;
using System.Globalization;
using System.Linq;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class MultimediaSoundQuality
{
	public static ICodingContainer MIB2SoundDataset_audio_parameter_sound_0x3000()
	{
		return new MQBAudioDataSetBase("vag.dataset0x3000")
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

	public static ICodingContainer MIB1SoundDataset_audio_parameter_sound_0x1000()
	{
		MQBAudioDataSetBase mQBAudioDataSetBase = new MQBAudioDataSetBase("vag.dataset0x1000")
		{
			Address = 4096,
			DataLength = 1404,
			DataLengthFormatLength = 3,
			AddressFormatLength = 3,
			Group = CodingGroup.MultimediaSoundQuality,
			Name = Translate.GetString("codingDB_SoundProcessingPreset_Name") + " (MIB1 High)",
			Description = Translate.GetString("codingDB_SoundProcessingPreset_Description"),
			InnerDescription = Translate.GetString("codingDB_SoundProcessingPreset_InnerDescription") + "\n" + Translate.GetString("codingDB_SoundProcessingPreset_InnerDescriptionWarningMIB2"),
			ValueType = AdaptationValueTypes.OptionType,
			RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F"),
			ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F")
		};
		foreach (MQBAdaptationOption option in mQBAudioDataSetBase.Options)
		{
			string value = option.Value;
			value = value.Substring(0, value.Length - 4);
			int num = value.LastIndexOf('.');
			string title = value.Substring(num + 1);
			option.Title = title;
		}
		return mQBAudioDataSetBase;
	}

	public static ICodingContainer MIB2SoundDataset_audio_parameter_individual_sound_processing_0x0700()
	{
		_ = MQB_5F_BetterSoundBolero().Name;
		return new MQBAudioDataSetBase("vag.dataset0x0700")
		{
			Address = 1792,
			DataLength = 1024,
			DataLengthFormatLength = 3,
			AddressFormatLength = 3,
			Group = CodingGroup.MultimediaSoundQuality,
			Name = Translate.GetString("codingDB_SkodaOnlyIndividualSoundProcessingPreset_Name") + " (MIB2 Entry/Swing 2 before 2017 with SW. ver. 6xxx, MIB2 STD)",
			Description = Translate.GetString("codingDB_SkodaOnlyIndividualSoundProcessingPreset_Description"),
			InnerDescription = Translate.GetString("codingDB_SoundProcessingPreset_InnerDescription") + "\n" + Translate.GetString("codingDB_SoundProcessingPreset_InnerDescriptionWarningMIB2"),
			ValueType = AdaptationValueTypes.OptionType,
			RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F"),
			ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F")
		};
	}

	public static ICodingContainer MIB2SoundDataset_audio_parameter_individual_sound_processing_0x7100()
	{
		_ = MQB_5F_BetterSoundBolero().Name;
		return new MQBAudioDataSetBase("vag.dataset0x7100")
		{
			Address = 28928,
			DataLength = 2048,
			DataLengthFormatLength = 3,
			AddressFormatLength = 3,
			Group = CodingGroup.MultimediaSoundQuality,
			Name = Translate.GetString("codingDB_SkodaOnlyIndividualSoundProcessingPreset_Name") + " (MIB2 Entry/Swing2 after 2017, GP/Swing3 with SW. ver. 7xxx, 8xxx)",
			Description = Translate.GetString("codingDB_SkodaOnlyIndividualSoundProcessingPreset_Description"),
			InnerDescription = Translate.GetString("codingDB_SoundProcessingPreset_InnerDescription") + "\n" + Translate.GetString("codingDB_SoundProcessingPreset_InnerDescriptionWarningMIB2"),
			ValueType = AdaptationValueTypes.OptionType,
			RequestHeader = VagUnitHelper.GetRequestHeaderForMQBUnit("5F"),
			ResponseHeader = VagUnitHelper.GetResponseHeaderForMQBUnit("5F")
		};
	}

	public static ICodingContainer MQB_5F_BetterSoundBolero()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0600", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[11] = 4;
			}
			else
			{
				array[11] = 1;
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.MultimediaSoundQuality, Translate.GetString("codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_Name"), Translate.GetString("codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_Description"), "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB)
		{
			InnerDescription = Translate.GetString("codingDB_ActivateSkodaSkodaSuroundVirtualSubwooferNotCompatibleWithCanton_InnerDescription")
		};
	}

	public static ICodingContainer MQB_47_AcousticSystemCoding()
	{
		MQBAdaptationOption[] options = new MQBAdaptationOption[28]
		{
			new MQBAdaptationOption("Audi/Default", "01"),
			new MQBAdaptationOption("Audi/Dynaudio", "11"),
			new MQBAdaptationOption("Audi/Fender", "21"),
			new MQBAdaptationOption("Audi/No brand sound", "31"),
			new MQBAdaptationOption("Volkswagen/Default", "02"),
			new MQBAdaptationOption("Volkswagen/Dynaudio", "12"),
			new MQBAdaptationOption("Volkswagen/Fender", "22"),
			new MQBAdaptationOption("Volkswagen/No brand sound", "32"),
			new MQBAdaptationOption("Skoda/Default", "03"),
			new MQBAdaptationOption("Skoda/Dynaudio", "13"),
			new MQBAdaptationOption("Skoda/Fender", "23"),
			new MQBAdaptationOption("Skoda/No brand sound", "33"),
			new MQBAdaptationOption("Seat/Default", "04"),
			new MQBAdaptationOption("Seat/Dynaudio", "14"),
			new MQBAdaptationOption("Seat/Fender", "24"),
			new MQBAdaptationOption("Seat/No brand sound", "34"),
			new MQBAdaptationOption("Bentley/Default", "05"),
			new MQBAdaptationOption("Bentley/Dynaudio", "15"),
			new MQBAdaptationOption("Bentley/Fender", "25"),
			new MQBAdaptationOption("Bentley/No brand sound", "35"),
			new MQBAdaptationOption("Porsche/Default", "07"),
			new MQBAdaptationOption("Porsche/Dynaudio", "17"),
			new MQBAdaptationOption("Porsche/Fender", "27"),
			new MQBAdaptationOption("Porsche/No brand sound", "37"),
			new MQBAdaptationOption("Lamborghini/Default", "08"),
			new MQBAdaptationOption("Lamborghini/Dynaudio", "18"),
			new MQBAdaptationOption("Lamborghini/Fender", "28"),
			new MQBAdaptationOption("Lamborghini/No brand sound", "38")
		};
		return new MQBEasyCodingItem(CodingGroup.MultimediaSoundQuality, Translate.GetString("codingDB_ChangeAcousticSystemCodingPresetMib2_Name"), Translate.GetString("codingDB_ChangeAcousticSystemCodingPresetMib2_Description"), "0600", "76F", "7D9", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte b2 = byte.Parse(value, NumberStyles.HexNumber);
			array[0] = b2;
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			string hex = data[0].ToString("X2");
			MQBAdaptationOption mQBAdaptationOption = options.FirstOrDefault((MQBAdaptationOption mQBAdaptationOption2) => mQBAdaptationOption2.Value == hex);
			return (mQBAdaptationOption != null) ? mQBAdaptationOption.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		}, options);
	}
}
