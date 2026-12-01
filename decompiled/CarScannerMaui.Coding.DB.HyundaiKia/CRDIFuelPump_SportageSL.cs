using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal class CRDIFuelPump_SportageSL : CRDIFuelPump_SorentoUMFL
{
	public CRDIFuelPump_SportageSL()
	{
		Name = "Fuel system air remove (gen.2)";
		Description = "Compatibility: Hyundai/KIA with CRDI ~2009 .. ~2018";
		InnerDescription = SupportedItemsDetectorBase.GetAccessKeyWarning;
		startPumpCmd = "31860201";
		continuePumpCmd = "318601";
		openSessionCmd = "1090";
		Translations.Clear();
		Translations.Add(new TranslationItem("ru", "Удаление воздуха из топливой системы (прокачка топливной системы). Поколение 2", "Совместимость: Hyundai/Kia с дизельными двигателями ~2009 .. ~2016", SupportedItemsDetectorBase.GetAccessKeyWarningRu));
	}
}
