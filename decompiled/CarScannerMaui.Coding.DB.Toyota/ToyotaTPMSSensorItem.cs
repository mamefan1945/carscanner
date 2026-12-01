using System.ComponentModel;
using CarScannerMaui.Common;

namespace CarScannerMaui.Coding.DB.Toyota;

internal class ToyotaTPMSSensorItem : INotifyPropertyChanged
{
	private string _Value = "";

	public string Value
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

	public event PropertyChangedEventHandler PropertyChanged;

	public ToyotaTPMSSensorItem(string id, byte[] data)
	{
		if (data == null)
		{
			Value = "Not ready";
			return;
		}
		string text = BitHelpers.ByteArrayToHexString(data);
		Value = text.Substring(1);
	}
}
