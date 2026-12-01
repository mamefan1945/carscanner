using System;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal static class EngineAndPowertrain
{
	public static MQBEasyCodingItem MQB_44_TorqueSteeringCompensation()
	{
		MQBAdaptationOption ActiveWithLearnedValue = new MQBAdaptationOption(Translate.GetString("codingDB_ActiveWithLearnedValue_Name"), "04");
		MQBAdaptationOption ActiveWithoutLearnedValue = new MQBAdaptationOption(Translate.GetString("codingDB_ActiveWithoutLearnedValue_Name"), "08");
		return new MQBEasyCodingItem(CodingGroup.EngineAndPowertrain, Translate.GetString("codingDB_TorqueSteeringCompensationTsc_Name"), "", "0600", "712", "77C", "19249", "", (byte[] data, string value, MQBEasyCodingItem codingItem) =>
		{
			byte[] array = new byte[data.Length];
			Array.Copy(data, 0, array, 0, data.Length);
			if (value == MQBAdaptationTemplate.DisableOption.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
			}
			else if (value == ActiveWithLearnedValue.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: true);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: false);
			}
			else if (value == ActiveWithoutLearnedValue.Value)
			{
				BitHelpers.SwitchBitInByte(array, 0, 2, bitValue: false);
				BitHelpers.SwitchBitInByte(array, 0, 3, bitValue: true);
			}
			return array;
		}, (byte[] data, MQBEasyCodingItem codingItem) =>
		{
			if (!BitHelpers.GetBit_0_7(data[0], 3) && !BitHelpers.GetBit_0_7(data[0], 2))
			{
				return MQBAdaptationTemplate.DisableOption.Title;
			}
			if (!BitHelpers.GetBit_0_7(data[0], 3) && BitHelpers.GetBit_0_7(data[0], 2))
			{
				return ActiveWithLearnedValue.Title;
			}
			return (BitHelpers.GetBit_0_7(data[0], 3) && !BitHelpers.GetBit_0_7(data[0], 2)) ? ActiveWithoutLearnedValue.Title : MQBAdaptationTemplate.UNKNOWN_TITLE;
		}, MQBAdaptationTemplate.EnableOption, MQBAdaptationTemplate.DisableOption)
		{
			Translations = 
			{
				new TranslationItem("ru", "Активация системы компенсации бокового увода (TSC)", "Не проверено!")
			}
		};
	}

	public static ICodingContainer IdleRPMAdaptationDiesel()
	{
		return new MQBAdaptationTemplate(0, "Idle RPM correction (Diesel)", "", "27971", "27971, 12233, 00008, 00009, 00010, 00007, 00001, 00002, 00003, 00004", new TranslationItem[1]
		{
			new TranslationItem("ru", "Корректировка оборотов холостого хода (дизель)", "", "Шаг = 1 об/мин, мин = -100, макс = 155")
		}, AdaptationValueTypes.InputValueType, "0310", "7E0", "7E8", 0, 1, 1.0, -100.0, IsSigned: false, ReversedByteSet: false, RequiresPro: false, new MQBAdaptationOption[0])
		{
			Group = CodingGroup.EngineAndPowertrain,
			PreWriteCommands = "1040",
			InnerDescription = "Step = 1 rpm, min = -100, max = 155"
		};
	}
}
