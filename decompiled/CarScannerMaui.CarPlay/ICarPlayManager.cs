using System;
using System.Collections.Generic;
using System.ComponentModel;
using CarScannerMaui.OBD2;

namespace CarScannerMaui.CarPlay;

public interface ICarPlayManager : INotifyPropertyChanged
{
	CarPlayPages CurrentPage { get; }

	bool IsConnected { get; }

	bool IsDelegateConnected { get; }

	ICarPlayDelegate CarPlayDelegate { get; }

	CarPlayDashboardModel DashboardModel { get; }

	event EventHandler Connected;

	event EventHandler Disconnected;

	event EventHandler<CarPlayPages> CarPlayPageChanged;

	void OnAccelerationConfigurationChanged();

	void OnDashboardConfigurationUpdated();

	void OnOBDStatusChanged(OBDDataReaderStatus status);

	void UpdateRequests(List<OBDRequest> requests);

	void OnDisconnectTapped();

	void OnConnectTapped();

	void ResetAcceleration();

	void DisplayAlert(string message);

	void OnDashboardPageSelectedIndex(object sender, int idx);

	void OnVINLoaded(string VIN);

	void DisplayNonDismissableAlert(string message);

	void HideNonDismissableAlert();

	KeyValuePair<string, string>[] GetDashboardValues();
}
