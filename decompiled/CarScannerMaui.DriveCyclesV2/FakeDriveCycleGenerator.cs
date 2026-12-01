using System;
using System.Collections.Generic;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DriveCyclesV2;

internal static class FakeDriveCycleGenerator
{
	private static readonly Random _rand = new Random();

	public static List<DriveCycleV2> Generate(int count, long carId = -1L)
	{
		if (carId == -1)
		{
			carId = SharedSettings.Current.CurrentCarId;
		}
		List<DriveCycleV2> list = new List<DriveCycleV2>();
		for (int i = 0; i < count; i++)
		{
			DriveCycleV2 driveCycleV = new DriveCycleV2();
			driveCycleV.CarId = carId;
			DateTime dateTime = DateTime.UtcNow.AddDays(-_rand.Next(0, 30));
			TimeSpan timeSpan = TimeSpan.FromMinutes(_rand.Next(10, 120));
			DateTime dateTime2 = dateTime + timeSpan;
			driveCycleV.DateTimeStartedUtc = new DateTimeOffset(dateTime).ToUnixTimeMilliseconds();
			driveCycleV.DateTimeFinishedUtc = new DateTimeOffset(dateTime2).ToUnixTimeMilliseconds();
			double num = _rand.NextDouble() * 150.0 + 1.0;
			long num2 = (driveCycleV.DistanceTotal_mm = (long)(num * 1000.0 * 1000.0));
			switch (_rand.Next(0, 3))
			{
			case 0:
				driveCycleV.DistanceICE_mm = num2;
				driveCycleV.FuelUsed_ul = (long)(num * (30.0 + _rand.NextDouble() * 70.0) * 10000.0);
				break;
			case 1:
				driveCycleV.DistanceEV_mm = num2;
				driveCycleV.EnergyUsed_mWh = (long)(num * (100.0 + _rand.NextDouble() * 200.0) * 1000.0);
				driveCycleV.EnergyRecuperated_mWh = (long)((double)driveCycleV.EnergyUsed_mWh * (_rand.NextDouble() * 0.2));
				break;
			case 2:
				driveCycleV.DistanceCombined_mm = num2;
				driveCycleV.FuelUsed_ul = (long)(num * (20.0 + _rand.NextDouble() * 50.0) * 10000.0);
				driveCycleV.EnergyUsed_mWh = (long)(num * (50.0 + _rand.NextDouble() * 150.0) * 1000.0);
				driveCycleV.EnergyRecuperated_mWh = (long)((double)driveCycleV.EnergyUsed_mWh * (_rand.NextDouble() * 0.2));
				break;
			}
			driveCycleV.FuelPricePerL = (decimal)(_rand.NextDouble() * 0.7 + 1.5);
			driveCycleV.EnergyPricePerKWh = (decimal)(_rand.NextDouble() * 0.15 + 0.2);
			driveCycleV.TotalTimeTicks = timeSpan.Ticks;
			driveCycleV.DrivingTimeTicks = (long)((double)timeSpan.Ticks * (_rand.NextDouble() * 0.9 + 0.1));
			driveCycleV.TimeStandingTicks = driveCycleV.TotalTimeTicks - driveCycleV.DrivingTimeTicks;
			list.Add(driveCycleV);
		}
		return list;
	}
}
