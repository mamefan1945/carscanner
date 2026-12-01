using System;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

internal class PID_RpmX1000 : CalculatedPIDV2
{
	public PID_RpmX1000()
		: base(Translate.GetString("PID_010C") + " x1000", "", UnitsHelper.Units.rpm, 0.0, 7.0)
	{
		Id = 900;
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid != null)
		{
			double num = Math.Round(pid.Value / 1000.0, 1);
			result = num;
			return true;
		}
		result = double.NaN;
		return false;
	}

	public override void Initialize()
	{
		requiredPIDs.Clear();
		IPIDFloatValue iPIDFloatValue = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM);
		requiredPIDs.Add(iPIDFloatValue);
		DependencyPID = iPIDFloatValue;
		base.Initialize();
	}
}
