using System;

namespace CarScannerMaui.InApp;

public interface IPurchaseInfo
{
	string ProductId { get; }

	DateTime PurchaseTime { get; }

	string TransactionId { get; }
}
