using System.Collections.Generic;
using CarScannerMaui.Dashboard;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.CarPlay;

public static class CarDashboardRenderItemFactory
{
	public static List<CarDashboardRenderItem> Build(CarPlayDashboardPage page)
	{
		List<CarDashboardRenderItem> list = new List<CarDashboardRenderItem>();
		if (page == null)
		{
			return list;
		}
		foreach (CarPlayDashboardItem item in page)
		{
			if (item == null || item.ItemType == DashboardItemTypes.EmptyPlace)
			{
				continue;
			}
			item.Initialize();
			if (item.ItemType == DashboardItemTypes.List)
			{
				if (item.ViewModel?.LiveDataModels == null)
				{
					continue;
				}
				foreach (LiveDataChartModelV2 liveDataModel in item.ViewModel.LiveDataModels)
				{
					list.Add(new CarDashboardRenderItem
					{
						SourceItem = item,
						Model = liveDataModel,
						PresentationType = DashboardItemTypes.TextVertical,
						Title = (liveDataModel.ShortName ?? string.Empty)
					});
				}
			}
			else
			{
				DashboardItemTypes dashboardItemTypes = item.ItemType switch
				{
					DashboardItemTypes.TextHorizontal => DashboardItemTypes.TextVertical, 
					DashboardItemTypes.ColorIndicator => DashboardItemTypes.TextVertical, 
					_ => item.ItemType, 
				};
				LiveDataChartModelV2 model = ((dashboardItemTypes != DashboardItemTypes.TextVertical) ? null : item.ViewModel?.FirstLiveDataModel);
				list.Add(new CarDashboardRenderItem
				{
					SourceItem = item,
					Model = model,
					PresentationType = dashboardItemTypes,
					Title = (item.Title ?? string.Empty)
				});
			}
		}
		return list;
	}

	public static bool IsGraphical(CarDashboardRenderItem item)
	{
		if (item.PresentationType != DashboardItemTypes.Gauge && item.PresentationType != DashboardItemTypes.LinearGauge && item.PresentationType != DashboardItemTypes.Chart)
		{
			return item.PresentationType == DashboardItemTypes.MultiPidBarChart;
		}
		return true;
	}

	public static bool IsText(CarDashboardRenderItem item)
	{
		if (item.PresentationType != DashboardItemTypes.TextVertical && item.PresentationType != DashboardItemTypes.TextHorizontal)
		{
			return item.PresentationType == DashboardItemTypes.ColorIndicator;
		}
		return true;
	}
}
