using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard.Models;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.Views.Maui;
using ZLinq;

namespace CarScannerMaui.Controls.FastChart;

public class FastLineChartDrawable : IDisposable
{
	internal class PreparedChartData
	{
		public double MinX;

		public double MaxX;

		public double MinYLeft;

		public double MaxYLeft;

		public double MinYRight;

		public double MaxYRight;

		public double CustomStepYLeft;

		public double CustomStepYRight;

		public List<SeriesScreenPoints> Series { get; set; }

		public List<float> XGridLines { get; set; }

		public List<LabelInfo> XLabels { get; set; }

		public LinkedList<LabelInfo> YLabelsLeft { get; set; }

		public LinkedList<LabelInfo> YLabelsRight { get; set; }

		public LinkedList<float> YGridLinesLeft { get; set; }

		public LinkedList<float> YGridLinesRight { get; set; }

		public bool UsedInDraw { get; internal set; }

		public SKColor XAxis_GridLineColor { get; set; }

		public SKColor MainYAxis_GridLineColor { get; internal set; }

		public SKColor AdditionalYAxis_GridLineColor { get; internal set; }

		public float XAxis_GridLineThickness { get; internal set; }

		public float MainYAxis_GridLineThickness { get; internal set; }

		public float AdditionalYAxis_GridLineThickness { get; internal set; }
	}

	internal class SeriesScreenPoints
	{
		public Color LineColor;

		public ChartLineSource.YAxisType YAxis;

		public List<PointF> Points;

		public List<bool> Breaks;
	}

	internal readonly struct LabelInfo(PointF pos, string text)
	{
		public readonly PointF PositionNorm = pos;

		public readonly string Text = text;
	}

	private const float LINE_HEIGHT_K = 3.5f;

	internal PreparedChartData _data;

	private bool _disposed;

	private double LastCustomStepYLeft = double.NaN;

	private double LastCustomStepYRight = double.NaN;

	private static double[] nice = new double[28]
	{
		0.0001, 0.0005, 0.001, 0.002, 0.005, 0.01, 0.02, 0.05, 0.1, 0.2,
		0.5, 1.0, 2.0, 5.0, 10.0, 20.0, 25.0, 50.0, 100.0, 200.0,
		500.0, 1000.0, 2000.0, 5000.0, 10000.0, 50000.0, 100000.0, 500000.0
	};

	private static readonly string[] FixedFormats = new string[9] { "F0", "F1", "F2", "F3", "F4", "F5", "F6", "F7", "F8" };

	private readonly object lock_object = new object();

	private float _lastWidth = float.NaN;

	private float _lastHeight = float.NaN;

	private float _lastLeftPadding = 50f;

	private float _lastRightPadding = 40f;

	private float _lastTopPadding = 15f;

	private float _lastBottomPadding = 25f;

	private SKPaint paint = new SKPaint();

	private readonly SKFont skFont = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private SKPaint fillPaint = new SKPaint
	{
		Style = SKPaintStyle.Fill,
		IsAntialias = true
	};

	private SKPaint outlinePaint = new SKPaint
	{
		Style = SKPaintStyle.Stroke,
		IsAntialias = true
	};

	private SKPaint paint_CalculateYAxisPadding = new SKPaint
	{
		IsAntialias = true
	};

	public IList<ChartLineSource> Lines { get; set; }

	public ChartItemTypes ChartType { get; set; }

	public double? DisplayedTimeRangeSeconds { get; set; }

	public FastLineChartYAxis MainYAxis { get; set; }

	public FastLineChartYAxis AdditionalYAxis { get; set; }

	public FastLineChartXAxis XAxis { get; set; }

	public double TopPadding { get; set; }

	public double BottomPadding { get; set; }

	public bool ShowUnitsOnYAxes { get; set; } = true;

	public float ChartLineWidth { get; set; } = 2f;

	public event Action OnPrepared;

	internal void InvalidateYAxisCache()
	{
		LastCustomStepYLeft = double.NaN;
		LastCustomStepYRight = double.NaN;
	}

	public void PrepareChartData()
	{
		if (_disposed)
		{
			return;
		}
		if (Lines == null || Lines.Count == 0 || MainYAxis == null || XAxis == null)
		{
			ClearPreparedData();
			return;
		}
		List<ChartLineSource> list = ListPool<ChartLineSource>.Rent();
		try
		{
			foreach (ChartLineSource line in Lines)
			{
				if (line != null)
				{
					ChartLineSource chartLineSource = new ChartLineSource
					{
						LineColor = line.LineColor,
						YAxis = line.YAxis
					};
					if (line.Items is ObservableRingBuffer<DoubleValueItem> observableRingBuffer)
					{
						chartLineSource.Items = observableRingBuffer.ToListFromPool();
					}
					else if (line.Items != null)
					{
						chartLineSource.Items = line.Items.ToList();
					}
					list.Add(chartLineSource);
				}
			}
			List<ChartLineSource> linesSnapshot = list;
			list = null;
			PrepareChartDataFromSnapshot(linesSnapshot);
		}
		finally
		{
			ReturnLinesSnapshot(list);
		}
	}

	private static void ReturnLinesSnapshot(List<ChartLineSource> snapshot)
	{
		if (snapshot == null)
		{
			return;
		}
		foreach (ChartLineSource item in snapshot)
		{
			if (item?.Items is List<DoubleValueItem> list)
			{
				ListPool<DoubleValueItem>.Return(list);
			}
			if (item != null)
			{
				item.Items = null;
			}
		}
		ListPool<ChartLineSource>.Return(snapshot);
	}

	private static void ReturnSeries(List<SeriesScreenPoints> series)
	{
		if (series == null)
		{
			return;
		}
		foreach (SeriesScreenPoints item in series)
		{
			if (item?.Points != null)
			{
				ListPool<PointF>.Return(item.Points);
				item.Points = null;
			}
			if (item?.Breaks != null)
			{
				ListPool<bool>.Return(item.Breaks);
				item.Breaks = null;
			}
		}
		ListPool<SeriesScreenPoints>.Return(series);
	}

