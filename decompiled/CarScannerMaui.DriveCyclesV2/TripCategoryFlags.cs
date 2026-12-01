using System;

namespace CarScannerMaui.DriveCyclesV2;

[Flags]
public enum TripCategoryFlags
{
	None = 0,
	ICE = 1,
	EV = 2,
	Combined = 4,
	Unknown = 8,
	Any = ICE | EV | Combined | Unknown
}
