using System;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ViewModels;

public class DayDriveCycle
{
	private TimeSpan _Duration;

	public int counter;

	public virtual TimeSpan Duration
	{
		get
		{
			return _Duration;
		}
		set
		{
			_Duration = value;
		}
	}

	public decimal TotalFuelPrice { get; set; }

	public virtual double MotorHours => Distance / AvgSpeed;

	public virtual double AvgSpeed
	{
		get
		{
			double num = Distance / Duration.TotalHours;
			if (double.IsInfinity(num))
			{
				return 0.0;
			}
			return num;
		}
	}

	public virtual double AvgFuelConsumption
	{
		get
		{
			double fuelUsed = FuelUsed;
			double num = Distance;
			if (!SharedSettings.Current.Use_km)
			{
				num = UnitsHelper.Convert(num, UnitsHelper.Units.miles, UnitsHelper.Units.km);
			}
			double value = UnitsHelper.GetValue(fuelUsed * 100.0 / num, UnitsHelper.Units.liters100km);
			if (!double.IsFinite(value))
			{
				return double.NaN;
			}
			return value;
		}
	}

	public virtual double AvgFuelConsumptionCurrentUnits => SharedSettings.Current.FuelConsumptionUnit switch
	{
		FuelConsumptionUnits.MilesPerGallon => UnitsHelper.Convert(AvgFuelConsumption, UnitsHelper.Units.liters100km, UnitsHelper.Units.MPG), 
		FuelConsumptionUnits.KmPerLiter => UnitsHelper.Convert(AvgFuelConsumption, UnitsHelper.Units.liters100km, UnitsHelper.Units.km_liter), 
		_ => AvgFuelConsumption, 
	};

	public double Distance { get; set; }

	public double FuelUsed { get; set; }

	public double FuelUsedCurrentUnits
	{
		get
		{
			if (!double.IsFinite(FuelUsed))
			{
				return 0.0;
			}
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return FuelUsed;
			}
			return UnitsHelper.Convert(FuelUsed, UnitsHelper.Units.liters, UnitsHelper.Units.gallons);
		}
	}

	public decimal FuelPricePerL { get; set; }

	public DateTime TimeStarted { get; set; }

	public DateTime TimeFinished { get; set; }
}
