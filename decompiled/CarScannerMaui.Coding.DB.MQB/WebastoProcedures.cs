using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MQB;

internal class WebastoProcedures
{
	internal static ICodingContainer DisengageHeater()
	{
		return new MQBSimpleOperationWith0102StatusCheck("Disengage aux. heater (webasto)", "", "This procedure is often used to unlock additional heater", "18", "3101047F040000", "3102047F", "", PasswordVisible: false)
		{
			Group = CodingGroup.Climate,
			Translations = 
			{
				new TranslationItem("ru", "Отключение дополнительного отопителя (webasto)", "", "Эта процедура часто используется для того, чтобы разблокировать дополнительный отопитель. Используйте с осторожностью!")
			}
		};
	}

	internal static ICodingContainer UnlockHeater()
	{
		return new MQBSimpleOperationWith0102StatusCheck("Unlock aux. heater (webasto)", "", "Warning! Most of users recommend using Disengage heater procedure to unlock it.", "18", "31010569040000", "31020569", "", PasswordVisible: false)
		{
			Group = CodingGroup.Climate,
			Translations = 
			{
				new TranslationItem("ru", "Разблокировка дополнительного отопителя (webasto)", "", "ВНИМАНИЕ! Большинство пользователей рекомендует использовать другую процедуру для разблокировки отопителя - Отключение дополнительного отопителя. Используйте с осторожностью!")
			}
		};
	}
}
