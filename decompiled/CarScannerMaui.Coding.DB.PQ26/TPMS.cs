using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.PQ26;

internal class TPMS
{
	public static ICodingContainer TPMS_ActivationStep1()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0600", "03", "40168", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 19, 7, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 15, 3, bitValue: true);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 16, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 16, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 19, 7, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 15, 3, bitValue: false);
			}
			return array;
		});
		MQBAlternativeContainer mQBAlternativeContainer = new MQBAlternativeContainer("0B3D", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			else
			{
				BitHelpers.SwitchBitInByte(array, 7, 0, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 1, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 4, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 5, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 7, 6, bitValue: false);
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer2 = new MQBAlternativeContainer("0B1D", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[7] = 99;
			}
			else
			{
				array[7] = 0;
			}
			return array;
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", mQBAlternativeContainer, mQBAlternativeContainer2);
		MQBAlternativeContainer mQBAlternativeContainer3 = new MQBAlternativeContainer("0B3C", (byte[] data, string value, MQBAlternativeCoding coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[11] = 5;
			}
			else
			{
				array[11] = 0;
			}
			return array;
		}, null);
		MQBAlternativeContainer mQBAlternativeContainer4 = new MQBAlternativeContainer("0B1B", (byte[] data, string value, MQBAlternativeCoding coding) =>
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
		}, null);
		MQBAlternativeCoding mQBAlternativeCoding2 = new MQBAlternativeCoding(VagUnitHelper.GetRequestHeaderForMQBUnit("5F"), VagUnitHelper.GetResponseHeaderForMQBUnit("5F"), "20103", mQBAlternativeContainer3, mQBAlternativeContainer4);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0600", "17", "", "5JA920", (byte[] data, string value, MQBEasyCodingItem coding) =>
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
		});
		return new MQBMultipleCoding(CodingGroup.TPMS, "Indirect TPMS system activation (part #1)", "Uses ABS sensors to warn about low pressure in tires.", false, mQBEasyCodingItem, mQBAlternativeCoding, mQBAlternativeCoding2, mQBEasyCodingItem2)
		{
			InnerDescription = "After applying first part, turn off your car, lock it and wait for 10 minutes before applying second part.\nOn most of cars there's no need to apply part 2.",
			Translations = 
			{
				new TranslationItem("ru", "Активация системы TPMS по датчикам ABS (часть 1)", "TPMS = система мониторинга давления в шинах.", "После применения первой части следует выключить автомобиль, поставить его на охрану и подождать 10 минут.\nНа многих автомобилях система TPMS работает и без применения второй части.")
			}
		};
	}

	public static ICodingContainer TPMS_ActivationStep2()
	{
		MQBEasyCodingItem mQBEasyCodingItem = new MQBEasyCodingItem("0E00", "03", "20103", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 2;
			}
			else
			{
				array[0] = 2;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem coding) => MQBAdaptationTemplate.EnableOption.Value);
		MQBEasyCodingItem mQBEasyCodingItem2 = new MQBEasyCodingItem("0E26", "03", "20103", "", (byte[] data, string value, MQBEasyCodingItem coding) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.EnableOption.Value)
			{
				array[0] = 2;
			}
			else
			{
				array[0] = 2;
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem coding) => MQBAdaptationTemplate.EnableOption.Value);
		return new MQBMultipleCoding(CodingGroup.TPMS, "Indirect TPMS system activation (part #2)", "Uses ABS sensors to warn about low pressure in tires.\nThis part should be applied only after a cycle of restarting all modules on your car.", false, mQBEasyCodingItem, mQBEasyCodingItem2)
		{
			InnerDescription = "After applying first part, turn off your car, lock it and wait for 10 minutes before applying second part.\nOn most of cars there's no need to apply part 2.",
			Translations = 
			{
				new TranslationItem("ru", "Активация системы TPMS по датчикам ABS (часть 2)", "TPMS = система мониторинга давления в шинах.", "После применения первой части следует выключить автомобиль, поставить его на охрану и подождать 10 минут.\nНа многих автомобилях система TPMS работает и без применения второй части.")
			}
		};
	}
}
