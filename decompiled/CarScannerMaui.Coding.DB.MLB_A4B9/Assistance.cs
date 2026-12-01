using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MLB_A4B9;

internal static class Assistance
{
	public static ICodingContainer HighBeamAssistance()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "A5", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 21, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 21, 5, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "09", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Assistance, "High beam assistance activation", "Requires assistance camera", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer LaneAssist()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "A5", "20103", "8W*", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 12, 3, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "17", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 6, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0600", "09", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 35, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 35, 0, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0600", "44", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (coding2.ComponentSystem.Contains("EPS_MLBEVO_ZF"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
				}
			}
			else if (coding2.ComponentSystem.Contains("EPS_MLBEVO2BS"))
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				}
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem("0B3C", "5F", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[4] = 5;
			}
			else
			{
				array[4] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem6 = new MQBEasyCodingItem("0B3D", "5F", "", "", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[25] = 25;
			}
			else
			{
				array[25] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem7 = new MQBEasyCodingItem("09A4", "A5", "20103", "8W*", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem8 = new MQBEasyCodingItem("3BB2", "A5", "20103", "8W*", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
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
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem9 = new MQBEasyCodingItem("09A2", "A5", "20103", "8W*", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem10 = new MQBEasyCodingItem("09A1", "A5", "20103", "8W*", (byte[] data, string value, MQBEasyCodingItem coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 6, bitValue: false);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.Assistance, "Lane assist: activation", "Requires assistance camera installed", false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem7, mQBEasyCodingItem3, mQBEasyCodingItem8, mQBEasyCodingItem4, mQBEasyCodingItem9, mQBEasyCodingItem5, mQBEasyCodingItem6, mQBEasyCodingItem10)
		{
			Translations = 
			{
				new TranslationItem("ru", "Lane assist: активация ассистента удержания в полосе", "Требуется наличие камеры ассистентов")
			}
		};
	}
}
