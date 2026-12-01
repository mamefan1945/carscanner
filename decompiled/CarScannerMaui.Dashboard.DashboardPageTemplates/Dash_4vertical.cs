namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_4vertical : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.FourVertical;

	public override string PreviewFile => "dash_4medium.png";

	public override int ItemsCount => 4;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 1);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 3, 0);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(1, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 0, 3);
	}
}
