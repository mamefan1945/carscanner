using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Bluetooth2;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.DriveCyclesV2.Models;
using CarScannerMaui.Localization;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.Communication;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Newtonsoft.Json;

namespace CarScannerMaui.Settings;

public class SharedSettings : INotifyPropertyChanged
{
	private enum ChartViewTypes
	{
		Ask,
		Combined,
		Separate
	}

	public enum PIDSortingModes
	{
		Id,
		NameAsc,
		NameDesc
	}

	internal static string[] SkipListBase = new string[78]
	{
		"Current", "ProfilePIDsCollection", "EncryptedProfilePIDsCollection", "CustomPIDsCollection", "SpeedTestDB", "BrandAndProfile", "MigratedToSettingsV2", "LicenseFinishDate", "ShowWhenTrialExpires", "TrialExtentions",
		"AdsProductPurchased", "FreePeriodFinishTime", "AskedForUpdateToVersion", "GDPR_Asked", "GDPR_ShowPersonalyzed", "LastException", "FlushLog", "IsTrialExpired", "ReviewReceived", "AskForReviewGoodConnections",
		"FreePeriodGoodConnections", "ZeroConsumptionPIDCollection", "InjectorPIDCollection", "CurbWeight", "PassengersWeight", "AdditionalWeight", "DragCoefficient", "DragArea", "TireResistance", "AmbientTemperature",
		"BarometricPressure", "DriverWeight", "FuelInTankVolume", "LanguageChanged", "FirstTimeLaunch", "InfoShowed_Dashboard", "InfoShowed_SpeedTest", "InfoShowed_Mode06", "InfoShowed_AllSensors", "InfoShowed_EcoTests",
		"InfoShowed_FreezeFrame", "NissanWarningShowed", "Mode06AttentionShow", "LiveData_InfoShowed", "InfoShowed_DTCPage", "Dashboard", "DTCReadingModeV2", "DTCClearingModeV2", "DTCReadingSequence", "DTCClearingSequence",
		"DisabledProfilePIDsCollection", "CANOptimizeMode22DataLengthDictionary", "MinVersion", "AvailableVersion", "CodingsCounter", "DTCFoundECUs", "PIDOverridesData", "PurchaseOrderId", "PurchaseProductId", "PurchaseToken",
		"SendTesterPresentWhileLongUploadTimeVag5f", "DatasetAllowed", "CustomCodings", "PurchaseDebug", "VagSendRebootAfterClear", "LastTimePatchUpdateChecked", "LastTimeNewVersionChecked", "LastTimeNewVersionChecked", "RokodilURL", "DisplayRokodil",
		"DisplayRokodilV2", "PurchaseResponseCached", "WhitelistDeviceActivated", "WhitelistDeviceSN", "BannedVersions", "DashboardV2", "RequestReviewAfterConnection", "DroidUseStoreReview"
	};

	internal static string[] OnlinePatchAllowedList = new string[12]
	{
		"DisplayRokodil", "DisplayRokodilV2", "RokodilURL", "VagSendRebootAfterClear", "PurchaseDebug", "DatasetAllowed", "SendTesterPresentWhileLongUploadTimeVag5f", "BannedVersions", "RequestReviewAfterConnection", "ShowHintsInProfileSelector",
		"AndroidRequestWakeLock", "DroidUseStoreReview"
	};

	private static SharedSettings _Current = null;

	private bool? _MigratedToSettingsV2;

	[JsonIgnore]
	public y AppSettings = new y();

	private DateTime? _LicenseFinishDate;

	[JsonIgnore]
	public const int FPGC_LIMIT = 15;

	[JsonIgnore]
	public const int CODING_LIMIT = 3;

	private bool? _ShowWhenTrialExpires;

	private int? _TrialExtentions;

	private bool? _AdsProductPurchased;

	private long? _FreePeriodFinishTime;

	private bool? _SendStatistics;

	private string _AskedForUpdateToVersion;

	private string _LatestVersion;

	private string _MinVersion;

	private string _AvailableVersion;

	private bool? _GDPR_Asked;

	private bool? _GDPR_ShowPersonalyzed;

	private string _LastException;

	private bool? _UseGPS;

	private bool? _UseGPSForFuelConsumption;

	private bool? _ShowExperimental;

	private string _PurchaseToken;

	private string _PurchaseProductId;

	private string _PurchaseOrderId;

	private bool? _PurchaseDebug;

	private bool? _ReviewReceived;

	private int? _AskForReviewGoodConnections;

	private int? _CustomPidLastId;

	private string _SpeedTestDB;

	private int? _NoDataLimit;

	private int? _DelayBeforeReconnect;

	private bool? _DisableOptimizationIfItFails;

	private string _SelectedProfileV2Name;

	private string _SelectedBrand;

	private string _BrandForDTC;

	private string _ProfileUpdateAlias;

	private bool? _CheckIsELMWhenConnecting;

	private bool? _BindSocketToWiFiNetwork;

	private bool? _BindSocketToFirstWiFiNetwork;

	private bool? _TurnOffBluetoothIfWasTurnedOn;

	private AndroidWiFiConnectionModes? _AndroidWiFiMode;

	private bool? _CheckBluetoothTurnedOn;

	private bool? _RequestECUInfo;

	private bool? _DroidTryTurnOnBluetooth;

	private bool? _DroidAskForBluetoothPermissions;

	private bool? _AndroidStartBackgroundService;

	private bool? _DroidDisplayConnectionStatusInStatusBar;

	private bool? _SendDefaultFunctionalHeader;

	private int? _AndroidBluetoothConnectionMethod;

	private bool? _NoDelayELM327Init;

	private bool? _ToyotaJDMMode21;

	private bool? _DaihatsuKLine;

	private string _BTDeviceID;

	private string _BTDeviceName;

	private int? _OptimizedRequestStuckCounter;

	private bool? _CANOptimizationWarningShowed;

	private int? _CANOptimizeMode22MaxInRequest;

	private int? _CANOptimizeMaxInRequest;

	private bool? _CANOptimizeRequests;

	private bool? _CANOptimizeMode22;

	private bool? _CANOptimizeMode22SelfLearningMode;

	private bool? _ShouldCheckProfilePIDs;

	private bool? _PerformSensorsScanByTesting;

	private string _BTLEDeviceID;

	private string _BTLEDeviceName;

	private string _BTLEServiceID;

	private string _BTLEOutputID;

	private string _BTLEInputID;

	private ConnectionTypes? _ConnectionType;

	private bool? _FirstConnectionAttempted;

	private bool? _DecodeMUT2Compatible;

	private int? _CodingsCounter;

	private int? _FreePeriodGoodConnections;

	private bool? _OpenDashboardOnLaunch;

	private bool? _ConnectOnLaunch;

	private string _SelectedProfileName;

	private bool? _UseDefaultInit;

	private int? _IOTimeout;

	private bool? _UseOBD2;

	private string _DefaultFunctionalHeader;

	private int? _SendDelay;

	private string _TesterPresentCommand;

	private bool? _AlwaysPingECU;

	private int? _ProtocolNumber;

	private string _CustomInitString;

	private string _DetectECUConnectionPID;

	private int? _ATSTIdx;

	private int? _AdaptiveTimings;

	private DTCReadingMode? _DTCMode;

	private string _WiFiServer;

	private string _WiFiPort;

	private bool? _ShowBadELMWarning;

	private FuelConsumptionUnits? _FuelConsumptionUnit;

	private bool? _UseLitersForVolume;

	private bool? _UseL100ForFuel;

	private bool? _UseHoursePower;

	private bool? _UseNmForTorque;

	private bool? _AccelerationUseG;

	private bool? _Use_km;

	private bool? _Pressure_use_kpa;

	private bool? _Flow_use_grams_sec;

	private bool? _Use_celcium;

	private bool? _UseUSGallon;

	private bool? _ShowCodingAndService;

	private int? _AccelerationItems;

	private bool? _SpeedPID2Bytes;

	private bool? _KWPConcatResponseLines;

	private double? _CustomFuelAF;

	private double? _CustomFuelDensity;

	private bool? _FilterRPM300;

	private double? _SpeedCorrectionFactor;

	private bool? _IgnoreSupportedFlagForPIDs0166_0183;

	private BoostCalculationMethods? _BoostCalculationMethod;

	private bool? _HideDTCWithUncomplitedTests;

	private string _SkipHeadersDTC;

	private DateTime? _CalibrationStartTime;

	private double? _CalibrationStartOdometer;

	private bool? _ZeroConsumptionWhenZero;

	private int? _ZeroConsumptionPIDId;

	private List<PID> _ZeroConsumptionPIDCollection;

	private bool? _UseCustomPIDForZeroConsumption;

	private decimal? _EnergyPricePerkWh;

	private decimal? _FuelPriceForLitre;

	private string _Currency;

	private bool? _FilterWrongAFValues;

	private bool? _AlwaysRecordFuelConsumption;

	private int? _MergeDriveCyclesTime;

	private double? _CurbWeight;

	private double? _PassengersWeight;

	private double? _AdditionalWeight;

	private double? _DragCoefficient;

	private double? _DragArea;

	private double? _TireResistance;

	private double? _AmbientTemperature;

	private double? _BarometricPressure;

	private double? _FuelInTankVolume;

	private double? _DriverWeight;

	private bool? _ShowAirFuelBasedOnStoichiometric;

	private double? _InjectorFlow;

	private double? _FuelFlowCorrectionFactor;

	private int? _InjectorPid;

	private bool? _FuelFlowUseFixedAFR;

	private FuelFlowCalculationSchemes? _FuelFlowCalculationScheme;

	private bool? _UseRPMFix;

	private double? _FuelTankCapacity;

	private int? _VE1000;

	private int? _VE2000;

	private int? _VE3000;

	private int? _VE4000;

	private int? _VE5000;

	private int? _VE6000;

	private int? _VE7000;

	private int? _VE8000;

	private int? _EngineCylinders;

	private FuelTypes? _FuelType;

	private double? _EngineDisplacement;

	private bool? _DetectZeroFuelConsumption;

	private bool? _AndroidChartRenderingSafeMode;

	private AppTheme? _InterfaceTheme;

	private bool? _DarkMode;

	private bool? _AutomaticallySwitchTheme;

	private bool? _AndroidRecolorNavBar;

	private bool? _AndroidUseFullscreen;

	private int? _ChartsView;

	private bool? _MultiChartPauseHidden;

	private string _MultiPidsSelected;

	private PIDSortingModes? _PIDSortingMode;

	private bool? _ShowPing;

	private bool? _RecordData;

	private bool _LanguageChanged;

	private int originalLanguage = -1;

	private int? _Language;

	private int? _LiveDataShowTime;

	private bool? _ChartShowAverageValue;

	private bool? _SetChartMinMaxOnlyVisibleArea;

	private bool? _ShowMinMaxValues;

	private int? _ChartsVisible;

	private int? _LiveDataPIDId0;

	private int? _LiveDataPIDId1;

	private int? _LiveDataPIDId2;

	private int? _LiveDataPIDId3;

	private int? _LiveDataPIDId0_DoubleFormat;

	private int? _LiveDataPIDId1_DoubleFormat;

	private int? _LiveDataPIDId2_DoubleFormat;

	private int? _LiveDataPIDId3_DoubleFormat;

	private bool? _NoWiFiWarning;

	private bool? _TryConnectToLastWiFiNetwork;

	private bool? _RPMFixWarningShowed;

	private bool? _FirstTimeLaunch;

	private bool? _InfoShowed_Dashboard;

	private bool? _InfoShowed_SpeedTest;

	private bool? _InfoShowed_Mode06;

	private bool? _InfoShowed_AllSensors;

	private bool? _InfoShowed_EcoTests;

	private bool? _InfoShowed_FreezeFrame;

	private bool? _NissanWarningShowed;

	private bool? _Mode06AttentionShow;

	private bool? _LiveData_InfoShowed;

	private bool? _InfoShowed_DTCPage;

	private bool? _DashboardRearrangeOnRotation;

	private bool? _DashboardHUDMode;

	private DashboardThemes? _DashboardTheme;

	private int? _DashboardLastPage;

	private string _LastCarAvailableSensors;

	private long? _CurrentCarId;

	private DTCModeV2? _DTCReadingModeV2;

	private DTCModeV2? _DTCClearingModeV2;

	private string _CurrentCarName;

	private string _DTCReadingSequence;

	private string _DTCClearingSequence;

	private bool? _ForceOnlyOneProtocol;

	private string _Mode01Prefix;

	private int? _ResponseMarkerLength;

	private string _LastWiFiName;

	private int? _LastSuccessfulProtocol;

	private bool? _AndroidRequestedStoragePermission;

	private bool? _AndroidRequestedLocationPermission;

	private string _CodingLastPlatformSelected;

	private bool? _SendATZATE;

	private bool? _HideArchiveDTC;

	private bool _IgnoreCodingErrors = true;

	private bool? _VWTP20OpenSessionForDTCOperations;

	private string _PIDOverridesData;

	private bool? _ExpectedResponseCountOptimization;

	private bool? _ExpectedResponseCountOptimizationAlways1ForKWPMode01;

	private PIDEditorListModel.ViewByType? _PidListLastViewByType;

	private ReadPartialErrorActions? _ReadPartialErrorAction;

	private string _RecentColors;

	private bool? _DashboardCircularGaugeAnimation;

	private bool? _ForceUseManualFlowControlForCodingOperations;

	private int? _DatasetUploadMaxBlockSize;

	private int? _SendTesterPresentWhileLongUploadTimeMs;

	private string _CustomCodings;

	private bool? _AndroidRecolorStatusBarInDarkTheme;

	private bool? _TraceLogs;

	internal bool DeveloperMode;

	private bool? _DatasetAllowed;

	private bool? _SensorsSearchOrderDefault;

	private bool? _ForceUseManualFlowControlWhileReadingData;

	private bool? _DashboardAnimation;

	private bool? _DashboardHideTopControls;

	private bool? _DashboardAlignItemsToGrid;

	private bool? _DashboardResizeHintDisplayed;

	private bool? _FuelHybridCar;

	private bool? _VagSendRebootAfterClear;

	private bool? _SearchForBTLEIfConnectionFailed;

	private bool? _SendTesterPresentWhileLongUploadTimeVag5f;

	private bool? _RecordLocationData;

	private bool? _CANRequestSegmentationSTNLevel;

	private bool? _CANResponseSegmentationSTNLevel;

	private bool? _ReplaceATTAWithATCER;

	private ChartItemTypes? _ChartDisplayStyle;

	private bool? _ATCommandStateOptimization;

	private bool? _ATCRAOptimization;

	private bool? _BluetoothLocationWarningShowed;

	private long? _LastTimePatchUpdateChecked;

	private long? _LastTimeNewVersionChecked;

	private long? _LastTimeDBUpdateChecked;

	private bool? _ForceProfileUpdateScheduled;

	private long? _LastTimeLicenceChecked;

	public TimeSpan LicenseCheckPeriod = TimeSpan.FromMinutes(10L);

	private bool? _DisplayRokodilV2;

	private string _RokodilURL;

	private string _PurchaseResponseCached;

	private bool? _UseServiceResponseForPositiveResponseMarker;

	private bool? _BTLEShowDevicesWithoutName;

	private bool? _AutomaticReoptimization;

	private bool? _LiveDataListPageUpdateOnlyVisible;

	private string _VWTP_ChannelSetupATST;

	private int? _VWTP_ActiveConnectionTestTimeout;

	private int? _VWTP_SendConnectionConfirmationPeriod;

	private int? _DataRecordLineSplitterTime;

	private FlowControlOverrides? _FlowControlOverrideMode;

	private bool? _Hstld4Apl;

	private int? _ELM327ConnectionAttempts;

	private bool? _EV_Power_InvertValue;

	private bool? _SpeedCalibrationTaskPending;

	private int? _FontSizePatch;

	private int? _AccelerationTestSpeedSourcePid;

	private bool? _CheckOnlyPositiveResponseMarker;

	private bool? _PIDSelectorWithValuePreview;

	private int? _StopConnectionAttemptsAfterFailsMinutes;

	private bool? _AllowProfilesBackgroundUpdate;

	private bool? _DashboardUseFullscreen;

	private bool? _AddNissanConsult3Pids;

	private bool? _WhitelistDeviceActivated;

	private string _WhitelistDeviceSN;

	private bool? _IgnoreProfilePidsTestScheduled;

	private int? _CarPlayUpdateInterval;

	private int? _CarPlayDashboardSelectedIndex;

	private int? _CarPlayDashboardMaxItemsOnPage;

	private int? _CarPlayDashboardMaxItemsPerRow;

	private string _BannedVersions;

	private bool? _NissanConsult3OpenCloseSession;

	private bool? _ProfileHasPids;

	private bool? _DroidGPCheckCurrencyR;

	private bool? _ShowConnectionStatusOverlay;

	private double? _DataRecordChartItemHeight;

	private int? _AdapterConnections;

	private int? _AdapterConnectionAttempts;

	private TripsPagePeriods? _TripsPageLastPeriod;

	private bool? _LongResponsesSafeMode;

	private bool? _RequestReviewAfterConnection;

	private TripsPageChartModes? _TripsPageChartMode;

	private bool? _AndroidRequestWakeLock;

	private bool? _ShowHintsInProfileSelector;

	private int? _BluetoothConnectionTimeout;

	private bool? _UIAnimations;

	private DTCSearchEngines? _DTCSeachEngine;

	private bool? _CurrentTimeShowSeconds;

	private bool? _BadDeviceCAN29bitSafeMode;

	private bool? _RoundValuesWhenExportingCSV;

	private bool? _FontAutoScalingDashboard;

	private bool? _ScrollDelaysContentTouches;

	private DroidGpsServiceTypes? _DroidGpsService;

	private double? _GpsMinHorizontalAccuracy;

	private double? _GpsMinVerticalAccuracy;

	private double? _GpsMinSpeedAccuracy;

	private bool? _DroidUseStoreReview;

	private bool? _AbrpEnabled;

	private string _AbrpVehicleToken;

	private bool? _AbrpSendLocation;

	private OBDonUDSModes? _OBDonUDS;

	private bool? _CANLongRequestATR0;

	private string _USBVid;

	private string _USBPid;

	private int? _USBSpeed;

	private bool? _DroidAutoAdjustableContentPageEnabled;

	private bool? _DroidWriteUISizeToLog;

	private bool? _DroidGWMRemoveSideBar;

	public static int LogoTaps { get; set; } = 0;

	public static SharedSettings Current
	{
		get
		{
			if (_Current == null)
			{
				_Current = new SharedSettings();
			}
			return _Current;
		}
	}

	[JsonIgnore]
	public bool MigratedToSettingsV2
	{
		get
		{
			if (!_MigratedToSettingsV2.HasValue)
			{
				_MigratedToSettingsV2 = AppSettings.ad("MigratedToSettingsV2", def: false);
			}
			return _MigratedToSettingsV2.Value;
		}
		set
		{
			AppSettings.z("MigratedToSettingsV2", value);
			_MigratedToSettingsV2 = value;
			NotifyPropertyChanged("MigratedToSettingsV2");
		}
	}

	[JsonIgnore]
	public DateTime LicenseFinishDate
	{
		get
		{
			if (!_LicenseFinishDate.HasValue)
			{
				_LicenseFinishDate = new DateTime(AppSettings.ad("LicenseFinishDate", DateTime.MinValue.Ticks));
			}
			return _LicenseFinishDate.Value;
		}
		set
		{
			if (!(value == LicenseFinishDate))
			{
				AppSettings.ac("LicenseFinishDate", value.Ticks);
				_LicenseFinishDate = value;
				NotifyPropertyChanged("LicenseFinishDate");
			}
		}
	}

	[JsonIgnore]
	public bool ShowWhenTrialExpires
	{
		get
		{
			if (!_ShowWhenTrialExpires.HasValue)
			{
				_ShowWhenTrialExpires = AppSettings.ad("ShowWhenTrialExpires", def: true);
			}
			return _ShowWhenTrialExpires.Value;
		}
		set
		{
			AppSettings.z("ShowWhenTrialExpires", value);
			_ShowWhenTrialExpires = value;
			NotifyPropertyChanged("ShowWhenTrialExpires");
		}
	}

	[JsonIgnore]
	public int TrialExtentions
	{
		get
		{
			if (!_TrialExtentions.HasValue)
			{
				_TrialExtentions = AppSettings.ad("TrialExtentions", 0);
			}
			return _TrialExtentions.Value;
		}
		set
		{
			AppSettings.y("TrialExtentions", value);
			_TrialExtentions = value;
			NotifyPropertyChanged("TrialExtentions");
		}
	}

