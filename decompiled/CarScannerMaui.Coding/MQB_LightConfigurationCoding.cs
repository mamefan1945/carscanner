using System;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding;

internal class MQB_LightConfigurationCoding : MQBAdaptationTemplate
{
	public MQB_LightConfiguration LightConfiguration { get; private set; } = new MQB_LightConfiguration();

	public MQB_LightConfigurationCoding(string name, string description, string address, params TranslationItem[] translations)
	{
		ValueType = AdaptationValueTypes.MQBLightConfiguration;
		Address = address;
		RequestHeader = "70E";
		ResponseHeader = "778";
		Password = "31347";
		Name = name;
		Description = description;
		ValueType = AdaptationValueTypes.MQBLightConfiguration;
		Group = CodingGroup.ManualLightConfiguration;
		foreach (TranslationItem item in translations)
		{
			Translations.Add(item);
		}
	}

	public override async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		CodingRequestResult codingRequestResult = await base.UpdateCurrentState(password);
		if (codingRequestResult == CodingRequestResult.Success)
		{
			try
			{
				LightConfiguration.LoadFromData(CurrentState);
			}
			catch (Exception)
			{
				return CodingRequestResult.InitialDataIncorrect;
			}
		}
		return codingRequestResult;
	}

	public override async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		string value2 = BitHelpers.ByteArrayToHexString(LightConfiguration.ApplyToData());
		return await base.Execute(password, value2, UserFriendlyValue, progress, originalData, skipIfTheSameData);
	}

	public static MQB_LightConfigurationCoding GetForTest()
	{
		return new MQB_LightConfigurationCoding("lamp 0", "lamp 0", "0550");
	}

	public static MQB_LightConfigurationCoding[] GetLightConfigurationMQB()
	{
		return new MQB_LightConfigurationCoding[35]
		{
			new MQB_LightConfigurationCoding("0 BLK VL B36", "Usually front left turn signal", "0550", new TranslationItem("ru", "0 BLK VL B36", "Обычно передний левый указатель поворота")),
			new MQB_LightConfigurationCoding("1 BLK VR B20", "Usually front right turn signal", "0551", new TranslationItem("ru", "1 BLK VR B20", "Обычно передний правый указатель поворота")),
			new MQB_LightConfigurationCoding("2 SL VLB10", "Usually front left side light", "0552", new TranslationItem("ru", "2 SL VLB10", "Обычно передний левый габарит")),
			new MQB_LightConfigurationCoding("3 SL VRB21", "Usually front right side light", "0553", new TranslationItem("ru", "3 SL VRB21", "Обычно передний правый габарит")),
			new MQB_LightConfigurationCoding("4 TFL LB4", "Usually front left DRL", "0554", new TranslationItem("ru", "4 TFL LB4", "Обычно передний левый ДХО")),
			new MQB_LightConfigurationCoding("5 TFL RB32", "Usually front right DRL", "0555", new TranslationItem("ru", "5 TFL RB32", "Обычно передний правый ДХО")),
			new MQB_LightConfigurationCoding("6 ABL LC5", "Usually low beam left", "0556", new TranslationItem("ru", "6 ABL LC5", "Обычно ближний свет слева")),
			new MQB_LightConfigurationCoding("7 ABL RB1", "Usually low beam right", "0557", new TranslationItem("ru", "7 ABL RB1", "Обычно ближний свет справа")),
			new MQB_LightConfigurationCoding("8 FL LB39", "Usually high beam left", "0558", new TranslationItem("ru", "8 FL LB39", "Обычно дальний свет слева")),
			new MQB_LightConfigurationCoding("9 FL RB2", "Usually high beam right", "0559", new TranslationItem("ru", "9 FL RB2", "Обычно дальний свет справа")),
			new MQB_LightConfigurationCoding("10 SHUTTER LB23", "Usually low beam left diagnostics", "055A", new TranslationItem("ru", "10 SHUTTER LB23", "Обычно диагностика ближнего света слева")),
			new MQB_LightConfigurationCoding("11 SHUTTER RB22", "Usually low beam right diagnostics", "055B", new TranslationItem("ru", "11 SHUTTER RB22", "Обычно диагностика ближнего света справа")),
			new MQB_LightConfigurationCoding("12 NL LB45", "Usually left fog light", "055C", new TranslationItem("ru", "12 NL LB45", "Обычно левая ПТФ")),
			new MQB_LightConfigurationCoding("13 NL RB5", "Usually right fog light", "055D", new TranslationItem("ru", "13 NL RB5", "Обычно правая ПТФ")),
			new MQB_LightConfigurationCoding("14 LOCKUNLOCK61", "", "055E"),
			new MQB_LightConfigurationCoding("15 35 LED Warnblinktaster C48", "", "055F"),
			new MQB_LightConfigurationCoding("16 BLK SLB35BLK SL KC9", "Usually left part of front DRL (stripes, etc.)", "0560", new TranslationItem("ru", "16 BLK SLB35BLK SL KC9", "Обычно левая часть передних ДХО (реснички и т.п.)")),
			new MQB_LightConfigurationCoding("17 TFL R BLK SRB3TFL R BLK SR KC3", "Usually right part of front DRL (stripes, etc.)", "0561", new TranslationItem("ru", "17 TFL R BLK SRB3TFL R BLK SR KC3", "Обычно правая часть передних ДХО (реснички и т.п.)")),
			new MQB_LightConfigurationCoding("18 BLK HLA60", "Usually rear left turn light", "0562", new TranslationItem("ru", "18 BLK HLA60", "Обычно задний левый указатель поворота")),
			new MQB_LightConfigurationCoding("19 BLK HRC31", "Usually rear right turn light", "0563", new TranslationItem("ru", "19 BLK HRC31", "Обычно задний правый указатель поворота")),
			new MQB_LightConfigurationCoding("20 BR LA71", "Usually left stop-signal", "0564", new TranslationItem("ru", "20 BR LA71", "Обычно левый стоп-сигнал")),
			new MQB_LightConfigurationCoding("21 BR RC8", "Usually right stop-signal", "0565", new TranslationItem("ru", "21 BR RC8", "Обычно правый стоп-сигнал")),
			new MQB_LightConfigurationCoding("22 BR MA57", "", "0566"),
			new MQB_LightConfigurationCoding("23 SL HLC10", "Usually rear left side light", "0567", new TranslationItem("ru", "23 SL HLC10", "Обычно левый задний габарит")),
			new MQB_LightConfigurationCoding("24 SL HRA65", "Usually rear right side light", "0568", new TranslationItem("ru", "24 SL HRA65", "Обычно правый задний габарит")),
			new MQB_LightConfigurationCoding("25 KZL HA59", "Usually number plate light", "0569", new TranslationItem("ru", "25 KZL HA59", "Обычно подсветка номерного знака")),
			new MQB_LightConfigurationCoding("26 NSL LA72", "Usually rear left fog light", "056A", new TranslationItem("ru", "26 NSL LA72", "Обычно левая задняя ПТФ")),
			new MQB_LightConfigurationCoding("27 NSL RC6", "Usually rear right fog light", "056B", new TranslationItem("ru", "27 NSL RC6", "Обычно правая задняя ПТФ")),
			new MQB_LightConfigurationCoding("28 RFL LC11", "Usually rear left reverse light", "056C", new TranslationItem("ru", "28 RFL LC11", "Обычно левый фонарь заднего хода")),
			new MQB_LightConfigurationCoding("29 RFL RA64", "Usually rear right reverse light", "056D", new TranslationItem("ru", "29 RFL RA64", "Обычно правый фонарь заднего хода")),
			new MQB_LightConfigurationCoding("30 FR LC72", "Usually foot light", "056E", new TranslationItem("ru", "30 FR LC72", "Обычно освещение пространства для ног")),
			new MQB_LightConfigurationCoding("31 AMBL 1C61", "", "056F"),
			new MQB_LightConfigurationCoding("32 AMBL 2C35", "", "0570"),
			new MQB_LightConfigurationCoding("33 AMBL 3C36", "", "0571"),
			new MQB_LightConfigurationCoding("34 AMBL 4C37", "", "0572")
		};
	}

	public static MQB_LightConfigurationCoding[] GetLightConfigurationPQ26()
	{
		return new MQB_LightConfigurationCoding[36]
		{
			new MQB_LightConfigurationCoding("0 BLK VL B35", "Usually front left turn signal", "0550", new TranslationItem("ru", "0 BLK VL B35", "Обычно передний левый указатель поворота")),
			new MQB_LightConfigurationCoding("1 BLK VR B23", "Usually front right turn signal", "0551", new TranslationItem("ru", "1 BLK VR B23", "Обычно передний правый указатель поворота")),
			new MQB_LightConfigurationCoding("2 SL VL B22", "Usually front left side light", "0552", new TranslationItem("ru", "2 SL VL B22", "Обычно передний левый габарит")),
			new MQB_LightConfigurationCoding("3 SL VRB36", "Usually front right side light", "0553", new TranslationItem("ru", "3 SL VRB36", "Обычно передний правый габарит")),
			new MQB_LightConfigurationCoding("4 TFL LB43", "Usually front left DRL", "0554", new TranslationItem("ru", "4 TFL LB43", "Обычно передний левый ДХО")),
			new MQB_LightConfigurationCoding("5 TFL RB6", "Usually front right DRL", "0555", new TranslationItem("ru", "5 TFL RB6", "Обычно передний правый ДХО")),
			new MQB_LightConfigurationCoding("6 ABL LB44", "Usually low beam left", "0556", new TranslationItem("ru", "6 ABL LB44", "Обычно ближний свет слева")),
			new MQB_LightConfigurationCoding("7 ABL RB5", "Usually low beam right", "0557", new TranslationItem("ru", "7 ABL RB5", "Обычно ближний свет справа")),
			new MQB_LightConfigurationCoding("8 FL LB42", "Usually high beam left", "0558", new TranslationItem("ru", "8 FL L42", "Обычно дальний свет слева")),
			new MQB_LightConfigurationCoding("9 FL RB7", "Usually high beam right", "0559", new TranslationItem("ru", "9 FL RB7", "Обычно дальний свет справа")),
			new MQB_LightConfigurationCoding("10", "", "055A"),
			new MQB_LightConfigurationCoding("11 WARNBLK TASTER C54", "", "055B", new TranslationItem("ru", "11 WARNBLK TASTER C54", "Световая сигнализация")),
			new MQB_LightConfigurationCoding("12 NL LB40", "Usually left fog light", "055C", new TranslationItem("ru", "12 NL LB40", "Обычно левая ПТФ")),
			new MQB_LightConfigurationCoding("13 NL RB3", "Usually right fog light", "055D", new TranslationItem("ru", "13 NL RB3", "Обычно правая ПТФ")),
			new MQB_LightConfigurationCoding("14 LOCKUNLOCK61", "", "055E", new TranslationItem("ru", "14 LOCKUNLOCK61", "Обычно светодиод открытия/закрытия центрального замка ")),
			new MQB_LightConfigurationCoding("15 SAFE LED C55", "", "055F", new TranslationItem("ru", "15 SAFE LED C55", "Светодиод охраны на двери")),
			new MQB_LightConfigurationCoding("16 BLK SLC11", "Left side turn light", "0580", new TranslationItem("ru", "16 BLK SLC11", "Левый боковой указатель поворота")),
			new MQB_LightConfigurationCoding("17 BLK SR A72", "Right side turn light", "0582", new TranslationItem("ru", "17 BLK SR A72", "Правый боковой указатель поворота")),
			new MQB_LightConfigurationCoding("18 BLK HLA71", "Usually rear left turn light", "0583", new TranslationItem("ru", "18 BLK HLA71", "Обычно задний левый указатель поворота")),
			new MQB_LightConfigurationCoding("19 BLK HRC8", "Usually rear right turn light", "0581", new TranslationItem("ru", "19 BLK HRC8", "Обычно задний правый указатель поворота")),
			new MQB_LightConfigurationCoding("20 BR LA70", "Usually left stop-signal", "0564", new TranslationItem("ru", "20 BR LA70", "Обычно левый стоп-сигнал")),
			new MQB_LightConfigurationCoding("21 BR RC8", "Usually right stop-signal", "0565", new TranslationItem("ru", "21 BR RC8", "Обычно правый стоп-сигнал")),
			new MQB_LightConfigurationCoding("22 BR MC9", "Usually 3rd stop-signal", "0566", new TranslationItem("ru", "22 BR MC9", "Обычно дополнительный стоп-сигнал")),
			new MQB_LightConfigurationCoding("23 SL HLC7", "Usually rear left side light", "0567", new TranslationItem("ru", "23 SL HLC7", "Обычно левый задний габарит")),
			new MQB_LightConfigurationCoding("24 SL HRA69", "Usually rear right side light", "0568", new TranslationItem("ru", "24 SL HRA69", "Обычно правый задний габарит")),
			new MQB_LightConfigurationCoding("25 KZL HA60", "Usually number plate light", "0569", new TranslationItem("ru", "25 KZL HA60", "Обычно подсветка номерного знака")),
			new MQB_LightConfigurationCoding("26 NSL A65", "Usually rear left fog light", "056A", new TranslationItem("ru", "26 NSL A65", "Обычно левая задняя ПТФ")),
			new MQB_LightConfigurationCoding("27 KL58XS C67", "Terminal 58xs dimmer ", "056B", new TranslationItem("ru", "27 KL58XS C67", "Обычно  Terminal 58xs dimmer ")),
			new MQB_LightConfigurationCoding("28 RFL C3", "Usually rear left reverse light", "056C", new TranslationItem("ru", "28 RFL C3", "Обычно левый фонарь заднего хода")),
			new MQB_LightConfigurationCoding("29 KL30G A69", "Usually inside locker lights", "056D", new TranslationItem("ru", "29 KL30G A69", "Обычно плафон освещения вещевого ящика")),
			new MQB_LightConfigurationCoding("30 INNENLICHT A68", "Usually foot light", "056E", new TranslationItem("ru", "30 INNENLICHT A68", "Обычно освещение пространства для ног")),
			new MQB_LightConfigurationCoding("31 AMBL 1C65", "", "056F"),
			new MQB_LightConfigurationCoding("32 AMBL 2C64", "", "0570"),
			new MQB_LightConfigurationCoding("33 AMBL 3C72", "", "0571"),
			new MQB_LightConfigurationCoding("34 AMBL 4C71", "", "0572"),
			new MQB_LightConfigurationCoding("35 LED Warnblinktaster C48", "", "055F")
		};
	}
}
