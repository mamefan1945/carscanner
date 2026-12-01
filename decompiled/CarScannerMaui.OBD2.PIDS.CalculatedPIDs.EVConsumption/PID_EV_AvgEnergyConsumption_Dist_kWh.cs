namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_AvgEnergyConsumption_Dist_kWh : CalculatedPIDV2
{
	private IPIDFloatValue DISTANCE;

	private IPIDFloatValue ENERGY_USED;

	public PID_EV_AvgEnergyConsumption_Dist_kWh()
		: base(Translate.GetString("PID_EV_AvgEnergyConsumption_DIST_KWH"), "PID_EV_AvgEnergyConsumption_DIST_KWH", UnitsHelper.Units.km_kwh, 0.0, 100.0)
	{
		ShortName = Name;
		Id = 913;
	}

	public override void Initialize()
	{
		DISTANCE = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.CALC_Distance);
		ENERGY_USED = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_CALC_EnergyUsed);
		requiredPIDs.Clear();
		if (DISTANCE != null && ENERGY_USED != null)
		{
			requiredPIDs.Add(ENERGY_USED);
			requiredPIDs.Add(DISTANCE);
			DependencyPID = ENERGY_USED;
		}
		else
		{
			DependencyPID = null;
		}
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (!double.IsFinite(DISTANCE.Value) || !double.IsFinite(ENERGY_USED.Value))
		{
			result = 0.0;
			return false;
		}
		result = DISTANCE.Value / ENERGY_USED.Value;
		return true;
	}
}
