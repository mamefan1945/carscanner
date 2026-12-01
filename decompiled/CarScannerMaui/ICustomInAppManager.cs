using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarScannerMaui;

public interface ICustomInAppManager
{
	event ProductsReceivedEvent OnProductsReceived;

	event EventHandler<string> Error;

	event EventHandler ActionFinished;

	Task<bool> CanMakePayments();

	void RequestProductData(List<string> productIds);

	void Purchase(string productID);

	void Restore();

	void Initialize();

	void FreeResources();
}
