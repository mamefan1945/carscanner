using System;
using System.Globalization;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Brakes
{
	public static MQBEasyCodingItem MQB_03_ESCMenu()
	{
		return new MQBEasyCodingItem(CodingGroup.Brakes, Translate.GetString("codingDB_EscOffMenu_Name"), Translate.GetString("codingDB_EscOffMenu_Description"), "0600", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte b2 = byte.Parse(value, NumberStyles.HexNumber);
			int num = array[29];
			num &= 0xF0;
			num |= b2;
			array[29] = (byte)num;
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			byte b2 = data[29];
			return (byte)(b2 & 0xF) switch
			{
				1 => "No menu", 
				2 => "ESC On/ASR Off", 
				3 => "ESC On/ESC Sport", 
				4 => "ESC On/ESC Off", 
				5 => "ESC On/ASR Off/ESC Off", 
				6 => "ESC On/ESC Sport/ESC Off", 
				7 => "ESC On/ASR Off/ESC Off", 
				8 => "ESC On/ESC Sport/ESC Off", 
				9 => "ESC On/ASR Off/ESC Sport", 
				10 => "ESC On/ASR Off/ESC Sport", 
				_ => MQBAdaptationTemplate.UNKNOWN_TITLE, 
			};
		}, new MQBAdaptationOption("No menu", 1.ToString("X2")), new MQBAdaptationOption("ESC On/ASR Off", 2.ToString("X2")), new MQBAdaptationOption("ESC On/ESC Sport", 3.ToString("X2")), new MQBAdaptationOption("ESC On/ESC Off", 4.ToString("X2")), new MQBAdaptationOption("ESC On/ASR Off/ESC Off", 5.ToString("X2")), new MQBAdaptationOption("ESC On/ESC Sport/ESC Off", 6.ToString("X2")), new MQBAdaptationOption("ESC On/ASR Off/ESC Off", 7.ToString("X2")), new MQBAdaptationOption("ESC On/ESC Sport/ESC Off", 8.ToString("X2")), new MQBAdaptationOption("ESC On/ASR Off/ESC Sport", 9.ToString("X2")), new MQBAdaptationOption("ESC On/ASR Off/ESC Sport", 10.ToString("X2")))
		{
			RequiresPro = true
		};
	}

	public static MQBEasyCodingItem MQB_03_HillHoldControlActivation()
	{
		return new MQBEasyCodingItem(CodingGroup.Brakes, Translate.GetString("codingDB_HillHoldControlActivation_Name"), Translate.GetString("codingDB_HillHoldControlActivation_Description"), "0600", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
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
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static ICodingContainer MQB_03_XDS_Activation()
	{
		MQBAdaptationOption off_option = new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title, "00");
		MQBAdaptationOption on1_option = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (engine power <=110 kW/147 hp)", "01");
		MQBAdaptationOption on2_option = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (engine power 110-155 kW/150-210 hp)", "10");
		MQBAdaptationOption on3_option = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (engine power >=162 kW/220 hp)", "11");
		return new MQBEasyCodingItem(CodingGroup.Brakes, Translate.GetString("codingDB_XdsExpandedElectronicDifferentialSystemActivation_Name"), Translate.GetString("codingDB_XdsExpandedElectronicDifferentialSystemActivation_Description"), "0600", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == off_option.Value)
			{
				BitHelpers.SwitchBitInByte(array, 23, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 23, 2, bitValue: false);
			}
			else if (value == on1_option.Value)
			{
				BitHelpers.SwitchBitInByte(array, 23, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 23, 2, bitValue: false);
			}
			else if (value == on2_option.Value)
			{
				BitHelpers.SwitchBitInByte(array, 23, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 23, 2, bitValue: true);
			}
			else if (value == on3_option.Value)
			{
				BitHelpers.SwitchBitInByte(array, 23, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 23, 2, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[23], 1) && !BitHelpers.GetBit_0_7(data[23], 2))
			{
				return off_option.Title;
			}
			if (BitHelpers.GetBit_0_7(data[23], 1) && !BitHelpers.GetBit_0_7(data[23], 2))
			{
				return on1_option.Title;
			}
			if (!BitHelpers.GetBit_0_7(data[23], 1) && BitHelpers.GetBit_0_7(data[23], 2))
			{
				return on2_option.Title;
			}
			return (BitHelpers.GetBit_0_7(data[23], 1) && BitHelpers.GetBit_0_7(data[23], 2)) ? on3_option.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		}, off_option, on1_option, on2_option, on3_option);
	}

	public static ICodingContainer MQB_ForceEnableAutoHoldWithoutButtonControl()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "03", "24990", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 8, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 19, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 23, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 8, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 19, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 23, 0, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0E18", "03", "24990", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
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
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0E17", "03", "24990", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 2;
			}
			else
			{
				array[0] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0E14", "03", "24990", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[1] = 0;
			}
			else
			{
				array[1] = 7;
			}
			return array;
		});
		MQBMultipleCoding mQBMultipleCoding = new MQBMultipleCoding(CodingGroup.Brakes, "Autohold activation for cars WITHOUT Autohold button", "Compatibility depends on your ABS/ESC control unit. Don't use this if you already have Autohold!", false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4);
		TranslationItem item = new TranslationItem("ru", "Активация Autohold для автомобилей БЕЗ кнопки Autohold", "Совместимость зависит от вашего блока ABS/ESC. НИКОГДА не используйте этот пункт, если у вас уже есть функция Autohold!");
		mQBMultipleCoding.Translations.Add(item);
		return mQBMultipleCoding;
	}

	public static ICodingContainer BrakePressureSensorBasicAdaptation()
	{
		return new MQBSimpleOperationWith0102StatusCheck("Brake pressure sensor basic setting", "", "", "03", "3101040A", "3102040A", "40168", PasswordVisible: true)
		{
			Translations = 
			{
				new TranslationItem("ru", "Базовая установка датчика давления в тормозной системе")
			},
			Group = CodingGroup.Brakes
		};
	}
}
