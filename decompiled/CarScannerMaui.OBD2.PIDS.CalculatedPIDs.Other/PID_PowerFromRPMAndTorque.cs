namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

internal class PID_PowerFromRPMAndTorque : CalculatedPIDV2
{
	private IPIDFloatValue TORQUE;

	private IPIDFloatValue RPM;

	public PID_PowerFromRPMAndTorque()
		: base("Power (from Torque and RPM)", "POWER_FROM_TORQUE", UnitsHelper.Units.hp, 0.0, 300.0, Roles.CALC_PowerFromRPMAndTorque)
	{
		Id = 902;
		ShortName = "Power from Torque";
	}

	public override void Initialize()
	{
		TORQUE = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EngineTorque);
		RPM = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM);
		requiredPIDs.Clear();
		requiredPIDs.Add(TORQUE);
		requiredPIDs.Add(RPM);
		DependencyPID = TORQUE;
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (TORQUE == null || RPM == null)
		{
			result = double.NaN;
			return false;
		}
		double num = TORQUE.Value;
		if (TORQUE.Units != UnitsHelper.Units.lbf_ft)
		{
			num *= 1.355818;
		}
		double value = RPM.Value;
		if (value == 0.0)
		{
			result = 0.0;
			return true;
		}
		double num2 = value * num / 9549.0 * 1.36;
		result = num2;
		return true;
	}
}
