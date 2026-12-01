using System.Collections.Generic;
using System.Linq;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;

namespace CarScannerMaui.OBD2.RequestProducers;

internal class FuelConsumptionRequestProducer : IRequestProducer
{
	public void AddRequests(List<OBDRequest> requests)
	{
		if (SharedSettings.Current.AlwaysRecordFuelConsumption && OBDRequestProducerStatic.CurrentWorkingMode == WorkingModes.Normal)
		{
			PID pID = LiveDataPIDModel.PIDCollection.FirstOrDefault((PID pID2) => pID2 is PID_AVGFuelConsumption);
			if (pID != null)
			{
				LiveDataPIDModel.GetRequests(pID, requests);
			}
		}
	}
}
