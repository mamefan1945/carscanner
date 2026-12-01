using System.ComponentModel;

namespace CarScannerMaui.Coding;

internal interface ICodingContainerWithStringAddress : ICodingContainer, INotifyPropertyChanged
{
	string Address { get; set; }
}
