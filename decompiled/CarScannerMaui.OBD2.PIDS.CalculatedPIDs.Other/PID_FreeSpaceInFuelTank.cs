using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

internal class PID_FreeSpaceInFuelTank : CalculatedPIDV2
{
	private IPIDFloatValue pidFuelLevelLiters;

	public PID_FreeSpaceInFuelTank()
		: base(Translate.GetString("PID_FreeSpaceInFuelTank"), "", UnitsHelper.Units.liters, 0.0, 80.0, Roles.FreeSpaceInTankCalculated)
	{
		ShortName = Name;
		Id = 901;
	}

	public override void Initialize()
	{
		pidFuelLevelLiters = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.FuelLevelInputLiters);
		DependencyPID = pidFuelLevelLiters;
		requiredPIDs.Clear();
		requiredPIDs.Add(pidFuelLevelLiters);
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pidFuelLevelLiters != null && pid == pidFuelLevelLiters)
		{
			double num;
			if (SharedSettings.Current.UseLitersForVolume)
			{
				num = SharedSettings.Current.FuelTankCapacity;
			}
			else
			{
				num = ((!SharedSettings.Current.UseUSGallon) ? (SharedSettings.Current.FuelTankCapacity * 4.5461) : (SharedSettings.Current.FuelTankCapacity * 3.78541178));
			}
			result = num - pidFuelLevelLiters.Value;
			return true;
		}
		result = 0.0;
		return false;
	}
}
