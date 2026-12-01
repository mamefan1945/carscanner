namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_2_1_2_2 : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_2_1_2_2;

	public override string PreviewFile => "dash_2_1_2_2.png";

	public override int ItemsCount => 7;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0, 1, 2);
		SetItemPosition(3, 2, 0);
		SetItemPosition(4, 2, 1);
		SetItemPosition(5, 3, 0);
		SetItemPosition(6, 3, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 0, 1, 2, 1);
		SetItemPosition(3, 0, 2);
		SetItemPosition(4, 1, 2);
		SetItemPosition(5, 0, 3);
		SetItemPosition(6, 1, 3);
	}
}
