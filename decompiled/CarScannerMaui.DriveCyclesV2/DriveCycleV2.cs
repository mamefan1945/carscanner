using System;
using System.Diagnostics;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DriveCyclesV2;

[DebuggerDisplay("Id = {Id}, Started = {StartedLocalDebug}, Finished = {FinishedLocalDebug}")]
public class DriveCycleV2
{
	public long Id { get; internal set; }

	private string StartedLocalDebug => StartedLocal.ToString();

	private string FinishedLocalDebug => FinishedLocal.ToString();

	public long DistanceTotal_mm { get; set; }

	public long DistanceICE_mm { get; set; }

	public long DistanceEV_mm { get; set; }

	public long DistanceCombined_mm { get; set; }

	public long DistanceUnknown_mm { get; set; }

	public long EnergyRecuperated_mWh { get; set; }

	public long EnergyUsed_mWh { get; set; }

	public long FuelUsed_ul { get; set; }

	public decimal FuelPricePerL { get; set; }

	public decimal EnergyPricePerKWh { get; set; }

	public long DrivingTimeTicks { get; set; }

	public long TimeStandingTicks { get; set; }

	public long TotalTimeTicks { get; set; }

	public long DateTimeStartedUtc { get; set; }

	public long DateTimeFinishedUtc { get; set; }

	public long CarId { get; set; }

	public double DistanceTotal_km => MmToKm(DistanceTotal_mm);

