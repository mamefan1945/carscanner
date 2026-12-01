using System;
using System.ComponentModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Layouts;

namespace CarScannerMaui.Controls;

public class UniformGridLayout : Layout
{
	public static readonly BindableProperty ColumnsProperty = BindableProperty.Create("Columns", typeof(int), typeof(UniformGridLayout), 1, BindingMode.OneWay, null, OnLayoutPropertyChanged);

	public static readonly BindableProperty HorizontalSpacingProperty = BindableProperty.Create("HorizontalSpacing", typeof(double), typeof(UniformGridLayout), 0.0, BindingMode.OneWay, null, OnLayoutPropertyChanged);

	public static readonly BindableProperty VerticalSpacingProperty = BindableProperty.Create("VerticalSpacing", typeof(double), typeof(UniformGridLayout), 0.0, BindingMode.OneWay, null, OnLayoutPropertyChanged);

	public static readonly BindableProperty AlignTopProperty = BindableProperty.Create("AlignTop", typeof(bool), typeof(UniformGridLayout), true, BindingMode.OneWay, null, OnLayoutPropertyChanged);

	public int Columns
	{
		get
		{
			return (int)GetValue(ColumnsProperty);
		}
		set
		{
			SetValue(ColumnsProperty, value);
		}
	}

	public double HorizontalSpacing
	{
		get
		{
			return (double)GetValue(HorizontalSpacingProperty);
		}
		set
		{
			SetValue(HorizontalSpacingProperty, value);
		}
	}

	public double VerticalSpacing
	{
		get
		{
			return (double)GetValue(VerticalSpacingProperty);
		}
		set
		{
			SetValue(VerticalSpacingProperty, value);
		}
	}

	public bool AlignTop
	{
		get
		{
			return (bool)GetValue(AlignTopProperty);
		}
		set
		{
			SetValue(AlignTopProperty, value);
		}
	}

	private static void OnLayoutPropertyChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (bindable is UniformGridLayout uniformGridLayout)
		{
			uniformGridLayout.InvalidateMeasure();
		}
	}

	protected override ILayoutManager CreateLayoutManager()
	{
		return new UniformGridLayoutManager(this);
	}

	public UniformGridLayout()
	{
		SizeChanged += UniformGridLayout_SizeChanged;
	}

	private void UniformGridLayout_SizeChanged(object? sender, EventArgs e)
	{
		InvalidateMeasure();
	}

	protected override void OnChildAdded(Element child)
	{
		base.OnChildAdded(child);
		if (child is View view)
		{
			view.PropertyChanged += OnChildPropertyChanged;
		}
	}

	protected override void OnChildRemoved(Element child, int oldLogicalIndex)
	{
		base.OnChildRemoved(child, oldLogicalIndex);
		if (child is View view)
		{
			view.PropertyChanged -= OnChildPropertyChanged;
		}
	}

	private void OnChildPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible")
		{
			InvalidateMeasure();
		}
	}
}
