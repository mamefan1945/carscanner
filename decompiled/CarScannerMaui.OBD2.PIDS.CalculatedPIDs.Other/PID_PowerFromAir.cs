namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

internal class PID_PowerFromAir : CalculatedPIDV2
{
	private IPIDFloatValue maf;

	public PID_PowerFromAir()
		: base("Power from MAF", "POWER_FROM_AIR", UnitsHelper.Units.hp, 0.0, 500.0)
	{
		Id = 807;
	}

	public override void Initialize()
	{
		maf = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.MAF);
		DependencyPID = maf;
		requiredPIDs.Clear();
		requiredPIDs.Add(maf);
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (maf != null)
		{
			double num = UnitsHelper.Convert(maf.Value, pid.Units, UnitsHelper.Units.grams_sec);
			result = num * 1.2;
			return true;
		}
		result = 0.0;
		return false;
	}
}
