using System;
using System.Threading;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DriveCyclesV2;

internal class DriveCycleRecorderV2
{
	private readonly object _sync = new object();

	private readonly SemaphoreSlim _gate = new SemaphoreSlim(1, 1);

	private TimeSpan? _lastDistanceTs;

	private TimeSpan? _lastFuelTs;

	private TimeSpan? _lastEnergyTs;

	private TimeSpan? _lastAnyTs;

	private long _lastDistanceStepMm;

	private bool _fuelSinceLastDistance;

	private bool _energySinceLastDistance;

	private DateTimeOffset? _lastAnyUtc;

	public static DriveCycleRecorderV2 Instance { get; private set; } = new DriveCycleRecorderV2();

	public DriveCycleV2 CurrentDriveCycle { get; private set; } = new DriveCycleV2
	{
		Id = -1L
	};

	public static TimeSpan InactivitySplitThreshold { get; set; } = TimeSpan.FromMinutes(5L);

	private void RecordPrice()
	{
		if (CurrentDriveCycle.FuelPricePerL == 0m)
		{
			CurrentDriveCycle.FuelPricePerL = SharedSettings.Current.FuelPriceForLitre;
		}
		if (CurrentDriveCycle.EnergyPricePerKWh == 0m)
		{
			CurrentDriveCycle.EnergyPricePerKWh = SharedSettings.Current.EnergyPricePerkWh;
		}
	}

	public void RecordDistanceStep(double distanceStep_km, TimeSpan timeStamp)
	{
		if (App.OBDSimulator.IsActive || !double.IsFinite(distanceStep_km) || distanceStep_km < 0.0)
		{
			return;
		}
		MaybeSplitBeforeWrite(timeStamp);
		lock (_sync)
		{
			if (_lastDistanceTs.HasValue && timeStamp == _lastDistanceTs.Value)
			{
				return;
			}
			AccumulateTimeByLastDistanceState(timeStamp);
			long num = KmToMm(distanceStep_km);
			if (num == 0L)
			{
				_lastDistanceStepMm = 0L;
				_lastDistanceTs = timeStamp;
				_lastAnyTs = timeStamp;
				return;
			}
			CurrentDriveCycle.DistanceTotal_mm += num;
			if (!_fuelSinceLastDistance && !_energySinceLastDistance)
			{
				if (SharedSettings.Current.FuelType == FuelTypes.EvNoFuel)
				{
					_energySinceLastDistance = true;
				}
				else
				{
					_fuelSinceLastDistance = true;
				}
			}
			if (_fuelSinceLastDistance && _energySinceLastDistance)
			{
				CurrentDriveCycle.DistanceCombined_mm += num;
			}
			else if (_fuelSinceLastDistance && !_energySinceLastDistance)
			{
				CurrentDriveCycle.DistanceICE_mm += num;
			}
			else if (!_fuelSinceLastDistance && _energySinceLastDistance)
			{
				CurrentDriveCycle.DistanceEV_mm += num;
			}
			else
			{
				CurrentDriveCycle.DistanceUnknown_mm += num;
			}
			RecordPrice();
			_fuelSinceLastDistance = false;
			_energySinceLastDistance = false;
			_lastDistanceStepMm = num;
			_lastDistanceTs = timeStamp;
			_lastAnyTs = timeStamp;
		}
	}

	public void RecordFuelStep(double fuelUsed_l, TimeSpan timeStamp)
	{
		if (App.OBDSimulator.IsActive || double.IsNaN(fuelUsed_l) || double.IsInfinity(fuelUsed_l) || fuelUsed_l < 0.0)
		{
			return;
		}
		MaybeSplitBeforeWrite(timeStamp);
		lock (_sync)
		{
			if (!_lastFuelTs.HasValue || !(timeStamp == _lastFuelTs.Value))
			{
				AccumulateTimeByLastDistanceState(timeStamp);
				long num = LitersToMicroliters(fuelUsed_l);
				if (num > 0)
				{
					CurrentDriveCycle.FuelUsed_ul += num;
					_fuelSinceLastDistance = true;
				}
				RecordPrice();
				_lastFuelTs = timeStamp;
				_lastAnyTs = timeStamp;
			}
		}
	}

	public void RecordEnergyStep(double energyStep_kW, TimeSpan timeStamp)
	{
		if (App.OBDSimulator.IsActive || double.IsNaN(energyStep_kW) || double.IsInfinity(energyStep_kW))
		{
			return;
		}
		MaybeSplitBeforeWrite(timeStamp);
		lock (_sync)
		{
			if (_lastEnergyTs.HasValue && timeStamp == _lastEnergyTs.Value)
			{
				return;
			}
			AccumulateTimeByLastDistanceState(timeStamp);
			if (_lastEnergyTs.HasValue)
			{
				long ticks = (timeStamp - _lastEnergyTs.Value).Ticks;
				if (ticks > 0)
				{
					double num = (double)ticks / 36000000000.0;
					double num2 = energyStep_kW * num * 1000.0;
					if (num2 > 0.0)
					{
						long num3 = SafeRoundToLong(num2);
						if (num3 > 0)
						{
							CurrentDriveCycle.EnergyUsed_mWh += num3;
						}
					}
					else if (num2 < 0.0)
					{
						long num4 = SafeRoundToLong(0.0 - num2);
						if (num4 > 0)
						{
							CurrentDriveCycle.EnergyRecuperated_mWh += num4;
						}
					}
					if (Math.Abs(num2) > 0.0)
					{
						_energySinceLastDistance = true;
					}
				}
			}
			RecordPrice();
			_lastEnergyTs = timeStamp;
			_lastAnyTs = timeStamp;
		}
	}

