using System.Collections.Generic;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Dashboard.Views;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record DashboardItemEditorPageNavigationArgs(BaseDashboardItemView OrigView, List<BaseDashboardPage> Pages, int CurrentPageIdx);
