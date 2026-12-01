namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_3_2_3 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3_2_3;

	public override string PreviewFile => "dash_3_2_3.png";

	public override int ItemsCount => 8;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(3, 6);
		SetItemPosition(0, 0, 0, 1, 2);
		SetItemPosition(1, 0, 2, 1, 2);
		SetItemPosition(2, 0, 4, 1, 2);
		SetItemPosition(3, 1, 0, 1, 3);
		SetItemPosition(4, 1, 3, 1, 3);
		SetItemPosition(5, 2, 0, 1, 2);
		SetItemPosition(6, 2, 2, 1, 2);
		SetItemPosition(7, 2, 4, 1, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(6, 3);
		SetItemPosition(0, 0, 0, 2, 1);
		SetItemPosition(1, 2, 0, 2, 1);
		SetItemPosition(2, 4, 0, 2, 1);
		SetItemPosition(3, 0, 1, 3, 1);
		SetItemPosition(4, 3, 1, 3, 1);
		SetItemPosition(5, 0, 2, 2, 1);
		SetItemPosition(6, 2, 2, 2, 1);
		SetItemPosition(7, 4, 2, 2, 1);
	}
}
