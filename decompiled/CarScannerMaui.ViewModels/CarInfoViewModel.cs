using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.ViewModels;

public class CarInfoViewModel : INotifyPropertyChanged, IDisposable
{
	private string _VIN = "";

	private bool _IsVINAvailable;

	private string _CalibrationId = "";

	private bool _IsCalibrationIdAvailable;

	private string _ECUName = "";

	private bool _IsECUNameAvailable;

	private string _OBDProtocol = "";

	private bool _CurrentDriveCycleSupported;

	private bool _StatusSinceDTCSupported;

	private string _VehicleManufacturerECUHardwareNumber = "";

	private string _SystemSupplierECUHardwareNumber = "";

	private string _SystemSupplierECUHardwareVersion = "";

	private string _SystemSupplierECUSoftwareNumber = "";

	private string _SystemSupplierECUSoftwareVersion = "";

	private string _ExhaustRegulationOrTypeApprovalNumber = "";

	private string _SystemNameOrEngineType = "";

	private string _RepairShopCodeOrTesterSerialNumber = "";

	private string _ProgrammingDate = "";

	private bool _IsStatisticsAvailable;

	private ObservableCollection<TestGroup> _TestsCollection = new ObservableCollection<TestGroup>();

	private TestGroup _CurrentCycleTestInfo = new TestGroup(Translate.GetString("EmissionTests_CurrentDriveCycle"));

	private TestGroup _SinceDTCClearedTestInfo = new TestGroup(Translate.GetString("EmissionTests_SinceDTCReset"));

	public bool IsRefreshing { get; set; }

	public ICommand FullRefreshCommand => new Command(async (object obj) =>
	{
		IsRefreshing = true;
		NotifyPropertyChanged("IsRefreshing");
		await Load(LoadTests: true, TimeSpan.FromSeconds(10L));
		IsRefreshing = false;
		NotifyPropertyChanged("IsRefreshing");
	});

	public string VIN
	{
		get
		{
			return _VIN;
		}
		set
		{
			_VIN = value;
			if (string.IsNullOrEmpty(value))
			{
				IsVINAvailable = false;
			}
			else
			{
				IsVINAvailable = true;
			}
			NotifyPropertyChanged("VIN");
			CarPlayManager.Instance?.OnVINLoaded(VIN);
		}
	}

	public bool IsVINAvailable
	{
		get
		{
			return _IsVINAvailable;
		}
		set
		{
			_IsVINAvailable = value;
			NotifyPropertyChanged("IsVINAvailable");
		}
	}

	public string CalibrationId
	{
		get
		{
			return _CalibrationId;
		}
		set
		{
			_CalibrationId = value;
			if (string.IsNullOrEmpty(value))
			{
				IsCalibrationIdAvailable = false;
			}
			else
			{
				IsCalibrationIdAvailable = true;
			}
			NotifyPropertyChanged("CalibrationId");
		}
	}

	public bool IsCalibrationIdAvailable
	{
		get
		{
			return _IsCalibrationIdAvailable;
		}
		set
		{
			_IsCalibrationIdAvailable = value;
			NotifyPropertyChanged("IsCalibrationIdAvailable");
		}
	}

	public string ECUName
	{
		get
		{
			return _ECUName;
		}
		set
		{
			_ECUName = value;
			if (string.IsNullOrEmpty(value))
			{
				IsECUNameAvailable = false;
			}
			else
			{
				IsECUNameAvailable = true;
			}
			NotifyPropertyChanged("ECUName");
		}
	}

	public bool IsECUNameAvailable
	{
		get
		{
			return _IsECUNameAvailable;
		}
		set
		{
			_IsECUNameAvailable = value;
			NotifyPropertyChanged("IsECUNameAvailable");
		}
	}

	public string OBDProtocol
	{
		get
		{
			return _OBDProtocol;
		}
		set
		{
			_OBDProtocol = value;
			NotifyPropertyChanged("OBDProtocol");
		}
	}

