using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Dashboard.ProxySettings;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.ProfilesV2;

public class OBDReaderProfileV2 : INotifyPropertyChanged
{
	private string _Name = "";

	private string _BrandForDTC = "";

	private string _Description = "";

	private List<string> _Brands = new List<string>();

	private List<string> _Aliases = new List<string>();

	private string _TesterPresentCommand = "0100";

	private bool _SendTesterPresent = true;

	private string _InitSequence = "ATZ\nATE0\nATH1\nATSP0\nATS0\nATM0\nATAT1";

	private string _CheckConnectionCommand = "0100";

	private bool _UseOBD2 = true;

	private string _DefaultHeader = "";

	private string _ProfilePIDs = "";

	private DTCModeV2 _DTCReadingModeV2;

	private string _DTCReadingSequence = "";

	private DTCModeV2 _DTCClearingModeV2;

	private string _DTCClearingSequence = "";

	private bool _UseCustomInit;

	private int _DefaultProtocolSelected;

	private bool _IsExperimental;

	private bool _ShouldCheckProfilePIDs;

	private bool _ForceOnlyOneProtocol;

	private bool _DaihatsuMode;

	private string _Mode01Prefix = "01";

	private int _ResponseMarkerLength;

	private bool _RequestECUInfo = true;

	private int _PIDsIndexStart = 10000000;

	private string _Tweaks = "";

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

	public string BrandForDTC
	{
		get
		{
			return _BrandForDTC;
		}
		set
		{
			_BrandForDTC = value;
			OnPropertyChanged("BrandForDTC");
		}
	}

	public string Description
	{
		get
		{
			return _Description;
		}
		set
		{
			_Description = value;
			OnPropertyChanged("Description");
		}
	}

	public List<string> Brands
	{
		get
		{
			return _Brands;
		}
		set
		{
			_Brands = value;
			OnPropertyChanged("Brands");
		}
	}

	public List<string> UpdateAliases
	{
		get
		{
			return _Aliases;
		}
		set
		{
			_Aliases = value;
			OnPropertyChanged("Aliases");
		}
	}

	public string TesterPresentCommand
	{
		get
		{
			return _TesterPresentCommand;
		}
		set
		{
			_TesterPresentCommand = value;
			OnPropertyChanged("TesterPresentCommand");
		}
	}

	public bool SendTesterPresent
	{
		get
		{
			return _SendTesterPresent;
		}
		set
		{
			_SendTesterPresent = value;
			OnPropertyChanged("SendTesterPresent");
		}
	}

	public string InitSequence
	{
		get
		{
			return _InitSequence;
		}
		set
		{
			_InitSequence = value;
			OnPropertyChanged("InitSequence");
		}
	}

	public string CheckConnectionCommand
	{
		get
		{
			return _CheckConnectionCommand;
		}
		set
		{
			_CheckConnectionCommand = value;
			OnPropertyChanged("CheckConnectionCommand");
		}
	}

	public bool UseOBD2
	{
		get
		{
			return _UseOBD2;
		}
		set
		{
			_UseOBD2 = value;
			OnPropertyChanged("UseOBD2");
		}
	}

	public string DefaultHeader
	{
		get
		{
			return _DefaultHeader;
		}
		set
		{
			_DefaultHeader = value;
			OnPropertyChanged("DefaultHeader");
		}
	}

	public string ProfilePIDs
	{
		get
		{
			return _ProfilePIDs;
		}
		set
		{
			_ProfilePIDs = value;
			OnPropertyChanged("ProfilePIDs");
		}
	}

	public DTCModeV2 DTCReadingModeV2
	{
		get
		{
			return _DTCReadingModeV2;
		}
		set
		{
			_DTCReadingModeV2 = value;
			OnPropertyChanged("DTCReadingModeV2");
		}
	}

	public string DTCReadingSequence
	{
		get
		{
			return _DTCReadingSequence;
		}
		set
		{
			_DTCReadingSequence = value;
			OnPropertyChanged("DTCReadingSequence");
		}
	}

	public DTCModeV2 DTCClearingModeV2
	{
		get
		{
			return _DTCClearingModeV2;
		}
		set
		{
			_DTCClearingModeV2 = value;
			OnPropertyChanged("DTCClearingModeV2");
		}
	}

	public string DTCClearingSequence
	{
		get
		{
			return _DTCClearingSequence;
		}
		set
		{
			_DTCClearingSequence = value;
			OnPropertyChanged("DTCClearingSequence");
		}
	}

	public bool UseCustomInit
	{
		get
		{
			return _UseCustomInit;
		}
		set
		{
			_UseCustomInit = value;
			OnPropertyChanged("UseCustomInit");
		}
	}

