using System;
using System.Globalization;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class TPMS
{
	public static ICodingContainer MQB_DisableDirectTPMSSystem()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("04A3", "19", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
			}
			return array;
		});
		mQBEasyCodingItem.PostWriteCommands = "1102";
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "17", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 11, 2, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 11, 2, bitValue: true);
			}
			return array;
		});
		return new MQBMultipleCoding(CodingGroup.TPMS, Translate.GetString("codingDB_DisableDirectTpmsSystem_Name"), Translate.GetString("codingDB_DisableDirectTpmsSystem_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_DisableDirectTpmsSystem_InnerDescription")
		};
	}

	public static ICodingContainer MQB_TPMS_Indirect_PatchForParkAssist()
	{
		return new MQBEasyCodingItem(CodingGroup.TPMS, Translate.GetString("codingDB_IndirectTpmsSystemActivationPatchForParkingAssistParkPilot_Name"), Translate.GetString("codingDB_IndirectTpmsSystemActivationPatchForParkingAssistParkPilot_Description"), "0600", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 27, 6, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 27, 6, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
	}

	public static ICodingContainer MQB_TPMS_Indirect()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.Brakes, "03", "", "0600", "713", "77D", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 27, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 27, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 28, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 27, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 27, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 28, 7, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.Brakes, "17", "", "0600", "714", "77E", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					array[7] = 65;
				}
				else
				{
					array[7] = 0;
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("773", "7DD", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[11] = 5;
			}
			else
			{
				array[11] = 4;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (codingItem.IsMIB3())
			{
				if (value == MQBAdaptationTemplate.EnableOption.Value)
				{
					BitHelpers.SwitchBitInByte(array, 11, 7, bitValue: true);
					BitHelpers.SwitchBitInByte(array, 11, 5, bitValue: true);
				}
				else
				{
					BitHelpers.SwitchBitInByte(array, 11, 7, bitValue: false);
					BitHelpers.SwitchBitInByte(array, 11, 5, bitValue: false);
				}
			}
			else if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[11] = 5;
			}
			else
			{
				array[11] = 4;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("773", "7DD", mQBAlternativeContainer3, mQBAlternativeContainer4);
		return new MQBMultipleCoding(CodingGroup.TPMS, Translate.GetString("codingDB_IndirectTpmsSystemActivation_Name"), Translate.GetString("codingDB_IndirectTpmsSystemActivation_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBAlternativeCoding, mQBAlternativeCoding2);
	}

	public static ICodingContainer TPMSDisplayInMMI()
	{
		MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (Data bus: powertrain)", "05", new TranslationItem("ru", MQBAdaptationTemplate.EnableOption.Title + " (шина данных: ходовая часть)"));
		MQBAdaptationOption mQBAdaptationOption2 = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (Data bus: CAN extended)", "0D", new TranslationItem("ru", MQBAdaptationTemplate.EnableOption.Title + " (шина данных: CAN Extended)"));
		MQBAdaptationOption mQBAdaptationOption3 = new MQBAdaptationOption(MQBAdaptationTemplate.EnableOption.Title + " (Data bus: suspension)", "11", new TranslationItem("ru", MQBAdaptationTemplate.EnableOption.Title + " (шина данных: подвеска)"));
		MQBAlternativeContainer item = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte b2 = byte.Parse(value, NumberStyles.HexNumber);
			array[7] = b2;
			return array;
		}, null);
		MQBAlternativeContainer item2 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte b2 = byte.Parse(value, NumberStyles.HexNumber);
			if (codingItem.IsMIB3())
			{
				switch (b2)
				{
				case 5:
					b2 = 65;
					break;
				case 13:
					b2 = 67;
					break;
				case 17:
					b2 = 68;
					break;
				}
			}
			array[7] = b2;
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.TPMS, Translate.GetString("codingDB_TpmsMenuInMultimediaSystem_Name"), "", "773", "7DD", "", MQBAdaptationTemplate.DisableOption, mQBAdaptationOption, mQBAdaptationOption2, mQBAdaptationOption3)
		{
			Alternatives = { item, item2 },
			InnerDescription = Translate.GetString("codingDB_TpmsMenuInMultimediaSystem_InnerDescription")
		};
	}
}
