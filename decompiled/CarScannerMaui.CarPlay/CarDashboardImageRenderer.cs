using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using CarScannerMaui.Common;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.ViewModels;
using SkiaSharp;
using SkiaSharp.Views.Maui;

namespace CarScannerMaui.CarPlay;

public static class CarDashboardImageRenderer
{
	private struct ChartYAxisRange
	{
		public double Min;

		public double Max;

		public bool HasValue;
	}

	private readonly struct ColoredTextRun(string text, SKColor color)
	{
		public string Text { get; } = text;

		public SKColor Color { get; } = color;
	}

	private const ulong FnvOffsetBasis = 14695981039346656037uL;

	private const ulong FnvPrime = 1099511628211uL;

	private static readonly object RenderSync = new object();

	private static readonly CarDashboardRenderBuffer CompactBuffer = new CarDashboardRenderBuffer();

	private static readonly CarDashboardRenderBuffer CardBuffer = new CarDashboardRenderBuffer();

	private static readonly CarDashboardRenderBuffer DetailBuffer = new CarDashboardRenderBuffer();

	private static readonly SKPaint StrokePaint1 = new SKPaint
	{
		IsAntialias = true
	};

	private static readonly SKPaint StrokePaint2 = new SKPaint
	{
		IsAntialias = true
	};

	private static readonly SKPaint FillPaint = new SKPaint
	{
		IsAntialias = true
	};

	private static readonly SKPaint TextPaint = new SKPaint
	{
		IsAntialias = true
	};

	private static readonly SKPaint OutlinePaint = new SKPaint
	{
		IsAntialias = true
	};

	private static readonly SKPaint MeasurePaint = new SKPaint
	{
		IsAntialias = true
	};

	private static readonly SKFont TextFont = new SKFont(SKTypeface.Default);

	private static readonly SKPath SharedPath = new SKPath();

	private static readonly StringBuilder SharedTextBuilder = new StringBuilder(64);

	private static void ConfigureStrokePaint(SKPaint paint, SKColor color, float strokeWidth, SKStrokeCap strokeCap, SKStrokeJoin strokeJoin)
	{
		paint.IsAntialias = true;
		paint.Style = SKPaintStyle.Stroke;
		paint.Color = color;
		paint.StrokeWidth = strokeWidth;
		paint.StrokeCap = strokeCap;
		paint.StrokeJoin = strokeJoin;
	}

	private static void ConfigureFillPaint(SKPaint paint, SKColor color)
	{
		paint.IsAntialias = true;
		paint.Style = SKPaintStyle.Fill;
		paint.Color = color;
	}

	public static TResult Render<TResult>(CarDashboardRenderItem item, int width, int height, CarDashboardRenderMode mode, Func<SKBitmap, TResult> converter)
	{
		lock (RenderSync)
		{
			bool detail = mode == CarDashboardRenderMode.Detail;
			bool cardLayout = mode == CarDashboardRenderMode.Card;
			CarDashboardRenderBuffer carDashboardRenderBuffer = mode switch
			{
				CarDashboardRenderMode.Card => CardBuffer, 
				CarDashboardRenderMode.Detail => DetailBuffer, 
				_ => CompactBuffer, 
			};
			SKCanvas sKCanvas = carDashboardRenderBuffer.Begin(width, height);
			DashboardItemViewModel viewModel = item.SourceItem.ViewModel;
			if (viewModel == null)
			{
				sKCanvas.Clear(SKColors.Transparent);
			}
			else
			{
				DrawBackground(sKCanvas, item, viewModel);
				switch (item.PresentationType)
				{
				case DashboardItemTypes.Gauge:
					DrawGauge(sKCanvas, item, viewModel, width, height, detail, cardLayout);
					break;
				case DashboardItemTypes.LinearGauge:
					DrawLinearGauge(sKCanvas, item, viewModel, width, height, detail);
					break;
				case DashboardItemTypes.Chart:
					DrawChart(sKCanvas, item, viewModel, width, height, detail);
					break;
				case DashboardItemTypes.MultiPidBarChart:
					DrawBarChart(sKCanvas, item, viewModel, width, height, detail);
					break;
				case DashboardItemTypes.Action:
					DrawAction(sKCanvas, item, viewModel, width, height);
					break;
				default:
					DrawText(sKCanvas, item, viewModel, width, height);
					break;
				}
			}
			return converter(carDashboardRenderBuffer.Bitmap);
		}
	}

	private static void DrawBackground(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm)
	{
		SKColor warningBackgroundColor = GetWarningBackgroundColor(item, vm);
		canvas.Clear(warningBackgroundColor);
	}

