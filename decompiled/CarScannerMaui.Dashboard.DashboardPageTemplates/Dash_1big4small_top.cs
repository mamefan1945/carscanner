namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_1big4small_top : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.FiveBigTop;

	public override string PreviewFile => "dash_1big4small_top.png";

	public override int ItemsCount => 5;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 2);
		SetItemPosition(0, 0, 0, 2, 2);
		SetItemPosition(1, 2, 0);
		SetItemPosition(2, 2, 1);
		SetItemPosition(3, 3, 0);
		SetItemPosition(4, 3, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 4);
		SetItemPosition(0, 0, 0, 2, 2);
		SetItemPosition(1, 1, 2);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 1, 3);
		SetItemPosition(4, 0, 3);
	}
}
