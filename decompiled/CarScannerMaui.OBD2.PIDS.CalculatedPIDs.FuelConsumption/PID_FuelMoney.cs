using System.Linq;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_FuelMoney : CalculatedPIDV2
{
	private IPIDFloatValue FuelUsedPID;

	public PID_FuelMoney(PID_TotalFuelUsed FuelUsedPID)
		: base(PID.GetResourceString("PID_FuelMoney"), "FUEL_MONEY", UnitsHelper.Units.money)
	{
		Minimum = 0.0;
		Maximum = 100000.0;
		Command = "FUEL_MONEY";
		ShortName = PID.GetResourceString("PID_FuelMoney");
		this.FuelUsedPID = FuelUsedPID;
		Id = 633;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = FuelUsedPID.Value * (double)SharedSettings.Current.FuelPriceForLitre;
		return true;
	}

	public override void Initialize()
	{
		SetValue(0.0);
		FuelUsedPID = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_TotalFuelUsed) as IPIDFloatValue;
		requiredPIDs.Clear();
		if (FuelUsedPID != null)
		{
			requiredPIDs.Add(FuelUsedPID);
			DependencyPID = FuelUsedPID;
		}
		base.Initialize();
	}
}
