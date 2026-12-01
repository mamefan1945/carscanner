using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_AVGFuelConsumption : CalculatedPIDV2
{
	private PID_TotalDistance distancePID;

	private PID_TotalFuelUsed fuelUsedPID;

	public PID_AVGFuelConsumption(PID_TotalDistance distancePID, PID_TotalFuelUsed fuelUsedPID)
		: base(PID.GetResourceString("PID_AvgFuelConsumption"), "AVG_FUEL_CONSUMPTION", UnitsHelper.Units.liters100km)
	{
		this.distancePID = distancePID;
		this.fuelUsedPID = fuelUsedPID;
		Maximum = 50.0;
		Minimum = 0.0;
		Command = "AVG_FUEL_CONSUMPTION";
		ShortName = Translate.GetString("PID_AvgFuelConsumption_Short");
		Id = 234;
	}

	public override void Initialize()
	{
		ResetValues();
		requiredPIDs.Add(distancePID);
		requiredPIDs.Add(fuelUsedPID);
		DependencyPID = fuelUsedPID;
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		result = fuelUsedPID.Value / distancePID.Value * 100.0;
		return true;
	}
}
