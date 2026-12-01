using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.DTC;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;
using CarScannerMaui.OBD2.PIDS.InternalActions;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;

namespace CarScannerMaui.OBD2;

public class CarData
{
	public bool EmptyPIDsCreated;

	public bool IsPIDTestingMode;

	public bool ShouldSetAsAvailable;

	public ObservableCollection<Mode6Test> Mode06TestCollection;

	private List<PID> _LiveDataPIDs;

	public List<PID> Mode02PIDs;

	public List<PID> NissanConsultPIDs;

	private object createLockObject = new object();

	public const int LOWEST_NISSAN_ID = 250;

	public const int HIGHEST_NISSAN_ID = 542;

	private object dtc_lock = new object();

	private Dictionary<Roles, IPIDFloatValue> _findByRoleCache = new Dictionary<Roles, IPIDFloatValue>();

	private object _findByRoleLockObj = new object();

	private Dictionary<int, IPID> _findByIdCacheDict = new Dictionary<int, IPID>();

	private object _idCacheLockObject = new object();

	private Dictionary<string, IPID> _findByNameCacheDict = new Dictionary<string, IPID>();

	private object _nameCacheLockObject = new object();

	public AbrpTelemetryBuffer AbrpBuffer { get; private set; } = new AbrpTelemetryBuffer();

	public ConcurrentQueue<DTCItemV2> DTCs { get; private set; } = new ConcurrentQueue<DTCItemV2>();

	public DataRecorderV2 Recorder { get; set; }

	public List<PID> LiveDataPIDs
	{
		get
		{
			if (_LiveDataPIDs == null)
			{
				_LiveDataPIDs = new List<PID>(600);
				CreateEmptyPIDS();
			}
			return _LiveDataPIDs;
		}
		set
		{
			_LiveDataPIDs = value;
		}
	}

	public int FreezeFrameNumber { get; set; }

	private event CarDataChanged CarDataChanged;

	public CarData()
	{
		NissanConsultPIDs = new List<PID>();
		FreezeFrameNumber = 0;
		LiveDataPIDs = new List<PID>();
	}

