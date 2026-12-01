namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_3x3 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3x3;

	public override string PreviewFile => "dash_3x3.png";

	public override int ItemsCount => 9;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(3, 3);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 0, 1, 1, 1);
		SetItemPosition(2, 0, 2, 1, 1);
		SetItemPosition(3, 1, 0, 1, 1);
		SetItemPosition(4, 1, 1, 1, 1);
		SetItemPosition(5, 1, 2, 1, 1);
		SetItemPosition(6, 2, 0, 1, 1);
		SetItemPosition(7, 2, 1, 1, 1);
		SetItemPosition(8, 2, 2, 1, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 3);
		SetItemPosition(0, 0, 0, 1, 1);
		SetItemPosition(1, 1, 0, 1, 1);
		SetItemPosition(2, 2, 0, 1, 1);
		SetItemPosition(3, 0, 1, 1, 1);
		SetItemPosition(4, 1, 1, 1, 1);
		SetItemPosition(5, 2, 1, 1, 1);
		SetItemPosition(6, 0, 2, 1, 1);
		SetItemPosition(7, 1, 2, 1, 1);
		SetItemPosition(8, 2, 2, 1, 1);
	}
}
