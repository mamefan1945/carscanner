using System.ComponentModel;

namespace CarScannerMaui.Common;

public interface IIsVisibleCollectionItem : INotifyPropertyChanged
{
	bool IsVisible { get; }
}