	[JsonIgnore]
	public bool ManageSubscriptionsVisible
	{
		get
		{
			if (OperatingSystem.IsAndroid())
			{
				if (PlatformHelper.AppMarket == Markets.RUS)
				{
					return false;
				}
				if (PlatformHelper.AppMarket == Markets.HMS)
				{
					return false;
				}
				if (AdsProductPurchased && LicenseFinishDate != DateTime.MinValue && LicenseFinishDate != DateTime.MaxValue && LicenseFinishDate >= DateTime.UtcNow)
				{
					return true;
				}
				return false;
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool AdsProductPurchased
	{
		get
		{
			if (!_AdsProductPurchased.HasValue)
			{
				_AdsProductPurchased = AppSettings.ad("AdsProductPurchased", def: false);
			}
			if (_AdsProductPurchased == true)
			{
				if (LicenseFinishDate == DateTime.MinValue || LicenseFinishDate == DateTime.MaxValue || DateTime.UtcNow <= LicenseFinishDate)
				{
					return true;
				}
				return false;
			}
			return _AdsProductPurchased.Value;
		}
		set
		{
			if (_AdsProductPurchased != value)
			{
				if (_AdsProductPurchased == true && !value && FreePeriodGoodConnections < 25)
				{
					FreePeriodGoodConnections = 25;
					ab.c();
				}
				AppSettings.z("AdsProductPurchased", value);
				_AdsProductPurchased = value;
				NotifyPropertyChanged("AdsProductPurchased");
				if (!value)
				{
					LastTimeLicenceChecked = 0L;
					PurchaseResponseCached = "";
				}
			}
		}
	}

	[JsonIgnore]
	public long FreePeriodFinishTime
	{
		get
		{
			if (!_FreePeriodFinishTime.HasValue)
			{
				_FreePeriodFinishTime = AppSettings.ad("FreePeriodFinishTime", 0L);
			}
			return _FreePeriodFinishTime.Value;
		}
		set
		{
			AppSettings.ac("FreePeriodFinishTime", value);
			_FreePeriodFinishTime = value;
			NotifyPropertyChanged("FreePeriodFinishTime");
		}
	}

	[Backupable]
	[JsonIgnore]
	public bool SendStatistics
	{
		get
		{
			if (!_SendStatistics.HasValue)
			{
				_SendStatistics = AppSettings.ad("SendStatistics", def: true);
			}
			return _SendStatistics.Value;
		}
		set
		{
			if (value != SendStatistics)
			{
				AppSettings.z("SendStatistics", value);
				_SendStatistics = value;
				NotifyPropertyChanged("SendStatistics");
			}
		}
	}

	[JsonIgnore]
	public string AskedForUpdateToVersion
	{
		get
		{
			if (_AskedForUpdateToVersion == null)
			{
				_AskedForUpdateToVersion = AppSettings.ad("AskedForUpdateToVersion", App.Version);
			}
			return _AskedForUpdateToVersion;
		}
		set
		{
			AppSettings.x("AskedForUpdateToVersion", value);
			_AskedForUpdateToVersion = value;
			NotifyPropertyChanged("AskedForUpdateToVersion");
		}
	}

	[JsonIgnore]
	public string LatestVersion
	{
		get
		{
			if (_LatestVersion == null)
			{
				_LatestVersion = AppSettings.ad("LatestVersion", "");
			}
			return _LatestVersion;
		}
		set
		{
			AppSettings.x("LatestVersion", value);
			_LatestVersion = value;
			NotifyPropertyChanged("LatestVersion");
		}
	}

	public string MinVersion
	{
		get
		{
			if (_MinVersion == null)
			{
				_MinVersion = AppSettings.ad("MinVersion", App.Version);
			}
			return _MinVersion;
		}
		set
		{
			AppSettings.x("MinVersion", value);
			_MinVersion = value;
			NotifyPropertyChanged("MinVersion");
		}
	}

	public string AvailableVersion
	{
		get
		{
			if (_AvailableVersion == null)
			{
				_AvailableVersion = AppSettings.ad("AvailableVersion", App.Version);
			}
			return _AvailableVersion;
		}
		set
		{
			AppSettings.x("AvailableVersion", value);
			_AvailableVersion = value;
			NotifyPropertyChanged("AvailableVersion");
		}
	}

	[Backupable]
	[JsonIgnore]
	public bool GDPR_ShowPersonalyzed
	{
		get
		{
			if (AdsProductPurchased)
			{
				return false;
			}
			if (!_GDPR_ShowPersonalyzed.HasValue)
			{
				_GDPR_ShowPersonalyzed = AppSettings.ad("GDPR_ShowPersonalyzed", def: true);
			}
			return _GDPR_ShowPersonalyzed.Value;
		}
		set
		{
			if (value != GDPR_ShowPersonalyzed)
			{
				AppSettings.z("GDPR_ShowPersonalyzed", value);
				_GDPR_ShowPersonalyzed = value;
				NotifyPropertyChanged("GDPR_ShowPersonalyzed");
			}
		}
	}

	[JsonIgnore]
	public string LastException
	{
		get
		{
			if (_LastException == null)
			{
				_LastException = AppSettings.ad("LastException", "");
			}
			return _LastException;
		}
		set
		{
			string text = "";
			string text2 = "";
			string text3 = "";
			if (!string.IsNullOrEmpty(value))
			{
				try
				{
					Page currentPage = App.GetCurrentPage();
					if (currentPage != null)
					{
						text = "\r\nCurrent page = " + currentPage.GetType().Name;
						if (App.OBDReader != null)
						{
							text2 = "\r\nConnection state = " + App.OBDReader.CurrentStatus.ToString() + "\r\n";
						}
						if (App.OBDSimulator != null)
						{
							text3 = "\r\nSimulator active state = " + App.OBDSimulator.IsActive + "\r\n";
						}
						value = value + text + text2 + text3;
						if (text == "DashboardXamlPage")
						{
							value = value + "\r\nDashboard configuration:\r\n" + Dashboard;
						}
					}
				}
				catch (Exception)
				{
				}
			}
			AppSettings.x("LastException", value);
			_LastException = value;
			NotifyPropertyChanged("LastException");
		}
	}

	[JsonIgnore]
	public bool FlushLog { get; set; }

	[Backupable]
	public bool UseGPS
	{
		get
		{
			if (!_UseGPS.HasValue)
			{
				_UseGPS = AppSettings.ad("UseGPS", def: false);
			}
			return _UseGPS.Value;
		}
		set
		{
			if (value == UseGPS)
			{
				return;
			}
			AppSettings.z("UseGPS", value);
			_UseGPS = value;
			NotifyPropertyChanged("UseGPS");
			try
			{
				if (!value && App.OBDReader != null && App.OBDReader.CurrentCarData != null && App.OBDReader.CurrentCarData.LiveDataPIDs != null)
				{
					PID pID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID3) => pID3 is PID_GPSSpeed);
					if (pID != null)
					{
						(pID as SensorPID).Stop();
						pID.IsAvailable = false;
						if (LiveDataPIDModel.PIDCollection.Contains(pID))
						{
							LiveDataPIDModel.RemovePid(pID);
						}
						pID = LiveDataPIDModel.PIDCollection.FirstOrDefault((PID pID3) => pID3 is PID_AvgSpeedGPS);
						if (pID != null)
						{
							LiveDataPIDModel.RemovePid(pID);
						}
					}
					PID pID2 = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID3) => pID3 is PID_GPSAltitude);
					if (pID2 != null)
					{
						pID2.IsAvailable = false;
						if (LiveDataPIDModel.PIDCollection.Contains(pID2))
						{
							LiveDataPIDModel.RemovePid(pID2);
						}
					}
				}
				if (!value)
				{
					return;
				}
				if (OperatingSystem.IsAndroid())
				{
					PlatformHelper.DroidService?.CheckLocationPermission();
					if (PlatformHelper.DroidService.HasLocationPermission)
					{
						return;
					}
					MainThread.BeginInvokeOnMainThread(async () =>
					{
						if (await (App.GetCurrentPage()?.DisplayAlert(Translate.GetString("droid_BackgroundGPSTitle"), Translate.GetString("droid_BackgroundGPS"), "OK", Translate.GetString("common_Cancel"))))
						{
							await RequestLocationPermissionAsync();
						}
						else
						{
							UseGPS = false;
						}
					});
				}
				else if (OperatingSystem.IsIOS())
				{
					RequestLocationPermissionAsync();
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[Backupable]
	public bool UseGPSForFuelConsumption
	{
		get
		{
			if (!UseGPS)
			{
				return false;
			}
			if (!ShowExperimental)
			{
				return false;
			}
			if (!_UseGPSForFuelConsumption.HasValue)
			{
				_UseGPSForFuelConsumption = AppSettings.ad("UseGPSForFuelConsumption", def: false);
			}
			return _UseGPSForFuelConsumption.Value;
		}
		set
		{
			if (value != UseGPSForFuelConsumption)
			{
				AppSettings.z("UseGPSForFuelConsumption", value);
				_UseGPSForFuelConsumption = value;
				NotifyPropertyChanged("UseGPSForFuelConsumption");
			}
		}
	}

	[Backupable]
	[JsonIgnore]
	public bool ShowExperimental
	{
		get
		{
			if (!_ShowExperimental.HasValue)
			{
				_ShowExperimental = AppSettings.ad("ShowExperimental", def: false);
			}
			return _ShowExperimental.Value;
		}
		set
		{
			if (value != ShowExperimental)
			{
				AppSettings.z("ShowExperimental", value);
				_ShowExperimental = value;
				NotifyPropertyChanged("ShowExperimental");
				if (!value)
				{
					DeveloperMode = false;
				}
			}
		}
	}

	[JsonIgnore]
	public string PurchaseToken
	{
		get
		{
			if (_PurchaseToken == null)
			{
				_PurchaseToken = AppSettings.ad("PurchaseToken", "");
			}
			return _PurchaseToken;
		}
		set
		{
			AppSettings.x("PurchaseToken", value);
			_PurchaseToken = value;
			NotifyPropertyChanged("PurchaseToken");
		}
	}

	[JsonIgnore]
	public string PurchaseProductId
	{
		get
		{
			if (_PurchaseProductId == null)
			{
				_PurchaseProductId = AppSettings.ad("PurchaseProductId", "");
			}
			return _PurchaseProductId;
		}
		set
		{
			AppSettings.x("PurchaseProductId", value);
			_PurchaseProductId = value;
			NotifyPropertyChanged("PurchaseProductId");
		}
	}

	[JsonIgnore]
	public string PurchaseOrderId
	{
		get
		{
			if (_PurchaseOrderId == null)
			{
				_PurchaseOrderId = AppSettings.ad("PurchaseOrderId", "");
			}
			return _PurchaseOrderId;
		}
		set
		{
			AppSettings.x("PurchaseOrderId", value);
			_PurchaseOrderId = value;
			NotifyPropertyChanged("PurchaseOrderId");
		}
	}

	[JsonIgnore]
	public bool PurchaseDebug
	{
		get
		{
			if (!_PurchaseDebug.HasValue)
			{
				_PurchaseDebug = AppSettings.ad("PurchaseDebug", def: false);
			}
			return _PurchaseDebug.Value;
		}
		set
		{
			if (value != PurchaseDebug)
			{
				AppSettings.z("PurchaseDebug", value);
				_PurchaseDebug = value;
				NotifyPropertyChanged("PurchaseDebug");
			}
		}
	}

	[JsonIgnore]
	public bool IsTrialExpired
	{
		get
		{
			if (AdsProductPurchased)
			{
				return false;
			}
			IKeyPairStorage iKeyPairStorage = PlatformHelper.CommonService.GetIKeyPairStorage();
			if (iKeyPairStorage.KeyExists("IsTrialExpired"))
			{
				return iKeyPairStorage.GetBool("IsTrialExpired");
			}
			return false;
		}
		set
		{
			PlatformHelper.CommonService.GetIKeyPairStorage().SetBool("IsTrialExpired", value);
		}
	}

	[JsonIgnore]
	public bool ReviewReceived
	{
		get
		{
			if (!_ReviewReceived.HasValue)
			{
				_ReviewReceived = AppSettings.ad("ReviewReceived", def: false);
			}
			return _ReviewReceived.Value;
		}
		set
		{
			AppSettings.z("ReviewReceived", value);
			_ReviewReceived = value;
			NotifyPropertyChanged("ReviewReceived");
		}
	}

	[JsonIgnore]
	public int AskForReviewGoodConnections
	{
		get
		{
			if (!_AskForReviewGoodConnections.HasValue)
			{
				_AskForReviewGoodConnections = AppSettings.ad("AskForReviewGoodConnections", 2);
			}
			return _AskForReviewGoodConnections.Value;
		}
		set
		{
			AppSettings.y("AskForReviewGoodConnections", value);
			_AskForReviewGoodConnections = value;
			NotifyPropertyChanged("AskForReviewGoodConnections");
		}
	}

	public string ProfilePIDsCollection
	{
		get
		{
			string text = AppSettings.ad("ProfilePIDsCollection", "");
			if (!string.IsNullOrEmpty(text))
			{
				EncryptedProfilePIDsCollection = text;
				AppSettings.x("ProfilePIDsCollection", "");
				return text;
			}
			return EncryptedProfilePIDsCollection;
		}
		set
		{
			EncryptedProfilePIDsCollection = value;
			NotifyPropertyChanged("ProfilePIDsCollection");
		}
	}

	private string EncryptedProfilePIDsCollection
	{
		get
		{
			try
			{
				return DecodeViaBytes(AppSettings.ad("ProfilePIDsCollection2", ""), (byte)"Car Scanner"[3]);
			}
			catch (Exception)
			{
				return "";
			}
		}
		set
		{
			string value2 = EncodeViaBytes(value, (byte)"Car Scanner"[3]);
			AppSettings.x("ProfilePIDsCollection2", value2);
		}
	}

	public string DisabledProfilePIDsCollection
	{
		get
		{
			try
			{
				return DecodeViaBytes(AppSettings.ad("DisabledProfilePIDsCollection", ""), (byte)"Car Scanner"[4]);
			}
			catch (Exception)
			{
				return "";
			}
		}
		set
		{
			string value2 = EncodeViaBytes(value, (byte)"Car Scanner"[4]);
			AppSettings.x("DisabledProfilePIDsCollection", value2);
		}
	}

	public string CustomPIDsCollection
	{
		get
		{
			return AppSettings.ad("CustomPIDsCollection", "");
		}
		set
		{
			AppSettings.x("CustomPIDsCollection", value);
			NotifyPropertyChanged("CustomPIDsCollection");
		}
	}

	[JsonIgnore]
	[Backupable]
	public int CustomPidLastId
	{
		get
		{
			if (!_CustomPidLastId.HasValue)
			{
				_CustomPidLastId = AppSettings.ad("CustomPidLastId", 100000);
			}
			return _CustomPidLastId.Value;
		}
		set
		{
			AppSettings.y("CustomPidLastId", value);
			_CustomPidLastId = value;
			NotifyPropertyChanged("CustomPidLastId");
		}
	}

	[JsonIgnore]
	[Backupable]
	public string SpeedTestDB
	{
		get
		{
			if (_SpeedTestDB == null)
			{
				if (AppSettings.j("SpeedTestDB"))
				{
					_SpeedTestDB = AppSettings.ad("SpeedTestDB", string.Empty);
				}
				else
				{
					_SpeedTestDB = null;
				}
			}
			return _SpeedTestDB;
		}
		set
		{
			if (!(value == SpeedTestDB))
			{
				AppSettings.x("SpeedTestDB", value);
				_SpeedTestDB = value;
				NotifyPropertyChanged("SpeedTestDB");
			}
		}
	}

	public int NoDataLimit
	{
		get
		{
			if (!_NoDataLimit.HasValue)
			{
				_NoDataLimit = AppSettings.ad("NoDataLimit", 40);
			}
			return _NoDataLimit.Value;
		}
		set
		{
			if (value != NoDataLimit)
			{
				if (value < 1)
				{
					value = 1;
				}
				AppSettings.y("NoDataLimit", value);
				_NoDataLimit = value;
				NotifyPropertyChanged("NoDataLimit");
			}
		}
	}

	public int DelayBeforeReconnect
	{
		get
		{
			if (!_DelayBeforeReconnect.HasValue)
			{
				_DelayBeforeReconnect = AppSettings.ad("DelayBeforeReconnect", 0);
			}
			return _DelayBeforeReconnect.Value;
		}
		set
		{
			if (value != DelayBeforeReconnect)
			{
				AppSettings.y("DelayBeforeReconnect", value);
				_DelayBeforeReconnect = value;
				NotifyPropertyChanged("DelayBeforeReconnect");
			}
		}
	}

	[Backupable]
	public bool DisableOptimizationIfItFails
	{
		get
		{
			if (!_DisableOptimizationIfItFails.HasValue)
			{
				_DisableOptimizationIfItFails = AppSettings.ad("DisableOptimizationIfItFails", def: true);
			}
			return _DisableOptimizationIfItFails.Value;
		}
		set
		{
			if (value != DisableOptimizationIfItFails)
			{
				AppSettings.z("DisableOptimizationIfItFails", value);
				_DisableOptimizationIfItFails = value;
				NotifyPropertyChanged("DisableOptimizationIfItFails");
			}
		}
	}

	[Backupable]
	public string SelectedProfileV2Name
	{
		get
		{
			if (_SelectedProfileV2Name == null)
			{
				_SelectedProfileV2Name = AppSettings.ad("SelectedProfileV2Name", "");
			}
			return _SelectedProfileV2Name;
		}
		set
		{
			AppSettings.x("SelectedProfileV2Name", value);
			_SelectedProfileV2Name = value;
			NotifyPropertyChanged("SelectedProfileV2Name");
			SelectedProfileName = "";
			NotifyPropertyChanged("BrandAndProfile");
		}
	}

	[Backupable]
	public string SelectedBrand
	{
		get
		{
			if (_SelectedBrand == null)
			{
				_SelectedBrand = AppSettings.ad("SelectedBrand", "");
			}
			return _SelectedBrand;
		}
		set
		{
			AppSettings.x("SelectedBrand", value);
			_SelectedBrand = value;
			NotifyPropertyChanged("SelectedBrand");
			NotifyPropertyChanged("BrandAndProfile");
		}
	}

	public string BrandForDTC
	{
		get
		{
			if (_BrandForDTC == null)
			{
				_BrandForDTC = AppSettings.ad("BrandForDTC", "");
			}
			if (string.IsNullOrEmpty(_BrandForDTC))
			{
				_BrandForDTC = Current.SelectedBrand;
			}
			return _BrandForDTC;
		}
		set
		{
			AppSettings.x("BrandForDTC", value);
			_BrandForDTC = value;
			NotifyPropertyChanged("BrandForDTC");
		}
	}

	[JsonIgnore]
	public string BrandAndProfile => SelectedBrand + " " + SelectedProfileV2Name;

	[Backupable]
	public string ProfileUpdateAlias
	{
		get
		{
			if (_ProfileUpdateAlias == null)
			{
				_ProfileUpdateAlias = AppSettings.ad("ProfileUpdateAlias", "");
			}
			return _ProfileUpdateAlias;
		}
		set
		{
			AppSettings.x("ProfileUpdateAlias", value);
			_ProfileUpdateAlias = value;
			NotifyPropertyChanged("ProfileUpdateAlias");
		}
	}

	[Backupable]
	public bool CheckIsELMWhenConnecting
	{
		get
		{
			return false;
		}
		set
		{
			if (value != CheckIsELMWhenConnecting)
			{
				AppSettings.z("CheckIsELMWhenConnecting", value);
				_CheckIsELMWhenConnecting = value;
				NotifyPropertyChanged("CheckIsELMWhenConnecting");
			}
		}
	}

	[Backupable]
	public bool BindSocketToWiFiNetwork
	{
		get
		{
			if (!_BindSocketToWiFiNetwork.HasValue)
			{
				_BindSocketToWiFiNetwork = AppSettings.ad("BindSocketToWiFiNetwork", def: true);
			}
			return _BindSocketToWiFiNetwork.Value;
		}
		set
		{
			if (value != BindSocketToFirstWiFiNetwork)
			{
				AppSettings.z("BindSocketToWiFiNetwork", value);
				_BindSocketToWiFiNetwork = value;
				NotifyPropertyChanged("BindSocketToWiFiNetwork");
			}
		}
	}

	[Backupable]
	public bool BindSocketToFirstWiFiNetwork
	{
		get
		{
			if (!_BindSocketToFirstWiFiNetwork.HasValue)
			{
				_BindSocketToFirstWiFiNetwork = AppSettings.ad("BindSocketToFirstWiFiNetwork", def: true);
			}
			return _BindSocketToFirstWiFiNetwork.Value;
		}
		set
		{
			if (value != BindSocketToFirstWiFiNetwork)
			{
				AppSettings.z("BindSocketToFirstWiFiNetwork", value);
				_BindSocketToFirstWiFiNetwork = value;
				NotifyPropertyChanged("BindSocketToFirstWiFiNetwork");
			}
		}
	}

	[Backupable]
	public bool CheckBluetoothTurnedOn
	{
		get
		{
			if (!_CheckBluetoothTurnedOn.HasValue)
			{
				_CheckBluetoothTurnedOn = AppSettings.ad("CheckBluetoothTurnedOn", def: true);
			}
			return _CheckBluetoothTurnedOn.Value;
		}
		set
		{
			if (value != CheckBluetoothTurnedOn)
			{
				AppSettings.z("CheckBluetoothTurnedOn", value);
				_CheckBluetoothTurnedOn = value;
				NotifyPropertyChanged("CheckBluetoothTurnedOn");
			}
		}
	}

	public bool TurnOffBluetoothIfWasTurnedOn
	{
		get
		{
			if (!_TurnOffBluetoothIfWasTurnedOn.HasValue)
			{
				_TurnOffBluetoothIfWasTurnedOn = AppSettings.ad("TurnOffBluetoothIfWasTurnedOn", def: false);
			}
			return _TurnOffBluetoothIfWasTurnedOn.Value;
		}
		set
		{
			if (value != TurnOffBluetoothIfWasTurnedOn)
			{
				AppSettings.z("TurnOffBluetoothIfWasTurnedOn", value);
				_TurnOffBluetoothIfWasTurnedOn = value;
				NotifyPropertyChanged("TurnOffBluetoothIfWasTurnedOn");
			}
		}
	}

	public AndroidWiFiConnectionModes AndroidWiFiMode
	{
		get
		{
			if (!_AndroidWiFiMode.HasValue)
			{
				int value = AppSettings.ad("AndroidWiFiMode", 0);
				_AndroidWiFiMode = (AndroidWiFiConnectionModes)value;
			}
			return _AndroidWiFiMode.Value;
		}
		set
		{
			if (value != AndroidWiFiMode)
			{
				AppSettings.y("AndroidWiFiMode", (int)value);
				_AndroidWiFiMode = value;
				NotifyPropertyChanged("AndroidWiFiMode");
			}
		}
	}

	[Backupable]
	public bool RequestECUInfo
	{
		get
		{
			if (!_RequestECUInfo.HasValue)
			{
				_RequestECUInfo = AppSettings.ad("RequestECUInfo", def: true);
			}
			return _RequestECUInfo.Value;
		}
		set
		{
			if (value != RequestECUInfo)
			{
				AppSettings.z("RequestECUInfo", value);
				_RequestECUInfo = value;
				NotifyPropertyChanged("RequestECUInfo");
			}
		}
	}

	[Backupable]
	public bool DroidTryTurnOnBluetooth
	{
		get
		{
			if (!_DroidTryTurnOnBluetooth.HasValue)
			{
				_DroidTryTurnOnBluetooth = AppSettings.ad("DroidTryTurnOnBluetooth", def: true);
			}
			return _DroidTryTurnOnBluetooth.Value;
		}
		set
		{
			if (value != DroidTryTurnOnBluetooth)
			{
				AppSettings.z("DroidTryTurnOnBluetooth", value);
				_DroidTryTurnOnBluetooth = value;
				NotifyPropertyChanged("DroidTryTurnOnBluetooth");
			}
		}
	}

	[Backupable]
	public bool DroidAskForBluetoothPermissions
	{
		get
		{
			if (!_DroidAskForBluetoothPermissions.HasValue)
			{
				_DroidAskForBluetoothPermissions = AppSettings.ad("DroidAskForBluetoothPermissions", def: true);
			}
			return _DroidAskForBluetoothPermissions.Value;
		}
		set
		{
			if (value != DroidAskForBluetoothPermissions)
			{
				AppSettings.z("DroidAskForBluetoothPermissions", value);
				_DroidAskForBluetoothPermissions = value;
				NotifyPropertyChanged("DroidAskForBluetoothPermissions");
			}
		}
	}

	[JsonIgnore]
	public bool AndroidStartBackgroundService
	{
		get
		{
			if (!_AndroidStartBackgroundService.HasValue)
			{
				_AndroidStartBackgroundService = AppSettings.ad("AndroidStartBackgroundService", def: true);
			}
			return _AndroidStartBackgroundService.Value;
		}
		set
		{
			if (value != AndroidStartBackgroundService)
			{
				AppSettings.z("AndroidStartBackgroundService", value);
				_AndroidStartBackgroundService = value;
				NotifyPropertyChanged("AndroidStartBackgroundService");
			}
		}
	}

	public bool DroidDisplayConnectionStatusInStatusBar
	{
		get
		{
			if (!_DroidDisplayConnectionStatusInStatusBar.HasValue)
			{
				_DroidDisplayConnectionStatusInStatusBar = AppSettings.ad("DroidDisplayConnectionStatusInStatusBar", def: false);
			}
			return _DroidDisplayConnectionStatusInStatusBar.Value;
		}
		set
		{
			if (value != DroidDisplayConnectionStatusInStatusBar)
			{
				AppSettings.z("DroidDisplayConnectionStatusInStatusBar", value);
				_DroidDisplayConnectionStatusInStatusBar = value;
				NotifyPropertyChanged("DroidDisplayConnectionStatusInStatusBar");
			}
		}
	}

	[Backupable]
	public bool SendDefaultFunctionalHeader
	{
		get
		{
			if (!_SendDefaultFunctionalHeader.HasValue)
			{
				_SendDefaultFunctionalHeader = AppSettings.ad("SendDefaultFunctionalHeader", def: true);
			}
			return _SendDefaultFunctionalHeader.Value;
		}
		set
		{
			if (value != SendDefaultFunctionalHeader)
			{
				AppSettings.z("SendDefaultFunctionalHeader", value);
				_SendDefaultFunctionalHeader = value;
				NotifyPropertyChanged("SendDefaultFunctionalHeader");
			}
		}
	}

	[JsonIgnore]
	public int AndroidBluetoothConnectionMethod
	{
		get
		{
			if (!_AndroidBluetoothConnectionMethod.HasValue)
			{
				_AndroidBluetoothConnectionMethod = AppSettings.ad("AndroidBluetoothConnectionMethod", 0);
			}
			return _AndroidBluetoothConnectionMethod.Value;
		}
		set
		{
			if (value != AndroidBluetoothConnectionMethod)
			{
				AppSettings.y("AndroidBluetoothConnectionMethod", value);
				_AndroidBluetoothConnectionMethod = value;
				NotifyPropertyChanged("AndroidBluetoothConnectionMethod");
			}
		}
	}

	[JsonIgnore]
	[Backupable]
	public bool NoDelayELM327Init
	{
		get
		{
			if (!_NoDelayELM327Init.HasValue)
			{
				_NoDelayELM327Init = AppSettings.ad("NoDelayELM327Init", def: false);
			}
			return _NoDelayELM327Init.Value;
		}
		set
		{
			if (value != NoDelayELM327Init)
			{
				AppSettings.z("NoDelayELM327Init", value);
				_NoDelayELM327Init = value;
				NotifyPropertyChanged("NoDelayELM327Init");
			}
		}
	}

	public bool ToyotaJDMMode21
	{
		get
		{
			if (!_ToyotaJDMMode21.HasValue)
			{
				_ToyotaJDMMode21 = AppSettings.ad("ToyotaJDMMode21", def: false);
			}
			return _ToyotaJDMMode21.Value;
		}
		set
		{
			if (value != ToyotaJDMMode21)
			{
				if (value)
				{
					Mode01Prefix = "21";
				}
				else
				{
					Mode01Prefix = "01";
				}
				AppSettings.z("ToyotaJDMMode21", value);
				_ToyotaJDMMode21 = value;
				NotifyPropertyChanged("ToyotaJDMMode21");
			}
		}
	}

	[Backupable]
	public bool DaihatsuKLine
	{
		get
		{
			if (!_DaihatsuKLine.HasValue)
			{
				_DaihatsuKLine = AppSettings.ad("DaihatsuKLine", def: false);
			}
			return _DaihatsuKLine.Value;
		}
		set
		{
			if (value != DaihatsuKLine)
			{
				AppSettings.z("DaihatsuKLine", value);
				_DaihatsuKLine = value;
				NotifyPropertyChanged("DaihatsuKLine");
				App.OBDReader?.CurrentCarData?.InitializeCalculatedPIDs();
			}
		}
	}

	public string BTDeviceID
	{
		get
		{
			if (_BTDeviceID == null)
			{
				_BTDeviceID = AppSettings.ad("BTDeviceID", "");
			}
			return _BTDeviceID;
		}
		set
		{
			if (!(value == BTDeviceID))
			{
				AppSettings.x("BTDeviceID", value);
				_BTDeviceID = value;
				NotifyPropertyChanged("BTDeviceID");
				NotifyPropertyChanged("BTDeviceNameWithAddress");
			}
		}
	}

	public string BTDeviceName
	{
		get
		{
			if (_BTDeviceName == null)
			{
				_BTDeviceName = AppSettings.ad("BTDeviceName", "");
			}
			return _BTDeviceName;
		}
		set
		{
			if (!(value == BTDeviceName))
			{
				AppSettings.x("BTDeviceName", value);
				_BTDeviceName = value;
				NotifyPropertyChanged("BTDeviceName");
				NotifyPropertyChanged("BTDeviceNameWithAddress");
			}
		}
	}

	public string BTDeviceNameWithAddress
	{
		get
		{
			if (string.IsNullOrEmpty(BTDeviceName))
			{
				return BTDeviceID;
			}
			return BTDeviceName + "\n" + BTDeviceID;
		}
	}

	[JsonIgnore]
	public int OptimizedRequestStuckCounter
	{
		get
		{
			if (!_OptimizedRequestStuckCounter.HasValue)
			{
				_OptimizedRequestStuckCounter = AppSettings.ad("OptimizedRequestStuckCounter", 0);
			}
			return _OptimizedRequestStuckCounter.Value;
		}
		set
		{
			if (value != OptimizedRequestStuckCounter)
			{
				AppSettings.y("OptimizedRequestStuckCounter", value);
				_OptimizedRequestStuckCounter = value;
				NotifyPropertyChanged("OptimizedRequestStuckCounter");
			}
		}
	}

	[JsonIgnore]
	public bool CANOptimizationWarningShowed
	{
		get
		{
			if (!_CANOptimizationWarningShowed.HasValue)
			{
				_CANOptimizationWarningShowed = AppSettings.ad("CANOptimizationWarningShowed", def: false);
			}
			return _CANOptimizationWarningShowed.Value;
		}
		set
		{
			if (value != CANOptimizationWarningShowed)
			{
				AppSettings.z("CANOptimizationWarningShowed", value);
				_CANOptimizationWarningShowed = value;
				NotifyPropertyChanged("CANOptimizationWarningShowed");
			}
		}
	}

	[Backupable]
	public int CANOptimizeMaxInRequest
	{
		get
		{
			if (!_CANOptimizeMaxInRequest.HasValue)
			{
				_CANOptimizeMaxInRequest = AppSettings.ad("CANOptimizeMaxInRequest", 6);
			}
			return _CANOptimizeMaxInRequest.Value;
		}
		set
		{
			if (value != CANOptimizeMaxInRequest)
			{
				AppSettings.y("CANOptimizeMaxInRequest", value);
				_CANOptimizeMaxInRequest = value;
				NotifyPropertyChanged("CANOptimizeMaxInRequest");
			}
		}
	}

	public int CANOptimizeMode22MaxInRequest
	{
		get
		{
			if (!_CANOptimizeMode22MaxInRequest.HasValue)
			{
				_CANOptimizeMode22MaxInRequest = AppSettings.ad("CANOptimizeMode22MaxInRequest", 3);
			}
			return _CANOptimizeMode22MaxInRequest.Value;
		}
		set
		{
			if (value != CANOptimizeMode22MaxInRequest)
			{
				AppSettings.y("CANOptimizeMode22MaxInRequest", value);
				_CANOptimizeMode22MaxInRequest = value;
				NotifyPropertyChanged("CANOptimizeMode22MaxInRequest");
			}
		}
	}

	[Backupable]
	public bool CANOptimizeRequests
	{
		get
		{
			if (!_CANOptimizeRequests.HasValue)
			{
				_CANOptimizeRequests = AppSettings.ad("CANOptimizeRequests", def: false);
			}
			return _CANOptimizeRequests.Value;
		}
		set
		{
			if (value != CANOptimizeRequests)
			{
				AppSettings.z("CANOptimizeRequests", value);
				_CANOptimizeRequests = value;
				NotifyPropertyChanged("CANOptimizeRequests");
			}
		}
	}

	public bool CANOptimizeMode22
	{
		get
		{
			if (!_CANOptimizeMode22.HasValue)
			{
				_CANOptimizeMode22 = AppSettings.ad("CANOptimizeMode22", def: false);
			}
			return _CANOptimizeMode22.Value;
		}
		set
		{
			if (value != CANOptimizeMode22)
			{
				AppSettings.z("CANOptimizeMode22", value);
				_CANOptimizeMode22 = value;
				NotifyPropertyChanged("CANOptimizeMode22");
			}
		}
	}

	public bool CANOptimizeMode22SelfLearningMode
	{
		get
		{
			if (!_CANOptimizeMode22SelfLearningMode.HasValue)
			{
				_CANOptimizeMode22SelfLearningMode = AppSettings.ad("CANOptimizeMode22SelfLearningMode", def: true);
			}
			return _CANOptimizeMode22SelfLearningMode.Value;
		}
		set
		{
			if (value != CANOptimizeMode22SelfLearningMode)
			{
				AppSettings.z("CANOptimizeMode22SelfLearningMode", value);
				_CANOptimizeMode22SelfLearningMode = value;
				NotifyPropertyChanged("CANOptimizeMode22SelfLearningMode");
			}
		}
	}

	public string CANOptimizeMode22DataLengthDictionary
	{
		get
		{
			try
			{
				return DecodeViaBytes(AppSettings.ad("CANOptimizeMode22DataLengthDictionary", ""), (byte)"Car Scanner"[4]);
			}
			catch (Exception)
			{
				return "";
			}
		}
		set
		{
			string value2 = EncodeViaBytes(value, (byte)"Car Scanner"[4]);
			AppSettings.x("CANOptimizeMode22DataLengthDictionary", value2);
		}
	}

	[Backupable]
	public bool ShouldCheckProfilePIDs
	{
		get
		{
			if (IgnoreProfilePidsTestScheduled)
			{
				return false;
			}
			if (!_ShouldCheckProfilePIDs.HasValue)
			{
				_ShouldCheckProfilePIDs = AppSettings.ad("ShouldCheckProfilePIDs", def: false);
			}
			return _ShouldCheckProfilePIDs.Value;
		}
		set
		{
			if (value != ShouldCheckProfilePIDs)
			{
				AppSettings.z("ShouldCheckProfilePIDs", value);
				_ShouldCheckProfilePIDs = value;
				NotifyPropertyChanged("ShouldCheckProfilePIDs");
			}
		}
	}

	[Backupable]
	public bool PerformSensorsScanByTesting
	{
		get
		{
			if (!ShowExperimental)
			{
				return false;
			}
			if (!_PerformSensorsScanByTesting.HasValue)
			{
				_PerformSensorsScanByTesting = AppSettings.ad("PerformSensorsScanByTesting", def: false);
			}
			return _PerformSensorsScanByTesting.Value;
		}
		set
		{
			if (value != PerformSensorsScanByTesting)
			{
				AppSettings.z("PerformSensorsScanByTesting", value);
				_PerformSensorsScanByTesting = value;
				NotifyPropertyChanged("PerformSensorsScanByTesting");
			}
		}
	}

	public string BTLEDeviceID
	{
		get
		{
			if (_BTLEDeviceID == null)
			{
				_BTLEDeviceID = AppSettings.ad("BTLEDeviceID", string.Empty);
			}
			return _BTLEDeviceID;
		}
		set
		{
			if (!(value == BTLEDeviceID))
			{
				AppSettings.x("BTLEDeviceID", value);
				_BTLEDeviceID = value;
				NotifyPropertyChanged("BTLEDeviceID");
			}
		}
	}

	public string BTLEDeviceName
	{
		get
		{
			if (_BTLEDeviceName == null)
			{
				_BTLEDeviceName = AppSettings.ad("BTLEDeviceName", string.Empty);
			}
			return _BTLEDeviceName;
		}
		set
		{
			if (!(value == BTLEDeviceName))
			{
				AppSettings.x("BTLEDeviceName", value);
				_BTLEDeviceName = value;
				NotifyPropertyChanged("BTLEDeviceName");
			}
		}
	}

	public string BTLEServiceID
	{
		get
		{
			if (_BTLEServiceID == null)
			{
				_BTLEServiceID = AppSettings.ad("BTLEServiceID", string.Empty);
			}
			return _BTLEServiceID;
		}
		set
		{
			if (!(value == BTLEServiceID))
			{
				AppSettings.x("BTLEServiceID", value);
				_BTLEServiceID = value;
				NotifyPropertyChanged("BTLEServiceID");
			}
		}
	}

	public string BTLEOutputID
	{
		get
		{
			if (_BTLEOutputID == null)
			{
				_BTLEOutputID = AppSettings.ad("BTLEOutputID", string.Empty);
			}
			return _BTLEOutputID;
		}
		set
		{
			if (!(value == BTLEOutputID))
			{
				AppSettings.x("BTLEOutputID", value);
				_BTLEOutputID = value;
				NotifyPropertyChanged("BTLEOutputID");
			}
		}
	}

	public string BTLEInputID
	{
		get
		{
			if (_BTLEInputID == null)
			{
				_BTLEInputID = AppSettings.ad("BTLEInputID", string.Empty);
			}
			return _BTLEInputID;
		}
		set
		{
			if (!(value == BTLEInputID))
			{
				AppSettings.x("BTLEInputID", value);
				_BTLEInputID = value;
				NotifyPropertyChanged("BTLEInputID");
			}
		}
	}

	public ConnectionTypes ConnectionType
	{
		get
		{
			if (!_ConnectionType.HasValue)
			{
				if (OperatingSystem.IsAndroid())
				{
					_ConnectionType = (ConnectionTypes)AppSettings.ad("ConnectionType", 2);
				}
				else
				{
					_ConnectionType = (ConnectionTypes)AppSettings.ad("ConnectionType", 0);
				}
			}
			return _ConnectionType.Value;
		}
		set
		{
			if (value == ConnectionType)
			{
				return;
			}
			AppSettings.y("ConnectionType", (int)value);
			_ConnectionType = value;
			NotifyPropertyChanged("ConnectionType");
			if (!OperatingSystem.IsIOS())
			{
				return;
			}
			try
			{
				if (value == ConnectionTypes.MFI_OBDLinkMXPlus && string.IsNullOrEmpty(BTDeviceID))
				{
					IBluetooth2Device bluetooth2Device = PlatformHelper.IOSService.MFIDevicesManager_FindFirstSupportedMFIDevice();
					if (bluetooth2Device != null)
					{
						BTDeviceID = bluetooth2Device.Id;
						BTDeviceName = bluetooth2Device.Name;
					}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	[Backupable]
	[JsonIgnore]
	public bool FirstConnectionAttempted
	{
		get
		{
			if (!_FirstConnectionAttempted.HasValue)
			{
				_FirstConnectionAttempted = AppSettings.ad("FirstConnectionAttempted", def: false);
			}
			return _FirstConnectionAttempted.Value;
		}
		set
		{
			if (value != FirstConnectionAttempted)
			{
				AppSettings.z("FirstConnectionAttempted", value);
				_FirstConnectionAttempted = value;
				NotifyPropertyChanged("FirstConnectionAttempted");
			}
		}
	}

	[Backupable]
	public bool DecodeMUT2Compatible
	{
		get
		{
			if (!_DecodeMUT2Compatible.HasValue)
			{
				_DecodeMUT2Compatible = AppSettings.ad("DecodeMUT2Compatible", def: true);
			}
			return _DecodeMUT2Compatible.Value;
		}
		set
		{
			if (value != DecodeMUT2Compatible)
			{
				AppSettings.z("DecodeMUT2Compatible", value);
				_DecodeMUT2Compatible = value;
				NotifyPropertyChanged("DecodeMUT2Compatible");
			}
		}
	}

	[JsonIgnore]
	public int FreePeriodGoodConnections
	{
		get
		{
			if (!_FreePeriodGoodConnections.HasValue)
			{
				_FreePeriodGoodConnections = AppSettings.ad("FreePeriodGoodConnections", 0);
			}
			return _FreePeriodGoodConnections.Value;
		}
		set
		{
			if (value != FreePeriodGoodConnections)
			{
				AppSettings.y("FreePeriodGoodConnections", value);
				_FreePeriodGoodConnections = value;
				NotifyPropertyChanged("FreePeriodGoodConnections");
			}
		}
	}

	[JsonIgnore]
	public int CodingsCounter
	{
		get
		{
			if (!_CodingsCounter.HasValue)
			{
				_CodingsCounter = AppSettings.ad("CodingsCounter", 0);
			}
			return _CodingsCounter.Value;
		}
		set
		{
			if (value != CodingsCounter)
			{
				AppSettings.y("CodingsCounter", value);
				_CodingsCounter = value;
				NotifyPropertyChanged("CodingsCounter");
			}
		}
	}

	[JsonIgnore]
	public bool OpenDashboardOnLaunch
	{
		get
		{
			if (!_OpenDashboardOnLaunch.HasValue)
			{
				_OpenDashboardOnLaunch = AppSettings.ad("OpenDashboardOnLaunch", def: false);
			}
			return _OpenDashboardOnLaunch.Value;
		}
		set
		{
			if (value != OpenDashboardOnLaunch)
			{
				AppSettings.z("OpenDashboardOnLaunch", value);
				_OpenDashboardOnLaunch = value;
				NotifyPropertyChanged("OpenDashboardOnLaunch");
			}
		}
	}

	[JsonIgnore]
	public bool ConnectOnLaunch
	{
		get
		{
			if (!_ConnectOnLaunch.HasValue)
			{
				_ConnectOnLaunch = AppSettings.ad("ConnectOnLaunch", def: false);
			}
			return _ConnectOnLaunch.Value;
		}
		set
		{
			if (value != ConnectOnLaunch)
			{
				AppSettings.z("ConnectOnLaunch", value);
				_ConnectOnLaunch = value;
				NotifyPropertyChanged("ConnectOnLaunch");
			}
		}
	}

	public string SelectedProfileName
	{
		get
		{
			if (_SelectedProfileName == null)
			{
				_SelectedProfileName = AppSettings.ad("SelectedProfileName", PID.GetResourceString("pid_Empty"));
			}
			return _SelectedProfileName;
		}
		set
		{
			AppSettings.x("SelectedProfileName", value);
			_SelectedProfileName = value;
			NotifyPropertyChanged("SelectedProfileName");
		}
	}

	public bool UseDefaultInit
	{
		get
		{
			if (!_UseDefaultInit.HasValue)
			{
				_UseDefaultInit = AppSettings.ad("UseDefaultInit", def: true);
			}
			return _UseDefaultInit.Value;
		}
		set
		{
			if (value != UseDefaultInit)
			{
				AppSettings.z("UseDefaultInit", value);
				_UseDefaultInit = value;
				NotifyPropertyChanged("UseDefaultInit");
			}
		}
	}

	[JsonIgnore]
	public int IOTimeout
	{
		get
		{
			if (!_IOTimeout.HasValue)
			{
				_IOTimeout = AppSettings.ad("IOTimeout", 10);
			}
			if (_IOTimeout.Value < 2)
			{
				return 2;
			}
			return _IOTimeout.Value;
		}
		set
		{
			if (value != IOTimeout)
			{
				AppSettings.y("IOTimeout", value);
				_IOTimeout = value;
				NotifyPropertyChanged("IOTimeout");
			}
		}
	}

	public bool UseOBD2
	{
		get
		{
			if (!_UseOBD2.HasValue)
			{
				_UseOBD2 = AppSettings.ad("UseOBD2", def: true);
			}
			return _UseOBD2.Value;
		}
		set
		{
			if (value != UseOBD2)
			{
				AppSettings.z("UseOBD2", value);
				_UseOBD2 = value;
				NotifyPropertyChanged("UseOBD2");
			}
		}
	}

	public string DefaultFunctionalHeader
	{
		get
		{
			if (_DefaultFunctionalHeader == null)
			{
				_DefaultFunctionalHeader = AppSettings.ad("DefaultFunctionalHeader", "");
			}
			return _DefaultFunctionalHeader;
		}
		set
		{
			if (!(value == DefaultFunctionalHeader))
			{
				AppSettings.x("DefaultFunctionalHeader", value);
				_DefaultFunctionalHeader = value;
				NotifyPropertyChanged("DefaultFunctionalHeader");
			}
		}
	}

	[JsonIgnore]
	public int SendDelay
	{
		get
		{
			if (!_SendDelay.HasValue)
			{
				_SendDelay = AppSettings.ad("SendDelay", OperatingSystem.IsAndroid() ? 20 : 40);
			}
			return _SendDelay.Value;
		}
		set
		{
			if (value != SendDelay)
			{
				AppSettings.y("SendDelay", value);
				_SendDelay = value;
				NotifyPropertyChanged("SendDelay");
				if (App.OBDReader != null)
				{
					App.OBDReader.SendDelay = value;
				}
			}
		}
	}

	public string TesterPresentCommand
	{
		get
		{
			if (_TesterPresentCommand == null)
			{
				_TesterPresentCommand = AppSettings.ad("TesterPresentCommand", "0100");
			}
			return _TesterPresentCommand;
		}
		set
		{
			if (!(value == TesterPresentCommand))
			{
				AppSettings.x("TesterPresentCommand", value);
				_TesterPresentCommand = value;
				NotifyPropertyChanged("TesterPresentCommand");
			}
		}
	}

	public bool AlwaysPingECU
	{
		get
		{
			if (!_AlwaysPingECU.HasValue)
			{
				_AlwaysPingECU = AppSettings.ad("AlwaysPingECU", def: false);
			}
			return _AlwaysPingECU.Value;
		}
		set
		{
			if (value != AlwaysPingECU)
			{
				AppSettings.z("AlwaysPingECU", value);
				_AlwaysPingECU = value;
				NotifyPropertyChanged("AlwaysPingECU");
			}
		}
	}

	public int ProtocolNumber
	{
		get
		{
			if (!_ProtocolNumber.HasValue)
			{
				_ProtocolNumber = AppSettings.ad("ProtocolNumber", 0);
			}
			return _ProtocolNumber.Value;
		}
		set
		{
			if (value != ProtocolNumber)
			{
				AppSettings.y("ProtocolNumber", value);
				_ProtocolNumber = value;
				NotifyPropertyChanged("ProtocolNumber");
			}
		}
	}

	public string CustomInitString
	{
		get
		{
			if (_CustomInitString == null)
			{
				_CustomInitString = AppSettings.ad("CustomInitString", "ATZ\nATE0\nATH1\nATSP0\nATS0\nATM0\nATAT1\nATST64");
			}
			return _CustomInitString;
		}
		set
		{
			if (!(value == CustomInitString))
			{
				AppSettings.x("CustomInitString", value);
				_CustomInitString = value;
				NotifyPropertyChanged("CustomInitString");
			}
		}
	}

	public string DetectECUConnectionPID
	{
		get
		{
			if (_DetectECUConnectionPID == null)
			{
				_DetectECUConnectionPID = AppSettings.ad("DetectECUConnectionPID", "0100");
			}
			return _DetectECUConnectionPID;
		}
		set
		{
			if (!(value == DetectECUConnectionPID))
			{
				AppSettings.x("DetectECUConnectionPID", value);
				_DetectECUConnectionPID = value;
				NotifyPropertyChanged("DetectECUConnectionPID");
			}
		}
	}

	public int ATSTIdx
	{
		get
		{
			if (!_ATSTIdx.HasValue)
			{
				_ATSTIdx = AppSettings.ad("ATSTIdx", 6);
			}
			return _ATSTIdx.Value;
		}
		set
		{
			if (value != ATSTIdx)
			{
				AppSettings.y("ATSTIdx", value);
				_ATSTIdx = value;
				NotifyPropertyChanged("ATSTIdx");
			}
		}
	}

	public int AdaptiveTimings
	{
		get
		{
			if (!_AdaptiveTimings.HasValue)
			{
				_AdaptiveTimings = AppSettings.ad("AdaptiveTimings", 1);
			}
			return _AdaptiveTimings.Value;
		}
		set
		{
			if (value != AdaptiveTimings)
			{
				AppSettings.y("AdaptiveTimings", value);
				_AdaptiveTimings = value;
				NotifyPropertyChanged("AdaptiveTimings");
			}
		}
	}

	public DTCReadingMode DTCMode
	{
		get
		{
			if (!_DTCMode.HasValue)
			{
				int value = AppSettings.ad("DTCMode", 0);
				_DTCMode = (DTCReadingMode)value;
			}
			return _DTCMode.Value;
		}
		set
		{
			if (value != DTCMode)
			{
				AppSettings.y("DTCMode", (int)value);
				_DTCMode = value;
				NotifyPropertyChanged("DTCMode");
			}
		}
	}

	public string WiFiServer
	{
		get
		{
			if (_WiFiServer == null)
			{
				_WiFiServer = AppSettings.ad("WiFiServer", "192.168.0.10");
			}
			return _WiFiServer;
		}
		set
		{
			if (!(value == WiFiServer))
			{
				AppSettings.x("WiFiServer", value);
				_WiFiServer = value;
				NotifyPropertyChanged("WiFiServer");
			}
		}
	}

	public string WiFiPort
	{
		get
		{
			if (_WiFiPort == null)
			{
				_WiFiPort = AppSettings.ad("WiFiPort", "35000");
			}
			return _WiFiPort;
		}
		set
		{
			if (!(value == WiFiPort))
			{
				int result;
				if (string.IsNullOrEmpty(value))
				{
					AppSettings.x("WiFiPort", "0");
					_WiFiPort = "0";
				}
				else if (int.TryParse(value, out result))
				{
					AppSettings.x("WiFiPort", value);
					_WiFiPort = result.ToString(CultureInfo.InvariantCulture);
				}
				NotifyPropertyChanged("WiFiPort");
			}
		}
	}

	[JsonIgnore]
	public bool ShowBadELMWarning
	{
		get
		{
			if (!_ShowBadELMWarning.HasValue)
			{
				_ShowBadELMWarning = AppSettings.ad("ShowBadELMWarning", def: false);
			}
			return _ShowBadELMWarning.Value;
		}
		set
		{
			if (value != ShowBadELMWarning)
			{
				AppSettings.z("ShowBadELMWarning", value);
				_ShowBadELMWarning = value;
				NotifyPropertyChanged("ShowBadELMWarning");
			}
		}
	}

	[JsonIgnore]
	public FuelConsumptionUnits FuelConsumptionUnit
	{
		get
		{
			if (!_FuelConsumptionUnit.HasValue)
			{
				_FuelConsumptionUnit = (FuelConsumptionUnits)AppSettings.ad("FuelConsumptionUnit", (!UseL100ForFuel) ? 2 : 0);
			}
			return _FuelConsumptionUnit.Value;
		}
		set
		{
			if (value != FuelConsumptionUnit)
			{
				AppSettings.y("FuelConsumptionUnit", (int)value);
				_FuelConsumptionUnit = value;
				NotifyPropertyChanged("FuelConsumptionUnit");
				NotifyPropertyChanged("ShowUSGallonSelector");
			}
		}
	}

	[JsonIgnore]
	public bool UseLitersForVolume
	{
		get
		{
			if (!_UseLitersForVolume.HasValue)
			{
				_UseLitersForVolume = AppSettings.ad("UseLitersForVolume", UseL100ForFuel);
			}
			return _UseLitersForVolume.Value;
		}
		set
		{
			if (value != UseLitersForVolume)
			{
				AppSettings.z("UseLitersForVolume", value);
				_UseLitersForVolume = value;
				NotifyPropertyChanged("UseLitersForVolume");
				NotifyPropertyChanged("ShowUSGallonSelector");
			}
		}
	}

	[JsonIgnore]
	public bool ShowUSGallonSelector
	{
		get
		{
			if (FuelConsumptionUnit == FuelConsumptionUnits.MilesPerGallon || !UseLitersForVolume)
			{
				return true;
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool UseL100ForFuel
	{
		get
		{
			if (!_UseL100ForFuel.HasValue)
			{
				_UseL100ForFuel = AppSettings.ad("UseL100ForFuel", Use_km);
			}
			return _UseL100ForFuel.Value;
		}
		set
		{
			if (value != UseL100ForFuel)
			{
				AppSettings.z("UseL100ForFuel", value);
				_UseL100ForFuel = value;
				NotifyPropertyChanged("UseL100ForFuel");
			}
		}
	}

	[JsonIgnore]
	public bool UseHoursePower
	{
		get
		{
			if (!_UseHoursePower.HasValue)
			{
				_UseHoursePower = AppSettings.ad("UseHoursePower", def: true);
			}
			return _UseHoursePower.Value;
		}
		set
		{
			if (value != UseHoursePower)
			{
				AppSettings.z("UseHoursePower", value);
				_UseHoursePower = value;
				NotifyPropertyChanged("UseHoursePower");
			}
		}
	}

	[JsonIgnore]
	public bool UseNmForTorque
	{
		get
		{
			if (!_UseNmForTorque.HasValue)
			{
				_UseNmForTorque = AppSettings.ad("UseNmForTorque", def: true);
			}
			return _UseNmForTorque.Value;
		}
		set
		{
			if (value != UseNmForTorque)
			{
				AppSettings.z("UseNmForTorque", value);
				_UseNmForTorque = value;
				NotifyPropertyChanged("UseNmForTorque");
			}
		}
	}

	[JsonIgnore]
	public bool AccelerationUseG
	{
		get
		{
			if (!_AccelerationUseG.HasValue)
			{
				_AccelerationUseG = AppSettings.ad("AccelerationUseG", def: true);
			}
			return _AccelerationUseG.Value;
		}
		set
		{
			if (value != AccelerationUseG)
			{
				AppSettings.z("AccelerationUseG", value);
				_AccelerationUseG = value;
				NotifyPropertyChanged("AccelerationUseG");
			}
		}
	}

	[JsonIgnore]
	public bool Use_km
	{
		get
		{
			if (!_Use_km.HasValue)
			{
				_Use_km = AppSettings.ad("Use_km", def: true);
			}
			return _Use_km.Value;
		}
		set
		{
			if (value != Use_km)
			{
				AppSettings.z("Use_km", value);
				_Use_km = value;
				NotifyPropertyChanged("Use_km");
			}
		}
	}

	[JsonIgnore]
	public bool Pressure_use_kpa
	{
		get
		{
			if (!_Pressure_use_kpa.HasValue)
			{
				_Pressure_use_kpa = AppSettings.ad("Pressure_use_kpa", def: true);
			}
			return _Pressure_use_kpa.Value;
		}
		set
		{
			if (value != Pressure_use_kpa)
			{
				AppSettings.z("Pressure_use_kpa", value);
				_Pressure_use_kpa = value;
				NotifyPropertyChanged("Pressure_use_kpa");
			}
		}
	}

	[JsonIgnore]
	public bool Flow_use_grams_sec
	{
		get
		{
			if (!_Flow_use_grams_sec.HasValue)
			{
				_Flow_use_grams_sec = AppSettings.ad("Flow_use_grams_sec", def: true);
			}
			return _Flow_use_grams_sec.Value;
		}
		set
		{
			if (value != Flow_use_grams_sec)
			{
				AppSettings.z("Flow_use_grams_sec", value);
				_Flow_use_grams_sec = value;
				NotifyPropertyChanged("Flow_use_grams_sec");
			}
		}
	}

	[JsonIgnore]
	public bool Use_celcium
	{
		get
		{
			if (!_Use_celcium.HasValue)
			{
				_Use_celcium = AppSettings.ad("Use_celcium", def: true);
			}
			return _Use_celcium.Value;
		}
		set
		{
			if (value != Use_celcium)
			{
				AppSettings.z("Use_celcium", value);
				_Use_celcium = value;
				NotifyPropertyChanged("Use_celcium");
			}
		}
	}

	[JsonIgnore]
	public bool UseUSGallon
	{
		get
		{
			if (!_UseUSGallon.HasValue)
			{
				_UseUSGallon = AppSettings.ad("UseUSGallon", def: true);
			}
			return _UseUSGallon.Value;
		}
		set
		{
			if (value != UseUSGallon)
			{
				AppSettings.z("UseUSGallon", value);
				_UseUSGallon = value;
				NotifyPropertyChanged("UseUSGallon");
			}
		}
	}

	public bool ShowCodingAndService
	{
		get
		{
			if (!_ShowCodingAndService.HasValue)
			{
				_ShowCodingAndService = AppSettings.ad("ShowCodingAndService", def: true);
			}
			return _ShowCodingAndService.Value;
		}
		set
		{
			if (value != ShowCodingAndService)
			{
				AppSettings.z("ShowCodingAndService", value);
				_ShowCodingAndService = value;
				NotifyPropertyChanged("ShowCodingAndService");
			}
		}
	}

	public int AccelerationItems
	{
		get
		{
			if (!_AccelerationItems.HasValue)
			{
				_AccelerationItems = AppSettings.ad("AccelerationItems", 5);
			}
			return _AccelerationItems.Value;
		}
		set
		{
			if (value != AccelerationItems)
			{
				AppSettings.y("AccelerationItems", value);
				_AccelerationItems = value;
				NotifyPropertyChanged("AccelerationItems");
			}
		}
	}

	public bool SpeedPID2Bytes
	{
		get
		{
			if (!ShowExperimental)
			{
				return false;
			}
			if (!_SpeedPID2Bytes.HasValue)
			{
				_SpeedPID2Bytes = AppSettings.ad("SpeedPID2Bytes", def: false);
			}
			return _SpeedPID2Bytes.Value;
		}
		set
		{
			if (value != SpeedPID2Bytes)
			{
				AppSettings.z("SpeedPID2Bytes", value);
				_SpeedPID2Bytes = value;
				OBDRequestQueueOptimizer.RefreshOBD2Dictionary();
				NotifyPropertyChanged("SpeedPID2Bytes");
			}
		}
	}

	public bool KWPConcatResponseLines
	{
		get
		{
			if (!_KWPConcatResponseLines.HasValue)
			{
				_KWPConcatResponseLines = AppSettings.ad("KWPConcatResponseLines", def: false);
			}
			return _KWPConcatResponseLines.Value;
		}
		set
		{
			if (value != KWPConcatResponseLines)
			{
				AppSettings.z("KWPConcatResponseLines", value);
				_KWPConcatResponseLines = value;
				NotifyPropertyChanged("KWPConcatResponseLines");
			}
		}
	}

	public double CustomFuelAF
	{
		get
		{
			if (!_CustomFuelAF.HasValue)
			{
				_CustomFuelAF = AppSettings.ad("CustomFuelAF", 14.7);
			}
			return _CustomFuelAF.Value;
		}
		set
		{
			if (value != CustomFuelAF)
			{
				AppSettings.ab("CustomFuelAF", value);
				_CustomFuelAF = value;
				NotifyPropertyChanged("CustomFuelAF");
			}
		}
	}

	public double CustomFuelDensity
	{
		get
		{
			if (!_CustomFuelDensity.HasValue)
			{
				_CustomFuelDensity = AppSettings.ad("CustomFuelDensity", 0.73);
			}
			return _CustomFuelDensity.Value;
		}
		set
		{
			if (CustomFuelDensity != value)
			{
				AppSettings.ab("CustomFuelDensity", value);
				_CustomFuelDensity = value;
				NotifyPropertyChanged("CustomFuelDensity");
			}
		}
	}

	public bool FilterRPM300
	{
		get
		{
			if (!_FilterRPM300.HasValue)
			{
				_FilterRPM300 = AppSettings.ad("FilterRPM300", def: false);
			}
			return _FilterRPM300.Value;
		}
		set
		{
			if (value != FilterRPM300)
			{
				AppSettings.z("FilterRPM300", value);
				_FilterRPM300 = value;
				NotifyPropertyChanged("FilterRPM300");
			}
		}
	}

	public double SpeedCorrectionFactor
	{
		get
		{
			if (!_SpeedCorrectionFactor.HasValue)
			{
				try
				{
					_SpeedCorrectionFactor = AppSettings.ad("SpeedCorrectionFactor", 1.0);
				}
				catch
				{
					AppSettings.k("SpeedCorrectionFactor");
					_SpeedCorrectionFactor = 1.0;
				}
			}
			return _SpeedCorrectionFactor.Value;
		}
		set
		{
			if (value > 0.0 && value != _SpeedCorrectionFactor)
			{
				AppSettings.ab("SpeedCorrectionFactor", value);
				_SpeedCorrectionFactor = value;
				NotifyPropertyChanged("SpeedCorrectionFactor");
			}
		}
	}

	public bool IgnoreSupportedFlagForPIDs0166_0183
	{
		get
		{
			if (SelectedBrand == "Hyundai" || SelectedBrand == "Kia" || SelectedBrand == "Genesis")
			{
				return true;
			}
			if (!_IgnoreSupportedFlagForPIDs0166_0183.HasValue)
			{
				_IgnoreSupportedFlagForPIDs0166_0183 = AppSettings.ad("IgnoreSupportedFlagForPIDs0166_0183", def: false);
			}
			return _IgnoreSupportedFlagForPIDs0166_0183.Value;
		}
		set
		{
			if (value != IgnoreSupportedFlagForPIDs0166_0183)
			{
				AppSettings.z("IgnoreSupportedFlagForPIDs0166_0183", value);
				_IgnoreSupportedFlagForPIDs0166_0183 = value;
				NotifyPropertyChanged("IgnoreSupportedFlagForPIDs0166_0183");
			}
		}
	}

	public int BoostCalculationMethodIdx
	{
		get
		{
			return (int)BoostCalculationMethod;
		}
		set
		{
			BoostCalculationMethod = (BoostCalculationMethods)value;
		}
	}

	public BoostCalculationMethods BoostCalculationMethod
	{
		get
		{
			if (!_BoostCalculationMethod.HasValue)
			{
				_BoostCalculationMethod = (BoostCalculationMethods)AppSettings.ad("BoostCalculationMethod", 0);
			}
			return _BoostCalculationMethod.Value;
		}
		set
		{
			if (_BoostCalculationMethod != value)
			{
				AppSettings.y("BoostCalculationMethod", (int)value);
				_BoostCalculationMethod = value;
				NotifyPropertyChanged("BoostCalculationMethod");
				NotifyPropertyChanged("BoostCalculationMethodIdx");
				App.OBDReader.CurrentCarData.InitializeCalculatedPIDs();
				OBDHelper.RefreshPIDs();
			}
		}
	}

	public bool HideDTCWithUncomplitedTests
	{
		get
		{
			if (!_HideDTCWithUncomplitedTests.HasValue)
			{
				_HideDTCWithUncomplitedTests = AppSettings.ad("HideDTCWithUncomplitedTests", def: true);
			}
			return _HideDTCWithUncomplitedTests.Value;
		}
		set
		{
			if (value != HideDTCWithUncomplitedTests)
			{
				LifecycleLogger.LogFire("HideDTCWithUncomplitedTests", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SharedSettings.cs", 3711);
				AppSettings.z("HideDTCWithUncomplitedTests", value);
				_HideDTCWithUncomplitedTests = value;
				NotifyPropertyChanged("HideDTCWithUncomplitedTests");
			}
		}
	}

	public string SkipHeadersDTC
	{
		get
		{
			if (_SkipHeadersDTC == null)
			{
				_SkipHeadersDTC = AppSettings.ad("SkipHeadersDTC", "");
			}
			return _SkipHeadersDTC;
		}
		set
		{
			if (!(value == SkipHeadersDTC))
			{
				AppSettings.x("SkipHeadersDTC", value);
				_SkipHeadersDTC = value;
				NotifyPropertyChanged("SkipHeadersDTC");
			}
		}
	}

	public bool IsCalibrationStartTimeSet
	{
		get
		{
			if (CalibrationStartTime == DateTime.MinValue)
			{
				return false;
			}
			return true;
		}
	}

	public DateTime CalibrationStartTime
	{
		get
		{
			if (!_CalibrationStartTime.HasValue)
			{
				long ticks = AppSettings.ad("CalibrationStartTime", DateTime.MinValue.Ticks);
				_CalibrationStartTime = new DateTime(ticks);
			}
			return _CalibrationStartTime.Value;
		}
		set
		{
			AppSettings.ac("CalibrationStartTime", value.Ticks);
			_CalibrationStartTime = value;
			NotifyPropertyChanged("CalibrationStartTime");
			NotifyPropertyChanged("IsCalibrationStartTimeSet");
		}
	}

	public double CalibrationStartOdometer
	{
		get
		{
			if (!_CalibrationStartOdometer.HasValue)
			{
				_CalibrationStartOdometer = AppSettings.ad("CalibrationStartOdometer", 0.0);
			}
			return _CalibrationStartOdometer.Value;
		}
		set
		{
			if (value != CalibrationStartOdometer)
			{
				AppSettings.ab("CalibrationStartOdometer", value);
				_CalibrationStartOdometer = value;
				NotifyPropertyChanged("CalibrationStartOdometer");
			}
		}
	}

	public bool ZeroConsumptionWhenZero
	{
		get
		{
			if (!_ZeroConsumptionWhenZero.HasValue)
			{
				_ZeroConsumptionWhenZero = AppSettings.ad("ZeroConsumptionWhenZero", def: false);
			}
			return _ZeroConsumptionWhenZero.Value;
		}
		set
		{
			if (value != ZeroConsumptionWhenZero)
			{
				AppSettings.z("ZeroConsumptionWhenZero", value);
				_ZeroConsumptionWhenZero = value;
				NotifyPropertyChanged("ZeroConsumptionWhenZero");
			}
		}
	}

	public int ZeroConsumptionPIDId
	{
		get
		{
			if (!_ZeroConsumptionPIDId.HasValue)
			{
				_ZeroConsumptionPIDId = AppSettings.ad("ZeroConsumptionPIDId", -1);
			}
			return _ZeroConsumptionPIDId.Value;
		}
		set
		{
			if (!_ZeroConsumptionPIDId.HasValue || value != _ZeroConsumptionPIDId.Value)
			{
				AppSettings.y("ZeroConsumptionPIDId", value);
				_ZeroConsumptionPIDId = value;
				NotifyPropertyChanged("ZeroConsumptionPIDId");
			}
		}
	}

	[JsonIgnore]
	public List<PID> ZeroConsumptionPIDCollection
	{
		get
		{
			if (_ZeroConsumptionPIDCollection == null)
			{
				List<PID> list = new List<PID>();
				list.Add(PID.Empty);
				if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
				{
					list.AddRange(LiveDataPIDModel.PIDCollection.Where((PID pID) => !(pID is CustomPID) && pID is IPIDFloatValue && ((pID as IPIDFloatValue).Units == UnitsHelper.Units.None || (pID as IPIDFloatValue).Units == UnitsHelper.Units.percent)));
				}
				else
				{
					list.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => pID is IPIDFloatValue && ((pID as IPIDFloatValue).Units == UnitsHelper.Units.None || (pID as IPIDFloatValue).Units == UnitsHelper.Units.percent)).ToArray());
				}
				list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Units == UnitsHelper.Units.None || customPID.Units == UnitsHelper.Units.percent));
				list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Units == UnitsHelper.Units.None || customPID.Units == UnitsHelper.Units.percent));
				list.RemoveAll((PID pID) => pID is PID_EconomizerFSSandThrottlePosition);
				_ZeroConsumptionPIDCollection = list;
			}
			return _ZeroConsumptionPIDCollection;
		}
		set
		{
			_ZeroConsumptionPIDCollection = value;
		}
	}

	public bool UseCustomPIDForZeroConsumption
	{
		get
		{
			if (!_UseCustomPIDForZeroConsumption.HasValue)
			{
				_UseCustomPIDForZeroConsumption = AppSettings.ad("UseCustomPIDForZeroConsumption", def: false);
			}
			return _UseCustomPIDForZeroConsumption.Value;
		}
		set
		{
			if (value != UseCustomPIDForZeroConsumption)
			{
				AppSettings.z("UseCustomPIDForZeroConsumption", value);
				_UseCustomPIDForZeroConsumption = value;
				NotifyPropertyChanged("UseCustomPIDForZeroConsumption");
			}
		}
	}

	public decimal FuelPriceForLitre
	{
		get
		{
			if (!_FuelPriceForLitre.HasValue)
			{
				_FuelPriceForLitre = AppSettings.ad("FuelPriceForLitre", 1.01m);
			}
			return _FuelPriceForLitre.Value;
		}
		set
		{
			if (!(value == FuelPriceForLitre))
			{
				AppSettings.aa("FuelPriceForLitre", value);
				_FuelPriceForLitre = value;
				NotifyPropertyChanged("FuelPriceForLitre");
			}
		}
	}

	public decimal EnergyPricePerkWh
	{
		get
		{
			if (!_EnergyPricePerkWh.HasValue)
			{
				_EnergyPricePerkWh = AppSettings.ad("EnergyPricePerkWh", 1.01m);
			}
			return _EnergyPricePerkWh.Value;
		}
		set
		{
			AppSettings.aa("EnergyPricePerkWh", value);
			_EnergyPricePerkWh = value;
			NotifyPropertyChanged("EnergyPricePerkWh");
		}
	}

	[JsonIgnore]
	public string Currency
	{
		get
		{
			if (_Currency == null)
			{
				_Currency = AppSettings.ad("Currency", "$");
			}
			return _Currency;
		}
		set
		{
			if (!(value == Currency))
			{
				AppSettings.x("Currency", value);
				_Currency = value;
				NotifyPropertyChanged("Currency");
			}
		}
	}

	[JsonIgnore]
	public bool FilterWrongAFValues
	{
		get
		{
			if (!_FilterWrongAFValues.HasValue)
			{
				_FilterWrongAFValues = AppSettings.ad("FilterWrongAFValues", def: true);
			}
			return _FilterWrongAFValues.Value;
		}
		set
		{
			if (value != FilterWrongAFValues)
			{
				AppSettings.z("FilterWrongAFValues", value);
				_FilterWrongAFValues = value;
				NotifyPropertyChanged("FilterWrongAFValues");
			}
		}
	}

	[JsonIgnore]
	public bool AlwaysRecordFuelConsumption
	{
		get
		{
			if (!_AlwaysRecordFuelConsumption.HasValue)
			{
				_AlwaysRecordFuelConsumption = AppSettings.ad("AlwaysRecordFuelConsumption", def: false);
			}
			return _AlwaysRecordFuelConsumption.Value;
		}
		set
		{
			if (value != AlwaysRecordFuelConsumption)
			{
				AppSettings.z("AlwaysRecordFuelConsumption", value);
				if (_AlwaysRecordFuelConsumption != value)
				{
					_AlwaysRecordFuelConsumption = value;
					NotifyPropertyChanged("AlwaysRecordFuelConsumption");
				}
			}
		}
	}

	public int MergeDriveCyclesTime
	{
		get
		{
			if (!_MergeDriveCyclesTime.HasValue)
			{
				_MergeDriveCyclesTime = AppSettings.ad("MergeDriveCyclesTime", 20);
			}
			return _MergeDriveCyclesTime.Value;
		}
		set
		{
			if (value != MergeDriveCyclesTime)
			{
				AppSettings.y("MergeDriveCyclesTime", value);
				_MergeDriveCyclesTime = value;
				NotifyPropertyChanged("MergeDriveCyclesTime");
			}
		}
	}

	[JsonIgnore]
	public List<PID> InjectorPIDCollection
	{
		get
		{
			List<PID> list = new List<PID>();
			list.Add(App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 122));
			list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Units == UnitsHelper.Units.ms));
			list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Units == UnitsHelper.Units.ms));
			if (Current.ProtocolNumber == 11)
			{
				App.OBDReader.CurrentCarData.AddOrRemoveNissanConsultPIDsV2(NissanProtocolEnabled: true);
				list.AddRange(App.OBDReader.CurrentCarData.NissanConsultPIDs.Where((PID pID) => pID is IPIDFloatValue && (pID as IPIDFloatValue).Units == UnitsHelper.Units.ms));
			}
			return list;
		}
	}

