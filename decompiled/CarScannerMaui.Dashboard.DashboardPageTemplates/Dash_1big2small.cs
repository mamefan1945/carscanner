using Microsoft.Maui;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_1big2small : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.OneAndTwo;

	public override string PreviewFile => "dash_1big2small.png";

	public override int ItemsCount => 3;

	protected override void RotateVertical()
	{
		if (ViewsItems != null && ViewsItems.Count >= ItemsCount)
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
			Grid.SetRowSpan((BindableObject)ViewsItems[0], 2);
			Grid.SetColumnSpan((BindableObject)ViewsItems[0], 2);
			Grid.SetRow((BindableObject)ViewsItems[1], 2);
			Grid.SetColumn((BindableObject)ViewsItems[1], 0);
			Grid.SetRowSpan((BindableObject)ViewsItems[1], 1);
			Grid.SetColumnSpan((BindableObject)ViewsItems[1], 1);
			Grid.SetRow((BindableObject)ViewsItems[2], 2);
			Grid.SetColumn((BindableObject)ViewsItems[2], 1);
			Grid.SetRowSpan((BindableObject)ViewsItems[2], 1);
			Grid.SetColumnSpan((BindableObject)ViewsItems[2], 1);
		}
	}

	protected override void RotateHorizontal()
	{
		if (ViewsItems != null && ViewsItems.Count >= ItemsCount)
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
			Grid.SetRowSpan((BindableObject)ViewsItems[0], 2);
			Grid.SetColumnSpan((BindableObject)ViewsItems[0], 2);
			Grid.SetRow((BindableObject)ViewsItems[1], 0);
			Grid.SetColumn((BindableObject)ViewsItems[1], 2);
			Grid.SetRowSpan((BindableObject)ViewsItems[1], 1);
			Grid.SetColumnSpan((BindableObject)ViewsItems[1], 1);
			Grid.SetRow((BindableObject)ViewsItems[2], 1);
			Grid.SetColumn((BindableObject)ViewsItems[2], 2);
			Grid.SetRowSpan((BindableObject)ViewsItems[2], 1);
			Grid.SetColumnSpan((BindableObject)ViewsItems[2], 1);
		}
	}
}
