using System.ComponentModel;

namespace CarScannerMaui.Common;

internal class ListItemWithValue : INotifyPropertyChanged
{
	private string _Title;

	private object _Value;

	public string Title
	{
		get
		{
			return _Title;
		}
		set
		{
			if (_Title != value)
			{
				_Title = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Title"));
			}
		}
	}

	public object Value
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
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public override string ToString()
	{
		return base.ToString();
	}
}
