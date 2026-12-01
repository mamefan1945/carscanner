using System.Linq;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_AvgFuelConsumptionStatistics_ThisWeek : CalculatedPIDV2
{
	private IPIDFloatValue FuelUsedPID;

	private IPIDFloatValue DistanceTravelledPID;

	public PID_AvgFuelConsumptionStatistics_ThisWeek(PID_TotalFuelUsed_ThisWeek fuelUsed, PID_TotalDistance_ThisWeek distance)
		: base(PID.GetResourceString("PID_AvgFuelConsumption") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")", "TOTAL_FUEL_USED_STATS", UnitsHelper.Units.liters100km, 0.0, 30.0)
	{
		FuelUsedPID = fuelUsed;
		DistanceTravelledPID = distance;
		ShortName = PID.GetResourceString("PID_AvgFuelConsumption_Short") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")";
		Id = 920;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = FuelUsedPID.Value * 100.0 / DistanceTravelledPID.Value;
		return true;
	}

	public override void Initialize()
	{
		SetValue(DriveStats.AllTime.FuelUsedL * 100.0 / DriveStats.AllTime.DistanceKm);
		FuelUsedPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalFuelUsed_ThisWeek) as IPIDFloatValue;
		requiredPIDs.Clear();
		if (FuelUsedPID != null)
		{
			requiredPIDs.Add(FuelUsedPID);
		}
		DistanceTravelledPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalDistance_ThisWeek) as IPIDFloatValue;
		if (DistanceTravelledPID != null)
		{
			requiredPIDs.Add(DistanceTravelledPID);
		}
		DependencyPID = FuelUsedPID;
		base.Initialize();
	}
}
