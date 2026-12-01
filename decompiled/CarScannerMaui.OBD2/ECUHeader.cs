namespace CarScannerMaui.OBD2;

public class ECUHeader
{
	public string Id { get; set; }

	public string FriendlyName => "ECU ID: " + Id;

	public override string ToString()
	{
		return Id;
	}

	public ECUHeader(string id)
	{
		Id = id;
	}
}
