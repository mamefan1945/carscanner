namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

public class Dash_3_1_3table : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_3_1_3;

	public override string PreviewFile => "dash_3_1_3.png";

	public override int ItemsCount => 7;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(3, 3);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 0, 1);
		SetItemPosition(2, 0, 2);
		SetItemPosition(3, 1, 0, 1, 3);
		SetItemPosition(4, 2, 0);
		SetItemPosition(5, 2, 1);
		SetItemPosition(6, 2, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(3, 3);
		SetItemPosition(0, 0, 0);
		SetItemPosition(1, 1, 0);
		SetItemPosition(2, 2, 0);
		SetItemPosition(3, 0, 1, 3, 1);
		SetItemPosition(4, 0, 2);
		SetItemPosition(5, 1, 2);
		SetItemPosition(6, 2, 2);
	}
}
