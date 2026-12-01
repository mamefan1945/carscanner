using System.ComponentModel;

namespace CarScannerMaui.Localization;

public sealed record LanguageDefinition(int Id, string NativeName, string? CultureName, int DisplayOrder) : INotifyPropertyChanged
{
	public string DisplayName
	{
		get
		{
			if (Id != 0)
			{
				return NativeName;
			}
			return Translate.GetString("common_Auto");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	internal void NotifyDisplayNameChanged()
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("DisplayName"));
	}
}
