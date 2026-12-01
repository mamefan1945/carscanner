using System.ComponentModel;

namespace CarScannerMaui.OBD2.PIDS;

public class SensorPID : PID, IPIDFloatValue, IPID, INotifyPropertyChanged
{
	protected double _Value;

	public override bool IsAvailable
	{
		get
		{
			return base.IsAvailable;
		}
		set
		{
			base.IsAvailable = value;
		}
	}

	public UnitsHelper.Units Units { get; set; }

	public virtual double Value
	{
		get
		{
			return _Value;
		}
		protected set
		{
			_Value = value;
			TimeStamp = App.OBDReader.stopwatch.Elapsed;
			OnValueChanged();
		}
	}

	public new Roles Role { get; set; }

	public string TextValueVariants => "";

	public void SendNaN()
	{
		TimeStamp = App.OBDReader.stopwatch.Elapsed;
		Value = double.NaN;
	}

	public SensorPID(string Name, string Command, UnitsHelper.Units units)
		: base(Name, Command)
	{
		Units = units;
	}

	public virtual void Stop()
	{
	}

	public virtual void Start()
	{
	}

	public virtual void Initialize()
	{
	}

	protected override void ValueChangedSubscriptionAdded()
	{
	}

	protected override void ValueChangedSubscriptionRemoved()
	{
	}

	public void SetValue(double value)
	{
	}

	public string GetTextValueVariantOrNull(double value)
	{
		return null;
	}
}
