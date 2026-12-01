using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.ViewModels;

public class BrandsViewModel : INotifyPropertyChanged
{
	private ProfileV2Model model;

	private string _Filter = "";

	private object lock_obj = new object();

	public ObservableCollection<string> Brands { get; private set; } = new ObservableCollection<string>();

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

	public string SelectedBrand => SharedSettings.Current.SelectedBrand;

	public event PropertyChangedEventHandler? PropertyChanged;

	public BrandsViewModel(ProfileV2Model model)
	{
		this.model = model;
		LoadBrands();
	}

	private void LoadBrands()
	{
		foreach (string brand in model.Brands)
		{
			Brands.Add(brand);
		}
	}

	private async void WaitForFilterChanged()
	{
		string old_filter = Filter;
		await Task.Delay(500);
		if (old_filter == Filter)
		{
			UpdateBrands();
		}
	}

	private async void UpdateBrands()
	{
		List<string> filtered = model.GetBrandsWithFilter(Filter);
		MainThread.BeginInvokeOnMainThread(() =>
		{
			lock (lock_obj)
			{
				Brands.Clear();
				foreach (string item in filtered)
				{
					Brands.Add(item);
				}
			}
		});
	}
}
