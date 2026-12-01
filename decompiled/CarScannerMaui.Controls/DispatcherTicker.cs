using System;
using Microsoft.Maui.Dispatching;

namespace CarScannerMaui.Controls;

internal sealed class DispatcherTicker : IFrameTicker, IDisposable
{
	private readonly IDispatcherTimer _timer;

	private DateTime _last;

	public bool IsRunning => _timer.IsRunning;

	public event Action<double> Tick;

	public DispatcherTicker(IDispatcher dispatcher)
	{
		_timer = dispatcher.CreateTimer();
		_timer.Interval = TimeSpan.FromMilliseconds(16L);
		_timer.Tick += (object? _, EventArgs __) =>
		{
			DateTime utcNow = DateTime.UtcNow;
			double num = ((_last == default(DateTime)) ? 0.0 : (utcNow - _last).TotalSeconds);
			_last = utcNow;
			if (num < 0.0)
			{
				num = 0.0;
			}
			if (num > 1.0 / 15.0)
			{
				num = 1.0 / 15.0;
			}
			Tick?.Invoke(num);
		};
	}

	public void Start()
	{
		if (!_timer.IsRunning)
		{
			_last = default;
			_timer.Start();
		}
	}

	public void Stop()
	{
		_timer.Stop();
	}

	public void Dispose()
	{
		_timer.Stop();
	}
}
