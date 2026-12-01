using System.Linq;
using CarScannerMaui.ABRP;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_BatteryPower : CalculatedPIDV2
{
	private IPIDFloatValue VOLTAGE;

	private IPIDFloatValue CURRENT;

	public PID_EV_BatteryPower()
		: base(Translate.GetString("PID_EV_BatteryPower"), "EV_BATTERY_POWER", UnitsHelper.Units.kW, -50.0, 50.0, Roles.EV_BatteryPower)
	{
		Id = 801;
		ShortName = Name;
		ABRPRole = ABRPRoles.power;
	}

	public override void Initialize()
	{
		VOLTAGE = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID.Role == Roles.EV_BatteryVoltage);
		CURRENT = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID) => customPID.Role == Roles.EV_BatteryCurrent);
		if (VOLTAGE == null)
		{
			VOLTAGE = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_BatteryVoltage);
		}
		if (CURRENT == null)
		{
			CURRENT = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_BatteryCurrent);
		}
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
		if (SharedSettings.Current.EV_Power_InvertValue)
		{
			result = num2 * num / 1000.0 * -1.0;
		}
		else
		{
			result = num2 * num / 1000.0;
		}
		DriveCycleRecorderV2.Instance.RecordEnergyStep(result, pid.TimeStamp);
		if (ABRPRole != ABRPRoles.None && SharedSettings.Current.AbrpEnabled)
		{
			App.OBDReader?.CurrentCarData?.AbrpBuffer?.AddValueWithUnitsConversion(Value, Units, ABRPRole);
		}
		return true;
	}
}
