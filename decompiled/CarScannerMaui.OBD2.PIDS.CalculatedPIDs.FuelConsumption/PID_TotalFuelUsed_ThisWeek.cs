using System.Linq;
using CarScannerMaui.DriveCyclesV2;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_TotalFuelUsed_ThisWeek : CalculatedPIDV2
{
	private IPIDFloatValue FuelUsedPID;

	public PID_TotalFuelUsed_ThisWeek(PID_TotalFuelUsed FuelUsedPID)
		: base(PID.GetResourceString("PID_TotalFuelUsed") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")", "TOTAL_FUEL_USED_STATS", UnitsHelper.Units.liters)
	{
		Minimum = 0.0;
		Maximum = 100000.0;
		Command = "TOTAL_FUEL_USED_WEEK";
		ShortName = PID.GetResourceString("PID_TotalFuelUsed") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")";
		this.FuelUsedPID = FuelUsedPID;
		Id = 918;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = DriveStats.ThisWeekExceptCurrent.FuelUsedL + DriveCycleRecorderV2.Instance.CurrentDriveCycle.FuelUsed_L;
		return true;
	}

	public override void Initialize()
	{
		SetValue(DriveStats.AllTime.FuelUsedL);
		FuelUsedPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalFuelUsed) as IPIDFloatValue;
		if (FuelUsedPID != null)
		{
			DependencyPID = FuelUsedPID;
		}
		base.Initialize();
	}

	public override void ResetValues()
	{
		SetValue(DriveStats.ThisWeekExceptCurrent.FuelUsedL + DriveCycleRecorderV2.Instance.CurrentDriveCycle.FuelUsed_L);
	}
}
