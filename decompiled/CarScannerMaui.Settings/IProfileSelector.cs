using System;
using System.ComponentModel;

namespace CarScannerMaui.Settings;

public interface IProfileSelector : INotifyPropertyChanged
{
	string TitleText { get; set; }

	bool TitleVisible { get; set; }

	bool BackButtonVisible { get; set; }

	bool CreateBackItem { get; set; }

	event EventHandler<bool> WindowCloseRequested;

	void GoBack();
}
