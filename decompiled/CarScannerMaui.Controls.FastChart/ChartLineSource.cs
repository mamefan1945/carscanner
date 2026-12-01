using System.Collections.Generic;
using CarScannerMaui.Common;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Controls.FastChart;

public class ChartLineSource
{
	public enum YAxisType
	{
		Main,
		Additional
	}

	public IReadOnlyList<DoubleValueItem> Items { get; set; }

	public Color LineColor { get; set; } = Colors.Blue;

	public YAxisType YAxis { get; set; }
}
