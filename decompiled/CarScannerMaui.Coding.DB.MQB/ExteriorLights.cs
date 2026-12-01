using System;
using CarScannerMaui.Coding.DB.PQ26;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class ExteriorLights
{
	public static ICodingContainer MQB_09_RearLightsWhenDayLights()
	{
		string DRL_FUNC = "14";
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0567", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				if (mQB_LightConfiguration.FunctionC.Value == "00" || mQB_LightConfiguration.FunctionC.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionC = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertCD = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionD.Value == "00" || mQB_LightConfiguration.FunctionD.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionC = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertCD = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionE.Value == "00" || mQB_LightConfiguration.FunctionE.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionE = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertEF = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionF.Value == "00" || mQB_LightConfiguration.FunctionF.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionF = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertEF = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionG.Value == "00" || mQB_LightConfiguration.FunctionG.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertGH = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionH.Value == "00" || mQB_LightConfiguration.FunctionH.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionH = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertGH = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
			}
			else if (mQB_LightConfiguration.FunctionC.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionC = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionD.Value == "00")
				{
					mQB_LightConfiguration.DimmwertCD = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionD.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionD = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionC.Value == "00")
				{
					mQB_LightConfiguration.DimmwertCD = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionE.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionE = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionF.Value == "00")
				{
					mQB_LightConfiguration.DimmwertEF = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionF.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionF = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionE.Value == "00")
				{
					mQB_LightConfiguration.DimmwertEF = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionG.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionH.Value == "00")
				{
					mQB_LightConfiguration.DimmwertGH = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionH.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionH = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionG.Value == "00")
				{
					mQB_LightConfiguration.DimmwertGH = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(data);
			return (mQB_LightConfiguration.FunctionC.Value == DRL_FUNC || mQB_LightConfiguration.FunctionD.Value == DRL_FUNC || mQB_LightConfiguration.FunctionE.Value == DRL_FUNC || mQB_LightConfiguration.FunctionF.Value == DRL_FUNC || mQB_LightConfiguration.FunctionG.Value == DRL_FUNC || mQB_LightConfiguration.FunctionH.Value == DRL_FUNC) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0568", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				if (mQB_LightConfiguration.FunctionC.Value == "00" || mQB_LightConfiguration.FunctionC.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionC = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertCD = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionD.Value == "00" || mQB_LightConfiguration.FunctionD.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionC = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertCD = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionE.Value == "00" || mQB_LightConfiguration.FunctionE.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionE = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertEF = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionF.Value == "00" || mQB_LightConfiguration.FunctionF.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionF = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertEF = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionG.Value == "00" || mQB_LightConfiguration.FunctionG.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertGH = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
				else if (mQB_LightConfiguration.FunctionH.Value == "00" || mQB_LightConfiguration.FunctionH.Value == DRL_FUNC)
				{
					mQB_LightConfiguration.FunctionH = MQB_LightFunction.FromValue(DRL_FUNC);
					mQB_LightConfiguration.DimmwertGH = 70;
					array = mQB_LightConfiguration.ApplyToData();
				}
			}
			else if (mQB_LightConfiguration.FunctionC.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionC = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionD.Value == "00")
				{
					mQB_LightConfiguration.DimmwertCD = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionD.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionD = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionC.Value == "00")
				{
					mQB_LightConfiguration.DimmwertCD = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionE.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionE = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionF.Value == "00")
				{
					mQB_LightConfiguration.DimmwertEF = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionF.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionF = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionE.Value == "00")
				{
					mQB_LightConfiguration.DimmwertEF = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionG.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionH.Value == "00")
				{
					mQB_LightConfiguration.DimmwertGH = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			else if (mQB_LightConfiguration.FunctionH.Value == DRL_FUNC)
			{
				mQB_LightConfiguration.FunctionH = MQB_LightFunction.FromValue(0);
				if (mQB_LightConfiguration.FunctionG.Value == "00")
				{
					mQB_LightConfiguration.DimmwertGH = 0;
				}
				array = mQB_LightConfiguration.ApplyToData();
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(data);
			return (mQB_LightConfiguration.FunctionC.Value == DRL_FUNC || mQB_LightConfiguration.FunctionD.Value == DRL_FUNC || mQB_LightConfiguration.FunctionE.Value == DRL_FUNC || mQB_LightConfiguration.FunctionF.Value == DRL_FUNC || mQB_LightConfiguration.FunctionG.Value == DRL_FUNC || mQB_LightConfiguration.FunctionH.Value == DRL_FUNC) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrls_Name") + " (Skoda Kodiaq, etc.)", "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MQB_09_CornerActivation_NOT_LED()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "055C", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
				mQB_LightConfiguration.LoadFromData(array);
				mQB_LightConfiguration.FunctionB = MQB_LightFunction.FromValue("16");
				return mQB_LightConfiguration.ApplyToData();
			}
			MQB_LightConfiguration mQB_LightConfiguration2 = new MQB_LightConfiguration();
			mQB_LightConfiguration2.LoadFromData(array);
			mQB_LightConfiguration2.FunctionB = MQB_LightFunction.FromValue("00");
			return mQB_LightConfiguration2.ApplyToData();
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
			mQB_LightConfiguration.LoadFromData(data);
			return (mQB_LightConfiguration.FunctionB.Value == "16") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "055D", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
				mQB_LightConfiguration.LoadFromData(array);
				mQB_LightConfiguration.FunctionB = MQB_LightFunction.FromValue("17");
				return mQB_LightConfiguration.ApplyToData();
			}
			MQB_LightConfiguration mQB_LightConfiguration2 = new MQB_LightConfiguration();
			mQB_LightConfiguration2.LoadFromData(array);
			mQB_LightConfiguration2.FunctionB = MQB_LightFunction.FromValue("00");
			return mQB_LightConfiguration2.ApplyToData();
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
			mQB_LightConfiguration.LoadFromData(data);
			return (mQB_LightConfiguration.FunctionB.Value == "17") ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D1D", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[5] = 128;
				array[8] = 100;
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				array[2] = 0;
				array[9] = 200;
				array[10] = 190;
				array[7] = 120;
				array[11] = 160;
				array[6] = 80;
				array[3] = 80;
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
				array[0] = 31;
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding coding2) => MQBAdaptationTemplate.EnableOption.Title);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D1D", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[6] = 127;
				array[9] = 100;
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				array[3] = 0;
				array[10] = 200;
				array[11] = 190;
				array[8] = 120;
				array[12] = 160;
				array[7] = 80;
				array[4] = 80;
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding coding2) => MQBAdaptationTemplate.EnableOption.Title);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_CornerFunctionActivation_Name"), Translate.GetString("codingDB_CornerFunctionActivation_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBAlternativeCoding)
		{
			InnerDescription = Translate.GetString("codingDB_CornerFunctionActivation_InnerDescription")
		};
	}

	public static ICodingContainer MQB_09_FogLightWithHighBeam_LED_Only()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0552", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 14;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 14) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0554", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 14;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 14) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0553", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 13;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 13) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0555", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 13;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 13) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontFogLightsActivateWithHighBeamSkodaKodiaqKaroqWithLed_Name"), "", false, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MQB_09_FogLightBlinkWithHighBeamBlink_LED_Only()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0552", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 15;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 15) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0554", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 15;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 15) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0553", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 15;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 15) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0555", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[8] = 15;
			}
			else
			{
				array[8] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => (data[8] == 15) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontFogLightsBlinkWithHighBeamBlinkSkodaKodiaqKaroqWithLed_Name"), "", false, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MQB_09_FogLightOnAndBlinkWithHighBeam_LED_Only()
	{
		MQB_LightFunction FUNC_FERNLICHT_LINKS = MQB_LightFunction.FromValue("0D");
		MQB_LightFunction FUNC_FERNLICHT_RECHT = MQB_LightFunction.FromValue("0E");
		MQB_LightFunction FUNC_LICHTUPE_GENEREL = MQB_LightFunction.FromValue("0F");
		MQB_LightFunction FUNC_OFF = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0552", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.DimmwertEF = 100;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionD = FUNC_FERNLICHT_RECHT;
				mQB_LightConfiguration.FunctionE = FUNC_LICHTUPE_GENEREL;
			}
			else
			{
				mQB_LightConfiguration.FunctionD = FUNC_OFF;
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0553", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.DimmwertEF = 100;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionD = FUNC_FERNLICHT_LINKS;
				mQB_LightConfiguration.FunctionE = FUNC_LICHTUPE_GENEREL;
			}
			else
			{
				mQB_LightConfiguration.FunctionD = FUNC_OFF;
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0554", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.DimmwertEF = 127;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionD = FUNC_FERNLICHT_RECHT;
				mQB_LightConfiguration.FunctionE = FUNC_LICHTUPE_GENEREL;
			}
			else
			{
				mQB_LightConfiguration.FunctionD = FUNC_OFF;
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0555", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.DimmwertEF = 127;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionD = FUNC_FERNLICHT_LINKS;
				mQB_LightConfiguration.FunctionE = FUNC_LICHTUPE_GENEREL;
			}
			else
			{
				mQB_LightConfiguration.FunctionD = FUNC_OFF;
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontFogLightsActivateWithHighBeamBlinkFogLightsWhenHighBeamBlinksSkodaKodiaqKaroqWithLed_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4);
	}

	public static ICodingContainer BlinkRearTurnLightsWithRearLights()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0567", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 15, 7, bitValue: true);
				array[13] = 2;
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 15, 7, bitValue: false);
				array[13] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => ((data[15] & 0x80) == 128 && data[13] == 2) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0568", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 15, 7, bitValue: true);
				array[13] = 4;
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 15, 7, bitValue: false);
				array[13] = 0;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) => ((data[15] & 0x80) == 128 && data[13] == 4) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsWinkWithRearTurnLights_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer TurnLightsPoliteBlinks()
	{
		MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption("2", "2");
		MQBAdaptationOption mQBAdaptationOption2 = new MQBAdaptationOption("3", "3");
		MQBAdaptationOption mQBAdaptationOption3 = new MQBAdaptationOption("4", "4");
		MQBAdaptationOption mQBAdaptationOption4 = new MQBAdaptationOption("5", "5");
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A5E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			switch (value)
			{
			case "2":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				break;
			case "3":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				break;
			case "4":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				break;
			case "5":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				break;
			}
			BitHelpers.SwitchBitInByte(array, 0, 4, bitValue: true);
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[0], 1) && !BitHelpers.GetBit_0_7(data[0], 2))
			{
				return "2";
			}
			if (BitHelpers.GetBit_0_7(data[0], 1) && !BitHelpers.GetBit_0_7(data[0], 2))
			{
				return "3";
			}
			if (!BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[0], 2))
			{
				return "4";
			}
			return (BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[0], 2)) ? "5" : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D00", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			switch (value)
			{
			case "2":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				break;
			case "3":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				break;
			case "4":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				break;
			case "5":
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				break;
			}
			BitHelpers.SwitchBitInByte(array, 0, 7, bitValue: true);
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[0], 1) && !BitHelpers.GetBit_0_7(data[0], 2))
			{
				return "2";
			}
			if (BitHelpers.GetBit_0_7(data[0], 1) && !BitHelpers.GetBit_0_7(data[0], 2))
			{
				return "3";
			}
			if (!BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[0], 2))
			{
				return "4";
			}
			return (BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[0], 2)) ? "5" : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_TurnLightsPoliteBlinksCount_Name"), Translate.GetString("codingDB_TurnLightsPoliteBlinksCount_Description"), "70E", "778", "31347", mQBAdaptationOption, mQBAdaptationOption2, mQBAdaptationOption3, mQBAdaptationOption4)
		{
			InnerDescription = Translate.GetString("codingDB_TurnLightsPoliteBlinksCount_InnerDescription"),
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = true
		};
	}

	public static ICodingContainer TurnOffDRLWhenParkingBrakeOn()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A58", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 5, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D02", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 5, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlTurnOffDrlWhenParkingBrakeActivated_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer TurnOffDRLWhenLightSwitchOff()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A58", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D02", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlTurnOffWhenLightSwitchInOffPosition_Name"), "DRL = Daytime running lights", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}

	public static ICodingContainer DRLSteupInMMI()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A58", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D02", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlDrlMenuItemInMultimediaSystemMmi_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = true
		};
	}

	public static ICodingContainer MirrorLightsWithAreaView()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0A57", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0600", "769", "7D3", "", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 8, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 8, 2, bitValue: false);
			}
			return array;
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_SideMirrorLightsTurnOnWith360CameraAreaview_Name"), Translate.GetString("codingDB_SideMirrorLightsTurnOnWith360CameraAreaview_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer SkodaKodiaqDRLLigthsWithStripes()
	{
		MQB_LightFunction func_Tagfahrlicht = MQB_LightFunction.FromValue("14");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0560", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = func_Tagfahrlicht;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = off_func;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0561", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = func_Tagfahrlicht;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = off_func;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_StripesEyelashesInHeadlightsTurnOnWithDrlLightsSkodaKodiaqKaroq_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer MQB_09_Kodiaq_RearSideLightAudiStyle()
	{
		MQB_LightFunction left_blink_func = MQB_LightFunction.FromValue("3C");
		MQB_LightFunction right_blink_func = MQB_LightFunction.FromValue("3D");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0567", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = left_blink_func;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
				mQB_LightConfiguration.DimmwertAB = 35;
				mQB_LightConfiguration.DimmwertEF = 5;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = MQB_LightFunction.FromValue("00");
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.DimmwertEF = 0;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0568", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = right_blink_func;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
				mQB_LightConfiguration.DimmwertAB = 35;
				mQB_LightConfiguration.DimmwertEF = 5;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = MQB_LightFunction.FromValue("00");
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.DimmwertEF = 0;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsAudiStyleCompatibilitySkodaKodiaq_Name"), Translate.GetString("codingDB_RearSideLightsAudiStyleCompatibilitySkodaKodiaq_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer BlinkFrontTurnLightsWithDRL()
	{
		MQB_LightFunction LEFT_FUNC = MQB_LightFunction.FromValue("02");
		MQB_LightFunction RIGHT_FUNC = MQB_LightFunction.FromValue("04");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0552", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = LEFT_FUNC;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue("00");
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0553", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = RIGHT_FUNC;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue("00");
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlWinkWithTurnLights_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_DrlWinkWithTurnLights_InnerDescription")
		};
	}

	public static ICodingContainer DimmDRLWhenFrontTurnLight_AudiStyle()
	{
		MQB_LightFunction LEFT_FUNC = MQB_LightFunction.FromValue("06");
		MQB_LightFunction RIGHT_FUNC = MQB_LightFunction.FromValue("07");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0552", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = LEFT_FUNC;
				mQB_LightConfiguration.DimmwertGH = 35;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue("00");
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0553", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = RIGHT_FUNC;
				mQB_LightConfiguration.DimmwertGH = 35;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue("00");
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlDimmingFrontDaytimeRunningLightsWhenTurnLightsActiveAudiStyle_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer CornerUpperSpeedThreshold()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D1D", "31347", 3, 1, 0.5, 0.0);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D1D", "31347", 4, 1, 0.5, 0.0);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_CornerFunctionUpperSpeedThreshold_Name"), Translate.GetString("codingDB_CornerFunctionUpperSpeedThreshold_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			ValueType = AdaptationValueTypes.InputValueType
		};
	}

	public static ICodingContainer CornerRegulation()
	{
		MQBAdaptationOption off = new MQBAdaptationOption(MQBAdaptationTemplate.DisableOption.Title, "000");
		MQBAdaptationOption ece_r48 = new MQBAdaptationOption("ECE R48", "001");
		MQBAdaptationOption ece_r119 = new MQBAdaptationOption("ECE R119", "010");
		MQBAdaptationOption fmvss_517_108 = new MQBAdaptationOption("FMVSS 517 108", "011");
		MQBAdaptationOption sae_j582 = new MQBAdaptationOption("SAE J582", "100");
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D1D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			else if (value == ece_r48.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			else if (value == ece_r119.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			else if (value == ece_r119.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: false);
			}
			else if (value == sae_j582.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 2, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			string text = Convert.ToString(data[1] & 7, 2);
			while (text.Length < 3)
			{
				text = "0" + text;
			}
			if (text.EndsWith(off.Value))
			{
				return off.Title;
			}
			if (text.EndsWith(ece_r48.Value))
			{
				return ece_r48.Title;
			}
			if (text.EndsWith(ece_r119.Value))
			{
				return ece_r119.Title;
			}
			if (text.EndsWith(fmvss_517_108.Value))
			{
				return fmvss_517_108.Title;
			}
			return text.EndsWith(sae_j582.Value) ? sae_j582.Title : MQBAdaptationTemplate.UNSUPPORTED_TITLE;
		});
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D1D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			else if (value == ece_r48.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			else if (value == ece_r119.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			else if (value == ece_r119.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: false);
			}
			else if (value == sae_j582.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 5, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			string text = Convert.ToString((data[2] >> 3) & 7, 2);
			while (text.Length < 3)
			{
				text = "0" + text;
			}
			if (text.EndsWith(off.Value))
			{
				return off.Title;
			}
			if (text.EndsWith(ece_r48.Value))
			{
				return ece_r48.Title;
			}
			if (text.EndsWith(ece_r119.Value))
			{
				return ece_r119.Title;
			}
			if (text.EndsWith(fmvss_517_108.Value))
			{
				return fmvss_517_108.Title;
			}
			return text.EndsWith(sae_j582.Value) ? sae_j582.Title : MQBAdaptationTemplate.UNSUPPORTED_TITLE;
		});
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_CornerFunctionRegulation_Name"), Translate.GetString("codingDB_CornerFunctionRegulation_Description"), VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", off, ece_r48, ece_r119, fmvss_517_108, sae_j582)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			}
		};
	}

	public static ICodingContainer MQB_09_LightSwitchWithAutoMode()
	{
		return new MQBEasyCodingItem(CodingGroup.ExteriorLights, Translate.GetString("codingDB_LightSwitchWithAutoInstalled_Name"), "", "0A57", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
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

	public static ICodingContainer OctaviaA7_SecondsRearFogLight()
	{
		MQB_LightFunction rear_fog_func = MQB_LightFunction.FromValue("1B");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "056A", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionA = rear_fog_func;
				mQB_LightConfiguration.DimmwertAB = 100;
				if (mQB_LightConfiguration.LampType.Value == "00")
				{
					mQB_LightConfiguration.LampType = MQB_LampType.FromValue(9);
				}
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "056B", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionA = rear_fog_func;
				mQB_LightConfiguration.DimmwertAB = 100;
				if (mQB_LightConfiguration.LampType.Value == "00")
				{
					mQB_LightConfiguration.LampType = MQB_LampType.FromValue(9);
				}
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearFogLightsActivateBothRearFogLightOnlySkodaOctaviaA7_Name"), "", true, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer EmergencyBrakingLightsWithTurnSignals()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.ExteriorLights, Translate.GetString("codingDB_EmergencyBrakingTurnOnHazardLights_Name"), "", "0A5E", 2, 6, "0D21", 1, 6);
	}

	public static ICodingContainer EmergencyBrakingLightsWithBrakeLights()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.ExteriorLights, Translate.GetString("codingDB_EmergencyBrakingBlinkWithBrakeLights_Name"), "", "0A59", 0, 2, "0D0C", 0, 0);
	}

	public static ICodingContainer EmergencyBrakingLightsWithBrakeLightsPhase2()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.ExteriorLights, Translate.GetString("codingDB_EmergencyBrakingBlinkWithBrakeLightsPhase2_Name"), "", "0A5E", 2, 1, "0D21", 1, 2);
	}

	public static ICodingContainer KodiaqHalogenDisableFrontSideLightWhenHeadlightsEngaged()
	{
		MQB_LightFunction left_lowbeam = MQB_LightFunction.FromValue("0B");
		MQB_LightFunction left_highbeam = MQB_LightFunction.FromValue("0D");
		MQB_LightFunction right_lowbeam = MQB_LightFunction.FromValue("0C");
		MQB_LightFunction right_highbeam = MQB_LightFunction.FromValue("0E");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0552", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = left_lowbeam;
				mQB_LightConfiguration.FunctionF = left_highbeam;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = off_func;
				mQB_LightConfiguration.FunctionF = off_func;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0553", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = right_lowbeam;
				mQB_LightConfiguration.FunctionF = right_highbeam;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = off_func;
				mQB_LightConfiguration.FunctionF = off_func;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontSideLightsDisableWhenHeadlightsOrHighBeamActiveSkodaKodiaqWithHalogenHeadlights_Name"), Translate.GetString("codingDB_FrontSideLightsDisableWhenHeadlightsOrHighBeamActiveSkodaKodiaqWithHalogenHeadlights_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer KodiaqBlinkStripesWithTurnLights()
	{
		MQB_LightFunction func_left_turn_bright_phase = MQB_LightFunction.FromValue("02");
		MQB_LightFunction func_left_turn_dark_phase = MQB_LightFunction.FromValue("03");
		MQB_LightFunction func_right_turn_bright_phase = MQB_LightFunction.FromValue("04");
		MQB_LightFunction func_right_turn_dark_phase = MQB_LightFunction.FromValue("05");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0561", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = func_left_turn_dark_phase;
				mQB_LightConfiguration.DimmwertEF = 127;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = func_left_turn_bright_phase;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = off_func;
				mQB_LightConfiguration.FunctionG = off_func;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0560", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = func_right_turn_dark_phase;
				mQB_LightConfiguration.DimmwertEF = 127;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = func_right_turn_bright_phase;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = off_func;
				mQB_LightConfiguration.FunctionG = off_func;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_StripesEyelashesInHeadlightsBlinkWithTurnSignalsSkodaKodiaqKaroqWithLedHeadlights_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer TiguanIIBlinkRearSideLightsWithTurnLights()
	{
		MQB_LightFunction func_left_turn_bright_phase = MQB_LightFunction.FromValue("02");
		MQB_LightFunction.FromValue("03");
		MQB_LightFunction func_right_turn_bright_phase = MQB_LightFunction.FromValue("04");
		MQB_LightFunction.FromValue("05");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0560", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = func_right_turn_bright_phase;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
				mQB_LightConfiguration.DimmwertGH = 0;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = off_func;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0561", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = func_left_turn_bright_phase;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
				mQB_LightConfiguration.DimmwertGH = 0;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = off_func;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0567", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = func_left_turn_bright_phase;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
				mQB_LightConfiguration.DimmwertGH = 0;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = off_func;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0568", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = func_right_turn_bright_phase;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
				mQB_LightConfiguration.DimmwertGH = 0;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = off_func;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsBlinkWithTurnLightsVwTiguanIi3DLed_Name"), "", false, mQBEasyCodingItem2, mQBEasyCodingItem)
		{
			InnerDescription = Translate.GetString("codingDB_NotCompatibleWithTiguanIIFL")
		};
	}

	public static ICodingContainer Tiguan3DLED_RearLightsWhenDayLights()
	{
		MQB_LightFunction DRL_FUNC = MQB_LightFunction.FromValue("14");
		MQB_LightFunction OFF_FUNC = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0567", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0568", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0560", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0561", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrlsForVwTiguanIiWith3DLed_Name"), "", false, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_NotCompatibleWithTiguanIIFL")
		};
	}

	public static ICodingContainer TiguanBASIC_LED_RearLightsWhenDayLights()
	{
		MQB_LightFunction DRL_FUNC = MQB_LightFunction.FromValue("14");
		MQB_LightFunction OFF_FUNC = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0567", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 35;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0568", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 35;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0564", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 35;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0565", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionC = DRL_FUNC;
				mQB_LightConfiguration.DimmwertCD = 35;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionC = OFF_FUNC;
				mQB_LightConfiguration.DimmwertCD = 0;
				mQB_LightConfiguration.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsTurnOnWhenDaytimeRunningLightsAreActiveScandiavianDrlsForVwTiguanIiWithLed_Name"), "", false, mQBEasyCodingItem3, mQBEasyCodingItem4, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = Translate.GetString("codingDB_NotCompatibleWithTiguanIIFL")
		};
	}

	public static ICodingContainer TurnOnFogLightsWhenReversing()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D1D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D1D", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.Other, Translate.GetString("codingDB_FrontFogLightsTurnOnFogWhenReversing_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			RequiresPro = false
		};
	}

	public static ICodingContainer SkodaSuperB_MK3_2019()
	{
		MQB_LightFunction LEFT_FUNC = MQB_LightFunction.FromValue("3C");
		MQB_LightFunction RIGHT_FUNC = MQB_LightFunction.FromValue("3D");
		MQB_LightFunction OFF_FUNC = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0554", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.DimmwertAB = 100;
				mQB_LightConfiguration.FunctionG = LEFT_FUNC;
				mQB_LightConfiguration.DimmwertGH = 25;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.FunctionG = OFF_FUNC;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0555", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.DimmwertAB = 100;
				mQB_LightConfiguration.FunctionG = RIGHT_FUNC;
				mQB_LightConfiguration.DimmwertGH = 25;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.FunctionG = OFF_FUNC;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlSmoothTurnOnDrlAfterTurnSignalWasTurnedOffCompatibilitySkodaSuperbMk3_Name"), "Skoda SuperB MY2019", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer Tiguan3DLED_RearLightsAudiStyle()
	{
		MQB_LightFunction LEFT_FUNC = MQB_LightFunction.FromValue("06");
		MQB_LightFunction RIGHT_FUNC = MQB_LightFunction.FromValue("07");
		MQB_LightFunction OFF_FUNC = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0561", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = LEFT_FUNC;
				mQB_LightConfiguration.DimmwertAB = 126;
				mQB_LightConfiguration.DimmwertCD = 126;
				mQB_LightConfiguration.DimmwertGH = 10;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = OFF_FUNC;
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0567", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = LEFT_FUNC;
				mQB_LightConfiguration.DimmwertAB = 126;
				mQB_LightConfiguration.DimmwertCD = 126;
				mQB_LightConfiguration.DimmwertGH = 10;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = OFF_FUNC;
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("0560", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = RIGHT_FUNC;
				mQB_LightConfiguration.DimmwertAB = 126;
				mQB_LightConfiguration.DimmwertCD = 126;
				mQB_LightConfiguration.DimmwertGH = 10;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = OFF_FUNC;
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("0568", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = RIGHT_FUNC;
				mQB_LightConfiguration.DimmwertAB = 126;
				mQB_LightConfiguration.DimmwertCD = 126;
				mQB_LightConfiguration.DimmwertGH = 10;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = OFF_FUNC;
				mQB_LightConfiguration.DimmwertAB = 127;
				mQB_LightConfiguration.DimmwertCD = 127;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsDimmWhileTurnLightsAreActiveAudiStyleForVwTiguanIiWith3DLed_Name"), "", false, mQBEasyCodingItem3, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem4)
		{
			InnerDescription = Translate.GetString("codingDB_NotCompatibleWithTiguanIIFL")
		};
	}

	public static ICodingContainer FogLights_ActivateWithHighBeam()
	{
		MQB_LightFunction FUNC_HIGHBEAM_LEFT = MQB_LightFunction.FromValue("0D");
		MQB_LightFunction FUNC_HIGHBEAM_RIGHT = MQB_LightFunction.FromValue("0E");
		MQB_LightFunction.FromValue("0F");
		MQB_LightFunction FUNC_OFF = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("055C", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = FUNC_HIGHBEAM_LEFT;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("055D", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = FUNC_HIGHBEAM_RIGHT;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontFogLightsActivateWithHighBeam_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Передние противотуманные фары: активация совместно с дальним светом (обычный режим работы)")
			}
		};
	}

	public static ICodingContainer FogLights_BlinkWithHighBeam()
	{
		MQB_LightFunction.FromValue("0D");
		MQB_LightFunction.FromValue("0E");
		MQB_LightFunction FUNC_HIGHBEAM_BLINK = MQB_LightFunction.FromValue("0F");
		MQB_LightFunction FUNC_OFF = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("055C", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionH = FUNC_HIGHBEAM_BLINK;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionH = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("055D", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionH = FUNC_HIGHBEAM_BLINK;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionH = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontFogLightsBlinkWithHighBeamBlink_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer FogLights_ActivateAndBlinkWithHighBeam()
	{
		MQB_LightFunction FUNC_HIGHBEAM_LEFT = MQB_LightFunction.FromValue("0D");
		MQB_LightFunction FUNC_HIGHBEAM_RIGHT = MQB_LightFunction.FromValue("0E");
		MQB_LightFunction FUNC_HIGHBEAM_BLINK = MQB_LightFunction.FromValue("0F");
		MQB_LightFunction FUNC_OFF = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("055C", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = FUNC_HIGHBEAM_LEFT;
				mQB_LightConfiguration.FunctionH = FUNC_HIGHBEAM_BLINK;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.FunctionH = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("055D", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionG = FUNC_HIGHBEAM_RIGHT;
				mQB_LightConfiguration.FunctionH = FUNC_HIGHBEAM_BLINK;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else
			{
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.FunctionH = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 100;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontFogLightsActivateWithHighBeamAndBlinkWithHighBeamBlink_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer LimitMaxFrontLights()
	{
		return ExteriorLight.LimitMaxFrontLights();
	}

	public static ICodingContainer TurnLights_USStyleHalogenOnly()
	{
		MQB_LightFunction FUNC_STANDLICHT_ALLGEMEIN = MQB_LightFunction.FromValue("08");
		MQB_LightFunction FUNC_BLINKEN_LINKS_DUNKEL = MQB_LightFunction.FromValue("03");
		MQB_LightFunction FUNC_BLINKEN_RECHTS_DUNKEL = MQB_LightFunction.FromValue("05");
		MQB_LightFunction FUNC_OFF = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0550", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionD = FUNC_STANDLICHT_ALLGEMEIN;
				mQB_LightConfiguration.DimmwertCD = 30;
				mQB_LightConfiguration.FunctionE = FUNC_BLINKEN_LINKS_DUNKEL;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionD = FUNC_OFF;
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0551", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionD = FUNC_STANDLICHT_ALLGEMEIN;
				mQB_LightConfiguration.DimmwertCD = 30;
				mQB_LightConfiguration.FunctionE = FUNC_BLINKEN_RECHTS_DUNKEL;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionD = FUNC_OFF;
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_FrontTurnLightsAlwaysActiveAtHalfPowerUsStyle_Name"), Translate.GetString("codingDB_FrontTurnLightsAlwaysActiveAtHalfPowerUsStyle_Description"), false, mQBEasyCodingItem, mQBEasyCodingItem2);
	}

	public static ICodingContainer ComingHomeLamps()
	{
		MQBAdaptationOption lowbeam = new MQBAdaptationOption(Translate.GetString("codingDB_LowBeam_Name"), MQBAdaptationTemplate.DisableOption.Value);
		MQBAdaptationOption foglight = new MQBAdaptationOption(Translate.GetString("codingDB_FogLights_Name"), MQBAdaptationTemplate.EnableOption.Value);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 7, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => BitHelpers.GetBit_0_7(data[4], 7) ? foglight.Title : lowbeam.Title);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D04", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => BitHelpers.GetBit_0_7(data[2], 0) ? foglight.Title : lowbeam.Title);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_ComingHomeLeavingHomeLights_Name"), "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(lowbeam);
		mQBAlternativeCoding.Options.Add(foglight);
		mQBAlternativeCoding.RequiresPro = false;
		return mQBAlternativeCoding;
	}

	public static ICodingContainer LicensePlate_LampsType()
	{
		MQB_LampType lamp5W = MQB_LampType.FromValue("12");
		MQB_LampType ledLow = MQB_LampType.FromValue("24");
		MQB_LampType ledGeneral = MQB_LampType.FromValue("2B");
		MQBAdaptationOption opt5W = new MQBAdaptationOption("5W", "12");
		MQBAdaptationOption optLedLow = new MQBAdaptationOption("LED (low power)", "24", new TranslationItem("ru", "Светодиоды (низкая мощность)"));
		MQBAdaptationOption optLedGen = new MQBAdaptationOption("LED", "2B", new TranslationItem("ru", "Светодиоды"));
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, Translate.GetString("codingDB_LicensePlateLightTypeLed5W_Name"), "", "0569", VagUnitHelper.GetRequestHeaderForMQBUnit("09"), VagUnitHelper.GetResponseHeaderForMQBUnit("09"), "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == opt5W.Value)
			{
				mQB_LightConfiguration.LampType = lamp5W;
				mQB_LightConfiguration.DimmwertAB = 100;
			}
			else if (value == optLedLow.Value)
			{
				mQB_LightConfiguration.LampType = ledLow;
				mQB_LightConfiguration.DimmwertAB = 127;
			}
			else if (value == optLedGen.Value)
			{
				mQB_LightConfiguration.LampType = ledGeneral;
				mQB_LightConfiguration.DimmwertAB = 127;
			}
			return mQB_LightConfiguration.ApplyToData();
		}, null);
		mQBEasyCodingItem.Options.Clear();
		mQBEasyCodingItem.Options.Add(opt5W);
		mQBEasyCodingItem.Options.Add(optLedGen);
		mQBEasyCodingItem.Options.Add(optLedLow);
		return mQBEasyCodingItem;
	}

	public static ICodingContainer SeatLeon5F_BlinkRearSideLightWithTurnSignals()
	{
		MQB_LightFunction FUNC_LEFT_HELLPHASE = MQB_LightFunction.FromValue("02");
		MQB_LightFunction FUNC_RIGHT_HELLPHASE = MQB_LightFunction.FromValue("04");
		MQB_LightFunction FUNC_LEFT_DUNKEL = MQB_LightFunction.FromValue("03");
		MQB_LightFunction FUNC_RIGHT_DUNKEL = MQB_LightFunction.FromValue("05");
		MQB_LightFunction FUNC_OFF = MQB_LightFunction.FromValue("00");
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0567", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = FUNC_LEFT_DUNKEL;
				mQB_LightConfiguration.DimmwertEF = 100;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_LEFT_HELLPHASE;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0568", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = FUNC_RIGHT_DUNKEL;
				mQB_LightConfiguration.DimmwertEF = 100;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_RIGHT_HELLPHASE;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem3 = new MQBEasyCodingItem("056A", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = FUNC_LEFT_DUNKEL;
				mQB_LightConfiguration.DimmwertEF = 100;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_LEFT_HELLPHASE;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		MQBEasyCodingItem mQBEasyCodingItem4 = new MQBEasyCodingItem("056B", "09", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(array);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				mQB_LightConfiguration.FunctionE = FUNC_RIGHT_DUNKEL;
				mQB_LightConfiguration.DimmwertEF = 100;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_RIGHT_HELLPHASE;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			}
			else
			{
				mQB_LightConfiguration.FunctionE = FUNC_OFF;
				mQB_LightConfiguration.DimmwertEF = 0;
				mQB_LightConfiguration.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
				mQB_LightConfiguration.FunctionG = FUNC_OFF;
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			return mQB_LightConfiguration.ApplyToData();
		});
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_RearSideLightsWinkWithTurnLightsForSeatLeon5F_Name"), "", false, mQBEasyCodingItem, mQBEasyCodingItem2, mQBEasyCodingItem3, mQBEasyCodingItem4);
	}

	public static ICodingContainer ComingHomeActivationEvents()
	{
		MQBAdaptationOption mQBAdaptationOption = new MQBAdaptationOption(Translate.GetString("codingDB_IgnitionTurnedOff_Name"), MQBAdaptationTemplate.DisableOption.Value);
		MQBAdaptationOption mQBAdaptationOption2 = new MQBAdaptationOption(Translate.GetString("codingDB_DriverDoorOpened_Name"), MQBAdaptationTemplate.EnableOption.Value);
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D04", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_ComingHomeAutomaticActivationTrigger_Name"), "", "70E", "778", "31347", mQBAdaptationOption, mQBAdaptationOption2)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer ComingHomeActivation()
	{
		MQBAdaptationOption opt_off = MQBAdaptationTemplate.DisableOption;
		MQBAdaptationOption opt_manual = new MQBAdaptationOption(Translate.GetString("codingDB_Manual_Name"), "01");
		MQBAdaptationOption opt_auto = new MQBAdaptationOption(Translate.GetString("codingDB_Automatic_Name"), "10");
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
			}
			else if (value == opt_manual.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				array[9] = 116;
				array[5] = 60;
			}
			else if (value == opt_auto.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 5, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				array[9] = 116;
				array[5] = 60;
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D04", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_off.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			else if (value == opt_manual.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
			}
			else if (value == opt_auto.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_ComingHomeActivationAutomaticManual_Name"), "", "70E", "778", "31347", opt_off, opt_manual, opt_auto)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer ReduceDRLBrightness()
	{
		return MQBAlternativeCoding.BuildAltCodingSwitchForUnit09(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrlReduceBrightnessWhenActiveInDrlSidelightsMode_Name"), "For LED DRL", "0A58", 3, 4, "0D02", 0, 4);
	}

	public static ICodingContainer LightSensorSensivity()
	{
		MQBAdaptationOption opt_sens = new MQBAdaptationOption(Translate.GetString("codingDB_Sensitive_Name"), "00");
		MQBAdaptationOption opt_norm = new MQBAdaptationOption(Translate.GetString("codingDB_Normal_Name"), "01");
		MQBAdaptationOption opt_nonsens = new MQBAdaptationOption(Translate.GetString("codingDB_NonSensitive_Name"), "10");
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0C", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_sens.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_norm.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_nonsens.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0C", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_sens.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			else if (value == opt_norm.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			else if (value == opt_nonsens.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_LightSensorSensivity_Name"), "", "70E", "778", "", opt_sens, opt_norm, opt_nonsens)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer LightSensorInstalled()
	{
		MQBAdaptationOption opt_none = new MQBAdaptationOption("Not installed", "00", new TranslationItem("ru", "Не установлен"));
		MQBAdaptationOption opt_diskret = new MQBAdaptationOption("Diskret", "01", new TranslationItem("ru", "Дискретный"));
		MQBAdaptationOption opt_lin = new MQBAdaptationOption("Installed, LIN bus (LIN_REGEN)", "10", new TranslationItem("ru", "Установлен, шина LIN (LIN_REGEN)"));
		MQBAlternativeContainerForUnit09 item = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0C", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_none.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			else if (value == opt_diskret.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
			}
			else if (value == opt_lin.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 item2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0600", "31347", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_none.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: false);
			}
			else if (value == opt_diskret.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: false);
			}
			else if (value == opt_lin.Value)
			{
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_LightSensorInstalled_Name"), "", "70E", "778", "", opt_none, opt_diskret, opt_lin)
		{
			Alternatives = 
			{
				(MQBAlternativeContainer)item,
				(MQBAlternativeContainer)item2
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer DynamicTurnLights_Tiguan2FL()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A5E", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 5, 6, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("coding_DinamicTurnLights_Tiguan2FL_Name"), Translate.GetString("coding_DinamicTurnLights_Tiguan2FL_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit);
	}

	public static ICodingContainer DRL_Mode()
	{
		MQBAdaptationOption opt1 = MQBAdaptationTemplate.DisableOption;
		MQBAdaptationOption opt2_daytime_running_lamps = new MQBAdaptationOption("Daytime running lamps", "01");
		MQBAdaptationOption opt3_daytime_running_lights = new MQBAdaptationOption("Daytime running lights", "02");
		MQBAdaptationOption item = new MQBAdaptationOption("Disabled light (Versehrtenlicht)", "03");
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A58", "31347", (byte[] data, string value, MQBAlternativeCoding codingInternal) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt1.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			else if (value == opt2_daytime_running_lamps.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
			}
			else if (value == opt3_daytime_running_lights.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			else if (value == opt2_daytime_running_lamps.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D02", "31347", (byte[] data, string value, MQBAlternativeCoding codingInternal) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt1.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
			}
			else if (value == opt2_daytime_running_lamps.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
			}
			else if (value == opt3_daytime_running_lights.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
			}
			else if (value == opt2_daytime_running_lamps.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.ExteriorLights, "DRL: Mode", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		mQBAlternativeCoding.Options.Clear();
		mQBAlternativeCoding.Options.Add(opt1);
		mQBAlternativeCoding.Options.Add(opt2_daytime_running_lamps);
		mQBAlternativeCoding.Options.Add(opt3_daytime_running_lights);
		mQBAlternativeCoding.Options.Add(item);
		mQBAlternativeCoding.Translations.Add(new TranslationItem("ru", "ДХО: Режим работы"));
		return mQBAlternativeCoding;
	}

	public static ICodingContainer DrivingLightsByDay()
	{
		MQBAdaptationOption opt_notActive = new MQBAdaptationOption("Not active", "00");
		MQBAdaptationOption opt_DaytimeRunningLamps = new MQBAdaptationOption("Daytime running lamps", "01");
		MQBAdaptationOption opt_DaytimeRunningLights = new MQBAdaptationOption("Daytime running lights", "10");
		MQBAdaptationOption opt_Versehrtenlicht = new MQBAdaptationOption("Disabled light", "11");
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A58", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_notActive.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: false);
			}
			else if (value == opt_DaytimeRunningLamps.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: false);
			}
			else if (value == opt_DaytimeRunningLights.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: true);
			}
			else if (value == opt_Versehrtenlicht.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: true);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D02", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_notActive.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_DaytimeRunningLamps.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: false);
			}
			else if (value == opt_DaytimeRunningLights.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			else if (value == opt_Versehrtenlicht.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 1, 1, bitValue: true);
			}
			return array;
		}, null);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, Translate.GetString("codingDB_DrivingLightsByDay_Title"), Translate.GetString("codingDB_DrivingLightsByDay_Description"), "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
	}
}
