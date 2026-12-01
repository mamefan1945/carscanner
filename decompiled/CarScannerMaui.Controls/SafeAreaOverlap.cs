namespace CarScannerMaui.Controls;

public readonly record struct SafeAreaOverlap(double Left, double Top, double Right, double Bottom)
{
	public static SafeAreaOverlap Zero => new SafeAreaOverlap(0.0, 0.0, 0.0, 0.0);
}
