using System.Linq;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_DistanceToEmpty : CalculatedPIDV2
{
	private IPIDFloatValue FUEL_LEVEL;

	private IPIDFloatValue AVG_CONSUMTPION_STATS;

	private IPIDFloatValue CURRENT_DISTANCE;

	private IPIDFloatValue CURRENT_AVG_CONSUMPTION;

	private IPIDFloatValue TOTAL_DISTANCE_STATS;

	public PID_DistanceToEmpty()
		: base(PID.GetResourceString("PID_DistanceToEmpty"), "DISTANCE_TO_EMPTY", UnitsHelper.Units.km)
	{
		Minimum = 0.0;
		Maximum = 100000.0;
		Command = "DISTANCE_TO_EMPTY";
		ShortName = PID.GetResourceString("PID_DistanceToEmpty_Short");
	}

	public override void Initialize()
	{
		requiredPIDs.Clear();
		FUEL_LEVEL = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.FuelLevelInputLiters);
		if (FUEL_LEVEL == null)
		{
			FUEL_LEVEL = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.FuelLevelInputPercent);
		}
		if (FUEL_LEVEL == null)
		{
			FUEL_LEVEL = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 63) as IPIDFloatValue;
		}
		requiredPIDs.Add(FUEL_LEVEL as PID);
		AVG_CONSUMTPION_STATS = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_AvgFuelConsumptionStatistics_AllTime) as IPIDFloatValue;
		if (AVG_CONSUMTPION_STATS != null)
		{
			requiredPIDs.Add(AVG_CONSUMTPION_STATS as PID);
		}
		CURRENT_DISTANCE = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalDistance) as IPIDFloatValue;
		CURRENT_AVG_CONSUMPTION = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_AVGFuelConsumption) as IPIDFloatValue;
		TOTAL_DISTANCE_STATS = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalDistance_AllTime) as IPIDFloatValue;
		DependencyPID = AVG_CONSUMTPION_STATS;
		if (FUEL_LEVEL != null && AVG_CONSUMTPION_STATS != null && FUEL_LEVEL.IsAvailable && AVG_CONSUMTPION_STATS.IsAvailable)
		{
			IsAvailable = true;
		}
		else
		{
			IsAvailable = false;
		}
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (AVG_CONSUMTPION_STATS == null || FUEL_LEVEL == null)
		{
			result = 0.0;
			return false;
		}
		double num = ((TOTAL_DISTANCE_STATS != null) ? TOTAL_DISTANCE_STATS.Value : 0.0);
		if (!double.IsFinite(num) || num < 1.0)
		{
			result = double.NaN;
			return true;
		}
		double num2 = 0.0;
		if (CURRENT_DISTANCE != null && CURRENT_AVG_CONSUMPTION != null && CURRENT_DISTANCE.Value >= 20.0)
		{
			double value = CURRENT_AVG_CONSUMPTION.Value;
			num2 = 100.0 / value;
		}
		else
		{
			double value2 = AVG_CONSUMTPION_STATS.Value;
			num2 = 100.0 / value2;
		}
		double num3 = 0.0;
		if (FUEL_LEVEL.Role == Roles.FuelLevelInputLiters)
		{
			num3 = FUEL_LEVEL.Value;
		}
		else if (FUEL_LEVEL.Role == Roles.FuelLevelInputPercent)
		{
			double num4;
			if (SharedSettings.Current.UseLitersForVolume)
			{
				num4 = SharedSettings.Current.FuelTankCapacity;
			}
			else
			{
				num4 = ((!SharedSettings.Current.UseUSGallon) ? (SharedSettings.Current.FuelTankCapacity * 4.5461) : (SharedSettings.Current.FuelTankCapacity * 3.78541178));
			}
			num3 = num4 * FUEL_LEVEL.Value / 100.0;
		}
		result = num2 * num3;
		return true;
	}
}
