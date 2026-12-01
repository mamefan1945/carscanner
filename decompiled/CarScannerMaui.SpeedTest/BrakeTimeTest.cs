using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;

namespace CarScannerMaui.SpeedTest;

internal class BrakeTimeTest : SpeedTestV1
{
	public override string Name => $"{App.LocalizationManager["SpeedTest_BrakeTime"]} {StartSpeed}-{EndSpeed}";

	public override SpeedTestTypes TestType => SpeedTestTypes.BrakeTimeTest;

	public BrakeTimeTest(OBDDataReader Reader, double StartSpeed, double EndSpeed)
		: base(Reader, StartSpeed, EndSpeed)
	{
	}

	protected override void OnMeasuringCheck(IPIDFloatValue fpid)
	{
		double num = (SharedSettings.Current.Use_km ? fpid.Value : (fpid.Value * 0.621371));
		if (num >= StartSpeed)
		{
			CurrentState = TestStates.StartConditionNotReady;
			BeforeStartFlag = true;
			sw.Restart();
			CurrentTime = default;
			return;
		}
		CurrentTime = sw.Elapsed;
		if (num <= EndSpeed)
		{
			CurrentState = TestStates.Finished;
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
		}
		if (num < StartSpeed && BeforeStartFlag)
		{
			CurrentState = TestStates.Measuring;
			CurrentTime = default;
			sw.Restart();
		}
	}
}
