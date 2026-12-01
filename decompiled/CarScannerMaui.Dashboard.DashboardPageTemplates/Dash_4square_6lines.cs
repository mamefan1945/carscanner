namespace CarScannerMaui.Dashboard.DashboardPageTemplates;

internal class Dash_4square_6lines : BaseDashboardPage
{
	public override DashboardTypes DashboardType => DashboardTypes.Dash_4square_6lines;

	public override string PreviewFile => "dash_4square_6lines.png";

	public override int ItemsCount => 10;

	protected override void RotateVertical()
	{
		SetRowsAndColumns(10, 2);
		SetItemPosition(0, 0, 0, 2, 1);
		SetItemPosition(1, 0, 1, 2, 1);
		SetItemPosition(2, 2, 0, 2, 1);
		SetItemPosition(3, 2, 1, 2, 1);
		SetItemPosition(4, 4, 0, 1, 2);
		SetItemPosition(5, 5, 0, 1, 2);
		SetItemPosition(6, 6, 0, 1, 2);
		SetItemPosition(7, 7, 0, 1, 2);
		SetItemPosition(8, 8, 0, 1, 2);
		SetItemPosition(9, 9, 0, 1, 2);
	}

	protected override void RotateHorizontal()
	{
		SetRowsAndColumns(6, 4);
		SetItemPosition(0, 0, 0, 3, 1);
		SetItemPosition(1, 0, 1, 3, 1);
		SetItemPosition(2, 3, 0, 3, 1);
		SetItemPosition(3, 3, 1, 3, 1);
		SetItemPosition(4, 0, 2, 1, 2);
		SetItemPosition(5, 1, 2, 1, 2);
		SetItemPosition(6, 2, 2, 1, 2);
		SetItemPosition(7, 3, 2, 1, 2);
		SetItemPosition(8, 4, 2, 1, 2);
		SetItemPosition(9, 5, 2, 1, 2);
	}
}
