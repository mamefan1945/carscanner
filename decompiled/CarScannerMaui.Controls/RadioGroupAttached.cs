using Microsoft.Maui.Controls;

namespace CarScannerMaui.Controls;

public static class RadioGroupAttached
{
	public static readonly BindableProperty RadioGroupValueProperty = BindableProperty.CreateAttached("RadioGroupValue", typeof(object), typeof(RadioGroupAttached), null, BindingMode.TwoWay);

	public static object? GetRadioGroupValue(BindableObject view)
	{
		return view.GetValue(RadioGroupValueProperty);
	}

	public static void SetRadioGroupValue(BindableObject view, object? value)
	{
		view.SetValue(RadioGroupValueProperty, value);
	}

	public static bool HasRadioGroupValue(BindableObject view)
	{
		return view.IsSet(RadioGroupValueProperty);
	}
}
