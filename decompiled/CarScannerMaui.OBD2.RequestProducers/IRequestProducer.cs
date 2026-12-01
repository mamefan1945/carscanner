using System.Collections.Generic;

namespace CarScannerMaui.OBD2.RequestProducers;

internal interface IRequestProducer
{
	void AddRequests(List<OBDRequest> requests);
}
