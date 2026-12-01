using System.Linq;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_AvgFuelConsumptionStatistics_AllTime : CalculatedPIDV2
{
	private IPIDFloatValue FuelUsedPID;

	private IPIDFloatValue DistanceTravelledPID;

	public PID_AvgFuelConsumptionStatistics_AllTime(PID_TotalFuelUsed_AllTime fuelUsed, PID_TotalDistance_AllTime distance)
		: base(PID.GetResourceString("PID_AvgFuelConsumption") + PID.GetResourceString("PID_Total"), "TOTAL_FUEL_USED_STATS", UnitsHelper.Units.liters100km, 0.0, 30.0)
	{
		FuelUsedPID = fuelUsed;
		DistanceTravelledPID = distance;
		ShortName = PID.GetResourceString("PID_AvgFuelConsumption_Short") + PID.GetResourceString("PID_Total_Short");
		Id = 632;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = FuelUsedPID.Value * 100.0 / DistanceTravelledPID.Value;
		return true;
	}

	public override void Initialize()
	{
		SetValue(DriveStats.AllTime.FuelUsedL * 100.0 / DriveStats.AllTime.DistanceKm);
		FuelUsedPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalFuelUsed_AllTime) as IPIDFloatValue;
		requiredPIDs.Clear();
		if (FuelUsedPID != null)
		{
			requiredPIDs.Add(FuelUsedPID);
		}
		DistanceTravelledPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalDistance_AllTime) as IPIDFloatValue;
		if (DistanceTravelledPID != null)
		{
			requiredPIDs.Add(DistanceTravelledPID);
		}
		DependencyPID = FuelUsedPID;
		base.Initialize();
	}
}
