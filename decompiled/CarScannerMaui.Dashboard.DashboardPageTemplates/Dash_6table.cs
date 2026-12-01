namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_6table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.SixTable;

	public override string PreviewFile => "dash_6medium.png";

	public override int ItemsCount => 6;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(3, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0);
		SetItemPosition(3, 1, 1);
		SetItemPosition(4, 2, 0);
		SetItemPosition(5, 2, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 3);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 0, 1);
		SetItemPosition(3, 1, 1);
		SetItemPosition(4, 0, 2);
		SetItemPosition(5, 1, 2);
	}
}
