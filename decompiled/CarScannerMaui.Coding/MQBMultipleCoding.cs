using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.Coding;

public class MQBMultipleCoding : ICodingContainer, INotifyPropertyChanged
{
	private ICodingContainer[] codings;

	private string _Name = "";

	private string _Description = "";

	private string _InnerDescription = "";

	private string _CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;

	private string _Password = "";

	public bool ShouldUpdateInternalNames { get; set; } = true;

	public string Name
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.Name;
			}
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
		}
	}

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
			OnPropertyChanged("Description");
		}
	}

	public string InnerDescription
	{
		get
		{
			TranslationItem translationItem = Translations.FirstOrDefault((TranslationItem translationItem2) => translationItem2.Language == App.CurrentLanguageCode);
			if (translationItem != null)
			{
				return translationItem.AdditionalText;
			}
			return _InnerDescription;
		}
		set
		{
			_InnerDescription = value;
			OnPropertyChanged("InnerDescription");
		}
	}

	public List<TranslationItem> Translations { get; set; } = new List<TranslationItem>();

	public string CurrentState
	{
		get
		{
			return _CurrentState;
		}
		protected set
		{
			_CurrentState = value;
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("CurrentState"));
		}
	}

	public bool PasswordVisible { get; set; }

	public string Password
	{
		get
		{
			return _Password;
		}
		set
		{
			_Password = value;
			OnPropertyChanged("Password");
		}
	}

	public string PasswordHint { get; set; } = "";

	public AdaptationValueTypes ValueType => AdaptationValueTypes.OptionType;

	public ObservableCollection<MQBAdaptationOption> Options { get; protected set; } = new ObservableCollection<MQBAdaptationOption>();

	public CodingGroup Group { get; set; }

	public bool RequiresPro { get; set; }

	public bool HasCurrentState { get; set; } = true;

	public event PropertyChangedEventHandler PropertyChanged;

	public MQBMultipleCoding(CodingGroup Group, string Name, string Description, bool OnlyOnOption, params ICodingContainer[] Codings)
	{
		this.Group = Group;
		this.Name = Name;
		this.Description = Description;
		codings = Codings;
		Options.Add(MQBAdaptationTemplate.EnableOption);
		if (!OnlyOnOption)
		{
			Options.Add(MQBAdaptationTemplate.DisableOption);
		}
	}

	private void UpdateInternalNames()
	{
		if (ShouldUpdateInternalNames)
		{
			for (int num = 0; num < codings.Length; num++)
			{
				codings[num].Name = Name + " " + Translate.GetString("coding_Step") + " #" + (num + 1);
			}
		}
	}

	protected void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public virtual async Task<CodingRequestResult> Execute(string password, string value, string UserFriendlyValue, IProgress<string> progress, byte[] originalData = null, bool skipIfTheSameData = false)
	{
		UpdateInternalNames();
		int step = 1;
		ICodingContainer[] array = codings;
		foreach (ICodingContainer coding in array)
		{
			string step_string = string.Format(Translate.GetString("coding_progress_step"), step, codings.Length);
			step_string = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + step_string;
			progress?.Report(step_string);
			Progress<string> progress2 = new Progress<string>();
			progress2.ProgressChanged += (object sender, string internalString) =>
			{
				string value2 = step_string + "\n" + internalString;
				progress?.Report(value2);
			};
			string password2 = "";
			if (!string.IsNullOrEmpty(coding.Password))
			{
				password2 = coding.Password;
			}
			else if (!string.IsNullOrEmpty(password))
			{
				password2 = password;
			}
			CodingRequestResult codingRequestResult = await coding.Execute(password2, value, UserFriendlyValue, progress2, null, skipIfTheSameData);
			if (codingRequestResult != CodingRequestResult.Success && (codingRequestResult != CodingRequestResult.WrongDevice || !(coding is MQBEasyCodingItem) || !(coding as MQBEasyCodingItem).SkipOnWrongDevice) && (codingRequestResult == CodingRequestResult.Success || !(coding is MQBEasyCodingItem) || !(coding as MQBEasyCodingItem).SkipOnWrongDevice))
			{
				return codingRequestResult;
			}
			step++;
			await Task.Delay(3500);
		}
		return CodingRequestResult.Success;
	}

	public async Task<CodingRequestResult> UpdateCurrentState(string password, IProgress<string> progress = null)
	{
		UpdateInternalNames();
		int counter = 1;
		ICodingContainer[] array = codings;
		foreach (ICodingContainer coding in array)
		{
			string step_password = "";
			if (!string.IsNullOrEmpty(coding.Password))
			{
				step_password = coding.Password;
			}
			else if (!string.IsNullOrEmpty(password))
			{
				step_password = password;
			}
			CodingRequestResult codingRequestResult = await coding.UpdateCurrentState("");
			if (codingRequestResult == CodingRequestResult.WrongAccessKey)
			{
				codingRequestResult = await coding.UpdateCurrentState(step_password);
			}
			if (codingRequestResult != CodingRequestResult.Success)
			{
				if ((codingRequestResult != CodingRequestResult.WrongDevice || !(coding is MQBEasyCodingItem) || !(coding as MQBEasyCodingItem).SkipOnWrongDevice) && (codingRequestResult == CodingRequestResult.Success || !(coding is MQBEasyCodingItem) || !(coding as MQBEasyCodingItem).SkipOnWrongDevice))
				{
					if (codingRequestResult == CodingRequestResult.NotSupported || codingRequestResult == CodingRequestResult.InitialDataIncorrect || codingRequestResult == CodingRequestResult.InitialDataEmpty)
					{
						CurrentState = MQBAdaptationTemplate.UNSUPPORTED_TITLE;
					}
					else
					{
						CurrentState = MQBAdaptationTemplate.UNKNOWN_TITLE;
					}
				}
				return codingRequestResult;
			}
			if (coding.CurrentState == MQBAdaptationTemplate.DisableOption.Title)
			{
				CurrentState = MQBAdaptationTemplate.DisableOption.Title;
				return CodingRequestResult.Success;
			}
			counter++;
		}
		CurrentState = MQBAdaptationTemplate.EnableOption.Title;
		return CodingRequestResult.Success;
	}
}