	private bool PrepareChartDataFromSnapshot(List<ChartLineSource>? linesSnapshot)
	{
		List<SeriesScreenPoints> list = null;
		List<float> gridLines = null;
		List<LabelInfo> xLabels = null;
		LinkedList<LabelInfo> linkedList = null;
		LinkedList<LabelInfo> linkedList2 = null;
		LinkedList<float> linkedList3 = null;
		LinkedList<float> linkedList4 = null;
		try
		{
			int num = 0;
			for (int num2 = 0; num2 < linesSnapshot.Count; num2++)
			{
				num += linesSnapshot[num2].Items?.Count ?? 0;
			}
			int num3 = 0;
			double num4 = double.PositiveInfinity;
			double num5 = double.NegativeInfinity;
			try
			{
				foreach (ChartLineSource item in linesSnapshot)
				{
					IReadOnlyList<DoubleValueItem> items = item.Items;
					if (items == null || items.Count == 0)
					{
						continue;
					}
					num3 += items.Count;
					for (int num6 = 0; num6 < items.Count; num6++)
					{
						double secondsAdded = items[num6].SecondsAdded;
						if (secondsAdded < num4)
						{
							num4 = secondsAdded;
						}
						if (secondsAdded > num5)
						{
							num5 = secondsAdded;
						}
					}
				}
			}
			catch
			{
				return false;
			}
			if (num3 == 0 || !double.IsFinite(num4) || !double.IsFinite(num5))
			{
				lock (lock_object)
				{
					PreparedChartData data = _data;
					_data = null;
					if (data != null)
					{
						FreePreparedChartData(data);
					}
				}
				OnPrepared?.Invoke();
				return false;
			}
			float num7 = _lastWidth - _lastLeftPadding - _lastRightPadding;
			int bucketCount = ((float.IsFinite(num7) && !(num7 <= 0f)) ? ((int)Math.Max(64f, Math.Min(num7, 2000f))) : Math.Clamp((num3 > 0) ? num3 : 300, 64, 1200));
			if (DisplayedTimeRangeSeconds.HasValue)
			{
				num4 = Math.Max(num5 - DisplayedTimeRangeSeconds.Value, num4);
			}
			double num8 = double.PositiveInfinity;
			double num9 = double.NegativeInfinity;
			double num10 = double.PositiveInfinity;
			double num11 = double.NegativeInfinity;
			bool flag = false;
			bool flag2 = false;
			for (int num12 = 0; num12 < linesSnapshot.Count; num12++)
			{
				ChartLineSource chartLineSource = linesSnapshot[num12];
				IReadOnlyList<DoubleValueItem> items2 = chartLineSource.Items;
				if (items2 == null || items2.Count == 0)
				{
					continue;
				}
				int count = items2.Count;
				bool flag3 = chartLineSource.YAxis == ChartLineSource.YAxisType.Main;
				for (int num13 = 0; num13 < count; num13++)
				{
					DoubleValueItem doubleValueItem = items2[num13];
					double secondsAdded2 = doubleValueItem.SecondsAdded;
					if (secondsAdded2 < num4 - 1E-09 || secondsAdded2 > num5 + 1E-09)
					{
						continue;
					}
					double value = doubleValueItem.Value;
					if (!double.IsFinite(value))
					{
						continue;
					}
					if (flag3)
					{
						if (!flag)
						{
							num8 = value;
							num9 = value;
							flag = true;
							continue;
						}
						if (value < num8)
						{
							num8 = value;
						}
						if (value > num9)
						{
							num9 = value;
						}
					}
					else if (!flag2)
					{
						num10 = value;
						num11 = value;
						flag2 = true;
					}
					else
					{
						if (value < num10)
						{
							num10 = value;
						}
						if (value > num11)
						{
							num11 = value;
						}
					}
				}
			}
			double min;
			if (double.IsFinite(MainYAxis.ManualMin))
			{
				min = MainYAxis.ManualMin;
			}
			else
			{
				min = (flag ? num8 : 0.0);
			}
			double max;
			if (double.IsFinite(MainYAxis.ManualMax))
			{
				max = MainYAxis.ManualMax;
			}
			else
			{
				max = (flag ? num9 : 1.0);
			}
			double min2;
			if (AdditionalYAxis == null || !double.IsFinite(AdditionalYAxis.ManualMin))
			{
				min2 = (flag2 ? num10 : 0.0);
			}
			else
			{
				min2 = AdditionalYAxis.ManualMin;
			}
			double max2;
			if (AdditionalYAxis == null || !double.IsFinite(AdditionalYAxis.ManualMax))
			{
				max2 = (flag2 ? num11 : 1.0);
			}
			else
			{
				max2 = AdditionalYAxis.ManualMax;
			}
			FixZeroRange(ref min, ref max);
			if (AdditionalYAxis != null && AdditionalYAxis.IsVisible)
			{
				FixZeroRange(ref min2, ref max2);
			}
			list = ListPool<SeriesScreenPoints>.Rent();
			foreach (ChartLineSource item2 in linesSnapshot)
			{
				PrepareLine(num4, num5, bucketCount, min, max, min2, max2, list, item2);
				if (item2.Items is List<DoubleValueItem> list2)
				{
					ListPool<DoubleValueItem>.Return(list2);
				}
				item2.Items = null;
			}
			ReturnLinesSnapshot(linesSnapshot);
			linesSnapshot = null;
			if (!PrepareXaxis(num4, num5, out gridLines, out xLabels, out float height))
			{
				return false;
			}
			_ = _lastLeftPadding;
			_ = _lastRightPadding;
			float lastTopPadding = _lastTopPadding;
			float lastBottomPadding = _lastBottomPadding;
			linkedList = LinkedListPool<LabelInfo>.Rent();
			linkedList3 = LinkedListPool<float>.Rent();
			if (_data != null && _data.YLabelsLeft != null && _data.MinYLeft == min && _data.MaxYLeft == max && _data.CustomStepYLeft == LastCustomStepYLeft)
			{
				foreach (LabelInfo item3 in _data.YLabelsLeft)
				{
					linkedList.AddLast(item3);
				}
				foreach (float item4 in _data.YGridLinesLeft)
				{
					linkedList3.AddLast(item4);
				}
			}
			else
			{
				PrepareYLeft(linkedList, linkedList3, min, max, height, lastTopPadding, lastBottomPadding);
			}
			linkedList2 = LinkedListPool<LabelInfo>.Rent();
			linkedList4 = LinkedListPool<float>.Rent();
			if (_data != null && _data.YLabelsRight != null && _data.MinYRight == min2 && _data.MaxYRight == max2 && _data.CustomStepYRight == LastCustomStepYRight)
			{
				foreach (LabelInfo item5 in _data.YLabelsRight)
				{
					linkedList2.AddLast(item5);
				}
				foreach (float item6 in _data.YGridLinesRight)
				{
					linkedList4.AddLast(item6);
				}
			}
			else
			{
				PrepareYRight(linkedList2, linkedList4, min2, max2, height, lastTopPadding, lastBottomPadding);
			}
			PreparedChartData data2 = new PreparedChartData
			{
				UsedInDraw = false,
				MinX = num4,
				MaxX = num5,
				MinYLeft = min,
				MaxYLeft = max,
				MinYRight = min2,
				MaxYRight = max2,
				Series = list,
				XGridLines = gridLines,
				XLabels = xLabels,
				YLabelsLeft = linkedList,
				YLabelsRight = linkedList2,
				YGridLinesLeft = linkedList3,
				YGridLinesRight = linkedList4,
				CustomStepYLeft = LastCustomStepYLeft,
				CustomStepYRight = LastCustomStepYRight,
				XAxis_GridLineColor = (XAxis?.GridLineColor.ToSKColor() ?? Colors.LightGray.ToSKColor()),
				XAxis_GridLineThickness = ((XAxis == null) ? 1f : ((float)XAxis.GridLineThickness)),
				MainYAxis_GridLineColor = ((MainYAxis != null) ? MainYAxis.GridLineColor.ToSKColor() : Colors.LightGray.ToSKColor()),
				MainYAxis_GridLineThickness = ((MainYAxis == null) ? 1f : ((float)MainYAxis.GridLineThickness)),
				AdditionalYAxis_GridLineColor = ((AdditionalYAxis != null) ? AdditionalYAxis.GridLineColor.ToSKColor() : Colors.LightGray.ToSKColor()),
				AdditionalYAxis_GridLineThickness = ((AdditionalYAxis == null) ? 1f : ((float)AdditionalYAxis.GridLineThickness))
			};
			lock (lock_object)
			{
				PreparedChartData data3 = _data;
				_data = data2;
				list = null;
				gridLines = null;
				xLabels = null;
				linkedList = null;
				linkedList3 = null;
				linkedList2 = null;
				linkedList4 = null;
				if (data3 != null)
				{
					FreePreparedChartData(data3);
				}
			}
			OnPrepared?.Invoke();
			return true;
		}
		finally
		{
			ReturnLinesSnapshot(linesSnapshot);
			ReturnSeries(list);
			ListPool<float>.Return(gridLines);
			ListPool<LabelInfo>.Return(xLabels);
			LinkedListPool<LabelInfo>.Return(linkedList);
			LinkedListPool<float>.Return(linkedList3);
			LinkedListPool<LabelInfo>.Return(linkedList2);
			LinkedListPool<float>.Return(linkedList4);
		}
	}

