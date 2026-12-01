using System;
using System.Collections.Generic;
using CarScannerMaui.DTC;
using CarScannerMaui.SpeedTest;

namespace CarScannerMaui.DataRecorder;

public interface IDataRecordContainer
{
	string VIN { get; set; }

	DateTime TimeStarted { get; set; }

	string ConnectionProfile { get; set; }

	string Device { get; set; }

	DateTime TimeEnded { get; set; }

	string CarName { get; set; }

	List<DataRecord> Records { get; }

	List<ProxySpeedTest> SpeedTests { get; }

	bool HasSpeedTests { get; }

	string Filename { get; }

	string Title { get; }

	List<DTCItemV2> DTCs { get; }

	bool HasDTC { get; }

	bool HasGeolocationData { get; }

	List<PointWithTime> Positions { get; }

	void AlignByTime(double alignStepSeconds);
}
