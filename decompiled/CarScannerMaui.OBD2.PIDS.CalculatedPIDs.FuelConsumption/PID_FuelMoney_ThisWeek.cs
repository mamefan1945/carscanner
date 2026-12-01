using System.Linq;
using CarScannerMaui.DriveCyclesV2;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_FuelMoney_ThisWeek : CalculatedPIDV2
{
	private IPIDFloatValue FuelMoneyPID;

	public PID_FuelMoney_ThisWeek(PID_FuelMoney FuelMoneyPID)
		: base(PID.GetResourceString("PID_FuelMoney") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")", "FUEL_MONEY_STATISTICS", UnitsHelper.Units.money)
	{
		Minimum = 0.0;
		Maximum = 100000.0;
		Command = "FUEL_MONEY_STATISTICS";
		ShortName = PID.GetResourceString("PID_FuelMoney") + " (" + Translate.GetString("TripsPage_ThisWeek") + ")";
		this.FuelMoneyPID = FuelMoneyPID;
		Id = 919;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = DriveStats.ThisWeekExceptCurrent.FuelCosts + DriveCycleRecorderV2.Instance.CurrentDriveCycle.CostsFuel;
		return true;
	}

	public override void Initialize()
	{
		ResetValues();
		FuelMoneyPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_FuelMoney) as IPIDFloatValue;
		requiredPIDs.Clear();
		if (FuelMoneyPID != null)
		{
			requiredPIDs.Add(FuelMoneyPID);
			DependencyPID = FuelMoneyPID;
		}
		base.Initialize();
	}

	public override void ResetValues()
	{
		SetValue(DriveStats.ThisWeekExceptCurrent.FuelCosts + DriveCycleRecorderV2.Instance.CurrentDriveCycle.CostsFuel);
	}
}
