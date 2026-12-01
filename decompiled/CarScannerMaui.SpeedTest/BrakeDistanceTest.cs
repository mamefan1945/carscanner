using System;
using System.Globalization;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.SpeedTest;

internal class BrakeDistanceTest(OBDDataReader Reader, double StartSpeed, double EndSpeed) : SpeedTestV1(Reader, StartSpeed, EndSpeed)
{
	private double distance;

	private TimeSpan LastStep = TimeSpan.Zero;

	private double LastSpeed;

	public override string Name => $"{App.LocalizationManager["SpeedTest_BrakeDistance"]} {StartSpeed}-{EndSpeed} {SpeedTestViewModel.Instance.Units}";

	public override SpeedTestTypes TestType => SpeedTestTypes.BrakeDistanceTest;

	public override void Start()
	{
		distance = 0.0;
		base.Start();
		Value = "0";
	}

	public override void Cancel()
	{
		distance = 0.0;
		base.Cancel();
		Value = "0";
	}

	protected override void CalculateTextValue()
	{
		if (CurrentState == TestStates.Measuring)
		{
			if (SharedSettings.Current.Use_km)
			{
				Value = (distance * 1000.0).ToString("0.##", CultureInfo.InvariantCulture) + " m";
			}
			else
			{
				Value = (distance * 5280.0).ToString("0.##", CultureInfo.InvariantCulture) + " ft.";
			}
		}
	}

	protected override void OnMeasuringCheck(IPIDFloatValue fpid)
	{
		double num = (SharedSettings.Current.Use_km ? fpid.Value : (fpid.Value * 0.621371));
		if (num >= StartSpeed)
		{
			CurrentState = TestStates.StartConditionNotReady;
			BeforeStartFlag = true;
			CurrentTime = default;
			LastStep = fpid.TimeStamp;
			LastSpeed = fpid.Value;
			distance = 0.0;
			sw.Restart();
			return;
		}
		CurrentTime = sw.Elapsed;
		TimeSpan timeStamp = fpid.TimeStamp;
		TimeSpan timeSpan = timeStamp - LastStep;
		LastStep = timeStamp;
		double num2 = LastSpeed * timeSpan.TotalHours;
		LastSpeed = fpid.Value;
		distance += num2;
		if (num <= EndSpeed)
		{
			CurrentState = TestStates.Finished;
			sw.Stop();
			OnTestCompleted();
		}
	}

	protected override void OnStartConditionNotReadyCheck(IPIDFloatValue fpid)
	{
		double num = (SharedSettings.Current.Use_km ? fpid.Value : (fpid.Value * 0.621371));
		if (num >= StartSpeed)
		{
			BeforeStartFlag = true;
			sw.Restart();
			CurrentTime = default;
			LastStep = fpid.TimeStamp;
			LastSpeed = fpid.Value;
			distance = 0.0;
		}
		if (num < StartSpeed && BeforeStartFlag)
		{
			CurrentState = TestStates.Measuring;
			CurrentTime = default;
			sw.Restart();
		}
	}
}
