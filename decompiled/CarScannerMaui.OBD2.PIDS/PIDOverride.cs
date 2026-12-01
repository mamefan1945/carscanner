using System.ComponentModel;
using CarScannerMaui.ABRP;

namespace CarScannerMaui.OBD2.PIDS;

internal class PIDOverride : INotifyPropertyChanged
{
	private int _ID = int.MinValue;

	private int _SkipCycles;

	private string _Name = "";

	private string _ShortName = "";

	private Roles _Role = Roles.UNDEFINED;

	private ABRPRoles _ABRPRole = ABRPRoles.UNDEFINED;

	private UnitsHelper.Units _Unit;

	public int ID
	{
		get
		{
			return _ID;
		}
		set
		{
			_ID = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("_ID"));
		}
	}

	public int SkipCycles
	{
		get
		{
			return _SkipCycles;
		}
		set
		{
			_SkipCycles = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("SkipCycles"));
		}
	}

	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Name"));
		}
	}

	public string ShortName
	{
		get
		{
			return _ShortName;
		}
		set
		{
			_ShortName = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ShortName"));
		}
	}

	public Roles Role
	{
		get
		{
			return _Role;
		}
		set
		{
			_Role = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Role"));
		}
	}

	public ABRPRoles ABRPRole
	{
		get
		{
			return _ABRPRole;
		}
		set
		{
			_ABRPRole = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("ABRPRole"));
		}
	}

	public UnitsHelper.Units Unit
	{
		get
		{
			return _Unit;
		}
		set
		{
			_Unit = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Unit"));
		}
	}

	public string TextValueVariants { get; internal set; }

	public event PropertyChangedEventHandler PropertyChanged;
}
