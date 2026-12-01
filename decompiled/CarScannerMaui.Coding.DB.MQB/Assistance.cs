using System;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Assistance
{
	public static ICodingContainer MQB_13_SimpleCruiseControlActivation()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "13", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (data.Length < 24 || (!codingItem.CheckDevice("*2Q0907572*") && !codingItem.CheckDevice("*5Q0907572*")))
			{
				throw new WrongDeviceException("Unit 13 not supported", ExceptionConsequences.Halt);
			}
			codingItem.Password = "20103";
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 24, 4, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 24, 4, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0AEA", "17", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_CruiseControlActivation_Title"), Translate.GetString("codingDB_CruiseControlActivation_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_CruiseControlActivation_InnerDescription")
		};
	}

	public static ICodingContainer MQB_13_ACC_OperationMode()
	{
		MQBAdaptationOption opt1kmh = new MQBAdaptationOption("±1/±10 (hold)", MQBAdaptationTemplate.EnableOption.Value);
		MQBAdaptationOption opt10kmh = new MQBAdaptationOption("±10", MQBAdaptationTemplate.DisableOption.Value);
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_ACC_OperationMode_Name"), Translate.GetString("codingDB_ACC_OperationMode_Description"), "0600", "757", "7C1", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("2Q0907572*"))
			{
				codingItem.Password = "20103";
				if (value == opt1kmh.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 4, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 14, 4, bitValue: false);
				}
			}
			else if (codingItem.CheckDevice("*5Q0907572*"))
			{
				codingItem.Password = "14117";
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 2, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 2, 6, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("2Q0907572*"))
			{
				codingItem.Password = "20103";
				if (BitHelpers.GetBit_0_7(data[14], 4))
				{
					return opt1kmh.Title;
				}
				return opt10kmh.Title;
			}
			if (codingItem.CheckDevice("5Q0907572*"))
			{
				codingItem.Password = "14117";
				if (BitHelpers.GetBit_0_7(data[2], 6))
				{
					return opt1kmh.Title;
				}
				return opt10kmh.Title;
			}
			return MQBAdaptationTemplate.UNSUPPORTED_TITLE;
		}, opt1kmh, opt10kmh)
		{
			RequiresPro = true,
			PasswordHint = "20103, 14117"
		};
	}

	public static ICodingContainer MQB_A5_2Q0LaneAssistTJAActivation()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "A5", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (!codingItem.CheckDevice("2Q0980653") && !codingItem.CheckDevice("5WA980653"))
			{
				throw new WrongDeviceException("Unit 13 not supported", ExceptionConsequences.Halt);
			}
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 10, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 10, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 10, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 10, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 17, 1, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "13", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (data.Length < 24 || (!codingItem.CheckDevice("*2Q0907572*") && !codingItem.CheckDevice("*5Q0907572*")))
			{
				throw new WrongDeviceException("Unit 13 not supported", ExceptionConsequences.SkipIgnore);
			}
			codingItem.Password = "20103";
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 11, 0, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 11, 0, bitValue: true);
			}
			return array;
		});
		MQBMultipleCoding mQBMultipleCoding = new MQBMultipleCoding(CodingGroup.Assistance, "Lane assist (Traffic Jam Assist) on low speed activation for camera 2Q0", "This option enables lane assist on low speed (<60 km/h).\nRequires: assistance camera (A5) 2Q0980653 and ACC unit 2Q0980653 or 5WA980653", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = "WARNING! This option wasn't tested and confirmed! If you want to undo, please DON'T use DISABLE option! Use Coding history instead."
		};
		TranslationItem item = new TranslationItem("ru", "Работа Lane assist на низких скоростях (Traffic Jam Assist) для камеры 2Q0980653", "Активирует работу Lane assist на скоростях ниже 60 км/ч.\nТребования: камера ассистентов 2Q0980653 and ACC unit 2Q0980653 or 5WA980653", "ВНИМАНИЕ! Эта опция не проверена и ее работоспособность не подтверждена! Если вы хотите ее отключить, НЕ используйте пункт отключения. Вместо этого используйте Историю кодирования.");
		mQBMultipleCoding.Translations.Add(item);
		return mQBMultipleCoding;
	}

	public static MQBEasyCodingItem MQB_A5_LaneAssistSaveState()
	{
		MQBAdaptationOption lastSettingOpt = new MQBAdaptationOption(Translate.GetString("codingDB_LastSetting"), "10");
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_LaneAssistSaveState_Name"), "", "0600", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: true);
				}
				else if (value == MQBAdaptationTemplate.DisableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: false);
				}
				else if (value == lastSettingOpt.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 14, 2, bitValue: false);
				}
			}
			if (codingItem.CheckDevice("2Q*980653"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 9, 0, bitValue: true);
				}
				else if (value == MQBAdaptationTemplate.DisableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 9, 0, bitValue: false);
				}
				else if (value == lastSettingOpt.Value)
				{
					BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 0, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (!BitHelpers.GetBit_0_7(data[14], 3) && BitHelpers.GetBit_0_7(data[14], 2))
				{
					return MQBAdaptationTemplate.EnableOption.Title;
				}
				if (!BitHelpers.GetBit_0_7(data[14], 3) && !BitHelpers.GetBit_0_7(data[14], 2))
				{
					return MQBAdaptationTemplate.DisableOption.Title;
				}
				if (BitHelpers.GetBit_0_7(data[14], 3) && !BitHelpers.GetBit_0_7(data[14], 2))
				{
					return lastSettingOpt.Title;
				}
				return MQBAdaptationTemplate.UNKNOWN_TITLE;
			}
			if (codingItem.CheckDevice("2Q*980653"))
			{
				if (!BitHelpers.GetBit_0_7(data[9], 1) && BitHelpers.GetBit_0_7(data[9], 0))
				{
					return MQBAdaptationTemplate.EnableOption.Title;
				}
				if (!BitHelpers.GetBit_0_7(data[9], 1) && !BitHelpers.GetBit_0_7(data[9], 0))
				{
					return MQBAdaptationTemplate.DisableOption.Title;
				}
				if (BitHelpers.GetBit_0_7(data[9], 1) && !BitHelpers.GetBit_0_7(data[9], 0))
				{
					return lastSettingOpt.Title;
				}
				return MQBAdaptationTemplate.UNKNOWN_TITLE;
			}
			return MQBAdaptationTemplate.UNSUPPORTED_TITLE;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption, lastSettingOpt);
	}

	public static MQBEasyCodingItem MQB_13_ACC_WaitTime()
	{
		MQBAdaptationOption optShort = new MQBAdaptationOption(Translate.GetString("codingDB_Short_Name"), "1");
		MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Long"), "0");
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_ACC_WaitTime_Name"), "", "0600", VagUnitHelper.GetRequestHeaderForMQBUnit("13"), VagUnitHelper.GetResponseHeaderForMQBUnit("13"), "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == optShort.Value)
			{
				BitHelpers.SwitchBitInByte(array, 11, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 11, 0, bitValue: false);
			}
			return array;
		}, null, mQBAdaptationOption, optShort)
		{
			InnerDescription = Translate.GetString("codingDB_ACC_WaitTime_InnerDescription")
		};
	}

	public static MQBEasyCodingItem MQB_A5_AdaptavieLaneAssist()
	{
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_AdaptiveLaneAssist_Name"), Translate.GetString("codingDB_AdaptiveLaneAssist_Description"), "0600", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: false);
				}
			}
			if (codingItem.CheckDevice("2Q*980653") || codingItem.CheckDevice("*5WA980653*"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (BitHelpers.GetBit_0_7(data[14], 7) && !BitHelpers.GetBit_0_7(data[14], 6) && !BitHelpers.GetBit_0_7(data[14], 5))
				{
					return MQBAdaptationTemplate.EnableOption.Title;
				}
				return MQBAdaptationTemplate.DisableOption.Title;
			}
			string result = ((codingItem.CheckDevice("2Q*980653") || codingItem.CheckDevice("*5WA980653*")) ? ((BitHelpers.GetBit_0_7(data[8], 7) && !BitHelpers.GetBit_0_7(data[8], 6) && !BitHelpers.GetBit_0_7(data[8], 5)) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.UNSUPPORTED_TITLE);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_A5_AdaptavieLaneAssistPatch()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3D", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[25] = 13;
			}
			else
			{
				array[25] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1D", "", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[25] = 67;
				}
				else
				{
					array[25] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[25] = 49;
			}
			else
			{
				array[25] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("5F", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 adaptation", "", "09A3", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => codingItem.CheckDevice("3Q*980654") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 adaptation", "", "09A4", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => codingItem.CheckDevice("3Q*980654") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_AdaptiveLaneAssistPatchForMenuItemActivation_Name"), Translate.GetString("codingDB_AdaptiveLaneAssistPatchForMenuItemActivation_Description"), false, mQBAlternativeCoding, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer HighBeamAssistantSaveState()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A60", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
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
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0C", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Assistance, Translate.GetString("codingDB_SaveStateOfHighBeamAssistAfterTurningOffIgnition_Name"), "", VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer MQB_A5_HighBeamAssistVariants()
	{
		MQBAdaptationOption opt3Q0_NoLightAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_NoLightAssist"), "BIT:21:7=0,21:6=0,21:5=0");
		MQBAdaptationOption opt3Q0_HighBeamAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_HighBeamAssist"), "BIT:21:7=0,21:6=0,21:5=1");
		MQBAdaptationOption opt3Q0_DynamicLightAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_DynamicLightAssist"), "BIT:21:7=0,21:6=1,21:5=0");
		MQBAdaptationOption opt3Q0_AdaptiveHeadlightRangeControl = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AdaptiveHeadlightRangeControl"), "BIT:21:7=0,21:6=1,21:5=1");
		MQBAdaptationOption opt3Q0_MatrixBeam = new MQBAdaptationOption(Translate.GetString("codingDB_opt_MatrixBeam"), "BIT:21:7=1,21:6=0,21:5=0");
		MQBAdaptationOption opt2Q0_NoLightAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_NoLightAssist"), "BIT:15:7=0,15:6=0,15:5=0");
		MQBAdaptationOption opt2Q0_HighBeamAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_HighBeamAssist"), "BIT:15:7=0,15:6=0,15:5=1");
		MQBAdaptationOption opt2Q0_DynamicLightAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_DynamicLightAssist"), "BIT:15:7=0,15:6=1,15:5=0");
		MQBAdaptationOption opt2Q0_AdaptiveHeadlightRangeControl = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AdaptiveHeadlightRangeControl"), "BIT:15:7=0,15:6=1,15:5=1");
		MQBAdaptationOption opt2Q0_MatrixBeam = new MQBAdaptationOption(Translate.GetString("codingDB_opt_MatrixBeam"), "BIT:15:7=1,15:6=0,15:5=0");
		MQBAdaptationOption opt5Q0_NoLightAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_NoLightAssist"), "BIT:2:2=0,2:1=0,2:0=0");
		MQBAdaptationOption opt5Q0_HighBeamAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_HighBeamAssist"), "BIT:2:2=0,2:1=0,2:0=1");
		MQBAdaptationOption opt5Q0_DynamicLightAssist = new MQBAdaptationOption(Translate.GetString("codingDB_opt_DynamicLightAssist"), "BIT:2:2=0,2:1=1,2:0=0");
		MQBAdaptationOption opt5Q0_AdaptiveHeadlightRangeControl = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AdaptiveHeadlightRangeControl"), "BIT:2:2=0,2:1=1,2:0=1");
		MQBAdaptationOption opt5Q0_MatrixBeam = new MQBAdaptationOption(Translate.GetString("codingDB_opt_MatrixBeam"), "BIT:2:2=1,2:1=0,2:0=0");
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_HighBeamAssistStep1_Name"), Translate.GetString("codingDB_HighBeamAssistStep1_Description"), "0600", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			try
			{
				string[] array2 = value.Substring(4).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
				for (int num = 0; num < array2.Length; num++)
				{
					string[] array3 = array2[num].Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
					int byteIdx = int.Parse(array3[0]);
					int bitIdx = int.Parse(array3[1]);
					bool bitValue = int.Parse(array3[2]) == 1;
					BitHelpers.SwitchBitInByte(array, byteIdx, bitIdx, bitValue);
				}
			}
			catch (Exception)
			{
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			codingItem.Options.Clear();
			if (codingItem.CheckDevice("3Q*980654") || codingItem.CheckDevice("3Q*980653"))
			{
				codingItem.Options.Add(opt3Q0_NoLightAssist);
				codingItem.Options.Add(opt3Q0_HighBeamAssist);
				codingItem.Options.Add(opt3Q0_DynamicLightAssist);
				codingItem.Options.Add(opt3Q0_AdaptiveHeadlightRangeControl);
				codingItem.Options.Add(opt3Q0_MatrixBeam);
			}
			else if (codingItem.CheckDevice("5Q0980653"))
			{
				codingItem.Options.Add(opt5Q0_NoLightAssist);
				codingItem.Options.Add(opt5Q0_HighBeamAssist);
				codingItem.Options.Add(opt5Q0_DynamicLightAssist);
				codingItem.Options.Add(opt5Q0_AdaptiveHeadlightRangeControl);
				codingItem.Options.Add(opt5Q0_MatrixBeam);
			}
			else
			{
				if (!codingItem.CheckDevice("2Q*980653"))
				{
					return MQBAdaptationTemplate.UNSUPPORTED_TITLE;
				}
				codingItem.Options.Add(opt2Q0_NoLightAssist);
				codingItem.Options.Add(opt2Q0_HighBeamAssist);
				codingItem.Options.Add(opt2Q0_DynamicLightAssist);
				codingItem.Options.Add(opt2Q0_AdaptiveHeadlightRangeControl);
				codingItem.Options.Add(opt2Q0_MatrixBeam);
			}
			return codingItem.ConvertRawDataToOptionType(data);
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			InnerDescription = Translate.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_InnerDescription"),
			PostWriteCommands = "14FFFFFF;ATSH757;ATCRA7C1;1003;14FFFFFF;1102;1003;14FFFFFF;1102;ATSH74F;ATCRA7B9"
		};
	}

	public static ICodingContainer MQB_09_HighBeamAssistStep2()
	{
		MQBAdaptationOption opt_old_Basis = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Basis"), "BIT:2:2=0;2:1=0;2:0=0");
		MQBAdaptationOption opt_old_BasisFLA = new MQBAdaptationOption(Translate.GetString("codingDB_opt_BasisFla"), "BIT:2:2=0;2:1=0;2:0=1");
		MQBAdaptationOption opt_old_AfsBcmFernlicht = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsBcmFernlicht"), "BIT:2:2=0;2:1=1;2:0=0");
		MQBAdaptationOption opt_old_AfsFlaBcmFernlicht = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFlaBcmFernlicht"), "BIT:2:2=0;2:1=1;2:0=1");
		MQBAdaptationOption opt_old_AfsFernlichtUeberAfs = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFernlichtUeberAfs"), "BIT:2:2=1;2:1=0;2:0=0");
		MQBAdaptationOption opt_old_AfsFlaFernlichtUeberAfs = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFlaFernlichtUeberAfs"), "BIT:2:2=1;2:1=0;2:0=1");
		MQBAdaptationOption opt_old_AfsFlaFernlichtGlwMdf = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFlaFernlichtGlwMdf"), "BIT:2:2=1;2:1=1;2:0=0");
		MQBAdaptationOption opt_new_Basis = new MQBAdaptationOption(Translate.GetString("codingDB_opt_Basis"), "BIT:0:2=0;0:1=0;0:0=0");
		MQBAdaptationOption opt_new_BasisFLA = new MQBAdaptationOption(Translate.GetString("codingDB_opt_BasisFla"), "BIT:0:2=0;0:1=0;0:0=1");
		MQBAdaptationOption opt_new_AfsBcmFernlicht = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsBcmFernlicht"), "BIT:0:2=0;0:1=1;0:0=0");
		MQBAdaptationOption opt_new_AfsFlaBcmFernlicht = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFlaBcmFernlicht"), "BIT:0:2=0;0:1=1;0:0=1");
		MQBAdaptationOption opt_new_AfsFernlichtUeberAfs = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFernlichtUeberAfs"), "BIT:0:2=1;0:1=0;0:0=0");
		MQBAdaptationOption opt_new_AfsFlaFernlichtUeberAfs = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFlaFernlichtUeberAfs"), "BIT:0:2=1;0:1=0;0:0=1");
		MQBAdaptationOption opt_new_AfsFlaFernlichtGlwMdf = new MQBAdaptationOption(Translate.GetString("codingDB_opt_AfsFlaFernlichtGlwMdf"), "BIT:0:2=1;0:1=1;0:0=0");
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0600", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			try
			{
				string[] array2 = value.Substring(4).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
				for (int num = 0; num < array2.Length; num++)
				{
					string[] array3 = array2[num].Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
					int byteIdx = int.Parse(array3[0]);
					int bitIdx = int.Parse(array3[1]);
					bool bitValue = int.Parse(array3[2]) == 1;
					BitHelpers.SwitchBitInByte(array, byteIdx, bitIdx, bitValue);
				}
			}
			catch (Exception)
			{
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding coding) =>
		{
			coding.Options.Clear();
			coding.Options.Add(opt_old_Basis);
			coding.Options.Add(opt_old_BasisFLA);
			coding.Options.Add(opt_old_AfsBcmFernlicht);
			coding.Options.Add(opt_old_AfsFlaBcmFernlicht);
			coding.Options.Add(opt_old_AfsFernlichtUeberAfs);
			coding.Options.Add(opt_old_AfsFlaFernlichtUeberAfs);
			coding.Options.Add(opt_old_AfsFlaFernlichtGlwMdf);
			return coding.ConvertRawDataToOptionType(data);
		});
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A60", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			try
			{
				string[] array2 = value.Substring(4).Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
				for (int num = 0; num < array2.Length; num++)
				{
					string[] array3 = array2[num].Split(new char[2] { ':', '=' }, StringSplitOptions.RemoveEmptyEntries);
					int byteIdx = int.Parse(array3[0]);
					int bitIdx = int.Parse(array3[1]);
					bool bitValue = int.Parse(array3[2]) == 1;
					BitHelpers.SwitchBitInByte(array, byteIdx, bitIdx, bitValue);
				}
			}
			catch (Exception)
			{
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding coding) =>
		{
			coding.Options.Clear();
			coding.Options.Add(opt_new_Basis);
			coding.Options.Add(opt_new_BasisFLA);
			coding.Options.Add(opt_new_AfsBcmFernlicht);
			coding.Options.Add(opt_new_AfsFlaBcmFernlicht);
			coding.Options.Add(opt_new_AfsFernlichtUeberAfs);
			coding.Options.Add(opt_new_AfsFlaFernlichtUeberAfs);
			coding.Options.Add(opt_new_AfsFlaFernlichtGlwMdf);
			return coding.ConvertRawDataToOptionType(data);
		});
		return new MQBAlternativeCoding(CodingGroup.Assistance, Translate.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_Name"), Translate.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_Description"), VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			InnerDescription = Translate.GetString("codingDB_FernlichtAssistentErweiterteFernlichtassistent_InnerDescription"),
			PostWriteCommands = "ATSH773;ATCRA7DD;1003;1102;ATSH70E;ATCRA778"
		};
	}

	public static ICodingContainer MQB_09_HighBeamAssistantMenu()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A60", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0C", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Assistance, Translate.GetString("codingDB_HighBeamAssistStep3_Name"), "", VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			PostWriteCommands = "ATSH773;ATCRA7DD;1003;1102;ATSH70E;ATCRA778"
		};
	}

	public static MQBEasyCodingItem MQB_13_OvertakingRightPrevention()
	{
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_OvertakingFromTheRightPreventionWhenUsingAcc_Name"), Translate.GetString("codingDB_OvertakingFromTheRightPreventionWhenUsingAcc_Description"), "0600", "757", "7C1", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_17_RoadSignDetectionCamera_5Q0()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 2, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "0600", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (!codingItem.CheckDevice("5Q0980653"))
			{
				throw new WrongDeviceException("A5 device not supported", ExceptionConsequences.Halt);
			}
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
		new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "3B66", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (!codingItem.CheckDevice("5Q0980653"))
			{
				throw new WrongDeviceException("A5 device not supported", ExceptionConsequences.Halt);
			}
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "3B6B", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (!codingItem.CheckDevice("5Q0980653"))
			{
				throw new WrongDeviceException("A5 device not supported", ExceptionConsequences.Halt);
			}
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 39;
			}
			else
			{
				array[0] = 0;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 30, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 30, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 30, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 30, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Assistance, "5F adapt", "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 33, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 33, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding(CodingGroup.Assistance, "5F adapt", "", "773", "7DD", "", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "3B63", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 0;
			}
			else
			{
				array[0] = 1;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_ActivateRoadSignRecognitionSystemForCamera5Q0980653_Name"), Translate.GetString("codingDB_ActivateRoadSignRecognitionSystemForCamera5Q0980653_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem3)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_17_RoadSignDetectionCamera_3Q0_980_654_Navi()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 2, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "0600", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 16, 4, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 16, 4, bitValue: false);
				}
			}
			else
			{
				if (!codingItem.CheckDevice("2Q*980653"))
				{
					throw new WrongDeviceException("A5 device not supported", ExceptionConsequences.Halt);
				}
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: false);
				}
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 30, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 30, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 30, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 30, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Assistance, "5F adapt", "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 33, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 33, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding(CodingGroup.Assistance, "5F adapt", "", "773", "7DD", "", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "3B63", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 0;
			}
			else
			{
				array[0] = 1;
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_ActivateRoadSignRecognitionSystemCameraNavigationSystem_Name"), Translate.GetString("codingDB_ActivateRoadSignRecognitionSystemCameraNavigationSystem_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem3)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_17_RoadSignDetectionCamera_3Q0_980_654_NoNavi()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 2, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "0600", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 16, 4, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 10, 0, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 10, 1, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 16, 4, bitValue: false);
				}
			}
			else
			{
				if (!codingItem.CheckDevice("2Q*980653"))
				{
					throw new WrongDeviceException("A5 device not supported", ExceptionConsequences.Halt);
				}
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 12, 4, bitValue: false);
				}
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: false);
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
					BitHelpers.SwitchBitInByte(array, 30, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 30, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 30, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 30, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 30, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 30, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Assistance, "5F adapt", "", "773", "7DD", "", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 33, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 33, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 33, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding(CodingGroup.Assistance, "5F adapt", "", "773", "7DD", "", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem(CodingGroup.Assistance, "", "", "3B63", "74F", "7B9", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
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
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_ActivateRoadSignRecognitionSystemUseOnlyCameraNoNavigationSystemInstalled_Name"), Translate.GetString("codingDB_ActivateRoadSignRecognitionSystemUseOnlyCameraNoNavigationSystemInstalled_Description"), false, mQBEasyCodingItem2, mQBEasyCodingItem, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem3)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_LaneAssist_3Q0980654()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "17", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 11, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 11, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 coding", "", "0600", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					if (array.All((byte b2) => b2 == 0))
					{
						byte[] array2 = BitHelpers.ConvertHexToBytesX("0003070600000401002200448050A10098000E200040");
						Array.Copy(array2, array, array2.Length);
					}
					BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			string result = (codingItem.CheckDevice("3Q*980654") ? (BitHelpers.GetBit_0_7(data[16], 7) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.DisableOption.Title);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 adaptation", "", "09A1", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			string result = (codingItem.CheckDevice("3Q*980654") ? (((BitHelpers.GetBit_0_7(data[0], 7) && !BitHelpers.GetBit_0_7(data[0], 6)) || (!BitHelpers.GetBit_0_7(data[0], 7) && BitHelpers.GetBit_0_7(data[0], 6))) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.DisableOption.Title);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 adaptation", "", "09A3", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => codingItem.CheckDevice("3Q*980654") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 adaptation", "", "09A4", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => codingItem.CheckDevice("3Q*980654") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem6 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 adaptation", "", "097E", "74F", "7B9", "20103", "3Q*980654", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => codingItem.CheckDevice("3Q*980654") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem7 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "44 LC", "", "0600", "712", "77C", "19249", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("909144"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				}
			}
			else if (codingItem.CheckDevice("9*143"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("909144"))
			{
				if (BitHelpers.GetBit_0_7(data[0], 4))
				{
					return MQBAdaptationTemplate.EnableOption.Title;
				}
				return MQBAdaptationTemplate.DisableOption.Title;
			}
			string result = ((codingItem.CheckDevice("909143") || codingItem.CheckDevice("9*143")) ? (BitHelpers.GetBit_0_7(data[3], 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.UNSUPPORTED_TITLE);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 25, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 25, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("773", "7DD", "20103", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("773", "7DD", "20103", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem8 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "Park assist 2 patch for lane assist activation", "", "0600", "70A", "774", "71679", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("298"))
			{
				byte[] array = new byte[data.Length];
				Array.Copy(data, 0, array, 0, data.Length);
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: false);
				}
				return array;
			}
			throw new WrongDeviceException("Expected device: 298, but Device=" + codingItem.Device + ", ECU=" + codingItem.ECU, ExceptionConsequences.SkipIgnore);
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			string result = (codingItem.CheckDevice("298") ? (BitHelpers.GetBit_0_7(data[3], 5) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.EnableOption.Title);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		mQBEasyCodingItem8.SkipOnWrongDevice = true;
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_LaneAssistActivationCamera3Q03Qd_Name"), Translate.GetString("codingDB_LaneAssistActivationCamera3Q03Qd_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem5, mQBEasyCodingItem6, mQBEasyCodingItem7, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem8)
		{
			RequiresPro = true
		};
	}

	public static MQBEasyCodingItem MQB_13_ActiveCruiseControlAlgorythmSelection()
	{
		return new MQBEasyCodingItem(CodingGroup.Assistance, Translate.GetString("codingDB_ActiveCruiseControlModeDependingOnDriveMode_Name"), Translate.GetString("codingDB_ActiveCruiseControlModeDependingOnDriveMode_Description"), "0600", "757", "7C1", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 7, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_LaneAssist_2Q0980654()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "A5", "", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			if (coding.CheckDevice("2Q*98065*"))
			{
				byte[] array = new byte[data.Length];
				Array.Copy(data, 0, array, 0, data.Length);
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 0, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 3, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 17, 0, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 17, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 2, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 1, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 17, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 5, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 8, 5, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 9, 1, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 9, 0, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 9, 2, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 9, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 2, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 1, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 17, 5, bitValue: false);
				}
				return array;
			}
			throw new WrongDeviceException("Expected device: 2Q*98065*", ExceptionConsequences.Halt);
		});
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[25] = 13;
			}
			else
			{
				array[25] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[25] = 67;
			}
			else
			{
				array[25] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.Multimedia, "", "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB3 = new MQBAlternativeContainerFor5FMIB25("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB4 = new MQBAlternativeContainerFor5FMIB3("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding(CodingGroup.Multimedia, "", "", "773", "7DD", "20103", mQBAlternativeContainerFor5FMIB3, mQBAlternativeContainerFor5FMIB4);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 11, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 11, 1, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0600", "44", "19249", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_LaneAssistActivationForNewCamera2Q0980653_Name"), Translate.GetString("codingDB_LaneAssistActivationForNewCamera2Q0980653_Description"), false, mQBEasyCodingItem, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem2, mQBEasyCodingItem3)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_LaneAssist_5Q0980653()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "17", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 11, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 11, 1, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "A5 coding", "", "0600", "74F", "7B9", "20103", "5Q*98065*", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("5Q*98065*"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			string result = (codingItem.CheckDevice("5Q*98065*") ? (BitHelpers.GetBit_0_7(data[0], 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.UNSUPPORTED_TITLE);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0544", "A5", "20103", "5Q*98065*", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("5Q*98065*"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0543", "A5", "20103", "5Q*98065*", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("5Q*98065*"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[0] = 3;
				}
				else
				{
					array[0] = 0;
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem("0541", "A5", "20103", "5Q*98065*", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("5Q*98065*"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[0] = 3;
				}
				else
				{
					array[0] = 0;
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem6 = new MQBEasyCodingItem("3BB2", "A5", "20103", "5Q*98065*", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("5Q*98065*"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[0] = 2;
				}
				else
				{
					array[0] = 0;
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem7 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "44 LC", "", "0600", "712", "77C", "19249", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("909144"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				}
			}
			else if (codingItem.CheckDevice("9*143"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				}
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("909144"))
			{
				if (BitHelpers.GetBit_0_7(data[0], 4))
				{
					return MQBAdaptationTemplate.EnableOption.Title;
				}
				return MQBAdaptationTemplate.DisableOption.Title;
			}
			string result = ((codingItem.CheckDevice("909143") || codingItem.CheckDevice("9*143")) ? (BitHelpers.GetBit_0_7(data[3], 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.DisableOption.Title);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1D", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 25, 6, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 25, 6, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 25, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("773", "7DD", "20103", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3C", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1B", "20103", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("773", "7DD", "20103", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem8 = new MQBEasyCodingItem(CodingGroup.SoundsAndAlarms, "Park assist 2 patch for lane assist activation", "", "0600", "70A", "774", "71679", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			if (codingItem.CheckDevice("298"))
			{
				byte[] array = new byte[data.Length];
				Array.Copy(data, 0, array, 0, data.Length);
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: false);
				}
				return array;
			}
			throw new WrongDeviceException("Expected device: 298, but Device=" + codingItem.Device + ", ECU=" + codingItem.ECU, ExceptionConsequences.SkipIgnore);
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			string result = (codingItem.CheckDevice("298") ? (BitHelpers.GetBit_0_7(data[3], 5) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title) : MQBAdaptationTemplate.EnableOption.Title);
			return result;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		mQBEasyCodingItem8.SkipOnWrongDevice = true;
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_LaneAssistActivationCamera5Q0_Name"), Translate.GetString("codingDB_LaneAssistActivationCamera5Q0_Description"), false, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem5, mQBEasyCodingItem6, mQBEasyCodingItem, mQBEasyCodingItem7, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem8)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer EmergencyAssist()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "13", "20103", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 3, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "A5", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.CheckDevice("3Q*980654"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 16, 3, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 16, 3, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: true);
				}
			}
			else
			{
				if (!codingItem.CheckDevice("2Q*980653"))
				{
					throw new WrongDeviceException("A5 device not supported", ExceptionConsequences.Halt);
				}
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 10, 5, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 10, 4, bitValue: false);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 10, 6, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 10, 5, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 10, 4, bitValue: false);
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0600", "03", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 29, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 29, 5, bitValue: false);
			}
			return array;
		})
		{
			PostWriteCommands = "1102"
		};
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("09B6", "03", "37483", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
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
		})
		{
			PostWriteCommands = "1102"
		};
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A5E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit);
		return new MQBMultipleCoding(CodingGroup.Assistance, Translate.GetString("codingDB_EmergencyAssist_Name"), Translate.GetString("codingDB_EmergencyAssist_Description"), false, mQBEasyCodingItem2, mQBEasyCodingItem, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBAlternativeCoding)
		{
			InnerDescription = Translate.GetString("codingDB_EmergencyAssist_InnerDescription"),
			RequiresPro = true
		};
	}
}
