using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.CarPlay;

public class CarPlayDashboardPage : List<CarPlayDashboardItem>
{
	private bool isInitialized;

	public string Title { get; set; } = "";

	public CarPlayDashboardStyle CarPlayStyle { get; set; } = CarPlayDashboardStyle.TextTable;

	public CarPlayDashboardStyle EffectiveCarPlayStyle { get; internal set; } = CarPlayDashboardStyle.TextTable;

	public IEnumerable<CarPlayDashboardItem> VisibleItems => this.Where((CarPlayDashboardItem carPlayDashboardItem) => carPlayDashboardItem != null && carPlayDashboardItem.ItemType != DashboardItemTypes.EmptyPlace);

	public bool UpdateInBackground { get; set; }

	public CarPlayDashboardPage()
	{
	}

	public CarPlayDashboardPage(int capacity)
		: base(capacity)
	{
	}

	internal void GetRequests(List<OBDRequest> requests)
	{
		if (requests == null)
		{
			return;
		}
		using List<CarPlayDashboardItem>.Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.GetRequests(requests);
		}
	}

	public void Initialize()
	{
		if (isInitialized)
		{
			return;
		}
		using (List<CarPlayDashboardItem>.Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.Initialize();
			}
		}
		isInitialized = true;
	}
}