	public bool CurrentDriveCycleSupported
	{
		get
		{
			return _CurrentDriveCycleSupported;
		}
		set
		{
			_CurrentDriveCycleSupported = value;
			NotifyPropertyChanged("CurrentDriveCycleSupported");
		}
	}

	public bool StatusSinceDTCSupported
	{
		get
		{
			return _StatusSinceDTCSupported;
		}
		set
		{
			_StatusSinceDTCSupported = value;
			NotifyPropertyChanged("StatusSinceDTCSupported");
		}
	}

	public string VehicleManufacturerECUHardwareNumber
	{
		get
		{
			return _VehicleManufacturerECUHardwareNumber;
		}
		set
		{
			_VehicleManufacturerECUHardwareNumber = value;
			NotifyPropertyChanged("VehicleManufacturerECUHardwareNumber");
		}
	}

	public string SystemSupplierECUHardwareNumber
	{
		get
		{
			return _SystemSupplierECUHardwareNumber;
		}
		set
		{
			_SystemSupplierECUHardwareNumber = value;
			NotifyPropertyChanged("SystemSupplierECUHardwareNumber");
		}
	}

	public string SystemSupplierECUHardwareVersion
	{
		get
		{
			return _SystemSupplierECUHardwareVersion;
		}
		set
		{
			_SystemSupplierECUHardwareVersion = value;
			NotifyPropertyChanged("SystemSupplierECUHardwareVersion");
		}
	}

	public string SystemSupplierECUSoftwareNumber
	{
		get
		{
			return _SystemSupplierECUSoftwareNumber;
		}
		set
		{
			_SystemSupplierECUSoftwareNumber = value;
			NotifyPropertyChanged("SystemSupplierECUSoftwareNumber");
		}
	}

	public string SystemSupplierECUSoftwareVersion
	{
		get
		{
			return _SystemSupplierECUSoftwareVersion;
		}
		set
		{
			_SystemSupplierECUSoftwareVersion = value;
			NotifyPropertyChanged("SystemSupplierECUSoftwareVersion");
		}
	}

	public string ExhaustRegulationOrTypeApprovalNumber
	{
		get
		{
			return _ExhaustRegulationOrTypeApprovalNumber;
		}
		set
		{
			_ExhaustRegulationOrTypeApprovalNumber = value;
			NotifyPropertyChanged("ExhaustRegulationOrTypeApprovalNumber");
		}
	}

	public string SystemNameOrEngineType
	{
		get
		{
			return _SystemNameOrEngineType;
		}
		set
		{
			_SystemNameOrEngineType = value;
			NotifyPropertyChanged("SystemNameOrEngineType");
		}
	}

	public string RepairShopCodeOrTesterSerialNumber
	{
		get
		{
			return _RepairShopCodeOrTesterSerialNumber;
		}
		set
		{
			_RepairShopCodeOrTesterSerialNumber = value;
			NotifyPropertyChanged("RepairShopCodeOrTesterSerialNumber");
		}
	}

	public string ProgrammingDate
	{
		get
		{
			return _ProgrammingDate;
		}
		set
		{
			_ProgrammingDate = value;
			NotifyPropertyChanged("ProgrammingDate");
		}
	}

	public bool IsStatisticsAvailable
	{
		get
		{
			return _IsStatisticsAvailable;
		}
		set
		{
			if (_IsStatisticsAvailable != value)
			{
				_IsStatisticsAvailable = value;
				NotifyPropertyChanged("IsStatisticsAvailable");
			}
		}
	}

	public ObservableCollection<TestGroup> TestsCollection => _TestsCollection;

	public TestGroup CurrentCycleTestInfo => _CurrentCycleTestInfo;

	public TestGroup SinceDTCClearedTestInfo => _SinceDTCClearedTestInfo;

	public event PropertyChangedEventHandler PropertyChanged;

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

	public CarInfoViewModel()
	{
		TestsCollection.Add(SinceDTCClearedTestInfo);
		_VIN = "";
		_ECUName = "";
		_CalibrationId = "";
		_OBDProtocol = "";
	}

