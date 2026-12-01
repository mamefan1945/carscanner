using System.Collections.Generic;
using CarScannerMaui.CarPlay;

namespace CarScannerMaui.OBD2.RequestProducers;

internal class CarPlayRequestProducer : IRequestProducer
{
	public void AddRequests(List<OBDRequest> requests)
	{
		if (OBDRequestProducerStatic.CurrentWorkingMode == WorkingModes.Normal)
		{
			CarPlayManager.AddRequests(requests);
		}
	}
}
