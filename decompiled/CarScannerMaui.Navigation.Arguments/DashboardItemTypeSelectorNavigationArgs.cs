using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record DashboardItemTypeSelectorNavigationArgs(IPID Pid, NavigationResultSource<DashboardItem> ResultSource);
