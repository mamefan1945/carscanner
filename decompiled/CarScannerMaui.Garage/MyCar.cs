using System;
using System.ComponentModel;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Dashboard.ProxySettings;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Pages;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Newtonsoft.Json;
using SQLite;

namespace CarScannerMaui.Garage;

[Table("cars")]
public class MyCar : INotifyPropertyChanged
{
	private string _Name = "";

	private int _Year = 2020;

	[PrimaryKey]
	[Column("id")]
	public long Id { get; set; }

	[NotNull]
	[Column("name")]
	public string Name
	{
		get
		{
			return _Name;
		}
		set
		{
			_Name = value;
			OnPropertyChanged("Name");
		}
	}

	[NotNull]
	[Column("year")]
	public int Year
	{
		get
		{
			return _Year;
		}
		set
		{
			_Year = value;
			OnPropertyChanged("Year");
		}
	}

	[Column("settings_string")]
	public string SettingsString { get; set; }

	public event PropertyChangedEventHandler? PropertyChanged;

	private void OnPropertyChanged(string name)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	public void LoadFromCurrentSettings()
	{
		string input = JsonConvert.SerializeObject(SharedSettings.Current);
		SettingsString = EncodeViaBytes(input, 57);
	}

	public Task<Tuple<bool, string>> ApplyToSettings()
	{
		return ApplyToSettings(this);
	}

	private static async Task<Tuple<bool, string>> ApplyToSettings(MyCar car)
	{
		try
		{
			bool adsProductPurchased = SharedSettings.Current.AdsProductPurchased;
			ConnectionTypes connectionType = SharedSettings.Current.ConnectionType;
			string bTLEDeviceName = SharedSettings.Current.BTLEDeviceName;
			string bTLEDeviceID = SharedSettings.Current.BTLEDeviceID;
			string bTLEServiceID = SharedSettings.Current.BTLEServiceID;
			string bTLEInputID = SharedSettings.Current.BTLEInputID;
			string bTLEOutputID = SharedSettings.Current.BTLEOutputID;
			string bTDeviceName = SharedSettings.Current.BTDeviceName;
			string bTDeviceID = SharedSettings.Current.BTDeviceID;
			SharedSettings.ResetCarSettingsToDefault();
			if (string.IsNullOrEmpty(car.SettingsString))
			{
				new SharedSettings().ConnectionType = connectionType;
			}
			else
			{
				JsonConvert.DeserializeObject<SharedSettings>(DecodeViaBytes(car.SettingsString, 57));
			}
			SharedSettings.Reload();
			SharedSettings.Current.AdsProductPurchased = adsProductPurchased;
			if (string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceID) && !string.IsNullOrEmpty(bTLEDeviceID))
			{
				SharedSettings.Current.BTLEDeviceID = bTLEDeviceID;
				SharedSettings.Current.BTLEDeviceName = bTLEDeviceName;
				SharedSettings.Current.BTLEInputID = bTLEInputID;
				SharedSettings.Current.BTLEOutputID = bTLEOutputID;
				SharedSettings.Current.BTLEServiceID = bTLEServiceID;
			}
			if (string.IsNullOrEmpty(SharedSettings.Current.BTDeviceID) && !string.IsNullOrEmpty(bTDeviceID))
			{
				SharedSettings.Current.BTDeviceID = bTDeviceID;
				SharedSettings.Current.BTDeviceName = bTDeviceName;
			}
			_ = CustomPIDViewModel.CurrentProfile.PidCollection.Count;
			_ = CustomPIDViewModel.CurrentCustom.PidCollection.Count;
			CustomPIDViewModel.CheckIdIntegrity();
			CustomPIDViewModel.EnsureUniqueIds();
			SharedSettings.Current.CurrentCarId = car.Id;
			SharedSettings.Current.CurrentCarName = car.Name;
			await Task.Run((Action)w.c);
			foreach (CustomPID item in CustomPIDViewModel.CurrentCustom.PidCollection)
			{
				item.ReloadFormula();
			}
			DriveStats.Update();
			ProxyDashboardItemConverter.Convert();
			OBDRequestQueueOptimizer.ClearResponseCounterDictionary();
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("MyCar.Apply Error: " + ex.ToString(), "ApplyToSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Garage\\MyCar.cs", 159, writeToLog: true);
			CarPlayManager.Instance?.OnDashboardConfigurationUpdated();
			return new Tuple<bool, string>(item1: false, ex.ToString());
		}
		CarPlayManager.Instance?.OnDashboardConfigurationUpdated();
		DriveStats.Update();
		SimpleMainPage.Instance?.UpdateMainButtons();
		return new Tuple<bool, string>(item1: true, "");
	}

	private static string EncodeViaBytes(string input, byte key)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		for (int num = 0; num < bytes.Length; num++)
		{
			if (num % 2 == 0)
			{
				byte b2 = bytes[num];
				b2 ^= key;
				bytes[num] = b2;
			}
			else
			{
				byte b3 = bytes[num];
				b3 += key;
				b3 += (byte)num;
				bytes[num] = b3;
			}
		}
		return Convert.ToBase64String(bytes);
	}

	private static string DecodeViaBytes(string input, byte key)
	{
		byte[] array = Convert.FromBase64String(input);
		for (int num = 0; num < array.Length; num++)
		{
			if (num % 2 == 0)
			{
				byte b2 = array[num];
				b2 ^= key;
				array[num] = b2;
			}
			else
			{
				byte b3 = array[num];
				b3 -= key;
				b3 -= (byte)num;
				array[num] = b3;
			}
		}
		return Encoding.UTF8.GetString(array);
	}
}
