using System.Collections.ObjectModel;

namespace CarScannerMaui.Coding.DB.Renault;

internal class RenaultCodingECU
{
	public string Filename { get; set; }

	public ObservableCollection<RenaultECUIdents> Idents { get; set; }

	public string RequestHeader { get; set; }

	public string ResponseHeader { get; set; }

	public string ATST { get; set; } = "64";

	public string StartCommand { get; set; } = "10C0";

	public string RebootCommand { get; set; } = "";
}
