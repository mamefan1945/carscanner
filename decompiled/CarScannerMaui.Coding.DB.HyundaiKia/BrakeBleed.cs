using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal static class BrakeBleed
{
	public static HyundaiKiaCyclingProcedurePrimitive PicantoTA()
	{
		HyundaiKiaCyclingProcedurePrimitive hyundaiKiaCyclingProcedurePrimitive = new HyundaiKiaCyclingProcedurePrimitive(new string[2] { "3019110102", "3019110202" }, "7D1", "7D9", "1081;1090", 5000, 60, finishWithLast: true);
		string text = "Kia Picanto TA, Kia Ceed ED, Kia Ceed JD, Kia Soul PS, Kia Venga, Kia Carnival YP, Kia Cerato YD (var.1)";
		hyundaiKiaCyclingProcedurePrimitive.Name = "Brake system bleed: " + text;
		hyundaiKiaCyclingProcedurePrimitive.InnerDescription = "WARNING! OPERATIONS WITH BRAKE SYSTEM ARE EXTREMELY DANGEROUS AND COULD LEAD TO ACCIDENTS!" + SupportedItemsDetectorBase.GetAccessKeyWarning;
		hyundaiKiaCyclingProcedurePrimitive.Group = CodingGroup.Brakes;
		hyundaiKiaCyclingProcedurePrimitive.Translations.Add(new TranslationItem("ru", "Прокачка тормозной системы: " + text, "", "ВНИМАНИЕ! ЛЮБЫЕ ОПЕРАЦИИ С ТОРМОЗНОЙ СИСТЕМОЙ ЧРЕЗВЫЧАЙНО ОПАСНЫ! НЕКВАЛИФИЦИРОВАННОЕ ПРОВЕДЕНИЕ РАБОТ С ТОРМОЗНОЙ СИСТЕМОЙ МОЖЕТ ПРИВЕСТИ К ДТП!" + SupportedItemsDetectorBase.GetAccessKeyWarningRu));
		return hyundaiKiaCyclingProcedurePrimitive;
	}

	public static HyundaiKiaCyclingProcedurePrimitive PicantoJA()
	{
		HyundaiKiaCyclingProcedurePrimitive hyundaiKiaCyclingProcedurePrimitive = new HyundaiKiaCyclingProcedurePrimitive(new string[2] { "2FF01E03AA4C", "2FF01E00AA4C" }, "7D1", "7D9", "1003;1003", 5000, 60, finishWithLast: true);
		string text = "Kia Picanto JA, Kia RIO SC, Kia RIO YB";
		hyundaiKiaCyclingProcedurePrimitive.Name = "Brake system bleed: " + text;
		hyundaiKiaCyclingProcedurePrimitive.InnerDescription = "WARNING! OPERATIONS WITH BRAKE SYSTEM ARE EXTREMELY DANGEROUS AND COULD LEAD TO ACCIDENTS!";
		hyundaiKiaCyclingProcedurePrimitive.Group = CodingGroup.Brakes;
		hyundaiKiaCyclingProcedurePrimitive.Translations.Add(new TranslationItem("ru", "Прокачка тормозной системы: " + text, "", "ВНИМАНИЕ! ЛЮБЫЕ ОПЕРАЦИИ С ТОРМОЗНОЙ СИСТЕМОЙ ЧРЕЗВЫЧАЙНО ОПАСНЫ! НЕКВАЛИФИЦИРОВАННОЕ ПРОВЕДЕНИЕ РАБОТ С ТОРМОЗНОЙ СИСТЕМОЙ МОЖЕТ ПРИВЕСТИ К ДТП!"));
		return hyundaiKiaCyclingProcedurePrimitive;
	}

	public static HyundaiKiaCyclingProcedurePrimitive RioFB()
	{
		HyundaiKiaCyclingProcedurePrimitive hyundaiKiaCyclingProcedurePrimitive = new HyundaiKiaCyclingProcedurePrimitive(new string[2] { "2FF06F03FFF019", "2FF06F00FFF019" }, "7D1", "7D9", "1003;1003", 5000, 60, finishWithLast: true);
		string text = "Kia RIO FB, Kia SPORTAGE QL, Kia STINGER CK, Kia Cadenza YG, Kia OPTIMA TF";
		hyundaiKiaCyclingProcedurePrimitive.Name = "Brake system bleed: " + text;
		hyundaiKiaCyclingProcedurePrimitive.InnerDescription = "WARNING! OPERATIONS WITH BRAKE SYSTEM ARE EXTREMELY DANGEROUS AND COULD LEAD TO ACCIDENTS!";
		hyundaiKiaCyclingProcedurePrimitive.Group = CodingGroup.Brakes;
		hyundaiKiaCyclingProcedurePrimitive.Translations.Add(new TranslationItem("ru", "Прокачка тормозной системы: " + text, "", "ВНИМАНИЕ! ЛЮБЫЕ ОПЕРАЦИИ С ТОРМОЗНОЙ СИСТЕМОЙ ЧРЕЗВЫЧАЙНО ОПАСНЫ! НЕКВАЛИФИЦИРОВАННОЕ ПРОВЕДЕНИЕ РАБОТ С ТОРМОЗНОЙ СИСТЕМОЙ МОЖЕТ ПРИВЕСТИ К ДТП!"));
		return hyundaiKiaCyclingProcedurePrimitive;
	}

	public static HyundaiKiaCyclingProcedurePrimitive RioQBR()
	{
		HyundaiKiaCyclingProcedurePrimitive hyundaiKiaCyclingProcedurePrimitive = new HyundaiKiaCyclingProcedurePrimitive(new string[2] { "30F000F019FF", "30F011F019FF" }, "7D1", "7D9", "1081;1090", 5000, 60, finishWithLast: false);
		string text = "Kia Rio QBR, Kia Rio UB, Kia CERATO TD, Kia SORENTO XM, Kia SOUL AM, Kia SPORTAGE SL, Kia QUORIS KH, Kia Cadenza VG, Kia CARENS RP";
		hyundaiKiaCyclingProcedurePrimitive.Name = "Brake system bleed: " + text;
		hyundaiKiaCyclingProcedurePrimitive.InnerDescription = "WARNING! OPERATIONS WITH BRAKE SYSTEM ARE EXTREMELY DANGEROUS AND COULD LEAD TO ACCIDENTS!";
		hyundaiKiaCyclingProcedurePrimitive.Group = CodingGroup.Brakes;
		hyundaiKiaCyclingProcedurePrimitive.Translations.Add(new TranslationItem("ru", "Прокачка тормозной системы: " + text, "", "ВНИМАНИЕ! ЛЮБЫЕ ОПЕРАЦИИ С ТОРМОЗНОЙ СИСТЕМОЙ ЧРЕЗВЫЧАЙНО ОПАСНЫ! НЕКВАЛИФИЦИРОВАННОЕ ПРОВЕДЕНИЕ РАБОТ С ТОРМОЗНОЙ СИСТЕМОЙ МОЖЕТ ПРИВЕСТИ К ДТП!"));
		return hyundaiKiaCyclingProcedurePrimitive;
	}

	public static HyundaiKiaCyclingProcedurePrimitive CeratoYD()
	{
		HyundaiKiaCyclingProcedurePrimitive hyundaiKiaCyclingProcedurePrimitive = new HyundaiKiaCyclingProcedurePrimitive(new string[2] { "2FF022030102", "2FF022030202" }, "7D1", "7D9", "1001;1003", 5000, 60, finishWithLast: false);
		string text = "KIA CERATO YD (var.2), Kia SORENTO UM, Kia OPTIMA JF";
		hyundaiKiaCyclingProcedurePrimitive.Name = "Brake system bleed: " + text;
		hyundaiKiaCyclingProcedurePrimitive.InnerDescription = "WARNING! OPERATIONS WITH BRAKE SYSTEM ARE EXTREMELY DANGEROUS AND COULD LEAD TO ACCIDENTS!";
		hyundaiKiaCyclingProcedurePrimitive.Group = CodingGroup.Brakes;
		hyundaiKiaCyclingProcedurePrimitive.Translations.Add(new TranslationItem("ru", "Прокачка тормозной системы: " + text, "", "ВНИМАНИЕ! ЛЮБЫЕ ОПЕРАЦИИ С ТОРМОЗНОЙ СИСТЕМОЙ ЧРЕЗВЫЧАЙНО ОПАСНЫ! НЕКВАЛИФИЦИРОВАННОЕ ПРОВЕДЕНИЕ РАБОТ С ТОРМОЗНОЙ СИСТЕМОЙ МОЖЕТ ПРИВЕСТИ К ДТП!"));
		return hyundaiKiaCyclingProcedurePrimitive;
	}
}
