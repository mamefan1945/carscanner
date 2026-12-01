using System;
using System.ComponentModel;
using System.Globalization;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common;
using Microsoft.Maui.ApplicationModel;
using Newtonsoft.Json;

namespace CarScannerMaui.OBD2.PIDS;

public class PID : IDisposable, IPID, INotifyPropertyChanged
{
	private string _Name;

	private string _ShortName;

	private string _Command;

	private string _Header = string.Empty;

	private static PID _Empty = new PID(Translate.GetString("pid_Empty"), string.Empty)
	{
		Id = -1
	};

	private bool _IsAvailable;

	private Roles _Role;

	private double _Maximum = 100.0;

	private double _Minimum;

	private int _Id;

	private ABRPRoles _ABRPRole;

	private int _SkipCycles;

	private bool _IsVisible = true;

	private bool _ShouldHideValue;

	[JsonIgnore]
	public TimeSpan TimeStamp { get; protected set; }

	[JsonProperty("NM")]
	public string Name
	{
		get
		{
			string customName = CustomName;
			if (!string.IsNullOrEmpty(customName))
			{
				return customName;
			}
			return _Name;
		}
		set
		{
			_Name = value;
			NotifyPropertyChanged("Name");
		}
	}

	[JsonProperty("SNM")]
	public string ShortName
	{
		get
		{
			string customShortName = CustomShortName;
			if (!string.IsNullOrEmpty(customShortName))
			{
				return customShortName;
			}
			if (_ShortName == null)
			{
				return Name;
			}
			return _ShortName;
		}
		set
		{
			_ShortName = value;
			NotifyPropertyChanged("ShortName");
		}
	}

	[JsonProperty("CMD")]
	public virtual string Command
	{
		get
		{
			return _Command;
		}
		set
		{
			if (value == null)
			{
				value = "";
			}
			_Command = value.ToUpper();
			NotifyPropertyChanged("Command");
		}
	}

	[JsonProperty("HDR")]
	public virtual string Header
	{
		get
		{
			return _Header;
		}
		set
		{
			if (value == null)
			{
				value = "";
			}
			_Header = value.ToUpper();
			NotifyPropertyChanged("Header");
		}
	}

	[JsonIgnore]
	public string CustomName
	{
		get
		{
			if (PIDOverrideDictionary.Instance.TryGetValue(Id, out PIDOverride value))
			{
				return value.Name;
			}
			return "";
		}
		set
		{
			if (value != CustomName)
			{
				PIDOverrideDictionary.Instance.SetProperty(Id, "Name", value);
				NotifyPropertyChanged(CustomName);
				NotifyPropertyChanged(Name);
			}
		}
	}

	[JsonIgnore]
	public string CustomShortName
	{
		get
		{
			if (PIDOverrideDictionary.Instance.TryGetValue(Id, out PIDOverride value))
			{
				return value.ShortName;
			}
			return "";
		}
		set
		{
			if (value != CustomShortName)
			{
				PIDOverrideDictionary.Instance.SetProperty(Id, "ShortName", value);
				NotifyPropertyChanged(CustomShortName);
				NotifyPropertyChanged(ShortName);
			}
		}
	}

	[JsonIgnore]
	public int CustomSkipCycles
	{
		get
		{
			if (PIDOverrideDictionary.Instance.TryGetValue(Id, out PIDOverride value))
			{
				return value.SkipCycles;
			}
			return _SkipCycles;
		}
		set
		{
			if (value != CustomSkipCycles)
			{
				PIDOverrideDictionary.Instance.SetProperty(Id, "SkipCycles", value);
				NotifyPropertyChanged("CustomSkipCycles");
				NotifyPropertyChanged("SkipCycles");
			}
		}
	}

	[JsonIgnore]
	public Roles CustomRole
	{
		get
		{
			if (PIDOverrideDictionary.Instance.TryGetValue(Id, out PIDOverride value))
			{
				return value.Role;
			}
			return Roles.UNDEFINED;
		}
		set
		{
			if (value != CustomRole)
			{
				PIDOverrideDictionary.Instance.SetProperty(Id, "Role", value);
				NotifyPropertyChanged("CustomRole");
				NotifyPropertyChanged("Role");
			}
		}
	}

	[JsonIgnore]
	public ABRPRoles CustomAbrpRole
	{
		get
		{
			if (PIDOverrideDictionary.Instance.TryGetValue(Id, out PIDOverride value))
			{
				return value.ABRPRole;
			}
			return ABRPRoles.UNDEFINED;
		}
		set
		{
			if (value != CustomAbrpRole)
			{
				PIDOverrideDictionary.Instance.SetProperty(Id, "ABRPRole", value);
				NotifyPropertyChanged("CustomAbrpRole");
				NotifyPropertyChanged("ABRPRole");
			}
		}
	}

	[JsonIgnore]
	public UnitsHelper.Units CustomUnit
	{
		get
		{
			if (this is IPIDFloatValue)
			{
				if (PIDOverrideDictionary.Instance.TryGetValue(Id, out PIDOverride value))
				{
					return value.Unit;
				}
				return UnitsHelper.Units.None;
			}
			return UnitsHelper.Units.None;
		}
		set
		{
			if (value != CustomUnit)
			{
				PIDOverrideDictionary.Instance.SetProperty(Id, "Unit", value);
				NotifyPropertyChanged("CustomUnit");
				NotifyPropertyChanged("Units");
			}
		}
	}

