using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

public class PID_InstantFuelRate : CalculatedPIDV2
{
	private Dictionary<int, int> VolumetricEfficiency;

	private double Stechiometric;

	private double fuel_density;

	private double air_density;

	private double atmospheric_pressure;

	private UnitsHelper.Units maf_units = UnitsHelper.Units.grams_sec;

	private bool checkRPM300;

	private FuelFlowCalculationSchemes CurrentCalculationScheme = FuelFlowCalculationSchemes.FuelRate;

	private IPIDFloatValue FuelRate;

	private IPIDFloatValue MAF;

	private IPIDFloatValue MAP;

	private IPIDFloatValue IAT;

	private IPIDFloatValue RPM;

	private IPIDFloatValue AFR_LAMBDA;

	private IPIDFloatValue FSS;

	private IPIDFloatValue LOAD_ABS;

	private IPIDFloatValue LOAD_PCT;

	private IPIDFloatValue Economizer;

	private IPIDFloatValue BARO;

	private IPIDFloatValue AMBIENT_TEMP;

	private IPIDFloatValue O2_V1;

	private IPIDFloatValue O2_V2;

	private IPIDFloatValue INJECTOR;

	private IPIDFloatValue CYCLE_CONSUMPTION;

	private IPIDWithStringValue FUEL_TYPE_PID;

	private bool BARO_AND_AMBIENT_TEMP_AVAILABLE;

	private TimeSpan last_tick;

	public PID_InstantFuelRate(PID_EconomizerFSSandThrottlePosition economizer)
		: base(PID.GetResourceString("PID_CalculatedInstantFuelRate"), "INSTANT_FUEL_RATE", UnitsHelper.Units.Lh, 0.0, 30.0, Roles.CALC_InstantFuelRate)
	{
		ShortName = Translate.GetString("PID_CalculatedInstantFuelRate_Short");
		Id = 230;
		Economizer = economizer;
		LowPriorityInterval = 300;
	}

	private double GetVolumetricEfficiency(double RPM)
	{
		if (RPM >= (double)VolumetricEfficiency.Keys.Last())
		{
			return VolumetricEfficiency.Values.Last();
		}
		if (RPM <= (double)VolumetricEfficiency.Keys.First())
		{
			return VolumetricEfficiency.Values.First();
		}
		int num = (int)RPM;
		int key = 0;
		int num2 = int.MaxValue;
		foreach (int key2 in VolumetricEfficiency.Keys)
		{
			if (Math.Abs(num - key2) < num2)
			{
				key = key2;
			}
		}
		return VolumetricEfficiency[key];
	}

