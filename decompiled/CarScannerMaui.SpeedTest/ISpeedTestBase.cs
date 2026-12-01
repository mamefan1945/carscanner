using System;
using System.ComponentModel;

namespace CarScannerMaui.SpeedTest;

public interface ISpeedTestBase : INotifyPropertyChanged
{
	string Value { get; set; }

	string Name { get; }

	bool IsTestFinished { get; }

	SpeedTestTypes TestType { get; }

	event EventHandler TestCompleted;

	void Start();

	void Cancel();

	void RefreshSpeedPID();
}
