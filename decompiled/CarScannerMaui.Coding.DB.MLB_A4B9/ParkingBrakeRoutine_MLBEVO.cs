using CarScannerMaui.Coding.DB.MQB;

namespace CarScannerMaui.Coding.DB.MLB_A4B9;

internal class ParkingBrakeRoutine_MLBEVO : ParkingBrakeRoutineMQB
{
	public ParkingBrakeRoutine_MLBEVO()
	{
		Description = "Compatibility: ESP 9 Premium";
		OpenOption.Value = "310103A1040000";
		CloseOption.Value = "310103A0040000";
		CheckOption.Value = "31010542040000";
		CheckOption.Title = "Parking brake start-up";
	}
}
