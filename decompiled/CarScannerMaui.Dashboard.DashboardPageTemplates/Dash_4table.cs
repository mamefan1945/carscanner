namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_4table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.FourTable;

	public override string PreviewFile => "dash_4table.png";

	public override int ItemsCount => 4;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(2, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0);
		SetItemPosition(3, 1, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0);
		SetItemPosition(3, 1, 1);
	}
}
