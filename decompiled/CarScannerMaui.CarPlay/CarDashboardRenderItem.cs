using CarScannerMaui.Dashboard;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.CarPlay;

public sealed class CarDashboardRenderItem
{
	public CarPlayDashboardItem SourceItem { get; init; }

	public LiveDataChartModelV2? Model { get; init; }

	public DashboardItemTypes PresentationType { get; init; }

	public string Title { get; init; } = string.Empty;
}
