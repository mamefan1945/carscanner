using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;

namespace CarScannerMaui.UserControls;

public class SquareLayout : Layout
{
	private class SquareLayoutManager : LayoutManager
	{
		private readonly SquareLayout _layout;

		public SquareLayoutManager(SquareLayout layout)
			: base(layout)
		{
			_layout = layout;
		}

		public override Size Measure(double widthConstraint, double heightConstraint)
		{
			double num = 0.0;
			double num2 = 0.0;
			foreach (IView child in _layout.Children)
			{
				if (child is View { IsVisible: not false } view)
				{
					Size size = view.Measure(widthConstraint, heightConstraint);
					num = Math.Max(num, size.Width);
					num2 = Math.Max(num2, size.Height);
				}
			}
			return new Size(num, num2);
		}

		public override Size ArrangeChildren(Rect bounds)
		{
			foreach (IView child in _layout.Children)
			{
				if (child is View { IsVisible: not false } view)
				{
					bool isSquare = GetIsSquare(view);
					Rect bounds2 = bounds;
					if (isSquare)
					{
						double num = Math.Min(bounds.Width, bounds.Height);
						double num2 = (bounds.Width - num) / 2.0;
						double num3 = (bounds.Height - num) / 2.0;
						bounds2 = new Rect(bounds.X + num2, bounds.Y + num3, num, num);
					}
					view.Arrange(bounds2);
				}
			}
			return bounds.Size;
		}
	}

	public static readonly BindableProperty IsSquareProperty = BindableProperty.CreateAttached("IsSquare", typeof(bool), typeof(SquareLayout), true);

	public static bool GetIsSquare(BindableObject view)
	{
		return (bool)view.GetValue(IsSquareProperty);
	}

	public static void SetIsSquare(BindableObject view, bool value)
	{
		view.SetValue(IsSquareProperty, value);
	}

	protected override ILayoutManager CreateLayoutManager()
	{
		return new SquareLayoutManager(this);
	}
}
