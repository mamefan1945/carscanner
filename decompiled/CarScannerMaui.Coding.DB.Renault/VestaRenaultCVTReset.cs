using System;
using System.Globalization;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.Renault;

internal static class VestaRenaultCVTReset
{
	public static ICodingContainer VestaRenaultCVTResetProcedure()
	{
		return new CustomizableCodingTemplate
		{
			Group = CodingGroup.ServiceProcedures,
			Name = "Jatco CVT: Сброс счетчика старения масла вариатора",
			Description = "Jatco JF015E CVT",
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			PasswordVisible = false,
			ReadModeAndAddress = "",
			WriteModeAndAddress = "3B",
			ValueType = AdaptationValueTypes.OptionType,
			OpenSessionCommand = "10C0",
			MakeChangesToInitialData = false,
			Options = 
			{
				new MQBAdaptationOption("Сбросить", "0200000000")
			}
		};
	}

	public static ICodingContainer VestaRenaultCVTSetDateOfServiceProcedure()
	{
		CustomizableCodingTemplate customizableCodingTemplate = new CustomizableCodingTemplate
		{
			Group = CodingGroup.ServiceProcedures,
			Name = "Jatco CVT: Установить дату последнего обслуживания",
			Description = "Jatco JF015E CVT",
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			PasswordVisible = false,
			ReadModeAndAddress = "",
			WriteModeAndAddress = "3B",
			ValueType = AdaptationValueTypes.OptionType,
			OpenSessionCommand = "10C0",
			MakeChangesToInitialData = false
		};
		DateTime nowSafe = DateTimeNowHelper.NowSafe;
		int num = int.Parse(nowSafe.Year.ToString().Substring(2), NumberStyles.None);
		customizableCodingTemplate.Options.Add(new MQBAdaptationOption("Сегодня", "B0" + nowSafe.Day.ToString("X2") + nowSafe.Month.ToString("X2") + num.ToString("X2")));
		return customizableCodingTemplate;
	}

	public static ICodingContainer VestaRenaultCVTResetECU()
	{
		CustomizableCodingTemplate customizableCodingTemplate = new CustomizableCodingTemplate
		{
			Group = CodingGroup.ServiceProcedures,
			Name = "Jatco CVT: Сброс ЭБУ",
			Description = "Jatco JF015E CVT",
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			PasswordVisible = false,
			ReadModeAndAddress = "",
			WriteModeAndAddress = "11",
			ValueType = AdaptationValueTypes.OptionType,
			OpenSessionCommand = "10C0",
			MakeChangesToInitialData = false
		};
		_ = DateTimeNowHelper.NowSafe;
		customizableCodingTemplate.Options.Add(new MQBAdaptationOption("Сброс", "FF"));
		return customizableCodingTemplate;
	}
}
