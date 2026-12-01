using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Settings.SettingsPages;

internal class PIDItemDataTemplateSelector : DataTemplateSelector
{
	public DataTemplate EditableCustomPID { get; set; }

	public DataTemplate NonEditablePID { get; set; }

	protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
	{
		PID pID = (PID)item;
		if (pID is CustomPID && CustomPIDViewModel.CurrentCustom.PidCollection.Contains(pID))
		{
			return EditableCustomPID;
		}
		return NonEditablePID;
	}
}
