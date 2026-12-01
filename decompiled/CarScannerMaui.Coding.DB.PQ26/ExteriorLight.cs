using System;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal static class ExteriorLight
{
	public static ICodingContainer PQ26_DisableLicensePlateLightWhenTailgateIsOpened()
	{
		return new MQBEasyCodingItem(CodingGroup.ExteriorLights, "Disable license plate light when tailgate is opened", "", "0569", "70E", "778", "31347", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration();
				mQB_LightConfiguration.LoadFromData(array);
				mQB_LightConfiguration.LightControlAB = MQB_LightConfiguration.LightControl.IfBootIsClosed;
				return mQB_LightConfiguration.ApplyToData();
			}
			MQB_LightConfiguration mQB_LightConfiguration2 = new MQB_LightConfiguration();
			mQB_LightConfiguration2.LoadFromData(array);
			mQB_LightConfiguration2.LightControlAB = MQB_LightConfiguration.LightControl.Always;
			return mQB_LightConfiguration2.ApplyToData();
		}, null, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Отключение освещения номерного знака при открытии багажника")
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

	public static ICodingContainer PQ26_Corner()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("16");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("17");
		MQB_LightFunction disabled_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("055C", (MQB_LightConfiguration config) =>
		{
			if (config.FunctionB == disabled_func || config.FunctionB == left_func)
			{
				config.FunctionB = left_func;
				if (config.DimmwertAB < 100)
				{
					config.DimmwertAB = 100;
				}
			}
			else if (config.FunctionC == disabled_func || config.FunctionC == left_func)
			{
				config.FunctionD = left_func;
				if (config.DimmwertCD < 100)
				{
					config.DimmwertCD = 100;
				}
				config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else if (config.FunctionD == disabled_func || config.FunctionD == left_func)
			{
				config.FunctionD = left_func;
				if (config.DimmwertCD < 100)
				{
					config.DimmwertCD = 100;
				}
				config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
		}, (MQB_LightConfiguration config) =>
		{
			if (config.FunctionB == left_func)
			{
				config.FunctionB = disabled_func;
			}
			if (config.FunctionC == left_func)
			{
				config.FunctionC = disabled_func;
				if (config.FunctionD == disabled_func)
				{
					config.DimmwertCD = 0;
				}
			}
			if (config.FunctionD == left_func)
			{
				config.FunctionD = disabled_func;
			}
			config.FunctionD = MQB_LightFunction.FromValue(0);
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("055D", (MQB_LightConfiguration config) =>
		{
			if (config.FunctionB == disabled_func || config.FunctionB == right_func)
			{
				config.FunctionB = right_func;
				if (config.DimmwertAB < 100)
				{
					config.DimmwertAB = 100;
				}
			}
			else if (config.FunctionC == disabled_func || config.FunctionC == right_func)
			{
				config.FunctionD = right_func;
				if (config.DimmwertCD < 100)
				{
					config.DimmwertCD = 100;
				}
				config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
			else if (config.FunctionD == disabled_func || config.FunctionD == right_func)
			{
				config.FunctionD = right_func;
				if (config.DimmwertCD < 100)
				{
					config.DimmwertCD = 100;
				}
				config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			}
		}, (MQB_LightConfiguration config) =>
		{
			if (config.FunctionB == right_func)
			{
				config.FunctionB = disabled_func;
			}
			if (config.FunctionC == right_func)
			{
				config.FunctionC = disabled_func;
				if (config.FunctionD == disabled_func)
				{
					config.DimmwertCD = 0;
				}
			}
			if (config.FunctionD == right_func)
			{
				config.FunctionD = disabled_func;
			}
			config.FunctionD = MQB_LightFunction.FromValue(0);
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Corner function with front fog lights", "PQ26, Confirmed on Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Функция CORNER (подсвечивание поворотов противотуманными фарами)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer CornerRegulation()
	{
		return ExteriorLights.CornerRegulation();
	}

	public static ICodingContainer PQ26_RearSideLightsAsDRL()
	{
		MQB_LightFunction drl_func = MQB_LightFunction.FromValue("14");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0567", (MQB_LightConfiguration config) =>
		{
			config.FunctionD = drl_func;
			config.DimmwertCD = 75;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionD = MQB_LightFunction.FromValue("00");
			config.DimmwertCD = 75;
		}, (MQB_LightConfiguration config) => (config.FunctionD == drl_func && config.DimmwertCD == 75) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0568", (MQB_LightConfiguration config) =>
		{
			config.FunctionD = drl_func;
			config.DimmwertCD = 75;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionD = MQB_LightFunction.FromValue("00");
			config.DimmwertCD = 75;
		}, (MQB_LightConfiguration config) => (config.FunctionD == drl_func && config.DimmwertCD == 75) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Rear side lights active with DRL", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение задних габаритов в режиме ДХО (без подсветки номера и приборки)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_StroboscopeEffectFogLightHighBeam()
	{
		MQB_LightFunction headlight_func = MQB_LightFunction.FromValue("0F");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("055C", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = headlight_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionG == headlight_func && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("055D", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = headlight_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionG == headlight_func && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Stroboscope effect when blinking high beam + front fog lights", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Стробоскоп: ПТФ – Дальний свет (при моргании дальним)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_FogLightsWithHighBeam()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("0D");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("0E");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("055C", (MQB_LightConfiguration config) =>
		{
			config.FunctionH = left_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			config.DimmwertGH = 100;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionH = off_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			config.DimmwertGH = 0;
		}, null);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("055D", (MQB_LightConfiguration config) =>
		{
			config.FunctionH = right_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
			config.DimmwertGH = 100;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionH = off_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
			config.DimmwertGH = 0;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Activate fog lights with high beam", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Противотуманные фары включаются вместе с дальним светом", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_StroboscopeEffectLowBeamHighBeam()
	{
		MQB_LightFunction headlight_func = MQB_LightFunction.FromValue("0F");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0556", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = headlight_func;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = MQB_LightFunction.FromValue("00");
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionC == headlight_func && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0557", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = headlight_func;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = MQB_LightFunction.FromValue("00");
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionC == headlight_func && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Stroboscope effect when blinking high beam + low beam", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Стробоскоп: Ближний свет – Дальний свет (при моргании дальним)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_StroboscopeEffectLEDDRLHighBeam()
	{
		MQB_LightFunction headlight_func = MQB_LightFunction.FromValue("0F");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0554", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = headlight_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionG == headlight_func && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0555", (MQB_LightConfiguration config) =>
		{
			config.FunctionG = headlight_func;
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = MQB_LightFunction.FromValue("00");
			config.DimmingDirectionGH = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionG == headlight_func && config.DimmingDirectionGH == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Stroboscope effect when blinking high beam + LED DRL", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Стробоскоп: LED ДХО – Дальний свет (при моргании дальним)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer CornerUpperSpeedThreshold()
	{
		return ExteriorLights.CornerUpperSpeedThreshold();
	}

	public static ICodingContainer PQ26_LEDDRL_WithLowBeam()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("0B");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("0C");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0554", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = left_func;
			config.DimmwertCD = 127;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = off_func;
			config.DimmwertCD = 0;
		}, (MQB_LightConfiguration config) => (config.FunctionG == left_func && config.DimmwertCD == 127) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0555", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = right_func;
			config.DimmwertCD = 127;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionG = off_func;
			config.DimmwertCD = 0;
		}, (MQB_LightConfiguration config) => (config.FunctionG == right_func && config.DimmwertCD == 127) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "LED DRL working with low beam", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "ДХО (LED) совместно с фарами ближнего света", "PQ26: Skoda Rapid")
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
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "LED DRL dimming when turn signal flashing", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Притухание ДХО при включении указателя поворота (на соответствующей стороне)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_BlinkDRLWithTurnLights()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("03");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("05");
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
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Blink DRL with turn signal", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Мигание ДХО вместе с указателем поворота", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_FrontSideLightDimmingWithTurnLights()
	{
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("3C");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("3D");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0552", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = left_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = off_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionE == left_func && config.DimmwertEF == 0 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0553", (MQB_LightConfiguration config) =>
		{
			config.FunctionE = right_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionE = off_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionE == right_func && config.DimmwertEF == 0 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Front side light dimming when turn signal blinking", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Притухание передних габаритов на стороне работающего указателя поворота", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_USStandlichts()
	{
		MQB_LightFunction standlicht = MQB_LightFunction.FromValue("08");
		MQB_LightFunction left_func = MQB_LightFunction.FromValue("03");
		MQB_LightFunction right_func = MQB_LightFunction.FromValue("05");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0550", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = standlicht;
			config.DimmwertCD = 35;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			config.FunctionE = left_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			config.FunctionE = off_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionC == standlicht && config.DimmwertCD == 35 && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Maximize && config.FunctionE == left_func && config.DimmwertEF == 0 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0551", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = standlicht;
			config.DimmwertCD = 35;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			config.FunctionE = right_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Minimize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
			config.FunctionE = off_func;
			config.DimmwertEF = 0;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionC == standlicht && config.DimmwertCD == 35 && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Maximize && config.FunctionE == right_func && config.DimmwertEF == 0 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Minimize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "US-style sidelight with turn signals", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Габаритные огни через указатели поворота в половину накала (американский стиль)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_USStandlichtsOnlyWhenLightInSideLightsPosition()
	{
		MQB_LightFunction standlicht_vorn = MQB_LightFunction.FromValue("1F");
		MQB_LightFunction left_Abblendlicht = MQB_LightFunction.FromValue("0B");
		MQB_LightFunction left_blinken_dunkel = MQB_LightFunction.FromValue("03");
		MQB_LightFunction left_blinken_hell = MQB_LightFunction.FromValue("02");
		MQB_LightFunction right_Abblendlicht = MQB_LightFunction.FromValue("0C");
		MQB_LightFunction right_blinken_dunkel = MQB_LightFunction.FromValue("05");
		MQB_LightFunction right_blinken_hell = MQB_LightFunction.FromValue("04");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0550", (MQB_LightConfiguration config) =>
		{
			config.FunctionA = standlicht_vorn;
			config.DimmwertAB = 35;
			config.FunctionC = left_Abblendlicht;
			config.FunctionD = left_blinken_dunkel;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Minimize;
			config.FunctionE = left_blinken_hell;
			config.DimmwertEF = 100;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(BitHelpers.ConvertHexToBytesX("0C340014020064000000000000000000"));
			config.FunctionA = mQB_LightConfiguration.FunctionA;
			config.DimmwertAB = mQB_LightConfiguration.DimmwertAB;
			config.FunctionC = mQB_LightConfiguration.FunctionC;
			config.FunctionD = mQB_LightConfiguration.FunctionD;
			config.DimmwertCD = mQB_LightConfiguration.DimmwertCD;
			config.DimmingDirectionCD = mQB_LightConfiguration.DimmingDirectionCD;
			config.FunctionE = mQB_LightConfiguration.FunctionE;
			config.DimmwertEF = mQB_LightConfiguration.DimmwertEF;
			config.DimmingDirectionEF = mQB_LightConfiguration.DimmingDirectionEF;
		}, (MQB_LightConfiguration config) => (config.FunctionA == standlicht_vorn && config.DimmwertAB == 35 && config.FunctionC == left_Abblendlicht && config.FunctionD == left_blinken_dunkel && config.DimmwertCD == 0 && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Minimize && config.FunctionE == left_blinken_hell && config.DimmwertEF == 100 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Maximize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0551", (MQB_LightConfiguration config) =>
		{
			config.FunctionA = standlicht_vorn;
			config.DimmwertAB = 35;
			config.FunctionC = right_Abblendlicht;
			config.FunctionD = right_blinken_dunkel;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Minimize;
			config.FunctionE = right_blinken_hell;
			config.DimmwertEF = 100;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			MQB_LightConfiguration mQB_LightConfiguration = new MQB_LightConfiguration(BitHelpers.ConvertHexToBytesX("0C3E0015040064000000000000000000"));
			config.FunctionA = mQB_LightConfiguration.FunctionA;
			config.DimmwertAB = mQB_LightConfiguration.DimmwertAB;
			config.FunctionC = mQB_LightConfiguration.FunctionC;
			config.FunctionD = mQB_LightConfiguration.FunctionD;
			config.DimmwertCD = mQB_LightConfiguration.DimmwertCD;
			config.DimmingDirectionCD = mQB_LightConfiguration.DimmingDirectionCD;
			config.FunctionE = mQB_LightConfiguration.FunctionE;
			config.DimmwertEF = mQB_LightConfiguration.DimmwertEF;
			config.DimmingDirectionEF = mQB_LightConfiguration.DimmingDirectionEF;
		}, (MQB_LightConfiguration config) => (config.FunctionA == standlicht_vorn && config.DimmwertAB == 35 && config.FunctionC == right_Abblendlicht && config.FunctionD == right_blinken_dunkel && config.DimmwertCD == 0 && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Minimize && config.FunctionE == right_blinken_hell && config.DimmwertEF == 100 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Maximize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "US-style sidelight with turn signals (only when light switch in side lights position)", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Габаритные огни через указатели поворота в половину накала (американский стиль, только при положении переключателя света - габаритные огни)", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_BlinkFrontSideLightsWithTurnLights()
	{
		MQB_LightFunction standlicht_vorn = MQB_LightFunction.FromValue("1F");
		MQB_LightFunction left_blinken_dunkel = MQB_LightFunction.FromValue("03");
		MQB_LightFunction blinken_links_aktiv = MQB_LightFunction.FromValue("06");
		MQB_LightFunction right_blinken_dunkel = MQB_LightFunction.FromValue("05");
		MQB_LightFunction blinken_rechts_aktiv = MQB_LightFunction.FromValue("07");
		MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0552", (MQB_LightConfiguration config) =>
		{
			config.FunctionA = standlicht_vorn;
			config.FunctionE = left_blinken_dunkel;
			config.FunctionF = blinken_rechts_aktiv;
			config.DimmwertEF = 100;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
		}, (MQB_LightConfiguration config) => (config.FunctionA == standlicht_vorn && config.FunctionE == left_blinken_dunkel && config.FunctionF == blinken_rechts_aktiv && config.DimmwertEF == 100 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Maximize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0553", (MQB_LightConfiguration config) =>
		{
			config.FunctionA = standlicht_vorn;
			config.FunctionE = right_blinken_dunkel;
			config.FunctionF = blinken_links_aktiv;
			config.DimmwertEF = 100;
			config.DimmingDirectionEF = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
		}, (MQB_LightConfiguration config) => (config.FunctionA == standlicht_vorn && config.FunctionE == right_blinken_dunkel && config.FunctionF == blinken_links_aktiv && config.DimmwertEF == 100 && config.DimmingDirectionEF == MQB_LightConfiguration.DimmingDirection.Maximize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Blink front side lights with turn lights + front side lights turns off when low beam active", "PQ26: Skoda Rapid", true, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Перемигивание передних габаритов в противофазе с указателями поворотов (во время перемигивания на одной стороне — на другой стороне габарит горит) + Гашение передних габаритов при включении ближнего/дальнего света фар", "PQ26: Skoda Rapid")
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
			config.FunctionC = left_func;
			config.DimmwertCD = 100;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionC == left_func && config.DimmwertCD == 100 && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Maximize) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0565", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = right_func;
			config.DimmwertCD = 100;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionC == right_func && config.DimmwertCD == 100 && config.DimmingDirectionCD == MQB_LightConfiguration.DimmingDirection.Maximize) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Turn on stop lights on the side of opened door", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение стоп-сигнала со стороны открытой двери ", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer PQ26_TurnOnSideTurnlightsWhenTailgateOpened()
	{
		MQB_LightFunction open_func = MQB_LightFunction.FromValue("21");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0580", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = open_func;
			config.DimmwertCD = 50;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
		}, (MQB_LightConfiguration config) => (config.FunctionC == open_func && config.DimmwertCD == 50) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0582", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = open_func;
			config.DimmwertCD = 50;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
		}, (MQB_LightConfiguration config) => (config.FunctionC == open_func && config.DimmwertCD == 50) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Turning on side direction indicators when opening the boot", "PQ26: Skoda Rapid", false, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение боковых указателей поворота при открытии багажника", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer TurnOffDRLWhenParkingBrakeOn()
	{
		return ExteriorLights.TurnOffDRLWhenParkingBrakeOn();
	}

	public static ICodingContainer TurnOffDRLWhenLightSwitchOff()
	{
		return ExteriorLights.TurnOffDRLWhenLightSwitchOff();
	}

	public static ICodingContainer DRLSteupInMMI()
	{
		return ExteriorLights.DRLSteupInMMI();
	}

	public static ICodingContainer LimitMaxFrontLights()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A58", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => BitHelpers.GetBit_0_7(data[0], 2) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D01", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 1, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => BitHelpers.GetBit_0_7(data[1], 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title);
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, "Limit the maximum number of simultaneously burning front lights to 2 types", "This is often used for stroboscope effect", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Ограничить максимальное количество одновременно горящих огней спереди до 2 видов", "Используется для создания эффекта стробоскопа")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer ComingHomeWithLightSensor()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				array[3] = 10;
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				array[3] = 0;
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => (!BitHelpers.GetBit_0_7(data[2], 0) && BitHelpers.GetBit_0_7(data[2], 1) && BitHelpers.GetBit_0_7(data[2], 2) && BitHelpers.GetBit_0_7(data[2], 2) && BitHelpers.GetBit_0_7(data[4], 1) && !BitHelpers.GetBit_0_7(data[6], 0) && BitHelpers.GetBit_0_7(data[6], 1) && !BitHelpers.GetBit_0_7(data[6], 2) && data[3] > 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D04", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				array[1] = 10;
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				array[1] = 0;
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => (!BitHelpers.GetBit_0_7(data[0], 0) && BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[0], 2) && BitHelpers.GetBit_0_7(data[2], 0) && data[1] > 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.ExteriorLights, "Coming home activation (with light sensor)", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQB_LightFunction coming_home_func = MQB_LightFunction.FromValue("1E");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0556", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = coming_home_func;
			config.DimmwertCD = 127;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionB == coming_home_func || config.FunctionC == coming_home_func) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0557", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = coming_home_func;
			config.DimmwertCD = 127;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionB == coming_home_func || config.FunctionC == coming_home_func) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Coming home activation (trim with light sensors)", "", false, mQBAlternativeCoding, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация функции Coming home (для комплектации с датчиком света)")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer ComingHomeWithoutLightSensor()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: true);
				array[3] = 10;
				BitHelpers.SwitchBitInByte(array, 4, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 6, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 6, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				array[3] = 0;
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => (BitHelpers.GetBit_0_7(data[2], 0) && !BitHelpers.GetBit_0_7(data[2], 1) && BitHelpers.GetBit_0_7(data[2], 2) && !BitHelpers.GetBit_0_7(data[4], 1) && !BitHelpers.GetBit_0_7(data[6], 0) && BitHelpers.GetBit_0_7(data[6], 1) && !BitHelpers.GetBit_0_7(data[6], 2) && data[3] > 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D04", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				array[1] = 10;
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 3, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				array[3] = 0;
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) => (BitHelpers.GetBit_0_7(data[0], 0) && !BitHelpers.GetBit_0_7(data[0], 1) && BitHelpers.GetBit_0_7(data[0], 2) && !BitHelpers.GetBit_0_7(data[2], 1) && !BitHelpers.GetBit_0_7(data[2], 2) && BitHelpers.GetBit_0_7(data[2], 3) && !BitHelpers.GetBit_0_7(data[2], 4) && data[1] > 0) ? MQBAdaptationTemplate.EnableOption.Title : MQBAdaptationTemplate.DisableOption.Title);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(CodingGroup.ExteriorLights, "Coming home activation (with light sensor)", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQB_LightFunction coming_home_func = MQB_LightFunction.FromValue("1E");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("0556", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = coming_home_func;
			config.DimmwertCD = 127;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionB == coming_home_func || config.FunctionC == coming_home_func) ? true : false);
		MQBEasyLightCoding mQBEasyLightCoding2 = new MQBEasyLightCoding("0557", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = coming_home_func;
			config.DimmwertCD = 127;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) => (config.FunctionB == coming_home_func || config.FunctionC == coming_home_func) ? true : false);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Coming home activation (trim without light sensors)", "", false, mQBAlternativeCoding, mQBEasyLightCoding, mQBEasyLightCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация функции Coming home (для комплектации без датчика света)")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer PQ26_09_LightSensorSensivity()
	{
		MQBAdaptationOption opt_sensitive = new MQBAdaptationOption("Sensitive", "00", new TranslationItem("ru", "Высокая чувствительность"));
		MQBAdaptationOption opt_normal = new MQBAdaptationOption("Normal", "01", new TranslationItem("ru", "Нормально"));
		MQBAdaptationOption opt_non_sensitive = new MQBAdaptationOption("Non sensitive", "10", new TranslationItem("ru", "Низкая чувствительность"));
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_sensitive.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
			}
			else if (value == opt_normal.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: false);
			}
			else if (value == opt_non_sensitive.Value)
			{
				BitHelpers.SwitchBitInByte(array, 2, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 2, 1, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[2], 0) && !BitHelpers.GetBit_0_7(data[2], 1))
			{
				return opt_sensitive.Title;
			}
			if (BitHelpers.GetBit_0_7(data[2], 0) && !BitHelpers.GetBit_0_7(data[2], 1))
			{
				return opt_normal.Title;
			}
			return (!BitHelpers.GetBit_0_7(data[2], 0) && BitHelpers.GetBit_0_7(data[2], 1)) ? opt_non_sensitive.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0D0C", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == opt_sensitive.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			else if (value == opt_normal.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: false);
			}
			else if (value == opt_non_sensitive.Value)
			{
				BitHelpers.SwitchBitInByte(array, 3, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 3, 1, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBAlternativeCoding codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[3], 0) && !BitHelpers.GetBit_0_7(data[3], 1))
			{
				return opt_sensitive.Title;
			}
			if (BitHelpers.GetBit_0_7(data[3], 0) && !BitHelpers.GetBit_0_7(data[3], 1))
			{
				return opt_normal.Title;
			}
			return (!BitHelpers.GetBit_0_7(data[3], 0) && BitHelpers.GetBit_0_7(data[3], 1)) ? opt_non_sensitive.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		});
		return new MQBAlternativeCoding(CodingGroup.Washer, "Light sensor sensivity customization", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Изменение чувствительности датчика света")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer TurnLightsPoliteBlinks()
	{
		return ExteriorLights.TurnLightsPoliteBlinks();
	}

	public static ICodingContainer PQ26_ComingHomeLeavingHomeReverseLight()
	{
		MQB_LightFunction cominghomeFunc = MQB_LightFunction.FromValue("1E");
		MQB_LightFunction off_func = MQB_LightFunction.FromValue("00");
		MQBEasyLightCoding mQBEasyLightCoding = new MQBEasyLightCoding("056C", (MQB_LightConfiguration config) =>
		{
			config.FunctionC = cominghomeFunc;
			config.DimmwertCD = 100;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, (MQB_LightConfiguration config) =>
		{
			config.FunctionC = off_func;
			config.DimmwertCD = 0;
			config.DimmingDirectionCD = MQB_LightConfiguration.DimmingDirection.Maximize;
		}, null);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Turn on stop reverse light with Coming home or Leaving home functions", "PQ26: Skoda Rapid", false, mQBEasyLightCoding)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение лампы заднего хода при работе функций Coming Home/Leaving Home", "PQ26: Skoda Rapid")
			}
		};
	}

	public static ICodingContainer ComingHomeLamps()
	{
		MQBAdaptationOption lowbeam = new MQBAdaptationOption("Low beam", MQBAdaptationTemplate.DisableOption.Value, new TranslationItem("ru", "Ближний свет"));
		MQBAdaptationOption foglight = new MQBAdaptationOption("Fog lights", MQBAdaptationTemplate.EnableOption.Value, new TranslationItem("ru", "Противотуманные фары"));
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A57", (byte[] data, string value, MQBAlternativeCoding codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 4, 0, bitValue: false);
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
		return new MQBAlternativeCoding(CodingGroup.ExteriorLights, "Coming home/Leaving home lights", "", "70E", "778", "31347", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Coming home/Leaving home: выбор фар (ближний свет/ПТФ)")
			},
			RequiresPro = false
		};
	}

	public static ICodingContainer EmergencyBrakingLightsWithTurnSignals()
	{
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A59", "31347", (byte[] data, string value, MQBAlternativeCoding coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit2 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D0C", "31347", (byte[] data, string value, MQBAlternativeCoding coding2) =>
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
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding("09", mQBAlternativeContainerForUnit, mQBAlternativeContainerForUnit2);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit3 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: true, "0A59", "31347", (byte[] data, string value, MQBAlternativeCoding coding2) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, array.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainerForUnit09 mQBAlternativeContainerForUnit4 = new MQBAlternativeContainerForUnit09(RequiresNewBCM: false, "0D21", "31347", (byte[] data, string value, MQBAlternativeCoding coding2) =>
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
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding("09", mQBAlternativeContainerForUnit3, mQBAlternativeContainerForUnit4);
		return new MQBMultipleCoding(CodingGroup.ExteriorLights, "Emergency braking lights", "", false, mQBAlternativeCoding, mQBAlternativeCoding2)
		{
			Translations = 
			{
				new TranslationItem("ru", "Включение аварийной сигнализации при экстренном торможении")
			}
		};
	}
}
