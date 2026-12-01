using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.SpeedTest;

public class SpeedTestViewModel : INotifyPropertyChanged
{
	private static SpeedTestViewModel _Instance;

	private ObservableCollection<ISpeedTest> _TestCollection = new ObservableCollection<ISpeedTest>();

	private string _Speed = "";

	private string _Units = "";

	public static SpeedTestViewModel Instance
	{
		get
		{
			if (_Instance == null)
			{
				_Instance = new SpeedTestViewModel();
			}
			return _Instance;
		}
	}

	public IPIDFloatValue SpeedPID { get; private set; }

	public ObservableCollection<ISpeedTest> TestCollection => _TestCollection;

	public string Speed
	{
		get
		{
			return _Speed;
		}
		set
		{
			_Speed = value;
			NotifyPropertyChanged("Speed");
			NotifyPropertyChanged("SpeedWithUnits");
		}
	}

	public string Units
	{
		get
		{
			return _Units;
		}
		set
		{
			_Units = value;
			NotifyPropertyChanged("Units");
			NotifyPropertyChanged("SpeedWithUnits");
		}
	}

	public string SpeedWithUnits => Speed + " " + Units;

	public bool IsStarted { get; private set; }

	public bool WasLoaded { get; private set; }

	public event PropertyChangedEventHandler PropertyChanged;

	private SpeedTestViewModel()
	{
		Initialize();
	}

	public void Initialize()
	{
		SpeedPID = GetSpeedPID();
		if (TestCollection == null || TestCollection.Count <= 0)
		{
			return;
		}
		foreach (ISpeedTest item in TestCollection)
		{
			item.RefreshSpeedPID();
		}
	}

	public static IPIDFloatValue GetSpeedPID()
	{
		IPIDFloatValue SpeedPID = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
		if (SpeedPID == null)
		{
			SpeedPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 13) as IPIDFloatValue;
			if (!SpeedPID.IsAvailable)
			{
				_ = SpeedPID.Name;
				CustomPID customPID = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID2) => customPID2.Name == SpeedPID.Name);
				if (customPID != null)
				{
					SpeedPID = customPID;
				}
			}
		}
		return SpeedPID;
	}

	public void Start()
	{
		Initialize();
		foreach (ISpeedTest item in TestCollection)
		{
			item.Start();
		}
		Speed = "0";
		if (SpeedPID != null && SpeedPID != null)
		{
			SpeedPID.ValueChanged -= SpeedTestViewModel_ValueChanged;
			SpeedPID.ValueChanged += SpeedTestViewModel_ValueChanged;
			Units = UnitsHelper.GetCaption(SpeedPID.Units);
			IsStarted = true;
		}
	}

	public void Stop()
	{
		SpeedPID.ValueChanged -= SpeedTestViewModel_ValueChanged;
		foreach (ISpeedTest item in TestCollection)
		{
			item.Cancel();
		}
		IsStarted = false;
	}

	private void SpeedTestViewModel_ValueChanged(object sender, PID e)
	{
		IPIDFloatValue iPIDFloatValue = e as IPIDFloatValue;
		Speed = UnitsHelper.GetValue(iPIDFloatValue.Value, iPIDFloatValue.Units).ToString("0.##", CultureInfo.InvariantCulture);
	}

	protected virtual void NotifyPropertyChanged(string PropertyName)
	{
		PropertyChangedEventHandler propertyChanged = PropertyChanged;
		if (propertyChanged != null)
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				propertyChanged(this, new PropertyChangedEventArgs(PropertyName));
			});
		}
	}

	public void LoadFromFile()
	{
		TestCollection.Clear();
		bool flag = false;
		try
		{
			string speedTestDB = SharedSettings.Current.SpeedTestDB;
			if (speedTestDB == null)
			{
				TestCollection.Clear();
				if (SharedSettings.Current.Use_km)
				{
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 20.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 30.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 40.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 60.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 80.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 80.0, 120.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 100.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 120.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 200.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 200.0));
				}
				else
				{
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 20.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 40.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 60.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 80.0));
					TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 100.0));
				}
			}
			else
			{
				ProxySpeedTest[] array = (from proxySpeedTest in Json.DeserializeObject<List<ProxySpeedTest>>(speedTestDB)
					orderby proxySpeedTest.TestType, proxySpeedTest.StartSpeed, proxySpeedTest.EndSpeed
					select proxySpeedTest).ToArray();
				for (int num = 0; num < array.Length; num++)
				{
					ISpeedTest speedTest = ProxySpeedTest.GetSpeedTest(array[num]);
					TestCollection.Add(speedTest);
					speedTest.Start();
				}
			}
			WasLoaded = true;
			flag = true;
		}
		catch (Exception)
		{
			flag = false;
		}
		if (!flag)
		{
			TestCollection.Clear();
			TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 60.0));
			TestCollection.Add(new SpeedTestV1(App.OBDReader, 0.0, 100.0));
			WasLoaded = true;
		}
	}

	public void SaveToFile()
	{
		string speedTestDB = Json.SerializeObject(TestCollection.Select((ISpeedTest speedTest) => ProxySpeedTest.GetProxyTest(speedTest)).ToList());
		SharedSettings.Current.SpeedTestDB = speedTestDB;
		CarPlayManager.Instance?.OnAccelerationConfigurationChanged();
	}
}