	[JsonIgnore]
	public double CurbWeight
	{
		get
		{
			if (!_CurbWeight.HasValue)
			{
				_CurbWeight = AppSettings.ad("CurbWeight", 1300);
			}
			return _CurbWeight.Value;
		}
		set
		{
			if (value != CurbWeight)
			{
				AppSettings.ab("CurbWeight", value);
				_CurbWeight = value;
				NotifyPropertyChanged("CurbWeight");
			}
		}
	}

	[JsonIgnore]
	public double PassengersWeight
	{
		get
		{
			if (!_PassengersWeight.HasValue)
			{
				_PassengersWeight = AppSettings.ad("PassengersWeight", 0);
			}
			return _PassengersWeight.Value;
		}
		set
		{
			if (value != PassengersWeight)
			{
				AppSettings.ab("PassengersWeight", value);
				_PassengersWeight = value;
				NotifyPropertyChanged("PassengersWeight");
			}
		}
	}

	[JsonIgnore]
	public double AdditionalWeight
	{
		get
		{
			if (!_AdditionalWeight.HasValue)
			{
				_AdditionalWeight = AppSettings.ad("AdditionalWeight", 0);
			}
			return _AdditionalWeight.Value;
		}
		set
		{
			if (value != AdditionalWeight)
			{
				AppSettings.ab("AdditionalWeight", value);
				_AdditionalWeight = value;
				NotifyPropertyChanged("AdditionalWeight");
			}
		}
	}

