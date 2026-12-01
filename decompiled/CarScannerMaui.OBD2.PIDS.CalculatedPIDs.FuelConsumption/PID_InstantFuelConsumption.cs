using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_InstantFuelConsumption : CalculatedPIDV2
{
	private IPIDFloatValue VSS;

	private IPIDFloatValue FuelRate;

	public PID_InstantFuelConsumption(PID_InstantFuelRate fuelRate)
		: base(PID.GetResourceString("PID_CalculatedInstantFuelConsumption"), "INSTANT_FUEL_CONSUMPTION", UnitsHelper.Units.liters100km, 0.0, 50.0, Roles.CALC_InstantFuelConsumption)
	{
		Minimum = 0.0;
		Maximum = 50.0;
		Command = "INSTANT_FUEL_CONSUMPTION";
		ShortName = Translate.GetString("PID_CalculatedInstantFuelConsumption_Short");
		FuelRate = fuelRate;
		Id = 231;
	}

	public override void Initialize()
	{
		List<PID> liveDataPIDs = App.OBDReader.CurrentCarData.LiveDataPIDs;
		requiredPIDs.Clear();
		lowPriorityRequiredPIDs.Clear();
		PID pID = liveDataPIDs.FirstOrDefault((PID pID2) => pID2 is PID_GPSSpeed);
		if (SharedSettings.Current.UseGPSForFuelConsumption && SharedSettings.Current.UseGPS && pID != null && pID.IsAvailable)
		{
			VSS = pID as IPIDFloatValue;
		}
		else
		{
			VSS = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
			if (VSS == null)
			{
				if (App.OBDReader.IsNissanConsult2Protocol)
				{
					VSS = liveDataPIDs.FirstOrDefault((PID pID2) => pID2.Command == "2212A1") as PIDWithFloatValueFormula;
				}
				else
				{
					VSS = liveDataPIDs.FirstOrDefault((PID pID2) => pID2.Id == 13) as PIDWithFloatValueFormula;
				}
				if (VSS == null)
				{
					CustomPID customPID = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID2) => customPID2 != null && ((IPIDFloatValue)customPID2).Units == UnitsHelper.Units.kmh);
					if (customPID != null)
					{
						VSS = customPID;
					}
				}
			}
		}
		if (FuelRate != null && VSS != null && FuelRate.IsAvailable && VSS.IsAvailable)
		{
			requiredPIDs.Add(FuelRate);
			requiredPIDs.Add(VSS);
			DependencyPID = VSS;
		}
		else
		{
			IsAvailable = false;
		}
		base.Initialize();
		string text = ((VSS == null) ? "null" : $"Id={VSS.Id}:{VSS.Name}:{VSS.IsAvailable}");
		string data = "\r\n[InstantFuelConsumption VSS=" + text + "]\r\n";
		App.OBDReader.DebugWrite(data);
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (Math.Abs(VSS.Value) < 1E-05)
		{
			result = double.PositiveInfinity;
		}
		else
		{
			_ = VSS.Value;
			double value = FuelRate.Value;
			double num = 100.0 / VSS.Value;
			if (double.IsFinite(num) && double.IsFinite(value))
			{
				result = num * FuelRate.Value;
			}
			else
			{
				result = double.PositiveInfinity;
			}
		}
		return true;
	}
}
