using System.ComponentModel;

namespace CarScannerMaui.Coding.PagesV2;

internal class LongCodingModel : INotifyPropertyChanged
{
	private bool _UseCustomAddress;

	private string _CustomAddress = "";

	private HexStringObject _Data = new HexStringObject("");

	public bool UseCustomAddress
	{
		get
		{
			return _UseCustomAddress;
		}
		set
		{
			_UseCustomAddress = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("UseCustomAddress"));
		}
	}

	public string CustomAddress
	{
		get
		{
			return _CustomAddress;
		}
		set
		{
			if (value != null)
			{
				_CustomAddress = value.Replace(" ", "").Trim();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CustomAddress"));
			}
		}
	}

	public HexStringObject Data
	{
		get
		{
			return _Data;
		}
		set
		{
			_Data = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Data"));
		}
	}

	public ICodingContainer Coding { get; private set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public LongCodingModel(ICodingContainer coding)
	{
		Coding = coding;
	}
}
