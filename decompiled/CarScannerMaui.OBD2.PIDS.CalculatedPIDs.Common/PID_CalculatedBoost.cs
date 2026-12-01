using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_CalculatedBoost : CalculatedPIDV2
{
	private IPIDFloatValue MAP;

	private IPIDFloatValue BARO;

	private IPIDFloatValue IAT;

	private IPIDFloatValue RPM;

	private IPIDFloatValue LOAD_ABS;

	private IPIDFloatValue LOAD_PCT;

	private IPIDFloatValue MAF;

	private IPIDFloatValue AMBIENT_TEMP;

	private BoostCalculationMethods boostCalculationMethod;

	private bool BARO_AND_AMBIENT_TEMP_AVAILABLE;

	private double fuel_density;

	private double air_density;

	private double atmospheric_pressure;

	private Dictionary<int, int> VolumetricEfficiency;

	public PID_CalculatedBoost()
		: base(PID.GetResourceString("PID_CalculatedBoost"), "CALC_BOOST", SharedSettings.Current.Pressure_use_kpa ? UnitsHelper.Units.bar : UnitsHelper.Units.psi)
	{
		Minimum = 0.0;
		Maximum = 200.0;
		Command = "CALC_BOOST";
		Id = 237;
		LowPriorityInterval = 300;
	}

	public override void Initialize()
	{
		List<PID> liveDataPIDs = App.OBDReader.CurrentCarData.LiveDataPIDs;
		requiredPIDs.Clear();
		lowPriorityRequiredPIDs.Clear();
		if (SharedSettings.Current.Pressure_use_kpa)
		{
			Units = UnitsHelper.Units.bar;
		}
		else
		{
			Units = UnitsHelper.Units.psi;
		}
		BARO_AND_AMBIENT_TEMP_AVAILABLE = false;
		air_density = 1.2041;
		atmospheric_pressure = 101.325;
		VolumetricEfficiency = new Dictionary<int, int>();
		VolumetricEfficiency.Add(1000, SharedSettings.Current.VE1000);
		VolumetricEfficiency.Add(2000, SharedSettings.Current.VE2000);
		VolumetricEfficiency.Add(3000, SharedSettings.Current.VE3000);
		VolumetricEfficiency.Add(4000, SharedSettings.Current.VE4000);
		VolumetricEfficiency.Add(5000, SharedSettings.Current.VE5000);
		VolumetricEfficiency.Add(6000, SharedSettings.Current.VE6000);
		VolumetricEfficiency.Add(7000, SharedSettings.Current.VE7000);
		VolumetricEfficiency.Add(8000, SharedSettings.Current.VE8000);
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
		LOAD_ABS = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.LOAD_ABS);
		if (LOAD_ABS == null)
		{
			LOAD_ABS = liveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 91) as IPIDFloatValue;
		}
		if (SharedSettings.Current.BoostCalculationMethod == BoostCalculationMethods.Auto)
		{
			if (MAP != null && MAP.IsAvailable)
			{
				boostCalculationMethod = BoostCalculationMethods.MAP;
			}
			else if (LOAD_ABS != null && LOAD_ABS.IsAvailable && RPM != null && RPM.IsAvailable)
			{
				boostCalculationMethod = BoostCalculationMethods.LOAD_ABS;
			}
			else
			{
				if (MAF == null || !MAF.IsAvailable || IAT == null || !IAT.IsAvailable || RPM == null || !RPM.IsAvailable)
				{
					IsAvailable = false;
					base.Initialize();
					return;
				}
				boostCalculationMethod = BoostCalculationMethods.MAF;
			}
		}
		else
		{
			boostCalculationMethod = SharedSettings.Current.BoostCalculationMethod;
		}
		switch (boostCalculationMethod)
		{
		case BoostCalculationMethods.LOAD_ABS:
			Init_LOAD_ABS();
			break;
		case BoostCalculationMethods.MAF:
			Init_MAF();
			break;
		case BoostCalculationMethods.MAP:
			Init_MAP();
			break;
		}
		base.Initialize();
	}

	private void Init_LOAD_ABS()
	{
		if (RPM != null)
		{
			requiredPIDs.Add(RPM);
		}
		if (LOAD_ABS != null)
		{
			requiredPIDs.Add(LOAD_ABS);
		}
		if (BARO != null && BARO.IsAvailable && AMBIENT_TEMP != null && AMBIENT_TEMP.IsAvailable)
		{
			lowPriorityRequiredPIDs.Add(BARO);
			lowPriorityRequiredPIDs.Add(AMBIENT_TEMP);
			BARO_AND_AMBIENT_TEMP_AVAILABLE = true;
		}
		else
		{
			BARO_AND_AMBIENT_TEMP_AVAILABLE = false;
		}
		DependencyPID = LOAD_ABS;
	}

	private void Init_MAF()
	{
		if (MAF != null)
		{
			requiredPIDs.Add(MAF as PID);
		}
		if (RPM != null)
		{
			requiredPIDs.Add(RPM as PID);
		}
		if (IAT != null)
		{
			lowPriorityRequiredPIDs.Add(IAT);
		}
		DependencyPID = MAF;
	}

	private void Init_MAP()
	{
		if (MAP != null)
		{
			requiredPIDs.Add(MAP as PID);
		}
		if (BARO != null && BARO.IsAvailable)
		{
			lowPriorityRequiredPIDs.Add(BARO);
		}
		DependencyPID = MAP;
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

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		switch (boostCalculationMethod)
		{
		case BoostCalculationMethods.MAP:
			result = GetBoostFromMAP(MAP.Value);
			return true;
		case BoostCalculationMethods.LOAD_ABS:
		{
			if (BARO_AND_AMBIENT_TEMP_AVAILABLE)
			{
				air_density = PID_PowerFromAcceleration.GetAirDensity(BARO.Value, AMBIENT_TEMP.Value);
			}
			if (air_density == 0.0)
			{
				air_density = 1.184;
			}
			double maf = LOAD_ABS.Value / 100.0 * air_density / (SharedSettings.Current.EngineDisplacement / (double)SharedSettings.Current.EngineCylinders) * (double)SharedSettings.Current.EngineCylinders / 2.0 * RPM.Value / 60.0;
			double mAPFromMAF = GetMAPFromMAF(maf);
			if (double.IsNaN(mAPFromMAF))
			{
				result = double.NaN;
			}
			else
			{
				result = GetBoostFromMAP(mAPFromMAF);
			}
			return true;
		}
		case BoostCalculationMethods.MAF:
		{
			double map = ((MAF.Units != UnitsHelper.Units.kg_h) ? GetMAPFromMAF(MAF.Value) : GetMAPFromMAF(MAF.Value * 2.777777777778));
			if (double.IsNaN(map))
			{
				result = double.NaN;
			}
			else
			{
				double boostFromMAP = GetBoostFromMAP(map);
				result = boostFromMAP;
			}
			return true;
		}
		default:
			result = 0.0;
			return false;
		}
	}

	private double GetBoostFromMAP(double map)
	{
		double num = map;
		num = ((BARO == null || !BARO.IsAvailable || !(BARO.Value > 0.0)) ? (num - 101.325) : (num - BARO.Value));
		double result = num;
		if (Units == UnitsHelper.Units.psi)
		{
			result = num * 0.14503773800722;
		}
		else if (Units == UnitsHelper.Units.bar)
		{
			result = num * 0.01;
		}
		return result;
	}

	private double GetMAPFromMAF(double maf)
	{
		if (IAT == null || !IAT.IsAvailable || RPM == null || !RPM.IsAvailable)
		{
			return double.NaN;
		}
		double value = IAT.Value;
		double value2 = RPM.Value;
		double num = 28.96;
		double num2 = 8.314459848;
		return maf * (value + 273.0) / (num / num2 * (value2 / 60.0) * (SharedSettings.Current.EngineDisplacement / 2.0) * (GetVolumetricEfficiency(value2) / 100.0));
	}
}