	private static SKColor GetWarningBackgroundColor(CarDashboardRenderItem item, DashboardItemViewModel vm)
	{
		LiveDataChartModelV2 liveDataChartModelV = item.Model ?? vm.FirstLiveDataModel;
		if (liveDataChartModelV == null || !liveDataChartModelV.IsFloatPID)
		{
			return SKColors.Transparent;
		}
		double num;
		double num2;
		if (item.Model != null)
		{
			num = item.Model.FloatValue;
			num2 = item.Model.FloatValue;
		}
		else
		{
			num = vm.ActualMinFloatValue;
			num2 = vm.ActualMaxFloatValue;
		}
		if (vm.HighWarningBackgroundChangeColor && double.IsFinite(num2) && num2 > vm.HighWarningBackgroundStart)
		{
			return vm.HighWarningBackgroundColor.ToSKColor();
		}
		if (vm.LowWarningBackgroundChangeColor && double.IsFinite(num) && num < vm.LowWarningBackgroundStart)
		{
			return vm.LowWarningBackgroundColor.ToSKColor();
		}
		return SKColors.Transparent;
	}

	private static SKColor GetValueColor(CarDashboardRenderItem item, DashboardItemViewModel vm)
	{
		LiveDataChartModelV2 liveDataChartModelV = item.Model ?? vm.FirstLiveDataModel;
		if (liveDataChartModelV == null || !liveDataChartModelV.IsFloatPID || !double.IsFinite(liveDataChartModelV.FloatValue))
		{
			return vm.ValueNormalTextColor.ToSKColor();
		}
		double floatValue = liveDataChartModelV.FloatValue;
		if (vm.HighWarningValueChangeColor && floatValue > vm.HighWarningValueStart)
		{
			return vm.HighWarningValueColor.ToSKColor();
		}
		if (vm.LowWarningValueChangeColor && floatValue < vm.LowWarningValueStart)
		{
			return vm.LowWarningValueColor.ToSKColor();
		}
		return vm.ValueNormalTextColor.ToSKColor();
	}

