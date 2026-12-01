using System.Threading.Tasks;

namespace CarScannerMaui.OBD2;

public interface IOBDConnection
{
	bool KeepAlive { get; set; }

	bool NoDelay { get; set; }

	bool Connected { get; }

	bool NeedFlush { get; }

	ValueTask<byte[]> ReadBytesAsync();

	Task WriteBytesAsync(byte[] data);

	Task FlushAsync();

	Task<bool> ConnectAsync(string host_port, PCLDebugStream debugStream);

	void Disconect();
}