	private static void FixZeroRange(ref double min, ref double max)
	{
		if (!double.IsNaN(min) && !double.IsNaN(max) && !(max - min > 1E-09))
		{
			double num = (max + min) * 0.5;
			double num2 = Math.Max(Math.Abs(num) * 0.05, 1.0);
			min = num - num2;
			max = num + num2;
		}
	}

	private bool PrepareXaxis(double minX, double maxX, out List<float> gridLines, out List<LabelInfo> xLabels, out float height)
	{
		gridLines = ListPool<float>.Rent();
		xLabels = ListPool<LabelInfo>.Rent();
		height = _lastHeight;
		double num = maxX - minX;
		if (!double.IsFinite(num) || num < 0.0)
		{
			return false;
		}
		double num2 = CalculateXStep(num);
		double num3 = num2 * Math.Max(1.0, Math.Ceiling(num / (500.0 * num2)));
		if (!double.IsFinite(num3) || num3 <= 0.0)
		{
			return false;
		}
		double num4 = Math.Floor(minX / num3) * num3;
		for (int num5 = 0; num5 < 500 && num4 + (double)num5 * num3 <= maxX + 1E-06; num5++)
		{
			double num6 = num4 + (double)num5 * num3;
			float num7 = (float)((num6 - minX) / Math.Max(1E-09, maxX - minX));
			if (!(num7 < 0f) && !(num7 > 1f))
			{
				gridLines.Add(num7);
				xLabels.Add(new LabelInfo(new PointF(num7, 1f), TimeSpan.FromSeconds(num6).ToString(XAxis?.LabelFormat ?? "m\\:ss")));
			}
		}
		float lastWidth = _lastWidth;
		height = _lastHeight;
		if (float.IsNaN(lastWidth) || float.IsNaN(height) || lastWidth <= 0f || height <= 0f)
		{
			return false;
		}
		return true;
	}

	private void PrepareYRight(LinkedList<LabelInfo> yLabelsRight, LinkedList<float> yGridRight, double minYRight, double maxYRight, float height, float topPadding, float bottomPadding)
	{
		yLabelsRight.Clear();
		yGridRight.Clear();
		FastLineChartYAxis additionalYAxis = AdditionalYAxis;
		if (additionalYAxis == null || !additionalYAxis.IsVisible)
		{
			return;
		}
		double num = minYRight;
		double num2 = maxYRight;
		float num3 = height - topPadding - bottomPadding;
		float num4 = (float)AdditionalYAxis.LabelFontSize;
		float num5 = num4 * 1.2f;
		float num6 = num4 * 3.5f;
		int num7;
		double num8;
		if (double.IsFinite(AdditionalYAxis.ManualStep))
		{
			num7 = ((AdditionalYAxis.ManualStep > 0.0) ? 1 : 0);
			if (num7 != 0)
			{
				num8 = AdditionalYAxis.ManualStep;
				goto IL_00f9;
			}
		}
		else
		{
			num7 = 0;
		}
		double rawStep = (num2 - num) / (double)Math.Max(1, 49);
		num8 = nice.AsValueEnumerable().FirstOrDefault((double num22) => rawStep <= num22, double.MaxValue);
		int num9 = (int)Math.Floor((num2 - num) / num8) + 1;
		if (num9 > 50)
		{
			num8 *= Math.Ceiling((double)num9 / 50.0);
		}
		goto IL_00f9;
		IL_00f9:
		LastCustomStepYRight = num8;
		string text = ResolveYAxisLabelFormat(AdditionalYAxis.LabelFormat, num, num2, num8);
		_ = string.Empty;
		float num10 = float.NegativeInfinity;
		string text2 = string.Empty;
		int num11 = 0;
		if (num7 != 0)
		{
			double num12 = num;
			while (num12 <= num2 + 1E-09 && num11 < 100)
			{
				double num13 = Math.Round(num12, 12);
				float num14 = 1f - (float)((num13 - num) / Math.Max(1E-09, num2 - num));
				float num15 = topPadding + num14 * num3;
				yGridRight.AddLast(num14);
				string text3 = num13.ToString(text, CultureInfo.InvariantCulture);
				if (text3 != text2 && Math.Abs(num15 - num10) >= num6)
				{
					yLabelsRight.AddLast(new LabelInfo(new PointF(0f, num14), text3));
					text2 = text3;
					num10 = num15;
					if (yLabelsRight.Count >= 50)
					{
						break;
					}
				}
				num12 += num8;
				num11++;
			}
		}
		else
		{
			double num16 = num2;
			while (num16 >= num - 1E-09 && num11 < 100)
			{
				float num17 = 1f - (float)((num16 - num) / Math.Max(1E-09, num2 - num));
				float num18 = topPadding + num17 * num3;
				yGridRight.AddLast(num17);
				string text4 = num16.ToString(text, CultureInfo.InvariantCulture);
				if (text4 != text2 && Math.Abs(num18 - num10) >= num6)
				{
					yLabelsRight.AddLast(new LabelInfo(new PointF(0f, num17), text4));
					text2 = text4;
					num10 = num18;
					if (yLabelsRight.Count >= 50)
					{
						break;
					}
				}
				num16 -= num8;
				num11++;
			}
		}
		string text5 = num2.ToString(text, CultureInfo.InvariantCulture);
		string text6 = num.ToString(text, CultureInfo.InvariantCulture);
		if (num2 != num && text5 == text6)
		{
			int num19 = 1;
			while (text5 == text6)
			{
				string text7 = "F" + num19;
				text5 = num2.ToString(text7, CultureInfo.InvariantCulture);
				text6 = num.ToString(text7, CultureInfo.InvariantCulture);
				num19++;
				if (num19 > 6)
				{
					break;
				}
			}
		}
		while (yLabelsRight.Count > 0 && Enumerable.First(yLabelsRight).Text == text5)
		{
			yLabelsRight.RemoveFirst();
		}
		if (yLabelsRight.Count > 0 && Math.Abs(topPadding + 0f * num3 - num10) < num5)
		{
			yLabelsRight.RemoveLast();
		}
		if (yLabelsRight.Count > 0 && yLabelsRight.Last.Value.Text != text5)
		{
			yLabelsRight.AddLast(new LabelInfo(new PointF(0f, 0f), text5));
		}
		while (yLabelsRight.Count > 1 && Enumerable.Last(yLabelsRight).Text == text6)
		{
			yLabelsRight.RemoveLast();
		}
		if (yLabelsRight.Count > 0)
		{
			float num20 = yLabelsRight.Last.Value.PositionNorm.Y;
			float num21 = 1f;
			num10 = topPadding + num20 * num3;
			if (Math.Abs(topPadding + num21 * num3 - num10) < num5)
			{
				yLabelsRight.RemoveLast();
			}
		}
	}

