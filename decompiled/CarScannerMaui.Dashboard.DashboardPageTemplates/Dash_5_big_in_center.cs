namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_5_big_in_center : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.FiveBigCenter;

	public override string PreviewFile => "dash_1big4small_center.png";

	public override int ItemsCount => 5;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0, 2, 2);
		SetItemPosition(3, 3, 0);
		SetItemPosition(4, 3, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 0, 1, 2, 2);
		SetItemPosition(3, 0, 3);
		SetItemPosition(4, 1, 3);
	}
}