	public int DefaultProtocolSelected
	{
		get
		{
			return _DefaultProtocolSelected;
		}
		set
		{
			_DefaultProtocolSelected = value;
			OnPropertyChanged("DefaultProtocolSelected");
		}
	}

	public bool IsExperimental
	{
		get
		{
			return _IsExperimental;
		}
		set
		{
			_IsExperimental = value;
			OnPropertyChanged("IsExperimental");
		}
	}

	public bool ShouldCheckProfilePIDs
	{
		get
		{
			return _ShouldCheckProfilePIDs;
		}
		set
		{
			_ShouldCheckProfilePIDs = value;
			OnPropertyChanged("ShouldCheckProfilePIDs");
		}
	}

	public bool ForceOnlyOneProtocol
	{
		get
		{
			return _ForceOnlyOneProtocol;
		}
		set
		{
			_ForceOnlyOneProtocol = value;
			OnPropertyChanged("ForceOnlyOneProtocol");
		}
	}

	public bool DaihatsuMode
	{
		get
		{
			return _DaihatsuMode;
		}
		set
		{
			_DaihatsuMode = value;
			OnPropertyChanged("DaihatsuMode");
		}
	}

	public string Mode01Prefix
	{
		get
		{
			return _Mode01Prefix;
		}
		set
		{
			_Mode01Prefix = value;
			OnPropertyChanged("Mode01Prefix");
		}
	}

	public int ResponseMarkerLength
	{
		get
		{
			return _ResponseMarkerLength;
		}
		set
		{
			_ResponseMarkerLength = value;
			OnPropertyChanged("ResponseMarkerLength");
		}
	}

	public bool RequestECUInfo
	{
		get
		{
			return _RequestECUInfo;
		}
		set
		{
			_RequestECUInfo = value;
			OnPropertyChanged("RequestECUInfo");
		}
	}

	public int PIDsIndexStart
	{
		get
		{
			return _PIDsIndexStart;
		}
		set
		{
			_PIDsIndexStart = value;
			OnPropertyChanged("PIDsIndexStart");
		}
	}

	public string Tweaks
	{
		get
		{
			return _Tweaks;
		}
		set
		{
			_Tweaks = value;
			OnPropertyChanged("Tweaks");
		}
	}