	private static string ResolveYAxisLabelFormat(string? configuredFormat, double minY, double maxY, double step)
	{
		string text = (string.IsNullOrWhiteSpace(configuredFormat) ? "0.##" : configuredFormat);
		if (!double.IsFinite(step) || step <= 0.0)
		{
			return text;
		}
		if (!double.IsFinite(minY) || !double.IsFinite(maxY))
		{
			return text;
		}
		int num = TryGetFixedDecimalPlaces(text);
		if (num < 0)
		{
			return text;
		}
		int requiredDecimalsForStep = GetRequiredDecimalsForStep(step, 8);
		if (num >= requiredDecimalsForStep)
		{
			return text;
		}
		return GetFixedFormat(requiredDecimalsForStep);
	}

	private static int GetRequiredDecimalsForStep(double step, int maxDecimals)
	{
		step = Math.Abs(step);
		if (!double.IsFinite(step) || step <= 0.0)
		{
			return 0;
		}
		double num = 1.0;
		for (int num2 = 0; num2 <= maxDecimals; num2++)
		{
			double num3 = step * num;
			double num4 = Math.Round(num3);
			if (Math.Abs(num3 - num4) < 1E-09)
			{
				return num2;
			}
			num *= 10.0;
		}
		return maxDecimals;
	}

	private static int TryGetFixedDecimalPlaces(string format)
	{
		if (string.IsNullOrEmpty(format))
		{
			return -1;
		}
		char c2 = format[0];
		if ((c2 == 'F' || c2 == 'f') && format.Length > 1)
		{
			int num = 0;
			for (int num2 = 1; num2 < format.Length; num2++)
			{
				char c3 = format[num2];
				if (c3 < '0' || c3 > '9')
				{
					return -1;
				}
				num = num * 10 + (c3 - 48);
				if (num > 99)
				{
					return -1;
				}
			}
			return num;
		}
		int num3 = format.IndexOf('.');
		if (num3 < 0)
		{
			return 0;
		}
		int num4 = 0;
		for (int num5 = num3 + 1; num5 < format.Length; num5++)
		{
			char c4 = format[num5];
			if (c4 == '0')
			{
				num4++;
				continue;
			}
			_ = 35;
			return -1;
		}
		return num4;
	}

	private static string GetFixedFormat(int decimals)
	{
		if (decimals < 0)
		{
			decimals = 0;
		}
		if (decimals >= FixedFormats.Length)
		{
			decimals = FixedFormats.Length - 1;
		}
		return FixedFormats[decimals];
	}

	private void PrepareYLeft(LinkedList<LabelInfo> yLabelsLeft, LinkedList<float> yGridLeft, double minYLeft, double maxYLeft, float height, float topPadding, float bottomPadding)
	{
		yLabelsLeft.Clear();
		yGridLeft.Clear();
		double num = minYLeft;
		double num2 = maxYLeft;
		float num3 = height - topPadding - bottomPadding;
		float num4 = (float)MainYAxis.LabelFontSize;
		float num5 = num4 * 1.2f;
		float num6 = num4 * 3.5f;
		bool flag = double.IsFinite(MainYAxis.ManualStep) && MainYAxis.ManualStep > 0.0;
		double num7;
		if (flag)
		{
			num7 = MainYAxis.ManualStep;
		}
		else
		{
			double rawStep = (num2 - num) / (double)Math.Max(1, 49);
			num7 = nice.AsValueEnumerable().FirstOrDefault((double num18) => rawStep <= num18, double.MaxValue);
			int num8 = (int)Math.Floor((num2 - num) / num7) + 1;
			if (num8 > 50)
			{
				num7 *= Math.Ceiling((double)num8 / 50.0);
			}
		}
		LastCustomStepYLeft = num7;
		string text = ResolveYAxisLabelFormat(MainYAxis.LabelFormat, num, num2, num7);
		_ = string.Empty;
		float num9 = float.NegativeInfinity;
		string text2 = string.Empty;
		int num10 = 0;
		double num11 = (flag ? num : (Math.Ceiling(num / num7) * num7));
		while (num11 <= num2 + 1E-09 && num10 < 100)
		{
			double num12 = (flag ? Math.Round(num11, 12) : num11);
			float num13 = 1f - (float)((num12 - num) / Math.Max(1E-09, num2 - num));
			float num14 = topPadding + num13 * num3;
			yGridLeft.AddLast(num13);
			string text3 = num12.ToString(text, CultureInfo.InvariantCulture);
			if (text3 != text2 && Math.Abs(num14 - num9) >= num6)
			{
				yLabelsLeft.AddLast(new LabelInfo(new PointF(0f, num13), text3));
				text2 = text3;
				num9 = num14;
				if (yLabelsLeft.Count >= 50)
				{
					break;
				}
			}
			num11 += num7;
			num10++;
		}
		string text4 = num2.ToString(text, CultureInfo.InvariantCulture);
		string text5 = num.ToString(text, CultureInfo.InvariantCulture);
		if (num2 != num && text4 == text5)
		{
			int num15 = 1;
			while (text4 == text5)
			{
				string text6 = "F" + num15;
				text4 = num2.ToString(text6, CultureInfo.InvariantCulture);
				text5 = num.ToString(text6, CultureInfo.InvariantCulture);
				num15++;
				if (num15 > 6)
				{
					break;
				}
			}
		}
		while (yLabelsLeft.Count > 0 && Enumerable.First(yLabelsLeft).Text == text4)
		{
			yLabelsLeft.RemoveFirst();
		}
		if (yLabelsLeft.Count > 0 && Math.Abs(topPadding + 0f * num3 - num9) < num5)
		{
			yLabelsLeft.RemoveLast();
		}
		if (yLabelsLeft.Count > 0 && yLabelsLeft.Last.Value.Text != text4)
		{
			yLabelsLeft.AddLast(new LabelInfo(new PointF(0f, 0f), text4));
		}
		while (yLabelsLeft.Count > 1 && Enumerable.Last(yLabelsLeft).Text == text5)
		{
			yLabelsLeft.RemoveLast();
		}
		if (yLabelsLeft.Count > 0)
		{
			float num16 = yLabelsLeft.Last.Value.PositionNorm.Y;
			float num17 = 1f;
			num9 = topPadding + num16 * num3;
			if (Math.Abs(topPadding + num17 * num3 - num9) < num5)
			{
				yLabelsLeft.RemoveLast();
			}
		}
	}

