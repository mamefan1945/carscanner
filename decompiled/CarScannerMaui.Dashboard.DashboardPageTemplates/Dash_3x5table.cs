namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_3x5table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3x5table;

	public override string PreviewFile => "dash_3x5table.png";

	public override int ItemsCount => 15;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(5, 3);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 0, 1, 1, 1);
		SetItemPosition(2, 0, 2, 1, 1);
		SetItemPosition(3, 1, 0, 1, 1);
		SetItemPosition(4, 1, 1, 1, 1);
		SetItemPosition(5, 1, 2, 1, 1);
		SetItemPosition(6, 2, 0, 1, 1);
		SetItemPosition(7, 2, 1, 1, 1);
		SetItemPosition(8, 2, 2, 1, 1);
		SetItemPosition(9, 3, 0, 1, 1);
		SetItemPosition(10, 3, 1, 1, 1);
		SetItemPosition(11, 3, 2, 1, 1);
		SetItemPosition(12, 4, 0, 1, 1);
		SetItemPosition(13, 4, 1, 1, 1);
		SetItemPosition(14, 4, 2, 1, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 5);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 1, 0, 1, 1);
		SetItemPosition(2, 2, 0, 1, 1);
		SetItemPosition(3, 0, 1, 1, 1);
		SetItemPosition(4, 1, 1, 1, 1);
		SetItemPosition(5, 2, 1, 1, 1);
		SetItemPosition(6, 0, 2, 1, 1);
		SetItemPosition(7, 1, 2, 1, 1);
		SetItemPosition(8, 2, 2, 1, 1);
		SetItemPosition(9, 0, 3, 1, 1);
		SetItemPosition(10, 1, 3, 1, 1);
		SetItemPosition(11, 2, 3, 1, 1);
		SetItemPosition(12, 0, 4, 1, 1);
		SetItemPosition(13, 1, 4, 1, 1);
		SetItemPosition(14, 2, 4, 1, 1);
	}
}
