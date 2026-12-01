namespace CarScannerMaui;

public interface IProduct
{
	string ProductID { get; }

	string ProductName { get; }

	string ProductDescription { get; }

	string LocalizedPriceString { get; }

	long Price { get; }

	string CurrencyCode { get; }
}
