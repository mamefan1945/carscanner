namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_3_1_2_3 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3_1_2_3;

	public override string PreviewFile => "dash_3_1_2_3.png";

	public override int ItemsCount => 9;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(5, 6);
		SetItemPosition(0, 0, 0, 1, 2);
		SetItemPosition(1, 0, 2, 1, 2);
		SetItemPosition(2, 0, 4, 1, 2);
		SetItemPosition(3, 1, 0, 2, 6);
		SetItemPosition(4, 3, 0, 1, 3);
		SetItemPosition(5, 3, 3, 1, 3);
		SetItemPosition(6, 4, 0, 1, 2);
		SetItemPosition(7, 4, 2, 1, 2);
		SetItemPosition(8, 4, 4, 1, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(6, 5);
		SetItemPosition(0, 0, 0, 2, 1);
		SetItemPosition(1, 2, 0, 2, 1);
		SetItemPosition(2, 4, 0, 2, 1);
		SetItemPosition(3, 0, 1, 6, 2);
		SetItemPosition(4, 0, 3, 3, 1);
		SetItemPosition(5, 3, 3, 3, 1);
		SetItemPosition(6, 0, 4, 2, 1);
		SetItemPosition(7, 2, 4, 2, 1);
		SetItemPosition(8, 4, 4, 2, 1);
	}
}
