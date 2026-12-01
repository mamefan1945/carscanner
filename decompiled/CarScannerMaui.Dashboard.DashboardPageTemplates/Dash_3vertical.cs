using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_3vertical : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.ThreeInARow;

	public override string PreviewFile => "dash_3vertical.png";

	public override int ItemsCount => 3;

	protected override void RotateVertical()
	{
		ColumnDefinitions.Clear();
		RowDefinitions.Clear();
		for (int i = 0; i < 3; i++)
		{
			RowDefinition rowDefinition = new RowDefinition();
			rowDefinition.Height = GridLength.Star;
			RowDefinitions.Add(rowDefinition);
			Grid.SetRow((BindableObject)ViewsItems[i], i);
			Grid.SetColumn((BindableObject)ViewsItems[i], 0);
		}
	}

	protected override void RotateHorizontal()
	{
		ColumnDefinitions.Clear();
		RowDefinitions.Clear();
		for (int i = 0; i < 3; i++)
		{
			ColumnDefinition columnDefinition = new ColumnDefinition();
			columnDefinition.Width = GridLength.Star;
			ColumnDefinitions.Add(columnDefinition);
			Grid.SetRow((BindableObject)ViewsItems[i], 0);
			Grid.SetColumn((BindableObject)ViewsItems[i], i);
		}
	}
}
