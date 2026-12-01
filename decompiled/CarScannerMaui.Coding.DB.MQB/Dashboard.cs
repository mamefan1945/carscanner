using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Dashboard
{
	public static ICodingContainer DisableTurnOnLightWarning_09()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Dashboard, Translate.GetString("codingDB_DisableTurnOnLightsWarning_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit);
	}

	public static MQBEasyCodingItem MQB_17_FreeSpaceInFuelTankDisplay()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_ShowFreeSpaceInFuelTankInTheDashboard_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 4, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_17_PointerTest()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_TestPointersAtEngineStart_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_17_Time24HoursFormat()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_TimeFormat2412_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 7, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 6, 7, bitValue: true);
			}
			return array;
		}, null, new MQBAdaptationOption("24", MQBAdaptationTemplate.EnableOption.Value), new MQBAdaptationOption("12", MQBAdaptationTemplate.DisableOption.Value));
	}

	public static MQBEasyCodingItem MQB_17_LapTimerDisplay()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_ShowLapTimer_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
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
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_17_OilTemperatureDisplay()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_DisplayOilTemperature_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_17_AccelerationDisplay()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_ShowAcceleration_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 2, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_17_OutsideTemperatureDisplay()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_ShowAmbientTemperature_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 3, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static MQBEasyCodingItem MQB_17_WarningWhen120kmh()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_ShowWarningWhenSpeed120KmH75Mph_Name"), "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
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
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static ICodingContainer MQB_WarnAboutRearFogLightsSpeedLimit()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A59", "31347", 1, 1, 1.0, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D05", "31347", 13, 1, 1.0, 0.0);
		return new MQBAlternativeCoding(CodingGroup.Washer, Translate.GetString("codingDB_RearFogLightsTurnedOnWarningWhenReachingSpeedLimit_Name"), Translate.GetString("codingDB_RearFogLightsTurnedOnWarningWhenReachingSpeedLimit_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static MQBEasyCodingItem MQB_17_DisplaySoC()
	{
		return new MQBEasyCodingItem(CodingGroup.Dashboard, Translate.GetString("codingDB_DisplayStateOfChargeSoc_Name"), Translate.GetString("codingDB_DisplayStateOfChargeSoc_Description"), "22DC", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 1;
			}
			else
			{
				array[0] = 0;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			PasswordHint = "20103",
			InnerDescription = Translate.GetString("codingDB_DisplayStateOfChargeSoc_InnerDescription"),
			Translations = 
			{
				new TranslationItem("ru", "Отображение заряда аккумулятора на экране панели приборов", "Не совместимо с цифровой панелью приборов", "При выключенном зажигании зажмите кнопку RESET/SET (сброс). В момент, когда на экране будет указано Battery status отпустите кнопку")
			}
		};
	}

	public static ICodingContainer DigitalDashboardConfigurationInMMI()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("09F2", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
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
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 56, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 56, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 56, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 56, 5, bitValue: false);
				}
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Dashboard, Translate.GetString("codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_Name"), "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2)
		{
			RequiresPro = false,
			InnerDescription = Translate.GetString("codingDB_DigitalLcdDashboardConfigurationMenuInMultimediaSystem_InnerDescription")
		};
	}

	internal static ICodingContainer AudiVC1GenSportLayout()
	{
		return new CustomizableCodingTemplate
		{
			RequestHeader = "714",
			ResponseHeader = "77E",
			Name = "Audi Sport Layout (FPK Gen.1 / VC Gen.1 only AUDI)",
			Description = "Only AUDI, only Virtual Cockpit gen.1!",
			Password = "20103",
			PasswordHint = "20103",
			ReadModeAndAddress = "231403003C0901",
			WriteModeAndAddress = "3D1403003C0901",
			MakeChangesToInitialData = false,
			ValueType = AdaptationValueTypes.OptionType,
			OpenSessionCommand = "104F",
			PreReadCommands = "22F198;22F199;2703;2704;2EF198;2EF199",
			PreWriteCommands = "22F198;22F199;2703;2704;2EF198;2EF199",
			PostWriteCommands = "1102",
			Group = CodingGroup.Dashboard,
			Protocol = "6",
			Options = 
			{
				new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title, "00", "00"),
				new MQBAdaptationOption("S Style", "01", "01"),
				new MQBAdaptationOption("RS Style", "03", "03")
			}
		};
	}
}
