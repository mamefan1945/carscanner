namespace CarScannerMaui.ViewModels;

internal class ResultContainer
{
	public string RequestHeader { get; set; } = "";

	public string ResponseHeader { get; set; } = "";

	public string Command { get; set; } = "";

	public string ResponseRaw { get; set; } = "";

	public string ResponseDecoded { get; set; } = "";
}
