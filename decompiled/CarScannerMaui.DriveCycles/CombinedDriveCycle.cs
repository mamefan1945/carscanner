using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.DriveCycles;

public class CombinedDriveCycle
{
	private List<DriveCycle> _Cycles = new List<DriveCycle>();

	public IReadOnlyList<DriveCycle> Cycles => _Cycles;

	public double Distance { get; set; }

	public double FuelUsed { get; set; }

	public decimal FuelPricePerL { get; set; }

	public DateTime TimeStarted { get; set; }

	public DateTime TimeFinished { get; set; }

	public double AvgFuelConsumption
	{
		get
		{
			double result = FuelUsed * 100.0 / Distance;
			if (double.IsInfinity(result))
			{
				return 0.0;
			}
			return result;
		}
	}

	public double AvgSpeed
	{
		get
		{
			double result = Distance / Duration.TotalHours;
			if (double.IsInfinity(result))
			{
				return 0.0;
			}
			return result;
		}
	}

	public double AvgSpeedUserUnits => UnitsHelper.GetValue(AvgSpeed, UnitsHelper.Units.kmh);

	public double AvgFuelConsumptionUserUnits => UnitsHelper.GetValue(AvgFuelConsumption, UnitsHelper.Units.liters100km);

	public double FuelUsedUserUnits => UnitsHelper.GetValue(FuelUsed, UnitsHelper.Units.liters);

	public double DistanceUserUnits => UnitsHelper.GetValue(Distance, UnitsHelper.Units.km);

	public decimal TotalFuelPrice => (decimal)FuelUsed * FuelPricePerL;

	public virtual TimeSpan Duration => new TimeSpan(TimeFinished.Ticks - TimeStarted.Ticks);

	public string DistanceUnits => UnitsHelper.GetCaption(UnitsHelper.Units.km);

	public string FuelUsedUnits => UnitsHelper.GetCaption(UnitsHelper.Units.liters);

	public string FuelConsumptionsUnits => UnitsHelper.GetCaption(UnitsHelper.Units.liters100km);

	public string SpeedUnits => UnitsHelper.GetCaption(UnitsHelper.Units.kmh);

	public string FuelPriceUnits => SharedSettings.Current.Currency;

	public CombinedDriveCycle(DriveCycle dc)
	{
		FuelPricePerL = dc.FuelPricePerL;
		AddCycle(dc);
	}

	public void AddCycle(DriveCycle dc)
	{
		_Cycles.Add(dc);
		Recalculate();
	}

	public void AddCycles(IEnumerable<DriveCycle> dcs)
	{
		foreach (DriveCycle dc in dcs)
		{
			_Cycles.Add(dc);
		}
		Recalculate();
	}

	private void Recalculate()
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (DriveCycle cycle in _Cycles)
		{
			num += cycle.Distance;
			num2 += cycle.FuelUsed;
		}
		TimeStarted = _Cycles.Min((DriveCycle driveCycle) => driveCycle.TimeStarted);
		TimeFinished = _Cycles.Max((DriveCycle driveCycle) => driveCycle.TimeFinished);
		Distance = num;
		FuelUsed = num2;
	}
}
