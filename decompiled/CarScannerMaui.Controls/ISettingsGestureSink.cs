using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls;

public interface ISettingsGestureSink
{
	bool IgnoreInteractiveChildren { get; }

	void OnNativeGestureAttached();

	void OnNativeGestureDetached();

	void OnNativePointerPressed(Point point);

	void OnNativePointerMoved(Point point);

	void OnNativePointerReleased(Point point);

	void OnNativePointerCanceled();
}
