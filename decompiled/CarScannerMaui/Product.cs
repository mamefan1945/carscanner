namespace CarScannerMaui;

public class Product : IProduct
{
	public string ProductID { get; private set; }

	public string ProductName { get; private set; }

	public string ProductDescription { get; set; }

	public string LocalizedPriceString { get; set; }

	public string CurrencyCode { get; set; }

	public long Price { get; set; }

	public Product(string productID, string productName, string productDescription, string localizedPriceString, long price, string currencyCode)
	{
		ProductID = productID;
		ProductName = productName;
		ProductDescription = productDescription;
		LocalizedPriceString = localizedPriceString;
		Price = price;
		CurrencyCode = currencyCode;
	}
}
