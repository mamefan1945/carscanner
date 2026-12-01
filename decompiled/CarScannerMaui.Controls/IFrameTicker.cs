using System;

namespace CarScannerMaui.Controls;

public interface IFrameTicker : IDisposable
{
	bool IsRunning { get; }

	event Action<double> Tick;

	void Start();

	void Stop();
}
