namespace CarScannerMaui.DTC;

internal class DTCEcu
{
	public string Header { get; set; }

	public string ReceiveAddress { get; set; }

	public string Name { get; set; }

	public string StartCommands { get; set; }

	public string StopCommands { get; set; }

	public string FlowControl { get; set; }

	public string ReadCommands { get; set; }

	public string ClearCommands { get; set; }
}
