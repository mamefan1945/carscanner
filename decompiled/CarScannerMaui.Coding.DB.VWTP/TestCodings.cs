namespace CarScannerMaui.Coding.DB.VWTP;

internal static class TestCodings
{
	public static void CreateTestCoding()
	{
		CustomizableCodingTemplate item = new CustomizableCodingTemplate
		{
			Name = "Test Long Coding 19",
			RequestHeader = "000",
			ResponseHeader = "",
			ReadModeAndAddress = "VWTP:01:1A9A",
			WriteModeAndAddress = "VWTP:1F:1A9A",
			ValueType = AdaptationValueTypes.InputHexDataType,
			OpenSessionCommand = "VWTP:01:1089",
			MakeChangesToInitialData = true
		};
		CustomCodingsListViewModel customCodingsListViewModel = new CustomCodingsListViewModel();
		customCodingsListViewModel.Load();
		customCodingsListViewModel.Clear();
		customCodingsListViewModel.Add(item);
		customCodingsListViewModel.Save();
	}
}