	[JsonIgnore]
	public double DragCoefficient
	{
		get
		{
			if (!_DragCoefficient.HasValue)
			{
				_DragCoefficient = AppSettings.ad("DragCoefficient", 0.35);
			}
			return _DragCoefficient.Value;
		}
		set
		{
			if (value != DragCoefficient)
			{
				AppSettings.ab("DragCoefficient", value);
				_DragCoefficient = value;
				NotifyPropertyChanged("DragCoefficient");
			}
		}
	}

	[JsonIgnore]
	public double DragArea
	{
		get
		{
			if (!_DragArea.HasValue)
			{
				_DragArea = AppSettings.ad("DragArea", 2);
			}
			return _DragArea.Value;
		}
		set
		{
			if (value != DragArea)
			{
				AppSettings.ab("DragArea", value);
				_DragArea = value;
				NotifyPropertyChanged("DragArea");
			}
		}
	}

	[JsonIgnore]
	public double TireResistance
	{
		get
		{
			if (!_TireResistance.HasValue)
			{
				_TireResistance = AppSettings.ad("TireResistance", 0.012);
			}
			return _TireResistance.Value;
		}
		set
		{
			if (value != TireResistance)
			{
				AppSettings.ab("TireResistance", value);
				_TireResistance = value;
				NotifyPropertyChanged("TireResistance");
			}
		}
	}

	[JsonIgnore]
	public double AmbientTemperature
	{
		get
		{
			if (!_AmbientTemperature.HasValue)
			{
				_AmbientTemperature = AppSettings.ad("AmbientTemperature", 20);
			}
			return _AmbientTemperature.Value;
		}
		set
		{
			if (value != AmbientTemperature)
			{
				AppSettings.ab("AmbientTemperature", value);
				_AmbientTemperature = value;
				NotifyPropertyChanged("AmbientTemperature");
			}
		}
	}

	[JsonIgnore]
	public double BarometricPressure
	{
		get
		{
			if (!_BarometricPressure.HasValue)
			{
				_BarometricPressure = AppSettings.ad("BarometricPressure", 101.325);
			}
			return _BarometricPressure.Value;
		}
		set
		{
			if (value != BarometricPressure)
			{
				AppSettings.ab("BarometricPressure", value);
				_BarometricPressure = value;
				NotifyPropertyChanged("BarometricPressure");
			}
		}
	}

	[JsonIgnore]
	public double FuelInTankVolume
	{
		get
		{
			if (!_FuelInTankVolume.HasValue)
			{
				_FuelInTankVolume = AppSettings.ad("FuelInTankVolume", 100.0);
			}
			return _FuelInTankVolume.Value;
		}
		set
		{
			if (value != FuelInTankVolume)
			{
				AppSettings.ab("FuelInTankVolume", value);
				_FuelInTankVolume = value;
				NotifyPropertyChanged("FuelInTankVolume");
			}
		}
	}

	[JsonIgnore]
	public double DriverWeight
	{
		get
		{
			if (!_DriverWeight.HasValue)
			{
				_DriverWeight = AppSettings.ad("DriverWeight", 70);
			}
			return _DriverWeight.Value;
		}
		set
		{
			if (value != DriverWeight)
			{
				AppSettings.ab("DriverWeight", value);
				_DriverWeight = value;
				NotifyPropertyChanged("DriverWeight");
			}
		}
	}

	[JsonIgnore]
	public bool ShowAirFuelBasedOnStoichiometric
	{
		get
		{
			if (!_ShowAirFuelBasedOnStoichiometric.HasValue)
			{
				_ShowAirFuelBasedOnStoichiometric = AppSettings.ad("ShowAirFuelBasedOnStoichiometric", def: true);
			}
			return _ShowAirFuelBasedOnStoichiometric.Value;
		}
		set
		{
			if (value != ShowAirFuelBasedOnStoichiometric)
			{
				AppSettings.z("ShowAirFuelBasedOnStoichiometric", value);
				_ShowAirFuelBasedOnStoichiometric = value;
				NotifyPropertyChanged("ShowAirFuelBasedOnStoichiometric");
			}
		}
	}

	public double InjectorFlow
	{
		get
		{
			if (!_InjectorFlow.HasValue)
			{
				_InjectorFlow = AppSettings.ad("InjectorFlow", 250.0);
			}
			return _InjectorFlow.Value;
		}
		set
		{
			if (value != InjectorFlow)
			{
				AppSettings.ab("InjectorFlow", value);
				_InjectorFlow = value;
				NotifyPropertyChanged("InjectorFlow");
			}
		}
	}

	public double FuelFlowCorrectionFactor
	{
		get
		{
			if (!_FuelFlowCorrectionFactor.HasValue)
			{
				_FuelFlowCorrectionFactor = AppSettings.ad("FuelFlowCorrectionFactor", 1.0);
			}
			return _FuelFlowCorrectionFactor.Value;
		}
		set
		{
			if (value != FuelFlowCorrectionFactor)
			{
				AppSettings.ab("FuelFlowCorrectionFactor", value);
				_FuelFlowCorrectionFactor = value;
				NotifyPropertyChanged("FuelFlowCorrectionFactor");
			}
		}
	}

	public int InjectorPid
	{
		get
		{
			if (!_InjectorPid.HasValue)
			{
				_InjectorPid = AppSettings.ad("InjectorPid", 122);
			}
			return _InjectorPid.Value;
		}
		set
		{
			if (value != InjectorPid)
			{
				AppSettings.y("InjectorPid", value);
				_InjectorPid = value;
				NotifyPropertyChanged("InjectorPid");
			}
		}
	}

	public int FuelFlowCalculationSchemeIdx
	{
		get
		{
			return (int)FuelFlowCalculationScheme;
		}
		set
		{
			FuelFlowCalculationScheme = (FuelFlowCalculationSchemes)value;
		}
	}

	public bool FuelFlowUseFixedAFR
	{
		get
		{
			if (!_FuelFlowUseFixedAFR.HasValue)
			{
				_FuelFlowUseFixedAFR = AppSettings.ad("FuelFlowUseFixedAFR", def: false);
			}
			return _FuelFlowUseFixedAFR.Value;
		}
		set
		{
			if (value != FuelFlowUseFixedAFR)
			{
				AppSettings.z("FuelFlowUseFixedAFR", value);
				_FuelFlowUseFixedAFR = value;
				NotifyPropertyChanged("FuelFlowUseFixedAFR");
			}
		}
	}

	public FuelFlowCalculationSchemes FuelFlowCalculationScheme
	{
		get
		{
			if (!_FuelFlowCalculationScheme.HasValue)
			{
				_FuelFlowCalculationScheme = (FuelFlowCalculationSchemes)AppSettings.ad("FuelFlowCalculationScheme", 0);
			}
			return _FuelFlowCalculationScheme.Value;
		}
		set
		{
			if (_FuelFlowCalculationScheme != value)
			{
				AppSettings.y("FuelFlowCalculationScheme", (int)value);
				_FuelFlowCalculationScheme = value;
				NotifyPropertyChanged("FuelFlowCalculationScheme");
				App.OBDReader.CurrentCarData.InitializeCalculatedPIDs();
				OBDHelper.RefreshPIDs();
				NotifyPropertyChanged("FuelFlowCalculationScheme");
				NotifyPropertyChanged("FuelFlowCalculationSchemeIdx");
			}
		}
	}

	public bool UseRPMFix
	{
		get
		{
			if (!ShowExperimental)
			{
				return false;
			}
			if (!_UseRPMFix.HasValue)
			{
				try
				{
					_UseRPMFix = AppSettings.ad("UseRPMFix", def: false);
				}
				catch
				{
					_UseRPMFix = false;
				}
			}
			return _UseRPMFix.Value;
		}
		set
		{
			if (value != UseRPMFix)
			{
				AppSettings.z("UseRPMFix", value);
				_UseRPMFix = value;
				NotifyPropertyChanged("UseRPMFix");
			}
		}
	}

	public double FuelTankCapacity
	{
		get
		{
			if (!_FuelTankCapacity.HasValue)
			{
				_FuelTankCapacity = AppSettings.ad("FuelTankCapacity", 50.0);
			}
			return _FuelTankCapacity.Value;
		}
		set
		{
			if (value != FuelTankCapacity)
			{
				AppSettings.ab("FuelTankCapacity", value);
				_FuelTankCapacity = value;
				NotifyPropertyChanged("FuelTankCapacity");
			}
		}
	}

	public int VE1000
	{
		get
		{
			if (!_VE1000.HasValue)
			{
				_VE1000 = AppSettings.ad("VE1000", 70);
			}
			return _VE1000.Value;
		}
		set
		{
			if (value != VE1000)
			{
				AppSettings.y("VE1000", value);
				_VE1000 = value;
				NotifyPropertyChanged("VE1000");
			}
		}
	}

	public int VE2000
	{
		get
		{
			if (!_VE2000.HasValue)
			{
				_VE2000 = AppSettings.ad("VE2000", 75);
			}
			return _VE2000.Value;
		}
		set
		{
			if (value != VE2000)
			{
				AppSettings.y("VE2000", value);
				_VE2000 = value;
				NotifyPropertyChanged("VE2000");
			}
		}
	}

	public int VE3000
	{
		get
		{
			if (!_VE3000.HasValue)
			{
				_VE3000 = AppSettings.ad("VE3000", 80);
			}
			return _VE3000.Value;
		}
		set
		{
			if (value != VE3000)
			{
				AppSettings.y("VE3000", value);
				_VE3000 = value;
				NotifyPropertyChanged("VE3000");
			}
		}
	}

	public int VE4000
	{
		get
		{
			if (!_VE4000.HasValue)
			{
				_VE4000 = AppSettings.ad("VE4000", 85);
			}
			return _VE4000.Value;
		}
		set
		{
			if (value != VE4000)
			{
				AppSettings.y("VE4000", value);
				_VE4000 = value;
				NotifyPropertyChanged("VE4000");
			}
		}
	}

	public int VE5000
	{
		get
		{
			if (!_VE5000.HasValue)
			{
				_VE5000 = AppSettings.ad("VE5000", 85);
			}
			return _VE5000.Value;
		}
		set
		{
			if (value != VE5000)
			{
				AppSettings.y("VE5000", value);
				_VE5000 = value;
				NotifyPropertyChanged("VE5000");
			}
		}
	}

	public int VE6000
	{
		get
		{
			if (!_VE6000.HasValue)
			{
				_VE6000 = AppSettings.ad("VE6000", 85);
			}
			return _VE6000.Value;
		}
		set
		{
			if (value != VE6000)
			{
				AppSettings.y("VE6000", value);
				_VE6000 = value;
				NotifyPropertyChanged("VE6000");
			}
		}
	}

	public int VE7000
	{
		get
		{
			if (!_VE7000.HasValue)
			{
				_VE7000 = AppSettings.ad("VE7000", 80);
			}
			return _VE7000.Value;
		}
		set
		{
			if (value != VE7000)
			{
				AppSettings.y("VE7000", value);
				_VE7000 = value;
				NotifyPropertyChanged("VE7000");
			}
		}
	}

	public int VE8000
	{
		get
		{
			if (!_VE8000.HasValue)
			{
				_VE8000 = AppSettings.ad("VE8000", 75);
			}
			return _VE8000.Value;
		}
		set
		{
			if (value != VE8000)
			{
				AppSettings.y("VE8000", value);
				_VE8000 = value;
				NotifyPropertyChanged("VE8000");
			}
		}
	}

