using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarScannerMaui.CarPlay;

public interface ICarPlayDelegate
{
	bool EnhancedDashboardSupported { get; }

	bool MixedDashboardPageSupported { get; }

	bool DashboardDetailSupported { get; }

	int MaximumGridElements { get; }

	CarDashboardImageSize DashboardCompactImageSize { get; }

	CarDashboardImageSize DashboardCardImageSize { get; }

	CarDashboardImageSize DashboardDetailImageSize { get; }

	int MaxListItems { get; }

	int MaxTextItems { get; }

	event EventHandler<int> UserSelectedDashboardPageIndex;

	CarPlayPages GetCurrentPage();

	Task DisplayAlert(params string[] messageVariants);

	Task ShowNonDismissableAlert(string message);

	Task HideNonDismissableAlert();

	void UpdateStatusTab(KeyValuePair<string, string>[] newValues, ConnectButtonVisible button);

	void UpdateDashboardValues(KeyValuePair<string, string>[] newDashboardValues);

	void UpdateAcceleration(List<KeyValuePair<string, string>> newAccelerationValues, string speedTitle);

	void UpdateDashboardPagesList(List<KeyValuePair<string, int>> pages);

	void OnUserSelectedDashboardPageIndex(int idx);

	void OpenDashboard(string title);

	void OpenEnhancedDashboard(CarPlayDashboardPage page);

	void UpdateEnhancedDashboard(CarPlayDashboardPage page);

	void OnDashboardConfigurationUpdated();
}
