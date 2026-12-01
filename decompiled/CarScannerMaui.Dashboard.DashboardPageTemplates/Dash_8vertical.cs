namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_8vertical : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_8vertical;

	public override string PreviewFile => "dash_8vertical.png";

	public override int ItemsCount => 8;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(8, 1);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 1, 0, 1, 1);
		SetItemPosition(2, 2, 0, 1, 1);
		SetItemPosition(3, 3, 0, 1, 1);
		SetItemPosition(4, 4, 0, 1, 1);
		SetItemPosition(5, 5, 0, 1, 1);
		SetItemPosition(6, 6, 0, 1, 1);
		SetItemPosition(7, 7, 0, 1, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(4, 2);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 1, 0, 1, 1);
		SetItemPosition(2, 2, 0, 1, 1);
		SetItemPosition(3, 3, 0, 1, 1);
		SetItemPosition(4, 0, 1, 1, 1);
		SetItemPosition(5, 1, 1, 1, 1);
		SetItemPosition(6, 2, 1, 1, 1);
		SetItemPosition(7, 3, 1, 1, 1);
	}
}
