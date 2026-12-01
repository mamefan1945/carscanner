using System.ComponentModel;
using Newtonsoft.Json;

namespace CarScannerMaui.OBD2.PIDS;

public class TranslationItem : INotifyPropertyChanged
{
	private string _Language = "";

	private string _Name = "";

	private string _ShortName = "";

	private string _AdditionalText = "";

	[JsonProperty("LNG")]
	public string Language
	{
		get
		{
			return _Language;
		}
		set
		{
			_Language = value;
		}
	}

	[JsonProperty("NM")]
	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
		}
	}

	[JsonProperty("SN")]
	public string ShortName
	{
		get
		{
			return _ShortName;
		}
		set
		{
			_ShortName = value;
		}
	}

	[JsonProperty("ADT")]
	public string AdditionalText
	{
		get
		{
			return _AdditionalText;
		}
		set
		{
			_AdditionalText = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public TranslationItem()
	{
	}

	public TranslationItem(string Language, string Name, string ShortName = "", string AdditionalText = "")
	{
		this.Language = Language;
		this.Name = Name;
		this.ShortName = ShortName;
		this.AdditionalText = AdditionalText;
	}

	public TranslationItem Clone()
	{
		return new TranslationItem
		{
			Language = Language,
			Name = Name,
			ShortName = ShortName
		};
	}
}