	public int EngineCylinders
	{
		get
		{
			if (!_EngineCylinders.HasValue)
			{
				_EngineCylinders = AppSettings.ad("EngineCylinders", 4);
			}
			return _EngineCylinders.Value;
		}
		set
		{
			if (value != EngineCylinders)
			{
				AppSettings.y("EngineCylinders", value);
				_EngineCylinders = value;
				NotifyPropertyChanged("EngineCylinders");
			}
		}
	}

	public int FuelTypeIdx
	{
		get
		{
			return (int)FuelType;
		}
		set
		{
			FuelType = (FuelTypes)value;
		}
	}

	public FuelTypes FuelType
	{
		get
		{
			if (!_FuelType.HasValue)
			{
				int value = AppSettings.ad("FuelType", 0);
				_FuelType = (FuelTypes)value;
			}
			return _FuelType.Value;
		}
		set
		{
			if (value != _FuelType && value == FuelTypes.EvNoFuel)
			{
				UseHoursePower = false;
			}
			AppSettings.y("FuelType", (int)value);
			_FuelType = value;
			NotifyPropertyChanged("FuelType");
			NotifyPropertyChanged("FuelTypeIdx");
		}
	}

	public double EngineDisplacement
	{
		get
		{
			if (!_EngineDisplacement.HasValue)
			{
				_EngineDisplacement = AppSettings.ad("EngineDisplacement", 1.6);
				_EngineDisplacement = Math.Round(_EngineDisplacement.Value, 1);
			}
			return _EngineDisplacement.Value;
		}
		set
		{
			value = Math.Round(value, 1);
			if (value != EngineDisplacement)
			{
				AppSettings.ab("EngineDisplacement", value);
				_EngineDisplacement = value;
				NotifyPropertyChanged("EngineDisplacement");
			}
		}
	}

	public bool DetectZeroFuelConsumption
	{
		get
		{
			if (!_DetectZeroFuelConsumption.HasValue)
			{
				_DetectZeroFuelConsumption = AppSettings.ad("DetectZeroFuelConsumption", def: true);
			}
			return _DetectZeroFuelConsumption.Value;
		}
		set
		{
			if (value != DetectZeroFuelConsumption)
			{
				AppSettings.z("DetectZeroFuelConsumption", value);
				_DetectZeroFuelConsumption = value;
				NotifyPropertyChanged("DetectZeroFuelConsumption");
			}
		}
	}

	[JsonIgnore]
	public string MainPageButtonsConfiguration
	{
		get
		{
			return AppSettings.ad("MainPageButtonsConfiguration", "");
		}
		set
		{
			AppSettings.x("MainPageButtonsConfiguration", value);
			NotifyPropertyChanged("MainPageButtonsConfiguration");
		}
	}

	public bool AndroidChartRenderingSafeMode
	{
		get
		{
			if (OperatingSystem.IsAndroid())
			{
				if (!_AndroidChartRenderingSafeMode.HasValue)
				{
					bool def = false;
					if (PlatformHelper.IsPlatformVersionNewerOrEqual(33, 0))
					{
						def = true;
					}
					_AndroidChartRenderingSafeMode = AppSettings.ad("AndroidChartRenderingSafeMode", def);
				}
				return _AndroidChartRenderingSafeMode.Value;
			}
			return false;
		}
		set
		{
			if (value != AndroidChartRenderingSafeMode)
			{
				AppSettings.z("AndroidChartRenderingSafeMode", value);
				_AndroidChartRenderingSafeMode = value;
				NotifyPropertyChanged("AndroidChartRenderingSafeMode");
			}
		}
	}

	public bool DarkMode
	{
		get
		{
			if (!_DarkMode.HasValue)
			{
				_DarkMode = AppSettings.ad("DarkMode", def: false);
			}
			return _DarkMode.Value;
		}
		set
		{
		}
	}

	public AppTheme InterfaceTheme
	{
		get
		{
			if (!_InterfaceTheme.HasValue)
			{
				_InterfaceTheme = (AppTheme)AppSettings.ad("InterfaceTheme", 0);
			}
			return _InterfaceTheme.Value;
		}
		set
		{
			if (value != InterfaceTheme)
			{
				AppSettings.y("InterfaceTheme", (int)value);
				_InterfaceTheme = value;
				NotifyPropertyChanged("InterfaceTheme");
				if (Application.Current != null)
				{
					Application.Current.UserAppTheme = value;
				}
			}
		}
	}

	public bool AutomaticallySwitchTheme
	{
		get
		{
			if (!AutomaticallySwitchThemeAvailable)
			{
				return false;
			}
			if (!_AutomaticallySwitchTheme.HasValue)
			{
				_AutomaticallySwitchTheme = AppSettings.ad("AutomaticallySwitchTheme", def: true);
			}
			return _AutomaticallySwitchTheme.Value;
		}
		set
		{
			if (value != AutomaticallySwitchTheme)
			{
				AppSettings.z("AutomaticallySwitchTheme", value);
				_AutomaticallySwitchTheme = value;
				NotifyPropertyChanged("AutomaticallySwitchTheme");
			}
		}
	}

	public bool AutomaticallySwitchThemeAvailable
	{
		get
		{
			if (OperatingSystem.IsAndroid())
			{
				if (PlatformHelper.IsPlatformVersionNewerOrEqual(29, 0))
				{
					return true;
				}
				return false;
			}
			if (OperatingSystem.IsIOS())
			{
				if (PlatformHelper.IsPlatformVersionNewerOrEqual(13, 0))
				{
					return true;
				}
				return false;
			}
			throw new NotImplementedException("SharedSettings->AutomaticallySwitchThemeAvailable->UnknownPlatform=" + Device.RuntimePlatform);
		}
	}

	public bool AndroidRecolorNavBar
	{
		get
		{
			if (!_AndroidRecolorNavBar.HasValue)
			{
				_AndroidRecolorNavBar = AppSettings.ad("AndroidRecolorNavBar", def: false);
			}
			return _AndroidRecolorNavBar.Value;
		}
		set
		{
			if (value != AndroidRecolorNavBar)
			{
				AppSettings.z("AndroidRecolorNavBar", value);
				_AndroidRecolorNavBar = value;
				NotifyPropertyChanged("AndroidRecolorNavBar");
			}
		}
	}

	public bool AndroidUseFullscreen
	{
		get
		{
			if (!_AndroidUseFullscreen.HasValue)
			{
				_AndroidUseFullscreen = AppSettings.ad("AndroidUseFullscreen", def: true);
			}
			return _AndroidUseFullscreen.Value;
		}
		set
		{
			if (value != AndroidUseFullscreen)
			{
				AppSettings.z("AndroidUseFullscreen", value);
				_AndroidUseFullscreen = value;
				NotifyPropertyChanged("AndroidUseFullscreen");
			}
		}
	}

	[JsonIgnore]
	public int ChartsView
	{
		get
		{
			if (!_ChartsView.HasValue)
			{
				_ChartsView = AppSettings.ad("ChartsView", 0);
			}
			return _ChartsView.Value;
		}
		set
		{
			if (value != ChartsView)
			{
				AppSettings.y("ChartsView", value);
				_ChartsView = value;
				NotifyPropertyChanged("ChartsView");
			}
		}
	}

	[JsonIgnore]
	public bool MultiChartPauseHidden
	{
		get
		{
			if (!_MultiChartPauseHidden.HasValue)
			{
				_MultiChartPauseHidden = AppSettings.ad("MultiChartPauseHidden", def: true);
			}
			return _MultiChartPauseHidden.Value;
		}
		set
		{
			if (value != MultiChartPauseHidden)
			{
				AppSettings.z("MultiChartPauseHidden", value);
				_MultiChartPauseHidden = value;
				NotifyPropertyChanged("MultiChartPauseHidden");
			}
		}
	}

	[JsonIgnore]
	public string MultiPidsSelected
	{
		get
		{
			if (_MultiPidsSelected == null)
			{
				_MultiPidsSelected = AppSettings.ad("MultiPidsSelected", "");
			}
			return _MultiPidsSelected;
		}
		set
		{
			if (!(value == MultiPidsSelected))
			{
				AppSettings.x("MultiPidsSelected", value);
				_MultiPidsSelected = value;
				NotifyPropertyChanged("MultiPidsSelected");
			}
		}
	}

	[JsonIgnore]
	public PIDSortingModes PIDSortingMode
	{
		get
		{
			if (!_PIDSortingMode.HasValue)
			{
				_PIDSortingMode = (PIDSortingModes)AppSettings.ad("PIDSortingMode", 0);
			}
			return _PIDSortingMode.Value;
		}
		set
		{
			if (value != PIDSortingMode)
			{
				AppSettings.y("PIDSortingMode", (int)value);
				_PIDSortingMode = value;
				NotifyPropertyChanged("PIDSortingMode");
			}
		}
	}

	[JsonIgnore]
	public bool ShowPing
	{
		get
		{
			if (!_ShowPing.HasValue)
			{
				_ShowPing = AppSettings.ad("ShowPing", def: false);
			}
			return _ShowPing.Value;
		}
		set
		{
			if (value != ShowPing)
			{
				AppSettings.z("ShowPing", value);
				_ShowPing = value;
				NotifyPropertyChanged("ShowPing");
			}
		}
	}

	[JsonIgnore]
	public bool RecordData
	{
		get
		{
			if (!_RecordData.HasValue)
			{
				_RecordData = AppSettings.ad("RecordData", def: true);
			}
			return _RecordData.Value;
		}
		set
		{
			if (value != RecordData)
			{
				AppSettings.z("RecordData", value);
				_RecordData = value;
				NotifyPropertyChanged("RecordData");
			}
		}
	}

	[JsonIgnore]
	public bool LanguageChanged
	{
		get
		{
			if (_LanguageChanged && originalLanguage != Language)
			{
				return true;
			}
			return false;
		}
		set
		{
			_LanguageChanged = value;
			NotifyPropertyChanged("LanguageChanged");
		}
	}

