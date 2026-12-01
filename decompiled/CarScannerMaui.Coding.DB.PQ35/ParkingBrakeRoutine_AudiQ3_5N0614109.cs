using CarScannerMaui.Coding.DB.MQB;

namespace CarScannerMaui.Coding.DB.PQ35;

internal class ParkingBrakeRoutine_AudiQ3_5N0614109 : ParkingBrakeRoutineMQB
{
	public ParkingBrakeRoutine_AudiQ3_5N0614109()
	{
		Description = "Compatibility: 5N0614109BS/CA/CF (UDS protocol only!)";
		OpenOption.Value = "310103A101";
		CloseOption.Value = "310103A001";
		CheckOption.Value = "3101041001";
	}
}
