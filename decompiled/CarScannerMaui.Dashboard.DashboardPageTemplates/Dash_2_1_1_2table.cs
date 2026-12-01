namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_2_1_1_2table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_2_1_1_2table;

	public override string PreviewFile => "dash_2_1_1_2.png";

	public override int ItemsCount => 6;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(4, 2);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 1, 0, 1, 2);
		SetItemPosition(3, 2, 0, 1, 2);
		SetItemPosition(4, 3, 0);
		SetItemPosition(5, 3, 1);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(2, 4);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 0, 1, 2, 1);
		SetItemPosition(3, 0, 2, 2, 1);
		SetItemPosition(4, 0, 3);
		SetItemPosition(5, 1, 3);
	}
}
