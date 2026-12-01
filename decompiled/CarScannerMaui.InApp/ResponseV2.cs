namespace CarScannerMaui.InApp;

public class ResponseV2
{
	public string message { get; set; } = "";

	public string orderId { get; set; } = "";

	public int result { get; set; }

	public long expirityTime { get; set; }
}
