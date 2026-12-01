using System.Linq;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_EnergyMoney : CalculatedPIDV2
{
	private IPIDFloatValue PID_ENERGY_USED;

	private double total;

	public PID_EV_EnergyMoney()
		: base(Translate.GetString("PID_EV_EnergyMoney"), "PID_EV_EnergyMoney", UnitsHelper.Units.money, 0.0, 10000.0)
	{
		Id = 912;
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
		PID_ENERGY_USED = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_EV_EnergyUsed) as IPIDFloatValue;
		if (PID_ENERGY_USED != null)
		{
			DependencyPID = PID_ENERGY_USED;
		}
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid == null || pid != PID_ENERGY_USED)
		{
			result = total;
			return false;
		}
		total = pid.Value * (double)SharedSettings.Current.EnergyPricePerkWh;
		result = total;
		return true;
	}
}
