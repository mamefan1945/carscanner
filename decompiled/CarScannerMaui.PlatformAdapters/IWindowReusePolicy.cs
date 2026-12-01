using Microsoft.Maui.Controls;

namespace CarScannerMaui.PlatformAdapters;

public interface IWindowReusePolicy
{
	bool CanReuse(Window window);
}
