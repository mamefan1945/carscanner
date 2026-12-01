using System.Collections.Generic;

namespace CarScannerMaui.Dashboard.ProxySettings;

public class ProxyPage
{
	public int ItemsCount { get; set; }

	public List<ProxyItem> Items { get; set; }

	public string Title { get; set; }

	public DashboardTypes DashboardType { get; set; }

	public bool UpdateInBackground { get; set; }

	public ProxyPage()
	{
		Items = new List<ProxyItem>();
	}
}