	private bool ShouldSplit(TimeSpan currentTs, DateTimeOffset nowUtc)
	{
		bool num = _lastAnyTs.HasValue && currentTs - _lastAnyTs.Value > InactivitySplitThreshold;
		bool flag = _lastAnyUtc.HasValue && nowUtc - _lastAnyUtc.Value > InactivitySplitThreshold;
		return num | flag;
	}

	private void AccumulateTimeByLastDistanceState(TimeSpan currentTs)
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		_lastAnyUtc = utcNow;
		if (CurrentDriveCycle.DateTimeStartedUtc == 0L)
		{
			CurrentDriveCycle.DateTimeStartedUtc = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
		}
		if (!_lastAnyTs.HasValue)
		{
			_lastAnyTs = currentTs;
			return;
		}
		long ticks = (currentTs - _lastAnyTs.Value).Ticks;
		if (ticks > 0)
		{
			CurrentDriveCycle.TotalTimeTicks += ticks;
			if (_lastDistanceStepMm == 0L)
			{
				CurrentDriveCycle.TimeStandingTicks += ticks;
			}
			else
			{
				CurrentDriveCycle.DrivingTimeTicks += ticks;
			}
		}
	}

	private static long KmToMm(double km)
	{
		return SafeRoundToLong(km * 1000000.0);
	}

	private static long LitersToMicroliters(double liters)
	{
		return SafeRoundToLong(liters * 1000000.0);
	}

	private static long SafeRoundToLong(double value)
	{
		if (value >= 9.223372036854776E+18)
		{
			return long.MaxValue;
		}
		if (value <= -9.223372036854776E+18)
		{
			return long.MinValue;
		}
		return (long)Math.Round(value, MidpointRounding.AwayFromZero);
	}

	private static void SaveDriveCycleSync(DriveCycleV2 dc)
	{
		if (dc != null)
		{
			if (dc.Id <= 0)
			{
				long result = DriveCycleRepository.Instance.AddTripAsync(dc).GetAwaiter().GetResult();
				dc.Id = result;
			}
			else
			{
				DriveCycleRepository.Instance.UpdateTripAsync(dc.Id, dc).GetAwaiter().GetResult();
			}
		}
	}

	public void SaveCurrentSync()
	{
		if (CurrentDriveCycle == null)
		{
			return;
		}
		lock (_sync)
		{
			CurrentDriveCycle.UpdateFinishTimeFromDuration();
			CurrentDriveCycle.CarId = SharedSettings.Current.CurrentCarId;
			DriveCycleV2 currentDriveCycle = CurrentDriveCycle;
			if (CurrentDriveCycle.DateTimeStartedUtc > 0 && CurrentDriveCycle.HasValues)
			{
				SaveDriveCycleSync(currentDriveCycle);
			}
		}
	}

	public void Reset()
	{
		lock (_sync)
		{
			CurrentDriveCycle = new DriveCycleV2
			{
				Id = -1L
			};
			_lastDistanceTs = null;
			_lastFuelTs = null;
			_lastEnergyTs = null;
			_lastAnyTs = null;
			_lastDistanceStepMm = 0L;
			_fuelSinceLastDistance = false;
			_energySinceLastDistance = false;
			_lastAnyUtc = null;
		}
		DriveStats.Update();
	}

	private void MaybeSplitBeforeWrite(TimeSpan currentTs)
	{
		DateTimeOffset utcNow = DateTimeOffset.UtcNow;
		bool flag;
		lock (_sync)
		{
			flag = ShouldSplit(currentTs, utcNow);
		}
		if (!flag)
		{
			return;
		}
		DriveCycleV2 dc = null;
		lock (_sync)
		{
			if (!ShouldSplit(currentTs, utcNow))
			{
				return;
			}
			CurrentDriveCycle.UpdateFinishTimeFromDuration();
			CurrentDriveCycle.CarId = SharedSettings.Current.CurrentCarId;
			dc = CurrentDriveCycle;
			CurrentDriveCycle = new DriveCycleV2
			{
				Id = -1L
			};
			_lastDistanceTs = null;
			_lastFuelTs = null;
			_lastEnergyTs = null;
			_lastAnyTs = null;
			_lastDistanceStepMm = 0L;
			_fuelSinceLastDistance = false;
			_energySinceLastDistance = false;
			_lastAnyUtc = null;
		}
		SaveDriveCycleSync(dc);
		DriveStats.Update();
	}
}
