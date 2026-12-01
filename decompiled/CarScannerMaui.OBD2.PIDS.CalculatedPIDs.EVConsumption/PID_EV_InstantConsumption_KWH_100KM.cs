using System;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.EVConsumption;

internal class PID_EV_InstantConsumption_KWH_100KM : CalculatedPIDV2
{
	private IPIDFloatValue EV_INSTANT_CONSUMPTION_KWH;

	private IPIDFloatValue SPEED;

	private TimeSpan lastReadTimeStamp = TimeSpan.Zero;

	public PID_EV_InstantConsumption_KWH_100KM()
		: base(Translate.GetString("PID_EV_PID_EV_InstantConsumptioKMKWH"), "EV_INST_CONSUMPTION_KWH_100KM", UnitsHelper.Units.kWh_100km, -20.0, 20.0, Roles.EV_INSTANT_CONSUMPTION_KWH_100KM)
	{
		Id = 815;
		ShortName = Translate.GetString("PID_EV_PID_EV_InstantConsumptioKMKWH_Short");
	}

	public override void Initialize()
	{
		EV_INSTANT_CONSUMPTION_KWH = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.EV_INSTANT_CONSUMPTION_KWH);
		SPEED = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
		requiredPIDs.Clear();
		if (EV_INSTANT_CONSUMPTION_KWH != null && SPEED != null)
		{
			requiredPIDs.Add(EV_INSTANT_CONSUMPTION_KWH);
			requiredPIDs.Add(SPEED);
			DependencyPID = EV_INSTANT_CONSUMPTION_KWH;
		}
		else
		{
			DependencyPID = null;
		}
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		if (pid != DependencyPID)
		{
			result = double.NaN;
			return false;
		}
		if (lastReadTimeStamp == TimeSpan.Zero)
		{
			lastReadTimeStamp = pid.TimeStamp;
			result = 0.0;
			return false;
		}
		double totalSeconds = (pid.TimeStamp - lastReadTimeStamp).TotalSeconds;
		lastReadTimeStamp = pid.TimeStamp;
		double value = SPEED.Value;
		if (SPEED.Units != UnitsHelper.Units.kmh)
		{
			value = UnitsHelper.Convert(value, SPEED.Units, UnitsHelper.Units.kmh);
		}
		if (SPEED.Value <= 0.0)
		{
			result = double.PositiveInfinity;
			return true;
		}
		double num = SPEED.Value * totalSeconds / 3600.0;
		if (num <= 0.0)
		{
			result = double.PositiveInfinity;
			return true;
		}
		result = EV_INSTANT_CONSUMPTION_KWH.Value / num * 100.0;
		return true;
	}

	public override void ResetValues()
	{
		lastReadTimeStamp = TimeSpan.Zero;
		base.ResetValues();
	}

	public static double KWhPerMile(double kWhPer100Km)
	{
		return kWhPer100Km / 62.13711922373339;
	}
}
