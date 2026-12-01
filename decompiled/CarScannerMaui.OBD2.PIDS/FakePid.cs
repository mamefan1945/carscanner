using System;
using System.ComponentModel;
using System.Timers;

namespace CarScannerMaui.OBD2.PIDS;

internal class FakePid : PID, IPIDFloatValue, IPID, INotifyPropertyChanged
{
	private bool directionPositive = true;

	private Timer _timer;

	private double _Value;

	public int Steps { get; set; } = 10;

	public TimeSpan TimerInterval { get; set; } = TimeSpan.FromMilliseconds(250L);

	public double Value
	{
		get
		{
			return _Value;
		}
		set
		{
			if (_Value != value)
			{
				_Value = value;
				TimeStamp = new TimeSpan(DateTime.Now.Ticks);
				OnValueChanged();
			}
		}
	}

	public UnitsHelper.Units Units { get; set; }

	public string TextValueVariants => "";

	public FakePid(double min, double max, string name = "Fake PID", string command = "0000")
		: base(name, command)
	{
		_timer = new Timer();
		_timer.Elapsed += _timer_Elapsed;
		Minimum = min;
		Maximum = max;
	}

	private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		CalcNewValue(Value, Minimum, Maximum, Steps, out var newValue, ref directionPositive);
		Value = newValue;
	}

	public static void CalcNewValue(double oldValue, double minRange, double maxRange, int steps, out double newValue, ref bool increasingDirection)
	{
		if (steps <= 0)
		{
			throw new ArgumentException("steps must be positive", "steps");
		}
		if (double.IsNaN(oldValue) || double.IsNaN(minRange) || double.IsNaN(maxRange))
		{
			throw new ArgumentException("Values cannot be NaN");
		}
		if (double.IsInfinity(oldValue) || double.IsInfinity(minRange) || double.IsInfinity(maxRange))
		{
			throw new ArgumentException("Values cannot be Infinity");
		}
		double num = (maxRange - minRange) / (double)steps;
		if (num == 0.0)
		{
			newValue = oldValue;
		}
		else if (increasingDirection)
		{
			double num2 = oldValue + num;
			if (num2 > maxRange)
			{
				increasingDirection = false;
				newValue = oldValue - num;
			}
			else
			{
				newValue = num2;
			}
		}
		else
		{
			double num3 = oldValue - num;
			if (num3 < minRange)
			{
				increasingDirection = true;
				newValue = oldValue + num;
			}
			else
			{
				newValue = num3;
			}
		}
	}

	public void Start()
	{
		_timer.Stop();
		_timer.Interval = TimerInterval.TotalMilliseconds;
		_timer.Start();
	}

	public void Stop()
	{
		_timer.Stop();
	}

	public string GetTextValueVariantOrNull(double value)
	{
		return Value.ToString();
	}

	public void SetValue(double value)
	{
		Start();
	}
}
