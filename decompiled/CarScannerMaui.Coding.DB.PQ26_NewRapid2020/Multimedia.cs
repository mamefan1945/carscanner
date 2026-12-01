using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal static class Multimedia
{
	public static MQBEasyCodingItem MQB_5F_AMRadio()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "AM radio", "Enable or disable AM radio", "0559", "773", "7DD", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: true);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "AM диапазон в мультимедийной системе")
			}
		};
	}

	public static MQBEasyCodingItem PQ26_5F_AUXInEnable()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "AUX input activation", "Enable or disable AUX input for multimedia system", "0557", "773", "7DD", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация аналогового входа AUX-IN")
			}
		};
	}

	public static ICodingContainer PQ26_5F_OffroadModeDisplayInMMI()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "Show offroad screen in multimedia system (Swing-3)", "Compatibility: not tested yet", "0B1B", "773", "7DD", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 5, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Меню Offroad в мультимедийной системе (Swing-3)", "Совместимость: не проверено")
			}
		};
	}

	public static ICodingContainer PQ262020_5F_DrivingSchool()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "Display driving school mode in MMI", "", "0B1B", VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 34, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 34, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 34, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 34, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 34, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 34, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 34, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 34, 4, bitValue: false);
			}
			return array;
		}, null)
		{
			InnerDescription = "After applying this coding hold power button on MMI for ~20 seconds to restart it.",
			Translations = 
			{
				new TranslationItem("ru", "Отображение режима автошколы (учебный автомобиль) в мультимедийной системе", "", "После применения этой кодировки требуется перезагрузить мультимедийную систему (зажмите кнопку включения на ~20 секунд).")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_5F_TripComputerAvailableWithIgnitionOff()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, "Access trip computer in multimedia when ignition turned off", "", "0B1B", "773", "7DD", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: false);
			}
			return array;
		}, null)
		{
			Translations = 
			{
				new TranslationItem("ru", "Доступ в бортовой компьютер в мультимедийной системе при выключенном зажигании")
			},
			RequiresPro = false
		};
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
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0B1B", VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 36, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 36, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 36, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 36, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 36, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 36, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0B1D", VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[35] = 99;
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

	public static ICodingContainer PQ262020_5F_EcoDriving()
	{
		return new MQBEasyCodingItem(CodingGroup.Multimedia, Translate.GetString("codingDB_EcoDrivingStatisticsDisplayGreenBlueMenu_Name"), "", "0B1B", "773", "7DD", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 35, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 35, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 35, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 35, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 35, 4, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}
}
