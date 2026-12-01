using System.ComponentModel;

namespace CarScannerMaui.OBD2.PIDS;

public interface IPIDFloatValue : IPID, INotifyPropertyChanged
{
	double Value { get; }

	UnitsHelper.Units Units { get; }

	string TextValueVariants { get; }

	void SetValue(double value);

	string GetTextValueVariantOrNull(double value);
}
