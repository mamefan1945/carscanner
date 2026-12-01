using System.ComponentModel;
using System.Text;

namespace CarScannerMaui.OBD2.PIDS;

public class ECUTest : INotifyPropertyChanged
{
	private bool _available;

	private bool _complete;

	public bool Available
	{
		get
		{
			return _available;
		}
		set
		{
			if (_available != value)
			{
				_available = value;
				OnPropertyChanged("Available");
			}
		}
	}

	public bool Complete
	{
		get
		{
			return _complete;
		}
		set
		{
			if (_complete != value)
			{
				_complete = value;
				OnPropertyChanged("Complete");
			}
		}
	}

	public string Name { get; set; }

	public TestPidCycle Cycle { get; set; }

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public ECUTest(string Name)
	{
		this.Name = Name;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(5);
		stringBuilder.Append(Name);
		stringBuilder.Append(": ");
		if (Available)
		{
			stringBuilder.Append(Translate.GetString("test_Available"));
		}
		else
		{
			stringBuilder.Append(Translate.GetString("test_NotAvailable"));
		}
		stringBuilder.Append("/");
		if (Complete)
		{
			stringBuilder.Append(Translate.GetString("test_Completed"));
		}
		else
		{
			stringBuilder.Append(Translate.GetString("test_NotCompleted"));
		}
		return stringBuilder.ToString();
	}
}
