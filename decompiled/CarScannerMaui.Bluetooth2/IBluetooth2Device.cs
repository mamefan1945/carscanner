using System.ComponentModel;
using System.Threading.Tasks;

namespace CarScannerMaui.Bluetooth2;

public interface IBluetooth2Device : INotifyPropertyChanged
{
	string Name { get; }

	string Id { get; }

	bool Paired { get; }

	bool IsValid { get; }

	Task Pair();
}
