namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_8table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.EightTable;

	public override string PreviewFile => "dash_8small.png";

	public override int ItemsCount => 8;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0);
		SetItemPosition(3, 1, 1);
		SetItemPosition(4, 2, 0);
		SetItemPosition(5, 2, 1);
		SetItemPosition(6, 3, 0);
		SetItemPosition(7, 3, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 0, 1);
		SetItemPosition(3, 1, 1);
		SetItemPosition(4, 0, 2);
		SetItemPosition(5, 1, 2);
		SetItemPosition(6, 0, 3);
		SetItemPosition(7, 1, 3);
	}
}
