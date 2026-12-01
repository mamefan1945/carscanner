using System.Collections.Generic;

namespace CarScannerMaui.OBD2.RequestProducers;

internal class PIDSelectorRequestProducer : IRequestProducer
{
	public static AddRequestsDelegate Delegate;

	public void AddRequests(List<OBDRequest> requests)
	{
		if (OBDRequestProducerStatic.CurrentWorkingMode == WorkingModes.Normal)
		{
			Delegate?.Invoke(requests);
		}
	}
}
