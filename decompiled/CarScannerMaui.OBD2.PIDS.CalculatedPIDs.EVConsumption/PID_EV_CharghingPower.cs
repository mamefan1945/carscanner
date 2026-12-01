namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_CharghingPower : CalculatedPIDV2
{
	private IPIDFloatValue VOLTAGE;

	private IPIDFloatValue CURRENT;

	public PID_EV_CharghingPower()
		: base("Hybrid/EV Charger Power", "EV_CHARGER_POWER", UnitsHelper.Units.kW, -50.0, 50.0, Roles.EV_ChargerPower)
	{
		Id = 805;
		ShortName = "EV Charger Power";
	}

	public override void Initialize()
	{
		VOLTAGE = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_ChargerVoltage);
		CURRENT = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_ChargerCurrent);
		requiredPIDs.Clear();
		requiredPIDs.Add(VOLTAGE);
		requiredPIDs.Add(CURRENT);
		DependencyPID = VOLTAGE;
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		double num = VOLTAGE.Value;
		if (VOLTAGE.Units == UnitsHelper.Units.mV)
		{
			num /= 1000.0;
		}
		double num2 = CURRENT.Value;
		if (CURRENT.Units == UnitsHelper.Units.mA)
		{
			num2 /= 1000.0;
		}
		result = num2 * num / 1000.0;
		return true;
	}
}
