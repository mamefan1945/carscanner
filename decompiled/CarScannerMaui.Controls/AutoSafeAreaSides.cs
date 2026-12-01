using System;

namespace CarScannerMaui.Controls;

[Flags]
public enum AutoSafeAreaSides
{
	None = 0,
	Left = 1,
	Top = 2,
	Right = 4,
	Bottom = 8,
	All = Left | Top | Right | Bottom
}