	private static bool PrepareLine(double minX, double maxX, int bucketCount, double minYLeft, double maxYLeft, double minYRight, double maxYRight, List<SeriesScreenPoints> seriesScreenPoints, ChartLineSource line)
	{
		IReadOnlyList<DoubleValueItem> items = line.Items;
		if (items == null || items.Count == 0)
		{
			return false;
		}
		int count = items.Count;
		int num = -1;
		for (int num2 = 0; num2 < count; num2++)
		{
			if (items[num2].SecondsAdded >= minX)
			{
				num = num2;
				break;
			}
		}
		if (num == -1)
		{
			num = count;
		}
		int num3 = Math.Max(0, num - 1);
		int num4;
		for (num4 = num; num4 < count && items[num4].SecondsAdded <= maxX; num4++)
		{
		}
		int num5 = Math.Min(count - 1, num4);
		if (num5 < num3)
		{
			return false;
		}
		int num6 = num5 - num3 + 1;
		if (num6 <= 0)
		{
			return false;
		}
		double yMin;
		double num7;
		if (line.YAxis == ChartLineSource.YAxisType.Main)
		{
			yMin = minYLeft;
			num7 = maxYLeft;
		}
		else
		{
			yMin = minYRight;
			num7 = maxYRight;
		}
		double xRange = Math.Max(1E-09, maxX - minX);
		double yRange = Math.Max(1E-09, num7 - yMin);
		if (num6 > bucketCount * 2)
		{
			double num8 = (maxX - minX) / (double)bucketCount;
			int num9 = num3;
			int num10 = 0;
			double num11 = minX + num8;
			List<PointF> list = ListPool<PointF>.Rent();
			List<bool> list2 = ListPool<bool>.Rent();
			try
			{
				while (num10 < bucketCount && num9 <= num5)
				{
					bool flag = false;
					DoubleValueItem item = default;
					DoubleValueItem item2 = default;
					double num12 = double.PositiveInfinity;
					double num13 = double.NegativeInfinity;
					for (; num9 <= num5 && items[num9].SecondsAdded <= num11; num9++)
					{
						DoubleValueItem doubleValueItem = items[num9];
						double value = doubleValueItem.Value;
						if (!double.IsFinite(value))
						{
							continue;
						}
						if (!flag)
						{
							item = doubleValueItem;
							item2 = doubleValueItem;
							num12 = value;
							num13 = value;
							flag = true;
							continue;
						}
						if (value < num12)
						{
							num12 = value;
							item = doubleValueItem;
						}
						if (value > num13)
						{
							num13 = value;
							item2 = doubleValueItem;
						}
					}
					if (flag)
					{
						AddPoint(item, list, list2);
						if (num13 != num12 || item2.SecondsAdded != item.SecondsAdded)
						{
							AddPoint(item2, list, list2);
						}
					}
					else
					{
						list.Add(new PointF(float.NaN, float.NaN));
						list2.Add(item: true);
					}
					num10++;
					num11 += num8;
				}
				seriesScreenPoints.Add(new SeriesScreenPoints
				{
					LineColor = line.LineColor,
					YAxis = line.YAxis,
					Points = list,
					Breaks = list2
				});
				list = null;
				list2 = null;
				return true;
			}
			finally
			{
				ListPool<PointF>.Return(list);
				ListPool<bool>.Return(list2);
			}
		}
		List<PointF> list3 = ListPool<PointF>.Rent();
		List<bool> list4 = ListPool<bool>.Rent();
		try
		{
			for (int num14 = num3; num14 <= num5; num14++)
			{
				DoubleValueItem item3 = items[num14];
				if (!double.IsFinite(item3.Value))
				{
					list4.Add(item: true);
					list3.Add(new PointF(float.NaN, float.NaN));
				}
				else
				{
					AddPoint(item3, list3, list4);
				}
			}
			seriesScreenPoints.Add(new SeriesScreenPoints
			{
				LineColor = line.LineColor,
				YAxis = line.YAxis,
				Points = list3,
				Breaks = list4
			});
			list3 = null;
			list4 = null;
			return true;
		}
		finally
		{
			ListPool<PointF>.Return(list3);
			ListPool<bool>.Return(list4);
		}
		void AddPoint(DoubleValueItem doubleValueItem2, List<PointF> targetPoints, List<bool> targetBreaks)
		{
			float num15 = (float)((doubleValueItem2.SecondsAdded - minX) / xRange);
			float value2 = (float)((doubleValueItem2.Value - yMin) / yRange);
			value2 = Math.Clamp(value2, 0f, 1f);
			targetPoints.Add(new PointF(num15, 1f - value2));
			targetBreaks.Add(item: false);
		}
	}

	private IEnumerable<SKPoint> CatmullRomSplineClamped(SKPoint p0, SKPoint p1, SKPoint p2, SKPoint p3, int segments, float minY, float maxY)
	{
		if (segments <= 0)
		{
			yield break;
		}
		float lo = Math.Min(minY, maxY);
		float hi = Math.Max(minY, maxY);
		for (int num = 0; num <= segments; num++)
		{
			float num2 = (float)num / (float)segments;
			float num3 = num2 * num2;
			float num4 = num3 * num2;
			float num5 = 0.5f * (2f * p1.X + (0f - p0.X + p2.X) * num2 + (2f * p0.X - 5f * p1.X + 4f * p2.X - p3.X) * num3 + (0f - p0.X + 3f * p1.X - 3f * p2.X + p3.X) * num4);
			float value = 0.5f * (2f * p1.Y + (0f - p0.Y + p2.Y) * num2 + (2f * p0.Y - 5f * p1.Y + 4f * p2.Y - p3.Y) * num3 + (0f - p0.Y + 3f * p1.Y - 3f * p2.Y + p3.Y) * num4);
			if (float.IsFinite(value))
			{
				value = Math.Clamp(value, lo, hi);
				yield return new SKPoint(num5, value);
			}
		}
	}

