namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_4x6 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_4x6;

	public override string PreviewFile => "dash_4x6.png";

	public override int ItemsCount => 24;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(6, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 0, 3);
		SetItemPosition(4, 1, 0);
		SetItemPosition(5, 1, 1);
		SetItemPosition(6, 1, 2);
		SetItemPosition(7, 1, 3);
		SetItemPosition(8, 2, 0);
		SetItemPosition(9, 2, 1);
		SetItemPosition(10, 2, 2);
		SetItemPosition(11, 2, 3);
		SetItemPosition(12, 3, 0);
		SetItemPosition(13, 3, 1);
		SetItemPosition(14, 3, 2);
		SetItemPosition(15, 3, 3);
		SetItemPosition(16, 4, 0);
		SetItemPosition(17, 4, 1);
		SetItemPosition(18, 4, 2);
		SetItemPosition(19, 4, 3);
		SetItemPosition(20, 5, 0);
		SetItemPosition(21, 5, 1);
		SetItemPosition(22, 5, 2);
		SetItemPosition(23, 5, 3);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(4, 6);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 3, 0);
		SetItemPosition(4, 0, 1);
		SetItemPosition(5, 1, 1);
		SetItemPosition(6, 2, 1);
		SetItemPosition(7, 3, 1);
		SetItemPosition(8, 0, 2);
		SetItemPosition(9, 1, 2);
		SetItemPosition(10, 2, 2);
		SetItemPosition(11, 3, 2);
		SetItemPosition(12, 0, 3);
		SetItemPosition(13, 1, 3);
		SetItemPosition(14, 2, 3);
		SetItemPosition(15, 3, 3);
		SetItemPosition(16, 0, 4);
		SetItemPosition(17, 1, 4);
		SetItemPosition(18, 2, 4);
		SetItemPosition(19, 3, 4);
		SetItemPosition(20, 0, 5);
		SetItemPosition(21, 1, 5);
		SetItemPosition(22, 2, 5);
		SetItemPosition(23, 3, 5);
	}
}
