using System.ComponentModel;

namespace CarScannerMaui.OBD2.PIDS;

public interface IPIDWithStringValue : IPID, INotifyPropertyChanged
{
	string Value { get; }

	int IntValue { get; }
}
