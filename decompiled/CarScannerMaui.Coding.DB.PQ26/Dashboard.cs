using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class Dashboard
{
	public static ICodingContainer PQ26_17_PointerTest()
	{
		return CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_PointerTest();
	}

	public static ICodingContainer PQ26_17_Time24HoursFormat()
	{
		return CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_Time24HoursFormat();
	}

	public static ICodingContainer PQ26_17_LapTimerDisplay()
	{
		return CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_LapTimerDisplay();
	}

	public static MQBEasyCodingItem PQ26_RemoveKeyWarning()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, "Remove key warning", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение напоминания \"Извлеките ключ\"", "Совместимо только с приборными панелями старого образца")
			}
		};
	}

	public static MQBEasyCodingItem PQ26_ShowECOHints()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, "Display ECO/efficiency hints", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Отображение эко-советов")
			}
		};
	}

	public static MQBEasyCodingItem MQB_17_FreeSpaceInFuelTankDisplay()
	{
		return CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_FreeSpaceInFuelTankDisplay();
	}

	public static ICodingContainer MQB_WarnAboutRearFogLightsSpeedLimit()
	{
		return CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_WarnAboutRearFogLightsSpeedLimit();
	}

	public static ICodingContainer MQB_17_OilTemperatureDisplay()
	{
		return CarScannerMaui.Coding.DB.MQB.Dashboard.MQB_17_OilTemperatureDisplay();
	}
}
