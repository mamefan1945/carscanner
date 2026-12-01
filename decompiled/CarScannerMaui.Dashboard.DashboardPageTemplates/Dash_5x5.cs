namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_5x5 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_5x5;

	public override string PreviewFile => "dash_5x5.png";

	public override int ItemsCount => 25;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(5, 5);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 0, 3);
		SetItemPosition(4, 0, 4);
		SetItemPosition(5, 1, 0);
		SetItemPosition(6, 1, 1);
		SetItemPosition(7, 1, 2);
		SetItemPosition(8, 1, 3);
		SetItemPosition(9, 1, 4);
		SetItemPosition(10, 2, 0);
		SetItemPosition(11, 2, 1);
		SetItemPosition(12, 2, 2);
		SetItemPosition(13, 2, 3);
		SetItemPosition(14, 2, 4);
		SetItemPosition(15, 3, 0);
		SetItemPosition(16, 3, 1);
		SetItemPosition(17, 3, 2);
		SetItemPosition(18, 3, 3);
		SetItemPosition(19, 3, 4);
		SetItemPosition(20, 4, 0);
		SetItemPosition(21, 4, 1);
		SetItemPosition(22, 4, 2);
		SetItemPosition(23, 4, 3);
		SetItemPosition(24, 4, 4);
	}

	protected override void RotateHorizontal()
	{
		RotateVertical();
	}
}
