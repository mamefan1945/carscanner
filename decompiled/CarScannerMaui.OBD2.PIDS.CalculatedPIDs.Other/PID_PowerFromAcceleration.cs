using System;
using System.Linq;
using CarScannerMaui.Settings;

namespace CarScannerMaui.OBD2.PIDS.CalculatedPIDs.Other;

public class PID_PowerFromAcceleration : CalculatedPIDV2
{
	private IPIDFloatValue SpeedPID;

	private IPIDFloatValue BARO;

	private IPIDFloatValue AMBIENT_TEMP;

	private IPIDFloatValue FUEL_INPUT;

	private IPIDFloatValue ACCELERATION_FROM_SPEED;

	private double GRAV = 6.672E-08;

	public PID_PowerFromAcceleration(IPIDFloatValue PID_CalculatedAccelerationFromSpeed)
		: base(PID.GetResourceString("PID_POWER_FROM_ACCELERATION"), "POWER_FROM_ACCELERATION", UnitsHelper.Units.kW)
	{
		Minimum = 0.0;
		Maximum = 200.0;
		Command = "POWER_FROM_ACCELERATION";
		ShortName = PID.GetResourceString("PID_POWER_FROM_ACCELERATION_SHORT");
		LowPriorityInterval = 500;
		ACCELERATION_FROM_SPEED = PID_CalculatedAccelerationFromSpeed;
		Id = 239;
	}

	public override void Initialize()
	{
		FUEL_INPUT = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.FuelLevelInputLiters, App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 63) as IPIDFloatValue);
		BARO = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.BARO, App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 67) as IPIDFloatValue);
		AMBIENT_TEMP = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.AMBIENT_TEMP, App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 94) as IPIDFloatValue);
		lowPriorityRequiredPIDs.Add(FUEL_INPUT);
		lowPriorityRequiredPIDs.Add(BARO);
		lowPriorityRequiredPIDs.Add(AMBIENT_TEMP);
		SpeedPID = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
		requiredPIDs.Add(SpeedPID);
		requiredPIDs.Add(ACCELERATION_FROM_SPEED);
		DependencyPID = ACCELERATION_FROM_SPEED;
		base.Initialize();
	}

	protected override bool Calculate(IPIDFloatValue pid, out double result)
	{
		double num = GetEnginePower() + GetPowerLossDueToAirResistance() + GetPowerLossDueToTireRollingResistance();
		result = num / 1000.0;
		return true;
	}

	private double GetEnginePower()
	{
		return GetTotalWeight() * ACCELERATION_FROM_SPEED.Value * SpeedPID.Value * 1000.0 / 3600.0;
	}

	private double GetTotalWeight()
	{
		double num = SharedSettings.Current.CurbWeight;
		if (SharedSettings.Current.Use_km)
		{
			num *= 0.45359237;
		}
		num += GetDriverWeight();
		num -= GetFuelWeight();
		double num2 = SharedSettings.Current.PassengersWeight;
		if (SharedSettings.Current.Use_km)
		{
			num2 *= 0.45359237;
		}
		num += num2;
		double num3 = SharedSettings.Current.AdditionalWeight;
		if (SharedSettings.Current.Use_km)
		{
			num3 *= 0.45359237;
		}
		return num + num3;
	}

	private double GetPowerLossDueToAirResistance()
	{
		return 0.5 * GetAirDensity() * Math.Pow(SpeedPID.Value, 3.0) * SharedSettings.Current.DragCoefficient * SharedSettings.Current.DragArea;
	}

	private double GetPowerLossDueToTireRollingResistance()
	{
		return SharedSettings.Current.TireResistance * GetTotalWeight() * GRAV * SpeedPID.Value;
	}

	private double GetAirDensity()
	{
		double barometricPressure = SharedSettings.Current.BarometricPressure;
		double num = SharedSettings.Current.AmbientTemperature;
		if (!SharedSettings.Current.Use_celcium)
		{
			num = (num - 32.0) * 5.0 / 9.0;
		}
		if ((BARO as PID).IsAvailable)
		{
			barometricPressure = SharedSettings.Current.BarometricPressure;
		}
		if ((AMBIENT_TEMP as PID).IsAvailable)
		{
			num = SharedSettings.Current.AmbientTemperature;
		}
		return GetAirDensity(barometricPressure, num);
	}

	private double GetFuelWeight()
	{
		double num = 0.0;
		if ((FUEL_INPUT as PID).IsAvailable)
		{
			num = SharedSettings.Current.FuelTankCapacity - FUEL_INPUT.Value;
		}
		else
		{
			num = SharedSettings.Current.FuelTankCapacity * SharedSettings.Current.FuelInTankVolume / 100.0;
			if (!SharedSettings.Current.UseLitersForVolume)
			{
				num = ((!SharedSettings.Current.UseUSGallon) ? (num * 4.54609) : (num * 3.78541));
			}
		}
		double num2 = 0.755;
		switch (SharedSettings.Current.FuelType)
		{
		case FuelTypes.Gasoline:
			num2 = 0.755;
			break;
		case FuelTypes.Diesel:
			num2 = 0.832;
			break;
		}
		return num * num2;
	}

	public static double GetAirDensity(double baro_pressure, double ambient_temp)
	{
		return baro_pressure * 1000.0 / (287.058 * (ambient_temp + 273.15));
	}

	public double GetDriverWeight()
	{
		double num = SharedSettings.Current.DriverWeight;
		if (SharedSettings.Current.Use_km)
		{
			num *= 0.45359237;
		}
		return num - 75.0;
	}
}
