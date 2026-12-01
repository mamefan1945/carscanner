using System;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26_NewRapid2020;

internal static class ExteriorLights
{
	public static ICodingContainer PQ26_RearSideLightsAsDRL_Rapid2020()
	{
		MQB_LightFunction drl_func = MQB_LightFunction.FromValue("14");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0567", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 40;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0568", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 40;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding3 = new MQBEasyLightCoding("0564", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 6;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding4 = new MQBEasyLightCoding("0565", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 6;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Rear side lights active with DRL (Skoda Rapid 2020-)", "PQ26: Skoda Rapid 2020-", false, mQBEasyLightCoding, mQBEasyLightCoding2, mQBEasyLightCoding3, mQBEasyLightCoding4)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение задних габаритов в режиме ДХО (без подсветки номера и приборки) [Skoda Rapid 2020+]", "PQ26: Skoda Rapid 2020")
			}
		};
	}

	public static ICodingContainer PQ26_RearSideLightsAsDRL_VWPolo2020()
	{
		MQB_LightFunction drl_func = MQB_LightFunction.FromValue("14");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0567", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 75;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0568", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 75;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding3 = new MQBEasyLightCoding("055C", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 75;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding4 = new MQBEasyLightCoding("055D", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = drl_func;
			config.DimmwertEF = 75;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = MQB_LightFunction.FromValue("00");
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Rear side lights active with DRL (Volkswagen Polo Liftback 2020+)", "PQ26: VW Polo 2020-", false, mQBEasyLightCoding, mQBEasyLightCoding2, mQBEasyLightCoding3, mQBEasyLightCoding4)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение задних габаритов в режиме ДХО (без подсветки номера и приборки) [Volkswagen Polo 2020+]", "PQ26: VW Polo 2020 (лифтбэк)")
			}
		};
	}

	public static ICodingContainer PQ26_BlinkTurnLightsWithLEDDRL()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem(CodingGroup.ExteriorLights, "", "", "0554", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
				mQB_LightConfiguration.LoadFromData(array);
				mQB_LightConfiguration.FunctionG = MQB_LightFunction.FromValue(2);
				mQB_LightConfiguration.DimmwertGH = 0;
				mQB_LightConfiguration.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
				return mQB_LightConfiguration.ApplyToData();
			}
			MQB_LightConfiguration mQB_LightConfiguration2 = new MQB_LightConfiguration();
			mQB_LightConfiguration2.LoadFromData(array);
			mQB_LightConfiguration2.FunctionG = MQB_LightFunction.FromValue(0);
			mQB_LightConfiguration2.DimmwertGH = 0;
			mQB_LightConfiguration2.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			return mQB_LightConfiguration2.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption);
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0555", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue(4);
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue(0);
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionG.Value == "04" && config.DimmwertGH == 0 && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Blink front DRL with turn lights", "PQ26, Confirmed on Skoda Rapid", false, mQBEasyCodingItem, mQBEasyLightCoding)
		{
			Translations = 
			{
				new TranslationItem("ru", "Перемигивание указателей поворота с LED ДХО", "Совместимость: Skoda Rapid 2016-2020")
			}
		};
	}

	public static ICodingContainer PQ26_BlinkRearSideLightsWithTurnLight()
	{
		int target_dimming = 0;
		MQB_LightFunction.FromValue("00");
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("02");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("04");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0567", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = left_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0568", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = right_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding3 = new MQBEasyLightCoding("0564", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = left_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding4 = new MQBEasyLightCoding("0565", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = right_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Blink rear side lights with turn lights", "PQ26: Skoda Rapid 2020+", false, mQBEasyLightCoding, mQBEasyLightCoding2, mQBEasyLightCoding3, mQBEasyLightCoding4)
		{
			Translations = 
			{
				new TranslationItem("ru", "Перемигивание задних габаритов с указателем поворота [Skoda Rapid 2020+]", "PQ26: Skoda Rapid 2020")
			}
		};
	}

	public static ICodingContainer PQ26_DimmRearSideLightsWithTurnLight()
	{
		int target_dimming = 35;
		MQB_LightFunction.FromValue("00");
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("02");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("04");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0567", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = left_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0568", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = right_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding3 = new MQBEasyLightCoding("0564", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = left_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding4 = new MQBEasyLightCoding("0565", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = right_func;
			config.DimmwertGH = target_dimming;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Dimm rear side lights with turn lights (Audi style)", "PQ26: Skoda Rapid 2020+", false, mQBEasyLightCoding, mQBEasyLightCoding2, mQBEasyLightCoding3, mQBEasyLightCoding4)
		{
			Translations = 
			{
				new TranslationItem("ru", "Притухание задних габаритов с указателем поворота (Audi стиль) [Skoda Rapid 2020+]", "PQ26: Skoda Rapid 2020")
			}
		};
	}

	public static ICodingContainer PQ26_TurnOnStopSignalWhenDoorOpened()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("38");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("39");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0564", (MQB_LightConfiguration config) =>
		{
			config.FunctionD = left_func;
			config.DimmwertCD = 127;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionD = off_func;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0565", (MQB_LightConfiguration config) =>
		{
			config.FunctionD = right_func;
			config.DimmwertCD = 127;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionD = off_func;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Turn on stop lights on the side of opened door", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение стоп-сигнала со стороны открытой двери ", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_DimmingDRLWhenTurnLightsOn()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("3C");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("3D");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0554", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = left_func;
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = off_func;
			config.DimmwertCD = 0;
		}, (MQB_LightConfiguration config) => (config.FunctionG == left_func && config.DimmwertGH == 0 && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0555", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = right_func;
			config.DimmwertGH = 0;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = off_func;
			config.DimmwertCD = 0;
		}, (MQB_LightConfiguration config) => (config.FunctionG == left_func && config.DimmwertGH == 0 && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "LED DRL dimming when turn signal flashing", "PQ26: Skoda Rapid 2020 (NOT compatible with FULL LED headlights)", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Притухание ДХО при включении указателя поворота (на соответствующей стороне)", "PQ26: Skoda Rapid (не подходит для FULL LED фар)")
			}
		};
	}
}
