using Microsoft.Maui.Controls;

namespace CarScannerMaui.Common.XAMLConverters;

public class EnumMapping : BindableObject
{
	public static readonly BindableProperty FromProperty = BindableProperty.Create("From", typeof(object), typeof(EnumMapping));

	public static readonly BindableProperty ToProperty = BindableProperty.Create("To", typeof(string), typeof(EnumMapping));

	public object From
	{
		get
		{
			return GetValue(FromProperty);
		}
		set
		{
			SetValue(FromProperty, value);
		}
	}

	public string To
	{
		get
		{
			return (string)GetValue(ToProperty);
		}
		set
		{
			SetValue(ToProperty, value);
		}
	}
}
