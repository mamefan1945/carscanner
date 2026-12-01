namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_3x4table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3x4;

	public override string PreviewFile => "dash_3x4.png";

	public override int ItemsCount => 12;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 3);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 1, 0);
		SetItemPosition(4, 1, 1);
		SetItemPosition(5, 1, 2);
		SetItemPosition(6, 2, 0);
		SetItemPosition(7, 2, 1);
		SetItemPosition(8, 2, 2);
		SetItemPosition(9, 3, 0);
		SetItemPosition(10, 3, 1);
		SetItemPosition(11, 3, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 4);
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
	}
}