	[JsonIgnore]
	public int Language
	{
		get
		{
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				return 2;
			}
			if (!_Language.HasValue)
			{
				int num = AppSettings.ad("Language", 0);
				int value = (LanguageCatalog.IsKnownId(num) ? num : 0);
				_Language = value;
				originalLanguage = value;
			}
			return _Language.Value;
		}
		set
		{
			if (PlatformHelper.AppMarket != Markets.RUS)
			{
				int num = (LanguageCatalog.IsKnownId(value) ? value : 0);
				if (Language != num)
				{
					_Language = num;
					AppSettings.y("Language", num);
					NotifyPropertyChanged("Language");
					App.SetLanguageById(num);
				}
			}
		}
	}

	[JsonIgnore]
	public int LiveDataShowTime
	{
		get
		{
			if (!_LiveDataShowTime.HasValue)
			{
				_LiveDataShowTime = AppSettings.ad("LiveDataShowTime", 15);
			}
			return _LiveDataShowTime.Value;
		}
		set
		{
			if (value != LiveDataShowTime)
			{
				AppSettings.y("LiveDataShowTime", value);
				_LiveDataShowTime = value;
				NotifyPropertyChanged("LiveDataShowTime");
			}
		}
	}

	[JsonIgnore]
	public bool ChartShowAverageValue
	{
		get
		{
			if (!_ChartShowAverageValue.HasValue)
			{
				_ChartShowAverageValue = AppSettings.ad("ChartShowAverageValue", def: false);
			}
			return _ChartShowAverageValue.Value;
		}
		set
		{
			if (value != ChartShowAverageValue)
			{
				AppSettings.z("ChartShowAverageValue", value);
				_ChartShowAverageValue = value;
				NotifyPropertyChanged("ChartShowAverageValue");
			}
		}
	}

	[JsonIgnore]
	public bool SetChartMinMaxOnlyVisibleArea
	{
		get
		{
			if (!_SetChartMinMaxOnlyVisibleArea.HasValue)
			{
				_SetChartMinMaxOnlyVisibleArea = AppSettings.ad("SetChartMinMaxOnlyVisibleArea", def: true);
			}
			return _SetChartMinMaxOnlyVisibleArea.Value;
		}
		set
		{
			if (value != SetChartMinMaxOnlyVisibleArea)
			{
				AppSettings.z("SetChartMinMaxOnlyVisibleArea", value);
				_SetChartMinMaxOnlyVisibleArea = value;
				NotifyPropertyChanged("SetChartMinMaxOnlyVisibleArea");
			}
		}
	}

	public bool ShowMinMaxValues
	{
		get
		{
			if (!_ShowMinMaxValues.HasValue)
			{
				_ShowMinMaxValues = AppSettings.ad("ShowMinMaxValues", def: false);
			}
			return _ShowMinMaxValues.Value;
		}
		set
		{
			if (value != ShowMinMaxValues)
			{
				AppSettings.z("ShowMinMaxValues", value);
				_ShowMinMaxValues = value;
				NotifyPropertyChanged("ShowMinMaxValues");
			}
		}
	}

	[JsonIgnore]
	public int ChartsVisible
	{
		get
		{
			if (!_ChartsVisible.HasValue)
			{
				_ChartsVisible = AppSettings.ad("ChartsVisible", 1);
			}
			return _ChartsVisible.Value;
		}
		set
		{
			if (value != ChartsVisible)
			{
				AppSettings.y("ChartsVisible", value);
				_ChartsVisible = value;
				NotifyPropertyChanged("ChartsVisible");
			}
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId0
	{
		get
		{
			if (!_LiveDataPIDId0.HasValue)
			{
				_LiveDataPIDId0 = AppSettings.ad("LiveDataPIDId0", 0);
				if (_LiveDataPIDId0 == 544)
				{
					_LiveDataPIDId0 = 231;
				}
				else if (_LiveDataPIDId0 == 545)
				{
					_LiveDataPIDId0 = 234;
				}
			}
			return _LiveDataPIDId0.Value;
		}
		set
		{
			if (value != LiveDataPIDId0)
			{
				AppSettings.y("LiveDataPIDId0", value);
				_LiveDataPIDId0 = value;
				NotifyPropertyChanged("LiveDataPIDId0");
			}
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId1
	{
		get
		{
			if (!_LiveDataPIDId1.HasValue)
			{
				_LiveDataPIDId1 = AppSettings.ad("LiveDataPIDId1", 0);
				if (_LiveDataPIDId1 == 544)
				{
					_LiveDataPIDId1 = 231;
				}
				else if (_LiveDataPIDId1 == 545)
				{
					_LiveDataPIDId1 = 234;
				}
			}
			return _LiveDataPIDId1.Value;
		}
		set
		{
			if (value != LiveDataPIDId1)
			{
				AppSettings.y("LiveDataPIDId1", value);
				_LiveDataPIDId1 = value;
				NotifyPropertyChanged("LiveDataPIDId1");
			}
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId2
	{
		get
		{
			if (!_LiveDataPIDId2.HasValue)
			{
				_LiveDataPIDId2 = AppSettings.ad("LiveDataPIDId2", 0);
				if (_LiveDataPIDId2 == 544)
				{
					_LiveDataPIDId2 = 231;
				}
				else if (_LiveDataPIDId2 == 545)
				{
					_LiveDataPIDId2 = 234;
				}
			}
			return _LiveDataPIDId2.Value;
		}
		set
		{
			if (value != LiveDataPIDId2)
			{
				AppSettings.y("LiveDataPIDId2", value);
				_LiveDataPIDId2 = value;
				NotifyPropertyChanged("LiveDataPIDId2");
			}
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId3
	{
		get
		{
			if (!_LiveDataPIDId3.HasValue)
			{
				_LiveDataPIDId3 = AppSettings.ad("LiveDataPIDId3", 0);
				if (_LiveDataPIDId3 == 544)
				{
					_LiveDataPIDId3 = 231;
				}
				else if (_LiveDataPIDId3 == 545)
				{
					_LiveDataPIDId3 = 234;
				}
			}
			return _LiveDataPIDId3.Value;
		}
		set
		{
			if (value != LiveDataPIDId3)
			{
				AppSettings.y("LiveDataPIDId3", value);
				_LiveDataPIDId3 = value;
				NotifyPropertyChanged("LiveDataPIDId3");
			}
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId0_DoubleFormat
	{
		get
		{
			if (!_LiveDataPIDId0_DoubleFormat.HasValue)
			{
				_LiveDataPIDId0_DoubleFormat = AppSettings.ad("LiveDataPIDId0_DoubleFormat", 2);
			}
			return _LiveDataPIDId0_DoubleFormat.Value;
		}
		set
		{
			AppSettings.y("LiveDataPIDId0_DoubleFormat", value);
			_LiveDataPIDId0_DoubleFormat = value;
			NotifyPropertyChanged("LiveDataPIDId0_DoubleFormat");
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId1_DoubleFormat
	{
		get
		{
			if (!_LiveDataPIDId1_DoubleFormat.HasValue)
			{
				_LiveDataPIDId1_DoubleFormat = AppSettings.ad("LiveDataPIDId1_DoubleFormat", 2);
			}
			return _LiveDataPIDId1_DoubleFormat.Value;
		}
		set
		{
			AppSettings.y("LiveDataPIDId1_DoubleFormat", value);
			_LiveDataPIDId1_DoubleFormat = value;
			NotifyPropertyChanged("LiveDataPIDId1_DoubleFormat");
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId2_DoubleFormat
	{
		get
		{
			if (!_LiveDataPIDId2_DoubleFormat.HasValue)
			{
				_LiveDataPIDId2_DoubleFormat = AppSettings.ad("LiveDataPIDId2_DoubleFormat", 2);
			}
			return _LiveDataPIDId2_DoubleFormat.Value;
		}
		set
		{
			AppSettings.y("LiveDataPIDId2_DoubleFormat", value);
			_LiveDataPIDId2_DoubleFormat = value;
			NotifyPropertyChanged("LiveDataPIDId2_DoubleFormat");
		}
	}

	[JsonIgnore]
	public int LiveDataPIDId3_DoubleFormat
	{
		get
		{
			if (!_LiveDataPIDId3_DoubleFormat.HasValue)
			{
				_LiveDataPIDId3_DoubleFormat = AppSettings.ad("LiveDataPIDId3_DoubleFormat", 2);
			}
			return _LiveDataPIDId3_DoubleFormat.Value;
		}
		set
		{
			AppSettings.y("LiveDataPIDId3_DoubleFormat", value);
			_LiveDataPIDId3_DoubleFormat = value;
			NotifyPropertyChanged("LiveDataPIDId3_DoubleFormat");
		}
	}

	[JsonIgnore]
	public bool NoWiFiWarning
	{
		get
		{
			if (!_NoWiFiWarning.HasValue)
			{
				_NoWiFiWarning = AppSettings.ad("NoWiFiWarning", def: true);
			}
			return _NoWiFiWarning.Value;
		}
		set
		{
			if (value != NoWiFiWarning)
			{
				AppSettings.z("NoWiFiWarning", value);
				_NoWiFiWarning = value;
				NotifyPropertyChanged("NoWiFiWarning");
			}
		}
	}

	[JsonIgnore]
	public bool TryConnectToLastWiFiNetwork
	{
		get
		{
			if (!_TryConnectToLastWiFiNetwork.HasValue)
			{
				_TryConnectToLastWiFiNetwork = AppSettings.ad("TryConnectToLastWiFiNetwork", def: true);
			}
			return _TryConnectToLastWiFiNetwork.Value;
		}
		set
		{
			if (value != TryConnectToLastWiFiNetwork)
			{
				AppSettings.z("TryConnectToLastWiFiNetwork", value);
				_TryConnectToLastWiFiNetwork = value;
				NotifyPropertyChanged("TryConnectToLastWiFiNetwork");
			}
		}
	}

	[JsonIgnore]
	public bool RPMFixWarningShowed
	{
		get
		{
			if (!_RPMFixWarningShowed.HasValue)
			{
				_RPMFixWarningShowed = AppSettings.ad("RPMFixWarningShowed", def: false);
			}
			return _RPMFixWarningShowed.Value;
		}
		set
		{
			if (value != RPMFixWarningShowed)
			{
				AppSettings.z("RPMFixWarningShowed", value);
				_RPMFixWarningShowed = value;
				NotifyPropertyChanged("RPMFixWarningShowed");
			}
		}
	}

	[JsonIgnore]
	public bool FirstTimeLaunch
	{
		get
		{
			if (!_FirstTimeLaunch.HasValue)
			{
				_FirstTimeLaunch = AppSettings.ad("FirstTimeLaunch", def: true);
			}
			return _FirstTimeLaunch.Value;
		}
		set
		{
			if (value != FirstTimeLaunch)
			{
				AppSettings.z("FirstTimeLaunch", value);
				_FirstTimeLaunch = value;
				NotifyPropertyChanged("FirstTimeLaunch");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_Dashboard
	{
		get
		{
			if (!_InfoShowed_Dashboard.HasValue)
			{
				_InfoShowed_Dashboard = AppSettings.ad("InfoShowed_Dashboard", def: false);
			}
			return _InfoShowed_Dashboard.Value;
		}
		set
		{
			if (value != InfoShowed_Dashboard)
			{
				AppSettings.z("InfoShowed_Dashboard", value);
				_InfoShowed_Dashboard = value;
				NotifyPropertyChanged("InfoShowed_Dashboard");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_SpeedTest
	{
		get
		{
			if (!_InfoShowed_SpeedTest.HasValue)
			{
				_InfoShowed_SpeedTest = AppSettings.ad("InfoShowed_SpeedTest", def: false);
			}
			return _InfoShowed_SpeedTest.Value;
		}
		set
		{
			if (value != InfoShowed_SpeedTest)
			{
				AppSettings.z("InfoShowed_SpeedTest", value);
				_InfoShowed_SpeedTest = value;
				NotifyPropertyChanged("InfoShowed_SpeedTest");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_Mode06
	{
		get
		{
			if (!_InfoShowed_Mode06.HasValue)
			{
				_InfoShowed_Mode06 = AppSettings.ad("InfoShowed_Mode06", def: false);
			}
			return _InfoShowed_Mode06.Value;
		}
		set
		{
			if (value != InfoShowed_Mode06)
			{
				AppSettings.z("InfoShowed_Mode06", value);
				_InfoShowed_Mode06 = value;
				NotifyPropertyChanged("InfoShowed_Mode06");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_AllSensors
	{
		get
		{
			if (!_InfoShowed_AllSensors.HasValue)
			{
				_InfoShowed_AllSensors = AppSettings.ad("InfoShowed_AllSensors", def: false);
			}
			return _InfoShowed_AllSensors.Value;
		}
		set
		{
			if (value != InfoShowed_AllSensors)
			{
				AppSettings.z("InfoShowed_AllSensors", value);
				_InfoShowed_AllSensors = value;
				NotifyPropertyChanged("InfoShowed_AllSensors");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_EcoTests
	{
		get
		{
			if (!_InfoShowed_EcoTests.HasValue)
			{
				_InfoShowed_EcoTests = AppSettings.ad("InfoShowed_EcoTests", def: false);
			}
			return _InfoShowed_EcoTests.Value;
		}
		set
		{
			if (value != InfoShowed_EcoTests)
			{
				AppSettings.z("InfoShowed_EcoTests", value);
				_InfoShowed_EcoTests = value;
				NotifyPropertyChanged("InfoShowed_EcoTests");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_FreezeFrame
	{
		get
		{
			if (!_InfoShowed_FreezeFrame.HasValue)
			{
				_InfoShowed_FreezeFrame = AppSettings.ad("InfoShowed_FreezeFrame", def: false);
			}
			return _InfoShowed_FreezeFrame.Value;
		}
		set
		{
			if (value != InfoShowed_FreezeFrame)
			{
				AppSettings.z("InfoShowed_FreezeFrame", value);
				_InfoShowed_FreezeFrame = value;
				NotifyPropertyChanged("InfoShowed_FreezeFrame");
			}
		}
	}

	[JsonIgnore]
	public bool NissanWarningShowed
	{
		get
		{
			if (!_NissanWarningShowed.HasValue)
			{
				_NissanWarningShowed = AppSettings.ad("NissanWarningShowed", def: false);
			}
			return _NissanWarningShowed.Value;
		}
		set
		{
			if (value != NissanWarningShowed)
			{
				AppSettings.z("NissanWarningShowed", value);
				_NissanWarningShowed = value;
				NotifyPropertyChanged("NissanWarningShowed");
			}
		}
	}

	[JsonIgnore]
	public bool Mode06AttentionShow
	{
		get
		{
			if (!_Mode06AttentionShow.HasValue)
			{
				_Mode06AttentionShow = AppSettings.ad("Mode06AttentionShow", def: false);
			}
			return _Mode06AttentionShow.Value;
		}
		set
		{
			if (value != Mode06AttentionShow)
			{
				AppSettings.z("Mode06AttentionShow", value);
				_Mode06AttentionShow = value;
				NotifyPropertyChanged("Mode06AttentionShow");
			}
		}
	}

	[JsonIgnore]
	public bool LiveData_InfoShowed
	{
		get
		{
			if (!_LiveData_InfoShowed.HasValue)
			{
				_LiveData_InfoShowed = AppSettings.ad("LiveData_InfoShowed", def: false);
			}
			return _LiveData_InfoShowed.Value;
		}
		set
		{
			if (value != LiveData_InfoShowed)
			{
				AppSettings.z("LiveData_InfoShowed", value);
				_LiveData_InfoShowed = value;
				NotifyPropertyChanged("LiveData_InfoShowed");
			}
		}
	}

	[JsonIgnore]
	public bool InfoShowed_DTCPage
	{
		get
		{
			if (!_InfoShowed_DTCPage.HasValue)
			{
				_InfoShowed_DTCPage = AppSettings.ad("InfoShowed_DTCPage", def: false);
			}
			return _InfoShowed_DTCPage.Value;
		}
		set
		{
			if (value != InfoShowed_DTCPage)
			{
				AppSettings.z("InfoShowed_DTCPage", value);
				_InfoShowed_DTCPage = value;
				NotifyPropertyChanged("InfoShowed_DTCPage");
			}
		}
	}

	public bool DashboardRearrangeOnRotation
	{
		get
		{
			if (!_DashboardRearrangeOnRotation.HasValue)
			{
				_DashboardRearrangeOnRotation = AppSettings.ad("DashboardRearrangeOnRotation", def: true);
			}
			return _DashboardRearrangeOnRotation.Value;
		}
		set
		{
			if (value != DashboardRearrangeOnRotation)
			{
				AppSettings.z("DashboardRearrangeOnRotation", value);
				_DashboardRearrangeOnRotation = value;
				NotifyPropertyChanged("DashboardRearrangeOnRotation");
			}
		}
	}

	public bool DashboardHUDMode
	{
		get
		{
			if (!_DashboardHUDMode.HasValue)
			{
				_DashboardHUDMode = AppSettings.ad("DashboardHUDMode", def: false);
			}
			return _DashboardHUDMode.Value;
		}
		set
		{
			if (value != DashboardHUDMode)
			{
				AppSettings.z("DashboardHUDMode", value);
				_DashboardHUDMode = value;
				NotifyPropertyChanged("DashboardHUDMode");
			}
		}
	}

	public DashboardThemes DashboardTheme
	{
		get
		{
			if (!_DashboardTheme.HasValue)
			{
				_DashboardTheme = (DashboardThemes)AppSettings.ad("DashboardTheme", 2);
			}
			return _DashboardTheme.Value;
		}
		set
		{
			if (value != DashboardTheme)
			{
				AppSettings.y("DashboardTheme", (int)value);
				_DashboardTheme = value;
				NotifyPropertyChanged("DashboardTheme");
			}
		}
	}

	public string Dashboard
	{
		get
		{
			return AppSettings.ad("Dashboard", "");
		}
		set
		{
			AppSettings.x("Dashboard", value);
			NotifyPropertyChanged("Dashboard");
			CarPlayManager.Instance?.OnDashboardConfigurationUpdated();
		}
	}

	public string DashboardV2
	{
		get
		{
			return AppSettings.ad("DashboardV2", "");
		}
		set
		{
			AppSettings.x("DashboardV2", value);
			NotifyPropertyChanged("DashboardV2");
			CarPlayManager.Instance?.OnDashboardConfigurationUpdated();
		}
	}

	[JsonIgnore]
	public int DashboardLastPage
	{
		get
		{
			if (!_DashboardLastPage.HasValue)
			{
				_DashboardLastPage = AppSettings.ad("DashboardLastPage", 0);
			}
			return _DashboardLastPage.Value;
		}
		set
		{
			if (value != DashboardLastPage)
			{
				AppSettings.y("DashboardLastPage", value);
				_DashboardLastPage = value;
				NotifyPropertyChanged("DashboardLastPage");
			}
		}
	}

	public string LastCarAvailableSensors
	{
		get
		{
			if (_LastCarAvailableSensors == null)
			{
				_LastCarAvailableSensors = AppSettings.ad("LastCarAvailableSensors", "");
			}
			return _LastCarAvailableSensors;
		}
		set
		{
			if (!(value == LastCarAvailableSensors))
			{
				AppSettings.x("LastCarAvailableSensors", value);
				_LastCarAvailableSensors = value;
				NotifyPropertyChanged("LastCarAvailableSensors");
			}
		}
	}

	[JsonIgnore]
	public long CurrentCarId
	{
		get
		{
			if (!_CurrentCarId.HasValue)
			{
				_CurrentCarId = AppSettings.ad("CurrentCarId", 0L);
				if (_CurrentCarId == 0)
				{
					_CurrentCarId = DateTime.UtcNow.Ticks;
					AppSettings.ac("CurrentCarId", _CurrentCarId.Value);
				}
			}
			return _CurrentCarId.Value;
		}
		set
		{
			if (value != CurrentCarId)
			{
				AppSettings.ac("CurrentCarId", value);
				_CurrentCarId = value;
				NotifyPropertyChanged("CurrentCarId");
			}
		}
	}

	public string CurrentCarName
	{
		get
		{
			if (_CurrentCarName == null)
			{
				_CurrentCarName = AppSettings.ad("CurrentCarName", Translate.GetString("Garage_MY_CAR"));
			}
			return _CurrentCarName;
		}
		set
		{
			if (!(value == CurrentCarName))
			{
				AppSettings.x("CurrentCarName", value);
				_CurrentCarName = value;
				NotifyPropertyChanged("CurrentCarName");
				SimpleMainPage.Instance.UpdateMainButtons();
			}
		}
	}

	public DTCModeV2 DTCReadingModeV2
	{
		get
		{
			if (!_DTCReadingModeV2.HasValue)
			{
				_DTCReadingModeV2 = (DTCModeV2)AppSettings.ad("DTCReadingModeV2", 0);
			}
			return _DTCReadingModeV2.Value;
		}
		set
		{
			if (value != DTCReadingModeV2)
			{
				AppSettings.y("DTCReadingModeV2", (int)value);
				_DTCReadingModeV2 = value;
				NotifyPropertyChanged("DTCReadingModeV2");
			}
		}
	}

	public DTCModeV2 DTCClearingModeV2
	{
		get
		{
			if (!_DTCClearingModeV2.HasValue)
			{
				_DTCClearingModeV2 = (DTCModeV2)AppSettings.ad("DTCClearingModeV2", 0);
			}
			return _DTCClearingModeV2.Value;
		}
		set
		{
			if (value != DTCClearingModeV2)
			{
				AppSettings.y("DTCClearingModeV2", (int)value);
				_DTCClearingModeV2 = value;
				NotifyPropertyChanged("DTCClearingModeV2");
			}
		}
	}

	public string DTCReadingSequence
	{
		get
		{
			if (_DTCReadingSequence == null)
			{
				_DTCReadingSequence = AppSettings.ad("DTCReadingSequence", "");
			}
			return _DTCReadingSequence;
		}
		set
		{
			if (!(value == DTCReadingSequence))
			{
				AppSettings.x("DTCReadingSequence", value);
				_DTCReadingSequence = value;
				NotifyPropertyChanged("DTCReadingSequence");
			}
		}
	}

	public string DTCClearingSequence
	{
		get
		{
			if (_DTCClearingSequence == null)
			{
				_DTCClearingSequence = AppSettings.ad("DTCClearingSequence", "");
			}
			return _DTCClearingSequence;
		}
		set
		{
			if (!(value == DTCClearingSequence))
			{
				AppSettings.x("DTCClearingSequence", value);
				_DTCClearingSequence = value;
				NotifyPropertyChanged("DTCClearingSequence");
			}
		}
	}

	public bool ForceOnlyOneProtocol
	{
		get
		{
			if (!_ForceOnlyOneProtocol.HasValue)
			{
				_ForceOnlyOneProtocol = AppSettings.ad("ForceOnlyOneProtocol", def: false);
			}
			return _ForceOnlyOneProtocol.Value;
		}
		set
		{
			if (value != ForceOnlyOneProtocol)
			{
				AppSettings.z("ForceOnlyOneProtocol", value);
				_ForceOnlyOneProtocol = value;
				NotifyPropertyChanged("ForceOnlyOneProtocol");
			}
		}
	}

	public string Mode01Prefix
	{
		get
		{
			if (_Mode01Prefix == null)
			{
				_Mode01Prefix = AppSettings.ad("Mode01Prefix", "01");
			}
			return _Mode01Prefix;
		}
		set
		{
			if (value != _Mode01Prefix)
			{
				AppSettings.x("Mode01Prefix", value);
				_Mode01Prefix = value;
				NotifyPropertyChanged("Mode01Prefix");
				App.OBDReader?.CurrentCarData?.CreateEmptyPIDS();
				App.OBDReader?.CurrentCarData?.InitializeCalculatedPIDs();
			}
		}
	}

	public int ResponseMarkerLength
	{
		get
		{
			if (!_ResponseMarkerLength.HasValue)
			{
				_ResponseMarkerLength = AppSettings.ad("ResponseMarkerLength", 0);
			}
			return _ResponseMarkerLength.Value;
		}
		set
		{
			if (value != ResponseMarkerLength)
			{
				AppSettings.y("ResponseMarkerLength", value);
				_ResponseMarkerLength = value;
				NotifyPropertyChanged("ResponseMarkerLength");
			}
		}
	}

	public string LastWiFiName
	{
		get
		{
			if (_LastWiFiName == null)
			{
				_LastWiFiName = AppSettings.ad("LastWiFiName", "");
			}
			return _LastWiFiName;
		}
		set
		{
			if (!(value == LastWiFiName))
			{
				AppSettings.x("LastWiFiName", value);
				_LastWiFiName = value;
				NotifyPropertyChanged("LastWiFiName");
			}
		}
	}

	public int LastSuccessfulProtocol
	{
		get
		{
			if (!_LastSuccessfulProtocol.HasValue)
			{
				_LastSuccessfulProtocol = AppSettings.ad("LastSuccessfulProtocol", 0);
			}
			return _LastSuccessfulProtocol.Value;
		}
		set
		{
			if (value != LastSuccessfulProtocol)
			{
				AppSettings.y("LastSuccessfulProtocol", value);
				_LastSuccessfulProtocol = value;
				NotifyPropertyChanged("LastSuccessfulProtocol");
			}
		}
	}

	public bool AndroidRequestedStoragePermission
	{
		get
		{
			if (!_AndroidRequestedStoragePermission.HasValue)
			{
				_AndroidRequestedStoragePermission = AppSettings.ad("AndroidRequestedStoragePermission", def: false);
			}
			return _AndroidRequestedStoragePermission.Value;
		}
		set
		{
			if (value != AndroidRequestedStoragePermission)
			{
				AppSettings.z("AndroidRequestedStoragePermission", value);
				_AndroidRequestedStoragePermission = value;
				NotifyPropertyChanged("AndroidRequestedStoragePermission");
			}
		}
	}

	public bool AndroidRequestedLocationPermission
	{
		get
		{
			if (!_AndroidRequestedLocationPermission.HasValue)
			{
				_AndroidRequestedLocationPermission = AppSettings.ad("AndroidRequestedLocationPermission", def: false);
			}
			return _AndroidRequestedLocationPermission.Value;
		}
		set
		{
			if (value != AndroidRequestedLocationPermission)
			{
				AppSettings.z("AndroidRequestedLocationPermission", value);
				_AndroidRequestedLocationPermission = value;
				NotifyPropertyChanged("AndroidRequestedLocationPermission");
			}
		}
	}

	public string CodingLastPlatformSelected
	{
		get
		{
			if (_CodingLastPlatformSelected == null)
			{
				_CodingLastPlatformSelected = AppSettings.ad("CodingLastPlatformSelected", "");
			}
			return _CodingLastPlatformSelected;
		}
		set
		{
			if (!(value == CodingLastPlatformSelected))
			{
				AppSettings.x("CodingLastPlatformSelected", value);
				_CodingLastPlatformSelected = value;
				NotifyPropertyChanged("CodingLastPlatformSelected");
			}
		}
	}

	public bool SendATZATE
	{
		get
		{
			if (!_SendATZATE.HasValue)
			{
				_SendATZATE = AppSettings.ad("SendATZATE", def: true);
			}
			return _SendATZATE.Value;
		}
		set
		{
			if (value != SendATZATE)
			{
				AppSettings.z("SendATZATE", value);
				_SendATZATE = value;
				NotifyPropertyChanged("SendATZATE");
			}
		}
	}

	public bool HideArchiveDTC
	{
		get
		{
			if (!_HideArchiveDTC.HasValue)
			{
				_HideArchiveDTC = AppSettings.ad("HideArchiveDTC", def: false);
			}
			return _HideArchiveDTC.Value;
		}
		set
		{
			if (value != HideArchiveDTC)
			{
				LifecycleLogger.LogFire("HideArchiveDTC", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SharedSettings.cs", 6709);
				AppSettings.z("HideArchiveDTC", value);
				_HideArchiveDTC = value;
				NotifyPropertyChanged("HideArchiveDTC");
			}
		}
	}

	public bool IgnoreCodingErrors
	{
		get
		{
			return _IgnoreCodingErrors;
		}
		set
		{
			if (value != IgnoreCodingErrors)
			{
				_IgnoreCodingErrors = value;
				NotifyPropertyChanged("IgnoreCodingErrors");
			}
		}
	}

	public bool VWTP20OpenSessionForDTCOperations
	{
		get
		{
			if (!_VWTP20OpenSessionForDTCOperations.HasValue)
			{
				_VWTP20OpenSessionForDTCOperations = AppSettings.ad("VWTP20OpenSessionForDTCOperations", def: true);
			}
			return _VWTP20OpenSessionForDTCOperations.Value;
		}
		set
		{
			if (value != VWTP20OpenSessionForDTCOperations)
			{
				AppSettings.z("VWTP20OpenSessionForDTCOperations", value);
				_VWTP20OpenSessionForDTCOperations = value;
				NotifyPropertyChanged("VWTP20OpenSessionForDTCOperations");
			}
		}
	}

	[JsonIgnore]
	public string PIDOverridesData
	{
		get
		{
			if (_PIDOverridesData == null)
			{
				_PIDOverridesData = AppSettings.ad("PIDOverridesData", "");
			}
			return _PIDOverridesData;
		}
		set
		{
			if (!(value == PIDOverridesData))
			{
				AppSettings.x("PIDOverridesData", value);
				_PIDOverridesData = value;
				NotifyPropertyChanged("PIDOverridesData");
			}
		}
	}

	public bool ExpectedResponseCountOptimization
	{
		get
		{
			if (!_ExpectedResponseCountOptimization.HasValue)
			{
				_ExpectedResponseCountOptimization = AppSettings.ad("ExpectedResponseCountOptimization", def: true);
			}
			return _ExpectedResponseCountOptimization.Value;
		}
		set
		{
			if (value != ExpectedResponseCountOptimization)
			{
				AppSettings.z("ExpectedResponseCountOptimization", value);
				_ExpectedResponseCountOptimization = value;
				NotifyPropertyChanged("ExpectedResponseCountOptimization");
			}
		}
	}

	public bool ExpectedResponseCountOptimizationAlways1ForKWPMode01
	{
		get
		{
			if (!_ExpectedResponseCountOptimizationAlways1ForKWPMode01.HasValue)
			{
				_ExpectedResponseCountOptimizationAlways1ForKWPMode01 = AppSettings.ad("ExpectedResponseCountOptimizationAlways1ForKWPMode01", def: false);
			}
			return _ExpectedResponseCountOptimizationAlways1ForKWPMode01.Value;
		}
		set
		{
			if (value != ExpectedResponseCountOptimizationAlways1ForKWPMode01)
			{
				AppSettings.z("ExpectedResponseCountOptimizationAlways1ForKWPMode01", value);
				_ExpectedResponseCountOptimizationAlways1ForKWPMode01 = value;
				NotifyPropertyChanged("ExpectedResponseCountOptimizationAlways1ForKWPMode01");
			}
		}
	}

	internal PIDEditorListModel.ViewByType PidListLastViewByType
	{
		get
		{
			if (!_PidListLastViewByType.HasValue)
			{
				int value = AppSettings.ad("PidListLastViewByType", 0);
				_PidListLastViewByType = (PIDEditorListModel.ViewByType)value;
			}
			return _PidListLastViewByType.Value;
		}
		set
		{
			if (value != PidListLastViewByType)
			{
				AppSettings.y("PidListLastViewByType", (int)value);
				_PidListLastViewByType = value;
				NotifyPropertyChanged("PidListLastViewByType");
			}
		}
	}

	public ReadPartialErrorActions ReadPartialErrorAction
	{
		get
		{
			if (!_ReadPartialErrorAction.HasValue)
			{
				int value = AppSettings.ad("ReadPartialErrorAction", 2);
				_ReadPartialErrorAction = (ReadPartialErrorActions)value;
			}
			return _ReadPartialErrorAction.Value;
		}
		set
		{
			if (value != ReadPartialErrorAction)
			{
				AppSettings.y("ReadPartialErrorAction", (int)value);
				_ReadPartialErrorAction = value;
				NotifyPropertyChanged("ReadPartialErrorAction");
			}
		}
	}

	public string DTCFoundECUs
	{
		get
		{
			try
			{
				return DecodeViaBytes(AppSettings.ad("DTCFoundECUs", ""), (byte)"Car Scanner"[5]);
			}
			catch (Exception)
			{
				return "";
			}
		}
		set
		{
			string value2 = EncodeViaBytes(value, (byte)"Car Scanner"[5]);
			AppSettings.x("DTCFoundECUs", value2);
		}
	}

	public string RecentColors
	{
		get
		{
			if (_RecentColors == null)
			{
				_RecentColors = AppSettings.ad("RecentColors", "");
			}
			return _RecentColors;
		}
		set
		{
			if (!(value == RecentColors))
			{
				AppSettings.x("RecentColors", value);
				_RecentColors = value;
				NotifyPropertyChanged("RecentColors");
			}
		}
	}

	public bool DashboardCircularGaugeAnimation
	{
		get
		{
			if (!_DashboardCircularGaugeAnimation.HasValue)
			{
				bool def = true;
				_DashboardCircularGaugeAnimation = AppSettings.ad("DashboardCircularGaugeAnimation", def);
			}
			return _DashboardCircularGaugeAnimation.Value;
		}
		set
		{
			if (value != DashboardCircularGaugeAnimation)
			{
				AppSettings.z("DashboardCircularGaugeAnimation", value);
				_DashboardCircularGaugeAnimation = value;
				NotifyPropertyChanged("DashboardCircularGaugeAnimation");
			}
		}
	}

	public bool ForceUseManualFlowControlForCodingOperations
	{
		get
		{
			if (!_ForceUseManualFlowControlForCodingOperations.HasValue)
			{
				_ForceUseManualFlowControlForCodingOperations = AppSettings.ad("ForceUseManualFlowControlForCodingOperations", def: true);
			}
			return _ForceUseManualFlowControlForCodingOperations.Value;
		}
		set
		{
			if (value != ForceUseManualFlowControlForCodingOperations)
			{
				AppSettings.z("ForceUseManualFlowControlForCodingOperations", value);
				_ForceUseManualFlowControlForCodingOperations = value;
				NotifyPropertyChanged("ForceUseManualFlowControlForCodingOperations");
			}
		}
	}

	public int DatasetUploadMaxBlockSize
	{
		get
		{
			if (!_DatasetUploadMaxBlockSize.HasValue)
			{
				_DatasetUploadMaxBlockSize = AppSettings.ad("DatasetUploadMaxBlockSize", 4095);
			}
			return _DatasetUploadMaxBlockSize.Value;
		}
		set
		{
			if (value != DatasetUploadMaxBlockSize)
			{
				AppSettings.y("DatasetUploadMaxBlockSize", value);
				_DatasetUploadMaxBlockSize = value;
				NotifyPropertyChanged("DatasetUploadMaxBlockSize");
			}
		}
	}

	public int SendTesterPresentWhileLongUploadTimeMs
	{
		get
		{
			if (!_SendTesterPresentWhileLongUploadTimeMs.HasValue)
			{
				_SendTesterPresentWhileLongUploadTimeMs = AppSettings.ad("SendTesterPresentWhileLongUploadTimeMs", 750);
			}
			return _SendTesterPresentWhileLongUploadTimeMs.Value;
		}
		set
		{
			if (value != SendTesterPresentWhileLongUploadTimeMs)
			{
				AppSettings.y("SendTesterPresentWhileLongUploadTimeMs", value);
				_SendTesterPresentWhileLongUploadTimeMs = value;
				NotifyPropertyChanged("SendTesterPresentWhileLongUploadTimeMs");
			}
		}
	}

	public string CustomCodings
	{
		get
		{
			if (_CustomCodings == null)
			{
				_CustomCodings = AppSettings.ad("CustomCodings", "[]");
			}
			return _CustomCodings;
		}
		set
		{
			if (!(value == CustomCodings))
			{
				AppSettings.x("CustomCodings", value);
				_CustomCodings = value;
				NotifyPropertyChanged("CustomCodings");
			}
		}
	}

	public bool AndroidRecolorStatusBarInDarkTheme
	{
		get
		{
			if (!_AndroidRecolorStatusBarInDarkTheme.HasValue)
			{
				_AndroidRecolorStatusBarInDarkTheme = AppSettings.ad("AndroidRecolorStatusBarInDarkTheme", def: true);
			}
			return _AndroidRecolorStatusBarInDarkTheme.Value;
		}
		set
		{
			if (value != AndroidRecolorStatusBarInDarkTheme)
			{
				AppSettings.z("AndroidRecolorStatusBarInDarkTheme", value);
				_AndroidRecolorStatusBarInDarkTheme = value;
				NotifyPropertyChanged("AndroidRecolorStatusBarInDarkTheme");
			}
		}
	}

	public bool TraceLogs
	{
		get
		{
			if (!_TraceLogs.HasValue)
			{
				_TraceLogs = AppSettings.ad("TraceLogs", def: false);
			}
			return _TraceLogs.Value;
		}
		set
		{
			AppSettings.z("TraceLogs", value);
			_TraceLogs = value;
			NotifyPropertyChanged("TraceLogs");
		}
	}

	public bool DatasetAllowed
	{
		get
		{
			if (!_DatasetAllowed.HasValue)
			{
				_DatasetAllowed = AppSettings.ad("DatasetAllowed", def: true);
			}
			return _DatasetAllowed.Value;
		}
		set
		{
			if (value != DatasetAllowed)
			{
				AppSettings.z("DatasetAllowed", value);
				_DatasetAllowed = value;
				NotifyPropertyChanged("DatasetAllowed");
			}
		}
	}

	public bool SensorsSearchOrderDefault
	{
		get
		{
			if (!_SensorsSearchOrderDefault.HasValue)
			{
				_SensorsSearchOrderDefault = AppSettings.ad("SensorsSearchOrderDefault", def: true);
			}
			return _SensorsSearchOrderDefault.Value;
		}
		set
		{
			if (value != SensorsSearchOrderDefault)
			{
				AppSettings.z("SensorsSearchOrderDefault", value);
				_SensorsSearchOrderDefault = value;
				NotifyPropertyChanged("SensorsSearchOrderDefault");
				App.OBDReader?.CurrentCarData?.ClearFindCache();
			}
		}
	}

	public bool ForceUseManualFlowControlWhileReadingData
	{
		get
		{
			if (!_ForceUseManualFlowControlWhileReadingData.HasValue)
			{
				_ForceUseManualFlowControlWhileReadingData = AppSettings.ad("ForceUseManualFlowControlWhileReadingData", def: true);
			}
			return _ForceUseManualFlowControlWhileReadingData.Value;
		}
		set
		{
			if (value != ForceUseManualFlowControlWhileReadingData)
			{
				AppSettings.z("ForceUseManualFlowControlWhileReadingData", value);
				_ForceUseManualFlowControlWhileReadingData = value;
				NotifyPropertyChanged("ForceUseManualFlowControlWhileReadingData");
			}
		}
	}

	public bool DashboardAnimation
	{
		get
		{
			if (!_DashboardAnimation.HasValue)
			{
				_DashboardAnimation = AppSettings.ad("DashboardAnimation", def: false);
			}
			return _DashboardAnimation.Value;
		}
		set
		{
			if (value != DashboardAnimation)
			{
				AppSettings.z("DashboardAnimation", value);
				_DashboardAnimation = value;
				NotifyPropertyChanged("DashboardAnimation");
			}
		}
	}

	public bool DashboardHideTopControls
	{
		get
		{
			if (!_DashboardHideTopControls.HasValue)
			{
				_DashboardHideTopControls = AppSettings.ad("DashboardHideTopControls", def: true);
			}
			return _DashboardHideTopControls.Value;
		}
		set
		{
			if (value != DashboardHideTopControls)
			{
				AppSettings.z("DashboardHideTopControls", value);
				_DashboardHideTopControls = value;
				NotifyPropertyChanged("DashboardHideTopControls");
			}
		}
	}

	public bool DashboardAlignItemsToGrid
	{
		get
		{
			if (!_DashboardAlignItemsToGrid.HasValue)
			{
				_DashboardAlignItemsToGrid = AppSettings.ad("DashboardAlignItemsToGrid", def: true);
			}
			return _DashboardAlignItemsToGrid.Value;
		}
		set
		{
			if (value != DashboardAlignItemsToGrid)
			{
				AppSettings.z("DashboardAlignItemsToGrid", value);
				_DashboardAlignItemsToGrid = value;
				NotifyPropertyChanged("DashboardAlignItemsToGrid");
			}
		}
	}

	public bool DashboardResizeHintDisplayed
	{
		get
		{
			if (!_DashboardResizeHintDisplayed.HasValue)
			{
				_DashboardResizeHintDisplayed = AppSettings.ad("DashboardResizeHintDisplayed", def: false);
			}
			return _DashboardResizeHintDisplayed.Value;
		}
		set
		{
			if (value != DashboardResizeHintDisplayed)
			{
				AppSettings.z("DashboardResizeHintDisplayed", value);
				_DashboardResizeHintDisplayed = value;
				NotifyPropertyChanged("DashboardResizeHintDisplayed");
			}
		}
	}

	public bool FuelHybridCar
	{
		get
		{
			if (!_FuelHybridCar.HasValue)
			{
				_FuelHybridCar = AppSettings.ad("FuelHybridCar", def: false);
			}
			return _FuelHybridCar.Value;
		}
		set
		{
			if (value != FuelHybridCar)
			{
				AppSettings.z("FuelHybridCar", value);
				_FuelHybridCar = value;
				NotifyPropertyChanged("FuelHybridCar");
			}
		}
	}

	public bool SearchForBTLEIfConnectionFailed
	{
		get
		{
			if (!_SearchForBTLEIfConnectionFailed.HasValue)
			{
				_SearchForBTLEIfConnectionFailed = AppSettings.ad("SearchForBTLEIfConnectionFailed", def: true);
			}
			return _SearchForBTLEIfConnectionFailed.Value;
		}
		set
		{
			if (value != SearchForBTLEIfConnectionFailed)
			{
				AppSettings.z("SearchForBTLEIfConnectionFailed", value);
				_SearchForBTLEIfConnectionFailed = value;
				NotifyPropertyChanged("SearchForBTLEIfConnectionFailed");
			}
		}
	}

	public bool VagSendRebootAfterClear
	{
		get
		{
			if (!_VagSendRebootAfterClear.HasValue)
			{
				_VagSendRebootAfterClear = AppSettings.ad("VagSendRebootAfterClear", def: true);
			}
			return _VagSendRebootAfterClear.Value;
		}
		set
		{
			if (value != VagSendRebootAfterClear)
			{
				AppSettings.z("VagSendRebootAfterClear", value);
				_VagSendRebootAfterClear = value;
				NotifyPropertyChanged("VagSendRebootAfterClear");
			}
		}
	}

	public bool RecordLocationData
	{
		get
		{
			if (!_RecordLocationData.HasValue)
			{
				_RecordLocationData = AppSettings.ad("RecordLocationData", def: false);
			}
			return _RecordLocationData.Value;
		}
		set
		{
			if (value != RecordLocationData)
			{
				AppSettings.z("RecordLocationData", value);
				_RecordLocationData = value;
				NotifyPropertyChanged("RecordLocationData");
			}
		}
	}

	public bool SendTesterPresentWhileLongUploadTimeVag5f
	{
		get
		{
			if (!_SendTesterPresentWhileLongUploadTimeVag5f.HasValue)
			{
				_SendTesterPresentWhileLongUploadTimeVag5f = AppSettings.ad("SendTesterPresentWhileLongUploadTimeVag5f", def: true);
			}
			return _SendTesterPresentWhileLongUploadTimeVag5f.Value;
		}
		set
		{
			if (value != SendTesterPresentWhileLongUploadTimeVag5f)
			{
				AppSettings.z("SendTesterPresentWhileLongUploadTimeVag5f", value);
				_SendTesterPresentWhileLongUploadTimeVag5f = value;
				NotifyPropertyChanged("SendTesterPresentWhileLongUploadTimeVag5f");
			}
		}
	}

	public bool CANRequestSegmentationSTNLevel
	{
		get
		{
			if (!_CANRequestSegmentationSTNLevel.HasValue)
			{
				bool def = true;
				if (SelectedBrand == "Haval" || SelectedBrand == "Great Wall" || SelectedBrand == "Tank" || SelectedBrand == "WEY")
				{
					def = false;
				}
				_CANRequestSegmentationSTNLevel = AppSettings.ad("CANRequestSegmentationSTNLevel", def);
			}
			return _CANRequestSegmentationSTNLevel.Value;
		}
		set
		{
			if (value != CANRequestSegmentationSTNLevel)
			{
				AppSettings.z("CANRequestSegmentationSTNLevel", value);
				_CANRequestSegmentationSTNLevel = value;
				NotifyPropertyChanged("CANRequestSegmentationSTNLevel");
			}
		}
	}

	public bool CANResponseSegmentationSTNLevel
	{
		get
		{
			return false;
		}
		set
		{
			if (value != CANResponseSegmentationSTNLevel)
			{
				AppSettings.z("CANResponseSegmentationSTNLevel", value);
				_CANResponseSegmentationSTNLevel = value;
				NotifyPropertyChanged("CANResponseSegmentationSTNLevel");
			}
		}
	}

	public bool ReplaceATTAWithATCER
	{
		get
		{
			if (!_ReplaceATTAWithATCER.HasValue)
			{
				_ReplaceATTAWithATCER = AppSettings.ad("ReplaceATTAWithATCER", def: false);
			}
			return _ReplaceATTAWithATCER.Value;
		}
		set
		{
			if (value != ReplaceATTAWithATCER)
			{
				AppSettings.z("ReplaceATTAWithATCER", value);
				_ReplaceATTAWithATCER = value;
				NotifyPropertyChanged("ReplaceATTAWithATCER");
			}
		}
	}

	public ChartItemTypes ChartDisplayStyle
	{
		get
		{
			if (!_ChartDisplayStyle.HasValue)
			{
				_ChartDisplayStyle = (ChartItemTypes)AppSettings.ad("ChartDisplayStyle", 0);
			}
			return _ChartDisplayStyle.Value;
		}
		set
		{
			if (value != ChartDisplayStyle)
			{
				AppSettings.y("ChartDisplayStyle", (int)value);
				_ChartDisplayStyle = value;
				NotifyPropertyChanged("ChartDisplayStyle");
			}
		}
	}

	public bool ATCommandStateOptimization
	{
		get
		{
			if (!_ATCommandStateOptimization.HasValue)
			{
				_ATCommandStateOptimization = AppSettings.ad("ATCommandStateOptimization", def: true);
			}
			return _ATCommandStateOptimization.Value;
		}
		set
		{
			if (value != ATCommandStateOptimization)
			{
				AppSettings.z("ATCommandStateOptimization", value);
				_ATCommandStateOptimization = value;
				NotifyPropertyChanged("ATCommandStateOptimization");
			}
		}
	}

	public bool ATCRAOptimization
	{
		get
		{
			if (!_ATCRAOptimization.HasValue)
			{
				_ATCRAOptimization = AppSettings.ad("ATCRAOptimization", def: false);
			}
			return _ATCRAOptimization.Value;
		}
		set
		{
			AppSettings.z("ATCRAOptimization", value);
			_ATCRAOptimization = value;
			NotifyPropertyChanged("ATCRAOptimization");
		}
	}

	public bool BluetoothLocationWarningShowed
	{
		get
		{
			if (!_BluetoothLocationWarningShowed.HasValue)
			{
				_BluetoothLocationWarningShowed = AppSettings.ad("BluetoothLocationWarningShowed", def: false);
			}
			return _BluetoothLocationWarningShowed.Value;
		}
		set
		{
			if (value != BluetoothLocationWarningShowed)
			{
				AppSettings.z("BluetoothLocationWarningShowed", value);
				_BluetoothLocationWarningShowed = value;
				NotifyPropertyChanged("BluetoothLocationWarningShowed");
			}
		}
	}

	[JsonIgnore]
	public long LastTimePatchUpdateChecked
	{
		get
		{
			if (!_LastTimePatchUpdateChecked.HasValue)
			{
				_LastTimePatchUpdateChecked = AppSettings.ad("LastTimePatchUpdateChecked", 0L);
			}
			return _LastTimePatchUpdateChecked.Value;
		}
		set
		{
			if (value != LastTimePatchUpdateChecked)
			{
				AppSettings.ac("LastTimePatchUpdateChecked", value);
				_LastTimePatchUpdateChecked = value;
				NotifyPropertyChanged("LastTimePatchUpdateChecked");
			}
		}
	}

	[JsonIgnore]
	public long LastTimeNewVersionChecked
	{
		get
		{
			if (!_LastTimeNewVersionChecked.HasValue)
			{
				_LastTimeNewVersionChecked = AppSettings.ad("LastTimeNewVersionChecked", 0L);
			}
			return _LastTimeNewVersionChecked.Value;
		}
		set
		{
			if (value != LastTimeNewVersionChecked)
			{
				AppSettings.ac("LastTimeNewVersionChecked", value);
				_LastTimeNewVersionChecked = value;
				NotifyPropertyChanged("LastTimeNewVersionChecked");
			}
		}
	}

	[JsonIgnore]
	public long LastTimeDBUpdateChecked
	{
		get
		{
			if (!_LastTimeDBUpdateChecked.HasValue)
			{
				_LastTimeDBUpdateChecked = AppSettings.ad("LastTimeDBUpdateChecked", 0L);
			}
			return _LastTimeDBUpdateChecked.Value;
		}
		set
		{
			AppSettings.ac("LastTimeDBUpdateChecked", value);
			_LastTimeDBUpdateChecked = value;
			NotifyPropertyChanged("LastTimeDBUpdateChecked");
		}
	}

	[JsonIgnore]
	public bool ForceProfileUpdateScheduled
	{
		get
		{
			if (!_ForceProfileUpdateScheduled.HasValue)
			{
				_ForceProfileUpdateScheduled = AppSettings.ad("ForceProfileUpdateScheduled", def: false);
			}
			return _ForceProfileUpdateScheduled.Value;
		}
		set
		{
			AppSettings.z("ForceProfileUpdateScheduled", value);
			_ForceProfileUpdateScheduled = value;
			NotifyPropertyChanged("ForceProfileUpdateScheduled");
		}
	}

	[JsonIgnore]
	public long LastTimeLicenceChecked
	{
		get
		{
			if (!_LastTimeLicenceChecked.HasValue)
			{
				_LastTimeLicenceChecked = AppSettings.ad("LastTimeLicenceChecked", 0L);
			}
			return _LastTimeLicenceChecked.Value;
		}
		set
		{
			if (value != LastTimeLicenceChecked)
			{
				AppSettings.ac("LastTimeLicenceChecked", value);
				_LastTimeLicenceChecked = value;
				NotifyPropertyChanged("LastTimeLicenceChecked");
			}
		}
	}

	[JsonIgnore]
	public bool IsRuIPCached { get; set; }

	[JsonIgnore]
	public bool DisplayRokodil { get; set; }

	[JsonIgnore]
	public bool DisplayRokodilV2
	{
		get
		{
			if (!_DisplayRokodilV2.HasValue)
			{
				_DisplayRokodilV2 = AppSettings.ad("DisplayRokodilV2", def: true);
			}
			return _DisplayRokodilV2.Value;
		}
		set
		{
			AppSettings.z("DisplayRokodilV2", value);
			_DisplayRokodilV2 = value;
			NotifyPropertyChanged("DisplayRokodilV2");
		}
	}

	[JsonIgnore]
	public string RokodilURL
	{
		get
		{
			if (_RokodilURL == null)
			{
				_RokodilURL = AppSettings.ad("RokodilURL", "https://obd.rokodil.ru/product/obd-scan-tool-rokodil-scanx/");
			}
			return _RokodilURL;
		}
		set
		{
			if (!(value == RokodilURL))
			{
				AppSettings.x("RokodilURL", value);
				_RokodilURL = value;
				NotifyPropertyChanged("RokodilURL");
			}
		}
	}

	public string PurchaseResponseCached
	{
		get
		{
			if (_PurchaseResponseCached == null)
			{
				_PurchaseResponseCached = AppSettings.ad("PurchaseResponseCached", "");
			}
			return _PurchaseResponseCached;
		}
		set
		{
			if (!(value == PurchaseResponseCached))
			{
				AppSettings.x("PurchaseResponseCached", value);
				_PurchaseResponseCached = value;
				NotifyPropertyChanged("PurchaseResponseCached");
			}
		}
	}

	public bool UseServiceResponseForPositiveResponseMarker
	{
		get
		{
			if (!_UseServiceResponseForPositiveResponseMarker.HasValue)
			{
				_UseServiceResponseForPositiveResponseMarker = AppSettings.ad("UseServiceResponseForPositiveResponseMarker", def: true);
			}
			return _UseServiceResponseForPositiveResponseMarker.Value;
		}
		set
		{
			if (value != UseServiceResponseForPositiveResponseMarker)
			{
				AppSettings.z("UseServiceResponseForPositiveResponseMarker", value);
				_UseServiceResponseForPositiveResponseMarker = value;
				NotifyPropertyChanged("UseServiceResponseForPositiveResponseMarker");
			}
		}
	}

	public bool BTLEShowDevicesWithoutName
	{
		get
		{
			if (!_BTLEShowDevicesWithoutName.HasValue)
			{
				_BTLEShowDevicesWithoutName = AppSettings.ad("BTLEShowDevicesWithoutName", def: false);
			}
			return _BTLEShowDevicesWithoutName.Value;
		}
		set
		{
			if (value != BTLEShowDevicesWithoutName)
			{
				AppSettings.z("BTLEShowDevicesWithoutName", value);
				_BTLEShowDevicesWithoutName = value;
				NotifyPropertyChanged("BTLEShowDevicesWithoutName");
			}
		}
	}

	public bool AutomaticReoptimization
	{
		get
		{
			if (!_AutomaticReoptimization.HasValue)
			{
				_AutomaticReoptimization = AppSettings.ad("AutomaticReoptimization", def: true);
			}
			return _AutomaticReoptimization.Value;
		}
		set
		{
			if (value != AutomaticReoptimization)
			{
				AppSettings.z("AutomaticReoptimization", value);
				_AutomaticReoptimization = value;
				NotifyPropertyChanged("AutomaticReoptimization");
			}
		}
	}

	public bool LiveDataListPageUpdateOnlyVisible
	{
		get
		{
			if (!_LiveDataListPageUpdateOnlyVisible.HasValue)
			{
				_LiveDataListPageUpdateOnlyVisible = AppSettings.ad("LiveDataListPageUpdateOnlyVisible", def: true);
			}
			return _LiveDataListPageUpdateOnlyVisible.Value;
		}
		set
		{
			if (value != LiveDataListPageUpdateOnlyVisible)
			{
				AppSettings.z("LiveDataListPageUpdateOnlyVisible", value);
				_LiveDataListPageUpdateOnlyVisible = value;
				NotifyPropertyChanged("LiveDataListPageUpdateOnlyVisible");
			}
		}
	}

	public string VWTP_ChannelSetupATST
	{
		get
		{
			if (_VWTP_ChannelSetupATST == null)
			{
				_VWTP_ChannelSetupATST = AppSettings.ad("VWTP_ChannelSetupATST", "0A");
			}
			return _VWTP_ChannelSetupATST;
		}
		set
		{
			AppSettings.x("VWTP_ChannelSetupATST", value);
			_VWTP_ChannelSetupATST = value;
			NotifyPropertyChanged("VWTP_ChannelSetupATST");
		}
	}

	public int VWTP_ActiveConnectionTestTimeout
	{
		get
		{
			if (!_VWTP_ActiveConnectionTestTimeout.HasValue)
			{
				_VWTP_ActiveConnectionTestTimeout = AppSettings.ad("VWTP_ActiveConnectionTestTimeout", 1000);
			}
			return _VWTP_ActiveConnectionTestTimeout.Value;
		}
		set
		{
			AppSettings.y("VWTP_ActiveConnectionTestTimeout", value);
			_VWTP_ActiveConnectionTestTimeout = value;
			NotifyPropertyChanged("VWTP_ActiveConnectionTestTimeout");
		}
	}

	public int VWTP_SendConnectionConfirmationPeriod
	{
		get
		{
			if (!_VWTP_SendConnectionConfirmationPeriod.HasValue)
			{
				_VWTP_SendConnectionConfirmationPeriod = AppSettings.ad("VWTP_SendConnectionConfirmationPeriod", 600);
			}
			return _VWTP_SendConnectionConfirmationPeriod.Value;
		}
		set
		{
			AppSettings.y("VWTP_SendConnectionConfirmationPeriod", value);
			_VWTP_SendConnectionConfirmationPeriod = value;
			NotifyPropertyChanged("VWTP_SendConnectionConfirmationPeriod");
		}
	}

	public int DataRecordLineSplitterTime
	{
		get
		{
			if (!_DataRecordLineSplitterTime.HasValue)
			{
				_DataRecordLineSplitterTime = AppSettings.ad("DataRecordLineSplitterTime", 30);
			}
			return _DataRecordLineSplitterTime.Value;
		}
		set
		{
			AppSettings.y("DataRecordLineSplitterTime", value);
			_DataRecordLineSplitterTime = value;
			NotifyPropertyChanged("DataRecordLineSplitterTime");
		}
	}

	public FlowControlOverrides FlowControlOverrideMode
	{
		get
		{
			if (!_FlowControlOverrideMode.HasValue)
			{
				_FlowControlOverrideMode = (FlowControlOverrides)AppSettings.ad("FlowControlOverrideMode", 0);
			}
			return _FlowControlOverrideMode.Value;
		}
		set
		{
			if (_FlowControlOverrideMode != value)
			{
				AppSettings.y("FlowControlOverrideMode", (int)value);
				_FlowControlOverrideMode = value;
				NotifyPropertyChanged("FlowControlOverrideMode");
			}
		}
	}

	public bool Hstld4Apl
	{
		get
		{
			if (!_Hstld4Apl.HasValue)
			{
				_Hstld4Apl = AppSettings.ad("Hstld4Apl", def: false);
			}
			return _Hstld4Apl.Value;
		}
		set
		{
			if (value != _Hstld4Apl)
			{
				AppSettings.z("Hstld4Apl", value);
				_Hstld4Apl = value;
				NotifyPropertyChanged("Hstld4Apl");
			}
		}
	}

	public int ELM327ConnectionAttempts
	{
		get
		{
			if (!_ELM327ConnectionAttempts.HasValue)
			{
				_ELM327ConnectionAttempts = AppSettings.ad("ELM327ConnectionAttempts", 3);
			}
			return _ELM327ConnectionAttempts.Value;
		}
		set
		{
			AppSettings.y("ELM327ConnectionAttempts", value);
			_ELM327ConnectionAttempts = value;
			NotifyPropertyChanged("ELM327ConnectionAttempts");
		}
	}

	public bool EV_Power_InvertValue
	{
		get
		{
			if (!_EV_Power_InvertValue.HasValue)
			{
				_EV_Power_InvertValue = AppSettings.ad("EV_Power_InvertValue", def: false);
			}
			return _EV_Power_InvertValue.Value;
		}
		set
		{
			AppSettings.z("EV_Power_InvertValue", value);
			_EV_Power_InvertValue = value;
			NotifyPropertyChanged("EV_Power_InvertValue");
		}
	}

	public bool SpeedCalibrationTaskPending
	{
		get
		{
			if (!_SpeedCalibrationTaskPending.HasValue)
			{
				_SpeedCalibrationTaskPending = AppSettings.ad("SpeedCalibrationTaskPending", def: false);
			}
			return _SpeedCalibrationTaskPending.Value;
		}
		set
		{
			AppSettings.z("SpeedCalibrationTaskPending", value);
			_SpeedCalibrationTaskPending = value;
			NotifyPropertyChanged("SpeedCalibrationTaskPending");
		}
	}

	[JsonIgnore]
	public int FontSizePatch
	{
		get
		{
			if (!_FontSizePatch.HasValue)
			{
				_FontSizePatch = AppSettings.ad("FontSizePatch", 0);
			}
			return _FontSizePatch.Value;
		}
		set
		{
			if (_FontSizePatch != value)
			{
				AppSettings.y("FontSizePatch", value);
				_FontSizePatch = value;
				MainThread.BeginInvokeOnMainThread(() =>
				{
					NotifyPropertyChanged("FontSizePatch");
					App.ApplyFontSizePatch();
				});
			}
		}
	}

	public int AccelerationTestSpeedSourcePid
	{
		get
		{
			if (!_AccelerationTestSpeedSourcePid.HasValue)
			{
				int def = 13;
				try
				{
					IPIDFloatValue iPIDFloatValue = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
					if (iPIDFloatValue != null)
					{
						def = iPIDFloatValue.Id;
					}
				}
				catch (Exception)
				{
				}
				_AccelerationTestSpeedSourcePid = AppSettings.ad("AccelerationTestSpeedSourcePid", def);
			}
			return _AccelerationTestSpeedSourcePid.Value;
		}
		set
		{
			AppSettings.y("AccelerationTestSpeedSourcePid", value);
			_AccelerationTestSpeedSourcePid = value;
			NotifyPropertyChanged("AccelerationTestSpeedSourcePid");
		}
	}

	public bool CheckOnlyPositiveResponseMarker
	{
		get
		{
			if (!_CheckOnlyPositiveResponseMarker.HasValue)
			{
				_CheckOnlyPositiveResponseMarker = AppSettings.ad("CheckOnlyPositiveResponseMarker", def: false);
			}
			return _CheckOnlyPositiveResponseMarker.Value;
		}
		set
		{
			AppSettings.z("CheckOnlyPositiveResponseMarker", value);
			_CheckOnlyPositiveResponseMarker = value;
			NotifyPropertyChanged("CheckOnlyPositiveResponseMarker");
		}
	}

	public bool PIDSelectorWithValuePreview
	{
		get
		{
			if (!_PIDSelectorWithValuePreview.HasValue)
			{
				_PIDSelectorWithValuePreview = AppSettings.ad("PIDSelectorWithValuePreview", def: true);
			}
			return _PIDSelectorWithValuePreview.Value;
		}
		set
		{
			AppSettings.z("PIDSelectorWithValuePreview", value);
			_PIDSelectorWithValuePreview = value;
			NotifyPropertyChanged("PIDSelectorWithValuePreview");
		}
	}

	public int StopConnectionAttemptsAfterFailsMinutes
	{
		get
		{
			if (!_StopConnectionAttemptsAfterFailsMinutes.HasValue)
			{
				_StopConnectionAttemptsAfterFailsMinutes = AppSettings.ad("StopConnectionAttemptsAfterFailsMinutes", 25);
			}
			return _StopConnectionAttemptsAfterFailsMinutes.Value;
		}
		set
		{
			if (value != _StopConnectionAttemptsAfterFailsMinutes)
			{
				AppSettings.y("StopConnectionAttemptsAfterFailsMinutes", value);
				_StopConnectionAttemptsAfterFailsMinutes = value;
				NotifyPropertyChanged("StopConnectionAttemptsAfterFailsMinutes");
			}
		}
	}

	public bool AllowProfilesBackgroundUpdate
	{
		get
		{
			if (!_AllowProfilesBackgroundUpdate.HasValue)
			{
				_AllowProfilesBackgroundUpdate = AppSettings.ad("AllowProfilesBackgroundUpdate", def: true);
			}
			return _AllowProfilesBackgroundUpdate.Value;
		}
		set
		{
			if (value != AllowProfilesBackgroundUpdate)
			{
				AppSettings.z("AllowProfilesBackgroundUpdate", value);
				_AllowProfilesBackgroundUpdate = value;
				if (!value)
				{
					ProfileV2Model.DeleteUpdated();
				}
				Current.ForceProfileUpdateScheduled = true;
				if (value)
				{
					Current.LastTimeDBUpdateChecked = 0L;
				}
				NotifyPropertyChanged("AllowProfilesBackgroundUpdate");
			}
		}
	}

	public bool DashboardUseFullscreen
	{
		get
		{
			if (!_DashboardUseFullscreen.HasValue)
			{
				_DashboardUseFullscreen = AppSettings.ad("DashboardUseFullscreen", def: false);
			}
			return _DashboardUseFullscreen.Value;
		}
		set
		{
			AppSettings.z("DashboardUseFullscreen", value);
			_DashboardUseFullscreen = value;
			NotifyPropertyChanged("DashboardUseFullscreen");
		}
	}

	public bool AddNissanConsult3Pids
	{
		get
		{
			if (!_AddNissanConsult3Pids.HasValue)
			{
				_AddNissanConsult3Pids = AppSettings.ad("AddNissanConsult3Pids", (SelectedBrand == "Nissan" || SelectedBrand == "Infiniti") ? true : false);
			}
			return _AddNissanConsult3Pids.Value;
		}
		set
		{
			AppSettings.z("AddNissanConsult3Pids", value);
			_AddNissanConsult3Pids = value;
			NotifyPropertyChanged("AddNissanConsult3Pids");
		}
	}

	[JsonIgnore]
	public bool WhitelistDeviceActivated
	{
		get
		{
			if (!_WhitelistDeviceActivated.HasValue)
			{
				_WhitelistDeviceActivated = AppSettings.ad("WhitelistDeviceActivated", def: false);
			}
			return _WhitelistDeviceActivated.Value;
		}
		set
		{
			AppSettings.z("WhitelistDeviceActivated", value);
			_WhitelistDeviceActivated = value;
			NotifyPropertyChanged("WhitelistDeviceActivated");
		}
	}

	[JsonIgnore]
	public string WhitelistDeviceSN
	{
		get
		{
			if (_WhitelistDeviceSN == null)
			{
				_WhitelistDeviceSN = AppSettings.ad("WhitelistDeviceSN", "");
			}
			return _WhitelistDeviceSN;
		}
		set
		{
			AppSettings.x("WhitelistDeviceSN", value);
			_WhitelistDeviceSN = value;
			NotifyPropertyChanged("WhitelistDeviceSN");
		}
	}

	public bool IgnoreProfilePidsTestScheduled
	{
		get
		{
			if (!_IgnoreProfilePidsTestScheduled.HasValue)
			{
				_IgnoreProfilePidsTestScheduled = AppSettings.ad("IgnoreProfilePidsTestScheduled", def: false);
			}
			return _IgnoreProfilePidsTestScheduled.Value;
		}
		set
		{
			AppSettings.z("IgnoreProfilePidsTestScheduled", value);
			_IgnoreProfilePidsTestScheduled = value;
			NotifyPropertyChanged("IgnoreProfilePidsTestScheduled");
		}
	}

	public int CarPlayUpdateInterval
	{
		get
		{
			if (!_CarPlayUpdateInterval.HasValue)
			{
				int def = (OperatingSystem.IsIOS() ? 300 : 500);
				_CarPlayUpdateInterval = AppSettings.ad("CarPlayUpdateInterval", def);
			}
			return _CarPlayUpdateInterval.Value;
		}
		set
		{
			if (value >= 50 && value != _CarPlayUpdateInterval)
			{
				AppSettings.y("CarPlayUpdateInterval", value);
				_CarPlayUpdateInterval = value;
				NotifyPropertyChanged("CarPlayUpdateInterval");
			}
		}
	}

	public int CarPlayDashboardSelectedIndex
	{
		get
		{
			if (!_CarPlayDashboardSelectedIndex.HasValue)
			{
				_CarPlayDashboardSelectedIndex = AppSettings.ad("CarPlayDashboardSelectedIndex", 0);
			}
			return _CarPlayDashboardSelectedIndex.Value;
		}
		set
		{
			if (_CarPlayDashboardSelectedIndex != value)
			{
				AppSettings.y("CarPlayDashboardSelectedIndex", value);
				_CarPlayDashboardSelectedIndex = value;
				NotifyPropertyChanged("CarPlayDashboardSelectedIndex");
			}
		}
	}

	public int CarPlayDashboardMaxItemsOnPage
	{
		get
		{
			if (!_CarPlayDashboardMaxItemsOnPage.HasValue)
			{
				int def = 10;
				_CarPlayDashboardMaxItemsOnPage = AppSettings.ad("CarPlayDashboardMaxItemsOnPage", def);
			}
			return _CarPlayDashboardMaxItemsOnPage.Value;
		}
		set
		{
			if (_CarPlayDashboardMaxItemsOnPage != value)
			{
				AppSettings.y("CarPlayDashboardMaxItemsOnPage", value);
				_CarPlayDashboardMaxItemsOnPage = value;
				NotifyPropertyChanged("CarPlayDashboardMaxItemsOnPage");
				CarPlayManager.Instance?.OnDashboardConfigurationUpdated();
			}
		}
	}

	public int CarPlayDashboardMaxItemsPerRow
	{
		get
		{
			if (!_CarPlayDashboardMaxItemsPerRow.HasValue)
			{
				_CarPlayDashboardMaxItemsPerRow = AppSettings.ad("CarPlayDashboardMaxItemsPerRow", 4);
			}
			return _CarPlayDashboardMaxItemsPerRow.Value;
		}
		set
		{
			if (_CarPlayDashboardMaxItemsPerRow != value)
			{
				AppSettings.y("CarPlayDashboardMaxItemsPerRow", value);
				_CarPlayDashboardMaxItemsPerRow = value;
				NotifyPropertyChanged("CarPlayDashboardMaxItemsPerRow");
				CarPlayManager.Instance?.OnDashboardConfigurationUpdated();
			}
		}
	}

	public string BannedVersions
	{
		get
		{
			if (_BannedVersions == null)
			{
				_BannedVersions = AppSettings.ad("BannedVersions", "");
			}
			return _BannedVersions;
		}
		set
		{
			AppSettings.x("BannedVersions", value);
			_BannedVersions = value;
			NotifyPropertyChanged("BannedVersions");
		}
	}

	public bool NissanConsult3OpenCloseSession
	{
		get
		{
			if (!_NissanConsult3OpenCloseSession.HasValue)
			{
				_NissanConsult3OpenCloseSession = AppSettings.ad("NissanConsult3OpenCloseSession", def: true);
			}
			return _NissanConsult3OpenCloseSession.Value;
		}
		set
		{
			AppSettings.z("NissanConsult3OpenCloseSession", value);
			_NissanConsult3OpenCloseSession = value;
			NotifyPropertyChanged("NissanConsult3OpenCloseSession");
		}
	}

	public bool ProfileHasPids
	{
		get
		{
			if (!_ProfileHasPids.HasValue)
			{
				_ProfileHasPids = AppSettings.ad("ProfileHasPids", def: false);
			}
			return _ProfileHasPids.Value;
		}
		set
		{
			AppSettings.z("ProfileHasPids", value);
			_ProfileHasPids = value;
			NotifyPropertyChanged("ProfileHasPids");
		}
	}

	public bool DroidGPCheckCurrencyR
	{
		get
		{
			if (!_DroidGPCheckCurrencyR.HasValue)
			{
				_DroidGPCheckCurrencyR = AppSettings.ad("DroidGPCheckCurrencyR", def: true);
			}
			return _DroidGPCheckCurrencyR.Value;
		}
		set
		{
			AppSettings.z("DroidGPCheckCurrencyR", value);
			_DroidGPCheckCurrencyR = value;
			NotifyPropertyChanged("DroidGPCheckCurrencyR");
		}
	}

	public bool ShowConnectionStatusOverlay
	{
		get
		{
			if (!_ShowConnectionStatusOverlay.HasValue)
			{
				_ShowConnectionStatusOverlay = AppSettings.ad("ShowConnectionStatusOverlay", def: false);
			}
			return _ShowConnectionStatusOverlay.Value;
		}
		set
		{
			AppSettings.z("ShowConnectionStatusOverlay", value);
			_ShowConnectionStatusOverlay = value;
			NotifyPropertyChanged("ShowConnectionStatusOverlay");
		}
	}

	[JsonIgnore]
	public double DataRecordChartItemHeight
	{
		get
		{
			if (!_DataRecordChartItemHeight.HasValue)
			{
				_DataRecordChartItemHeight = AppSettings.ad("DataRecordChartItemHeight", 200.0);
			}
			return _DataRecordChartItemHeight.Value;
		}
		set
		{
			AppSettings.ab("DataRecordChartItemHeight", value);
			_DataRecordChartItemHeight = value;
			NotifyPropertyChanged("DataRecordChartItemHeight");
		}
	}

	[JsonIgnore]
	public int AdapterConnections
	{
		get
		{
			if (!_AdapterConnections.HasValue)
			{
				_AdapterConnections = AppSettings.ad("AdapterConnections", 0);
			}
			return _AdapterConnections.Value;
		}
		set
		{
			AppSettings.y("AdapterConnections", value);
			_AdapterConnections = value;
			NotifyPropertyChanged("AdapterConnections");
		}
	}

	[JsonIgnore]
	public int AdapterConnectionAttempts
	{
		get
		{
			if (!_AdapterConnectionAttempts.HasValue)
			{
				_AdapterConnectionAttempts = AppSettings.ad("AdapterConnectionAttempts", 0);
			}
			return _AdapterConnectionAttempts.Value;
		}
		set
		{
			AppSettings.y("AdapterConnectionAttempts", value);
			_AdapterConnectionAttempts = value;
			NotifyPropertyChanged("AdapterConnectionAttempts");
		}
	}

	public TripsPagePeriods TripsPageLastPeriod
	{
		get
		{
			if (!_TripsPageLastPeriod.HasValue)
			{
				_TripsPageLastPeriod = (TripsPagePeriods)AppSettings.ad("TripsPageLastPeriod", 3);
			}
			return _TripsPageLastPeriod.Value;
		}
		set
		{
			AppSettings.y("TripsPageLastPeriod", (int)value);
			_TripsPageLastPeriod = value;
			NotifyPropertyChanged("TripsPageLastPeriod");
		}
	}

	public bool LongResponsesSafeMode
	{
		get
		{
			if (!_LongResponsesSafeMode.HasValue)
			{
				_LongResponsesSafeMode = AppSettings.ad("LongResponsesSafeMode", def: false);
			}
			return _LongResponsesSafeMode.Value;
		}
		set
		{
			AppSettings.z("LongResponsesSafeMode", value);
			_LongResponsesSafeMode = value;
			NotifyPropertyChanged("LongResponsesSafeMode");
		}
	}

	public bool RequestReviewAfterConnection
	{
		get
		{
			if (!_RequestReviewAfterConnection.HasValue)
			{
				_RequestReviewAfterConnection = AppSettings.ad("RequestReviewAfterConnection", def: true);
			}
			return _RequestReviewAfterConnection.Value;
		}
		set
		{
			AppSettings.z("RequestReviewAfterConnection", value);
			_RequestReviewAfterConnection = value;
			NotifyPropertyChanged("RequestReviewAfterConnection");
		}
	}

	public TripsPageChartModes TripsPageChartMode
	{
		get
		{
			if (!_TripsPageChartMode.HasValue)
			{
				_TripsPageChartMode = (TripsPageChartModes)AppSettings.ad("TripsPageChartMode", 7);
			}
			return _TripsPageChartMode.Value;
		}
		set
		{
			AppSettings.y("TripsPageChartMode", (int)value);
			_TripsPageChartMode = value;
			NotifyPropertyChanged("TripsPageChartMode");
		}
	}

	public bool AndroidRequestWakeLock
	{
		get
		{
			if (!_AndroidRequestWakeLock.HasValue)
			{
				_AndroidRequestWakeLock = AppSettings.ad("AndroidRequestWakeLock", def: false);
			}
			return _AndroidRequestWakeLock.Value;
		}
		set
		{
			AppSettings.z("AndroidRequestWakeLock", value);
			_AndroidRequestWakeLock = value;
			NotifyPropertyChanged("AndroidRequestWakeLock");
		}
	}

	public bool ShowHintsInProfileSelector
	{
		get
		{
			if (!_ShowHintsInProfileSelector.HasValue)
			{
				_ShowHintsInProfileSelector = AppSettings.ad("ShowHintsInProfileSelector", def: true);
			}
			return _ShowHintsInProfileSelector.Value;
		}
		set
		{
			AppSettings.z("ShowHintsInProfileSelector", value);
			_ShowHintsInProfileSelector = value;
			NotifyPropertyChanged("ShowHintsInProfileSelector");
		}
	}

	public int BluetoothConnectionTimeout
	{
		get
		{
			if (!_BluetoothConnectionTimeout.HasValue)
			{
				_BluetoothConnectionTimeout = AppSettings.ad("BluetoothConnectionTimeout", 5);
			}
			return _BluetoothConnectionTimeout.Value;
		}
		set
		{
			AppSettings.y("BluetoothConnectionTimeout", value);
			_BluetoothConnectionTimeout = value;
			NotifyPropertyChanged("BluetoothConnectionTimeout");
		}
	}

	public bool UIAnimations
	{
		get
		{
			if (!_UIAnimations.HasValue)
			{
				bool def = true;
				if (OperatingSystem.IsAndroid() && App.Build.StartsWith('2'))
				{
					def = false;
				}
				if (OperatingSystem.IsIOS())
				{
					def = false;
				}
				_UIAnimations = AppSettings.ad("UIAnimations", def);
			}
			return _UIAnimations.Value;
		}
		set
		{
			AppSettings.z("UIAnimations", value);
			_UIAnimations = value;
			NotifyPropertyChanged("UIAnimations");
		}
	}

	public DTCSearchEngines DTCSearchEngine
	{
		get
		{
			if (!_DTCSeachEngine.HasValue)
			{
				_DTCSeachEngine = (DTCSearchEngines)AppSettings.ad("DTCSearchEngine", 0);
			}
			return _DTCSeachEngine.Value;
		}
		set
		{
			AppSettings.y("DTCSearchEngine", (int)value);
			_DTCSeachEngine = value;
			NotifyPropertyChanged("DTCSearchEngine");
		}
	}

	public bool CurrentTimeShowSeconds
	{
		get
		{
			if (!_CurrentTimeShowSeconds.HasValue)
			{
				_CurrentTimeShowSeconds = AppSettings.ad("CurrentTimeShowSeconds", def: false);
			}
			return _CurrentTimeShowSeconds.Value;
		}
		set
		{
			AppSettings.z("CurrentTimeShowSeconds", value);
			_CurrentTimeShowSeconds = value;
			NotifyPropertyChanged("CurrentTimeShowSeconds");
		}
	}

	public bool BadDeviceCAN29bitSafeMode
	{
		get
		{
			if (!_BadDeviceCAN29bitSafeMode.HasValue)
			{
				_BadDeviceCAN29bitSafeMode = AppSettings.ad("BadDeviceCAN29bitSafeMode", def: true);
			}
			return _BadDeviceCAN29bitSafeMode.Value;
		}
		set
		{
			AppSettings.z("BadDeviceCAN29bitSafeMode", value);
			_BadDeviceCAN29bitSafeMode = value;
			NotifyPropertyChanged("BadDeviceCAN29bitSafeMode");
		}
	}

	public bool RoundValuesInDataRecords
	{
		get
		{
			if (!_RoundValuesWhenExportingCSV.HasValue)
			{
				_RoundValuesWhenExportingCSV = AppSettings.ad("RoundValuesInDataRecords", def: false);
			}
			return _RoundValuesWhenExportingCSV.Value;
		}
		set
		{
			AppSettings.z("RoundValuesInDataRecords", value);
			_RoundValuesWhenExportingCSV = value;
			NotifyPropertyChanged("RoundValuesInDataRecords");
		}
	}

	public bool FontAutoScalingDashboard
	{
		get
		{
			if (!_FontAutoScalingDashboard.HasValue)
			{
				_FontAutoScalingDashboard = AppSettings.ad("FontAutoScalingDashboard", def: false);
			}
			return _FontAutoScalingDashboard.Value;
		}
		set
		{
			AppSettings.z("FontAutoScalingDashboard", value);
			_FontAutoScalingDashboard = value;
			NotifyPropertyChanged("FontAutoScalingDashboard");
		}
	}

	public bool ScrollDelaysContentTouches
	{
		get
		{
			if (!_ScrollDelaysContentTouches.HasValue)
			{
				_ScrollDelaysContentTouches = AppSettings.ad("ScrollDelaysContentTouches", def: false);
			}
			return _ScrollDelaysContentTouches.Value;
		}
		set
		{
			AppSettings.z("ScrollDelaysContentTouches", value);
			_ScrollDelaysContentTouches = value;
			NotifyPropertyChanged("ScrollDelaysContentTouches");
		}
	}

	public DroidGpsServiceTypes DroidGpsService
	{
		get
		{
			if (!_DroidGpsService.HasValue)
			{
				_DroidGpsService = (DroidGpsServiceTypes)AppSettings.ad("DroidGpsService", 0);
			}
			return _DroidGpsService.Value;
		}
		set
		{
			AppSettings.y("DroidGpsService", (int)value);
			_DroidGpsService = value;
			NotifyPropertyChanged("DroidGpsService");
		}
	}

	public double GpsMinHorizontalAccuracy
	{
		get
		{
			if (!_GpsMinHorizontalAccuracy.HasValue)
			{
				_GpsMinHorizontalAccuracy = AppSettings.ad("GpsMinHorizontalAccuracy", 40.0);
			}
			return _GpsMinHorizontalAccuracy.Value;
		}
		set
		{
			AppSettings.ab("GpsMinHorizontalAccuracy", value);
			_GpsMinHorizontalAccuracy = value;
			NotifyPropertyChanged("GpsMinHorizontalAccuracy");
		}
	}

	public double GpsMinVerticalAccuracy
	{
		get
		{
			if (!_GpsMinVerticalAccuracy.HasValue)
			{
				_GpsMinVerticalAccuracy = AppSettings.ad("GpsMinVerticalAccuracy", 50.0);
			}
			return _GpsMinVerticalAccuracy.Value;
		}
		set
		{
			AppSettings.ab("GpsMinVerticalAccuracy", value);
			_GpsMinVerticalAccuracy = value;
			NotifyPropertyChanged("GpsMinVerticalAccuracy");
		}
	}

	public double GpsMinSpeedAccuracy
	{
		get
		{
			if (!_GpsMinSpeedAccuracy.HasValue)
			{
				_GpsMinSpeedAccuracy = AppSettings.ad("GpsMinSpeedAccuracy", 2.0);
			}
			return _GpsMinSpeedAccuracy.Value;
		}
		set
		{
			AppSettings.ab("GpsMinSpeedAccuracy", value);
			_GpsMinSpeedAccuracy = value;
			NotifyPropertyChanged("GpsMinSpeedAccuracy");
		}
	}

	public bool DroidUseStoreReview
	{
		get
		{
			if (!_DroidUseStoreReview.HasValue)
			{
				_DroidUseStoreReview = AppSettings.ad("DroidUseStoreReview", def: true);
			}
			return _DroidUseStoreReview.Value;
		}
		set
		{
			AppSettings.z("DroidUseStoreReview", value);
			_DroidUseStoreReview = value;
			NotifyPropertyChanged("DroidUseStoreReview");
		}
	}

	public bool AbrpEnabled
	{
		get
		{
			if (!_AbrpEnabled.HasValue)
			{
				_AbrpEnabled = AppSettings.ad("AbrpEnabled", def: false);
			}
			return _AbrpEnabled.Value;
		}
		set
		{
			if (value != AbrpEnabled)
			{
				AppSettings.z("AbrpEnabled", value);
				_AbrpEnabled = value;
				NotifyPropertyChanged("AbrpEnabled");
			}
		}
	}

	public string AbrpVehicleToken
	{
		get
		{
			if (_AbrpVehicleToken == null)
			{
				_AbrpVehicleToken = AppSettings.ad("AbrpVehicleToken", "");
			}
			return _AbrpVehicleToken;
		}
		set
		{
			AppSettings.x("AbrpVehicleToken", value);
			_AbrpVehicleToken = value;
			NotifyPropertyChanged("AbrpVehicleToken");
		}
	}

	public bool AbrpSendLocation
	{
		get
		{
			if (!_AbrpSendLocation.HasValue)
			{
				_AbrpSendLocation = AppSettings.ad("AbrpSendLocation", def: false);
			}
			return _AbrpSendLocation.Value;
		}
		set
		{
			if (value != AbrpSendLocation)
			{
				AppSettings.z("AbrpSendLocation", value);
				_AbrpSendLocation = value;
				NotifyPropertyChanged("AbrpSendLocation");
				if (value && !UseGPS)
				{
					UseGPS = true;
				}
			}
		}
	}

	public OBDonUDSModes OBDonUDS
	{
		get
		{
			if (!_OBDonUDS.HasValue)
			{
				_OBDonUDS = (OBDonUDSModes)AppSettings.ad("OBDonUDS", 1);
			}
			return _OBDonUDS.Value;
		}
		set
		{
			AppSettings.y("OBDonUDS", (int)value);
			_OBDonUDS = value;
			NotifyPropertyChanged("OBDonUDS");
		}
	}

	public bool CANLongRequestATR0
	{
		get
		{
			if (!_CANLongRequestATR0.HasValue)
			{
				_CANLongRequestATR0 = AppSettings.ad("CANLongRequestATR0", def: true);
			}
			return _CANLongRequestATR0.Value;
		}
		set
		{
			AppSettings.z("CANLongRequestATR0", value);
			_CANLongRequestATR0 = value;
			NotifyPropertyChanged("CANLongRequestATR0");
		}
	}

	public string USBVid
	{
		get
		{
			if (_USBVid == null)
			{
				_USBVid = AppSettings.ad("USBVid", "");
			}
			return _USBVid;
		}
		set
		{
			AppSettings.x("USBVid", value);
			_USBVid = value;
			NotifyPropertyChanged("USBVid");
		}
	}

	public string USBPid
	{
		get
		{
			if (_USBPid == null)
			{
				_USBPid = AppSettings.ad("USBPid", "");
			}
			return _USBPid;
		}
		set
		{
			AppSettings.x("USBPid", value);
			_USBPid = value;
			NotifyPropertyChanged("USBPid");
		}
	}

	public int USBSpeed
	{
		get
		{
			if (!_USBSpeed.HasValue)
			{
				_USBSpeed = AppSettings.ad("USBSpeed", 38400);
			}
			return _USBSpeed.Value;
		}
		set
		{
			AppSettings.y("USBSpeed", value);
			_USBSpeed = value;
			NotifyPropertyChanged("USBSpeed");
		}
	}

	public bool DroidAutoAdjustableContentPageEnabled
	{
		get
		{
			if (!_DroidAutoAdjustableContentPageEnabled.HasValue)
			{
				_DroidAutoAdjustableContentPageEnabled = AppSettings.ad("DroidAutoAdjustableContentPageEnabled", def: true);
			}
			return _DroidAutoAdjustableContentPageEnabled.Value;
		}
		set
		{
			AppSettings.z("DroidAutoAdjustableContentPageEnabled", value);
			_DroidAutoAdjustableContentPageEnabled = value;
			NotifyPropertyChanged("DroidAutoAdjustableContentPageEnabled");
		}
	}

	public bool DroidWriteUISizeToLog
	{
		get
		{
			if (!_DroidWriteUISizeToLog.HasValue)
			{
				_DroidWriteUISizeToLog = AppSettings.ad("DroidWriteUISizeToLog", def: false);
			}
			return _DroidWriteUISizeToLog.Value;
		}
		set
		{
			AppSettings.z("DroidWriteUISizeToLog", value);
			_DroidWriteUISizeToLog = value;
			NotifyPropertyChanged("DroidWriteUISizeToLog");
		}
	}

	public bool DroidGWMRemoveSideBar
	{
		get
		{
			if (!_DroidGWMRemoveSideBar.HasValue)
			{
				_DroidGWMRemoveSideBar = AppSettings.ad("DroidGWMRemoveSideBar", def: false);
			}
			return _DroidGWMRemoveSideBar.Value;
		}
		set
		{
			if (value != DroidGWMRemoveSideBar)
			{
				AppSettings.z("DroidGWMRemoveSideBar", value);
				_DroidGWMRemoveSideBar = value;
				NotifyPropertyChanged("DroidGWMRemoveSideBar");
				if (OperatingSystem.IsAndroid())
				{
					PlatformHelper.DroidService?.ApplyGWMFullscreen(value);
				}
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public static void Reload()
	{
		_Current = new SharedSettings();
		CustomPIDViewModel.ReloadAll();
	}

	public static void ResetCarSettingsToDefault()
	{
		IEnumerable<PropertyInfo> enumerable = from propertyInfo in typeof(SharedSettings).GetProperties()
			where !propertyInfo.GetCustomAttributes(typeof(JsonIgnoreAttribute), inherit: false).Any()
			select propertyInfo;
		y y2 = new y();
		if (y2.j("ProfilePIDsCollection"))
		{
			y2.k("ProfilePIDsCollection");
		}
		if (y2.j("ProfilePIDsCollection2"))
		{
			y2.k("ProfilePIDsCollection2");
		}
		if (y2.j("CustomPIDsCollection"))
		{
			y2.k("CustomPIDsCollection");
		}
		CustomPIDViewModel.ReloadAll();
		foreach (PropertyInfo item in enumerable)
		{
			try
			{
				if (y2.j(item.Name))
				{
					y2.k(item.Name);
				}
			}
			catch (Exception)
			{
			}
		}
		Reload();
	}

	protected virtual void NotifyPropertyChanged(string PropertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
	}

	private async Task RequestLocationPermissionAsync()
	{
		if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted)
		{
			return;
		}
		try
		{
			if (await Permissions.RequestAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
			{
				UseGPS = false;
			}
		}
		catch (Exception)
		{
		}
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
		if (string.IsNullOrEmpty(input))
		{
			return input;
		}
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

	public string GetATST()
	{
		return ATSTIdx switch
		{
			0 => "", 
			1 => "00", 
			2 => "08", 
			3 => "16", 
			4 => "32", 
			5 => "48", 
			6 => "64", 
			7 => "96", 
			8 => "FF", 
			_ => "", 
		};
	}

	public PID GetInjectorPID()
	{
		if (InjectorPid == 122)
		{
			return App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 122);
		}
		CustomPID customPID = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID2) => customPID2.Id == InjectorPid);
		if (customPID != null)
		{
			return customPID;
		}
		customPID = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID2) => customPID2.Id == InjectorPid);
		if (customPID != null)
		{
			return customPID;
		}
		return App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 122);
	}

	public async Task SendDebugEmail()
	{
		try
		{
			string text = " (" + Device.RuntimePlatform + ")";
			EmailMessage emailMessage = new EmailMessage(text, await GetSettingsReport(), "admin@carscanner.info");
			emailMessage.BodyFormat = EmailBodyFormat.PlainText;
			if (!string.IsNullOrEmpty(LastException))
			{
				emailMessage.Subject = "Car Scanner Crash log " + emailMessage.Subject;
				emailMessage.Body = emailMessage.Body + "\r\n" + LastException;
			}
			else
			{
				emailMessage.Subject = "Car Scanner user feedback" + emailMessage.Subject;
			}
			try
			{
				PCLDebugStream.CurrentInstance.Flush();
				PCLDebugStream.CurrentInstance.Close();
			}
			catch (Exception)
			{
			}
			string filepath = PCLDebugStream.GetFilepath();
			if (File.Exists(filepath))
			{
				emailMessage.Attachments.Add(new EmailAttachment(filepath));
			}
			await Email.ComposeAsync(emailMessage);
		}
		catch (Exception ex2)
		{
			_ = ex2;
			try
			{
				await (App.GetCurrentPage()?.DisplayAlert("Error creating email", "Please send email to:\nadmin@carscanner.info", "OK"));
			}
			catch (Exception)
			{
			}
		}
	}

	public async Task<string> GetSettingsReport()
	{
		StringBuilder sb = new StringBuilder(256);
		sb.Append("\r\n[Car Scanner settings:]\n");
		sb.Append("\r\nVersion=" + App.Version + "/" + App.Build);
		sb.Append("\r\nPrVersion=" + ProfileV2Model.GetCurrentVersion());
		sb.Append("\r\nOS version=" + DeviceInfo.VersionString);
		sb.Append("\r\nPlatform=" + DeviceInfo.Platform);
		sb.Append("\r\nIdiom=" + DeviceInfo.Idiom);
		sb.Append("\r\nDeviceModel=" + DeviceInfo.Model);
		sb.Append("\r\nDeviceManufacturer=" + DeviceInfo.Manufacturer + "\r\n");
		try
		{
			sb.Append("\r\nOrigCulture=" + App.LocalizationManager.DefaultCulture.ToString());
			sb.Append("\r\nOrigUICulture=" + App.LocalizationManager.CurrentCulture.ToString());
		}
		catch (Exception)
		{
		}
		if (OperatingSystem.IsAndroid())
		{
			sb.Append("\r\nLocationPermission=" + PlatformHelper.DroidService.HasLocationPermission + "\r\n");
			sb.Append("StoragePermission=" + PlatformHelper.DroidService.HasStoragePermission + "\r\n");
			sb.Append("BluetoothPermission=" + PlatformHelper.DroidService.HasBluetoothPermission + "\r\n");
			if (PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
			{
				sb.Append("NearbyDevicesPermission=" + await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async());
			}
		}
		else
		{
			sb.Append("\r\nRunningOnMac=" + PlatformHelper.IOSService.IsiOSApplicationOnMac);
		}
		if (OperatingSystem.IsAndroid())
		{
			string text = PlatformHelper.DroidService?.GetInstallSourceString();
			sb.Append("\r\n" + text + "\r\n");
		}
		switch (PlatformHelper.AppMarket)
		{
		case Markets.HMS:
			sb.Append("#HUAWEI");
			break;
		case Markets.RUS:
			sb.Append("#RUS");
			break;
		case Markets.Rustore:
			sb.Append("#RuStore");
			break;
		case Markets.GooglePlay:
			sb.Append("#Gplay");
			break;
		case Markets.AppStore:
			sb.Append("#iOS");
			break;
		}
		sb.Append("\r\nATST=");
		sb.Append(GetATST());
		sb.Append("\r\n");
		sb.Append("P=");
		sb.Append(AdsProductPurchased.ToString());
		sb.Append("\r\n");
		sb.Append("FPGC=");
		sb.Append(FreePeriodGoodConnections.ToString());
		sb.Append("\r\n");
		sb.Append("CC=");
		sb.Append(CodingsCounter.ToString());
		sb.Append("\r\n");
		foreach (PropertyInfo item in from propertyInfo in GetType().GetProperties()
			orderby propertyInfo.Name == "SelectedBrand" descending, propertyInfo.Name == "SelectedProfileV2Name" descending, propertyInfo.Name == "ConnectionType" descending, propertyInfo.Name == "FuelFlowCalculationScheme" descending, propertyInfo.Name == "FuelFlowCalculationSchemeIdx" descending, propertyInfo.Name == "FuelType" descending, propertyInfo.Name
			select propertyInfo)
		{
			try
			{
				if (!SkipListBase.Contains(item.Name) && (!OperatingSystem.IsIOS() || (!item.Name.StartsWith("android", StringComparison.InvariantCultureIgnoreCase) && !item.Name.StartsWith("droid", StringComparison.InvariantCultureIgnoreCase))))
				{
					sb.Append(item.Name);
					sb.Append("=");
					object value = item.GetValue(this);
					sb.Append((value == null) ? "null" : value.ToString());
					sb.Append("\r\n");
				}
			}
			catch (Exception)
			{
			}
		}
		try
		{
			string text2 = "\r\nOverride_roles=";
			foreach (int key in PIDOverrideDictionary.Instance.Keys)
			{
				PIDOverride pIDOverride = PIDOverrideDictionary.Instance[key];
				if (pIDOverride != null)
				{
					text2 += $"{pIDOverride.ID}={pIDOverride.Role};";
				}
			}
			foreach (CustomPID item2 in CustomPIDViewModel.CurrentCustom.PidCollection)
			{
				if (item2 != null && item2.Role != Roles.UNDEFINED)
				{
					text2 += $"{item2.Id}={item2.Role};";
				}
			}
			text2 += "\r\n";
			sb.Append(text2);
		}
		catch (Exception)
		{
		}
		try
		{
			if (CustomPIDViewModel.DisabledProfile.PidCollection != null && CustomPIDViewModel.DisabledProfile.PidCollection.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder(CustomPIDViewModel.DisabledProfile.PidCollection.Count + 1);
				stringBuilder.Append("\r\nDisabledPIDs: ");
				foreach (CustomPID item3 in CustomPIDViewModel.DisabledProfile.PidCollection)
				{
					stringBuilder.Append(item3.Id + ";");
				}
				sb.Append(stringBuilder.ToString());
			}
		}
		catch (Exception)
		{
		}
		return sb.ToString();
	}
}
