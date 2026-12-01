namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_3_1_1_3table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3_1_1_3;

	public override string PreviewFile => "dash_3_1_1_3.png";

	public override int ItemsCount => 8;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 3);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 1, 0, 1, 3);
		SetItemPosition(4, 2, 0, 1, 3);
		SetItemPosition(5, 3, 0);
		SetItemPosition(6, 3, 1);
		SetItemPosition(7, 3, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 0, 1, 3, 1);
		SetItemPosition(4, 0, 2, 3, 1);
		SetItemPosition(5, 0, 3);
		SetItemPosition(6, 1, 3);
		SetItemPosition(7, 2, 3);
	}
}
