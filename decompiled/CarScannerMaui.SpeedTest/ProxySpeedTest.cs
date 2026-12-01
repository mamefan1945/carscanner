using System;
using System.Text.Json.Serialization;

namespace CarScannerMaui.SpeedTest;

public class ProxySpeedTest
{
	public SpeedTestTypes TestType { get; set; }

	[JsonIgnore]
	public string Name
	{
		get
		{
			switch (TestType)
			{
			case SpeedTestTypes.AcclerationTest:
			{
				string value = App.LocalizationManager["SpeedTest_AccelerationTime"];
				return $"{value} {StartSpeed}-{EndSpeed} {SpeedTestViewModel.Instance.Units}";
			}
			case SpeedTestTypes.BrakeDistanceTest:
				return $"{App.LocalizationManager["SpeedTest_BrakeDistance"]} {StartSpeed}-{EndSpeed} {SpeedTestViewModel.Instance.Units}";
			case SpeedTestTypes.BrakeTimeTest:
				return $"{App.LocalizationManager["SpeedTest_BrakeTime"]} {StartSpeed}-{EndSpeed} {SpeedTestViewModel.Instance.Units}";
			case SpeedTestTypes.Acceleration402mTest:
				return "1/4 mile (402m)";
			default:
				return "Unknown Test";
			}
		}
	}

	public double StartSpeed { get; set; }

	public double EndSpeed { get; set; }

	public string Value { get; set; } = "";

	public DateTime Timestamp { get; set; }

	public static ProxySpeedTest GetProxyTest(ISpeedTestBase speedTest)
	{
		if (speedTest is BrakeDistanceTest)
		{
			BrakeDistanceTest brakeDistanceTest = speedTest as BrakeDistanceTest;
			return new ProxySpeedTest
			{
				StartSpeed = brakeDistanceTest.StartSpeed,
				EndSpeed = brakeDistanceTest.EndSpeed,
				TestType = SpeedTestTypes.BrakeDistanceTest,
				Value = brakeDistanceTest.Value
			};
		}
		if (speedTest is BrakeTimeTest)
		{
			BrakeTimeTest brakeTimeTest = speedTest as BrakeTimeTest;
			return new ProxySpeedTest
			{
				StartSpeed = brakeTimeTest.StartSpeed,
				EndSpeed = brakeTimeTest.EndSpeed,
				TestType = SpeedTestTypes.BrakeTimeTest,
				Value = brakeTimeTest.Value
			};
		}
		if (speedTest is Acceleration402mTest)
		{
			Acceleration402mTest acceleration402mTest = speedTest as Acceleration402mTest;
			return new ProxySpeedTest
			{
				StartSpeed = acceleration402mTest.StartSpeed,
				EndSpeed = acceleration402mTest.EndSpeed,
				TestType = SpeedTestTypes.Acceleration402mTest,
				Value = acceleration402mTest.Value
			};
		}
		if (speedTest is SpeedTestV1)
		{
			SpeedTestV1 speedTestV = speedTest as SpeedTestV1;
			return new ProxySpeedTest
			{
				StartSpeed = speedTestV.StartSpeed,
				EndSpeed = speedTestV.EndSpeed,
				TestType = SpeedTestTypes.AcclerationTest,
				Value = speedTestV.Value
			};
		}
		return null;
	}

	public static ISpeedTest GetSpeedTest(ProxySpeedTest proxyTest)
	{
		if (proxyTest.TestType == SpeedTestTypes.AcclerationTest)
		{
			return new SpeedTestV1(App.OBDReader, proxyTest.StartSpeed, proxyTest.EndSpeed);
		}
		if (proxyTest.TestType == SpeedTestTypes.BrakeDistanceTest)
		{
			return new BrakeDistanceTest(App.OBDReader, proxyTest.StartSpeed, proxyTest.EndSpeed);
		}
		if (proxyTest.TestType == SpeedTestTypes.BrakeTimeTest)
		{
			return new BrakeTimeTest(App.OBDReader, proxyTest.StartSpeed, proxyTest.EndSpeed);
		}
		if (proxyTest.TestType == SpeedTestTypes.Acceleration402mTest)
		{
			return new Acceleration402mTest(App.OBDReader);
		}
		return null;
	}
}