	private void OnCarDataChanged(PID PIDChanged)
	{
		CarDataChanged myEvent = CarDataChanged;
		if (myEvent != null)
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				myEvent(PIDChanged);
			});
		}
	}

	public void CreateEmptyPIDS()
	{
		lock (createLockObject)
		{
			CreateMode01PIDs();
			LiveDataPIDs.Add(PIDWithStringValue.PID0902_VIN());
			LiveDataPIDs.Add(PIDWithStringValue.PID0904_CalibrationID());
			LiveDataPIDs.Add(PIDWithStringValue.PID090A_EcuName());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A90_KWP_VIN());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A91_KWP_VehicleManufacturerECUHardwareNumber());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A92_KWP_SystemSupplierECUHardwareNumber());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A93_KWP_SystemSupplierECUHardwareVersion());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A94_KWP_SystemSupplierECUSoftwareNumber());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A95_KWP_SystemSupplierECUSoftwareVersion());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A96_KWP_ExhaustRegulationOrTypeApprovalNumber());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A97_KWP_SystemNameOrEngineType());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A98_KWP_RepairShopCodeOrTesterSerialNumber());
			LiveDataPIDs.Add(PIDWithStringValue.PID1A99_KWP_ProgrammingDate());
			if (SharedSettings.Current.DaihatsuKLine)
			{
				ApplyDaihatsuFix();
				CreateCalculatedPIDs();
			}
			else
			{
				ApplyMode01Prefix();
				CreateCalculatedPIDs();
			}
			CreateMode02PIDs();
			Mode06TestCollection = new ObservableCollection<Mode6Test>();
		}
	}

	private void ResetAvailablePids(List<PID> pid_dict)
	{
		foreach (PID item in pid_dict)
		{
			if (item != null && !(item is CustomPID))
			{
				item.IsAvailable = false;
			}
		}
	}

	public void ResetAvailablePids()
	{
		AbrpTelemetryBuffer abrpBuffer = AbrpBuffer;
		AbrpBuffer = new AbrpTelemetryBuffer();
		abrpBuffer.Dispose();
		_findByIdCacheDict.Clear();
		IsPIDTestingMode = false;
		AddOrRemoveNissanConsultPIDsV2(App.OBDReader.IsNissanConsult2Protocol);
		ResetAvailablePids(LiveDataPIDs);
		if (NissanConsultPIDs != null)
		{
			ResetAvailablePids(NissanConsultPIDs);
		}
		ResetAvailablePids(Mode02PIDs);
		MainThread.InvokeOnMainThreadAsync(() =>
		{
			Mode06TestCollection.Clear();
		});
		PIDWithFloatValueFormula.ResetScalingToDefaults();
		ShouldSetAsAvailable = false;
	}

	public void InitializeCalculatedPIDs()
	{
		try
		{
			DriveStats.Update();
		}
		catch (Exception)
		{
		}
		foreach (CalculatedPIDV2 item in (from pID in LiveDataPIDs
			where pID is CalculatedPIDV2
			select pID as CalculatedPIDV2).ToList())
		{
			try
			{
				item.Initialize();
			}
			catch (Exception ex2)
			{
				App.OBDReader?.DebugWrite("\r\n[InitializeCalculatedPIDs->exc: " + ex2.ToString() + "]\r\n");
			}
		}
	}

	private void CreateCalculatedPIDs()
	{
		try
		{
			if ((SharedSettings.Current.SelectedProfileV2Name != null && SharedSettings.Current.SelectedProfileV2Name.Contains("SSM2")) || (SharedSettings.Current.SelectedProfileName != null && SharedSettings.Current.SelectedProfileName.Contains("SSM2")))
			{
				LiveDataPIDs.Add(PID_SubaruSSM2DoublePID.SSM2_RPM());
				LiveDataPIDs.Add(PID_SubaruSSM2DoublePID.SSM2_MAF());
				LiveDataPIDs.Add(PID_SubaruSSM2DoublePID.SSM2_O2S1());
				LiveDataPIDs.Add(PID_SubaruSSM2DoublePID.SSM2_O2S2());
				LiveDataPIDs.Add(PID_SubaruSSM2DoublePID.SSM2_O2S3());
				LiveDataPIDs.Add(PID_SubaruSSM2DoublePID.SSM2_ATF_DeteriorationDegree());
				LiveDataPIDs.AddRange(PID_SubaruSSM2DoublePID.GET_SSM2_PIDS());
			}
			PID_EconomizerFSSandThrottlePosition pID_EconomizerFSSandThrottlePosition = new PID_EconomizerFSSandThrottlePosition(0)
			{
				Id = 229
			};
			LiveDataPIDs.Add(pID_EconomizerFSSandThrottlePosition);
			PID_InstantFuelRate pID_InstantFuelRate = new PID_InstantFuelRate(pID_EconomizerFSSandThrottlePosition)
			{
				Id = 230
			};
			LiveDataPIDs.Add(pID_InstantFuelRate);
			PID_InstantFuelConsumption item = new PID_InstantFuelConsumption(pID_InstantFuelRate)
			{
				Id = 231
			};
			LiveDataPIDs.Add(item);
			PID_TotalFuelUsed pID_TotalFuelUsed = new PID_TotalFuelUsed(pID_InstantFuelRate)
			{
				Id = 232
			};
			LiveDataPIDs.Add(pID_TotalFuelUsed);
			PID_TotalDistance pID_TotalDistance = new PID_TotalDistance
			{
				Id = 235
			};
			LiveDataPIDs.Add(pID_TotalDistance);
			PID_AvgSpeed item2 = new PID_AvgSpeed(pID_TotalDistance)
			{
				Id = 233
			};
			LiveDataPIDs.Add(item2);
			PID_AVGFuelConsumption pID_AVGFuelConsumption = new PID_AVGFuelConsumption(pID_TotalDistance, pID_TotalFuelUsed)
			{
				Id = 234
			};
			LiveDataPIDs.Add(pID_AVGFuelConsumption);
			PID_AccelerationFromSpeed pID_AccelerationFromSpeed = new PID_AccelerationFromSpeed
			{
				Id = 236
			};
			LiveDataPIDs.Add(pID_AccelerationFromSpeed);
			PID_CalculatedBoost item3 = new PID_CalculatedBoost
			{
				Id = 237
			};
			LiveDataPIDs.Add(item3);
			PID_PowerFromFuelConsumption pID_PowerFromFuelConsumption = new PID_PowerFromFuelConsumption(pID_InstantFuelRate)
			{
				Id = 238
			};
			LiveDataPIDs.Add(pID_PowerFromFuelConsumption);
			if (SharedSettings.Current.ShowExperimental)
			{
				PID_PowerFromAcceleration item4 = new PID_PowerFromAcceleration(pID_AccelerationFromSpeed)
				{
					Id = 239
				};
				LiveDataPIDs.Add(item4);
				PID_TorqueFromPower_Fuel item5 = new PID_TorqueFromPower_Fuel(pID_PowerFromFuelConsumption)
				{
					Id = 240
				};
				LiveDataPIDs.Add(item5);
			}
			PID_FuelMoney pID_FuelMoney = new PID_FuelMoney(pID_TotalFuelUsed)
			{
				Id = 633
			};
			LiveDataPIDs.Add(pID_FuelMoney);
			PID_TotalDistance_AllTime pID_TotalDistance_AllTime = new PID_TotalDistance_AllTime
			{
				Id = 630
			};
			LiveDataPIDs.Add(pID_TotalDistance_AllTime);
			PID_TotalFuelUsed_AllTime pID_TotalFuelUsed_AllTime = new PID_TotalFuelUsed_AllTime(pID_TotalFuelUsed)
			{
				Id = 631
			};
			LiveDataPIDs.Add(pID_TotalFuelUsed_AllTime);
			PID_AvgFuelConsumptionStatistics_AllTime item6 = new PID_AvgFuelConsumptionStatistics_AllTime(pID_TotalFuelUsed_AllTime, pID_TotalDistance_AllTime)
			{
				Id = 632
			};
			LiveDataPIDs.Add(item6);
			PID_FuelMoney_AllTime item7 = new PID_FuelMoney_AllTime(pID_FuelMoney)
			{
				Id = 634
			};
			LiveDataPIDs.Add(item7);
			PID_TotalDistance_Today pID_TotalDistance_Today = new PID_TotalDistance_Today();
			LiveDataPIDs.Add(pID_TotalDistance_Today);
			PID_TotalFuelUsed_Today pID_TotalFuelUsed_Today = new PID_TotalFuelUsed_Today(pID_TotalFuelUsed);
			LiveDataPIDs.Add(pID_TotalFuelUsed_Today);
			PID_AvgFuelConsumptionStatistics_Today item8 = new PID_AvgFuelConsumptionStatistics_Today(pID_TotalFuelUsed_Today, pID_TotalDistance_Today);
			LiveDataPIDs.Add(item8);
			PID_FuelMoney_Today item9 = new PID_FuelMoney_Today(pID_FuelMoney);
			LiveDataPIDs.Add(item9);
			PID_TotalDistance_ThisWeek pID_TotalDistance_ThisWeek = new PID_TotalDistance_ThisWeek();
			LiveDataPIDs.Add(pID_TotalDistance_ThisWeek);
			PID_TotalFuelUsed_ThisWeek pID_TotalFuelUsed_ThisWeek = new PID_TotalFuelUsed_ThisWeek(pID_TotalFuelUsed);
			LiveDataPIDs.Add(pID_TotalFuelUsed_ThisWeek);
			PID_AvgFuelConsumptionStatistics_ThisWeek item10 = new PID_AvgFuelConsumptionStatistics_ThisWeek(pID_TotalFuelUsed_ThisWeek, pID_TotalDistance_ThisWeek);
			LiveDataPIDs.Add(item10);
			PID_FuelMoney_ThisWeek item11 = new PID_FuelMoney_ThisWeek(pID_FuelMoney);
			LiveDataPIDs.Add(item11);
			LiveDataPIDs.Add(new PID_DistanceToEmpty
			{
				Id = 635
			});
			LiveDataPIDs.Add(new PID_EV_BatteryPower
			{
				Id = 801
			});
			LiveDataPIDs.Add(new PID_EV_MaxCellVoltage
			{
				Id = 802
			});
			LiveDataPIDs.Add(new PID_EV_MinCellVoltage
			{
				Id = 803
			});
			LiveDataPIDs.Add(new PID_EV_CharghingPower
			{
				Id = 805
			});
			PID_AvgFuelConsumption10Seconds item12 = new PID_AvgFuelConsumption10Seconds(pID_AVGFuelConsumption)
			{
				Id = 804
			};
			LiveDataPIDs.Add(item12);
			PID_FuelLevelLiters item13 = new PID_FuelLevelLiters();
			LiveDataPIDs.Add(item13);
			PID_PowerFromAir item14 = new PID_PowerFromAir();
			LiveDataPIDs.Add(item14);
			LiveDataPIDs.Add(new PID_EV_InstantEnergyConsumptionKWH());
			LiveDataPIDs.Add(new PID_EV_InstantConsumptio_DIST_KWH());
			LiveDataPIDs.Add(new PID_EV_InstantConsumption_KWH_100KM());
			PID_RpmX1000 item15 = new PID_RpmX1000
			{
				Id = 900
			};
			LiveDataPIDs.Add(item15);
			PID_FreeSpaceInFuelTank item16 = new PID_FreeSpaceInFuelTank
			{
				Id = 901
			};
			LiveDataPIDs.Add(item16);
			PID_PowerFromRPMAndTorque item17 = new PID_PowerFromRPMAndTorque
			{
				Id = 902
			};
			LiveDataPIDs.Add(item17);
			PID_GPSSpeed pID_GPSSpeed = new PID_GPSSpeed
			{
				Id = 241
			};
			LiveDataPIDs.Add(pID_GPSSpeed);
			LiveDataPIDs.Add(new PID_AvgSpeedGPS(pID_GPSSpeed)
			{
				Id = 543
			});
			PID_GPSAltitude item18 = new PID_GPSAltitude(pID_GPSSpeed)
			{
				Id = 816
			};
			LiveDataPIDs.Add(item18);
			LiveDataPIDs.Add(new PID_EV_EnergyUsed());
			LiveDataPIDs.Add(new PID_EV_EnergyMoney());
		}
		catch (Exception)
		{
		}
	}

	public void AddOrRemoveNissanConsultPIDsV2(bool NissanProtocolEnabled)
	{
		bool flag = false;
		if (SharedSettings.Current.ProfileUpdateAlias == "ff233ab82c2544ad912df6e4e92adf00" || SharedSettings.Current.ProfileUpdateAlias == "Nissan Consult III" || ((SharedSettings.Current.SelectedBrand == "Nissan" || SharedSettings.Current.SelectedBrand == "Infiniti") && SharedSettings.Current.AddNissanConsult3Pids) || ((SharedSettings.Current.SelectedBrand == "Nissan" || SharedSettings.Current.SelectedBrand == "Infiniti") && (SharedSettings.Current.ProtocolNumber == 11 || SharedSettings.Current.ProtocolNumber == 43)))
		{
			flag = true;
		}
		if (NissanConsultPIDs.Count == 0)
		{
			CreateNissanConsult2PIDs();
		}
		if (flag)
		{
			foreach (PID nissanConsultPID in NissanConsultPIDs)
			{
				if (!LiveDataPIDs.Contains(nissanConsultPID))
				{
					LiveDataPIDs.Add(nissanConsultPID);
				}
			}
			return;
		}
		foreach (PID nissanConsultPID2 in NissanConsultPIDs)
		{
			if (LiveDataPIDs.Contains(nissanConsultPID2))
			{
				LiveDataPIDs.Remove(nissanConsultPID2);
			}
		}
	}

	public List<PID> CreateNissanPidsList()
	{
		return new List<PID>(300)
		{
			PIDWithFloatValueFormula.PID_Nissan_221101_EngineCoolantTemperature(),
			PIDWithFloatValueFormula.PID_Nissan_221102_VehicleSpeed(),
			PIDWithFloatValueFormula.PID_Nissan_221103_ControlModuleVoltage(),
			PIDWithFloatValueFormula.PID_Nissan_221104_FuelTemperature(),
			PIDWithFloatValueFormula.PID_Nissan_221105_EGRTemperature(),
			PIDWithFloatValueFormula.PID_Nissan_221106_IntakeAirTemperature(),
			PIDWithFloatValueFormula.PID_Nissan_221107_TimingAdvance2(),
			PIDWithFloatValueFormula.PID_Nissan_221108_TimingAdvance3(),
			PIDWithFloatValueFormula.PID_Nissan_221109_TimingAdvance4(),
			PIDWithFloatValueFormula.PID_Nissan_22110A_TimingAdvance1(),
			PIDWithFloatValueFormula.PID_Nissan_22110B_IdleValve(),
			PIDWithFloatValueFormula.PID_Nissan_22110C_IdleValveSteps(),
			PIDWithFloatValueFormula.PID_Nissan_22110D_IdleRPMSetpoint(),
			PIDWithFloatValueFormula.PID_Nissan_22110E_MAPSensorVoltage(),
			PIDWithFloatValueFormula.PID_Nissan_22110F_EVAPSteps(),
			PIDWithFloatValueFormula.PID_Nissan_221110_EVAPPercent(),
			PIDWithFloatValueFormula.PID_Nissan_221111_FuelTemperature(),
			PIDWithFloatValueFormula.PID_Nissan_221112_EGRSteps(),
			PIDWithFloatValueFormula.PID_Nissan_221114_FuelLevel(),
			PIDWithFloatValueFormula.PID_Nissan_221117_CalculatedLoadValue(),
			PIDWithFloatValueFormula.PID_Nissan_221118_O2B1S1(),
			PIDWithFloatValueFormula.PID_Nissan_221119_O2B2S1(),
			PIDWithFloatValueFormula.PID_Nissan_22111A_O2B1S2(),
			PIDWithFloatValueFormula.PID_Nissan_22111B_O2B2S2(),
			PIDWithFloatValueFormula.PID_Nissan_22111C_ThrottlePosition1(),
			PIDWithFloatValueFormula.PID_Nissan_22111D_ThrottlePosition2(),
			PIDWithFloatValueFormula.PID_Nissan_22111E_ThrottlePosition3(),
			PIDWithFloatValueFormula.PID_Nissan_22111F_EngingeOilTemperature(),
			PIDWithFloatValueFormula.PID_Nissan_221123_STFTBank1(),
			PIDWithFloatValueFormula.PID_Nissan_221124_STFTBank2(),
			PIDWithFloatValueFormula.PID_Nissan_221125_LTFTBank1(),
			PIDWithFloatValueFormula.PID_Nissan_221126_LTFTBank2(),
			PIDWithFloatValueFormula.PID_Nissan_221150_O2SensorHeaterDuty(),
			PIDWithFloatValueFormula.PID_Nissan_221201_EngineRPM(),
			PIDWithFloatValueFormula.PID_Nissan_221203_DistanceWithMIL(),
			PIDWithFloatValueFormula.PID_Nissan_221204_MAFVoltageB1(),
			PIDWithFloatValueFormula.PID_Nissan_221205_MAFVoltageB2(),
			PIDWithFloatValueFormula.PID_Nissan_221206_InjectionTimingB1(),
			PIDWithFloatValueFormula.PID_Nissan_221207_InjectionTimingB2(),
			PIDWithFloatValueFormula.PID_Nissan_221208_BaseInjectionTiming(),
			PIDWithFloatValueFormula.PID_Nissan_221209_MAF(),
			PIDWithFloatValueFormula.PID_Nissan_22120C_FuelPressure(),
			PIDWithFloatValueFormula.PID_Nissan_22120D_AcceleratorPedalPositionSensor1Volts(),
			PIDWithFloatValueFormula.PID_Nissan_22120E_AcceleratorPedalPositionSensor2Volts(),
			PIDWithFloatValueFormula.PID_Nissan_22120F_ThrottlePositionSensor1Volts(),
			PIDWithFloatValueFormula.PID_Nissan_221210_ThrottlePositionSensor2Volts(),
			PIDWithFloatValueFormula.PID_Nissan_22121B_BaseInjectionTimingLowThreshold(),
			PIDWithFloatValueFormula.PID_Nissan_22121C_BaseInjectionTimingHighThreshold(),
			PIDWithFloatValueFormula.PID_Nissan_2212A1_VehicleSpeed(),
			new NC_CustomPID("FPCM Driver Volts", "FPCM Driver Volts", "221113", "", "", UnitsHelper.Units.volts, 0.0, 12.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.04, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EVAP system pressure", "EVAP SYS PRES", "221115", "", "", UnitsHelper.Units.volts, 0.0, 6.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Absolute pressure", "ABSOL PRES/SE", "221116", "", string.Empty, UnitsHelper.Units.volts, 0.0, 6.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Exhaust gas temperature B1", "EX/G TMP S-B1", "221121", "", "", UnitsHelper.Units.volts, 0.0, 6.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Exhaust gas temperature  B2", "EX/G TMP S-B2", "221122", "", "", UnitsHelper.Units.volts, 0.0, 6.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM-B1", "INT/V TIM-B1", "221127", "", "", UnitsHelper.Units.grads, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM-B2", "INT/V TIM-B2", "221128", "", "", UnitsHelper.Units.grads, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Atmospheric pressure", "ATOM PRES SEN", "221129", "", "", UnitsHelper.Units.volts, 0.0, 6.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("MAP SENSOR", "MAP SENSOR", "22112A", "", "", UnitsHelper.Units.volts, 0.0, 6.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EVAP DIAG STATUS???", "EVAP DIAG STATUS", "22112B", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Timing advance correction", "Tim.adv.corr.", "22112D", "", "", UnitsHelper.Units.grads, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("Idle rpm correction", "Corr.idle", "22112E", "", "", UnitsHelper.Units.rpm, 0.0, 3200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 12.5, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("POS COUNT", "POS COUNT", "22112F", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Pressure regulator", "PRESS REG", "221130", "", "", UnitsHelper.Units.percent, 0.0, 130.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Injection timing angle", "FUEL INJ TIM", "221131", "", "", UnitsHelper.Units.grads, -200.0, 50.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 50.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Injection timing angle 2", "FUEL INJ TIM", "221132", "", "", UnitsHelper.Units.grads, -200.0, 70.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 60.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Injection timing angle 3", "FUEL INJ TIM", "221133", "", "", UnitsHelper.Units.grads, -200.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 110.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F RATIO", "A/F RATIO", "221134", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 256.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM(B1) °CA", "INT/V TIM(B1) °CA", "221135", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, -64.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM(B1) 2 °CA", "INT/V TIM(B1) 2 °CA", "221136", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, -128.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM(B2) °CA", "INT/V TIM(B2) °CA", "221137", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, -128.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V SOL(B1)", "INT/V SOL(B1)", "221138", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 25.0 / 64.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V SOL(B2)", "INT/V SOL(B2)", "221139", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 25.0 / 64.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VTC Angel Intake", "VTC.Ang.In", "22113A", "", "", UnitsHelper.Units.grads, -64.0, 65.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, -64.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VTC Angel Intake 2", "VTC.Ang.In", "22113B", "", "", UnitsHelper.Units.grads, -128.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, -128.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("IGN TIMING (3)", "IGN TIMING", "22113C", "", "", UnitsHelper.Units.grads, -150.0, 112.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 112.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Угол впрыска топлива (4)", "FUEL INJ TIM", "22113D", "", "", UnitsHelper.Units.grads, -150.0, 112.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 112.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EVAP DIAG STATUS", "EVAP DIAG STATUS", "221144", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EVAP SYSTEM CLOSE STATUS", "EVAP SYSTEM CLOSE STATUS", "221146", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Lowest Short term fuel trim B1", "ST.Cor.Min(B1)", "221147", "", "", UnitsHelper.Units.percent, -100.0, 155.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, -100.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Highest Short term fuel trim B1", "ST.Cor.Max(B1)", "221148", "", "", UnitsHelper.Units.percent, -100.0, 155.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, -100.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F S1 Heater Bank 1", "A/F S1 HTR(B1)", "22114E", "", "", UnitsHelper.Units.percent, 0.0, 102.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.4, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F S1 Heater Bank 2", "A/F S1 HTR(B2)", "22114F", "", "", UnitsHelper.Units.percent, 0.0, 102.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.4, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/C POS SIG", "A/C POS SIG", "221157", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("IGN TIMING (4)", "IGN TIMING", "22115B", "", "", UnitsHelper.Units.grads, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.75, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("IDL LNG F/T", "IDL LNG F/T", "22115C", "", "", UnitsHelper.Units.microseconds, -512.0, 510.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 4.0, 1.0, -512.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Short term fuel trim", "ST.Cor", "22115F", "", "", UnitsHelper.Units.percent, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 25.0 / 32.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Long term fuel trim", "LT.Cor", "221161", "", "", UnitsHelper.Units.percent, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 25.0 / 32.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("IGN TIMING (5)", "IGN TIMING", "221162", "", "", UnitsHelper.Units.grads, -200.0, 60.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 60.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM(B2) °CA", "INT/V TIM(B2) °CA", "221163", "", "", UnitsHelper.Units.None, -64.0, 65.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, -64.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EXH/V TIM B1 °CA", "EXH/V TIM B1 °CA", "221164", "", "", UnitsHelper.Units.None, -64.0, 65.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, -64.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EXH/V TIM B2 °CA", "EXH/V TIM B2 °CA", "221165", "", "", UnitsHelper.Units.None, -64.0, 65.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, -64.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("COOLAN TEMP/S", "COOLAN TEMP/S", "221167", "", "", UnitsHelper.Units.celicium, -48.0, 144.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.75, 1.0, -48.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VHCL SPEED SE", "Скорость SE", "221168", "", "", UnitsHelper.Units.kmh, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/A TEMP SE", "INT/A TEMP SE", "22116A", "", "", UnitsHelper.Units.celicium, -50.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.75, 1.0, -48.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("IACV-AAC/V", "IACV-AAC/V", "22116B", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 100.0 / 255.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("PURG VOL C/V", "PURG VOL C/V", "22116D", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.39, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("HO2S1 (B1)", "HO2S1 (B1)", "22116E", "", "", UnitsHelper.Units.volts, -1.0, 2.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.0049, 1.0, -0.07, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("HO2S2 (B1)", "HO2S2 (B1)", "22116F", "", "", UnitsHelper.Units.volts, -1.0, 2.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.0049, 1.0, -0.07, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ABSOL TH-P/S", "ABSOL TH-P/S", "221170", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.4165, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("MAS A/F SE-B1", "MAS A/F SE-B1", "221171", "", "", UnitsHelper.Units.volts, 0.0, 5.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0 / 51.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("B/FUEL SCHDL", "B/FUEL SCHDL", "221172", "", "", UnitsHelper.Units.ms, 0.0, 13.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.05, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("THRTL POS SEN", "THRTL POS SEN", "221173", "", "", UnitsHelper.Units.volts, 0.0, 5.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0 / 51.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("CO ADJUSTMENT", "CO ADJUSTMENT", "221174", "", "", UnitsHelper.Units.percent, -255.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("SLOW INJ", "SLOW INJ", "221175", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 100.0 / 255.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("MAIN INJ", "MAIN INJ", "221176", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 100.0 / 255.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ETHANOL M/R", "ETHANOL M/R", "221177", "", "", UnitsHelper.Units.percent, 0.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("FAN DUTY", "ABSOL FAN DUTY", "221178", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("AC EVA TEMP", "AC EVA TEMP", "221179", "", "", UnitsHelper.Units.celicium, -30.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.33, 1.0, -30.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("AC EVA TARGET", "AC EVA TARGET", "22117A", "", "", UnitsHelper.Units.celicium, -30.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.33, 1.0, -30.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ALT DUTY", "ALT DUTY", "22117B", "", "", UnitsHelper.Units.percent, 0.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ACCEL PEDAL POSI", "ACCEL PEDAL POSI", "22117C", "", "", UnitsHelper.Units.percent, 0.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.5, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VVEL SEN LEARN-B1", "VVEL SEN LEARN-B1", "22117D", "", "", UnitsHelper.Units.volts, 0.0, 7.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.026, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VVEL SEN LEARN-B2", "VVEL SEN LEARN-B2", "22117E", "", "", UnitsHelper.Units.volts, 0.0, 7.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.026, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("FUEL PUMP DUTY", "FUEL PUMP DUTY", "22117F", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("IGN TIMING (6)", "IGN TIMING", "221181", "", "", UnitsHelper.Units.grads, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.75, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("BAT TEMP SEN?", "BAT TEMP SEN", "221182", "", "", UnitsHelper.Units.volts, 0.0, 20.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 0.02, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("GEAR POSITION", "GEAR POS", "221183", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ALCOHOL MIX", "ALCOHOL MIX", "221184", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ETHANOL DENS", "ETHANOL DENS", "221185", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0 / 255.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("HO2S1 HTR VOLT", "HO2S1 HTR VOLT", "221187", "", "", UnitsHelper.Units.mV, 0.0, 5200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 20.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("THRTL STK CNT B1", "THRTL STK CNT B1", "22118A", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("THRTL STK CNT B2", "THRTL STK CNT B2", "22118B", "", "", UnitsHelper.Units.None, 0.0, 255.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("FUEL INJ TIMG(6)", "FUEL INJ TIMG", "22118C", "", "", UnitsHelper.Units.grads, 255.0, 80.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 1, -1.0, 1.0, 80.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("CKPS-RPM(POS)", "CKPS-RPM(POS)", "221202", "", "", UnitsHelper.Units.rpm, 0.0, 8000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 12.5, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Injection B1 (2)", "Inj B1", "221211", "", "", UnitsHelper.Units.ms, 0.0, 256000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0128, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Injection B2 (2)", "Inj B2", "221212", "", "", UnitsHelper.Units.ms, 0.0, 256000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0128, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("F/INJ EG STRT", "F/INJ EG STRT", "221213", "", "", UnitsHelper.Units.ms, 0.0, 256000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0128, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("BRAKE BST PRESS SE 1", "BRAKE BST PRESS SE 1", "221214", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("BRAKE BST PRESS SE 2", "BRAKE BST PRESS SE 2", "221215", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("SWL C/V (B1)", "SWL C/V (B1)", "221216", "", "", UnitsHelper.Units.None, -128.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0 / 512.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("SWL C/V (B2)", "SWL C/V (B2)", "221217", "", "", UnitsHelper.Units.None, -128.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0 / 512.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("I/P PULLY SPD", "I/P PULLY SPD", "221219", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("TMBL POS SEN", "TMBL POS SEN", "22121F", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Lowest MAF", "MAF min", "221221", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Highest MAF", "MAF max", "221222", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("AC PRESS SEN", "AC PRESS SEN", "221223", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Wideband O2 B1 S1", "A/F SEN1 (B1)", "221225", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Wideband O2 B2 S1", "A/F SEN1 (B2)", "221226", "", "", UnitsHelper.Units.volts, 0.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.005, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("SWL/C POSI SE(1)", "SWL/C POSI SE", "221227", "", "", UnitsHelper.Units.grads, 0.0, 8000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.11, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Engine Torque?", "ENG NM", "221228", "", "", UnitsHelper.Units.Nm, 0.0, 2560000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.25, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("Cruise speed", "Скорость 4", "22122A", "", "", UnitsHelper.Units.kmh, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 9.0 / 160.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Cruise set speed", "TGTСкор.", "22122B", "", "", UnitsHelper.Units.kmh, 0.0, 200.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 9.0 / 160.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VTC DTY IN B1", "VTC DTY IN B1", "22122D", "", "", UnitsHelper.Units.percent, 0.0, 6400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 25.0 / 256.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VTC DTY IN B2", "VTC DTY IN B2", "22122E", "", "", UnitsHelper.Units.percent, 0.0, 6400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 25.0 / 256.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VTC DTY EX B1", "VTC DTY EX B1", "22122F", "", "", UnitsHelper.Units.percent, 0.0, 6400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 25.0 / 256.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("VTC DTY EX B2", "VTC DTY EX B2", "221230", "", "", UnitsHelper.Units.percent, 0.0, 6400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 25.0 / 256.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INJ PULSE-B1", "INJ PULSE-B11", "221232", "", "", UnitsHelper.Units.ms, 0.0, 1000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.001518, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("BAT CUR SEN(Norm 2600-3500 on XX)", "BAT CUR SEN", "221246", "", "", UnitsHelper.Units.mV, 2000.0, 3500.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F ADJ-B1 (49)", "A/F ADJ-B1", "221249", "", "", UnitsHelper.Units.None, 0.0, 150.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.002, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("A/F ADJ-B2 (4A)", "A/F ADJ-B1", "22124A", "", "", UnitsHelper.Units.None, 0.0, 150.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.002, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("TP SEN 1-B2 (4B)", "TP SEN 1-B2", "22124B", "", "", UnitsHelper.Units.mV, 0.0, 350000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("TP SEN 2-B2 (4C)", "TP SEN 2-B2", "22124C", "", "", UnitsHelper.Units.mV, 0.0, 350000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM(B1) (4D) °CA", "INT/V TIM(B1) °CA", "22124D", "", "", UnitsHelper.Units.None, -16384.0, 16384.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.5, 1.0, -16384.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INT/V TIM(B2) (4E) °CA", "INT/V TIM(B2) °CA", "22124E", "", "", UnitsHelper.Units.None, -16384.0, 16384.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.5, 1.0, -16384.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ENG POWER RQST", "ENG POWER RQST", "221257", "", "", UnitsHelper.Units.kW, 0.0, 1000000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0 / 32.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("ENG SPEED RQST", "ENG SPEED RQST", "221258", "", "", UnitsHelper.Units.rpm, 0.0, 1000000.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 25.0 / 32.0, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("VVEL POSITION SEN-B1(5A)", "VVEL POSITION SEN-B1", "22125A", "", "", UnitsHelper.Units.volts, -400.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0048, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("VVEL POSITION SEN-B2(5B)", "VVEL POSITION SEN-B2", "22125B", "", "", UnitsHelper.Units.volts, -400.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0048, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("VVEL TIM-B1(5D)", "VVEL TIM-B1", "22125D", "", "", UnitsHelper.Units.grads, -400.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0055, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("VVEL TIM-B2(5E)", "VVEL TIM-B2", "22125E", "", "", UnitsHelper.Units.grads, -400.0, 400.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.0055, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("A/F LEARN-B1(61)", "A/F LEARN-B1", "221261", "", "", UnitsHelper.Units.percent, -3072.0, 3072.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 3.0 / 64.0, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("BOOST S/V DUTY(63)", "BOOST S/V DUTY", "221263", "", "", UnitsHelper.Units.percent, -128.0, 128.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0 / 512.0, 1.0, 0.0, IsSigned: true, IsFormulaHidden: false),
			new NC_CustomPID("ETHANOL CONS(64)", "ETHANOL CONS", "221264", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("H/P FUEL PUMP DEG", "H/P FUEL PUMP DEG", "22126A", "", "", UnitsHelper.Units.grads, -6553.6, 6553.6, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.1, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("FUEL PRES SEN V", "FUEL PRES SEN V", "221277", "", "", UnitsHelper.Units.mV, 0.0, 327680.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("EOP SENSOR", "EOP SENSOR", "221278", "", "", UnitsHelper.Units.mV, 0.0, 327680.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("L/FUEL PRES SEN", "L/FUEL PRES SEN", "221279", "", "", UnitsHelper.Units.kPa, 0.0, 655.36, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("L/FUEL PRES SEN V", "L/FUEL PRES SEN V", "221279", "", "", UnitsHelper.Units.mV, 0.0, 327680.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("STRT LEARN VALUE", "STRT LEARN VALUE", "22127D", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("CML B/DCHG CRNT", "CML B/DCHG CRNT", "22127F", "", "", UnitsHelper.Units.None, 0.0, 327680.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("TRGT ALT VLTG", "TRGT ALT VLTG", "221281", "", "", UnitsHelper.Units.mV, 0.0, 1310720.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 20.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("FUEL PRES 1", "FUEL PRES 1", "221282", "", "", UnitsHelper.Units.kPa, 0.0, 16.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.23374999999999999, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("FUEL PRES 2", "FUEL PRES 2", "221283", "", "", UnitsHelper.Units.kPa, 0.0, 16.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.23374999999999999, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("INJ PULSE", "INJ PULSE", "221284", "", "", UnitsHelper.Units.ms, 0.0, 655360.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 0.01, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("PROPANE RATIO", "PROPANE RATIO", "221285", "", "", UnitsHelper.Units.percent, 0.0, 100.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 25.0 / 512.0, 1.0, -100.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F ADJ(86)", "A/F ADJ", "221286", "", "", UnitsHelper.Units.None, 0.0, 32.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 2.0 / 4096.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F LRN CNTR B2(88)", "A/F LRN CNTR B2", "221288", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("A/F LRN CNTR B1(89)", "A/F LRN CNTR B1", "221289", "", "", UnitsHelper.Units.None, 0.0, 65536.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("G SENSOR", "G SENSOR", "22128A", "", "", UnitsHelper.Units.mV, 0.0, 327680.0, "", "", IsAction: false, Roles.None, CustomPIDType.ByteSet, 0, 2, 5.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Snow", "Snow", "221301", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("Throttle closed", "CLSD THL/P SW", "221301", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("CVTC LEARNING", "CVTC LEARNING", "221301", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("Throttle closed(02)", "CLSD THL/P SW", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("Starter", "START SIGNAL", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("CVT position P/N", "P/N POSI SW", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("Power Steering", "PW/ST SIGNAL", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("Air conditioner", "AIR COND SIG", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("additional load", "LOAD SIGNAL", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("CAN CON VC SW", "CAN CON VC SW", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("AMB TEMP SW", "AMB TEMP SW", "221302", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("Shift Solenoid B", "Shift Solenoid B", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("Shift Solenoid A", "Shift Solenoid A", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("A/T Data 2 In", "A/T Data 2 In", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("A/T Data 1 In", "A/T Data 1 In", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("O2 B2 S2", "HO2S2 MNTR(B2)", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("O2 B1 S2", "HO2S2 MNTR(B1)", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("O2 B2 S1", "HO2S1 MNTR(B2)", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("O2 B1 S1", "HO2S1 MNTR(B1)", "221303", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("Susp Unload", "Susp Unload", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("A/C Pressure switch", "A/C PRESS SW", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("TCC SWITCH", "TCC SWITCH", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("OD SWITCH", "OD SWITCH", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("Heater fan switch", "HEATER FAN SW", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("CLUTCH P/P SW", "CLUTCH P/P SW", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("SWL CON VC SW", "SWL CON VC SW", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("ignition", "IGNITION SW", "221304", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("Brake switch", "BRAKE SW", "221305", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("REV UNIT DR", "REV UNIT DR", "221305", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("BOOST VCUM SW", "BOOST VCUM SW", "221305", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("FTVOLNEX", "FTVOLNEX", "221305", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("A/V learning on idle", "A/V LEARN", "221305", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("FQCAL", "FQCAL", "221305", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("VVL S/V-EXH", "VVL S/V-EXH", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("VVL S/V-INT", "VVL S/V-INT", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("INT/V SOL-B2", "INT/V SOL-B2", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("INT/V SOL-B1", "INT/V SOL-B1", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("VIAS S/V-1", "VIAS S/V-1", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("VARI DUCT S/V", "VARI DUCT S/V", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("VARI RESO S/V", "VARI RESO S/V", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("SWRL CONT S/V", "SWRL CONT S/V", "221306", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("A/T Data 3 Out", "A/T Data 3 Out", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("Idle switch", "Idle sw", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("ENGINE MOUNT", "ENGINE MOUNT", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("OD CANCEL S/V", "OD CANCEL S/V", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("TCC SOL/V", "TCC SOL/V", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("EGRC", "EGRC", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("A/C relay", "A/C relay", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("IACV-IDLE/UP", "IACV-IDLE/UP", "221307", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("Fuel pump relay", "FUEL PUMP", "221308", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("VVL S/V", "VVL S/V", "221308", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("FUEL C/V ENG", "FUEL C/V ENG", "221308", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("FUEL C/V CYL", "FUEL C/V CYL", "221308", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("EGRC (08)", "EGRC SOL/V", "221308", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("PURG CONT S/V (09)", "PURG CONT S/V", "221309", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("VENT CONT S/V (09)", "VENT CONT S/V", "221309", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("PURG CONT S/V1 (09)", "PURG CONT S/V", "221309", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("VC/V BYPAS S/V (09)", "VC/V BYPAS S/V", "221309", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("MAP/BARO SW/V (09)", "MAP/BARO SW/V", "221309", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("P/REG CONT/V (09)", "P/REG CONT/V", "221309", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("COLD START/V", "COLD START/V", "22130A", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("IACV-FICD S/V (0A)", "P/REG CONT/V", "22130A", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("AUXI CONT S/V (0A)", "AUXI CONT S/V", "22130A", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("AIR PUMP RLY (0A)", "AIR PUMP RLY", "22130A", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("AIR/P CNT S/V (0A)", "AIR/P CNT S/V", "22130A", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("Throttle relay", "THRTL RELAY", "22130A", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("HO2S2 HTR (B2)", "HO2S2 HTR (B2)", "22130B", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("HO2S2 HTR (B1)", "HO2S2 HTR (B1)", "22130B", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("HO2S1 HTR (B2)", "HO2S1 HTR (B2)", "22130B", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("HO2S1 HTR (B1)", "HO2S1 HTR (B1)", "22130B", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("Fan Low TEST", "Fan.Low", "22130B", "", "Shr(And(A,4),2)", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Fan Hi TEST", "Fan.Hi", "22130B", "", "Shr(And(A,1),0)", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("Fan Mode", "Fan.Mod", "22130B", "", "GetBit(A,4)+GetBit(A,5)", UnitsHelper.Units.None, 0.0, 2.0, "", "", IsAction: false, Roles.None, CustomPIDType.Formula, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false),
			new NC_CustomPID("W/G SOL/V-B2", "W/G SOL/V-B2", "22130B", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("W/G SOL/V-B1", "W/G SOL/V-B1", "22130B", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("SRT STATUS: CATALYST", "SRT STATUS: CATALYST", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("SRT STATUS: HEATED CAT", "SRT STATUS: HEATED CAT", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("SRT STATUS: EVAP SYSTEM", "SRT STATUS: EVAP SYSTEM", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("SRT STATUS: S-AIR SYSTEM", "SRT STATUS: S-AIR SYSTEM", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("SRT STATUS: REFRIGERANT", "SRT STATUS: REFRIGERANT", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("SRT STATUS: HO2S", "SRT STATUS: HO2S", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("SRT STATUS: HO2S HTR", "SRT STATUS: HO2S HTR", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("SRT STATUS: EGR/VVT SYSTEM", "SRT STATUS: EGR/VVT SYSTEM", "22130C", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("MAIN SW", "MAIN SW", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("CANCEL SW", "CANCEL SW", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("RESUME/ACC SW", "RESUME/ACC SW", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("SET SW", "SET SW", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("BRAKE SW1", "BRAKE SW1", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("BRAKE SW2", "BRAKE SW2", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("DIST SW", "DIST SW", "22130D", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("VHCL SPD CUT", "VHCL SPD CUT", "22130E", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("LO SPEED CUT", "LO SPEED CUT", "22130E", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("CRUISE LAMP", "CRUISE LAMP", "22130E", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("AT OD MONITOR", "AT OD MONITOR", "22130E", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("AT OD CANCEL", "AT OD CANCEL", "22130E", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("SET LAMP", "SET LAMP", "22130E", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("Initial Diagnostic", "Init.Diag.", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("Transmit Diagnostic", "Tx.Diag.", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("TCM", "TCM", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("VDC/TCS/ABS", "VDC/TCS/ABS", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("Meter/M and A", "Meter/M and A", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("ICC", "ICC", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("BCM/SEC", "BCM/SEC", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			},
			new NC_CustomPID("IPDM E/R", "IPDM E/R", "22130F", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 7
			},
			new NC_CustomPID("SCB/V CON S/V", "IPDM E/R", "221311", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("VT CONT LEARN", "VT CONT LEARN", "221311", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("EXH V/T LEARN", "EXH V/T LEARN", "221311", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("LPG CUT S/V", "LPG CUT S/V", "221312", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 0
			},
			new NC_CustomPID("SLOW CUT S/V", "SLOW CUT S/V", "221312", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("ALT DUTY SIG", "ALT DUTY SIG", "221313", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("VIAS S/V-2", "VIAS S/V-2", "221313", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4
			},
			new NC_CustomPID("BLOWER FAN SW", "BLOWER FAN SW", "221314", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 1
			},
			new NC_CustomPID("DEFOGGER SW", "DEFOGGER SW", "221314", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 2
			},
			new NC_CustomPID("FR FOG SW", "FR FOG SW", "221314", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 3
			},
			new NC_CustomPID("HI BEAM SW", "HI BEAM SW", "221314", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 4,
				Id = 903
			},
			new NC_CustomPID("LOW BEAM SW", "LOW BEAM SW", "221314", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 5
			},
			new NC_CustomPID("LIGHT SW 1ST", "LIGHT SW 1ST", "221314", "", "", UnitsHelper.Units.None, 0.0, 1.0, "", "", IsAction: false, Roles.None, CustomPIDType.BitValue, 0, 1, 1.0, 1.0, 0.0, IsSigned: false, IsFormulaHidden: false)
			{
				Bit = 6
			}
		};
	}

	private void CreateNissanConsult2PIDs()
	{
		NissanConsultPIDs.Clear();
		NissanConsultPIDs.AddRange(CreateNissanPidsList());
		for (int num = 0; num < NissanConsultPIDs.Count; num++)
		{
			PID pID = NissanConsultPIDs[num];
			pID.Id = 250 + num;
			if (pID.Id == 543)
			{
				pID.Id = 903;
			}
			pID.Name = "[NC] " + pID.Name;
		}
	}

	private void CreateMode01PIDs()
	{
		LiveDataPIDs = new List<PID>(1000);
		LiveDataPIDs.Add(DeviceTimePID.Instance);
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PIDATRV_OBDVoltage());
		LiveDataPIDs.Add(new PID_SupportedPids("0100", LiveDataPIDs)
		{
			Id = 1
		});
		LiveDataPIDs.Add(new PID_Status(PID.GetResourceString("PID_0101_Status"), "0101")
		{
			Id = 2
		});
		LiveDataPIDs.Add(new PID0103_FuelSystemStatus
		{
			Id = 3
		});
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0104_CalculatedEngineLoadValue());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0105_EngineCoolantTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0106_STFTB1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0107_LTFTB1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0108_STFTB2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0109_LTFTB2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID010A_FuelPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID010B_IntakeManifoldAbsolutePressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID010C_EngineRPM());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID010D_VehicleSpeed());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID010E_TimingAdvance());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID010F_IntakeAirTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0110_MAFAirFlowRate());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0111_ThrottlePosition());
		LiveDataPIDs.Add(PIDWithStringValue.PID0112_CommandedSecondaryAirStatus());
		LiveDataPIDs.Add(new PID_OxygenSensorsPresent("0113")
		{
			Id = 19
		});
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0114_O2S1B1_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0114_O2S1B1_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0115_O2S2B1_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0115_O2S2B1_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0116_O2S3B1_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0116_O2S3B1_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0117_O2S4B1_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0117_O2S4B1_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0118_O2S1B2_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0118_O2S1B2_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0119_O2S2B2_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0119_O2S2B2_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID011A_O2S3B2_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID011A_O2S3B2_Trim());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID011B_O2S4B2_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID011B_O2S4B2_Trim());
		LiveDataPIDs.Add(PIDWithStringValue.PID011C_ObdStandard());
		LiveDataPIDs.Add(new PID_OxygenSensorsPresent("0113")
		{
			Id = 37
		});
		LiveDataPIDs.Add(PIDWithStringValue.PID011E_AuxillaryInputStatus());
		LiveDataPIDs.Add(PIDWithStringValue.PID011F_RunTimeSinceEngineStart());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0121_DistanceTraveledWithMILLampOn());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0122_FuelRailPressure_RelativeToManifoldVacuum());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0123_FuelRailPressure_DieselOrGasolineDirectInject());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0124_O2S1WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0124_O2S1WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0125_O2S2WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0125_O2S2WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0126_O2S3WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0126_O2S3WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0127_O2S4WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0127_O2S4WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0128_O2S5WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0128_O2S5WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0129_O2S4WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0129_O2S4WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012A_O2S7WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012A_O2S7WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012B_O2S8WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012B_O2S8WR_Voltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012C_CommandedEGR());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012D_EGRError());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012E_CommandedEvaporativePurge());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID012F_FuelLevelInput());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0130_WarmupsSinceCodesCleared());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0131_DistanceTraveledSinceCodesCleared());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0132_EvapSystemVaporPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0133_BarometricPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0134_O2S1WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0134_O2S1WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0135_O2S2WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0135_O2S2WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0136_O2S3WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0136_O2S3WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0137_O2S4WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0137_O2S4WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0138_O2S5WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0138_O2S5WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0139_O2S6WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0139_O2S6WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013A_O2S7WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013A_O2S7WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013B_O2S8WR_CurrentmA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013B_O2S8WR_EqRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013C_CatalystTemperatureB1S1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013D_CatalystTemperatureB2S1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013E_CatalystTemperatureB1S2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID013F_CatalystTemperatureB2S2());
		LiveDataPIDs.Add(new PID_Status(PID.GetResourceString("PID_0141"), "0141")
		{
			Id = 89
		});
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0142_ControlModuleVoltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0143_AbsoluteLoadValue());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0144_FuelAirCommandedEquivalenceRatio());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0145_RelativeThrottlePosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0146_AmbientAirTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0147_AbsoluteThrottlePositionB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0148_AbsoluteThrottlePositionC());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0149_AbsolutePedalPositionD());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID014A_AbsolutePedalPositionE());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID014B_AbsolutePedalPositionF());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID014C_CommandedThrottleActuator());
		LiveDataPIDs.Add(PIDWithStringValue.PID014D_TimeRunWithMILon());
		LiveDataPIDs.Add(PIDWithStringValue.PID014E_TimeSinceTroubleCodesCleared());
		LiveDataPIDs.Add(new PID014F_MaxValues
		{
			Id = 103
		});
		LiveDataPIDs.Add(new PID0150_MAFMaxValues
		{
			Id = 104
		});
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0150_MaximumValueForAirFlowRateFromMassAirFlowSensor());
		LiveDataPIDs.Add(PIDWithStringValue.PID0151_FuelType());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0152_EthanolFuelPercent());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0153_AbsoluteEvapSystemVaporPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0154_EvapSystemVaporPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0155_ShortTermSecondaryOxygenSensorTrimB1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0155_ShortTermSecondaryOxygenSensorTrimB3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0156_LongTermSecondaryOxygenSensorTrimB1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0156_LongTermSecondaryOxygenSensorTrimB3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0157_ShortTermSecondaryOxygenSensorTrimB2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0157_ShortTermSecondaryOxygenSensorTrimB4());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0158_LongTermSecondaryOxygenSensorTrimB2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0158_LongTermSecondaryOxygenSensorTrimB4());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0159_FuelRailPressureAbsolute());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID015A_RelativeAcceleratorPedalPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID015B_HybridBatteryPackRemainingLife());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID015C_EngineOilTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID015D_FuelInjectionTiming());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID015E_EngineFuelRate());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0161_DriversDemandEnginePercentTorque());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0162_ActualEnginePercentTorque());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0163_EngineReferenceTorque());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtIdle());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint4());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint5());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0166_MAFSensorA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0166_MAFSensorB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0167_ECTSensorA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0167_ECTSensorB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB1S1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB1S2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB1S3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB2S1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB2S2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB2S3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0169_CommandedEGRDutyCycleA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0169_ActualEGRDutyCycleA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0169_EGRErrorA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0169_CommandedEGRDutyCycleB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0169_ActualEGRDutyCycleB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0169_EGRErrorB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016A_CommandedIntakeAirFlowAControl());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016A_RelativeIntakeAirFlowAPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016A_CommandedIntakeAirFlowBControl());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016A_RelativeIntakeAirFlowBPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank1Sensor1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank1Sensor2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank2Sensor1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank2Sensor2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016C_CommandedThrottleActuatorAControl());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016C_RelativeThrottleAPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016C_CommandedThrottleActuatorBControl());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016C_RelativeThrottleBPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016D_CommandedFuelRailPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016D_FuelRailPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016D_FuelRailTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016E_CommandedInjectionControlPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016E_InjectionControlPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016F_TurbochargerCompressorInletPressureSensorA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID016F_TurbochargerCompressorInletPressureSensorB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0170_CommandedBoostPressureA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0170_BoostPressureSensorA());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0170_CommandedBoostPressureB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0170_BoostPressureSensorB());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0171_CommandedVariableGeometryTurboAPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0171_VariableGeometryTurboAPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0171_CommandedVariableGeometryTurboBPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0171_VariableGeometryTurboBPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0172_CommandedWastegateAPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0172_WastegateAPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0172_CommandedWastegateBPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0172_WastegateBPosition());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0173_ExhaustPressureSensorBank1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0173_ExhaustPressureSensorBank2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0174_TurbochargerARPM());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0174_TurbochargerBRPM());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerACompressorInletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerACompressorOutletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerATurbineInletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerATurbineOutletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBCompressorInletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBCompressorOutletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBTurbineInletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBTurbineOutletTemperature());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank1Sensor1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank1Sensor2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank2Sensor1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank2Sensor2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor4());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor4());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017A_DieselParticulateFilterBank1DeltaPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017A_DieselParticulateFilterBank1InletPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017A_DieselParticulateFilterBank1OutletPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017B_DieselParticulateFilterBank2DeltaPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017B_DieselParticulateFilterBank2InletPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017B_DieselParticulateFilterBank2OutletPressure());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017C_DPFBank1InletTemperatureSensor());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017C_DPFBank1OutletTemperatureSensor());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID017C_DPFBank2InletTemperatureSensor());
		LiveDataPIDs.Add(PIDWithStringValue.PID017F_TotalEngineRunTime());
		LiveDataPIDs.Add(PIDWithStringValue.PID017F_TotalIdleRunTime());
		LiveDataPIDs.Add(PIDWithStringValue.PID017F_TotalRunTimeWithPTOActive());
		LiveDataPIDs.AddRange(PIDWithStringValue.GetPIDs_0181());
		LiveDataPIDs.AddRange(PIDWithStringValue.GetPIDs_0182());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0183_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0183_2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0184_ManifoldSurfaceTemperature());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0185());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0186());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0187());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0188_A0());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0188_A1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0188_A2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0188_A3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0188_A7());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0188());
		LiveDataPIDs.AddRange(PIDWithStringValue.GetPIDs_0189());
		LiveDataPIDs.AddRange(PIDWithStringValue.GetPIDs_018A());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID018B());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID018C());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID018D());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID018E());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID018F());
		LiveDataPIDs.Add(PIDWithStringValue.PID_0190_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0190_2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0190_3());
		LiveDataPIDs.Add(PIDWithStringValue.PID_0191_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0191_2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID0191_3());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0192());
		LiveDataPIDs.Add(ModernPIDWithFloatValue.GetPID0193());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0194());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0198());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID0199());
		LiveDataPIDs.Add(PIDWithStringValue.PID_019A_1());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID019A_2_3());
		LiveDataPIDs.Add(PIDWithStringValue.PID_019B_1());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID019B());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID019C());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID019D_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID019D_2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID019E());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID019F());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01A1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01A2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID_01A4_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID_01A4_2());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01A5());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01A6());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01A7());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01A8());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01AA_VehicleSpeedLimit());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01AB());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01AC());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01AD());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01AE());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01AF_CommandedFreshAirFlow());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B0());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01B2_TractionBatteryPackPerformanceRetentionRate());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B3());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B4());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B5());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B6());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01B7());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01B8_TimeSinceLastCellBalancing());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01B9_BatteryMinCellVoltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01B9_BatteryMaxCellVoltage());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01BA_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01BA_2());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01BA_3());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01BB());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01BC());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01BD());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01BE());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01BF());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01C1());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01C2());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01C3());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01C4_1());
		LiveDataPIDs.Add(PIDWithFloatValueFormula.PID01C4_2());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01C5());
		LiveDataPIDs.AddRange(ModernPIDWithFloatValue.GetPID01CB());
		LiveDataPIDs.Add(InternalActionPID.PID_ActionReset());
		LiveDataPIDs.AddRange(PIDWithFloatValueFormula.GetPIDs01C6_01E1_F501_F529());
		PIDWithFloatValueFormula.ResetScalingToDefaults();
	}

	public void CreateMode02PIDs()
	{
		Mode02PIDs = new List<PID>(255);
		Mode02PIDs.Add(new PID_SupportedPids("0100", Mode02PIDs));
		Mode02PIDs.Add(new PID_Status(PID.GetResourceString("PID_0101_Status"), "0101"));
		Mode02PIDs.Add(PIDWithStringValue.PID0102_FreezFrameDTC());
		Mode02PIDs.Add(new PID0103_FuelSystemStatus());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0104_CalculatedEngineLoadValue());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0105_EngineCoolantTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0106_STFTB1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0107_LTFTB1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0108_STFTB2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0109_LTFTB2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID010A_FuelPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID010B_IntakeManifoldAbsolutePressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID010C_EngineRPM());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID010D_VehicleSpeed());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID010E_TimingAdvance());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID010F_IntakeAirTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0110_MAFAirFlowRate());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0111_ThrottlePosition());
		Mode02PIDs.Add(PIDWithStringValue.PID0112_CommandedSecondaryAirStatus());
		Mode02PIDs.Add(new PID_OxygenSensorsPresent("0113"));
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0114_O2S1B1_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0114_O2S1B1_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0115_O2S2B1_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0115_O2S2B1_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0116_O2S3B1_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0116_O2S3B1_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0117_O2S4B1_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0117_O2S4B1_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0118_O2S1B2_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0118_O2S1B2_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0119_O2S2B2_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0119_O2S2B2_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID011A_O2S3B2_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID011A_O2S3B2_Trim());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID011B_O2S4B2_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID011B_O2S4B2_Trim());
		Mode02PIDs.Add(PIDWithStringValue.PID011C_ObdStandard());
		Mode02PIDs.Add(new PID_OxygenSensorsPresent("0113"));
		Mode02PIDs.Add(PIDWithStringValue.PID011E_AuxillaryInputStatus());
		Mode02PIDs.Add(PIDWithStringValue.PID011F_RunTimeSinceEngineStart());
		Mode02PIDs.Add(new PID_SupportedPids("0120", Mode02PIDs));
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0121_DistanceTraveledWithMILLampOn());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0122_FuelRailPressure_RelativeToManifoldVacuum());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0123_FuelRailPressure_DieselOrGasolineDirectInject());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0124_O2S1WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0124_O2S1WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0125_O2S2WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0125_O2S2WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0126_O2S3WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0126_O2S3WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0127_O2S4WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0127_O2S4WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0128_O2S5WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0128_O2S5WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0129_O2S4WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0129_O2S4WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012A_O2S7WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012A_O2S7WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012B_O2S8WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012B_O2S8WR_Voltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012C_CommandedEGR());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012D_EGRError());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012E_CommandedEvaporativePurge());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID012F_FuelLevelInput());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0130_WarmupsSinceCodesCleared());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0131_DistanceTraveledSinceCodesCleared());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0132_EvapSystemVaporPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0133_BarometricPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0134_O2S1WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0134_O2S1WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0135_O2S2WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0135_O2S2WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0136_O2S3WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0136_O2S3WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0137_O2S4WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0137_O2S4WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0138_O2S5WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0138_O2S5WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0139_O2S6WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0139_O2S6WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013A_O2S7WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013A_O2S7WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013B_O2S8WR_CurrentmA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013B_O2S8WR_EqRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013C_CatalystTemperatureB1S1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013D_CatalystTemperatureB2S1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013E_CatalystTemperatureB1S2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID013F_CatalystTemperatureB2S2());
		Mode02PIDs.Add(new PID_SupportedPids("0140", Mode02PIDs));
		Mode02PIDs.Add(new PID_Status(PID.GetResourceString("PID_0141"), "0141"));
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0142_ControlModuleVoltage());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0143_AbsoluteLoadValue());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0144_FuelAirCommandedEquivalenceRatio());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0145_RelativeThrottlePosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0146_AmbientAirTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0147_AbsoluteThrottlePositionB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0148_AbsoluteThrottlePositionC());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0149_AbsolutePedalPositionD());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID014A_AbsolutePedalPositionE());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID014B_AbsolutePedalPositionF());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID014C_CommandedThrottleActuator());
		Mode02PIDs.Add(PIDWithStringValue.PID014D_TimeRunWithMILon());
		Mode02PIDs.Add(PIDWithStringValue.PID014E_TimeSinceTroubleCodesCleared());
		Mode02PIDs.Add(new PID014F_MaxValues());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0150_MaximumValueForAirFlowRateFromMassAirFlowSensor());
		Mode02PIDs.Add(PIDWithStringValue.PID0151_FuelType());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0152_EthanolFuelPercent());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0153_AbsoluteEvapSystemVaporPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0154_EvapSystemVaporPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0155_ShortTermSecondaryOxygenSensorTrimB1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0155_ShortTermSecondaryOxygenSensorTrimB3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0156_LongTermSecondaryOxygenSensorTrimB1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0156_LongTermSecondaryOxygenSensorTrimB3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0157_ShortTermSecondaryOxygenSensorTrimB2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0157_ShortTermSecondaryOxygenSensorTrimB4());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0158_LongTermSecondaryOxygenSensorTrimB2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0158_LongTermSecondaryOxygenSensorTrimB4());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0159_FuelRailPressureAbsolute());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID015A_RelativeAcceleratorPedalPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID015B_HybridBatteryPackRemainingLife());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID015C_EngineOilTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID015D_FuelInjectionTiming());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID015E_EngineFuelRate());
		Mode02PIDs.Add(new PID_SupportedPids("0160", Mode02PIDs));
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0161_DriversDemandEnginePercentTorque());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0162_ActualEnginePercentTorque());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0163_EngineReferenceTorque());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtIdle());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint4());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0164_EnginePercentTorqueDataAtPoint5());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0166_MAFSensorA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0166_MAFSensorB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0167_ECTSensorA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0167_ECTSensorB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB1S1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB1S2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB1S3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB2S1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB2S2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0168_IATSensorB2S3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0169_CommandedEGRDutyCycleA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0169_ActualEGRDutyCycleA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0169_EGRErrorA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0169_CommandedEGRDutyCycleB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0169_ActualEGRDutyCycleB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0169_EGRErrorB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016A_CommandedIntakeAirFlowAControl());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016A_RelativeIntakeAirFlowAPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016A_CommandedIntakeAirFlowBControl());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016A_RelativeIntakeAirFlowBPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank1Sensor1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank1Sensor2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank2Sensor1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016B_ExhaustGasRecirculationTempBank2Sensor2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016C_CommandedThrottleActuatorAControl());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016C_RelativeThrottleAPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016C_CommandedThrottleActuatorBControl());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016C_RelativeThrottleBPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016D_CommandedFuelRailPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016D_FuelRailPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016D_FuelRailTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016E_CommandedInjectionControlPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016E_InjectionControlPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016F_TurbochargerCompressorInletPressureSensorA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID016F_TurbochargerCompressorInletPressureSensorB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0170_CommandedBoostPressureA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0170_BoostPressureSensorA());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0170_CommandedBoostPressureB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0170_BoostPressureSensorB());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0171_CommandedVariableGeometryTurboAPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0171_VariableGeometryTurboAPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0171_CommandedVariableGeometryTurboBPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0171_VariableGeometryTurboBPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0172_CommandedWastegateAPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0172_WastegateAPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0172_CommandedWastegateBPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0172_WastegateBPosition());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0173_ExhaustPressureSensorBank1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0173_ExhaustPressureSensorBank2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0174_TurbochargerARPM());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0174_TurbochargerBRPM());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerACompressorInletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerACompressorOutletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerATurbineInletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0175_TurbochargerATurbineOutletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBCompressorInletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBCompressorOutletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBTurbineInletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0176_TurbochargerBTurbineOutletTemperature());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank1Sensor1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank1Sensor2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank2Sensor1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0177_ChargeAirCoolerTemperatureBank2Sensor2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0178_ExhaustGasTemperatureBank1Sensor4());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor2());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor3());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0179_ExhaustGasTemperatureBank2Sensor4());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017A_DieselParticulateFilterBank1DeltaPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017A_DieselParticulateFilterBank1InletPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017A_DieselParticulateFilterBank1OutletPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017B_DieselParticulateFilterBank2DeltaPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017B_DieselParticulateFilterBank2InletPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017B_DieselParticulateFilterBank2OutletPressure());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017C_DPFBank1InletTemperatureSensor());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017C_DPFBank1OutletTemperatureSensor());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID017C_DPFBank2InletTemperatureSensor());
		Mode02PIDs.Add(PIDWithStringValue.PID017F_TotalEngineRunTime());
		Mode02PIDs.Add(PIDWithStringValue.PID017F_TotalIdleRunTime());
		Mode02PIDs.Add(PIDWithStringValue.PID017F_TotalRunTimeWithPTOActive());
		Mode02PIDs.Add(new PID_SupportedPids("0180", Mode02PIDs));
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0183_1());
		Mode02PIDs.Add(PIDWithFloatValueFormula.PID0183_2());
		Mode02PIDs.Add(new PID_SupportedPids("01A0", Mode02PIDs));
		Mode02PIDs.Add(new PID_SupportedPids("01C0", Mode02PIDs));
	}

	public async ValueTask<bool> Decode(string cmd, string response_header, OBDRequest request, byte[] data, TimeSpan timeStamp)
	{
		if (IsPIDTestingMode)
		{
			return true;
		}
		if (ShouldSetAsAvailable)
		{
			return DecodeWithoutRequest(cmd, data, timeStamp, request.Header, response_header);
		}
		if (cmd.StartsWith("02", StringComparison.Ordinal))
		{
			return DecodeWithoutRequest(cmd, data, timeStamp, request.Header, response_header);
		}
		bool result = false;
		IReadOnlyList<PID> readOnlyList = ((!(request is OBDMultiRequest)) ? request.PIDs : (request as OBDMultiRequest).PIDs[cmd]);
		if (readOnlyList != null && readOnlyList.Count > 0)
		{
			if (readOnlyList.Count == 1)
			{
				try
				{
					readOnlyList[0].Decode(data, timeStamp, response_header);
					result = true;
				}
				catch
				{
				}
			}
			else
			{
				foreach (PID item in readOnlyList)
				{
					try
					{
						if (item != null)
						{
							item.Decode(data, timeStamp, response_header);
							result = true;
						}
					}
					catch (Exception)
					{
					}
				}
			}
			return result;
		}
		return DecodeWithoutRequest(cmd, data, timeStamp, request.Header, response_header);
	}

	public bool DecodeDTC(string cmd, OBDRequest request, string response_header, byte[] data, TimeSpan timeStamp)
	{
		try
		{
			foreach (DTCItemV2 item in DTCDecoder.DecodeData(request, response_header, data))
			{
				item.Request = request;
				DTCs.Enqueue(item);
			}
			return true;
		}
		catch (Exception)
		{
		}
		return false;
	}

	private void Ff_req_ResponseReceived(OBDRequest request, string data)
	{
	}

	public bool DecodeWithoutRequest(string cmd, byte[] data, TimeSpan timeStamp, string request_header, string response_header)
	{
		bool result = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (SharedSettings.Current.UseOBD2)
		{
			if (cmd.StartsWith("02"))
			{
				string just_pid = "01" + cmd.Substring(2, 2);
				PID[] array = Mode02PIDs.Where((PID pID) => pID.Command == just_pid).ToArray();
				int num = array.Length;
				if (num > 0)
				{
					for (int num2 = 0; num2 < num; num2++)
					{
						int num3 = num2;
						try
						{
							array[num3].Decode(data, timeStamp, request_header);
							flag = true;
						}
						catch
						{
						}
					}
				}
			}
			else
			{
				PID[] array2 = null;
				array2 = ((!App.OBDReader.IsNissanConsult2Protocol) ? LiveDataPIDModel.PIDCollection.Where((PID pID) => !(pID is CustomPID) && pID.Command == cmd).ToArray() : LiveDataPIDModel.PIDCollection.Where((PID pID) => pID.Command == cmd).ToArray());
				PID[] array;
				if (array2.Length != 0)
				{
					array = array2;
				}
				else
				{
					array = LiveDataPIDs.Where((PID pID) => pID.Command == cmd).ToArray();
					if (ShouldSetAsAvailable)
					{
						PID[] array3 = array;
						for (int num4 = 0; num4 < array3.Length; num4++)
						{
							array3[num4].IsAvailable = true;
						}
					}
				}
				int num5 = array.Length;
				if (num5 > 0)
				{
					for (int num6 = 0; num6 < num5; num6++)
					{
						int num7 = num6;
						try
						{
							array[num7].Decode(data, timeStamp, response_header);
							flag = true;
						}
						catch
						{
						}
					}
				}
			}
		}
		if (CustomPIDViewModel.CurrentProfile.PidCollection.Count > 0)
		{
			CustomPID[] array4 = ((!string.IsNullOrEmpty(request_header)) ? CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.IsAvailable && customPID.Command == cmd && customPID.Header == request_header).ToArray() : CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.IsAvailable && customPID.Command == cmd).ToArray());
			int num8 = array4.Length;
			if (num8 > 0)
			{
				for (int num9 = 0; num9 < num8; num9++)
				{
					int num10 = num9;
					try
					{
						array4[num10].Decode(data, timeStamp, response_header);
						flag2 = true;
					}
					catch
					{
					}
				}
			}
		}
		if (CustomPIDViewModel.CurrentCustom.PidCollection.Count > 0)
		{
			CustomPID[] array5 = ((!string.IsNullOrEmpty(request_header)) ? CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.IsAvailable && customPID.Command == cmd && customPID.Header == request_header).ToArray() : CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.IsAvailable && customPID.Command == cmd).ToArray());
			int num11 = array5.Length;
			if (num11 > 0)
			{
				for (int num12 = 0; num12 < num11; num12++)
				{
					int num13 = num12;
					try
					{
						array5[num13].Decode(data, timeStamp, response_header);
						flag3 = true;
					}
					catch
					{
					}
				}
			}
		}
		if (flag | flag2 | flag3)
		{
			result = true;
		}
		return result;
	}

	public bool DecodeMode06(string PID, byte[] data, bool IsCAN)
	{
		bool flag = false;
		try
		{
			List<Mode6Test> decoded_tests = Mode6Test.DecodeFromBytes(PID, data, IsCAN);
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				foreach (Mode6Test item in decoded_tests)
				{
					Mode06TestCollection.Add(item);
				}
			});
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void ApplyDaihatsuFix()
	{
		foreach (PID liveDataPID in LiveDataPIDs)
		{
			if (liveDataPID.Command.StartsWith("01", StringComparison.Ordinal))
			{
				liveDataPID.Command = "21" + liveDataPID.Command.Substring(2) + "01";
				int result = 0;
				if (int.TryParse(liveDataPID.Command, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
				{
					liveDataPID.intCommand = result;
				}
				else
				{
					liveDataPID.intCommand = -1;
				}
				if (liveDataPID is PID_SupportedPids)
				{
					(liveDataPID as PID_SupportedPids).UpdateInterval();
				}
			}
		}
	}

	private void ApplyMode01Prefix()
	{
		string text = SharedSettings.Current.Mode01Prefix;
		PID pID = LiveDataPIDs.FirstOrDefault((PID pID3) => pID3.Id == 1);
		string text2 = pID.Command.Substring(0, pID.Command.Length - 2);
		if (text2 == text)
		{
			return;
		}
		foreach (PID liveDataPID in LiveDataPIDs)
		{
			if (!liveDataPID.Command.StartsWith("22F5") && liveDataPID.Command.StartsWith(text2))
			{
				string command = text + liveDataPID.Command.Substring(text2.Length);
				liveDataPID.Command = command;
				int result = 0;
				if (int.TryParse(liveDataPID.Command, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
				{
					liveDataPID.intCommand = result;
				}
				else
				{
					liveDataPID.intCommand = -1;
				}
			}
		}
		if (!(text == "22F4") && !(text == "01"))
		{
			return;
		}
		PID pID2 = LiveDataPIDs.FirstOrDefault((PID pID3) => pID3.Id == 242);
		text2 = pID2.Command.Substring(0, pID2.Command.Length - 2);
		if (text == "22F4")
		{
			text = "22F8";
		}
		else if (text == "01")
		{
			text = "09";
		}
		if (text2 == text)
		{
			return;
		}
		foreach (PID liveDataPID2 in LiveDataPIDs)
		{
			if (liveDataPID2.Command.StartsWith(text2))
			{
				string command2 = text + liveDataPID2.Command.Substring(text2.Length);
				liveDataPID2.Command = command2;
				int result2 = 0;
				if (int.TryParse(liveDataPID2.Command, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result2))
				{
					liveDataPID2.intCommand = result2;
				}
				else
				{
					liveDataPID2.intCommand = -1;
				}
			}
		}
	}

	public IEnumerable<IPIDFloatValue> FindPIDsByRole(Roles role)
	{
		IEnumerable<PID> first = LiveDataPIDs.Where((PID pID) => pID != null && pID is IPIDFloatValue && pID.IsAvailable && pID.Role == role);
		IEnumerable<CustomPID> second = CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID != null && customPID != null && customPID.Role == role);
		return (from pID in Enumerable.Concat(second: CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID != null && customPID.Role == role && customPID != null), first: first.Concat(second))
			select (IPIDFloatValue)pID).ToList();
	}

	public IPIDFloatValue FindPIDByRole(Roles role)
	{
		IPIDFloatValue value = null;
		if (_findByRoleCache.TryGetValue(role, out value))
		{
			return value;
		}
		try
		{
			if (!SharedSettings.Current.SensorsSearchOrderDefault)
			{
				value = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID.Role == role && customPID != null);
				if (value == null)
				{
					value = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID != null && customPID.Role == role);
					if (value == null)
					{
						value = LiveDataPIDs.FirstOrDefault((PID pID) => pID != null && pID is IPIDFloatValue && pID.IsAvailable && pID.Role == role) as IPIDFloatValue;
					}
				}
			}
			else
			{
				value = LiveDataPIDs.FirstOrDefault((PID pID) => pID != null && pID is IPIDFloatValue && pID.IsAvailable && pID.Role == role) as IPIDFloatValue;
				if (value == null)
				{
					value = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID != null && customPID.Role == role);
					if (value == null)
					{
						value = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID.Role == role && customPID != null);
					}
				}
			}
			if (value != null)
			{
				lock (_findByRoleLockObj)
				{
					_findByRoleCache[role] = value;
				}
			}
		}
		catch (Exception)
		{
		}
		if (value == null)
		{
			return null;
		}
		return value;
	}

	public IPIDFloatValue FindPIDByRole(Roles role, IPIDFloatValue default_pid)
	{
		IPIDFloatValue iPIDFloatValue = FindPIDByRole(role);
		if (iPIDFloatValue == null)
		{
			return default_pid;
		}
		return iPIDFloatValue;
	}

	internal IPID FindPIDById(int id)
	{
		IPID value = null;
		if (_findByIdCacheDict.TryGetValue(id, out value))
		{
			return value;
		}
		value = LiveDataPIDs.FirstOrDefault((PID pID) => pID != null && pID.Id == id);
		if (value == null)
		{
			value = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID.Id == id);
		}
		if (value == null)
		{
			value = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID.Id == id);
		}
		if (value != null)
		{
			lock (_idCacheLockObject)
			{
				_findByIdCacheDict[id] = value;
			}
		}
		return value;
	}

	internal IPID FindPIDByName(string name)
	{
		IPID value = null;
		if (_findByNameCacheDict.TryGetValue(name, out value))
		{
			return value;
		}
		value = LiveDataPIDs.FirstOrDefault((PID pID) => pID != null && pID.Name == name);
		if (value == null)
		{
			value = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID.Name == name);
		}
		if (value == null)
		{
			value = CustomPIDViewModel.CurrentCustom.PidCollection.FirstOrDefault((CustomPID customPID) => customPID != null && customPID.Name == name);
		}
		if (value != null)
		{
			lock (_nameCacheLockObject)
			{
				_findByNameCacheDict[name] = value;
			}
		}
		return value;
	}

	internal void ClearFindCache()
	{
		try
		{
			_findByIdCacheDict.Clear();
			_findByNameCacheDict.Clear();
			_findByRoleCache.Clear();
		}
		catch (Exception)
		{
		}
	}

	public void ResetFuelDistanceSpeed()
	{
		if (LiveDataPIDs == null)
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			PID_AVGFuelConsumption pID_AVGFuelConsumption = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_AVGFuelConsumption) as PID_AVGFuelConsumption;
			PID_AvgSpeed pID_AvgSpeed = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_AvgSpeed) as PID_AvgSpeed;
			PID_TotalFuelUsed pID_TotalFuelUsed = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalFuelUsed) as PID_TotalFuelUsed;
			PID_TotalDistance pID_TotalDistance = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalDistance) as PID_TotalDistance;
			PID_EV_EnergyUsed pID_EV_EnergyUsed = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_EV_EnergyUsed) as PID_EV_EnergyUsed;
			PID_EV_EnergyMoney pID_EV_EnergyMoney = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_EV_EnergyMoney) as PID_EV_EnergyMoney;
			PID_EV_AvgEnergyConsumption_Dist_kWh pID_EV_AvgEnergyConsumption_Dist_kWh = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_EV_AvgEnergyConsumption_Dist_kWh) as PID_EV_AvgEnergyConsumption_Dist_kWh;
			PID_EV_AvgEnergyConsumption_kWh_Dist obj = LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_EV_AvgEnergyConsumption_kWh_Dist) as PID_EV_AvgEnergyConsumption_kWh_Dist;
			pID_TotalDistance?.ResetValues();
			pID_TotalFuelUsed?.ResetValues();
			pID_AvgSpeed?.ResetValues();
			pID_AVGFuelConsumption?.ResetValues();
			pID_EV_EnergyUsed?.ResetValues();
			pID_EV_EnergyMoney?.ResetValues();
			pID_EV_AvgEnergyConsumption_Dist_kWh?.ResetValues();
			obj?.ResetValues();
		});
	}
}
