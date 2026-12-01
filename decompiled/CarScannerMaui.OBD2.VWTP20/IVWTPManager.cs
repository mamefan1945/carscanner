using System.Threading.Tasks;

namespace CarScannerMaui.OBD2.VWTP20;

internal interface IVWTPManager
{
	ValueTask<string> SendCommand(string cmd);

	void Clear();

	int GetFreeCRAChannel();
}
