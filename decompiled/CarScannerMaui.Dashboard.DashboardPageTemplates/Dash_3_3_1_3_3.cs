namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_3_3_1_3_3 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3_3_1_3_3;

	public override string PreviewFile => "dash_3_3_1_3_3.png";

	public override int ItemsCount => 13;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(6, 3);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 1, 0);
		SetItemPosition(4, 1, 1);
		SetItemPosition(5, 1, 2);
		SetItemPosition(6, 2, 0, 2, 3);
		SetItemPosition(7, 4, 0);
		SetItemPosition(8, 4, 1);
		SetItemPosition(9, 4, 2);
		SetItemPosition(10, 5, 0);
		SetItemPosition(11, 5, 1);
		SetItemPosition(12, 5, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 6);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 0, 1);
		SetItemPosition(4, 1, 1);
		SetItemPosition(5, 2, 1);
		SetItemPosition(6, 0, 2, 3, 2);
		SetItemPosition(7, 0, 4);
		SetItemPosition(8, 1, 4);
		SetItemPosition(9, 2, 4);
		SetItemPosition(10, 0, 5);
		SetItemPosition(11, 1, 5);
		SetItemPosition(12, 2, 5);
	}
}
