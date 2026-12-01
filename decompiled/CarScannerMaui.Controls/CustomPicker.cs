using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;

namespace CarScannerMaui.Controls;

public class CustomPicker : Microsoft.Maui.Controls.Picker
{
	public CustomPicker()
	{
		On<iOS>().SetUpdateMode(UpdateMode.WhenFinished);
	}

	public void OpenDropDown()
	{
		(Handler as ICustomPickerHandler)?.OpenDropdown();
	}
}
