using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.ProfilesV2;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.ViewModels;

internal class ProfileSelectorPageModel : INotifyPropertyChanged
{
	private ProfileV2Model model;

	private string _Filter = "";

	private object lock_obj = new object();

	public string Brand { get; private set; }

	public ObservableCollection<ProfileCatalogFitmentV8> Profiles { get; private set; } = new ObservableCollection<ProfileCatalogFitmentV8>();

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (_Filter != value)
			{
				_Filter = value;
				WaitForFilterChanged();
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public ProfileSelectorPageModel(ProfileV2Model model, string brand)
	{
		this.model = model;
		Brand = brand;
		UpdateProfiles();
	}

	private async void WaitForFilterChanged()
	{
		string old_filter = Filter;
		await Task.Delay(500);
		if (old_filter == Filter)
		{
			UpdateProfiles();
		}
	}

	private async void UpdateProfiles()
	{
		List<ProfileCatalogFitmentV8> filtered = model.GetCatalogProfilesForBrandWithFilter(Brand, Filter);
		MainThread.BeginInvokeOnMainThread(() =>
		{
			lock (lock_obj)
			{
				Profiles.Clear();
				foreach (ProfileCatalogFitmentV8 item in filtered)
				{
					Profiles.Add(item);
				}
			}
		});
	}
}
