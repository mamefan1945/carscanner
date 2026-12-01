namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal static class DCTAdaptation
{
	public static CustomizableCodingTemplate CreateDTCAdaptation()
	{
		CustomizableCodingTemplate customizableCodingTemplate = new CustomizableCodingTemplate
		{
			RequestHeader = "7E1",
			ResponseHeader = "7E9",
			OpenSessionCommand = "1003",
			Name = "DCT7 transmission adaptation",
			Description = "WARNING! Experimental option! Use at your own risk!\nIf you have faulty gearbox - this wouldn't help!",
			InnerDescription = "Procedure should be done in 2 steps:\nStep 1: Ignition: ON, engine: NOT started, Selector position: P. Duration: ~30 seconds. Launch and wait for 30-60 seconds, go to step #2.\nStep 2: Ignition: ON, engine: RUNNING AT IDLE, Selector position: P. Duration: ~60 seconds. After step 1 completion, launch the engine and start step #2. Wait until finished.\nAfter both steps finished: turn off ignition and wait for 30 seconds before starting the engine." + SupportedItemsDetectorBase.GetAccessKeyWarning,
			PasswordVisible = false,
			MakeChangesToInitialData = false,
			ValueType = AdaptationValueTypes.OptionType,
			ReadModeAndAddress = "",
			WriteModeAndAddress = "31",
			HasCurrentState = false
		};
		MQBAdaptationOption item = new MQBAdaptationOption("Step 1: Ignition ON, engine OFF", "01F00301");
		MQBAdaptationOption item2 = new MQBAdaptationOption("Step 2: Ignition ON, engine ON", "01F00302");
		customizableCodingTemplate.Options.Add(item);
		customizableCodingTemplate.Options.Add(item2);
		return customizableCodingTemplate;
	}
}
