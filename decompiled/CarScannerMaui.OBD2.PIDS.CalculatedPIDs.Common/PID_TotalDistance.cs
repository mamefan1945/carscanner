using System;
using System.Diagnostics;
using System.Linq;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Common;

internal class PID_TotalDistance : CalculatedPIDV2
{
	private Stopwatch sw;

	private double S;

	public long timeElapsedTicks;

	private IPIDFloatValue RPM;

	public PID_TotalDistance()
		: base(PID.GetResourceString("PID_TotalDistance"), "TOTAL_DISTANCE", UnitsHelper.Units.km, 0.0, 150.0, Roles.CALC_Distance)
	{
		sw = new Stopwatch();
		Id = 235;
	}

	public override void ResetValues()
	{
		S = 0.0;
		timeElapsedTicks = 0L;
		sw.Restart();
		base.ResetValues();
	}

	protected override bool Calculate(IPIDFloatValue speedPid, out double result)
	{
		if (!sw.IsRunning)
		{
			sw.Start();
			result = 0.0;
			return false;
		}
		if (SharedSettings.Current.FilterRPM300 && RPM != null && !SharedSettings.Current.FuelHybridCar && RPM.Value < 300.0)
		{
			result = Value;
			return false;
		}
		TimeSpan elapsed = sw.Elapsed;
		sw.Restart();
		if (elapsed.TotalSeconds > 15.0)
		{
			result = Value;
			return false;
		}
		timeElapsedTicks += elapsed.Ticks;
		double num = speedPid.Value * elapsed.TotalHours;
		if (double.IsFinite(num))
		{
			S += num;
		}
		result = S;
		DriveCycleRecorderV2.Instance.RecordDistanceStep(num, speedPid.TimeStamp);
		return true;
	}

	public override void Initialize()
	{
		S = 0.0;
		timeElapsedTicks = 0L;
		sw.Reset();
		IPIDFloatValue iPIDFloatValue = null;
		if (SharedSettings.Current.UseGPSForFuelConsumption)
		{
			iPIDFloatValue = (IPIDFloatValue)App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID is PID_GPSSpeed);
		}
		else
		{
			iPIDFloatValue = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
			if (iPIDFloatValue == null)
			{
				iPIDFloatValue = ((!App.OBDReader.IsNissanConsult2Protocol) ? (App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 13) as PIDWithFloatValueFormula) : (App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Command == "2212A1") as PIDWithFloatValueFormula));
				if (iPIDFloatValue == null)
				{
					CustomPID customPID = CustomPIDViewModel.CurrentProfile.PidCollection.FirstOrDefault((CustomPID customPID2) => customPID2 != null && ((IPIDFloatValue)customPID2).Units == UnitsHelper.Units.kmh);
					if (customPID != null)
					{
						iPIDFloatValue = customPID;
					}
				}
			}
		}
		requiredPIDs.Clear();
		if (SharedSettings.Current.FilterRPM300)
		{
			RPM = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.RPM);
			if (RPM != null)
			{
				requiredPIDs.Add(RPM);
			}
		}
		if (iPIDFloatValue != null)
		{
			DependencyPID = iPIDFloatValue;
		}
		base.Initialize();
	}
}
