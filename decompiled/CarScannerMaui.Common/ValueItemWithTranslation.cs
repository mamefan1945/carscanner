using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using Newtonsoft.Json;

namespace CarScannerMaui.Common;

public class ValueItemWithTranslation : INotifyPropertyChanged
{
	private string _Value = "";

	private string _Title = "";

	private string _Description = "";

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
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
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
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Title"));
		}
	}

	public ObservableCollection<TranslationItem> Translations { get; private set; } = new ObservableCollection<TranslationItem>();

	[JsonProperty("DSC")]
	public string Description
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.ShortName;
			}
			return _Description;
		}
		set
		{
			_Description = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Description"));
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ValueItemWithTranslation Clone()
	{
		return new ValueItemWithTranslation
		{
			Title = Title,
			Description = Description,
			Translations = new ObservableCollection<TranslationItem>(Translations.Select((TranslationItem translationItem) => translationItem.Clone()).ToList())
		};
	}
}