	public void Draw(SKPaintSurfaceEventArgs surfaceArgs, double chartWidth, double chartHeight)
	{
		if (_disposed || chartWidth <= 0.0 || chartHeight <= 0.0 || !double.IsFinite(chartWidth) || !double.IsFinite(chartHeight))
		{
			return;
		}
		SKCanvas canvas = surfaceArgs.Surface.Canvas;
		float num = surfaceArgs.Info.Width;
		float num2 = surfaceArgs.Info.Height;
		if (num <= 0f || num2 <= 0f || float.IsNaN(num) || float.IsNaN(num2))
		{
			return;
		}
		if (!num.Equals(_lastWidth))
		{
			_ = 1;
		}
		else
			_ = !num2.Equals(_lastHeight);
		canvas.Clear();
		_lastWidth = num;
		_lastHeight = num2;
		lock (lock_object)
		{
			PreparedChartData data = _data;
			if (data == null)
			{
				return;
			}
			float num3 = (float)surfaceArgs.Info.Width / (float)chartWidth;
			float num4 = (float)surfaceArgs.Info.Height / (float)chartHeight;
			canvas.Scale(num3, num4);
			num /= num3;
			num2 /= num4;
			if (ChartLineWidth * Math.Min(num3, num4) < 1f)
			{
				ChartLineWidth = 1f;
			}
			float num5 = (float)TopPadding;
			float num6 = (float)BottomPadding;
			float num7 = num6;
			FastLineChartXAxis xAxis = XAxis;
			num6 = num7 + (float)((xAxis != null) ? (xAxis.LabelFontSize * 1.1) : 11.0);
			float num8 = CalculateYAxisPadding(canvas, data?.YLabelsLeft, MainYAxis?.LabelFontSize ?? 11.0, MainYAxis?.IsVisible ?? false);
			float num9 = CalculateYAxisPadding(canvas, data?.YLabelsRight, AdditionalYAxis?.LabelFontSize ?? 11.0, AdditionalYAxis?.IsVisible ?? false);
			FastLineChartYAxis mainYAxis = MainYAxis;
			bool flag = mainYAxis != null && mainYAxis.IsVisible && (AdditionalYAxis?.IsVisible ?? false);
			bool flag2 = (ShowUnitsOnYAxes & flag) && !string.IsNullOrEmpty(MainYAxis?.Units);
			bool flag3 = (ShowUnitsOnYAxes & flag) && !string.IsNullOrEmpty(AdditionalYAxis?.Units);
			float num10 = (flag2 ? MeasureUnitsPadding(MainYAxis.Units, (float)MainYAxis.LabelFontSize) : 0f);
			float num11 = (flag3 ? MeasureUnitsPadding(AdditionalYAxis.Units, (float)AdditionalYAxis.LabelFontSize) : 0f);
			float num12 = num10 + num8;
			float num13 = num11 + num9;
			float num14 = num - num12 - num13;
			float num15 = num2 - num5 - num6;
			paint.Color = data.XAxis_GridLineColor;
			paint.StrokeWidth = data.XAxis_GridLineThickness;
			if (data.XAxis_GridLineThickness > 0f)
			{
				foreach (float xGridLine in data.XGridLines)
				{
					float num16 = num12 + xGridLine * num14;
					canvas.DrawLine(num16, num5, num16, num2 - num6, paint);
				}
				if (data.MainYAxis_GridLineThickness > 0f && data.YLabelsLeft != null)
				{
					paint.Color = data.MainYAxis_GridLineColor;
					paint.StrokeWidth = data.MainYAxis_GridLineThickness;
					foreach (LabelInfo item in data.YLabelsLeft)
					{
						float num17 = num5 + item.PositionNorm.Y * num15;
						canvas.DrawLine(num12, num17, num - num13, num17, paint);
					}
				}
				if (data.AdditionalYAxis_GridLineThickness > 0f && data.YLabelsRight != null)
				{
					paint.Color = data.AdditionalYAxis_GridLineColor;
					paint.StrokeWidth = data.AdditionalYAxis_GridLineThickness;
					foreach (LabelInfo item2 in data.YLabelsRight)
					{
						float num18 = num5 + item2.PositionNorm.Y * num15;
						canvas.DrawLine(num12, num18, num - num13, num18, paint);
					}
				}
			}
			if (data.YLabelsLeft != null)
			{
				float num19 = (float)(MainYAxis?.LabelFontSize ?? 11.0);
				skFont.Size = num19;
				paint.Color = MainYAxis?.LabelColor.ToSKColor() ?? Colors.Black.ToSKColor();
				foreach (LabelInfo item3 in data.YLabelsLeft)
				{
					float num20 = num5 + item3.PositionNorm.Y * num15;
					float num21 = num12 - 6f;
					canvas.DrawText(item3.Text, num21, num20 + num19 / 2f, SKTextAlign.Right, skFont, paint);
				}
			}
			if (data.YLabelsRight != null)
			{
				float num22 = (float)(AdditionalYAxis?.LabelFontSize ?? 11.0);
				skFont.Size = num22;
				paint.Color = AdditionalYAxis?.LabelColor.ToSKColor() ?? Colors.Black.ToSKColor();
				foreach (LabelInfo item4 in data.YLabelsRight)
				{
					float num23 = num5 + item4.PositionNorm.Y * num15;
					float num24 = num - num13 + 6f;
					canvas.DrawText(item4.Text, num24, num23 + num22 / 2f, SKTextAlign.Left, skFont, paint);
				}
			}
			if (flag)
			{
				if (flag2)
				{
					float num25 = num10 / 2f;
					float num26 = num5 + num15 / 2f;
					skFont.Size = (float)MainYAxis.LabelFontSize;
					paint.Color = MainYAxis.LabelColor.ToSKColor();
					canvas.Save();
					canvas.Translate(num25, num26);
					canvas.RotateDegrees(-90f);
					canvas.DrawText(MainYAxis.Units, 0f, 0f, SKTextAlign.Center, skFont, paint);
					canvas.Restore();
				}
				if (flag3)
				{
					float num27 = num - num11 / 2f;
					float num28 = num5 + num15 / 2f;
					skFont.Size = (float)AdditionalYAxis.LabelFontSize;
					paint.Color = AdditionalYAxis.LabelColor.ToSKColor();
					canvas.Save();
					canvas.Translate(num27, num28);
					canvas.RotateDegrees(90f);
					canvas.DrawText(AdditionalYAxis.Units, 0f, 0f, SKTextAlign.Center, skFont, paint);
					canvas.Restore();
				}
			}
			float num29 = (float)(XAxis?.LabelFontSize ?? 11.0);
			skFont.Size = num29;
			paint.Color = XAxis?.LabelColor.ToSKColor() ?? Colors.Black.ToSKColor();
			float num30 = 0f;
			if (data.XLabels.Count > 0)
			{
				num30 = skFont.MeasureText(data.XLabels[0].Text, paint) * 1.2f;
			}
			float num31 = float.NegativeInfinity;
			foreach (LabelInfo xLabel in data.XLabels)
			{
				float num32 = num12 + xLabel.PositionNorm.X * num14;
				float num33 = num2 - num6 + num29 * 1f;
				if (num32 - num31 >= num30)
				{
					canvas.DrawText(xLabel.Text, num32, num33, SKTextAlign.Center, skFont, paint);
					num31 = num32;
				}
			}
			paint.Color = XAxis?.AxisLineColor.ToSKColor() ?? Colors.Gray.ToSKColor();
			if (XAxis == null)
			{
				paint.StrokeWidth = 1f;
			}
			else
			{
				paint.StrokeWidth = (float)XAxis.AxisLineThickness;
			}
			canvas.DrawLine(num12, num2 - num6, num - num13, num2 - num6, paint);
			FastLineChartYAxis mainYAxis2 = MainYAxis;
			if (mainYAxis2 != null && mainYAxis2.IsVisible)
			{
				paint.Color = MainYAxis.AxisLineColor.ToSKColor();
				paint.StrokeWidth = (float)MainYAxis.AxisLineThickness;
				canvas.DrawLine(num12, num5, num12, num2 - num6, paint);
			}
			FastLineChartYAxis additionalYAxis = AdditionalYAxis;
			if (additionalYAxis != null && additionalYAxis.IsVisible)
			{
				paint.Color = AdditionalYAxis.AxisLineColor.ToSKColor();
				paint.StrokeWidth = (float)AdditionalYAxis.AxisLineThickness;
				canvas.DrawLine(num - num13, num5, num - num13, num2 - num6, paint);
			}
			SKRect sKRect = new SKRect(num12, num5, num12 + num14, num5 + num15);
			canvas.Save();
			canvas.ClipRect(sKRect);
			foreach (SeriesScreenPoints item5 in data.Series)
			{
				if (item5.Points.Count >= 2)
				{
					SKColor lineColor = item5.LineColor.ToSKColor();
					SKColor areaColor = item5.LineColor.WithAlpha(0.65f).ToSKColor();
					float baseNorm = ((item5.YAxis == ChartLineSource.YAxisType.Main) ? (1f - (float)((0.0 - data.MinYLeft) / Math.Max(1E-09, data.MaxYLeft - data.MinYLeft))) : (1f - (float)((0.0 - data.MinYRight) / Math.Max(1E-09, data.MaxYRight - data.MinYRight))));
					switch (ChartType)
					{
					case ChartItemTypes.SplineArea:
						DrawSplineArea(canvas, item5.Points, item5.Breaks, num12, num5, num14, num15, areaColor, lineColor, ChartLineWidth, baseNorm);
						break;
					case ChartItemTypes.SplineLine:
						DrawSplineLine(canvas, num5, num12, num14, num15, item5, lineColor);
						break;
					case ChartItemTypes.Area:
						DrawAreaLine(canvas, num5, num12, num14, num15, item5, lineColor, baseNorm);
						break;
					case ChartItemTypes.Line:
						DrawLine(canvas, num5, num12, num14, num15, item5, lineColor);
						break;
					}
				}
			}
			canvas.Restore();
		}
	}

