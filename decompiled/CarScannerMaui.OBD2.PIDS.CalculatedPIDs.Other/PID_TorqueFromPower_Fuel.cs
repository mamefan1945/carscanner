namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

public class PID_TorqueFromPower_Fuel : CalculatedPIDV2
{
	private IPIDFloatValue POWER;

	private IPIDFloatValue RPM;

	public PID_TorqueFromPower_Fuel(PID_PowerFromFuelConsumption power)
		: base(PID.GetResourceString("PID_TORQUE_FUEL"), "POWER_FROM_FUEL", UnitsHelper.Units.Nm, 0.0, 300.0)
	{
		ShortName = PID.GetResourceString("PID_TORQUE_FUEL_SHORT");
		Minimum = 0.0;
		Maximum = 300.0;
		Command = "POWER_FROM_FUEL";
		POWER = power;
	}

	public override void Initialize()
	{
		RPM = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM);
		requiredPIDs.Add(POWER);
		requiredPIDs.Add(RPM);
		DependencyPID = POWER;
		ResetValues();
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		double num = POWER.Value * 0.73549875 / 1.35962 / (6.28318 * RPM.Value / 60.0) * 1000.0;
		result = num;
		return true;
	}
}
