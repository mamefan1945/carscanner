using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;

namespace CarScannerMaui.Common;

public class LiveDataListDataTemplateSelector : DataTemplateSelector
{
	public DataTemplate MobileTemplate { get; set; }

	public DataTemplate TabletTemplate { get; set; }

	protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
	{
		if (DeviceInfo.Idiom == DeviceIdiom.Phone)
		{
			return MobileTemplate;
		}
		return TabletTemplate;
	}
}
