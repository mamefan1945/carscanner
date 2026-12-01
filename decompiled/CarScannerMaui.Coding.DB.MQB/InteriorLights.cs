using System;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class InteriorLights
{
	public static ICodingContainer SmoothButtonsLight()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A64", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D03", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_SmoothTurnOnButtonsLight_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer MQB_09_AmbientLight30Colors_Alt_DashMMI()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list1-10", "", "0A28", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[30]
			{
				127, 0, 0, 187, 3, 33, 243, 0, 40, 254,
				30, 30, 254, 64, 0, 254, 101, 30, 254, 131,
				30, 254, 161, 30, 254, 189, 30, 254, 254, 30
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list2-11-30", "", "0586", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[60]
			{
				190, 255, 30, 100, 255, 30, 30, 255, 30, 15,
				228, 15, 0, 204, 0, 32, 178, 170, 35, 205,
				195, 15, 216, 224, 0, 255, 255, 1, 192, 255,
				30, 160, 255, 30, 130, 255, 30, 100, 255, 30,
				30, 255, 100, 30, 255, 130, 30, 255, 175, 203,
				255, 175, 226, 243, 217, 221, 235, 3, 0, 0
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_AmbientLightColorSelection30ColorsAlternativeColorSetDashboardAndMultimediaSystem_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = "Based on: www.drive2.com/l/554598613926281295",
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_09_AmbientLight30Colors_Alt_Doors()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list1-10-lin", "", "0B3F", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[30]
			{
				58, 244, 4, 29, 254, 153, 254, 9, 2, 201,
				30, 3, 224, 52, 5, 174, 73, 6, 215, 136,
				3, 254, 200, 0, 254, 230, 0, 254, 255, 25
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list2-11-30-lin", "", "0587", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[60]
			{
				191, 254, 24, 100, 254, 20, 30, 247, 10, 254,
				9, 2, 58, 245, 4, 32, 178, 170, 254, 9,
				2, 15, 215, 224, 0, 254, 254, 29, 254, 153,
				19, 204, 185, 58, 246, 4, 0, 110, 253, 0,
				40, 253, 70, 120, 205, 106, 141, 182, 175, 200,
				209, 175, 237, 179, 120, 230, 71, 1, 110, 253
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_AmbientLightColorSelection30ColorsAlternativeColorSetDoorsLights_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			RequiresPro = false,
			InnerDescription = "Based on: www.drive2.com/l/554598613926281295"
		};
	}

	public static ICodingContainer MQB_09_AmbientLight30ColorsVar2_DashMMI()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list1-10", "", "0A28", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[30]
			{
				155, 46, 255, 116, 32, 255, 0, 5, 255, 14,
				105, 255, 0, 129, 255, 0, 145, 255, 0, 170,
				255, 0, 193, 255, 0, 219, 255, 0, 255, 253
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list2-11-30", "", "0586", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[60]
			{
				0, 255, 225, 0, 255, 201, 0, 255, 144, 0,
				255, 0, 93, 255, 0, 150, 255, 0, 206, 255,
				0, 232, 235, 0, 255, 239, 0, 255, 233, 0,
				255, 200, 0, 255, 180, 0, 255, 161, 0, 255,
				142, 0, 255, 116, 15, 255, 90, 18, 255, 10,
				0, 255, 19, 82, 253, 255, 238, 255, 255, 255
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_AmbientLightColorSelection30ColorsDashboardAndMultimediaSystem_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_09_AmbientLight30ColorsVar2_Doors()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list1-10-lin", "", "0B3F", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[30]
			{
				160, 109, 255, 85, 88, 235, 0, 50, 255, 35,
				190, 245, 45, 235, 224, 161, 245, 183, 15, 255,
				137, 23, 255, 108, 20, 255, 83, 15, 255, 71
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list2-11-30-lin", "", "0587", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[60]
			{
				18, 255, 70, 15, 255, 37, 12, 255, 19, 11,
				255, 10, 45, 255, 0, 72, 255, 0, 120, 255,
				0, 151, 255, 0, 174, 255, 0, 192, 255, 0,
				225, 255, 0, 255, 236, 1, 255, 191, 6, 255,
				156, 9, 250, 133, 9, 255, 90, 9, 255, 0,
				0, 245, 35, 14, 150, 235, 36, 120, 255, 70
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_AmbientLightColorSelection30ColorsDoorsLights_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MQB_09_AmbientLight10Colors_DashboardAndMMI()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list1-10", "", "0A28", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[30]
			{
				217, 221, 235, 255, 172, 5, 253, 108, 55, 242,
				0, 40, 252, 116, 240, 132, 76, 222, 0, 102,
				255, 1, 192, 255, 0, 204, 0, 182, 255, 57
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list2-11-30", "", "0586", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[60];
			for (int num = 0; num < array2.Length; num++)
			{
				array2[num] = 0;
			}
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_AmbientLightColorSelection10DefaultColorsDashboardAndMultimedia_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MQB_09_AmbientLight10Colors_Doors()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list1-10-lin", "", "0B3F", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[30]
			{
				120, 231, 71, 255, 200, 0, 173, 73, 6, 255,
				7, 2, 255, 134, 106, 106, 140, 182, 0, 110,
				254, 29, 255, 153, 58, 245, 4, 57, 132, 0
			};
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.InteriorLights, "list2-11-30-lin", "", "0587", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			byte[] array2 = new byte[60];
			for (int num = 0; num < array2.Length; num++)
			{
				array2[num] = 0;
			}
			Array.Copy(array2, 0, array, 0, array2.Length);
			return array;
		}, null, MQBAdaptationTemplate.EnableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_AmbientLightColorSelection10DefaultColorsDoorsLights_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer AmbientLightColorsList1()
	{
		return new MQBAdaptationTemplate(0, Translate.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Name"), Translate.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Description"), "31347", "", new TranslationItem[0], AdaptationValueTypes.MQBColorList, "0A28", "70E", "778", 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[0])
		{
			Group = CodingGroup.InteriorLights
		};
	}

	public static ICodingContainer AmbientLightColorsList1LIN()
	{
		return new MQBAdaptationTemplate(0, Translate.GetString("codingDB_AmbientColorsSetupDoorsColors110_Name"), Translate.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Description"), "31347", "", new TranslationItem[0], AdaptationValueTypes.MQBColorList, "0B3F", "70E", "778", 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[0])
		{
			Group = CodingGroup.InteriorLights
		};
	}

	public static ICodingContainer AmbientLightColorsList2()
	{
		return new MQBAdaptationTemplate(0, Translate.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors1130_Name"), Translate.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Description"), "31347", "", new TranslationItem[0], AdaptationValueTypes.MQBColorList, "0586", "70E", "778", 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[0])
		{
			Group = CodingGroup.InteriorLights
		};
	}

	public static ICodingContainer AmbientLightColorsList2LIN()
	{
		return new MQBAdaptationTemplate(0, Translate.GetString("codingDB_AmbientColorsSetupDoorsColors1130_Name"), Translate.GetString("codingDB_AmbientColorsSetupDashboardAndMmiColors110_Description"), "31347", "", new TranslationItem[0], AdaptationValueTypes.MQBColorList, "0587", "70E", "778", 0, 1, 1.0, 0.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[0])
		{
			Group = CodingGroup.InteriorLights
		};
	}

	public static ICodingContainer StartButtonHeartBit()
	{
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0574", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("1304", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_StartEngineButtonHeartBeatPulsatingLight_Name"), "", VagUnitHelper.GetRequestHeaderForMQBUnit("B7"), VagUnitHelper.GetResponseHeaderForMQBUnit("B7"), "20103", mQBAlternativeContainer, mQBAlternativeContainer2);
	}

	public static ICodingContainer DontTurnOnInteriorLightsWhenTailgateOpened()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "50C4", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 13, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 13, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D03", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_TurnOnInteriorLightsWhenTailgateOpened_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer MQB_AmbientColorWithDriveModeSelectionVar1()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0B3C", "", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[1] = 5;
			}
			else
			{
				array[1] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0B1B", "", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("5F", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("50C4", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 15, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 1, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("50C5", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
				array[2] = 1;
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
				array[2] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0600", "19", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 11, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 11, 7, bitValue: false);
			}
			return array;
		});
		mQBEasyCodingItem3.PostWriteCommands = "1102";
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0588", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value && data.Take(16).All((byte b2) => b2 == 1 || b2 == 0))
			{
				array[0] = 1;
				array[1] = 7;
				array[10] = 8;
				array[11] = 1;
				array[12] = 1;
				array[13] = 1;
				array[14] = 1;
				array[15] = 1;
				array[2] = 1;
				array[3] = 4;
				array[4] = 3;
				array[5] = 9;
				array[6] = 1;
				array[7] = 1;
				array[8] = 1;
				array[9] = 1;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem coding2) => MQBAdaptationTemplate.EnableOption.Title);
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem("0A28", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value && data.All((byte b2) => b2 == 0))
			{
				byte[] array2 = new byte[30]
				{
					217, 221, 235, 255, 172, 5, 253, 108, 55, 242,
					0, 40, 252, 116, 240, 132, 76, 222, 0, 102,
					255, 1, 192, 255, 0, 204, 0, 182, 255, 57
				};
				Array.Copy(array2, 0, array, 0, array2.Length);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem coding2) => MQBAdaptationTemplate.EnableOption.Title);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, string.Format(Translate.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Name"), "1"), Translate.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Description"), false, mQBAlternativeCoding, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem5)
		{
			InnerDescription = Translate.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_InnerDescription")
		};
	}

	public static ICodingContainer MQB_AmbientColorWithDriveModeSelectionVar2()
	{
		MQBAlternativeContainerFor5FMIB25 mQBAlternativeContainerFor5FMIB = new MQBAlternativeContainerFor5FMIB25("0B3C", "", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[1] = 5;
			}
			else
			{
				array[1] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainerFor5FMIB3 mQBAlternativeContainerFor5FMIB2 = new MQBAlternativeContainerFor5FMIB3("0B1B", "", (byte[] data, string value, MQBAlternativeCoding coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("5F", mQBAlternativeContainerFor5FMIB, mQBAlternativeContainerFor5FMIB2);
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("50C4", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 15, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 14, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 1, bitValue: false);
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("50C5", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: true);
				array[2] = 0;
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 4, bitValue: false);
				array[2] = 0;
			}
			return array;
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0600", "19", "", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 11, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 11, 7, bitValue: false);
			}
			return array;
		});
		mQBEasyCodingItem3.PostWriteCommands = "1102";
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0588", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value && data.Take(16).All((byte b2) => b2 == 1 || b2 == 0))
			{
				array[0] = 1;
				array[1] = 7;
				array[10] = 8;
				array[11] = 1;
				array[12] = 1;
				array[13] = 1;
				array[14] = 1;
				array[15] = 1;
				array[2] = 1;
				array[3] = 4;
				array[4] = 3;
				array[5] = 9;
				array[6] = 1;
				array[7] = 1;
				array[8] = 1;
				array[9] = 1;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem coding2) => MQBAdaptationTemplate.EnableOption.Title);
		MQBEasyCodingItem mQBEasyCodingItem5 = new MQBEasyCodingItem("0A28", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem coding1) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value && data.All((byte b2) => b2 == 0))
			{
				byte[] array2 = new byte[30]
				{
					217, 221, 235, 255, 172, 5, 253, 108, 55, 242,
					0, 40, 252, 116, 240, 132, 76, 222, 0, 102,
					255, 1, 192, 255, 0, 204, 0, 182, 255, 57
				};
				Array.Copy(array2, 0, array, 0, array2.Length);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem coding2) => MQBAdaptationTemplate.EnableOption.Title);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, string.Format(Translate.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Name"), "2"), Translate.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_Description"), false, mQBAlternativeCoding, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem5)
		{
			InnerDescription = Translate.GetString("codingDB_AmbientColorSelectionForMultimediaSystemAndDashboardColorsChangingWithDriveModeSelectionVar1_InnerDescription")
		};
	}

	public static ICodingContainer FootwellLightsInstalled()
	{
		MQBAlternativeCoding mQBAlternativeCoding = MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.AntiTheftAlarm, "Footwell light installed", "", "50C5", 0, 7, "0600", 17, 3);
		MQB_LightFunction func_off = MQB_LightFunction.FromValue("00");
		MQB_LightFunction func_footwell = MQB_LightFunction.FromValue("2B");
		MQB_LampType lamptype_4x5w = MQB_LampType.FromValue("14");
		MQB_LampType lamptype_none = MQB_LampType.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "056E", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.LampType = lamptype_4x5w;
				mQB_LightConfiguration.LightControlAB = MQB_LightConfiguration.LightControl.Always;
				mQB_LightConfiguration.DimmwertAB = 100;
				mQB_LightConfiguration.FunctionA = func_footwell;
				mQB_LightConfiguration.FehlerortMittleresByteDTC_DFCC = 2;
			}
			else
			{
				mQB_LightConfiguration.LampType = lamptype_none;
				mQB_LightConfiguration.LightControlAB = MQB_LightConfiguration.LightControl.Always;
				mQB_LightConfiguration.DimmwertAB = 0;
				mQB_LightConfiguration.FunctionA = func_off;
				mQB_LightConfiguration.FehlerortMittleresByteDTC_DFCC = 0;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.InteriorLights, Translate.GetString("codingDB_FootwellLightInstalled_Name"), "", false, mQBAlternativeCoding, mQBEasyCodingItem);
	}
}
