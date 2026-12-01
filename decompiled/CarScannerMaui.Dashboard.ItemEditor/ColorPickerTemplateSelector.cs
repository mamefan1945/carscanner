using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.ItemEditor;

internal class ColorPickerTemplateSelector : DataTemplateSelector
{
	public DataTemplate ColorTemplate { get; set; }

	public DataTemplate TransparentTemplate { get; set; }

	protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
	{
		if (item is Color color)
		{
			if (color == Colors.Transparent)
			{
				return TransparentTemplate;
			}
			return ColorTemplate;
		}
		return ColorTemplate;
	}
}
