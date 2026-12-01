using SkiaSharp;

namespace CarScannerMaui.Controls;

internal sealed class GaugeLayout
{
	public float Width;

	public float Height;

	public float Size;

	public float Cx;

	public float Cy;

	public float StartAngle;

	public float SweepAngle;

	public double Min;

	public double Max;

	public double Interval;

	public float ScaleRadius;

	public float RimWidth;

	public SKRect ScaleRect;

	public float MajorTickStroke;

	public float RangeWidth;

	public float RangeRadius;

	public float TickLenMajor;

	public float TickLenMinor;

	public float TickStroke;

	public float LabelFontSize;

	public float LabelRadForLayout;

	public float LabelBaseGap;

	public float LabelTopBias;

	public float LabelGapFactor;

	public int StepsCeil;

	public int LabelStep;

	public float ValueFontSize;

	public float TitleFontSize;

	public float UnitsFontSize;

	public float ValueTextY;

	public float ValueTextXOffset;

	public float FillWidth;

	public float ProgressRadius;

	public SKRect ProgressRect;

	public float NeedleWidth;

	public float NeedleTipRadius;

	public float MinMaxRadius;

	public float MarkerSize;

	public bool IsFullCircle;

	public float RadiusInner;

	public float RadiusOuter;

	public float InnerBgRadius;

	public bool SkipMaxLabel;
}
