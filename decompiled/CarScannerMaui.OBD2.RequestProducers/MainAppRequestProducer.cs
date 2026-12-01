using System.Collections.Generic;

namespace CarScannerMaui.OBD2.RequestProducers;

internal class MainAppRequestProducer : IRequestProducer
{
	public static AddRequestsDelegate Delegate;

	public void AddRequests(List<OBDRequest> requests)
	{
		Delegate?.Invoke(requests);
	}
}
