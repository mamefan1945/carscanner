using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace CarScannerMaui.DriveCyclesV2;

public static class DriveCycleCsvExporter
{
	public static string ExportDriveCycles(List<DriveCycleV2> inputList)
	{
		StringBuilder stringBuilder = new StringBuilder(16384);
		CultureInfo inv = CultureInfo.InvariantCulture;
		if (inputList == null || inputList.Count == 0)
		{
			stringBuilder.AppendLine("Started;Finished");
			return stringBuilder.ToString();
		}
		DriveCycleV2 driveCycleV = inputList[0];
		string distanceUnit = driveCycleV.DistanceUnit;
		string fuelUsedUnit = driveCycleV.FuelUsedUnit;
		string avgSpeedUnit = driveCycleV.AvgSpeedUnit;
		string avgFuelConsumptionUnit = driveCycleV.AvgFuelConsumptionUnit;
		string avgEnergyConsumptionUnit = driveCycleV.AvgEnergyConsumptionUnit;
		List<(string, Func<DriveCycleV2, string>, Func<DriveCycleV2, bool>, bool)> list = new List<(string, Func<DriveCycleV2, string>, Func<DriveCycleV2, bool>, bool)>
		{
			("Started", (DriveCycleV2 driveCycleV2) => driveCycleV2.StartedLocal.ToString("yyyy-MM-dd HH:mm:ss", inv), (DriveCycleV2 _) => false, true),
			("Finished", (DriveCycleV2 driveCycleV2) => driveCycleV2.FinishedLocal.ToString("yyyy-MM-dd HH:mm:ss", inv), (DriveCycleV2 _) => false, true),
			("DistanceTotal (" + distanceUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.DistanceTotal), (DriveCycleV2 driveCycleV2) => driveCycleV2.DistanceTotal == 0.0, false),
			("DistanceICE (" + distanceUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.DistanceICE), (DriveCycleV2 driveCycleV2) => driveCycleV2.DistanceICE == 0.0, false),
			("DistanceEV (" + distanceUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.DistanceEV), (DriveCycleV2 driveCycleV2) => driveCycleV2.DistanceEV == 0.0, false),
			("DistanceCombined (" + distanceUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.DistanceCombined), (DriveCycleV2 driveCycleV2) => driveCycleV2.DistanceCombined == 0.0, false),
			("DistanceUnknown (" + distanceUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.DistanceUnknown), (DriveCycleV2 driveCycleV2) => driveCycleV2.DistanceUnknown == 0.0, false),
			("EnergyRecuperated_kWh (kWh)", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.EnergyRecuperated_kWh), (DriveCycleV2 driveCycleV2) => driveCycleV2.EnergyRecuperated_kWh == 0.0, false),
			("EnergyUsed_kWh (kWh)", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.EnergyUsed_kWh), (DriveCycleV2 driveCycleV2) => driveCycleV2.EnergyUsed_kWh == 0.0, false),
			("EnergyResult_kWh (kWh)", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.EnergyResult_kWh), (DriveCycleV2 driveCycleV2) => driveCycleV2.EnergyResult_kWh == 0.0, false),
			("FuelUsed_L (L)", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.FuelUsed_L), (DriveCycleV2 driveCycleV2) => driveCycleV2.FuelUsed_L == 0.0, false),
			("FuelUsed (" + fuelUsedUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.FuelUsed), (DriveCycleV2 driveCycleV2) => driveCycleV2.FuelUsed == 0.0, false),
			("TotalTime (hh:mm:ss)", (DriveCycleV2 driveCycleV2) => HMS(driveCycleV2.TotalTime), (DriveCycleV2 driveCycleV2) => driveCycleV2.TotalTime.Ticks == 0, false),
			("DrivingTime (hh:mm:ss)", (DriveCycleV2 driveCycleV2) => HMS(driveCycleV2.DrivingTime), (DriveCycleV2 driveCycleV2) => driveCycleV2.DrivingTime.Ticks == 0, false),
			("StandingTime (hh:mm:ss)", (DriveCycleV2 driveCycleV2) => HMS(driveCycleV2.StandingTime), (DriveCycleV2 driveCycleV2) => driveCycleV2.StandingTime.Ticks == 0, false),
			("AvgDrivingSpeed (" + avgSpeedUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.AvgDrivingSpeed), (DriveCycleV2 driveCycleV2) => driveCycleV2.AvgDrivingSpeed == 0.0, false),
			("AvgFuelConsumption (" + avgFuelConsumptionUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.AvgFuelConsumption), (DriveCycleV2 driveCycleV2) => driveCycleV2.AvgFuelConsumption == 0.0, false),
			("AvgEnergyConsumption (" + avgEnergyConsumptionUnit + ")", (DriveCycleV2 driveCycleV2) => F(driveCycleV2.AvgEnergyConsumption), (DriveCycleV2 driveCycleV2) => driveCycleV2.AvgEnergyConsumption == 0.0, false)
		};
		bool[] include = new bool[list.Count];
		for (int num = 0; num < list.Count; num++)
		{
			if (list[num].Item4)
			{
				include[num] = true;
				continue;
			}
			bool flag = true;
			foreach (DriveCycleV2 input in inputList)
			{
				if (!list[num].Item3(input))
				{
					flag = false;
					break;
				}
			}
			include[num] = !flag;
		}
		string value = string.Join(";", list.Where(((string header, Func<DriveCycleV2, string> getter, Func<DriveCycleV2, bool> isZeroOrEmpty, bool always) tuple, int idx) => include[idx]).Select(((string header, Func<DriveCycleV2, string> getter, Func<DriveCycleV2, bool> isZeroOrEmpty, bool always) tuple) => Csv(tuple.header)));
		stringBuilder.AppendLine(value);
		foreach (DriveCycleV2 d2 in inputList)
		{
			string value2 = string.Join(";", list.Where(((string header, Func<DriveCycleV2, string> getter, Func<DriveCycleV2, bool> isZeroOrEmpty, bool always) tuple, int idx) => include[idx]).Select(((string header, Func<DriveCycleV2, string> getter, Func<DriveCycleV2, bool> isZeroOrEmpty, bool always) tuple) => Csv(tuple.getter(d2))));
			stringBuilder.AppendLine(value2);
		}
		return stringBuilder.ToString();
		static string Csv(string text)
		{
			if (text == null)
			{
				return "";
			}
			if (text.IndexOfAny(new char[5] { ';', ',', '"', '\r', '\n' }) >= 0)
			{
				text = "\"" + text.Replace("\"", "\"\"") + "\"";
			}
			return text;
		}
		static string F(double num2)
		{
			return num2.ToString("0.###", CultureInfo.InvariantCulture);
		}
		static string HMS(TimeSpan ts)
		{
			long value3 = (long)ts.TotalHours;
			int minutes = ts.Minutes;
			int seconds = ts.Seconds;
			return $"{value3:00}:{minutes:00}:{seconds:00}";
		}
	}
}
