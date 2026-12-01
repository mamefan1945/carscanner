using System;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.OBD2.PIDS;

internal class DeviceTimePID : PIDWithStringValue, IDisposable
{
	private Timer? _timer;

	private volatile bool _isRunning;

	private static DeviceTimePID _Instance;

	public static DeviceTimePID Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = new DeviceTimePID();
			}
			return _Instance;
		}
	}

	public override bool IsAvailable
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	private DeviceTimePID()
		: base(Translate.GetString("PID_CurrentTime"), "", (byte[] data) => string.Empty)
	{
		Command = "";
		Id = 800;
	}

	public void Start()
	{
		if (_isRunning)
		{
			return;
		}
		try
		{
			if (_timer == null)
			{
				_timer = new Timer(1000.0)
				{
					AutoReset = true
				};
				_timer.Elapsed += OnTimerElapsed;
			}
			_isRunning = true;
			_timer.Start();
		}
		catch
		{
			_isRunning = false;
		}
	}

	public void Stop()
	{
		_isRunning = false;
		try
		{
			_timer?.Stop();
		}
		catch
		{
		}
	}

	private void OnTimerElapsed(object? sender, ElapsedEventArgs e)
	{
		if (!_isRunning)
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			if (!_isRunning)
			{
				return;
			}
			try
			{
				DateTime nowSafe = DateTimeNowHelper.NowSafe;
				TimeStamp = new TimeSpan(nowSafe.Ticks);
				if (SharedSettings.Current.CurrentTimeShowSeconds)
				{
					Value = $"{nowSafe:HH:mm:ss}";
				}
				else
				{
					Value = $"{nowSafe:HH:mm}";
				}
			}
			catch
			{
			}
		});
	}

	public override void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
	}

	public new void Dispose()
	{
		_isRunning = false;
		Timer timer = _timer;
		_timer = null;
		if (timer == null)
		{
			return;
		}
		try
		{
			timer.Stop();
			timer.Elapsed -= OnTimerElapsed;
			timer.Dispose();
		}
		catch
		{
		}
	}
}