	public static PID Empty => _Empty;

	public virtual bool IsAvailable
	{
		get
		{
			return _IsAvailable;
		}
		set
		{
			_IsAvailable = value;
			OnIsAvailableChanged();
			NotifyPropertyChanged("IsAvailable");
		}
	}

	[JsonIgnore]
	public virtual bool HasAnnotation
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[JsonIgnore]
	public int intCommand { get; set; }

	[JsonProperty("RL")]
	public Roles Role
	{
		get
		{
			Roles customRole = CustomRole;
			if (customRole != Roles.UNDEFINED)
			{
				return customRole;
			}
			return _Role;
		}
		set
		{
			if (_Role != value)
			{
				_Role = value;
				NotifyPropertyChanged("Role");
			}
		}
	}

	[JsonProperty("MAX")]
	public double Maximum
	{
		get
		{
			return _Maximum;
		}
		set
		{
			_Maximum = value;
			NotifyPropertyChanged("Maximum");
		}
	}

	[JsonProperty("MIN")]
	public double Minimum
	{
		get
		{
			return _Minimum;
		}
		set
		{
			_Minimum = value;
			NotifyPropertyChanged("Minimum");
		}
	}

	public int Id
	{
		get
		{
			return _Id;
		}
		set
		{
			_Id = value;
			NotifyPropertyChanged("Id");
		}
	}

	[JsonIgnore]
	public bool ShouldHideValue
	{
		get
		{
			return _ShouldHideValue;
		}
		set
		{
			_ShouldHideValue = value;
			NotifyPropertyChanged("ShouldHideValue");
		}
	}

	[JsonProperty("VIS")]
	public bool IsVisible
	{
		get
		{
			return _IsVisible;
		}
		set
		{
			_IsVisible = value;
			NotifyPropertyChanged("IsVisible");
		}
	}

	public int SkipCycles
	{
		get
		{
			return CustomSkipCycles;
		}
		set
		{
			_SkipCycles = value;
			NotifyPropertyChanged("SkipCycles");
		}
	}

	[JsonIgnore]
	public string OriginalName => _Name;

	[JsonIgnore]
	public string OriginalShortName => _ShortName;

	[JsonIgnore]
	public Roles OriginalRole => _Role;

	[JsonIgnore]
	public ABRPRoles OriginalAbrpRole => _ABRPRole;

	[JsonIgnore]
	public int OriginalSkipCycles => _SkipCycles;

	public ABRPRoles ABRPRole
	{
		get
		{
			ABRPRoles customAbrpRole = CustomAbrpRole;
			if (customAbrpRole != ABRPRoles.UNDEFINED)
			{
				return customAbrpRole;
			}
			return _ABRPRole;
		}
		set
		{
			if (_ABRPRole != value)
			{
				_ABRPRole = value;
				NotifyPropertyChanged("ABRPRole");
			}
		}
	}

	public event EventHandler<PID> ValueChanged
	{
		add
		{
			if (_ValueChanged == null || !_ValueChanged.GetInvocationList().Contains(value, null))
			{
				_ValueChanged += value;
				ValueChangedSubscriptionAdded();
			}
		}
		remove
		{
			try
			{
				_ValueChanged -= value;
				if (_ValueChanged == null || (_ValueChanged != null && _ValueChanged.GetInvocationList().Length == 0))
				{
					ValueChangedSubscriptionRemoved();
				}
			}
			catch (NullReferenceException)
			{
			}
		}
	}

	protected event EventHandler<PID> _ValueChanged;

	public event EventHandler<PID> IsAvailableChanged;

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void ValueChangedSubscriptionAdded()
	{
	}

	protected virtual void ValueChangedSubscriptionRemoved()
	{
	}

	protected virtual void NotifyPropertyChanged(string PropertyName)
	{
		PropertyChangedEventHandler propertyChanged = PropertyChanged;
		if (propertyChanged == null)
		{
			return;
		}
		if (MainThread.IsMainThread)
		{
			propertyChanged(this, new PropertyChangedEventArgs(PropertyName));
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			propertyChanged(this, new PropertyChangedEventArgs(PropertyName));
		});
	}

	public virtual void OnValueChanged()
	{
		_ValueChanged?.Invoke(this, this);
	}

	public void OnIsAvailableChanged()
	{
		IsAvailableChanged?.Invoke(this, this);
	}

	public virtual void Decode(byte[] data, TimeSpan timeStamp, string response_header)
	{
		TimeStamp = timeStamp;
		OnValueChanged();
	}

	public override string ToString()
	{
		return Name;
	}

	public virtual void Dispose()
	{
		IsAvailableChanged = null;
		PropertyChanged = null;
		_ValueChanged = null;
	}

	public PID(string Name, string Command)
	{
		this.Name = Name;
		this.Command = Command;
		if (Translate.HasString("PID_" + Command + "_Short", out string target))
		{
			ShortName = target;
		}
		else
		{
			ShortName = Name;
		}
		int result = 0;
		if (int.TryParse(Command, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
		{
			intCommand = result;
		}
		else
		{
			intCommand = -1;
		}
		IsAvailable = false;
	}

	public static string GetResourceString(string key)
	{
		return Translate.GetString(key);
	}
}
