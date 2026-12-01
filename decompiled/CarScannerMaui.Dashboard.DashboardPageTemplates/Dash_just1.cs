using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_just1 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Just1;

	public override int ItemsCount => 1;

	public override string PreviewFile => "dash_just1.png";

	protected override void RotateVertical()
	{
		RowDefinitions.Clear();
		ColumnDefinitions.Clear();
		ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Star
		});
		Grid.SetRow((BindableObject)ViewsItems[0], 0);
		Grid.SetColumn((BindableObject)ViewsItems[0], 0);
		Grid.SetRowSpan((BindableObject)ViewsItems[0], 1);
		Grid.SetColumnSpan((BindableObject)ViewsItems[0], 1);
	}

	protected override void RotateHorizontal()
	{
		RowDefinitions.Clear();
		ColumnDefinitions.Clear();
		ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
		RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Star
		});
		Grid.SetRow((BindableObject)ViewsItems[0], 0);
		Grid.SetColumn((BindableObject)ViewsItems[0], 0);
		Grid.SetRowSpan((BindableObject)ViewsItems[0], 1);
		Grid.SetColumnSpan((BindableObject)ViewsItems[0], 1);
	}
}
