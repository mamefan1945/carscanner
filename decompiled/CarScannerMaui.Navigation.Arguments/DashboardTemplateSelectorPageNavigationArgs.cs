using CarScannerMaui.Dashboard;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record DashboardTemplateSelectorPageNavigationArgs(DashboardTypes? PreselectedTemplate, int ItemsCount, NavigationResultSource<DashboardTypes?> ResultSource);
