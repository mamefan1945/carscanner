namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_5vertical : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_5Vertical;

	public override string PreviewFile => "dash_5vertical.png";

	public override int ItemsCount => 5;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(5, 1);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 3, 0);
		SetItemPosition(4, 4, 0);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(1, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 0, 3);
		SetItemPosition(4, 0, 4);
	}
}
