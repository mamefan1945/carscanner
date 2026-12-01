namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_4x4 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_4x4;

	public override string PreviewFile => "dash_4x4.png";

	public override int ItemsCount => 16;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 4);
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
	}

	protected override void RotateHorizontal()
	{
		RotateVertical();
	}
}
