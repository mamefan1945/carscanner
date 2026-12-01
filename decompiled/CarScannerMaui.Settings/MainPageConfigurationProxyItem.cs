using System;
using System.ComponentModel;
using System.Windows.Input;
using CarScannerMaui.Coding;
using CarScannerMaui.OBD2;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.ApplicationModel;
using Newtonsoft.Json;

namespace CarScannerMaui.Settings;

public class MainPageConfigurationProxyItem : INotifyPropertyChanged
{
	private MainPageButtons _ButtonType;

	private bool _IsVisible = true;

	private Func<bool> IsAvailableFunc;

	private static Func<bool> AvailableWhenConnectedToECU = () => App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU;

	private static Func<bool> AvailableWhenConnectedToELMorECU = () => (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU || App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToELM) ? true : false;

	private static Func<bool> AvailableWhenDisconnected = () => App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected;

	private LocalizedString _LocalizedString;

	public MainPageButtons ButtonType
	{
		get
		{
			return _ButtonType;
		}
		set
		{
			_ButtonType = value;
			BuildButtonProperties(value);
		}
	}

	public bool IsVisibleForConfiguration
	{
		get
		{
			if (ButtonType == MainPageButtons.Purchase)
			{
				return true;
			}
			return _IsVisible;
		}
		set
		{
			if (_IsVisible != value)
			{
				if (ButtonType == MainPageButtons.Purchase)
				{
					_IsVisible = true;
				}
				else
				{
					_IsVisible = value;
				}
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsVisibleForConfiguration"));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsVisible"));
			}
		}
	}

	[JsonIgnore]
	public bool IsVisible
	{
		get
		{
			if (ButtonType == MainPageButtons.Coding)
			{
				if (!_IsVisible)
				{
					return false;
				}
				if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU && CodingListModel.IsCodingAvailable(checkVin: false))
				{
					return true;
				}
				return false;
			}
			if (ButtonType == MainPageButtons.Purchase)
			{
				if (SharedSettings.Current.AdsProductPurchased)
				{
					return false;
				}
				return true;
			}
			if (ButtonType == MainPageButtons.Settings)
			{
				return true;
			}
			return _IsVisible;
		}
		set
		{
			if (_IsVisible != value)
			{
				_IsVisible = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsVisible"));
			}
		}
	}

	private static Func<bool> AvailableAlways => () => true;

	[JsonIgnore]
	public bool IsEnabled => IsAvailableFunc?.Invoke() == true;

	public string Image { get; set; }

	[JsonIgnore]
	public LocalizedString LocalizedString
	{
		get
		{
			return _LocalizedString;
		}
		set
		{
			if (_LocalizedString != value)
			{
				_LocalizedString = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LocalizedString"));
			}
		}
	}

	public ICommand TappedCommand { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public MainPageConfigurationProxyItem()
	{
		App.OBDReader.StatusChanged += OBDReader_StatusChanged;
	}

	private void OBDReader_StatusChanged(OBDDataReaderStatus NewStatus)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsEnabled"));
			if (ButtonType == MainPageButtons.Coding)
			{
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsVisible"));
			}
		});
	}

	public MainPageConfigurationProxyItem(MainPageButtons ButtonType)
		: this()
	{
		this.ButtonType = ButtonType;
	}

	public MainPageConfigurationProxyItem(MainPageButtons ButtonType, bool IsVisible)
		: this(ButtonType)
	{
		this.IsVisible = IsVisible;
	}

	private void BuildButtonProperties(MainPageButtons value)
	{
		switch (value)
		{
		case MainPageButtons.Acceleration:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnSpeedTest"]);
			Image = "main_race.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.AllSensors:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnAllSensors"]);
			Image = "main_list2.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.Dashboard:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnDashboard"]);
			Image = "main_dashboard4.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.DTC:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnDtcErrors"]);
			Image = "main_dtc.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.DataRecords:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnRecords"]);
			Image = "main_records.png";
			IsAvailableFunc = AvailableAlways;
			break;
		case MainPageButtons.EcoTests:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnEmissionTests"]);
			Image = "main_exhaust.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.FreezeFrame:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnFreezeFrame"]);
			Image = "main_freezeframe.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.FuelStatistics:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnStatistics"]);
			Image = "main_gas.png";
			IsAvailableFunc = AvailableAlways;
			break;
		case MainPageButtons.LiveData:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnLiveData"]);
			Image = "main_charts.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.Mode06:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnMode06"]);
			Image = "main_mode6.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.MyCars:
			if (!string.IsNullOrEmpty(SharedSettings.Current.CurrentCarName) && SharedSettings.Current.CurrentCarName != App.LocalizationManager["garagePage_MY_CAR"])
			{
				LocalizedString = new LocalizedString(() => SharedSettings.Current.CurrentCarName);
			}
			else
			{
				LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnGarage"]);
			}
			Image = "main_car.png";
			IsAvailableFunc = AvailableWhenDisconnected;
			break;
		case MainPageButtons.Settings:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnSettings"]);
			Image = "main_settings.png";
			IsAvailableFunc = AvailableAlways;
			break;
		case MainPageButtons.Coding:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnCoding"]);
			Image = "main_coding.png";
			IsAvailableFunc = AvailableWhenConnectedToELMorECU;
			break;
		case MainPageButtons.VersionInfo:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnEcuIdents"]);
			Image = "main_cpu2.png";
			IsAvailableFunc = AvailableWhenConnectedToECU;
			break;
		case MainPageButtons.Terminal:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnTerminal"]);
			Image = "main_terminal.png";
			IsAvailableFunc = AvailableWhenConnectedToELMorECU;
			break;
		case MainPageButtons.Purchase:
			LocalizedString = new LocalizedString(() => App.LocalizationManager["main_btnBuyPro"]);
			Image = "main_buy1.png";
			IsAvailableFunc = AvailableAlways;
			break;
		}
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Image"));
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("LocalizedString"));
	}

	internal void NotifyVisibleChanged()
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("IsVisible"));
	}

	public void UnsubscribeFromEvents()
	{
		App.OBDReader.StatusChanged -= OBDReader_StatusChanged;
	}
}
