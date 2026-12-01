using System;
using System.Collections.ObjectModel;
using System.Linq;
using Newtonsoft.Json;

namespace CarScannerMaui.Settings;

internal class MainPageConfigurationModel
{
	private static MainPageConfigurationModel _Instance;

	public static MainPageConfigurationModel Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = new MainPageConfigurationModel();
			}
			return _Instance;
		}
	}

	public ObservableCollection<MainPageConfigurationProxyItem> Configuration { get; private set; } = new ObservableCollection<MainPageConfigurationProxyItem>();

	internal void Save()
	{
		string mainPageButtonsConfiguration = JsonConvert.SerializeObject(Configuration);
		SharedSettings.Current.MainPageButtonsConfiguration = mainPageButtonsConfiguration;
	}

	private MainPageConfigurationModel()
	{
		string mainPageButtonsConfiguration = SharedSettings.Current.MainPageButtonsConfiguration;
		if (string.IsNullOrEmpty(mainPageButtonsConfiguration))
		{
			ResetToDefault();
			return;
		}
		try
		{
			Configuration = JsonConvert.DeserializeObject<ObservableCollection<MainPageConfigurationProxyItem>>(mainPageButtonsConfiguration);
			AddMissingEntries();
			MainPageConfigurationProxyItem mainPageConfigurationProxyItem = Configuration.FirstOrDefault((MainPageConfigurationProxyItem mainPageConfigurationProxyItem2) => mainPageConfigurationProxyItem2.ButtonType == MainPageButtons.Coding);
			if (mainPageConfigurationProxyItem != null)
			{
				mainPageConfigurationProxyItem.IsVisible = true;
			}
		}
		catch (Exception)
		{
			ResetToDefault();
		}
	}

	private void AddMissingEntries()
	{
		try
		{
			foreach (object value in Enum.GetValues(typeof(MainPageButtons)))
			{
				MainPageButtons buttonType = (MainPageButtons)value;
				if (!Configuration.Any((MainPageConfigurationProxyItem mainPageConfigurationProxyItem) => mainPageConfigurationProxyItem.ButtonType == buttonType))
				{
					Configuration.Add(new MainPageConfigurationProxyItem(buttonType, IsVisible: false));
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void ResetToDefault()
	{
		foreach (MainPageConfigurationProxyItem item in Configuration)
		{
			item?.UnsubscribeFromEvents();
		}
		Configuration.Clear();
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.Dashboard, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.LiveData, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.AllSensors, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.DTC, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.FreezeFrame, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.Mode06, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.Purchase, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.MyCars, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.Settings, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.FuelStatistics, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.VersionInfo, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.DataRecords, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.Acceleration, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.EcoTests, IsVisible: true));
		Configuration.Add(new MainPageConfigurationProxyItem(MainPageButtons.Coding, IsVisible: true));
		AddMissingEntries();
	}
}