	private float MeasureUnitsPadding(string text, float fontSize)
	{
		if (string.IsNullOrEmpty(text))
		{
			return 0f;
		}
		skFont.Size = fontSize;
		skFont.MeasureText(text, out var sKRect, paint_CalculateYAxisPadding);
		float num = sKRect.Height;
		if (num <= 0f)
		{
			num = fontSize;
		}
		return num + 8f;
	}

	private void DrawLine(SKCanvas canvas, float topPadding, float leftPadding, float plotWidth, float plotHeight, SeriesScreenPoints s, SKColor lineColor)
	{
		paint.Color = lineColor;
		paint.StrokeWidth = ChartLineWidth;
		PointF pointF = PointF.Zero;
		bool flag = false;
		for (int num = 0; num < s.Points.Count; num++)
		{
			if (s.Breaks[num] || float.IsNaN(s.Points[num].X) || float.IsNaN(s.Points[num].Y))
			{
				flag = false;
				continue;
			}
			float num2 = leftPadding + s.Points[num].X * plotWidth;
			float num3 = topPadding + s.Points[num].Y * plotHeight;
			if (flag)
			{
				canvas.DrawLine(pointF.X, pointF.Y, num2, num3, paint);
			}
			pointF = new PointF(num2, num3);
			flag = true;
		}
	}

	private void DrawAreaLine(SKCanvas canvas, float topPadding, float leftPadding, float plotWidth, float plotHeight, SeriesScreenPoints s, SKColor lineColor, float baseNorm)
	{
		using SKPath sKPath = new SKPath();
		bool flag = false;
		float num = 0f;
		float num2 = 0f;
		float num3 = topPadding + baseNorm * plotHeight;
		paint.Style = SKPaintStyle.Fill;
		for (int num4 = 0; num4 < s.Points.Count; num4++)
		{
			if (s.Breaks[num4] || float.IsNaN(s.Points[num4].X) || float.IsNaN(s.Points[num4].Y))
			{
				if (flag)
				{
					sKPath.LineTo(num, num3);
					sKPath.Close();
					paint.Color = lineColor;
					canvas.DrawPath(sKPath, paint);
					flag = false;
					sKPath.Reset();
				}
				continue;
			}
			float num5 = leftPadding + s.Points[num4].X * plotWidth;
			float num6 = topPadding + s.Points[num4].Y * plotHeight;
			if (!flag)
			{
				sKPath.MoveTo(num5, num3);
				sKPath.LineTo(num5, num6);
				flag = true;
			}
			else
			{
				sKPath.LineTo(num5, num6);
			}
			num = num5;
			num2 = num6;
		}
		if (flag)
		{
			sKPath.LineTo(num, num3);
			sKPath.Close();
			paint.Color = lineColor;
			canvas.DrawPath(sKPath, paint);
		}
		paint.Color = lineColor;
		paint.StrokeWidth = ChartLineWidth;
		paint.Style = SKPaintStyle.Stroke;
		flag = false;
		for (int num7 = 0; num7 < s.Points.Count; num7++)
		{
			if (s.Breaks[num7] || float.IsNaN(s.Points[num7].X) || float.IsNaN(s.Points[num7].Y))
			{
				flag = false;
				continue;
			}
			float num8 = leftPadding + s.Points[num7].X * plotWidth;
			float num9 = topPadding + s.Points[num7].Y * plotHeight;
			if (!flag)
			{
				flag = true;
			}
			else
			{
				canvas.DrawLine(num, num2, num8, num9, paint);
			}
			num = num8;
			num2 = num9;
		}
	}

	private void DrawSplineLine(SKCanvas canvas, float topPadding, float leftPadding, float plotWidth, float plotHeight, SeriesScreenPoints s, SKColor lineColor)
	{
		List<List<SKPoint>> list = ListPool<List<SKPoint>>.Rent();
		List<SKPoint> list2 = null;
		try
		{
			for (int num = 0; num < s.Points.Count; num++)
			{
				if (s.Breaks[num] || !float.IsFinite(s.Points[num].X) || !float.IsFinite(s.Points[num].Y))
				{
					if (list2 != null)
					{
						if (list2.Count > 1)
						{
							list.Add(list2);
							list2 = null;
						}
						else
						{
							ListPool<SKPoint>.Return(list2);
							list2 = null;
						}
					}
				}
				else
				{
					if (list2 == null)
					{
						list2 = ListPool<SKPoint>.Rent();
					}
					list2.Add(new SKPoint(leftPadding + s.Points[num].X * plotWidth, topPadding + s.Points[num].Y * plotHeight));
				}
			}
			if (list2 != null && list2.Count > 1)
			{
				list.Add(list2);
				list2 = null;
			}
			paint.Color = lineColor;
			paint.StrokeWidth = ChartLineWidth;
			paint.IsAntialias = true;
			paint.Style = SKPaintStyle.Stroke;
			foreach (List<SKPoint> item in list)
			{
				using SKPath sKPath = new SKPath();
				sKPath.MoveTo(item[0]);
				for (int num2 = 0; num2 < item.Count - 1; num2++)
				{
					SKPoint p2 = item[(num2 > 0) ? (num2 - 1) : num2];
					SKPoint p3 = item[num2];
					SKPoint p4 = item[num2 + 1];
					SKPoint p5 = item[(num2 + 2 < item.Count) ? (num2 + 2) : (item.Count - 1)];
					foreach (SKPoint item2 in CatmullRomSplineClamped(p2, p3, p4, p5, 10, topPadding, topPadding + plotHeight))
					{
						sKPath.LineTo(item2);
					}
				}
				canvas.DrawPath(sKPath, paint);
			}
		}
		finally
		{
			ListPool<SKPoint>.Return(list2);
			foreach (List<SKPoint> item3 in list)
			{
				ListPool<SKPoint>.Return(item3);
			}
			ListPool<List<SKPoint>>.Return(list);
			paint.Style = SKPaintStyle.Fill;
		}
	}

