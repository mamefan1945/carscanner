namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_EnergyUsed : CalculatedPIDV2
{
	private IPIDFloatValue PID_EnergyConsumption;

	private double total;

	public PID_EV_EnergyUsed()
		: base(Translate.GetString("PID_EV_EnergyUsed"), "EV_ENERGY_USED", UnitsHelper.Units.kWh, 0.0, 100.0, Roles.EV_CALC_EnergyUsed)
	{
		Id = 911;
		ShortName = Name;
	}

	public override void ResetValues()
	{
		total = 0.0;
		base.ResetValues();
	}

	public override void Initialize()
	{
		requiredPIDs.Clear();
		PID_EnergyConsumption = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_INSTANT_CONSUMPTION_KWH);
		if (PID_EnergyConsumption != null)
		{
			DependencyPID = PID_EnergyConsumption;
		}
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid == null || pid != PID_EnergyConsumption || !double.IsFinite(pid.Value))
		{
			result = total;
			return false;
		}
		total += pid.Value;
		result = total;
		return true;
	}
}