	public override void Initialize()
	{
		ResetValues();
		requiredPIDs.Clear();
		lowPriorityRequiredPIDs.Clear();
		air_density = 1.2041;
		atmospheric_pressure = 101.325;
		List<PID> liveDataPIDs = App.OBDReader.CurrentCarData.LiveDataPIDs;
		FuelRate = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.InstantFuelRate);
		if (FuelRate == null)
		{
			FuelRate = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 123) as IPIDFloatValue;
		}
		MAF = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.MAF);
		if (MAF == null)
		{
			if (App.OBDReader.IsNissanConsult2Protocol)
			{
				MAF = liveDataPIDs.FirstOrDefault((PID pID) => pID.Command == "221209") as IPIDFloatValue;
			}
			else
			{
				MAF = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 16) as IPIDFloatValue;
			}
		}
		MAP = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.MAP);
		if (MAP == null)
		{
			MAP = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 11) as IPIDFloatValue;
		}
		IAT = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.IAT);
		if (IAT == null)
		{
			IAT = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 15) as IPIDFloatValue;
		}
		RPM = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM);
		if (RPM == null)
		{
			if (App.OBDReader.IsNissanConsult2Protocol)
			{
				RPM = liveDataPIDs.FirstOrDefault((PID pID) => pID.Command == "221201") as IPIDFloatValue;
			}
			else
			{
				RPM = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 12) as IPIDFloatValue;
			}
		}
		AFR_LAMBDA = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LAMBDA);
		if (AFR_LAMBDA == null)
		{
			AFR_LAMBDA = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 92) as IPIDFloatValue;
		}
		Economizer = liveDataPIDs.FirstOrDefault((PID pID) => pID.Command == "ECONOMIZER") as IPIDFloatValue;
		LOAD_ABS = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LOAD_ABS);
		if (LOAD_ABS == null)
		{
			LOAD_ABS = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 91) as IPIDFloatValue;
		}
		LOAD_PCT = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LOAD_PCT);
		if (LOAD_PCT == null)
		{
			LOAD_PCT = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 4) as IPIDFloatValue;
		}
		BARO = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.BARO);
		if (BARO == null)
		{
			BARO = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 67) as IPIDFloatValue;
		}
		AMBIENT_TEMP = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.AMBIENT_TEMP);
		if (AMBIENT_TEMP == null)
		{
			AMBIENT_TEMP = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 94) as IPIDFloatValue;
		}
		INJECTOR = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Injection);
		if (INJECTOR == null)
		{
			INJECTOR = SharedSettings.Current.GetInjectorPID() as IPIDFloatValue;
		}
		CYCLE_CONSUMPTION = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.CycleFuelConsumption);
		if (AMBIENT_TEMP != null && BARO != null && AMBIENT_TEMP.IsAvailable && BARO.IsAvailable)
		{
			BARO_AND_AMBIENT_TEMP_AVAILABLE = true;
		}
		else
		{
			BARO_AND_AMBIENT_TEMP_AVAILABLE = false;
		}
		if (SharedSettings.Current.FuelType == FuelTypes.FlexFuelOBDII)
		{
			FUEL_TYPE_PID = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 106) as IPIDWithStringValue;
			if (!FUEL_TYPE_PID.IsAvailable)
			{
				FUEL_TYPE_PID = null;
			}
		}
		else
		{
			FUEL_TYPE_PID = null;
		}
		VolumetricEfficiency = new Dictionary<int, int>();
		VolumetricEfficiency.Add(1000, SharedSettings.Current.VE1000);
		VolumetricEfficiency.Add(2000, SharedSettings.Current.VE2000);
		VolumetricEfficiency.Add(3000, SharedSettings.Current.VE3000);
		VolumetricEfficiency.Add(4000, SharedSettings.Current.VE4000);
		VolumetricEfficiency.Add(5000, SharedSettings.Current.VE5000);
		VolumetricEfficiency.Add(6000, SharedSettings.Current.VE6000);
		VolumetricEfficiency.Add(7000, SharedSettings.Current.VE7000);
		VolumetricEfficiency.Add(8000, SharedSettings.Current.VE8000);
		SetFuelProperties();
		if (SharedSettings.Current.FuelFlowCalculationScheme == FuelFlowCalculationSchemes.Auto)
		{
			if (FuelRate != null && FuelRate.IsAvailable)
			{
				requiredPIDs.Add(FuelRate);
				DependencyPID = FuelRate;
				CurrentCalculationScheme = FuelFlowCalculationSchemes.FuelRate;
			}
			else if (CYCLE_CONSUMPTION != null && CYCLE_CONSUMPTION.IsAvailable && RPM != null && RPM.IsAvailable)
			{
				Init_CycleConsumption();
				CurrentCalculationScheme = FuelFlowCalculationSchemes.CycleConsumption;
			}
			else if (MAF != null && MAF.IsAvailable)
			{
				Init_MAF();
				CurrentCalculationScheme = FuelFlowCalculationSchemes.MAF;
			}
			else if (MAP != null && IAT != null && RPM != null && MAP.IsAvailable && IAT.IsAvailable && RPM.IsAvailable)
			{
				Init_MAP();
				CurrentCalculationScheme = FuelFlowCalculationSchemes.MAP;
			}
			else if (LOAD_ABS != null && RPM != null && LOAD_ABS.IsAvailable && RPM.IsAvailable)
			{
				Init_Load_ABS();
				CurrentCalculationScheme = FuelFlowCalculationSchemes.LOAD_ABS;
			}
			else if (INJECTOR != null && INJECTOR.IsAvailable && RPM != null && RPM.IsAvailable)
			{
				Init_Injector();
				CurrentCalculationScheme = FuelFlowCalculationSchemes.Injector;
			}
			else
			{
				IsAvailable = false;
			}
		}
		else
		{
			CurrentCalculationScheme = SharedSettings.Current.FuelFlowCalculationScheme;
			switch (CurrentCalculationScheme)
			{
			case FuelFlowCalculationSchemes.FuelRate:
				requiredPIDs.Add(FuelRate);
				DependencyPID = FuelRate;
				break;
			case FuelFlowCalculationSchemes.CycleConsumption:
				Init_CycleConsumption();
				break;
			case FuelFlowCalculationSchemes.LOAD_ABS:
				Init_Load_ABS();
				break;
			case FuelFlowCalculationSchemes.MAF:
				Init_MAF();
				break;
			case FuelFlowCalculationSchemes.MAP:
				Init_MAP();
				break;
			case FuelFlowCalculationSchemes.Injector:
				Init_Injector();
				break;
			}
		}
		if (SharedSettings.Current.FilterRPM300 && RPM != null && RPM.IsAvailable && RequiredPIDs.Contains(RPM))
		{
			checkRPM300 = true;
		}
		else
		{
			checkRPM300 = false;
		}
		PrintToDebugLog();
		base.Initialize();
	}

	private void PrintToDebugLog()
	{
		if (App.OBDSimulator.IsActive || App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
		{
			return;
		}
		try
		{
			IPID[] array = new IPIDFloatValue[16]
			{
				FuelRate, MAF, MAP, IAT, RPM, AFR_LAMBDA, FSS, LOAD_ABS, LOAD_PCT, Economizer,
				BARO, AMBIENT_TEMP, O2_V1, O2_V2, INJECTOR, CYCLE_CONSUMPTION
			};
			IPID[] array2 = array;
			string[] array3 = new string[16]
			{
				"FuelRate", "MAF", "MAP", "IAT", "RPM", "AFR_LAMBDA", "FSS", "LOAD_ABS", "LOAD_PCT", "Economizer",
				"BARO", "AMBIENT_TEMP", "O2_V1", "O2_V2", "INJECTOR", "CYCLE_CONSUMPTION"
			};
			StringBuilder stringBuilder = new StringBuilder(6 + array2.Length);
			stringBuilder.Append("\n[FUELRATE: ");
			stringBuilder.Append(CurrentCalculationScheme.ToString());
			stringBuilder.Append(";");
			for (int num = 0; num < array2.Length; num++)
			{
				stringBuilder.Append(PidToDebugString(array3[num], array2[num]));
			}
			stringBuilder.Append("]\n");
			App.OBDReader.DebugWrite(stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
	}

	private string PidToDebugString(string name, IPID pid)
	{
		if (pid == null)
		{
			return name + "=null;";
		}
		return name + "=" + pid.Id + ":" + pid.IsAvailable + ":" + pid.Name.ToString() + ";";
	}

	private void Init_CycleConsumption()
	{
		if (RPM != null)
		{
			requiredPIDs.Add(RPM);
		}
		if (CYCLE_CONSUMPTION != null)
		{
			requiredPIDs.Add(CYCLE_CONSUMPTION);
		}
		DependencyPID = CYCLE_CONSUMPTION;
	}

	private void SetFuelProperties()
	{
		FuelTypes fuelTypes = SharedSettings.Current.FuelType;
		if (fuelTypes == FuelTypes.FlexFuelOBDII && FUEL_TYPE_PID != null)
		{
			switch (FUEL_TYPE_PID.IntValue)
			{
			case 2:
			case 10:
				fuelTypes = FuelTypes.Methanol;
				break;
			case 3:
			case 11:
			case 18:
				fuelTypes = FuelTypes.Ethanol;
				break;
			case 4:
			case 19:
			case 23:
				fuelTypes = FuelTypes.Diesel;
				break;
			case 5:
			case 12:
				fuelTypes = FuelTypes.Propan;
				break;
			case 6:
			case 13:
				fuelTypes = FuelTypes.Propan;
				break;
			case 7:
			case 14:
				fuelTypes = FuelTypes.Propan;
				break;
			default:
				fuelTypes = FuelTypes.Gasoline;
				break;
			}
		}
		switch (fuelTypes)
		{
		case FuelTypes.Diesel:
			Stechiometric = 15.0;
			fuel_density = 0.832;
			break;
		case FuelTypes.Propan:
			Stechiometric = 15.5;
			fuel_density = 0.493;
			break;
		case FuelTypes.Methan:
			Stechiometric = 17.2;
			fuel_density = 0.656;
			break;
		case FuelTypes.Methanol:
			Stechiometric = 6.4;
			fuel_density = 0.792;
			break;
		case FuelTypes.Ethanol:
			Stechiometric = 9.0;
			fuel_density = 0.789;
			break;
		case FuelTypes.Custom:
			Stechiometric = SharedSettings.Current.CustomFuelAF;
			fuel_density = SharedSettings.Current.CustomFuelDensity;
			break;
		case FuelTypes.EvNoFuel:
			Stechiometric = 1.0;
			fuel_density = 1.0;
			break;
		default:
			Stechiometric = 14.7;
			fuel_density = 0.73;
			break;
		}
	}

	private void Init_Injector()
	{
		if (INJECTOR == null)
		{
			IsAvailable = false;
			return;
		}
		requiredPIDs.Add(INJECTOR);
		requiredPIDs.Add(RPM);
		if (SharedSettings.Current.DetectZeroFuelConsumption && Economizer.IsAvailable)
		{
			requiredPIDs.Add(Economizer);
		}
		DependencyPID = INJECTOR;
	}

	private void Init_MAP()
	{
		requiredPIDs.Add(MAP);
		if ((AFR_LAMBDA as PID).IsAvailable && !SharedSettings.Current.FuelFlowUseFixedAFR)
		{
			requiredPIDs.Add(AFR_LAMBDA);
		}
		if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable)
		{
			requiredPIDs.Add(Economizer);
		}
		lowPriorityRequiredPIDs.Add(IAT);
		Init_Diesel();
		requiredPIDs.Add(RPM);
		DependencyPID = RPM;
	}

	private void Init_MAF()
	{
		if ((AFR_LAMBDA as PID).IsAvailable && !SharedSettings.Current.FuelFlowUseFixedAFR)
		{
			requiredPIDs.Add(AFR_LAMBDA);
		}
		if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable)
		{
			requiredPIDs.Add(Economizer);
		}
		Init_Diesel();
		requiredPIDs.Add(MAF);
		if (SharedSettings.Current.FilterRPM300 && RPM != null && RPM.IsAvailable)
		{
			requiredPIDs.Add(RPM);
		}
		if (MAF != null)
		{
			maf_units = MAF.Units;
		}
		DependencyPID = MAF;
	}

	private void Init_Load_ABS()
	{
		requiredPIDs.Add(RPM);
		if ((AFR_LAMBDA as PID).IsAvailable && !SharedSettings.Current.FuelFlowUseFixedAFR)
		{
			requiredPIDs.Add(AFR_LAMBDA);
		}
		if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable)
		{
			requiredPIDs.Add(Economizer);
		}
		if (BARO_AND_AMBIENT_TEMP_AVAILABLE)
		{
			lowPriorityRequiredPIDs.Add(BARO);
			lowPriorityRequiredPIDs.Add(AMBIENT_TEMP);
		}
		Init_Diesel();
		requiredPIDs.Add(LOAD_ABS);
		DependencyPID = RPM;
	}

	private void Init_Diesel()
	{
		if (SharedSettings.Current.FuelType == FuelTypes.Diesel && CurrentCalculationScheme != FuelFlowCalculationSchemes.CycleConsumption && (LOAD_PCT as PID).IsAvailable)
		{
			requiredPIDs.Add(LOAD_PCT);
		}
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (checkRPM300 && RPM.Value <= 300.0)
		{
			result = 0.0;
			return true;
		}
		switch (CurrentCalculationScheme)
		{
		case FuelFlowCalculationSchemes.FuelRate:
			if (FuelRate.Units == UnitsHelper.Units.Lh)
			{
				result = FuelRate.Value * SharedSettings.Current.FuelFlowCorrectionFactor;
				return true;
			}
			if (FuelRate.Units == UnitsHelper.Units.grams_sec)
			{
				double num3 = FuelRate.Value / fuel_density;
				double num4 = 3.6 * num3;
				result = num4 * SharedSettings.Current.FuelFlowCorrectionFactor;
				return true;
			}
			if (FuelRate.Units == UnitsHelper.Units.kg_h)
			{
				double num5 = FuelRate.Value * 1000.0 / 3600.0 / fuel_density;
				double num6 = 3.6 * num5;
				result = num6 * SharedSettings.Current.FuelFlowCorrectionFactor;
				return true;
			}
			result = double.NaN;
			return false;
		case FuelFlowCalculationSchemes.MAF:
		{
			if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable && Economizer.Value == 0.0)
			{
				result = 0.0;
				return true;
			}
			double mAF = ((maf_units != UnitsHelper.Units.kg_h) ? (MAF.Value * 3.6) : MAF.Value);
			result = GetFuelFromAir(mAF) * SharedSettings.Current.FuelFlowCorrectionFactor;
			return true;
		}
		case FuelFlowCalculationSchemes.MAP:
		{
			if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable && Economizer.Value == 0.0)
			{
				result = 0.0;
				return true;
			}
			double num10 = MAP.Value;
			if (MAP.Units == UnitsHelper.Units.mbar)
			{
				num10 *= 0.1;
			}
			else if (MAP.Units == UnitsHelper.Units.bar)
			{
				num10 *= 100.0;
			}
			else if (MAP.Units == UnitsHelper.Units.hPa)
			{
				num10 *= 0.1;
			}
			else if (MAP.Units == UnitsHelper.Units.MPa)
			{
				num10 *= 1000.0;
			}
			else if (MAP.Units == UnitsHelper.Units.Pa)
			{
				num10 *= 0.001;
			}
			double mAF3 = RPM.Value * num10 / (IAT.Value + 273.15) * 2.0 / 60.0 * (GetVolumetricEfficiency(RPM.Value) / 100.0) * SharedSettings.Current.EngineDisplacement * 28.97 / 8.3144598;
			result = GetFuelFromAir(mAF3) * SharedSettings.Current.FuelFlowCorrectionFactor;
			return true;
		}
		case FuelFlowCalculationSchemes.LOAD_ABS:
		{
			if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable && Economizer.Value == 0.0)
			{
				result = 0.0;
				return true;
			}
			double num8 = 1.184;
			if (BARO_AND_AMBIENT_TEMP_AVAILABLE)
			{
				double num9 = BARO.Value;
				if (BARO.Units == UnitsHelper.Units.mbar)
				{
					num9 *= 0.1;
				}
				else if (BARO.Units == UnitsHelper.Units.bar)
				{
					num9 *= 100.0;
				}
				num8 = PID_PowerFromAcceleration.GetAirDensity(num9, AMBIENT_TEMP.Value);
			}
			if (num8 == 0.0)
			{
				num8 = 1.184;
			}
			double mAF2 = LOAD_ABS.Value / 100.0 * num8 / (SharedSettings.Current.EngineDisplacement / (double)SharedSettings.Current.EngineCylinders) * (double)SharedSettings.Current.EngineCylinders / 2.0 * RPM.Value / 60.0;
			result = GetFuelFromAir(mAF2) * SharedSettings.Current.FuelFlowCorrectionFactor;
			return true;
		}
		case FuelFlowCalculationSchemes.Injector:
		{
			if (last_tick.Ticks == 0L)
			{
				last_tick = new TimeSpan(DateTimeNowHelper.NowSafe.Ticks);
				result = 0.0;
				return false;
			}
			if (SharedSettings.Current.DetectZeroFuelConsumption && (Economizer as PID).IsAvailable && Economizer.Value == 0.0)
			{
				result = 0.0;
				return true;
			}
			double num7 = RPM.Value / 60.0 * ((double)(SharedSettings.Current.EngineCylinders / 2) * INJECTOR.Value / 1000.0) * (SharedSettings.Current.InjectorFlow / 1000.0 / 60.0) * 3600.0;
			result = num7 * SharedSettings.Current.FuelFlowCorrectionFactor;
			last_tick = new TimeSpan(DateTimeNowHelper.NowSafe.Ticks);
			return true;
		}
		case FuelFlowCalculationSchemes.CycleConsumption:
		{
			double value = RPM.Value;
			double num = CYCLE_CONSUMPTION.Value;
			switch (CYCLE_CONSUMPTION.Units)
			{
			case UnitsHelper.Units.mm3_stroke:
				num /= 1000000.0;
				break;
			case UnitsHelper.Units.mg_stroke:
				num = num / 1000.0 / fuel_density / 1000.0;
				break;
			case UnitsHelper.Units.g_stroke:
				num = num / fuel_density / 1000.0;
				break;
			case UnitsHelper.Units.mgpc:
				num = num / 1000.0 / fuel_density / 1000.0;
				break;
			}
			double num2 = num * 2.0 * value * 60.0;
			result = num2 * SharedSettings.Current.FuelFlowCorrectionFactor;
			return true;
		}
		default:
			result = 0.0;
			return false;
		}
	}

	private double GetFuelFromAir(double MAF)
	{
		if (FUEL_TYPE_PID != null)
		{
			SetFuelProperties();
		}
		if (SharedSettings.Current.FuelType == FuelTypes.Diesel)
		{
			MAF = MAF * LOAD_PCT.Value / 100.0;
		}
		return MAF / GetAFRLambdaValue() / fuel_density;
	}

	private double GetAFRLambdaValue()
	{
		if (SharedSettings.Current.FuelFlowUseFixedAFR)
		{
			return Stechiometric;
		}
		if ((AFR_LAMBDA as PID).IsAvailable && AFR_LAMBDA.Value != 0.0 && double.IsFinite(AFR_LAMBDA.Value))
		{
			if (SharedSettings.Current.FuelType == FuelTypes.Gasoline && SharedSettings.Current.ShowAirFuelBasedOnStoichiometric)
			{
				if (SharedSettings.Current.FilterWrongAFValues)
				{
					double value = AFR_LAMBDA.Value;
					if (value > 29.4 || value < 1.47)
					{
						return Stechiometric;
					}
					return value;
				}
				return AFR_LAMBDA.Value;
			}
			double num = AFR_LAMBDA.Value * Stechiometric;
			if (SharedSettings.Current.FilterWrongAFValues)
			{
				if (num > 29.4 || num < 1.47)
				{
					return Stechiometric;
				}
				return num;
			}
			return num;
		}
		return Stechiometric;
	}
}
