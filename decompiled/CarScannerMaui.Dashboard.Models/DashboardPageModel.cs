using System.Collections.Generic;

namespace CarScannerMaui.Dashboard.Models;

public class DashboardPageModel
{
	public virtual DashboardTypes DashboardType { get; set; }

	public List<DashboardItem> Items { get; set; } = new List<DashboardItem>();

	public int ItemsCount { get; set; }

	public bool UpdateInBackground { get; set; }

	public string Title { get; set; } = string.Empty;

	public CarPlayDashboardStyle CarPlayStyle { get; set; } = CarPlayDashboardStyle.TextTable;
}
