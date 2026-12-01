namespace CarScannerMaui.Dashboard.ProxySettings;

public class DescriptionPage
{
	private int _PlacesCount;

	public string PreviewFile { get; set; }

	public string Title { get; set; }

	public DashboardTypes DashboardType { get; set; }

	public int PlacesCount
	{
		get
		{
			_ = _PlacesCount;
			return _PlacesCount;
		}
	}

	public DescriptionPage()
	{
	}

	public DescriptionPage(string Title, string PreviewFile, DashboardTypes DashboardType)
	{
		this.Title = Title;
		this.PreviewFile = PreviewFile;
		this.DashboardType = DashboardType;
	}
}
