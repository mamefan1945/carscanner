using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.MLB_EVO;

internal static class Brakes
{
	public static ICodingContainer BrakePressureSensorBasicAdaptation()
	{
		return new MQBSimpleOperationWith0102StatusCheck("Brake pedal position sensor: reset zero point (basic setting)", "", "", "03", "31010595040000", "31020595", "", PasswordVisible: true)
		{
			PasswordHint = "40168, 38561, 70392, 11820",
			Translations = 
			{
				new TranslationItem("ru", "Датчик положения педали тормоза: сброс нулевого положения")
			},
			Group = CodingGroup.Brakes
		};
	}
}