	public bool ProfileHasPids { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public OBDReaderProfileV2()
	{
		UpdateAliases = new List<string>();
	}

	public void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void Apply(string brand, bool forceReplaceDashboard)
	{
		SharedSettings.Current.SelectedProfileV2Name = Name;
		SharedSettings.Current.SelectedBrand = brand;
		SharedSettings.Current.TesterPresentCommand = TesterPresentCommand;
		SharedSettings.Current.AlwaysPingECU = SendTesterPresent;
		SharedSettings.Current.CustomInitString = InitSequence;
		SharedSettings.Current.DetectECUConnectionPID = CheckConnectionCommand;
		SharedSettings.Current.UseOBD2 = UseOBD2;
		SharedSettings.Current.DefaultFunctionalHeader = DefaultHeader;
		SharedSettings.Current.DTCReadingModeV2 = DTCReadingModeV2;
		SharedSettings.Current.DTCReadingSequence = DTCReadingSequence;
		SharedSettings.Current.DTCClearingModeV2 = DTCClearingModeV2;
		SharedSettings.Current.DTCClearingSequence = DTCClearingSequence;
		SharedSettings.Current.UseDefaultInit = !UseCustomInit;
		SharedSettings.Current.ProtocolNumber = DefaultProtocolSelected;
		SharedSettings.Current.ForceOnlyOneProtocol = ForceOnlyOneProtocol;
		SharedSettings.Current.ShouldCheckProfilePIDs = ShouldCheckProfilePIDs;
		SharedSettings.Current.DaihatsuKLine = DaihatsuMode;
		SharedSettings.Current.Mode01Prefix = Mode01Prefix;
		SharedSettings.Current.ResponseMarkerLength = ResponseMarkerLength;
		SharedSettings.Current.RequestECUInfo = RequestECUInfo;
		SharedSettings.Current.PerformSensorsScanByTesting = false;
		SharedSettings.Current.BrandForDTC = BrandForDTC;
		SharedSettings.Current.ProfileHasPids = ProfileHasPids;
		ImportProfilePids(this);
		SetEnabled();
		App.OBDReader?.CurrentCarData?.CreateEmptyPIDS();
		SharedSettings.Current.ProfileUpdateAlias = UpdateAliases[0];
		CustomPIDViewModel.CurrentProfile.Save();
		if (!string.IsNullOrEmpty(Tweaks))
		{
			try
			{
				ApplyTweaks(onlyDashboard: false, forceReplaceDashboard);
			}
			catch (Exception)
			{
			}
		}
		OBDRequestQueueOptimizer.ClearOptimizationDictionary();
	}

	public void ApplyTweaks(bool onlyDashboard, bool forceReplaceDashboard)
	{
		string[] array = Tweaks.Split(new char[2] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array2 = array;
		foreach (string text in array2)
		{
			try
			{
				string[] array3 = text.Split(new char[1] { '=' }, 2, StringSplitOptions.RemoveEmptyEntries);
				if (array3.Length == 2)
				{
					dictionary[array3[0]] = array3[1];
				}
			}
			catch (Exception)
			{
			}
		}
		Type typeFromHandle = typeof(SharedSettings);
		List<string> list = new List<string>(new string[66]
		{
			"CustomPidLastId", "SpeedTestDB", "AndroidStartBackgroundService", "OpenDashboardOnLaunch", "ConnectOnLaunch", "IOTimeout", "SendDelay", "WiFiServer", "WiFiPort", "ShowBadELMWarning",
			"FuelConsumptionUnit", "UseLitersForVolume", "FirstTimeLaunch", "FirstConnectionAttempted", "UseL100ForFuel", "UseHoursePower", "UseNmForTorque", "AccelerationUseG", "Use_km", "Pressure_use_kpa",
			"Flow_use_grams_sec", "Use_celcium", "UseUSGallon", "FuelPriceForLitre", "Currency", "AlwaysRecordFuelConsumption", "ShowAirFuelBasedOnStoichiometric", "ChartsView", "PIDSortingMode", "ShowPing",
			"RecordData", "LiveDataShowTime", "ChartShowAverageValue", "SetChartMinMaxOnlyVisibleArea", "ChartsVisible", "LiveDataPIDId0", "LiveDataPIDId1", "LiveDataPIDId2", "LiveDataPIDId3", "SelectedProfileV2Name",
			"SelectedBrand", "ProfileUpdateAlias", "DTCReadingModeV2", "DTCReadingSequence", "DTCClearingModeV2", "DTCClearingSequence", "ForceOnlyOneProtocol", "ShouldCheckProfilePIDs", "DaihatsuKLine", "Mode01Prefix",
			"ResponseMarkerLength", "ZeroConsumptionWhenZero", "ZeroConsumptionPIDId", "UseCustomPIDForZeroConsumption", "FuelFlowCalculationSchemeIdx", "BoostCalculationMethodIdx", "IgnoreSupportedFlagForPIDs0166_0183", "CANOptimizeRequests", "ATSTIdx", "CheckOnlyPositiveResponseMarker",
			"SensorsSearchOrderDefault", "ForceUseManualFlowControlWhileReadingData", "ForceUseManualFlowControlForCodingOperations", "FuelTypeIdx", "FuelType", "UseHoursePower"
		});
		List<string> list2 = new List<string>(new string[52]
		{
			"Current", "ProfilePIDsCollection", "EncryptedProfilePIDsCollection", "CustomPIDsCollection", "SpeedTestDB", "BrandAndProfile", "MigratedToSettingsV2", "LicenseFinishDate", "ShowWhenTrialExpires", "TrialExtentions",
			"AdsProductPurchased", "FreePeriodFinishTime", "AskedForUpdateToVersion", "GDPR_Asked", "GDPR_ShowPersonalyzed", "LastException", "FlushLog", "IsTrialExpired", "ReviewReceived", "AskForReviewGoodConnections",
			"FreePeriodGoodConnections", "ZeroConsumptionPIDCollection", "InjectorPIDCollection", "CurbWeight", "PassengersWeight", "AdditionalWeight", "DragCoefficient", "DragArea", "TireResistance", "AmbientTemperature",
			"BarometricPressure", "DriverWeight", "FuelInTankVolume", "LanguageChanged", "FirstTimeLaunch", "InfoShowed_Dashboard", "InfoShowed_SpeedTest", "InfoShowed_Mode06", "InfoShowed_AllSensors", "InfoShowed_EcoTests",
			"InfoShowed_FreezeFrame", "NissanWarningShowed", "Mode06AttentionShow", "LiveData_InfoShowed", "InfoShowed_DTCPage", "Dashboard", "DTCReadingModeV2", "DTCClearingModeV2", "DTCReadingSequence", "DTCClearingSequence",
			"DisabledProfilePIDsCollection", "CANOptimizeMode22DataLengthDictionary"
		});
		if (onlyDashboard)
		{
			list.Clear();
		}
		if (forceReplaceDashboard || string.IsNullOrEmpty(SharedSettings.Current.DashboardV2))
		{
			list2.Remove("Dashboard");
			list.Add("Dashboard");
			list2.Remove("DashboardV2");
			list.Add("DashboardV2");
		}
		foreach (string key in dictionary.Keys)
		{
			try
			{
				if (!list.Contains(key) || list2.Contains(key))
				{
					continue;
				}
				string value = dictionary[key];
				PropertyInfo property = typeFromHandle.GetProperty(key);
				Type propertyType = property.PropertyType;
				if (propertyType == typeof(int))
				{
					int num2 = int.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
					property.SetValue(SharedSettings.Current, num2);
				}
				else if (propertyType == typeof(string))
				{
					property.SetValue(SharedSettings.Current, value);
					if (key == "Dashboard")
					{
						if (forceReplaceDashboard)
						{
							SharedSettings.Current.DashboardV2 = "";
						}
						ProxyDashboardItemConverter.Convert();
					}
				}
				else if (propertyType == typeof(Enum))
				{
					int value2 = int.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
					object value3 = Enum.ToObject(property.PropertyType, value2);
					property.SetValue(SharedSettings.Current, value3);
				}
				else if (propertyType == typeof(bool))
				{
					if (int.TryParse(value, CultureInfo.InvariantCulture.NumberFormat, out var result))
					{
						switch (result)
						{
						case 0:
							property.SetValue(SharedSettings.Current, false);
							break;
						case 1:
							property.SetValue(SharedSettings.Current, true);
							break;
						}
					}
					else if ("true".Equals(value, StringComparison.InvariantCultureIgnoreCase))
					{
						property.SetValue(SharedSettings.Current, true);
					}
					else if ("false".Equals(value, StringComparison.InvariantCultureIgnoreCase))
					{
						property.SetValue(SharedSettings.Current, false);
					}
				}
				else if (propertyType == typeof(long))
				{
					long num3 = long.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
					property.SetValue(SharedSettings.Current, num3);
				}
				else if (propertyType == typeof(double))
				{
					double num4 = double.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
					property.SetValue(SharedSettings.Current, num4);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	public static void ImportProfilePids(OBDReaderProfileV2 profile)
	{
		if (!CustomPIDViewModel.CurrentProfile.Loaded || !CustomPIDViewModel.DisabledProfile.Loaded)
		{
			CustomPIDViewModel.LoadAllSafe();
		}
		CustomPID[] array = CustomPIDViewModel.CurrentProfile.PidCollection.ToArray();
		CustomPID[] array2 = CustomPIDViewModel.DisabledProfile.PidCollection.ToArray();
		CustomPIDViewModel.CurrentProfile.PidCollection.Clear();
		CustomPIDViewModel.DisabledProfile.PidCollection.Clear();
		CustomPID[] array3;
		try
		{
			CustomPIDViewModel.CurrentProfile.AddFromString(profile.ProfilePIDs);
		}
		catch (Exception)
		{
			array3 = array;
			foreach (CustomPID item in array3)
			{
				CustomPIDViewModel.CurrentProfile.PidCollection.Add(item);
			}
			array3 = array2;
			foreach (CustomPID item2 in array3)
			{
				CustomPIDViewModel.DisabledProfile.PidCollection.Add(item2);
			}
			return;
		}
		CustomPID[] array4 = CustomPIDViewModel.CurrentProfile.PidCollection.ToArray();
		CustomPIDViewModel.CurrentProfile.PidCollection.Clear();
		array3 = array4;
		foreach (CustomPID new_pid in array3)
		{
			CustomPID customPID = array2.FirstOrDefault((CustomPID customPID2) => customPID2.Id == new_pid.Id || customPID2.Equals(new_pid));
			if (customPID != null)
			{
				new_pid.Id = customPID.Id;
				CustomPIDViewModel.DisabledProfile.PidCollection.Add(new_pid);
				continue;
			}
			customPID = array.FirstOrDefault((CustomPID customPID2) => customPID2.Equals(new_pid));
			if (customPID != null)
			{
				new_pid.Id = customPID.Id;
			}
			CustomPIDViewModel.CurrentProfile.PidCollection.Add(new_pid);
		}
		CustomPIDViewModel.CurrentProfile.Save();
		CustomPIDViewModel.DisabledProfile.Save();
		foreach (CustomPID item3 in CustomPIDViewModel.CurrentProfile.PidCollection)
		{
			if (item3.Type == CustomPIDType.Formula && (item3.Formula.Contains('{', StringComparison.Ordinal) || item3.Formula.Contains("PID(", StringComparison.OrdinalIgnoreCase)))
			{
				item3.ReloadFormula();
			}
		}
	}

	private static void SetEnabled()
	{
		foreach (CustomPID item in CustomPIDViewModel.CurrentProfile.PidCollection)
		{
			item.IsAvailable = true;
		}
	}
}
