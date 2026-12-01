using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;

namespace CarScannerMaui.Controls;

public class UniformGridLayoutManager : ILayoutManager
{
	private readonly UniformGridLayout _layout;

	public UniformGridLayoutManager(UniformGridLayout layout)
	{
		_layout = layout;
	}

	public Size Measure(double widthConstraint, double heightConstraint)
	{
		int num = Math.Max(1, _layout.Columns);
		double num2 = _layout.HorizontalSpacing * (double)(num - 1);
		double widthConstraint2 = (widthConstraint - num2) / (double)num;
		List<double> list = new List<double>();
		double num3 = 0.0;
		int num4 = 0;
		foreach (IView item in _layout.Children.Where((IView view) => view.Visibility == Visibility.Visible))
		{
			num3 = Math.Max(num3, item.Measure(widthConstraint2, heightConstraint).Height);
			num4++;
			if (num4 == num)
			{
				list.Add(num3);
				num4 = 0;
				num3 = 0.0;
			}
		}
		if (num4 != 0)
		{
			list.Add(num3);
		}
		double height = list.Sum() + (double)(list.Count - 1) * _layout.VerticalSpacing;
		return new Size(widthConstraint, height);
	}

	public Size ArrangeChildren(Rect bounds)
	{
		int num = Math.Max(1, _layout.Columns);
		double horizontalSpacing = _layout.HorizontalSpacing;
		double num2 = horizontalSpacing * (double)(num - 1);
		double num3 = (bounds.Width - num2) / (double)num;
		double num4 = bounds.X;
		double num5 = bounds.Y;
		int num6 = 0;
		int num7 = 0;
		List<IView> list = _layout.Children.Where((IView view) => view.Visibility == Visibility.Visible).ToList();
		List<double> list2 = new List<double>();
		double num8 = 0.0;
		foreach (IView item in list)
		{
			num8 = Math.Max(num8, item.DesiredSize.Height);
			num6++;
			if (num6 == num)
			{
				list2.Add(num8);
				num6 = 0;
				num8 = 0.0;
			}
		}
		if (num6 != 0)
		{
			list2.Add(num8);
		}
		num6 = 0;
		num5 = bounds.Y;
		num7 = 0;
		foreach (IView item2 in list)
		{
			int index = num7 / num;
			double num9 = list2[index];
			double num10 = num4 + (double)num6 * (num3 + horizontalSpacing);
			double num11 = num5;
			double height = item2.DesiredSize.Height;
			if (!_layout.AlignTop)
			{
				num11 = num5 + (num9 - height) / 2.0;
			}
			item2.Arrange(new Rect(num10, num11, num3, height));
			num6++;
			if (num6 == num)
			{
				num6 = 0;
				num5 += num9 + _layout.VerticalSpacing;
			}
			num7++;
		}
		double height2 = list2.Sum() + (double)(list2.Count - 1) * _layout.VerticalSpacing;
		return new Size(bounds.Width, height2);
	}
}
