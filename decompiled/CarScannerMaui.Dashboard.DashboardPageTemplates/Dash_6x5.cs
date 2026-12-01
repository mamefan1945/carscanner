namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_6x5 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_6x5;

	public override string PreviewFile => "dash_6x5.png";

	public override int ItemsCount => 30;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(6, 5);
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
		SetItemPosition(25, 5, 0);
		SetItemPosition(26, 5, 1);
		SetItemPosition(27, 5, 2);
		SetItemPosition(28, 5, 3);
		SetItemPosition(29, 5, 4);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(5, 6);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 3, 0);
		SetItemPosition(4, 4, 0);
		SetItemPosition(5, 0, 1);
		SetItemPosition(6, 1, 1);
		SetItemPosition(7, 2, 1);
		SetItemPosition(8, 3, 1);
		SetItemPosition(9, 4, 1);
		SetItemPosition(10, 0, 2);
		SetItemPosition(11, 1, 2);
		SetItemPosition(12, 2, 2);
		SetItemPosition(13, 3, 2);
		SetItemPosition(14, 4, 2);
		SetItemPosition(15, 0, 3);
		SetItemPosition(16, 1, 3);
		SetItemPosition(17, 2, 3);
		SetItemPosition(18, 3, 3);
		SetItemPosition(19, 4, 3);
		SetItemPosition(20, 0, 4);
		SetItemPosition(21, 1, 4);
		SetItemPosition(22, 2, 4);
		SetItemPosition(23, 3, 4);
		SetItemPosition(24, 4, 4);
		SetItemPosition(25, 0, 5);
		SetItemPosition(26, 1, 5);
		SetItemPosition(27, 2, 5);
		SetItemPosition(28, 3, 5);
		SetItemPosition(29, 4, 5);
	}
}
