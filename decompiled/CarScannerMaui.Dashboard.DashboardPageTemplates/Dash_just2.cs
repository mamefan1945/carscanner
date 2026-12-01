using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_just2 : BaseDashboardPage
{
	public override string PreviewFile => "dash_just2.png";

	public override int ItemsCount => 2;

	public override DashboardTypes DashboardType => DashboardTypes.Just2;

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
		RowDefinitions.Add(new RowDefinition
		{
			Height = GridLength.Star
		});
		Grid.SetRow((BindableObject)ViewsItems[0], 0);
		Grid.SetColumn((BindableObject)ViewsItems[0], 0);
		Grid.SetRowSpan((BindableObject)ViewsItems[0], 1);
		Grid.SetColumnSpan((BindableObject)ViewsItems[0], 1);
		Grid.SetRow((BindableObject)ViewsItems[1], 1);
		Grid.SetColumn((BindableObject)ViewsItems[1], 0);
		Grid.SetRowSpan((BindableObject)ViewsItems[1], 1);
		Grid.SetColumnSpan((BindableObject)ViewsItems[1], 1);
	}

	protected override void RotateHorizontal()
	{
		RowDefinitions.Clear();
		ColumnDefinitions.Clear();
		ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Star
		});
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
		Grid.SetRow((BindableObject)ViewsItems[1], 0);
		Grid.SetColumn((BindableObject)ViewsItems[1], 1);
		Grid.SetRowSpan((BindableObject)ViewsItems[1], 1);
		Grid.SetColumnSpan((BindableObject)ViewsItems[1], 1);
	}
}
