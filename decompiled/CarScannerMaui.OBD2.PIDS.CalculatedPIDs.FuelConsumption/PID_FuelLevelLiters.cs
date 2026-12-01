using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;

internal class PID_FuelLevelLiters : CalculatedPIDV2
{
	private IPIDFloatValue pidFuelPercent;

	public PID_FuelLevelLiters()
		: base(Translate.GetString("PID_012F") + " (V)", "", UnitsHelper.Units.liters, 0.0, 80.0, Roles.FuelLevelInputLiters)
	{
		ShortName = Name;
		Id = 63;
	}

	public override void Initialize()
	{
		pidFuelPercent = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.FuelLevelInputPercent);
		DependencyPID = pidFuelPercent;
		requiredPIDs.Clear();
		requiredPIDs.Add(pidFuelPercent);
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pidFuelPercent != null && pid == pidFuelPercent)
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
			result = num * pidFuelPercent.Value / 100.0;
			return true;
		}
		result = 0.0;
		return false;
	}
}
