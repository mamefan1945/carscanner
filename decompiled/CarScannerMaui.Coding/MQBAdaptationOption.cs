using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using Newtonsoft.Json;

namespace CarScannerMaui.Coding;

public class MQBAdaptationOption : INotifyPropertyChanged
{
	private string _Title = "";

	private string _Value = "";

	private string _ReadOnlyValue = "";

	[JsonIgnore]
	public string TitleRaw
	{
		get
		{
			return _Title;
		}
		set
		{
			_Title = value;
			OnPropertyChanged("Title");
			OnPropertyChanged("TitleRaw");
		}
	}

	[JsonProperty("TTL")]
	public string Title
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.Name;
			}
			return _Title;
		}
		set
		{
			_Title = value;
			OnPropertyChanged("Title");
		}
	}

	[JsonProperty("VL")]
	public string Value
	{
		get
		{
			return _Value;
		}
		set
		{
			_Value = value;
			OnPropertyChanged("Value");
		}
	}

	[JsonProperty("ROVL")]
	public string ReadOnlyValue
	{
		get
		{
			return _ReadOnlyValue;
		}
		set
		{
			_ReadOnlyValue = value;
			OnPropertyChanged("ReadOnlyValue");
		}
	}

	public ObservableCollection<TranslationItem> Translations { get; private set; } = new ObservableCollection<TranslationItem>();

	public event PropertyChangedEventHandler PropertyChanged;

	public MQBAdaptationOption(string Title, string Value)
	{
		this.Title = Title;
		this.Value = Value;
		if (this.Title == "RES_ENABLE" || this.Title == "RES_ENABLED")
		{
			this.Title = Translate.GetString("coding_EnableOption");
		}
		else if (this.Title == "RES_DISABLE" || this.Title == "RES_DISABLED")
		{
			this.Title = Translate.GetString("coding_DisableOption");
		}
		else if (this.Title.StartsWith("RES:"))
		{
			this.Title = Translate.GetString(Title.Substring(4));
		}
	}

	public MQBAdaptationOption(string Title, string Value, params TranslationItem[] translations)
	{
		this.Title = Title;
		this.Value = Value;
		if (translations != null)
		{
			foreach (TranslationItem item in translations)
			{
				Translations.Add(item);
			}
		}
		if (this.Title == "RES_ENABLE" || this.Title == "RES_ENABLED")
		{
			this.Title = Translate.GetString("coding_EnableOption");
		}
		else if (this.Title == "RES_DISABLE" || this.Title == "RES_DISABLED")
		{
			this.Title = Translate.GetString("coding_DisableOption");
		}
		else if (this.Title.StartsWith("RES:"))
		{
			this.Title = Translate.GetString(Title.Substring(4));
		}
	}

	[JsonConstructor]
	public MQBAdaptationOption(string Title, string Value, string ReadOnlyValue, params TranslationItem[] translations)
	{
		this.Title = Title;
		this.Value = Value;
		if (ReadOnlyValue != null)
		{
			this.ReadOnlyValue = ReadOnlyValue;
		}
		if (translations != null)
		{
			foreach (TranslationItem item in translations)
			{
				Translations.Add(item);
			}
		}
		if (this.Title == "RES_ENABLE" || this.Title == "RES_ENABLED")
		{
			this.Title = Translate.GetString("coding_EnableOption");
		}
		else if (this.Title == "RES_DISABLE" || this.Title == "RES_DISABLED")
		{
			this.Title = Translate.GetString("coding_DisableOption");
		}
		else if (this.Title != null && this.Title.StartsWith("RES:"))
		{
			this.Title = Translate.GetString(Title.Substring(4));
		}
	}

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public MQBAdaptationOption Clone()
	{
		return new MQBAdaptationOption(Title, Value)
		{
			Translations = new ObservableCollection<TranslationItem>(Translations.Select((TranslationItem translationItem) => translationItem.Clone()).ToList())
		};
	}
}