	public void Reset()
	{
		TestsCollection.Clear();
		TestsCollection.Add(SinceDTCClearedTestInfo);
		IsVINAvailable = false;
		IsECUNameAvailable = false;
		IsCalibrationIdAvailable = false;
		VIN = "";
		ECUName = "";
		CalibrationId = "";
		VehicleManufacturerECUHardwareNumber = "";
		SystemNameOrEngineType = "";
		SystemSupplierECUHardwareNumber = "";
		SystemSupplierECUHardwareVersion = "";
		SystemSupplierECUSoftwareNumber = "";
		SystemSupplierECUSoftwareVersion = "";
		ExhaustRegulationOrTypeApprovalNumber = "";
		RepairShopCodeOrTesterSerialNumber = "";
		ProgrammingDate = "";
		IsStatisticsAvailable = false;
		OBDProtocol = GetProtocolStringFromId(SharedSettings.Current.ProtocolNumber);
		IsStatisticsAvailable = false;
	}

	private void PID_ValueChanged(object sender, PID e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				PIDWithStringValue pIDWithStringValue;
				string command;
				if (e is PIDWithStringValue)
				{
					pIDWithStringValue = e as PIDWithStringValue;
					pIDWithStringValue.ValueChanged -= PID_ValueChanged;
					command = pIDWithStringValue.Command;
					if (command != null)
					{
						int length = command.Length;
						if (length != 4)
						{
							if (length == 6)
							{
								char c2 = command[5];
								if (c2 != '2')
								{
									if (c2 != '4')
									{
										if (c2 == 'A' && command == "22F80A")
										{
											goto IL_0149;
										}
									}
									else if (command == "22F804")
									{
										goto IL_0133;
									}
								}
								else if (command == "22F802")
								{
									goto IL_011d;
								}
							}
						}
						else
						{
							switch (command[3])
							{
							case '2':
								break;
							case '4':
								goto IL_00b1;
							case 'A':
								goto IL_00c3;
							case '0':
								if (command == "1A90" && string.IsNullOrEmpty(VIN))
								{
									VIN = pIDWithStringValue.Value;
								}
								goto IL_0290;
							default:
								goto IL_0290;
							}
							if (command == "0902")
							{
								goto IL_011d;
							}
						}
					}
				}
				else if (e is PID_Status)
				{
					PID_Status pID_Status = e as PID_Status;
					if (pID_Status.Id == 2)
					{
						SinceDTCClearedTestInfo.Clear();
						ECUTest[] eCUTests = pID_Status.Value.ECUTests;
						foreach (ECUTest item in eCUTests)
						{
							SinceDTCClearedTestInfo.Add(item);
						}
						StatusSinceDTCSupported = true;
					}
					else
					{
						if (!TestsCollection.Contains(CurrentCycleTestInfo))
						{
							TestsCollection.Add(CurrentCycleTestInfo);
						}
						CurrentCycleTestInfo.Clear();
						ECUTest[] eCUTests = pID_Status.Value.ECUTests;
						foreach (ECUTest item2 in eCUTests)
						{
							CurrentCycleTestInfo.Add(item2);
						}
						CurrentDriveCycleSupported = true;
					}
				}
				goto IL_0290;
				IL_0149:
				ECUName = pIDWithStringValue.Value;
				goto IL_0290;
				IL_0133:
				CalibrationId = pIDWithStringValue.Value;
				goto IL_0290;
				IL_00c3:
				if (command == "090A")
				{
					goto IL_0149;
				}
				goto IL_0290;
				IL_011d:
				VIN = pIDWithStringValue.Value;
				goto IL_0290;
				IL_00b1:
				if (command == "0904")
				{
					goto IL_0133;
				}
				goto IL_0290;
				IL_0290:
				e.ValueChanged -= PID_ValueChanged;
			}
			catch (Exception)
			{
			}
		});
	}

	public async Task Load(bool LoadTests, TimeSpan timeOut)
	{
		if (!OBDReaderSimulator.Current.IsActive)
		{
			LifecycleLogger.Log($"CarInfoModel->Load({LoadTests}): Started", "Load", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\ViewModels\\CarInfoViewModel.cs", 450, writeToLog: true);
			IsVINAvailable = false;
			IsECUNameAvailable = false;
			IsCalibrationIdAvailable = false;
			ECUName = "";
			VIN = "";
			CalibrationId = "";
			if (SharedSettings.Current.DaihatsuKLine)
			{
				return;
			}
			try
			{
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 242).ValueChanged -= PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 243).ValueChanged -= PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 244).ValueChanged -= PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 2).ValueChanged -= PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 89).ValueChanged -= PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 242).ValueChanged += PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 243).ValueChanged += PID_ValueChanged;
				App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 244).ValueChanged += PID_ValueChanged;
				if (SharedSettings.Current.Mode01Prefix == "22F4")
				{
					App.OBDReader.AddRequestToQueue("22F802");
					App.OBDReader.AddRequestToQueue("22F804");
					App.OBDReader.AddRequestToQueue("22F80A");
				}
				else
				{
					App.OBDReader.AddRequestToQueue("0902");
					App.OBDReader.AddRequestToQueue("0904");
					App.OBDReader.AddRequestToQueue("090A");
				}
				IsStatisticsAvailable = false;
				if (LoadTests)
				{
					App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 2).ValueChanged += PID_ValueChanged;
					App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 89).ValueChanged += PID_ValueChanged;
					App.OBDReader.AddRequestToQueue(SharedSettings.Current.Mode01Prefix + "01");
					App.OBDReader.AddRequestToQueue(SharedSettings.Current.Mode01Prefix + "41");
				}
			}
			catch (Exception)
			{
			}
			OBDProtocol = GetProtocolStringFromId(App.OBDReader.CurrentProtocolNumber);
			try
			{
				await App.OBDReader.WaitForCommandQueue().TimeoutAfter(timeOut);
			}
			catch (Exception)
			{
			}
			LifecycleLogger.Log($"CarInfoModel->Load({LoadTests}): Finished", "Load", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\ViewModels\\CarInfoViewModel.cs", 516, writeToLog: true);
			return;
		}
		VIN = "WP0ZZZ99ZTS392124";
		ECUName = "Random engine ECU";
		CalibrationId = "1234567890A";
		OBDProtocol = GetProtocolStringFromId(SharedSettings.Current.ProtocolNumber);
		try
		{
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 242).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 243).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 244).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 2).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 89).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 242).ValueChanged += PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 243).ValueChanged += PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 244).ValueChanged += PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 2).ValueChanged += PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 89).ValueChanged += PID_ValueChanged;
		}
		catch (Exception)
		{
		}
	}

	private string GetProtocolStringFromId(int id)
	{
		return id switch
		{
			0 => "Auto", 
			1 => "SAE J1850 PWM (41.6 kbaud)", 
			2 => "SAE J1850 VPM (10.4 kbaud)", 
			3 => "ISO 9141-2 (5 baud init, 10.4 kbaud)", 
			4 => "ISO 14230-4 KWP (5 baud init, 10.4 kbaud)", 
			5 => "ISO 14230-4 KWP (fast baud init, 10.4 kbaud)", 
			6 => "ISO 15765-4 CAN (11 bit ID, 500 kbaud)", 
			7 => "ISO 15765-4 CAN (29 bit ID, 500 kbaud)", 
			8 => "ISO 15765-4 CAN (11 bit ID, 250 kbaud)", 
			9 => "ISO 15765-4 CAN (29 bit ID, 250 kbaud)", 
			10 => "SAE J1939 CAN (11 bit ID, 125 kbaud)", 
			_ => "Unknown", 
		};
	}

	public void Dispose()
	{
		try
		{
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 242).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 243).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 244).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 2).ValueChanged -= PID_ValueChanged;
			App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 89).ValueChanged -= PID_ValueChanged;
		}
		catch (Exception)
		{
		}
	}

	private void CarInfoViewModel_PID0908_ValueChanged(object sender, PID e)
	{
		if (e is IPIDFloatValue && !double.IsNaN(((IPIDFloatValue)e).Value))
		{
			IsStatisticsAvailable = true;
		}
	}
}
