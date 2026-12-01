using System;
using System.ComponentModel;

namespace CarScannerMaui.Coding.DB.MQB;

internal class LanguageItem : INotifyPropertyChanged, IDisposable
{
	private string _Name = "";

	private string _Code = "";

	private bool _IsChecked;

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

	public string Code
	{
		get
		{
			return _Code;
		}
		set
		{
			_Code = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Code"));
		}
	}

	public bool IsChecked
	{
		get
		{
			return _IsChecked;
		}
		set
		{
			if (_IsChecked != value)
			{
				_IsChecked = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsChecked"));
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public LanguageItem(string code, string name)
	{
		Code = code;
		Name = name;
		IsChecked = false;
	}

	public void Dispose()
	{
		PropertyChanged = null;
	}
}
