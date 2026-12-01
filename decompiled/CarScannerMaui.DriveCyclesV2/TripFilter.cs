using System.Collections.Generic;
using CarScannerMaui.Settings;

namespace CarScannerMaui.DriveCyclesV2;

public sealed class TripFilter
{
	public IReadOnlyList<long>? CarIds { get; set; }

	public long? FromUtcMs { get; set; }

	public long? ToUtcMs { get; set; }

	public TripCategoryFlags Categories { get; set; } = TripCategoryFlags.Any;

	public long? MinDistanceTotalMm { get; set; }

	public long? MaxDistanceTotalMm { get; set; }

	public static TripFilter CurrentCarFilter => new TripFilter
	{
		CarIds = new List<long> { SharedSettings.Current.CurrentCarId }
	};
}
