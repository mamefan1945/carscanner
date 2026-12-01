using System.Linq;
using CarScannerMaui.DriveCyclesV2;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_TotalDistance_ThisWeek : CalculatedPIDV2
{
	private IPIDFloatValue DistancePID;

	public PID_TotalDistance_ThisWeek()
		: base(PID.GetResourceString("PID_TotalDistance") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")", "TOTAL_DISTANCE_STATS", UnitsHelper.Units.km, 0.0, 10000.0, Roles.CALC_DistanceStatistics)
	{
		ShortName = PID.GetResourceString("PID_TotalDistance_Short") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")";
		Id = 917;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = DriveStats.ThisWeekExceptCurrent.DistanceKm + DriveCycleRecorderV2.Instance.CurrentDriveCycle.DistanceTotal_km;
		return true;
	}

	public override void Initialize()
	{
		ResetValues();
		DistancePID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalDistance) as IPIDFloatValue;
		if (DistancePID != null)
		{
			requiredPIDs.Clear();
			DependencyPID = DistancePID;
		}
		base.Initialize();
	}

	public override void ResetValues()
	{
		SetValue(DriveStats.ThisWeekExceptCurrent.DistanceKm + DriveCycleRecorderV2.Instance.CurrentDriveCycle.DistanceTotal_km);
	}
}
