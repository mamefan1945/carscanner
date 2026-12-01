namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_1_6 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_1_6;

	public override string PreviewFile => "dash_1_6.png";

	public override int ItemsCount => 7;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(6, 2);
		SetItemPosition(0, 0, 0, 3, 2);
		SetItemPosition(1, 3, 0, 1, 1);
		SetItemPosition(2, 3, 1, 1, 1);
		SetItemPosition(3, 4, 0, 1, 1);
		SetItemPosition(4, 4, 1, 1, 1);
		SetItemPosition(5, 5, 0, 1, 1);
		SetItemPosition(6, 5, 1, 1, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 4);
		SetItemPosition(0, 0, 0, 3, 2);
		SetItemPosition(1, 0, 2, 1, 1);
		SetItemPosition(2, 0, 3, 1, 1);
		SetItemPosition(3, 1, 2, 1, 1);
		SetItemPosition(4, 1, 3, 1, 1);
		SetItemPosition(5, 2, 2, 1, 1);
		SetItemPosition(6, 2, 3, 1, 1);
	}
}
