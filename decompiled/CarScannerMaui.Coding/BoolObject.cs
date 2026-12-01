using System.ComponentModel;

namespace CarScannerMaui.Coding;

public class BoolObject : INotifyPropertyChanged
{
	private bool _Value;

	public bool Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;
}
