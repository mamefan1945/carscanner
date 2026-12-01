using System.ComponentModel;

namespace CarScannerMaui.Coding.PagesV2;

internal class HexCodingModel : INotifyPropertyChanged
{
	private bool _UseCustomAddress;

	private string _CustomReadAddress = "";

	private string _CustomWriteAddress = "";

	private HexStringObject _Data;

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

	public string CustomReadAddress
	{
		get
		{
			return _CustomReadAddress;
		}
		set
		{
			if (value != null)
			{
				_CustomReadAddress = value.Replace(" ", "").Trim();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CustomReadAddress"));
			}
		}
	}

	public string CustomWriteAddress
	{
		get
		{
			return _CustomWriteAddress;
		}
		set
		{
			if (value != null)
			{
				_CustomWriteAddress = value.Replace(" ", "").Trim();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CustomWriteAddress"));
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

	public HexCodingModel(ICodingContainer coding)
	{
		bool variableDataLength = false;
		if (coding is CustomizableCodingTemplate && !(coding as CustomizableCodingTemplate).MakeChangesToInitialData)
		{
			variableDataLength = true;
		}
		_Data = new HexStringObject("")
		{
			VariableDataLength = variableDataLength
		};
		Coding = coding;
		if (coding is CustomizableCodingTemplate)
		{
			CustomizableCodingTemplate customizableCodingTemplate = (CustomizableCodingTemplate)coding;
			CustomReadAddress = customizableCodingTemplate.ReadModeAndAddress;
			CustomWriteAddress = customizableCodingTemplate.WriteModeAndAddress;
		}
	}
}
