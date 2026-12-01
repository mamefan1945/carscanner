using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace Xamarin.Forms.Essentials.Controls;

public class GradientLayer : ContentView
{
	public static BindableProperty GradientColorsProperty = BindableProperty.Create("GradientColors", typeof(ObservableCollection<GradientColor>), typeof(GradientLayer), new ObservableCollection<GradientColor>(), BindingMode.TwoWay);

	public static BindableProperty StartPointProperty = BindableProperty.Create("StartPoint", typeof(Point), typeof(GradientLayer), new Point(0.0, 0.0), BindingMode.TwoWay);

	public static BindableProperty EndPointProperty = BindableProperty.Create("EndPoint", typeof(Point), typeof(GradientLayer), new Point(0.0, 0.0), BindingMode.TwoWay);

	public Point StartPoint
	{
		get
		{
			return (Point)GetValue(StartPointProperty);
		}
		set
		{
			SetValue(StartPointProperty, value);
		}
	}

	public Point EndPoint
	{
		get
		{
			return (Point)GetValue(EndPointProperty);
		}
		set
		{
			SetValue(EndPointProperty, value);
		}
	}

	public ObservableCollection<GradientColor> GradientColors
	{
		get
		{
			return (ObservableCollection<GradientColor>)GetValue(GradientColorsProperty);
		}
		set
		{
			SetValue(GradientColorsProperty, value);
		}
	}
}