	private static void DrawGauge(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, int width, int height, bool detail, bool cardLayout)
	{
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0)
		{
			return;
		}
		float num = (float)width * 0.5f;
		float num4;
		float num5;
		if (cardLayout && height > width)
		{
			float num2 = (float)height * 0.02f;
			float num3 = (float)height * 0.82f - num2;
			num4 = Math.Min((float)width * 0.94f, num3);
			num = (float)width * 0.5f;
			num5 = num2 + num3 * 0.5f;
		}
		else
		{
			num4 = Math.Min(width, height);
			num5 = (float)height * 0.5f;
		}
		int num6 = Math.Clamp(liveDataModels.Count, 1, 5);
		float num7 = num4 * 0.465f;
		float num8 = num4 * 0.16f;
		float num9 = num4 * 0.018f;
		float value = (Math.Max(num4 * 0.12f, num7 - num8) - num9 * (float)(num6 - 1)) / (float)num6;
		value = Math.Clamp(value, num4 * 0.05f, num4 * 0.115f);
		double num10 = vm.Minimum;
		double num11 = vm.Maximum;
		if (!double.IsFinite(num10) || !double.IsFinite(num11) || Math.Abs(num11 - num10) < 1E-12)
		{
			num10 = 0.0;
			num11 = 100.0;
		}
		ConfigureStrokePaint(StrokePaint1, vm.GaugeRimColor.ToSKColor().WithAlpha(65), value, SKStrokeCap.Round, SKStrokeJoin.Miter);
		ConfigureStrokePaint(StrokePaint2, SKColors.White, value, SKStrokeCap.Round, SKStrokeJoin.Miter);
		for (int num12 = 0; num12 < num6; num12++)
		{
			float num13 = num7 - value * 0.5f - (float)num12 * (value + num9);
			if (num13 <= value)
			{
				break;
			}
			SKRect sKRect = new SKRect(num - num13, num5 - num13, num + num13, num5 + num13);
			canvas.DrawArc(sKRect, 130f, 280f, false, StrokePaint1);
			double floatValue = liveDataModels[num12].FloatValue;
			double value2 = (double.IsFinite(floatValue) ? ((floatValue - num10) / (num11 - num10)) : 0.0);
			value2 = Math.Clamp(value2, 0.0, 1.0);
			StrokePaint2.Color = liveDataModels[num12].ItemColor.ToSKColor();
			canvas.DrawArc(sKRect, 130f, 280f * (float)value2, false, StrokePaint2);
		}
		DrawCentralValues(canvas, item, vm, num, num5, num4 * 0.54f, num4 * 0.3f, detail);
	}

	private static void DrawLinearGauge(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, int width, int height, bool detail)
	{
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0)
		{
			return;
		}
		double num = vm.Minimum;
		double num2 = vm.Maximum;
		if (!double.IsFinite(num) || !double.IsFinite(num2) || Math.Abs(num2 - num) < 1E-12)
		{
			num = 0.0;
			num2 = 100.0;
		}
		int num3 = Math.Clamp(liveDataModels.Count, 1, 5);
		bool linearOrientationHorizontal = vm.LinearOrientationHorizontal;
		float num4 = (float)height * 0.03f;
		float num5 = (float)height * 0.26f;
		DrawTopValueRuns(canvas, liveDataModels, Math.Min(num3, 4), (float)width * 0.5f, num4 + num5 * 0.5f, (float)width * 0.94f, num5 * 0.82f, (float)height * 0.2f);
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeCap = SKStrokeCap.Round
		};
		using SKPaint sKPaint2 = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeCap = SKStrokeCap.Round
		};
		if (linearOrientationHorizontal)
		{
			float num6 = (float)width * 0.06f;
			float num7 = (float)width * 0.94f;
			float num8 = (float)height * 0.4f;
			float num9 = ((float)height * 0.9f - num8) / (float)num3;
			float strokeWidth = Math.Clamp(num9 * 0.46f, 6f, (float)height * 0.1f);
			for (int num10 = 0; num10 < num3; num10++)
			{
				float num11 = num8 + num9 * ((float)num10 + 0.5f);
				sKPaint.StrokeWidth = strokeWidth;
				sKPaint.Color = vm.GaugeRimColor.ToSKColor().WithAlpha(65);
				canvas.DrawLine(num6, num11, num7, num11, sKPaint);
				double floatValue = liveDataModels[num10].FloatValue;
				double value = (double.IsFinite(floatValue) ? ((floatValue - num) / (num2 - num)) : 0.0);
				value = Math.Clamp(value, 0.0, 1.0);
				sKPaint2.StrokeWidth = strokeWidth;
				sKPaint2.Color = liveDataModels[num10].ItemColor.ToSKColor();
				canvas.DrawLine(num6, num11, num6 + (num7 - num6) * (float)value, num11, sKPaint2);
			}
			return;
		}
		float num12 = (float)width * 0.1f;
		float num13 = (float)width * 0.9f;
		float num14 = (float)height * 0.38f;
		float num15 = (float)height * 0.92f;
		float num16 = (num13 - num12) / (float)num3;
		float strokeWidth2 = Math.Clamp(num16 * 0.44f, 6f, (float)width * 0.12f);
		for (int num17 = 0; num17 < num3; num17++)
		{
			float num18 = num12 + num16 * ((float)num17 + 0.5f);
			sKPaint.StrokeWidth = strokeWidth2;
			sKPaint.Color = vm.GaugeRimColor.ToSKColor().WithAlpha(65);
			canvas.DrawLine(num18, num15, num18, num14, sKPaint);
			double floatValue2 = liveDataModels[num17].FloatValue;
			double value2 = (double.IsFinite(floatValue2) ? ((floatValue2 - num) / (num2 - num)) : 0.0);
			value2 = Math.Clamp(value2, 0.0, 1.0);
			sKPaint2.StrokeWidth = strokeWidth2;
			sKPaint2.Color = liveDataModels[num17].ItemColor.ToSKColor();
			float num19 = num15 - (num15 - num14) * (float)value2;
			canvas.DrawLine(num18, num15, num18, num19, sKPaint2);
		}
	}

	private static void DrawChart(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, int width, int height, bool detail)
	{
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0)
		{
			return;
		}
		int num = Math.Min(liveDataModels.Count, 6);
		float num2 = (float)height * 0.03f;
		float num3 = (float)height * 0.22f;
		DrawTopValueRuns(canvas, liveDataModels, Math.Min(num, 4), (float)width * 0.5f, num2 + num3 * 0.5f, (float)width * 0.95f, num3 * 0.8f, (float)height * 0.17f);
		float num4 = (float)width * 0.02f;
		float num5 = (float)width * 0.98f;
		float num6 = (float)height * 0.28f;
		float num7 = (float)height * 0.97f;
		Dictionary<string, ChartYAxisRange> dictionary = BuildChartYAxisRanges(liveDataModels, num);
		ConfigureStrokePaint(StrokePaint1, vm.ChartGridLinesColor.ToSKColor().WithAlpha(45), Math.Max(1f, (float)width * 0.005f), SKStrokeCap.Butt, SKStrokeJoin.Miter);
		for (int num8 = 1; num8 <= 3; num8++)
		{
			float num9 = num6 + (num7 - num6) * (float)num8 / 4f;
			canvas.DrawLine(num4, num9, num5, num9, StrokePaint1);
		}
		for (int num10 = 0; num10 < num; num10++)
		{
			LiveDataChartModelV2 liveDataChartModelV = liveDataModels[num10];
			string key = liveDataChartModelV.Units ?? string.Empty;
			if (dictionary.TryGetValue(key, out var value) && value.HasValue)
			{
				double minY = value.Min;
				double maxY = value.Max;
				NormalizeChartYAxisRange(ref minY, ref maxY);
				DrawChartSeries(canvas, liveDataChartModelV, num4, num6, num5, num7, minY, maxY, Math.Max(2.5f, (float)width * 0.012f));
			}
		}
	}

	private static Dictionary<string, ChartYAxisRange> BuildChartYAxisRanges(IList<LiveDataChartModelV2> models, int count)
	{
		Dictionary<string, ChartYAxisRange> dictionary = new Dictionary<string, ChartYAxisRange>(StringComparer.Ordinal);
		int num = Math.Min(count, models.Count);
		for (int num2 = 0; num2 < num; num2++)
		{
			LiveDataChartModelV2 liveDataChartModelV = models[num2];
			double num3 = liveDataChartModelV.MinimumVisible;
			double num4 = liveDataChartModelV.MaximumVisible;
			if (!double.IsFinite(num3) || !double.IsFinite(num4))
			{
				if (!double.IsFinite(liveDataChartModelV.FloatValue))
				{
					continue;
				}
				num3 = liveDataChartModelV.FloatValue;
				num4 = liveDataChartModelV.FloatValue;
			}
			string key = liveDataChartModelV.Units ?? string.Empty;
			if (!dictionary.TryGetValue(key, out var value) || !value.HasValue)
			{
				value = new ChartYAxisRange
				{
					Min = num3,
					Max = num4,
					HasValue = true
				};
			}
			else
			{
				if (num3 < value.Min)
				{
					value.Min = num3;
				}
				if (num4 > value.Max)
				{
					value.Max = num4;
				}
			}
			dictionary[key] = value;
		}
		return dictionary;
	}

	private static void NormalizeChartYAxisRange(ref double minY, ref double maxY)
	{
		if (!double.IsFinite(minY) || !double.IsFinite(maxY))
		{
			minY = 0.0;
			maxY = 1.0;
		}
		else if (!(Math.Abs(maxY - minY) >= 1E-09))
		{
			double num = Math.Max(Math.Abs(minY) * 0.05, 1.0);
			minY -= num;
			maxY += num;
		}
	}

	private static void DrawChartSeries(SKCanvas canvas, LiveDataChartModelV2 model, float left, float top, float right, float bottom, double minY, double maxY, float strokeWidth)
	{
		ObservableRingBuffer<DoubleValueItem> values = model.Values;
		if (values == null || values.Count < 2)
		{
			return;
		}
		double num = double.PositiveInfinity;
		double num2 = double.NegativeInfinity;
		int count = values.Count;
		for (int num3 = 0; num3 < count && num3 < values.Count; num3++)
		{
			double secondsAdded = values[num3].SecondsAdded;
			if (double.IsFinite(secondsAdded))
			{
				num = Math.Min(num, secondsAdded);
				num2 = Math.Max(num2, secondsAdded);
			}
		}
		if (!double.IsFinite(num) || !double.IsFinite(num2) || !double.IsFinite(minY) || !double.IsFinite(maxY))
		{
			return;
		}
		if (Math.Abs(num2 - num) < 1E-09)
		{
			num2 = num + 1.0;
		}
		if (Math.Abs(maxY - minY) < 1E-09)
		{
			return;
		}
		ConfigureStrokePaint(StrokePaint2, model.ItemColor.ToSKColor(), strokeWidth, SKStrokeCap.Round, SKStrokeJoin.Round);
		SharedPath.Reset();
		bool flag = false;
		count = values.Count;
		for (int num4 = 0; num4 < count && num4 < values.Count; num4++)
		{
			DoubleValueItem doubleValueItem = values[num4];
			if (!double.IsFinite(doubleValueItem.Value) || !double.IsFinite(doubleValueItem.SecondsAdded))
			{
				flag = false;
				continue;
			}
			float num5 = left + (float)((doubleValueItem.SecondsAdded - num) / (num2 - num)) * (right - left);
			float num6 = bottom - (float)((doubleValueItem.Value - minY) / (maxY - minY)) * (bottom - top);
			if (!flag)
			{
				SharedPath.MoveTo(num5, num6);
				flag = true;
			}
			else
			{
				SharedPath.LineTo(num5, num6);
			}
		}
		canvas.DrawPath(SharedPath, StrokePaint2);
	}

	private static void DrawBarChart(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, int width, int height, bool detail)
	{
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0)
		{
			return;
		}
		int num = Math.Min(liveDataModels.Count, detail ? 30 : 14);
		double num2;
		double num3;
		if (vm.UseCustomMinMax && double.IsFinite(vm.Minimum) && double.IsFinite(vm.Maximum))
		{
			num2 = vm.Minimum;
			num3 = vm.Maximum;
		}
		else
		{
			num2 = 0.0;
			num3 = (from liveDataChartModelV2 in liveDataModels.Take(num)
				where double.IsFinite(liveDataChartModelV2.FloatValue)
				select liveDataChartModelV2.FloatValue).DefaultIfEmpty(1.0).Max();
			if (num3 <= num2)
			{
				num3 = num2 + 1.0;
			}
		}
		float num4 = (float)width * 0.025f;
		float num5 = (float)width * 0.975f;
		float num6 = (float)height * 0.025f;
		float num7 = (float)height * 0.975f;
		float num8 = (num5 - num4) / (float)Math.Max(1, num);
		float num9 = num8 * 0.72f;
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Fill
		};
		for (int num10 = 0; num10 < num; num10++)
		{
			LiveDataChartModelV2 liveDataChartModelV = liveDataModels[num10];
			if (double.IsFinite(liveDataChartModelV.FloatValue))
			{
				float num11 = (float)Math.Clamp((liveDataChartModelV.FloatValue - num2) / (num3 - num2), 0.0, 1.0);
				float num12 = num4 + num8 * (float)num10 + (num8 - num9) * 0.5f;
				float num13 = num7 - num11 * (num7 - num6);
				sKPaint.Color = (vm.MultichartUseSharedColor ? vm.MultichartSharedColor.ToSKColor() : liveDataChartModelV.ItemColor.ToSKColor());
				canvas.DrawRoundRect(new SKRect(num12, num13, num12 + num9, num7), Math.Max(1f, num9 * 0.1f), Math.Max(1f, num9 * 0.1f), sKPaint);
			}
		}
		DrawCentralValues(canvas, item, vm, (float)width * 0.5f, (float)height * 0.5f, (float)width * 0.78f, (float)height * 0.3f, detail);
	}

	private static void DrawText(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, int width, int height)
	{
		LiveDataChartModelV2 liveDataChartModelV = item.Model ?? vm.FirstLiveDataModel;
		if (liveDataChartModelV != null)
		{
			string text = liveDataChartModelV.TextValue ?? string.Empty;
			string text2 = liveDataChartModelV.Units ?? string.Empty;
			SKColor valueColor = GetValueColor(item, vm);
			SKColor color = vm.UnitsTextColor.ToSKColor();
			if (string.IsNullOrWhiteSpace(text2))
			{
				DrawFittedCenteredText(canvas, text, (float)width * 0.5f, (float)height * 0.5f, (float)width * 0.92f, (float)height * 0.5f, (float)height * 0.36f, valueColor);
				return;
			}
			DrawFittedCenteredText(canvas, text, (float)width * 0.5f, (float)height * 0.38f, (float)width * 0.92f, (float)height * 0.32f, (float)height * 0.28f, valueColor);
			DrawFittedCenteredText(canvas, text2, (float)width * 0.5f, (float)height * 0.67f, (float)width * 0.88f, (float)height * 0.18f, (float)height * 0.16f, color);
		}
	}

	private static void DrawAction(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, int width, int height)
	{
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = Math.Max(3f, (float)Math.Min(width, height) * 0.055f),
			StrokeCap = SKStrokeCap.Round,
			Color = vm.TitleTextColor.ToSKColor()
		};
		float num = Math.Min(width, height);
		float num2 = (float)width * 0.5f;
		float num3 = (float)height * 0.5f;
		float num4 = num * 0.3f;
		canvas.DrawCircle(num2, num3, num4, sKPaint);
		canvas.DrawLine(num2 - num4 * 0.35f, num3, num2 + num4 * 0.35f, num3, sKPaint);
	}

	private static void DrawCentralValues(SKCanvas canvas, CarDashboardRenderItem item, DashboardItemViewModel vm, float cx, float cy, float maxWidth, float maxHeight, bool detail)
	{
		string text;
		string text2;
		if (item.Model != null)
		{
			text = item.Model.TextValue ?? string.Empty;
			text2 = item.Model.Units ?? string.Empty;
		}
		else
		{
			ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
			if (liveDataModels == null || liveDataModels.Count == 0)
			{
				return;
			}
			int count = Math.Min(liveDataModels.Count, 3);
			text = string.Join(" / ", from liveDataChartModelV in liveDataModels.Take(count)
				select liveDataChartModelV.TextValue);
			string[] array = (from liveDataChartModelV in liveDataModels.Take(count)
				select liveDataChartModelV.Units into value
				where !string.IsNullOrWhiteSpace(value)
				select value).Distinct().ToArray();
			text2 = ((array.Length == 1) ? array[0] : string.Empty);
		}
		SKColor color = ((item.Model != null) ? GetValueColor(item, vm) : vm.ValueColor.ToSKColor());
		if (string.IsNullOrWhiteSpace(text2))
		{
			DrawOutlinedCenteredText(canvas, text, cx, cy, maxWidth, maxHeight, maxHeight * 0.78f, color);
			return;
		}
		DrawOutlinedCenteredText(canvas, text, cx, cy - maxHeight * 0.1f, maxWidth, maxHeight * 0.62f, maxHeight * 0.55f, color);
		bool flag = item.PresentationType == DashboardItemTypes.Gauge;
		float cy2 = (flag ? (cy + maxHeight * 0.31f) : (cy + maxHeight * 0.29f));
		float maxHeight2 = (flag ? (maxHeight * 0.34f) : (maxHeight * 0.28f));
		float preferredFontSize = (flag ? (maxHeight * 0.3f) : (maxHeight * 0.22f));
		DrawOutlinedCenteredText(canvas, text2, cx, cy2, maxWidth * 0.9f, maxHeight2, preferredFontSize, vm.UnitsTextColor.ToSKColor());
	}

	private static void DrawTopValueRuns(SKCanvas canvas, IList<LiveDataChartModelV2> models, int maxDisplayed, float cx, float cy, float maxWidth, float maxHeight, float preferredFontSize)
	{
		List<ColoredTextRun> list = BuildTopValueRuns(models, maxDisplayed);
		if (list.Count != 0)
		{
			DrawOutlinedCenteredRuns(canvas, list, cx, cy, maxWidth, maxHeight, preferredFontSize);
		}
	}

	private static List<ColoredTextRun> BuildTopValueRuns(IList<LiveDataChartModelV2> models, int maxDisplayed)
	{
		List<ColoredTextRun> list = new List<ColoredTextRun>();
		if (models == null || models.Count == 0 || maxDisplayed <= 0)
		{
			return list;
		}
		int num = Math.Min(models.Count, maxDisplayed);
		if (num == 1)
		{
			LiveDataChartModelV2 liveDataChartModelV = models[0];
			SharedTextBuilder.Clear();
			SharedTextBuilder.Append(liveDataChartModelV.TextValue ?? string.Empty);
			if (!string.IsNullOrWhiteSpace(liveDataChartModelV.Units))
			{
				if (SharedTextBuilder.Length > 0)
				{
					SharedTextBuilder.Append(' ');
				}
				SharedTextBuilder.Append(liveDataChartModelV.Units);
			}
			list.Add(new ColoredTextRun(SharedTextBuilder.ToString(), SKColors.White));
			return list;
		}
		string text = models[0].Units ?? string.Empty;
		bool flag = !string.IsNullOrWhiteSpace(text);
		for (int num2 = 1; num2 < num; num2++)
		{
			string text2 = models[num2].Units ?? string.Empty;
			if (!string.Equals(text, text2, StringComparison.Ordinal))
			{
				flag = false;
				break;
			}
		}
		for (int num3 = 0; num3 < num; num3++)
		{
			if (num3 > 0)
			{
				list.Add(new ColoredTextRun(" / ", SKColors.White));
			}
			string text3 = models[num3].TextValue ?? string.Empty;
			list.Add(new ColoredTextRun(text3, models[num3].ItemColor.ToSKColor()));
		}
		if (flag)
		{
			list.Add(new ColoredTextRun(" " + text, SKColors.White));
		}
		return list;
	}

	private static void DrawOutlinedCenteredRuns(SKCanvas canvas, IReadOnlyList<ColoredTextRun> runs, float cx, float cy, float maxWidth, float maxHeight, float preferredFontSize)
	{
		if (runs == null || runs.Count == 0)
		{
			return;
		}
		float num = CalculateRunsFontSize(runs, maxWidth, maxHeight, preferredFontSize);
		using SKFont sKFont = new SKFont(SKTypeface.Default, num);
		ConfigureFillPaint(MeasurePaint, SKColors.White);
		float num2 = 0f;
		for (int num3 = 0; num3 < runs.Count; num3++)
		{
			num2 += sKFont.MeasureText(runs[num3].Text, MeasurePaint);
		}
		SKFontMetrics metrics = sKFont.Metrics;
		float num4 = cy - (metrics.Ascent + metrics.Descent) * 0.5f;
		float num5 = cx - num2 * 0.5f;
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = Math.Max(1.25f, num * 0.055f),
			Color = SKColors.Black.WithAlpha(170)
		};
		using SKPaint sKPaint2 = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Fill
		};
		for (int num6 = 0; num6 < runs.Count; num6++)
		{
			ColoredTextRun coloredTextRun = runs[num6];
			float num7 = sKFont.MeasureText(coloredTextRun.Text, MeasurePaint);
			sKPaint2.Color = coloredTextRun.Color;
			canvas.DrawText(coloredTextRun.Text, num5, num4, SKTextAlign.Left, sKFont, sKPaint);
			canvas.DrawText(coloredTextRun.Text, num5, num4, SKTextAlign.Left, sKFont, sKPaint2);
			num5 += num7;
		}
	}

	private static float CalculateRunsFontSize(IReadOnlyList<ColoredTextRun> runs, float maxWidth, float maxHeight, float preferredFontSize)
	{
		if (runs == null || runs.Count == 0)
		{
			return preferredFontSize;
		}
		TextFont.Size = preferredFontSize;
		ConfigureFillPaint(MeasurePaint, SKColors.White);
		float num = 0f;
		for (int num2 = 0; num2 < runs.Count; num2++)
		{
			num += TextFont.MeasureText(runs[num2].Text, MeasurePaint);
		}
		SKFontMetrics metrics = TextFont.Metrics;
		float num3 = metrics.Descent - metrics.Ascent;
		if (num <= 0f || num3 <= 0f)
		{
			return preferredFontSize;
		}
		float val = maxWidth / num;
		float val2 = maxHeight / num3;
		float num4 = Math.Min(1f, Math.Min(val, val2));
		return Math.Max(7f, preferredFontSize * num4);
	}

	private static void DrawFittedCenteredText(SKCanvas canvas, string text, float cx, float cy, float maxWidth, float maxHeight, float preferredFontSize, SKColor color)
	{
		if (!string.IsNullOrEmpty(text))
		{
			float size = CalculateFontSize(text, maxWidth, maxHeight, preferredFontSize);
			TextFont.Size = size;
			ConfigureFillPaint(TextPaint, color);
			SKFontMetrics metrics = TextFont.Metrics;
			float num = cy - (metrics.Ascent + metrics.Descent) * 0.5f;
			canvas.DrawText(text, cx, num, SKTextAlign.Center, TextFont, TextPaint);
		}
	}

	private static void DrawOutlinedCenteredText(SKCanvas canvas, string text, float cx, float cy, float maxWidth, float maxHeight, float preferredFontSize, SKColor color)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		float num = CalculateFontSize(text, maxWidth, maxHeight, preferredFontSize);
		using SKFont sKFont = new SKFont(SKTypeface.Default, num);
		SKFontMetrics metrics = sKFont.Metrics;
		float num2 = cy - (metrics.Ascent + metrics.Descent) * 0.5f;
		using SKPaint sKPaint = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Stroke,
			StrokeWidth = Math.Max(1.5f, num * 0.055f),
			Color = SKColors.Black.WithAlpha(170)
		};
		using SKPaint sKPaint2 = new SKPaint
		{
			IsAntialias = true,
			Style = SKPaintStyle.Fill,
			Color = color
		};
		canvas.DrawText(text, cx, num2, SKTextAlign.Center, sKFont, sKPaint);
		canvas.DrawText(text, cx, num2, SKTextAlign.Center, sKFont, sKPaint2);
	}

	private static float CalculateFontSize(string text, float maxWidth, float maxHeight, float preferredFontSize)
	{
		if (string.IsNullOrEmpty(text))
		{
			return preferredFontSize;
		}
		TextFont.Size = preferredFontSize;
		ConfigureFillPaint(MeasurePaint, SKColors.White);
		float num = TextFont.MeasureText(text, MeasurePaint);
		SKFontMetrics metrics = TextFont.Metrics;
		float num2 = metrics.Descent - metrics.Ascent;
		if (num <= 0f || num2 <= 0f)
		{
			return preferredFontSize;
		}
		float val = maxWidth / num;
		float val2 = maxHeight / num2;
		float num3 = Math.Min(1f, Math.Min(val, val2));
		return Math.Max(8f, preferredFontSize * num3);
	}

	public static ulong GetRenderSignature(CarDashboardRenderItem item, CarDashboardRenderMode mode)
	{
		ulong hash = 14695981039346656037uL;
		AddHash(ref hash, (int)mode);
		AddHash(ref hash, (int)item.PresentationType);
		DashboardItemViewModel viewModel = item.SourceItem.ViewModel;
		if (viewModel == null)
		{
			return hash;
		}
		AddColorHash(ref hash, GetWarningBackgroundColor(item, viewModel));
		switch (item.PresentationType)
		{
		case DashboardItemTypes.Gauge:
			AddGaugeState(ref hash, item, viewModel);
			break;
		case DashboardItemTypes.LinearGauge:
			AddGaugeState(ref hash, item, viewModel);
			break;
		case DashboardItemTypes.Chart:
			AddChartState(ref hash, item, viewModel);
			break;
		case DashboardItemTypes.MultiPidBarChart:
			AddBarChartState(ref hash, item, viewModel, mode == CarDashboardRenderMode.Detail);
			break;
		case DashboardItemTypes.Action:
			AddColorHash(ref hash, viewModel.TitleTextColor.ToSKColor());
			break;
		default:
			AddTextState(ref hash, item, viewModel);
			break;
		}
		return hash;
	}

	private static void AddTextState(ref ulong hash, CarDashboardRenderItem item, DashboardItemViewModel vm)
	{
		LiveDataChartModelV2 liveDataChartModelV = item.Model ?? vm.FirstLiveDataModel;
		if (liveDataChartModelV != null)
		{
			AddModelValueState(ref hash, liveDataChartModelV, includeItemColor: false);
			AddColorHash(ref hash, GetValueColor(item, vm));
			AddColorHash(ref hash, vm.UnitsTextColor.ToSKColor());
		}
	}

	private static void AddGaugeState(ref ulong hash, CarDashboardRenderItem item, DashboardItemViewModel vm)
	{
		AddDoubleHash(ref hash, vm.Minimum);
		AddDoubleHash(ref hash, vm.Maximum);
		AddHash(ref hash, vm.LinearOrientationHorizontal);
		AddColorHash(ref hash, vm.GaugeRimColor.ToSKColor());
		AddColorHash(ref hash, vm.ValueColor.ToSKColor());
		AddColorHash(ref hash, vm.UnitsTextColor.ToSKColor());
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		AddHash(ref hash, liveDataModels?.Count ?? 0);
		if (liveDataModels != null)
		{
			for (int num = 0; num < liveDataModels.Count; num++)
			{
				AddModelValueState(ref hash, liveDataModels[num], includeItemColor: true);
			}
		}
	}

	private static void AddChartState(ref ulong hash, CarDashboardRenderItem item, DashboardItemViewModel vm)
	{
		AddColorHash(ref hash, vm.ChartGridLinesColor.ToSKColor());
		AddColorHash(ref hash, vm.ValueColor.ToSKColor());
		AddColorHash(ref hash, vm.UnitsTextColor.ToSKColor());
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		if (liveDataModels == null)
		{
			AddHash(ref hash, 0);
			return;
		}
		int num = Math.Min(liveDataModels.Count, 6);
		AddHash(ref hash, num);
		for (int num2 = 0; num2 < num; num2++)
		{
			LiveDataChartModelV2 liveDataChartModelV = liveDataModels[num2];
			AddModelValueState(ref hash, liveDataChartModelV, includeItemColor: true);
			ObservableRingBuffer<DoubleValueItem> values = liveDataChartModelV.Values;
			int num3 = values?.Count ?? 0;
			AddHash(ref hash, num3);
			if (values != null)
			{
				for (int num4 = 0; num4 < num3; num4++)
				{
					AddDoubleHash(ref hash, values[num4].SecondsAdded);
					AddDoubleHash(ref hash, values[num4].Value);
				}
			}
		}
	}

	private static void AddModelValueState(ref ulong hash, LiveDataChartModelV2 model, bool includeItemColor)
	{
		AddHash(ref hash, model.IsFloatPID);
		AddDoubleHash(ref hash, model.FloatValue);
		AddStringHash(ref hash, model.TextValue);
		AddStringHash(ref hash, model.Units);
		if (includeItemColor)
		{
			AddColorHash(ref hash, model.ItemColor.ToSKColor());
		}
	}

	private static void AddBarChartState(ref ulong hash, CarDashboardRenderItem item, DashboardItemViewModel vm, bool detail)
	{
		AddHash(ref hash, vm.UseCustomMinMax);
		AddDoubleHash(ref hash, vm.Minimum);
		AddDoubleHash(ref hash, vm.Maximum);
		AddHash(ref hash, vm.MultichartUseSharedColor);
		AddColorHash(ref hash, vm.MultichartSharedColor.ToSKColor());
		AddColorHash(ref hash, vm.ValueColor.ToSKColor());
		AddColorHash(ref hash, vm.UnitsTextColor.ToSKColor());
		ObservableCollection<LiveDataChartModelV2> liveDataModels = vm.LiveDataModels;
		if (liveDataModels == null)
		{
			AddHash(ref hash, 0);
			return;
		}
		int num = Math.Min(liveDataModels.Count, detail ? 30 : 14);
		AddHash(ref hash, num);
		for (int num2 = 0; num2 < num; num2++)
		{
			AddModelValueState(ref hash, liveDataModels[num2], includeItemColor: true);
		}
	}

	private static void AddHash(ref ulong hash, bool value)
	{
		AddHash(ref hash, (ulong)(value ? 1 : 0));
	}

	private static void AddHash(ref ulong hash, int value)
	{
		AddHash(ref hash, (uint)value);
	}

	private static void AddHash(ref ulong hash, ulong value)
	{
		hash ^= value;
		hash *= 1099511628211uL;
	}

	private static void AddDoubleHash(ref ulong hash, double value)
	{
		AddHash(ref hash, (ulong)BitConverter.DoubleToInt64Bits(value));
	}

	private static void AddStringHash(ref ulong hash, string? value)
	{
		if (value == null)
		{
			AddHash(ref hash, 0uL);
			return;
		}
		AddHash(ref hash, value.Length);
		for (int num = 0; num < value.Length; num++)
		{
			AddHash(ref hash, value[num]);
		}
	}

	private static void AddColorHash(ref ulong hash, SKColor color)
	{
		AddHash(ref hash, color.Red);
		AddHash(ref hash, color.Green);
		AddHash(ref hash, color.Blue);
		AddHash(ref hash, color.Alpha);
	}
}
