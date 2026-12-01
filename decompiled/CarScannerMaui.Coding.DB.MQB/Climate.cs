using System;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class Climate
{
	public static MQBEasyCodingItem MQB_08_BlowerDisplayInAuto()
	{
		return new MQBEasyCodingItem(CodingGroup.Climate, Translate.GetString("codingDB_DisplayBlowerFanSpeedInAutoMode_Name"), "", "0600", "746", "7B0", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 11, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 11, 6, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static ICodingContainer MQB_08_AutomaticWheelHeat2021PatchOnly()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "08", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: false);
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: true);
			}
			return array;
		});
		mQBEasyCodingItem.PostWriteCommands = "1102";
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("6031", "19", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			}
			return array;
		});
		mQBEasyCodingItem2.PostWriteCommands = "1102";
		return new MQBMultipleCoding(CodingGroup.Climate, Translate.GetString("codingDB_AutomaticDriveWheelHeater_Name") + ": " + Translate.GetString("codingDB_AutomaticDriveWheelHeater_2021Patch"), "Experimental function!", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_AutomaticDriveWheelHeater2021My_Description")
		};
	}

	public static MQBEasyCodingItem MQB_08_AutomaticWheelHeat()
	{
		MQBAdaptationOption option_off = new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title, "00");
		MQBAdaptationOption option_inside_temp = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + Translate.GetString("codingDB_UsingCabinTemperature_Name"), "01");
		MQBAdaptationOption option_outside_temp = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + Translate.GetString("codingDB_UsingOutdoorTemperature_Name"), "02");
		return new MQBEasyCodingItem(CodingGroup.Climate, Translate.GetString("codingDB_AutomaticDriveWheelHeater_Name"), "", "0600", "746", "7B0", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == option_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 13, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 13, 3, bitValue: false);
			}
			else if (value == option_inside_temp.Value)
			{
				BitHelpers.SwitchBitInByte(array, 13, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 13, 3, bitValue: false);
			}
			else if (value == option_outside_temp.Value)
			{
				BitHelpers.SwitchBitInByte(array, 13, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 13, 3, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (BitHelpers.GetBit_0_7(data[13], 2) && !BitHelpers.GetBit_0_7(data[13], 3))
			{
				return option_inside_temp.Title;
			}
			if (!BitHelpers.GetBit_0_7(data[13], 2) && BitHelpers.GetBit_0_7(data[13], 3))
			{
				return option_outside_temp.Title;
			}
			return (!BitHelpers.GetBit_0_7(data[13], 2) && !BitHelpers.GetBit_0_7(data[13], 3)) ? option_off.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		}, option_off, option_inside_temp, option_outside_temp);
	}

	internal static ICodingContainer FlapAdaptations()
	{
		return new MQBSimpleOperationWith0102StatusCheck(Translate.GetString("codingDB_VentilationFlapsAdaptation_Name"), "", "", "08", "3101034D040000", "3102034D", "", PasswordVisible: false)
		{
			Group = CodingGroup.Climate
		};
	}

	public static ICodingContainer WindshieldHeaterAutoOnThreshold()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D06", "31347", 8, 1, 0.5, -50.0);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_WindscreenHeaterAutoThreshold"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}
}
