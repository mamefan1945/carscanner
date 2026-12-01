using System.Collections.Generic;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class SupportedItemsDetectorBase
{
	internal static string GetAccessKeyWarning => "\nAround 2018, Hyundai/Kia began to introduce protection into some models of their cars: the car began to require a special access key to perform service functions. If your vehicle requires such an access key, this feature will not work.";

	internal static string GetAccessKeyWarningRu => "\nПримерно с 2018 года Hyundai/Kia стали внедрять защиту в некоторые модели своих автомобилей: для выполнения сервисных функций автомобиль стал требовать специальный ключ доступа. Если на вашем автомобиле требуется такой ключ доступа, то эта функция работать не будет.";

	public static List<int> GetSupportedIds(byte[] data)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < data.Length; i++)
		{
			byte b = data[i];
			for (int j = 0; j <= 7; j++)
			{
				if (BitHelpers.GetBit_0_7(b, j))
				{
					int item = i * 8 + j + 1;
					list.Add(item);
				}
			}
		}
		return list;
	}

	public static CustomizableCodingTemplate CreateActuatorTest(int id, string title, string header, string startPattern, string stopPattern, string writeMode, string openSession, CodingGroup group)
	{
		CustomizableCodingTemplate customizableCodingTemplate = new CustomizableCodingTemplate
		{
			Name = title,
			RequestHeader = header,
			ResponseHeader = CAN11bitHelper.GetPossibleResponseHeader(header, "Kia", null),
			PasswordVisible = false,
			ReadModeAndAddress = "",
			HasCurrentState = false,
			WriteModeAndAddress = writeMode,
			MakeChangesToInitialData = false,
			ValueType = AdaptationValueTypes.OptionType,
			Protocol = "",
			OpenSessionCommand = openSession,
			Group = group
		};
		MQBAdaptationOption item = new MQBAdaptationOption(Translate.GetString("coding_Start"), string.Format(startPattern, id.ToString("X2")));
		MQBAdaptationOption item2 = new MQBAdaptationOption(Translate.GetString("coding_Stop"), string.Format(stopPattern, id.ToString("X2")));
		customizableCodingTemplate.Options.Add(item);
		customizableCodingTemplate.Options.Add(item2);
		return customizableCodingTemplate;
	}
}