	public double DistanceTotal
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return DistanceTotal_mi;
			}
			return DistanceTotal_km;
		}
	}

	public double DistanceICE_km => MmToKm(DistanceICE_mm);

	public double DistanceICE
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return DistanceICE_mi;
			}
			return DistanceICE_km;
		}
	}

	public double DistanceEV_km => MmToKm(DistanceEV_mm);

	public double DistanceEV
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return DistanceEV_mi;
			}
			return DistanceEV_km;
		}
	}

	public double DistanceCombined_km => MmToKm(DistanceCombined_mm);

	public double DistanceCombined
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return DistanceCombined_mi;
			}
			return DistanceCombined_km;
		}
	}

	public double DistanceUnknown_km => MmToKm(DistanceUnknown_mm);

	public double DistanceUnknown
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return DistanceUnknown_mi;
			}
			return DistanceUnknown_km;
		}
	}

	public double DistanceTotal_mi => MmToMi(DistanceTotal_mm);

	public double DistanceICE_mi => MmToMi(DistanceICE_mm);

	public double DistanceEV_mi => MmToMi(DistanceEV_mm);

	public double DistanceCombined_mi => MmToMi(DistanceCombined_mm);

	public double DistanceUnknown_mi => MmToMi(DistanceUnknown_mm);

	public double EnergyRecuperated_kWh => MWhToKWh(EnergyRecuperated_mWh);

	public double EnergyUsed_kWh => MWhToKWh(EnergyUsed_mWh);

	public double EnergyResult_kWh => EnergyUsed_kWh - EnergyRecuperated_kWh;

	public double FuelUsed_L => UlToL(FuelUsed_ul);

	public double FuelUsed_galUS => FuelUsed_L / 3.785411784;

	public double FuelUsed_galUK => FuelUsed_L / 4.54609;

	public TimeSpan DrivingTime => TimeSpan.FromTicks(DrivingTimeTicks);

	public TimeSpan StandingTime => TimeSpan.FromTicks(TimeStandingTicks);

	public TimeSpan TotalTime => TimeSpan.FromTicks(TotalTimeTicks);

	public DateTime StartedLocal => UnixMsToLocal(DateTimeStartedUtc);

	public DateTime FinishedLocal => UnixMsToLocal(DateTimeFinishedUtc);

	public DateTime StartedUtcDateTime => UnixMsToUtc(DateTimeStartedUtc);

	public DateTime FinishedUtcDateTime => UnixMsToUtc(DateTimeFinishedUtc);

	public string Currency => SharedSettings.Current.Currency;

	public double AvgDrivingSpeed
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return AvgDrivingSpeed_mph;
			}
			return AvgDrivingSpeed_kmh;
		}
	}

	public double AvgDrivingSpeed_kmh
	{
		get
		{
			if (!(DrivingTime.TotalHours > 0.0))
			{
				return 0.0;
			}
			return DistanceTotal_km / DrivingTime.TotalHours;
		}
	}

	public double AvgDrivingSpeed_mph
	{
		get
		{
			if (!(DrivingTime.TotalHours > 0.0))
			{
				return 0.0;
			}
			return DistanceTotal_mi / DrivingTime.TotalHours;
		}
	}

	public double AvgFuelConsumption
	{
		get
		{
			switch (SharedSettings.Current.FuelConsumptionUnit)
			{
			case FuelConsumptionUnits.MilesPerGallon:
				if (SharedSettings.Current.UseUSGallon)
				{
					return Fuel_mpgUS;
				}
				return Fuel_mpgUK;
			case FuelConsumptionUnits.KmPerLiter:
				return Fuel_kmPerL;
			default:
				return Fuel_Lper100km;
			}
		}
	}

	public double FuelUsed
	{
		get
		{
			if (SharedSettings.Current.UseLitersForVolume)
			{
				return FuelUsed_L;
			}
			if (!SharedSettings.Current.UseUSGallon)
			{
				return FuelUsed_galUK;
			}
			return FuelUsed_galUS;
		}
	}

	public double Fuel_Lper100km
	{
		get
		{
			if (!(DistanceTotal_km > 0.0))
			{
				return 0.0;
			}
			return FuelUsed_L / DistanceTotal_km * 100.0;
		}
	}

	public double Fuel_kmPerL
	{
		get
		{
			if (!(FuelUsed_L > 0.0))
			{
				return 0.0;
			}
			return DistanceTotal_km / FuelUsed_L;
		}
	}

	public double Fuel_mpgUS
	{
		get
		{
			if (!(FuelUsed_galUS > 0.0))
			{
				return 0.0;
			}
			return DistanceTotal_mi / FuelUsed_galUS;
		}
	}

	public double Fuel_mpgUK
	{
		get
		{
			if (!(FuelUsed_galUK > 0.0))
			{
				return 0.0;
			}
			return DistanceTotal_mi / FuelUsed_galUK;
		}
	}

	public double AvgEnergyConsumption
	{
		get
		{
			if (SharedSettings.Current.Use_km)
			{
				return Energy_kWhPer100km;
			}
			return Energy_kWhPer100mi;
		}
	}

	public double Energy_kWhPer100km
	{
		get
		{
			if (!(DistanceTotal_km > 0.0))
			{
				return 0.0;
			}
			return EnergyResult_kWh / DistanceTotal_km * 100.0;
		}
	}

	public double Energy_kWhPer100mi
	{
		get
		{
			if (!(DistanceTotal_mi > 0.0))
			{
				return 0.0;
			}
			return EnergyResult_kWh / DistanceTotal_mi * 100.0;
		}
	}

	public double CostsFuel => (double)FuelPricePerL * FuelUsed_L;

	public double CostsEnergy => (double)EnergyPricePerKWh * EnergyResult_kWh;

	public double CostsTotal => CostsFuel + CostsEnergy;

	public decimal DayTotalCosts => DayFuelCosts + DayEnergyCosts;

	public decimal DayFuelCosts { get; set; }

	public decimal DayEnergyCosts { get; set; }

	public string DistanceUnit
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return "mi";
			}
			return "km";
		}
	}

	public string AvgSpeedUnit
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return "mph";
			}
			return "km/h";
		}
	}

	public string FuelUsedUnit
	{
		get
		{
			FuelConsumptionUnits fuelConsumptionUnit = SharedSettings.Current.FuelConsumptionUnit;
			if ((uint)fuelConsumptionUnit > 1u && fuelConsumptionUnit == FuelConsumptionUnits.MilesPerGallon)
			{
				if (!SharedSettings.Current.UseUSGallon)
				{
					return "Imp gal";
				}
				return "US gal";
			}
			return "L";
		}
	}

	public string AvgFuelConsumptionUnit
	{
		get
		{
			switch (SharedSettings.Current.FuelConsumptionUnit)
			{
			case FuelConsumptionUnits.MilesPerGallon:
				if (!SharedSettings.Current.UseUSGallon)
				{
					return "mpg (UK)";
				}
				return "mpg (US)";
			case FuelConsumptionUnits.KmPerLiter:
				return "km/L";
			default:
				return "L/100 km";
			}
		}
	}

	public string EnergyUsedUnit => "kWh";

	public string AvgEnergyConsumptionUnit
	{
		get
		{
			if (!SharedSettings.Current.Use_km)
			{
				return "kWh/100 mi";
			}
			return "kWh/100 km";
		}
	}

	public string DrivingTimeUnit => "h";

	public string StandingTimeUnit => "h";

	public string TotalTimeUnit => "h";

	public bool HasValues
	{
		get
		{
			if (DistanceTotal_mm > 0 || FuelUsed_ul > 0 || EnergyUsed_mWh != 0L)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasFuelUsed => FuelUsed > 0.0;

	public bool HasEnergyUsed => EnergyUsed_kWh > 0.0;

	public DriveCycleV2 Clone()
	{
		return (DriveCycleV2)MemberwiseClone();
	}

	public void UpdateFinishTimeFromDuration()
	{
		DateTime utcDateTime = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeStartedUtc).UtcDateTime;
		TimeSpan timeSpan = new TimeSpan(TotalTimeTicks);
		DateTime dateTime = utcDateTime + timeSpan;
		DateTimeFinishedUtc = new DateTimeOffset(dateTime).ToUnixTimeMilliseconds();
	}

	public bool EqualsTo(DriveCycleV2 other)
	{
		if (other == null)
		{
			return false;
		}
		if (Id == other.Id && DistanceTotal_mm == other.DistanceTotal_mm && DistanceICE_mm == other.DistanceICE_mm && DistanceEV_mm == other.DistanceEV_mm && DistanceCombined_mm == other.DistanceCombined_mm && DistanceUnknown_mm == other.DistanceUnknown_mm && EnergyRecuperated_mWh == other.EnergyRecuperated_mWh && EnergyUsed_mWh == other.EnergyUsed_mWh && FuelUsed_ul == other.FuelUsed_ul && FuelPricePerL == other.FuelPricePerL && EnergyPricePerKWh == other.EnergyPricePerKWh && DrivingTimeTicks == other.DrivingTimeTicks && TimeStandingTicks == other.TimeStandingTicks && TotalTimeTicks == other.TotalTimeTicks && DateTimeStartedUtc == other.DateTimeStartedUtc && DateTimeFinishedUtc == other.DateTimeFinishedUtc)
		{
			return CarId == other.CarId;
		}
		return false;
	}

	public override int GetHashCode()
	{
		HashCode hashCode = default;
		hashCode.Add(Id);
		hashCode.Add(DistanceTotal_mm);
		hashCode.Add(DistanceICE_mm);
		hashCode.Add(DistanceEV_mm);
		hashCode.Add(DistanceCombined_mm);
		hashCode.Add(DistanceUnknown_mm);
		hashCode.Add(EnergyRecuperated_mWh);
		hashCode.Add(EnergyUsed_mWh);
		hashCode.Add(FuelUsed_ul);
		hashCode.Add(FuelPricePerL);
		hashCode.Add(EnergyPricePerKWh);
		hashCode.Add(DrivingTimeTicks);
		hashCode.Add(TimeStandingTicks);
		hashCode.Add(TotalTimeTicks);
		hashCode.Add(DateTimeStartedUtc);
		hashCode.Add(DateTimeFinishedUtc);
		hashCode.Add(CarId);
		return hashCode.ToHashCode();
	}

	public override bool Equals(object obj)
	{
		if (obj is DriveCycleV2 other)
		{
			return EqualsTo(other);
		}
		return false;
	}

	public string ToStringDebug()
	{
		string value = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeStartedUtc).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
		string value2 = DateTimeOffset.FromUnixTimeMilliseconds(DateTimeFinishedUtc).ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
		return $"DriveCycleV2(Id={Id}, Start={value}, Finish={value2}, Dist={(double)DistanceTotal_mm / 1000.0:F1} km, Fuel={(double)FuelUsed_ul / 1000000.0:F2} L, Used={(double)EnergyUsed_mWh / 1000000.0:F2} kWh, Recup={(double)EnergyRecuperated_mWh / 1000000.0:F2} kWh)";
	}

	public override string ToString()
	{
		return $"DriveCycleV2 #{Id}";
	}

	public static double MmToKm(long mm)
	{
		return (double)mm / 1000000.0;
	}

	public static double MWhToKWh(long mwh)
	{
		return (double)mwh / 1000.0;
	}

	public static double UlToL(long ul)
	{
		return (double)ul / 1000000.0;
	}

	public static double MmToMi(long mm)
	{
		return (double)mm / 1609344.0;
	}

	public static DateTime UnixMsToLocal(long ms)
	{
		if (ms <= 0)
		{
			return DateTime.MinValue;
		}
		return DateTimeOffset.FromUnixTimeMilliseconds(ms).ToLocalTime().DateTime;
	}

	public static DateTime UnixMsToUtc(long ms)
	{
		if (ms <= 0)
		{
			return DateTime.MinValue;
		}
		return DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime;
	}
}
