using System;
using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.ViewModels;

public class SpeedCalibrationModelV2
{
	public int MinimumSpeed = 80;

	private List<(double, double)> Values = new List<(double, double)>();

	private TimeSpan lastRecord = TimeSpan.Zero;

	private TimeSpan firstRecord = TimeSpan.Zero;

	private TimeSpan finishRecord = TimeSpan.Zero;

	private double LastGPSSpeed;

	private double LastOBDSpeed;

	public static SpeedCalibrationModelV2 Instance { get; set; }

	public IPIDFloatValue SpeedPid { get; set; }

	public double PossibleSpeedFluctuations { get; set; } = 1.0;

	public int TargetTimeSeconds { get; set; } = 10;

	public bool IsFinished { get; set; }

	public SpeedCalibrationModelV2()
	{
		SpeedPid = App.OBDReader.CurrentCarData.FindPIDByRole(Roles.Speed);
	}

	public void RecordGPSSpeed(double gpsSpeed, TimeSpan timeStamp)
	{
		if (IsFinished || SpeedPid == null)
		{
			return;
		}
		if (gpsSpeed < (double)MinimumSpeed)
		{
			Values.Clear();
		}
		else if (Values.Count == 0)
		{
			if (!(Math.Abs((SpeedPid.TimeStamp - timeStamp).TotalMilliseconds) >= 300.0))
			{
				double value = SpeedPid.Value;
				lastRecord = timeStamp;
				firstRecord = timeStamp;
				finishRecord = timeStamp + TimeSpan.FromSeconds(TargetTimeSeconds);
				LastGPSSpeed = gpsSpeed;
				LastOBDSpeed = value;
				Values.Add((gpsSpeed, value));
			}
		}
		else if (Math.Abs(LastGPSSpeed - gpsSpeed) <= PossibleSpeedFluctuations && Math.Abs(LastOBDSpeed - SpeedPid.Value) <= PossibleSpeedFluctuations)
		{
			if (Math.Abs((SpeedPid.TimeStamp - timeStamp).TotalMilliseconds) >= 300.0)
			{
				Values.Clear();
				return;
			}
			double value2 = SpeedPid.Value;
			lastRecord = timeStamp;
			LastGPSSpeed = gpsSpeed;
			Values.Add((gpsSpeed, value2));
			if (timeStamp >= finishRecord)
			{
				double num = Values.Sum(((double, double) tuple) => tuple.Item1) / (double)Values.Count;
				double num2 = Values.Sum(((double, double) tuple) => tuple.Item2) / (double)Values.Count;
				double speedCorrectionFactor = num / num2;
				SharedSettings.Current.SpeedCorrectionFactor = speedCorrectionFactor;
				IsFinished = true;
				SharedSettings.Current.SpeedCalibrationTaskPending = false;
			}
		}
		else
		{
			Values.Clear();
			RecordGPSSpeed(gpsSpeed, timeStamp);
		}
	}
}
