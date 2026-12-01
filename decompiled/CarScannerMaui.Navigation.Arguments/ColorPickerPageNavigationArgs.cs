using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Navigation.Arguments;

public sealed record ColorPickerPageNavigationArgs(Color InitialColor, NavigationResultSource<Color> ResultSource);
