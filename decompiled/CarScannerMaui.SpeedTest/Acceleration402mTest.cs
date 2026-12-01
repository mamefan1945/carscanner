using System;
using System.ComponentModel;
using System.Globalization;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.SpeedTest;

internal class Acceleration402mTest(OBDDataReader Reader) : SpeedTestV1(Reader, 0.0, 999.0), ISpeedTest, ISpeedTestBase, INotifyPropertyChanged
{
	private double distance_km;

	private TimeSpan LastStep = TimeSpan.Zero;

	private double LastSpeed;

	public override string Name => "1/4 mile (402m)";

	public override SpeedTestTypes TestType => SpeedTestTypes.Acceleration402mTest;

	protected override void OnStartConditionNotReadyCheck(IPIDFloatValue fpid)
	{
		double value = fpid.Value;
		if (value <= StartSpeed)
		{
			BeforeStartFlag = true;
			sw.Restart();
			CurrentTime = default;
			distance_km = 0.0;
			LastStep = fpid.TimeStamp;
			LastSpeed = fpid.Value;
		}
		if (value > StartSpeed && BeforeStartFlag)
		{
			CurrentState = TestStates.Measuring;
			CurrentTime = default;
			double num = value * (fpid.TimeStamp - LastStep).TotalHours;
			distance_km = num;
			LastStep = fpid.TimeStamp;
			LastSpeed = fpid.Value;
			sw.Restart();
		}
	}

	protected override void OnMeasuringCheck(IPIDFloatValue fpid)
	{
		if (fpid.Value <= StartSpeed)
		{
			CurrentState = TestStates.StartConditionNotReady;
			BeforeStartFlag = true;
			sw.Restart();
			CurrentTime = default;
			distance_km = 0.0;
			LastStep = fpid.TimeStamp;
			LastSpeed = fpid.Value;
			return;
		}
		CurrentTime = sw.Elapsed;
		TimeSpan timeStamp = fpid.TimeStamp;
		TimeSpan timeSpan = timeStamp - LastStep;
		LastStep = timeStamp;
		double num = LastSpeed * timeSpan.TotalHours;
		LastSpeed = fpid.Value;
		distance_km += num;
		if (distance_km > 0.402)
		{
			CurrentState = TestStates.Finished;
			sw.Stop();
			distance_km = 0.402;
			CalculateTextValue();
			OnTestCompleted();
		}
	}

	protected override void CalculateTextValue()
	{
		string text = CurrentTime.ToString("mm\\:ss\\.fff", CultureInfo.InvariantCulture);
		string text2 = "";
		text2 = ((!SharedSettings.Current.Use_km) ? (" " + (distance_km * 3280.84).ToString("0") + "ft.") : (" " + (distance_km * 1000.0).ToString("0") + "m"));
		Value = text + text2;
	}
}
