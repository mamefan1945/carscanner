namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_3x3_w_vert_spaces : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3x3_w_vert_spaces;

	public override string PreviewFile => "dash_3x3_w_vert_spaces.png";

	public override int ItemsCount => 9;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(3, 9);
		SetItemPosition(0, 0, 0, 1, 3);
		SetItemPosition(1, 0, 3, 1, 3);
		SetItemPosition(2, 0, 6, 1, 3);
		SetItemPosition(3, 1, 0, 1, 2);
		SetItemPosition(4, 1, 2, 1, 5);
		SetItemPosition(5, 1, 7, 1, 2);
		SetItemPosition(6, 2, 0, 1, 3);
		SetItemPosition(7, 2, 3, 1, 3);
		SetItemPosition(8, 2, 6, 1, 3);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 9);
		SetItemPosition(0, 0, 0, 1, 2);
		SetItemPosition(1, 1, 0, 1, 2);
		SetItemPosition(2, 2, 0, 1, 2);
		SetItemPosition(3, 0, 2, 3, 1);
		SetItemPosition(4, 0, 3, 3, 3);
		SetItemPosition(5, 0, 6, 3, 1);
		SetItemPosition(6, 0, 7, 1, 2);
		SetItemPosition(7, 1, 7, 1, 2);
		SetItemPosition(8, 2, 7, 1, 2);
	}
}
