using System.Linq;
using CarScannerMaui.DriveCyclesV2;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_TotalDistance_AllTime : CalculatedPIDV2
{
	private IPIDFloatValue DistancePID;

	public PID_TotalDistance_AllTime()
		: base(PID.GetResourceString("PID_TotalDistance") + PID.GetResourceString("PID_Total"), "TOTAL_DISTANCE_STATS", UnitsHelper.Units.km, 0.0, 10000.0, Roles.CALC_DistanceStatistics)
	{
		ShortName = PID.GetResourceString("PID_TotalDistance_Short") + PID.GetResourceString("PID_Total_Short");
		Id = 630;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = DriveStats.AllTimeExceptCurrent.DistanceKm + DriveCycleRecorderV2.Instance.CurrentDriveCycle.DistanceTotal_km;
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
		SetValue(DriveStats.AllTimeExceptCurrent.DistanceKm + DriveCycleRecorderV2.Instance.CurrentDriveCycle.DistanceTotal_km);
	}
}
