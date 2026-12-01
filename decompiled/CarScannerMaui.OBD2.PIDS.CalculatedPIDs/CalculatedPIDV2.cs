using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs;

public class CalculatedPIDV2 : PID, IPID, INotifyPropertyChanged, IPIDFloatValue, IPIDWithRequiredPids
{
	protected int LowPriorityInterval = 15;

	private int LowPriorityCounter;

	protected List<IPID> lowPriorityRequiredPIDs = new List<IPID>();

	protected List<IPID> requiredPIDs = new List<IPID>();

	private IPIDFloatValue _DependancyPID;

	private double _Value;

	private UnitsHelper.Units _Units;

	public IReadOnlyList<IPID> LowPriorityRequiredPIDs => lowPriorityRequiredPIDs;

	public IReadOnlyList<IPID> RequiredPIDs => requiredPIDs;

	public IPIDFloatValue DependencyPID
	{
		get
		{
			return _DependancyPID;
		}
		protected set
		{
			if (_DependancyPID != null)
			{
				_DependancyPID.ValueChanged -= DependencyPID_ValueChanged;
			}
			if (value != null)
			{
				_DependancyPID = value;
				_DependancyPID.ValueChanged -= DependencyPID_ValueChanged;
				_DependancyPID.ValueChanged += DependencyPID_ValueChanged;
				if (!requiredPIDs.Contains(value))
				{
					requiredPIDs.Add(value);
				}
			}
			else
			{
				IsAvailable = false;
			}
		}
	}

	public double Value
	{
		get
		{
			return _Value;
		}
		private set
		{
			_Value = value;
			NotifyPropertyChanged("Value");
			OnValueChanged();
		}
	}

	public UnitsHelper.Units Units
	{
		get
		{
			return _Units;
		}
		set
		{
			_Units = value;
			NotifyPropertyChanged("Units");
		}
	}

	public string TextValueVariants { get; set; } = "";

	protected CalculatedPIDV2(string name, string command = "", UnitsHelper.Units units = UnitsHelper.Units.None, double min = 0.0, double max = 1.0, Roles role = Roles.None)
		: base(name, command)
	{
		Units = units;
		Command = command;
		Minimum = min;
		Maximum = max;
		Role = role;
	}

	private void DependencyPID_ValueChanged(object sender, PID e)
	{
		try
		{
			if (e == null || e.TimeStamp == TimeStamp)
			{
				return;
			}
			TimeStamp = e.TimeStamp;
			bool flag = true;
			foreach (IPID requiredPID in requiredPIDs)
			{
				if (requiredPID == null)
				{
					flag = false;
					break;
				}
				TimeSpan timeStamp = requiredPID.TimeStamp;
				if (Math.Abs(TimeStamp.Ticks - timeStamp.Ticks) > 50000000)
				{
					if (!(this is PID_InstantFuelRate) || requiredPID.Role != Roles.LAMBDA)
					{
						flag = false;
					}
					break;
				}
			}
			if (flag && Calculate((IPIDFloatValue)e, out var result))
			{
				Value = result;
			}
			if (LowPriorityCounter == 0)
			{
				foreach (IPID lowPriorityRequiredPID in lowPriorityRequiredPIDs)
				{
					if (lowPriorityRequiredPID != null && lowPriorityRequiredPID.IsAvailable)
					{
						App.OBDReader.AddRequestToQueue(new OBDRequest(lowPriorityRequiredPID.Command, Repeat: false, (PID)lowPriorityRequiredPID));
					}
				}
			}
			LowPriorityCounter++;
			if (LowPriorityCounter > LowPriorityInterval)
			{
				LowPriorityCounter = 0;
			}
		}
		catch (Exception)
		{
		}
	}

	protected virtual bool Calculate(IPIDFloatValue pid, out double result)
	{
		throw new NotImplementedException("Calculate not implemented in " + Name + " " + Command);
	}

	protected void SetValue(double val)
	{
		Value = val;
	}

	public virtual void Initialize()
	{
		CheckAndSetAvailable();
	}

	protected virtual void CheckAndSetAvailable()
	{
		IPID[] array = requiredPIDs.Concat(lowPriorityRequiredPIDs).ToArray();
		if (array.Length == 0)
		{
			IsAvailable = false;
			return;
		}
		IPID[] array2 = array;
		foreach (IPID iPID in array2)
		{
			if (iPID == null)
			{
				IsAvailable = false;
				return;
			}
			if (!iPID.IsAvailable)
			{
				IsAvailable = false;
				return;
			}
		}
		IsAvailable = true;
	}

	public virtual void ResetValues()
	{
		Value = 0.0;
	}

	public virtual void RequestLowPriorityPIDs(bool ForceRequest = false)
	{
		LowPriorityCounter++;
		if (LowPriorityCounter < LowPriorityInterval && !ForceRequest)
		{
			return;
		}
		LowPriorityCounter = 0;
		foreach (IPID lowPriorityRequiredPID in lowPriorityRequiredPIDs)
		{
			if (!lowPriorityRequiredPID.IsAvailable)
			{
				continue;
			}
			if (lowPriorityRequiredPID is CalculatedPIDV2)
			{
				List<OBDRequest> list = new List<OBDRequest>(2);
				LiveDataPIDModel.GetRequests(lowPriorityRequiredPID, list);
				foreach (OBDRequest item in list)
				{
					item.Repeat = false;
					App.OBDReader.AddRequestToQueue(item);
				}
			}
			else
			{
				App.OBDReader.AddRequestToQueue(lowPriorityRequiredPID.Command);
			}
		}
	}

	void IPIDFloatValue.SetValue(double value)
	{
	}

	public string GetTextValueVariantOrNull(double value)
	{
		return null;
	}
}