	private void DrawSplineArea(SKCanvas canvas, List<PointF> points, List<bool> breaks, float leftPadding, float topPadding, float plotWidth, float plotHeight, SKColor areaColor, SKColor lineColor, float lineWidth, float baseNorm)
	{
		List<SKPoint> list = ListPool<SKPoint>.Rent();
		try
		{
			float num = topPadding + baseNorm * plotHeight;
			int num2 = 0;
			while (num2 < points.Count)
			{
				for (; num2 < points.Count && (breaks[num2] || float.IsNaN(points[num2].X) || float.IsNaN(points[num2].Y)); num2++)
				{
				}
				if (num2 >= points.Count)
				{
					break;
				}
				int num3;
				for (num3 = num2; num3 < points.Count && !breaks[num3] && !float.IsNaN(points[num3].X) && !float.IsNaN(points[num3].Y); num3++)
				{
				}
				if (num3 - num2 < 2)
				{
					num2 = num3;
					continue;
				}
				list.Clear();
				for (int num4 = num2; num4 < num3; num4++)
				{
					float num5 = leftPadding + points[num4].X * plotWidth;
					float num6 = topPadding + points[num4].Y * plotHeight;
					list.Add(new SKPoint(num5, num6));
				}
				using SKPath sKPath = new SKPath();
				sKPath.MoveTo(list[0].X, num);
				for (int num7 = 0; num7 < list.Count - 1; num7++)
				{
					SKPoint p2 = ((num7 > 0) ? list[num7 - 1] : list[num7]);
					SKPoint p3 = list[num7];
					SKPoint p4 = list[num7 + 1];
					SKPoint p5 = ((num7 < list.Count - 2) ? list[num7 + 2] : list[num7 + 1]);
					foreach (SKPoint item in CatmullRomSplineClamped(p2, p3, p4, p5, 12, topPadding, topPadding + plotHeight))
					{
						sKPath.LineTo(item);
					}
				}
				sKPath.LineTo(list[list.Count - 1].X, num);
				sKPath.Close();
				fillPaint.Style = SKPaintStyle.Fill;
				fillPaint.Color = areaColor;
				fillPaint.IsAntialias = true;
				canvas.DrawPath(sKPath, fillPaint);
				using SKPath sKPath2 = new SKPath();
				sKPath2.MoveTo(list[0]);
				for (int num8 = 0; num8 < list.Count - 1; num8++)
				{
					SKPoint p6 = ((num8 > 0) ? list[num8 - 1] : list[num8]);
					SKPoint p7 = list[num8];
					SKPoint p8 = list[num8 + 1];
					SKPoint p9 = ((num8 < list.Count - 2) ? list[num8 + 2] : list[num8 + 1]);
					foreach (SKPoint item2 in CatmullRomSplineClamped(p6, p7, p8, p9, 12, topPadding, topPadding + plotHeight))
					{
						sKPath2.LineTo(item2);
					}
				}
				outlinePaint.Style = SKPaintStyle.Stroke;
				outlinePaint.Color = lineColor;
				outlinePaint.StrokeWidth = lineWidth;
				outlinePaint.IsAntialias = true;
				canvas.DrawPath(sKPath2, outlinePaint);
				num2 = num3;
			}
		}
		finally
		{
			ListPool<SKPoint>.Return(list);
			paint.Style = SKPaintStyle.Fill;
		}
	}

	private double CalculateXStep(double totalRange)
	{
		if (totalRange <= 5.0)
		{
			return 1.0;
		}
		if (totalRange >= 600.0)
		{
			return 60.0;
		}
		if (totalRange >= 180.0)
		{
			return 10.0;
		}
		return 5.0;
	}

	private float CalculateYAxisPadding(SKCanvas canvas, LinkedList<LabelInfo> labels, double fontSize, bool isVisible)
	{
		if (!isVisible || labels == null || labels.Count == 0)
		{
			return 10f;
		}
		skFont.Size = (float)fontSize;
		float num = 0f;
		foreach (LabelInfo label in labels)
		{
			float num2 = skFont.MeasureText(label.Text, paint_CalculateYAxisPadding);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num + 8f;
	}

	private void FreePreparedChartData(PreparedChartData data)
	{
		if (data.Series != null)
		{
			ReturnSeries(data.Series);
			data.Series = null;
		}
		if (data.XGridLines != null)
		{
			ListPool<float>.Return(data.XGridLines);
			data.XGridLines = null;
		}
		if (data.XLabels != null)
		{
			ListPool<LabelInfo>.Return(data.XLabels);
			data.XLabels = null;
		}
		if (data.YLabelsLeft != null)
		{
			LinkedListPool<LabelInfo>.Return(data.YLabelsLeft);
			data.YLabelsLeft = null;
		}
		if (data.YLabelsRight != null)
		{
			LinkedListPool<LabelInfo>.Return(data.YLabelsRight);
			data.YLabelsRight = null;
		}
		if (data.YGridLinesLeft != null)
		{
			LinkedListPool<float>.Return(data.YGridLinesLeft);
			data.YGridLinesLeft = null;
		}
		if (data.YGridLinesRight != null)
		{
			LinkedListPool<float>.Return(data.YGridLinesRight);
			data.YGridLinesRight = null;
		}
	}

	private void ClearPreparedData()
	{
		lock (lock_object)
		{
			if (_data != null)
			{
				FreePreparedChartData(_data);
				_data = null;
			}
		}
		if (!_disposed)
		{
			OnPrepared?.Invoke();
		}
	}

	internal void UnsubscribeAndClear()
	{
		lock (lock_object)
		{
			if (_data != null)
			{
				FreePreparedChartData(_data);
				_data = null;
			}
		}
		Lines = null;
		MainYAxis = null;
		AdditionalYAxis = null;
		XAxis = null;
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			UnsubscribeAndClear();
			OnPrepared = null;
			paint.Dispose();
			skFont.Dispose();
			fillPaint.Dispose();
			outlinePaint.Dispose();
			paint_CalculateYAxisPadding.Dispose();
		}
	}
}
