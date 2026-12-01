using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Multimedia
{
	public static ICodingContainer PQ26_5F_AMRadio()
	{
		return CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_AMRadio();
	}

	public static ICodingContainer PQ26_5F_AUXInEnable()
	{
		return CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_AUXInEnable();
	}

	public static ICodingContainer PQ26_5F_OffroadModeDisplayInMMI()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Multimedia, "Show offroad screen in multimedia system (Swing-3)", "Compatibility: Swing-3", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Меню Offroad в мультимедийной системе (Swing-3)", "Совместимость: Swing-3")
			}
		};
	}

	public static ICodingContainer MQB_5F_BetterSoundBolero()
	{
		return MultimediaSoundQuality.MQB_5F_BetterSoundBolero();
	}

	public static ICodingContainer PQ26_5F_DrivingSchool()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[34] = 5;
			}
			else
			{
				array[34] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[34] = 5;
			}
			else
			{
				array[34] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("5F", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0B5B", "5F", "20103", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[5] = 1;
			}
			else
			{
				array[5] = 0;
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Multimedia, "Display driving school mode in MMI", "", false, mQBAlternativeCoding, mQBEasyCodingItem)
		{
			InnerDescription = "After applying this coding hold power button on MMI for ~20 seconds to restart it.",
			Translations = 
			{
				new TranslationItem("ru", "Отображение режима автошколы (учебный автомобиль) в мультимедийной системе", "", "После применения этой кодировки требуется перезагрузить мультимедийную систему (зажмите кнопку включения на ~20 секунд).")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer PQ26_5F_TripComputerAvailableWithIgnitionOff()
	{
		return CarScannerMaui.Coding.DB.MQB.Multimedia.MQB_5F_TripComputerAvailableWithIgnitionOff();
	}

	public static ICodingContainer PQ26_5F_DisplayComfortUsage()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", VagUnitHelper.GetRequestHeaderForMQBUnit("19"), VagUnitHelper.GetResponseHeaderForMQBUnit("19"), "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 13, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 13, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 13, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 13, 4, bitValue: false);
			}
			return array;
		}, null);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("099D", VagUnitHelper.GetRequestHeaderForMQBUnit("19"), VagUnitHelper.GetResponseHeaderForMQBUnit("19"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
			}
			return array;
		}, null);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0B3C", VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 36, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 36, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 36, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 36, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 36, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 36, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0B3D", VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[35] = 1;
			}
			else
			{
				array[35] = 0;
			}
			return array;
		}, null);
		return new MQBMultipleCoding(CodingGroup.Multimedia, "Display comfort systems consumption in MMI", "", false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4)
		{
			Translations = 
			{
				new TranslationItem("ru", "Отображение потребителей систем комфорта в мультимедийной системе")
			}
		};
	}

	public static MQBEasyCodingItem MQB_5F_RearSpeakersActivation_6_speakers()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "Rear speakers activation after installation: 4 channels/6 passive speakers", "", "0600", "773", "7DD", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[4] = 190;
			}
			else
			{
				array[4] = 60;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация задних динамиков после самостоятельной установки: 4 канала / 6 пассивных динамиков")
			}
		};
	}

	public static MQBEasyCodingItem MQB_5F_RearSpeakersActivation_8_speakers()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "Rear speakers activation after installation: 4 channels/8 passive speakers", "", "0600", "773", "7DD", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[4] = byte.MaxValue;
			}
			else
			{
				array[4] = 60;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация задних динамиков после самостоятельной установки: 4 канала / 8 пассивных динамиков")
			}
		};
	}

	public static ICodingContainer PQ26_InstallMultiWheel()
	{
		throw new NotImplementedException();
	}
}
