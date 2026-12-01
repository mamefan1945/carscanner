using System.Linq;
using CarScannerMaui.DriveCyclesV2;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_TotalFuelUsed_AllTime : CalculatedPIDV2
{
	private IPIDFloatValue FuelUsedPID;

	public PID_TotalFuelUsed_AllTime(PID_TotalFuelUsed FuelUsedPID)
		: base(PID.GetResourceString("PID_TotalFuelUsed") + PID.GetResourceString("PID_Total"), "TOTAL_FUEL_USED_STATS", UnitsHelper.Units.liters)
	{
		Minimum = 0.0;
		Maximum = 100000.0;
		Command = "TOTAL_FUEL_USED_STATS";
		ShortName = PID.GetResourceString("PID_TotalFuelUsed") + PID.GetResourceString("PID_Total_Short");
		this.FuelUsedPID = FuelUsedPID;
		Id = 631;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = DriveStats.AllTimeExceptCurrent.FuelUsedL + DriveCycleRecorderV2.Instance.CurrentDriveCycle.FuelUsed_L;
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
		SetValue(DriveStats.AllTimeExceptCurrent.FuelUsedL + DriveCycleRecorderV2.Instance.CurrentDriveCycle.FuelUsed_L);
	}
}
