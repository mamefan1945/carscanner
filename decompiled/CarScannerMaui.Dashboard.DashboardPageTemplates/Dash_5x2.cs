namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_5x2 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_5x2;

	public override string PreviewFile => "dash_5x2.png";

	public override int ItemsCount => 10;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(5, 2);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 0, 1, 1, 1);
		SetItemPosition(2, 1, 0, 1, 1);
		SetItemPosition(3, 1, 1, 1, 1);
		SetItemPosition(4, 2, 0, 1, 1);
		SetItemPosition(5, 2, 1, 1, 1);
		SetItemPosition(6, 3, 0, 1, 1);
		SetItemPosition(7, 3, 1, 1, 1);
		SetItemPosition(8, 4, 0, 1, 1);
		SetItemPosition(9, 4, 1, 1, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 5);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 1, 0, 1, 1);
		SetItemPosition(2, 0, 1, 1, 1);
		SetItemPosition(3, 1, 1, 1, 1);
		SetItemPosition(4, 0, 2, 1, 1);
		SetItemPosition(5, 1, 2, 1, 1);
		SetItemPosition(6, 0, 3, 1, 1);
		SetItemPosition(7, 1, 3, 1, 1);
		SetItemPosition(8, 0, 4, 1, 1);
		SetItemPosition(9, 1, 4, 1, 1);
	}
}
