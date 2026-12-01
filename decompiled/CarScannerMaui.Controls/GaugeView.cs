using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using SkiaSharp;
using SkiaSharp.HarfBuzz;
using SkiaSharp.Views.Maui;
using SkiaSharp.Views.Maui.Controls;

namespace CarScannerMaui.Controls;

public class GaugeView : SKCanvasView, IDisposable
{
	private enum MultiTextRunKind
	{
		Value,
		Units,
		Separator
	}

	private struct MultiTextRun
	{
		public string Text;

		public MultiTextRunKind Kind;

		public SKColor Color;

		public float Advance;
	}

	private sealed class ShaderPaintState
	{
		public ShadersCollection ShaderType;

		public SKColor Color;

		public SKColorFilter Filter;

		public bool HasShader;

		public bool Initialized;
	}

	private struct LineDef
	{
		public string Text;

		public SKFont Font;

		public SKPaint Paint;
	}

	private class NeedleState
	{
		public double Current;

		public double Target;
	}

	public static readonly BindableProperty ViewModelProperty = BindableProperty.Create("ViewModel", typeof(DashboardItemViewModel), typeof(GaugeView), null, BindingMode.OneWay, null, OnViewModelChanged);

	private IFrameTicker _ticker;

	private bool _ownsTicker;

	private DashboardItemViewModel _lastViewModel;

	private INotifyCollectionChanged? _subscribedCollection;

	private bool _isDisposed;

	private float scale = 1f;

	private float ScaleRadiusFactor = 0.49f;

	private SKColor GaugeRimColor;

	private SKColor GaugeTickColor;

	private SKColor GaugeLabelColor;

	private SKColor GaugeKnobColor;

	private SKColor MinMaxPointersColor;

	private SKColor ValueColor;

	private SKColor TitleTextColor;

	private SKColor UnitsTextColor;

	private SKColor GaugeInnerBackground;

	private SKColor GaugeBlueRangeColor;

	private SKColor GaugeGreenRangeColor;

	private SKColor GaugeRedRangeColor;

	private SKPaint Paint_DrawGaugeRange;

	private SKPaint Paint_DrawScale;

	private SKPaint Paint_Ticks;

	private SKPaint Paint_Labels;

	private SKPaint Paint_Needle;

	private SKPaint Paint_Fill;

	private SKPaint Paint_NeedleKnob;

	private SKPaint Paint_MinMax;

	private SKPaint Paint_Value;

	private SKPaint Paint_Title;

	private SKPaint Paint_InnerBackground;

	private SKPaint Paint_Units;

	private SKPaint Paint_MultiValue;

	private SKPaint Paint_MultiUnits;

	private SKPaint Paint_MultiSeparator;

	private readonly SKFont Font_Labels = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKFont Font_Value = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKFont Font_Title = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKFont Font_Units = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKFont Font_MultiValue = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKFont Font_MultiUnits = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private readonly SKFont Font_MultiSeparator = new SKFont(SKTypeface.Default)
	{
		Edging = SKFontEdging.Antialias
	};

	private const string MultiValueSeparatorText = " / ";

	private const string MultiValueSpaceText = " ";

	private readonly List<MultiTextRun> _multiTextRuns = new List<MultiTextRun>(16);

	private readonly SKPath _pathGeneral = new SKPath();

	private readonly SKPath _pathPointer = new SKPath();

	private readonly Dictionary<SKPaint, ShaderPaintState> _shaderPaintStates = new Dictionary<SKPaint, ShaderPaintState>();

	private GaugeLayout _layout = new GaugeLayout();

	private List<LineDef> lines_TVU;

	private const float lineSpacing = 1.35f;

	private readonly Dictionary<nint, SKShaper> _shaperCache = new Dictionary<nint, SKShaper>();

	private readonly Dictionary<LiveDataChartModelV2, NeedleState> _needleStates = new Dictionary<LiveDataChartModelV2, NeedleState>();

	private double _lastTickSec;

	private readonly Stopwatch _clock = Stopwatch.StartNew();

	public DashboardItemViewModel ViewModel
	{
		get
		{
			return (DashboardItemViewModel)GetValue(ViewModelProperty);
		}
		set
		{
			SetValue(ViewModelProperty, value);
		}
	}

	public GaugeView()
	{
		EnableTouchEvents = false;
	}

	protected override void OnHandlerChanged()
	{
		base.OnHandlerChanged();
		if (Handler == null || _isDisposed)
		{
			return;
		}
		if (_ticker == null)
		{
			if (OperatingSystem.IsAndroid())
			{
				_ticker = PlatformHelper.DroidService.CreateFrameTicker();
			}
			else if (OperatingSystem.IsIOS())
			{
				_ticker = PlatformHelper.IOSService.CreateFrameTicker();
			}
			else
			{
				IDispatcher dispatcher = Dispatcher ?? Application.Current?.Dispatcher;
				if (dispatcher != null)
				{
					_ticker = new DispatcherTicker(dispatcher);
				}
			}
			if (_ticker != null)
			{
				_ownsTicker = true;
				_ticker.Tick += OnFrameTick;
			}
		}
		SubscribeViewModel(ViewModel);
		UpdateColors();
		InvalidateSurface();
	}

	private void DisposeTicker()
	{
		IFrameTicker ticker = _ticker;
		_ticker = null;
		if (ticker == null)
		{
			_ownsTicker = false;
			return;
		}
		try
		{
			ticker.Tick -= OnFrameTick;
		}
		catch
		{
		}
		try
		{
			ticker.Stop();
		}
		catch
		{
		}
		if (_ownsTicker)
		{
			try
			{
				ticker.Dispose();
			}
			catch
			{
			}
		}
		_ownsTicker = false;
	}

	protected override void OnHandlerChanging(HandlerChangingEventArgs args)
	{
		SubscribeViewModel(null);
		DisposeTicker();
		base.OnHandlerChanging(args);
	}

	private void OnFrameTick(double dt)
	{
		if (!MainThread.IsMainThread)
		{
			IFrameTicker ticker = _ticker;
			MainThread.BeginInvokeOnMainThread(() =>
			{
				if (_ticker == ticker)
				{
					OnFrameTick(dt);
				}
			});
		}
		else if (!_isDisposed && Handler != null && _lastViewModel != null)
		{
			StepAnimation(dt);
			InvalidateSurface();
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private double NormalizeGaugeValue(double value)
	{
		if (double.IsFinite(value))
		{
			return value;
		}
		double num = ViewModel?.Minimum ?? 0.0;
		double num2 = ViewModel?.Maximum ?? 0.0;
		double result = Math.Min(num, num2);
		double result2 = Math.Max(num, num2);
		if (!double.IsFinite(result))
		{
			if (double.IsFinite(num))
			{
				result = num;
			}
			else
			{
				result = (double.IsFinite(num2) ? num2 : 0.0);
			}
		}
		if (!double.IsFinite(result2))
		{
			if (double.IsFinite(num2))
			{
				result2 = num2;
			}
			else
			{
				result2 = (double.IsFinite(num) ? num : 0.0);
			}
		}
		if (!double.IsPositiveInfinity(value))
		{
			return result;
		}
		return result2;
	}

	private void StepAnimation(double dt)
	{
		if (dt < 0.0)
		{
			dt = 0.0;
		}
		if (dt > 1.0 / 15.0)
		{
			dt = 1.0 / 15.0;
		}
		bool flag = ViewModel?.AnimateNeedle ?? true;
		if (ViewModel?.LiveDataModels != null)
		{
			foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
			{
				if (!_needleStates.TryGetValue(liveDataModel, out NeedleState value))
				{
					double num = NormalizeGaugeValue(liveDataModel.FloatValue);
					Dictionary<LiveDataChartModelV2, NeedleState> needleStates = _needleStates;
					NeedleState needleState = new NeedleState
					{
						Current = num,
						Target = num
					};
					value = needleState;
					needleStates[liveDataModel] = needleState;
				}
				double target = NormalizeGaugeValue(liveDataModel.FloatValue);
				if (flag)
				{
					value.Target = target;
				}
				else
				{
					value.Current = (value.Target = target);
				}
			}
		}
		if (!flag)
		{
			return;
		}
		double num2 = Math.Max((ViewModel?.AnimationSpeedMs ?? 180.0) / 1000.0, 0.06);
		double num3 = 1.0 - Math.Exp((0.0 - dt) / num2);
		bool flag2 = false;
		foreach (NeedleState value2 in _needleStates.Values)
		{
			double num4 = value2.Target - value2.Current;
			if (!(Math.Abs(num4) < 0.0001))
			{
				value2.Current += num4 * num3;
				if (Math.Abs(value2.Target - value2.Current) >= 0.0001)
				{
					flag2 = true;
				}
				else
				{
					value2.Current = value2.Target;
				}
			}
		}
		if (!flag2)
		{
			_ticker?.Stop();
		}
	}

	private void UpdateColors()
	{
		if (ViewModel != null)
		{
			GaugeRimColor = ViewModel.GaugeRimColor.ToSKColor();
			GaugeTickColor = ViewModel.GaugeTickColor.ToSKColor();
			GaugeLabelColor = ViewModel.GaugeLabelColor.ToSKColor();
			GaugeKnobColor = ViewModel.GaugeKnobColor.ToSKColor();
			MinMaxPointersColor = ViewModel.MinMaxPointersColor.ToSKColor();
			ValueColor = ViewModel.ValueColor.ToSKColor();
			TitleTextColor = ViewModel.TitleTextColor.ToSKColor();
			UnitsTextColor = ViewModel.UnitsTextColor.ToSKColor();
			GaugeInnerBackground = ViewModel.GaugeInnerBackgroundColor.ToSKColor();
			GaugeBlueRangeColor = ViewModel.GaugeBlueRangeColor.ToSKColor();
			GaugeGreenRangeColor = ViewModel.GaugeGreenRangeColor.ToSKColor();
			GaugeRedRangeColor = ViewModel.GaugeRedRangeColor.ToSKColor();
		}
	}

	private void UpdateShaders()
	{
		UpdateShader(ref Paint_DrawScale, ViewModel.GaugeRimShader, GaugeRimColor);
		UpdateShader(ref Paint_InnerBackground, ViewModel.GaugeInnerBackgroundShader, GaugeInnerBackground);
		UpdateShader(ref Paint_NeedleKnob, ViewModel.GaugeKnobShader, GaugeKnobColor);
	}

	private void UpdateShader(ref SKPaint paint, ShadersCollection shaderType, SKColor color)
	{
		if (paint == null)
		{
			paint = new SKPaint();
		}
		if (!_shaderPaintStates.TryGetValue(paint, out ShaderPaintState value))
		{
			value = new ShaderPaintState();
			_shaderPaintStates.Add(paint, value);
		}
		if (!value.Initialized || !EqualityComparer<ShadersCollection>.Default.Equals(value.ShaderType, shaderType) || !(value.Color == color))
		{
			if (!value.Initialized || !EqualityComparer<ShadersCollection>.Default.Equals(value.ShaderType, shaderType))
			{
				SKShader shader = SKShadersCollection.GetShader(shaderType);
				paint.Shader = shader;
				value.HasShader = shader != null;
			}
			SKColorFilter sKColorFilter = (value.HasShader ? SKColorFilter.CreateBlendMode(color, SKBlendMode.Multiply) : null);
			paint.ColorFilter = sKColorFilter;
			value.Filter?.Dispose();
			value.Filter = sKColorFilter;
			value.ShaderType = shaderType;
			value.Color = color;
			value.Initialized = true;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static float FromPerMille(double perMille, float basis, float fallback)
	{
		if (!(perMille > 0.0))
		{
			return fallback;
		}
		return basis * (float)(perMille / 1000.0);
	}

	private static void OnViewModelChanged(BindableObject bindable, object oldValue, object newValue)
	{
		if (!(bindable is GaugeView gaugeView))
		{
			return;
		}
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnViewModelChanged(bindable, oldValue, newValue);
			});
		}
		else if (!gaugeView._isDisposed && gaugeView.ViewModel == newValue)
		{
			gaugeView.SubscribeViewModel((gaugeView.Handler != null) ? (newValue as DashboardItemViewModel) : null);
			gaugeView.UpdateColors();
			if (gaugeView.Handler != null)
			{
				gaugeView.InvalidateSurface();
			}
		}
	}

	private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnViewModelPropertyChanged(sender, e);
			});
		}
		else
		{
			if (_isDisposed || Handler == null || sender != _lastViewModel)
			{
				return;
			}
			string propertyName = e.PropertyName;
			if (propertyName == null)
			{
				return;
			}
			switch (propertyName.Length)
			{
			default:
				return;
			case 14:
				switch (propertyName[5])
				{
				default:
					return;
				case 'a':
					if (propertyName == "LiveDataModels")
					{
						SubscribeViewModel(ViewModel);
						InvalidateSurface();
					}
					return;
				case 'T':
					break;
				case 'K':
					goto IL_0308;
				case 'R':
					goto IL_0319;
				case 'S':
					goto IL_032a;
				case 'm':
					goto IL_033b;
				}
				switch (propertyName)
				{
				default:
					return;
				case "GaugeTickColor":
				case "TitleTextColor":
				case "UnitsTextColor":
					break;
				}
				goto IL_0677;
			case 15:
			{
				char c2 = propertyName[5];
				if (c2 != 'K')
				{
					if (c2 != 'L')
					{
						if (c2 != 'T' || !(propertyName == "GaugeTickLength"))
						{
							return;
						}
						break;
					}
					if (!(propertyName == "GaugeLabelColor"))
					{
						return;
					}
				}
				else if (!(propertyName == "GaugeKnobShader"))
				{
					return;
				}
				goto IL_0677;
			}
			case 19:
			{
				char c2 = propertyName[5];
				if (c2 != 'B')
				{
					if (c2 == 'L')
					{
						if (!(propertyName == "GaugeLabelGapFactor"))
						{
							return;
						}
						break;
					}
					if (c2 != 'x' || !(propertyName == "MinMaxPointersColor"))
					{
						return;
					}
				}
				else if (!(propertyName == "GaugeBlueRangeColor"))
				{
					return;
				}
				goto IL_0677;
			}
			case 25:
			{
				char c2 = propertyName[5];
				if ((uint)c2 <= 73u)
				{
					if (c2 != 'G')
					{
						if (c2 != 'I' || !(propertyName == "GaugeInnerBackgroundColor"))
						{
							return;
						}
						goto IL_0677;
					}
					if (!(propertyName == "GaugeGreenRangeStartValue"))
					{
						return;
					}
					break;
				}
				switch (c2)
				{
				default:
					return;
				case 'l':
					if (!(propertyName == "CiruclarGaugePointerWidth"))
					{
						return;
					}
					break;
				case 'N':
					if (!(propertyName == "GaugeNeedleKnobWidthRatio"))
					{
						return;
					}
					break;
				}
				break;
			}
			case 20:
			{
				char c2 = propertyName[6];
				if ((uint)c2 <= 101u)
				{
					switch (c2)
					{
					default:
						return;
					case 'e':
						if (!(propertyName == "GaugeRedRangeVisible"))
						{
							return;
						}
						break;
					case 'a':
						if (!(propertyName == "GaugeRangesThickness"))
						{
							return;
						}
						break;
					}
					break;
				}
				if (c2 != 'i')
				{
					if (c2 != 'r' || !(propertyName == "GaugeGreenRangeColor"))
					{
						return;
					}
					goto IL_0677;
				}
				if (!(propertyName == "GaugeMinorTicksCount"))
				{
					return;
				}
				break;
			}
			case 18:
				switch (propertyName[7])
				{
				default:
					return;
				case 'd':
					break;
				case 'b':
					goto IL_045c;
				case 'M':
					goto IL_046d;
				case 'v':
					goto IL_047e;
				case 'c':
					goto IL_048f;
				}
				if (!(propertyName == "GaugeRedRangeColor"))
				{
					return;
				}
				goto IL_0677;
			case 13:
				switch (propertyName[0])
				{
				default:
					return;
				case 'G':
					break;
				case 'V':
					goto IL_04b1;
				case 'T':
					goto IL_04d2;
				case 'U':
					goto IL_04f3;
				case 'A':
				{
					if (!(propertyName == "AnimateNeedle"))
					{
						return;
					}
					DashboardItemViewModel viewModel = ViewModel;
					if (viewModel != null && !viewModel.AnimateNeedle && ViewModel.LiveDataModels != null)
					{
						foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
						{
							if (!_needleStates.TryGetValue(liveDataModel, out NeedleState value))
							{
								value = (_needleStates[liveDataModel] = new NeedleState());
							}
							double target = NormalizeGaugeValue(liveDataModel.FloatValue);
							value.Current = (value.Target = target);
						}
						IFrameTicker ticker = _ticker;
						if (ticker != null && ticker.IsRunning)
						{
							_ticker.Stop();
						}
					}
					InvalidateSurface();
					return;
				}
				}
				if (!(propertyName == "GaugeRimColor"))
				{
					return;
				}
				goto IL_0677;
			case 21:
				switch (propertyName[5])
				{
				default:
					return;
				case 'l':
					if (!(propertyName == "CiruclarGaugeRimWidth"))
					{
						return;
					}
					break;
				case 'B':
					if (!(propertyName == "GaugeBlueRangeVisible"))
					{
						return;
					}
					break;
				case 'R':
					if (!(propertyName == "GaugeRedRangeEndValue"))
					{
						return;
					}
					break;
				}
				break;
			case 7:
				switch (propertyName[1])
				{
				default:
					return;
				case 'i':
					if (!(propertyName == "Minimum"))
					{
						return;
					}
					break;
				case 'a':
					if (!(propertyName == "Maximum"))
					{
						return;
					}
					break;
				}
				break;
			case 17:
				switch (propertyName[0])
				{
				default:
					return;
				case 'U':
					if (!(propertyName == "UseCustomInterval"))
					{
						return;
					}
					break;
				case 'G':
					if (!(propertyName == "GaugeNeedleShader"))
					{
						return;
					}
					break;
				}
				break;
			case 22:
				switch (propertyName[5])
				{
				default:
					return;
				case 'B':
					if (!(propertyName == "GaugeBlueRangeEndValue"))
					{
						return;
					}
					break;
				case 'G':
					if (!(propertyName == "GaugeGreenRangeVisible"))
					{
						return;
					}
					break;
				}
				break;
			case 23:
				switch (propertyName[5])
				{
				default:
					return;
				case 'G':
					if (!(propertyName == "GaugeGreenRangeEndValue"))
					{
						return;
					}
					break;
				case 'R':
					if (!(propertyName == "GaugeRedRangeStartValue"))
					{
						return;
					}
					break;
				}
				break;
			case 16:
				switch (propertyName[9])
				{
				default:
					return;
				case 'l':
					if (!(propertyName == "GaugeNeedleStyle"))
					{
						return;
					}
					break;
				case 'S':
					if (!(propertyName == "AnimationSpeedMs"))
					{
						return;
					}
					break;
				case 'X':
					if (!(propertyName == "GaugeTextXOffset"))
					{
						return;
					}
					break;
				case 'Y':
					if (!(propertyName == "GaugeTextYOffset"))
					{
						return;
					}
					break;
				}
				break;
			case 10:
				if (!(propertyName == "ValueColor"))
				{
					return;
				}
				goto IL_0677;
			case 26:
				if (!(propertyName == "GaugeInnerBackgroundShader"))
				{
					return;
				}
				goto IL_0677;
			case 24:
				if (!(propertyName == "GaugeBlueRangeStartValue"))
				{
					return;
				}
				break;
			case 12:
				if (!(propertyName == "DoubleFormat"))
				{
					return;
				}
				break;
			case 5:
				if (!(propertyName == "Title"))
				{
					return;
				}
				break;
			case 29:
				if (!(propertyName == "ProgressFillWithPointerLength"))
				{
					return;
				}
				break;
			case 6:
			case 8:
			case 9:
			case 11:
			case 27:
			case 28:
				return;
				IL_04f3:
				if (!(propertyName == "UnitsFontSize") && !(propertyName == "UnitsFontName"))
				{
					return;
				}
				break;
				IL_04d2:
				if (!(propertyName == "TitleFontSize") && !(propertyName == "TitleFontName"))
				{
					return;
				}
				break;
				IL_04b1:
				if (!(propertyName == "ValueFontSize") && !(propertyName == "ValueFontName"))
				{
					return;
				}
				break;
				IL_0677:
				UpdateColors();
				UpdateShaders();
				InvalidateSurface();
				return;
				IL_0319:
				if (!(propertyName == "GaugeRimShader"))
				{
					return;
				}
				goto IL_0677;
				IL_048f:
				if (!(propertyName == "GaugeTickThickness"))
				{
					return;
				}
				break;
				IL_047e:
				if (!(propertyName == "FirstLiveDataModel"))
				{
					return;
				}
				break;
				IL_046d:
				if (!(propertyName == "ShowMinMaxPointers"))
				{
					return;
				}
				break;
				IL_045c:
				if (!(propertyName == "GaugeLabelFontSize"))
				{
					return;
				}
				break;
				IL_033b:
				if (!(propertyName == "CustomInterval"))
				{
					return;
				}
				break;
				IL_032a:
				if (!(propertyName == "GaugeShapeType"))
				{
					return;
				}
				break;
				IL_0308:
				if (!(propertyName == "GaugeKnobColor"))
				{
					return;
				}
				goto IL_0677;
			}
			InvalidateSurface();
		}
	}

	private void UpdateLayout(SKImageInfo info)
	{
		_layout.Width = info.Width;
		_layout.Height = info.Height;
		_layout.Size = Math.Min(_layout.Width, _layout.Height);
		float num = (float)((Width > 0.0) ? Width : ((double)info.Width));
		float num2 = (float)((Height > 0.0) ? Height : ((double)info.Height));
		float num3 = (float)info.Width / num;
		float num4 = (float)info.Height / num2;
		scale = MathF.Min(num3, num4);
		_layout.Min = ViewModel.Minimum;
		_layout.Max = ViewModel.Maximum;
		_layout.Interval = (ViewModel.UseCustomInterval ? ViewModel.CustomInterval : CalculateAutoInterval(_layout.Min, _layout.Max));
		GetScaleAngles(ViewModel.GaugeShapeType, out _layout.StartAngle, out _layout.SweepAngle);
		float cx = _layout.Width / 2f;
		float cy = _layout.Height / 2f;
		_layout.RimWidth = _layout.Size * (float)(ViewModel.CiruclarGaugeRimWidth / 1000.0);
		if (_layout.RimWidth <= 0f)
		{
			_layout.RimWidth = Math.Max(4f, _layout.Size * 0.025f);
		}
		float num5 = _layout.Size * ScaleRadiusFactor;
		GetGaugeCenter(ViewModel.GaugeShapeType, cx, cy, num5, out _layout.Cx, out _layout.Cy);
		_layout.ScaleRadius = GetScaleRadiusInsideCanvas(num5);
		_layout.ScaleRect = new SKRect(_layout.Cx - _layout.ScaleRadius, _layout.Cy - _layout.ScaleRadius, _layout.Cx + _layout.ScaleRadius, _layout.Cy + _layout.ScaleRadius);
		_layout.MajorTickStroke = Math.Max(2f, _layout.Size * 0.01f);
		_layout.RadiusInner = _layout.ScaleRadius - _layout.RimWidth * 0.5f;
		_layout.RadiusOuter = _layout.ScaleRadius + _layout.RimWidth * 0.5f;
		float fallback = _layout.Size * 0.07f;
		_layout.RangeWidth = FromPerMille(ViewModel.GaugeRangesThickness, _layout.Size, fallback);
		_layout.RangeRadius = _layout.RadiusInner - _layout.RangeWidth * 0.5f;
		float fallback2 = _layout.Size * 0.05f + _layout.RimWidth / 2f;
		float fallback3 = Math.Max(2f, _layout.Size * 0.01f);
		_layout.TickLenMajor = FromPerMille(ViewModel.GaugeTickLength, _layout.Size, fallback2);
		_layout.TickLenMinor = _layout.TickLenMajor * 0.5f;
		_layout.TickStroke = Math.Max(1f, FromPerMille(ViewModel.GaugeTickThickness, _layout.Size, fallback3));
		_layout.LabelFontSize = (float)(ViewModel?.GaugeLabelFontSize ?? 12.0) * scale;
		float num6 = 1.5f;
		if (ViewModel != null && ViewModel.GaugeLabelGapFactor > 0.0)
		{
			num6 = (float)ViewModel.GaugeLabelGapFactor;
		}
		_layout.LabelBaseGap = _layout.LabelFontSize * num6;
		_layout.LabelTopBias = _layout.LabelFontSize * -0.1f;
		_layout.LabelGapFactor = 0.75f;
		_layout.LabelRadForLayout = _layout.ScaleRadius - _layout.TickLenMajor - _layout.LabelFontSize * _layout.LabelGapFactor;
		_layout.StepsCeil = (int)Math.Ceiling((_layout.Max - _layout.Min) / _layout.Interval);
		double num7 = _layout.Max - _layout.Min;
		double num8 = Math.Floor(num7 / _layout.Interval);
		double num9 = num7 - num8 * _layout.Interval;
		_layout.SkipMaxLabel = num9 > 0.0 && num9 < 0.55 * _layout.Interval;
		if (Paint_Labels == null)
		{
			Paint_Labels = new SKPaint();
		}
		Font_Labels.Size = _layout.LabelFontSize;
		Paint_Labels.IsAntialias = true;
		float num10 = 0f;
		int num11 = Math.Max(0, _layout.StepsCeil);
		int num12 = num11 / 2;
		Span<int> span = stackalloc int[3] { 0, num12, num11 };
		int num13 = -1;
		for (int num14 = 0; num14 < span.Length; num14++)
		{
			int num15 = span[num14];
			if (num15 != num13)
			{
				num13 = num15;
				string text = ((num15 == num11) ? _layout.Max : (_layout.Min + _layout.Interval * (double)num15)).ToString(ViewModel?.DoubleFormat ?? "0.##");
				float num16 = Font_Labels.MeasureText(text, Paint_Labels);
				if (num16 > num10)
				{
					num10 = num16;
				}
			}
		}
		float num17 = _layout.SweepAngle / (float)Math.Max(1, _layout.StepsCeil) * ((float)Math.PI / 180f);
		float num18 = Math.Max(1f, _layout.LabelRadForLayout * num17);
		float num19 = num10 + Math.Max(4f, _layout.LabelFontSize * 0.25f);
		_layout.LabelStep = Math.Clamp((int)Math.Ceiling(num19 / num18), 1, Math.Max(1, _layout.StepsCeil));
		_layout.ValueFontSize = (float)(ViewModel?.ValueFontSize ?? 32.0) * scale;
		_layout.TitleFontSize = ((ViewModel != null && ViewModel.DashboardItemTitlePosition == DashboardItemTitlePositions.Inside) ? ((float)ViewModel.TitleFontSize * scale) : 0f);
		_layout.UnitsFontSize = (float)(ViewModel?.UnitsFontSize ?? 16.0) * scale;
		_layout.ValueTextY = GetValueTextY(_layout.Cy, _layout.ScaleRadius);
		_layout.ValueTextXOffset = GetValueTextX(_layout.ScaleRadius);
		_layout.ValueTextY = 0f;
		_layout.ValueTextXOffset = 0f;
		_layout.FillWidth = ((ViewModel != null) ? (_layout.Size * (float)(ViewModel.CiruclarGaugePointerWidth / 1000.0)) : Math.Max(6f, _layout.Size * 0.0375f));
		_layout.ProgressRadius = _layout.ScaleRadius;
		_layout.ProgressRect = new SKRect(_layout.Cx - _layout.ProgressRadius, _layout.Cy - _layout.ProgressRadius, _layout.Cx + _layout.ProgressRadius, _layout.Cy + _layout.ProgressRadius);
		_layout.NeedleWidth = Math.Max(6f, _layout.Size * 0.04f);
		_layout.NeedleTipRadius = _layout.Size * 0.4f - _layout.RimWidth / 2f;
		_layout.MinMaxRadius = _layout.RadiusInner;
		_layout.MarkerSize = Math.Max(4f, _layout.Size * 0.04f);
		_layout.IsFullCircle = Math.Abs(_layout.SweepAngle) >= 359.9f;
		_layout.InnerBgRadius = (_layout.IsFullCircle ? _layout.RadiusInner : _layout.RadiusOuter);
	}

	private float GetScaleRadiusInsideCanvas(float requestedRadius)
	{
		float num = _layout.RimWidth * 0.5f + 1f;
		return MathF.Max(0f, MathF.Min(requestedRadius, ViewModel.GaugeShapeType switch
		{
			GaugeShapeType.HalfTop => MathF.Min(MathF.Min(_layout.Cx, _layout.Width - _layout.Cx), _layout.Cy), 
			GaugeShapeType.HalfBottom => MathF.Min(MathF.Min(_layout.Cx, _layout.Width - _layout.Cx), _layout.Height - _layout.Cy), 
			GaugeShapeType.HalfLeft => MathF.Min(_layout.Cx, MathF.Min(_layout.Cy, _layout.Height - _layout.Cy)), 
			GaugeShapeType.HalfRight => MathF.Min(_layout.Width - _layout.Cx, MathF.Min(_layout.Cy, _layout.Height - _layout.Cy)), 
			_ => MathF.Min(MathF.Min(_layout.Cx, _layout.Width - _layout.Cx), MathF.Min(_layout.Cy, _layout.Height - _layout.Cy)), 
		} - num));
	}

	protected override void OnPaintSurface(SKPaintSurfaceEventArgs e)
	{
		if (_isDisposed)
		{
			return;
		}
		base.OnPaintSurface(e);
		SKImageInfo info = e.Info;
		if (info.Width > 0 && info.Height > 0 && (long)info.Width * (long)info.Height <= 16777216)
		{
			SKCanvas canvas = e.Surface.Canvas;
			canvas.Clear();
			if (ViewModel != null)
			{
				UpdateColors();
				UpdateShaders();
				UpdateLayout(e.Info);
				DrawInnerBackground(canvas);
				DrawGaugeRanges(canvas);
				DrawTicksAndLabels(canvas);
				DrawScale(canvas);
				DrawNeedles(canvas);
				DrawNeedleKnob(canvas);
				DrawMinMaxMarkers(canvas);
				DrawTexts(canvas);
			}
		}
	}

	private void GetGaugeCenter(GaugeShapeType shapeType, float cx0, float cy0, float radius, out float cx, out float cy)
	{
		cx = cx0;
		cy = cy0;
		switch (shapeType)
		{
		case GaugeShapeType.HalfTop:
			cy = cy0 + radius / 2f;
			break;
		case GaugeShapeType.HalfBottom:
			cy = cy0 - radius / 2f;
			break;
		case GaugeShapeType.HalfLeft:
			cx = cx0 + radius / 2f;
			break;
		case GaugeShapeType.HalfRight:
			cx = cx0 - radius / 2f;
			break;
		case GaugeShapeType.ThreeFourth:
			cx = cx0;
			cy = cy0;
			break;
		default:
			cx = cx0;
			cy = cy0;
			break;
		}
	}

	private void GetScaleAngles(GaugeShapeType shapeType, out float startAngle, out float sweepAngle)
	{
		switch (shapeType)
		{
		case GaugeShapeType.DefaultCircle:
			startAngle = 135f;
			sweepAngle = 270f;
			break;
		case GaugeShapeType.DefaultCircleRight:
			startAngle = 225f;
			sweepAngle = 270f;
			break;
		case GaugeShapeType.DefaultCircleLeft:
			startAngle = 45f;
			sweepAngle = 270f;
			break;
		case GaugeShapeType.HalfTop:
			startAngle = 180f;
			sweepAngle = 180f;
			break;
		case GaugeShapeType.HalfBottom:
			startAngle = 0f;
			sweepAngle = 180f;
			break;
		case GaugeShapeType.HalfLeft:
			startAngle = 90f;
			sweepAngle = 180f;
			break;
		case GaugeShapeType.HalfRight:
			startAngle = -90f;
			sweepAngle = 180f;
			break;
		case GaugeShapeType.ThreeFourth:
			startAngle = 90f;
			sweepAngle = 270f;
			break;
		default:
			startAngle = 135f;
			sweepAngle = 270f;
			break;
		}
	}

	private static double CalculateAutoInterval(double min, double max, int targetMajorTicks = 8)
	{
		double num = Math.Abs(max - min);
		if (num <= 0.0 || double.IsNaN(num) || double.IsInfinity(num))
		{
			return 1.0;
		}
		double num2 = num / (double)Math.Max(1, targetMajorTicks);
		double num3 = Math.Floor(Math.Log10(num2));
		double num4 = Math.Pow(10.0, num3);
		double frac = num2 / num4;
		double[] array = new double[5] { 1.0, 2.0, 2.5, 5.0, 10.0 };
		int num5 = Array.FindIndex(array, (double num9) => frac <= num9);
		if (num5 < 0)
		{
			num5 = array.Length - 1;
		}
		double num6 = array[num5] * num4;
		double num7 = Math.Floor(num / num6);
		double num8 = num - num7 * num6;
		if (num8 > 0.0 && num8 < 0.55 * num6 && num5 > 0)
		{
			num6 = array[num5 - 1] * num4;
		}
		if (num6 <= 0.0 || double.IsNaN(num6) || double.IsInfinity(num6))
		{
			num6 = 1.0;
		}
		return num6;
	}

	private void DrawGaugeRanges(SKCanvas canvas)
	{
		DashboardItemViewModel viewModel = ViewModel;
		if (viewModel == null || viewModel.GaugeNeedleStyle != GaugeNeedleStyle.ProgressFill || (!ViewModel.GaugeBlueRangeVisible && !ViewModel.GaugeGreenRangeVisible && !ViewModel.GaugeRedRangeVisible))
		{
			if (Paint_DrawGaugeRange == null)
			{
				Paint_DrawGaugeRange = new SKPaint();
			}
			Paint_DrawGaugeRange.Style = SKPaintStyle.Stroke;
			Paint_DrawGaugeRange.IsAntialias = true;
			Paint_DrawGaugeRange.StrokeCap = SKStrokeCap.Butt;
			Paint_DrawGaugeRange.StrokeWidth = _layout.RangeWidth;
			DrawGaugeRange(canvas, ViewModel.GaugeBlueRangeVisible, ViewModel.GaugeBlueRangeStartValue, ViewModel.GaugeBlueRangeEndValue, GaugeBlueRangeColor);
			DrawGaugeRange(canvas, ViewModel.GaugeGreenRangeVisible, ViewModel.GaugeGreenRangeStartValue, ViewModel.GaugeGreenRangeEndValue, GaugeGreenRangeColor);
			DrawGaugeRange(canvas, ViewModel.GaugeRedRangeVisible, ViewModel.GaugeRedRangeStartValue, ViewModel.GaugeRedRangeEndValue, GaugeRedRangeColor);
		}
	}

	private void DrawGaugeRange(SKCanvas canvas, bool visible, double start, double end, SKColor color)
	{
		if (!visible)
		{
			return;
		}
		double num = _layout.Max - _layout.Min;
		if (!(num <= 0.0))
		{
			double num2 = Math.Max(_layout.Min, Math.Min(_layout.Max, start));
			double num3 = Math.Max(_layout.Min, Math.Min(_layout.Max, end));
			if (num3 < num2)
			{
				double num4 = num3;
				num3 = num2;
				num2 = num4;
			}
			float num5 = (float)((num2 - _layout.Min) / num);
			float num6 = (float)((num3 - _layout.Min) / num);
			float num7 = _layout.StartAngle + _layout.SweepAngle * num5;
			float num8 = _layout.StartAngle + _layout.SweepAngle * num6 - num7;
			if (!((double)Math.Abs(num8) < 0.001))
			{
				Paint_DrawGaugeRange.Color = color;
				SKRect sKRect = new SKRect(_layout.Cx - _layout.RangeRadius, _layout.Cy - _layout.RangeRadius, _layout.Cx + _layout.RangeRadius, _layout.Cy + _layout.RangeRadius);
				canvas.DrawArc(sKRect, num7, num8, false, Paint_DrawGaugeRange);
			}
		}
	}

	private void DrawScale(SKCanvas canvas)
	{
		if (!(_layout.RimWidth <= 0f) && GaugeRimColor.Alpha != 0)
		{
			if (Paint_DrawScale == null)
			{
				UpdateShader(ref Paint_DrawScale, ViewModel.GaugeRimShader, GaugeRimColor);
			}
			Paint_DrawScale.Style = SKPaintStyle.Stroke;
			Paint_DrawScale.StrokeWidth = _layout.RimWidth;
			Paint_DrawScale.IsAntialias = true;
			Paint_DrawScale.Color = GaugeRimColor;
			Paint_DrawScale.StrokeCap = SKStrokeCap.Butt;
			float num = ((_layout.ScaleRadius > 0f) ? (_layout.MajorTickStroke * 0.5f / _layout.ScaleRadius * (180f / (float)Math.PI)) : 0f);
			float num2 = _layout.StartAngle - num;
			float num3 = _layout.SweepAngle + 2f * num;
			canvas.DrawArc(_layout.ScaleRect, num2, num3, false, Paint_DrawScale);
		}
	}

	private void DrawTicksAndLabels(SKCanvas canvas)
	{
		if (_layout.Interval <= 0.0)
		{
			return;
		}
		if (Paint_Ticks == null)
		{
			Paint_Ticks = new SKPaint();
		}
		Paint_Ticks.Style = SKPaintStyle.Stroke;
		Paint_Ticks.StrokeWidth = _layout.TickStroke;
		Paint_Ticks.IsAntialias = true;
		Paint_Ticks.Color = GaugeTickColor;
		Paint_Ticks.StrokeCap = SKStrokeCap.Square;
		if (Paint_Labels == null)
		{
			Paint_Labels = new SKPaint();
		}
		Font_Labels.Size = _layout.LabelFontSize;
		Paint_Labels.IsAntialias = true;
		Paint_Labels.Color = GaugeLabelColor;
		SKFontMetrics metrics = Font_Labels.Metrics;
		for (int num = 0; num <= _layout.StepsCeil; num++)
		{
			double num2 = ((num == _layout.StepsCeil) ? _layout.Max : (_layout.Min + _layout.Interval * (double)num));
			if (num2 > _layout.Max + 1E-08)
			{
				num2 = _layout.Max;
			}
			float num3 = (float)((num2 - _layout.Min) / (_layout.Max - _layout.Min));
			float num4 = _layout.StartAngle + _layout.SweepAngle * num3;
			float num5 = (float)(Math.PI / 180.0 * (double)num4);
			float num6 = _layout.Cx + (_layout.ScaleRadius - _layout.TickLenMajor) * (float)Math.Cos(num5);
			float num7 = _layout.Cy + (_layout.ScaleRadius - _layout.TickLenMajor) * (float)Math.Sin(num5);
			float num8 = _layout.Cx + _layout.ScaleRadius * (float)Math.Cos(num5);
			float num9 = _layout.Cy + _layout.ScaleRadius * (float)Math.Sin(num5);
			canvas.DrawLine(num6, num7, num8, num9, Paint_Ticks);
			if (num < _layout.StepsCeil)
			{
				DashboardItemViewModel viewModel = ViewModel;
				int num10 = ((viewModel != null) ? (viewModel.GaugeMinorTicksCount + 1) : 5);
				for (int num11 = 1; num11 < num10; num11++)
				{
					double num12 = num2 + _layout.Interval * (double)num11 / (double)num10;
					if (!(num12 >= _layout.Max))
					{
						float num13 = (float)((num12 - _layout.Min) / (_layout.Max - _layout.Min));
						float num14 = _layout.StartAngle + _layout.SweepAngle * num13;
						float num15 = (float)(Math.PI / 180.0 * (double)num14);
						float num16 = _layout.Cx + (_layout.ScaleRadius - _layout.TickLenMinor) * (float)Math.Cos(num15);
						float num17 = _layout.Cy + (_layout.ScaleRadius - _layout.TickLenMinor) * (float)Math.Sin(num15);
						float num18 = _layout.Cx + _layout.ScaleRadius * (float)Math.Cos(num15);
						float num19 = _layout.Cy + _layout.ScaleRadius * (float)Math.Sin(num15);
						canvas.DrawLine(num16, num17, num18, num19, Paint_Ticks);
					}
				}
			}
			bool flag = num == _layout.StepsCeil;
			string text = ViewModel?.DoubleFormat ?? "0.##";
			if (num % _layout.LabelStep == 0 || (flag && !_layout.SkipMaxLabel))
			{
				string text2 = num2.ToString(text, CultureInfo.InvariantCulture);
				float num20 = num4 % 360f;
				if (num20 < 0f)
				{
					num20 += 360f;
				}
				bool flag2 = num20 >= 220f && num20 <= 320f;
				float num21 = MathF.Pow(MathF.Max(0f, MathF.Cos(num5)), 2f);
				float num22 = num21 * (_layout.LabelFontSize * 0.25f);
				float num23 = 0f - MathF.Sin(num5);
				float num24 = MathF.Cos(num5);
				float num25 = num21 * (_layout.LabelFontSize * 0.18f);
				float num26 = _layout.ScaleRadius - _layout.TickLenMajor - (_layout.LabelBaseGap + num22) - (flag2 ? _layout.LabelTopBias : 0f);
				float num27 = _layout.Cx + num26 * (float)Math.Cos(num5) + num23 * num25;
				float num28 = _layout.Cy + num26 * (float)Math.Sin(num5) + num24 * num25 - (metrics.Ascent + metrics.Descent) * 0.5f;
				canvas.DrawText(text2, num27, num28, SKTextAlign.Center, Font_Labels, Paint_Labels);
			}
		}
	}

	private bool IsNeedleRoundBase(GaugeNeedleStyle needleStyle, GaugeShapeType shapeType)
	{
		if (needleStyle == GaugeNeedleStyle.WithCounterweight && (shapeType == GaugeShapeType.HalfTop || shapeType == GaugeShapeType.HalfBottom || shapeType == GaugeShapeType.HalfLeft || shapeType == GaugeShapeType.HalfRight))
		{
			return true;
		}
		return false;
	}

	private static bool IsInRange(double v, double start, double end)
	{
		double num = Math.Min(start, end);
		double num2 = Math.Max(start, end);
		if (v >= num)
		{
			return v <= num2;
		}
		return false;
	}

	private void DrawProgressRangeArc(SKCanvas canvas, float rel, bool visible, double startValue, double endValue, SKColor color)
	{
		if (!visible || rel <= 0f || ViewModel == null)
		{
			return;
		}
		double num = _layout.Min;
		double num2 = _layout.Max;
		if (!double.IsFinite(num) || !double.IsFinite(num2))
		{
			return;
		}
		if (num2 < num)
		{
			double num3 = num2;
			num2 = num;
			num = num3;
		}
		double num4 = num2 - num;
		if (num4 <= double.Epsilon)
		{
			return;
		}
		double value = num + num4 * (double)rel;
		value = Math.Clamp(value, num, num2);
		double val = Math.Min(startValue, endValue);
		double val2 = Math.Max(startValue, endValue);
		double num5 = Math.Max(val, num);
		double num6 = Math.Min(val2, value);
		if (!(num6 <= num5))
		{
			float num7 = (float)((num5 - num) / num4);
			float num8 = (float)((num6 - num) / num4) - num7;
			if (!(num8 <= 0.0001f))
			{
				float num9 = _layout.StartAngle + _layout.SweepAngle * num7;
				float num10 = _layout.SweepAngle * num8;
				UpdateShader(ref Paint_Fill, ViewModel.GaugeNeedleShader, color);
				Paint_Fill.Color = color;
				canvas.DrawArc(_layout.ProgressRect, num9, num10, false, Paint_Fill);
			}
		}
	}

	private void DrawNeedles(SKCanvas canvas)
	{
		if (ViewModel?.LiveDataModels == null || ViewModel.LiveDataModels.Count == 0)
		{
			return;
		}
		double num = _layout.Min;
		double num2 = _layout.Max;
		if (!double.IsFinite(num) || !double.IsFinite(num2))
		{
			return;
		}
		if (num2 < num)
		{
			double num3 = num2;
			num2 = num;
			num = num3;
		}
		double num4 = num2 - num;
		if (num4 <= 0.0)
		{
			num4 = 1.0;
		}
		foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
		{
			double value = ((!_needleStates.TryGetValue(liveDataModel, out NeedleState value2)) ? liveDataModel.FloatValue : value2.Current);
			value = NormalizeGaugeValue(value);
			value = Math.Clamp(value, num, num2);
			float value3 = (float)((value - num) / num4);
			value3 = Math.Clamp(value3, 0f, 1f);
			float num5 = _layout.StartAngle + _layout.SweepAngle * value3;
			float num6 = (float)Math.PI / 180f * num5;
			if (Paint_Needle == null)
			{
				Paint_Needle = new SKPaint();
			}
			Paint_Needle.Style = SKPaintStyle.Fill;
			Paint_Needle.IsAntialias = true;
			Paint_Needle.Color = liveDataModel.ItemSKColor;
			UpdateShader(ref Paint_Needle, ViewModel.GaugeNeedleShader, liveDataModel.ItemSKColor);
			if (Paint_Fill == null)
			{
				Paint_Fill = new SKPaint();
			}
			Paint_Fill.Style = SKPaintStyle.Stroke;
			Paint_Fill.IsAntialias = true;
			Paint_Fill.StrokeCap = SKStrokeCap.Butt;
			Paint_Fill.Color = liveDataModel.ItemSKColor;
			Paint_Fill.StrokeWidth = _layout.FillWidth;
			UpdateShader(ref Paint_Fill, ViewModel.GaugeNeedleShader, liveDataModel.ItemSKColor);
			GaugeNeedleStyle gaugeNeedleStyle = ViewModel.GaugeNeedleStyle;
			GaugeShapeType gaugeShapeType = ViewModel.GaugeShapeType;
			if (gaugeNeedleStyle == GaugeNeedleStyle.RectWithTail && (gaugeShapeType == GaugeShapeType.HalfTop || gaugeShapeType == GaugeShapeType.HalfBottom || gaugeShapeType == GaugeShapeType.HalfLeft || gaugeShapeType == GaugeShapeType.HalfRight))
			{
				gaugeNeedleStyle = GaugeNeedleStyle.RectNoTail;
			}
			float num7 = (float)Math.Cos(num6);
			float num8 = (float)Math.Sin(num6);
			float num9 = (float)Math.Cos(num6 + (float)Math.PI / 2f);
			float num10 = (float)Math.Sin(num6 + (float)Math.PI / 2f);
			switch (gaugeNeedleStyle)
			{
			case GaugeNeedleStyle.WithCounterweight:
			{
				float num36 = _layout.NeedleWidth / 2f;
				float num37 = _layout.Size * 0.11f;
				float num38 = num36 * 1.7f;
				float num39 = _layout.Cx + _layout.NeedleTipRadius * num7;
				float num40 = _layout.Cy + _layout.NeedleTipRadius * num8;
				float num41 = _layout.Cx + num36 * num9;
				float num42 = _layout.Cy + num36 * num10;
				float num43 = _layout.Cx - num36 * num9;
				float num44 = _layout.Cy - num36 * num10;
				if (ShouldDrawCounterweight())
				{
					float num45 = _layout.Cx - num37 * num7;
					float num46 = _layout.Cy - num37 * num8;
					float num47 = num45 + num38 * num9;
					float num48 = num46 + num38 * num10;
					float num49 = num45 - num38 * num9;
					float num50 = num46 - num38 * num10;
					_pathPointer.Reset();
					_pathPointer.MoveTo(num39, num40);
					_pathPointer.LineTo(num41, num42);
					_pathPointer.LineTo(num47, num48);
					_pathPointer.LineTo(num49, num50);
					_pathPointer.LineTo(num43, num44);
					_pathPointer.Close();
					canvas.DrawPath(_pathPointer, Paint_Needle);
				}
				else
				{
					_pathPointer.Reset();
					_pathPointer.MoveTo(num39, num40);
					_pathPointer.LineTo(num41, num42);
					_pathPointer.LineTo(num43, num44);
					_pathPointer.Close();
					canvas.DrawPath(_pathPointer, Paint_Needle);
					if (IsNeedleRoundBase(GaugeNeedleStyle.WithCounterweight, ViewModel.GaugeShapeType))
					{
						float num51 = num36;
						SKRect sKRect7 = new SKRect(_layout.Cx - num51, _layout.Cy - num51, _layout.Cx + num51, _layout.Cy + num51);
						canvas.DrawArc(sKRect7, num5 + 90f, 180f, true, Paint_Needle);
					}
				}
				break;
			}
			case GaugeNeedleStyle.Triangle:
			{
				float num53 = _layout.NeedleWidth / 2f;
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + _layout.NeedleTipRadius * num7, _layout.Cy + _layout.NeedleTipRadius * num8);
				_pathPointer.LineTo(_layout.Cx + num53 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + num53 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx + num53 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + num53 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				float num54 = num53;
				SKRect sKRect8 = new SKRect(_layout.Cx - num54, _layout.Cy - num54, _layout.Cx + num54, _layout.Cy + num54);
				canvas.DrawArc(sKRect8, num5 + 90f, 180f, true, Paint_Needle);
				break;
			}
			case GaugeNeedleStyle.RectWithTail:
			{
				float num27 = _layout.NeedleWidth / 4f;
				float num28 = _layout.Size * 0.08f;
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + _layout.NeedleTipRadius * num7 + num27 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + _layout.NeedleTipRadius * num8 + num27 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx + _layout.NeedleTipRadius * num7 + num27 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + _layout.NeedleTipRadius * num8 + num27 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx - num28 * num7 + num27 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy - num28 * num8 + num27 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx - num28 * num7 + num27 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy - num28 * num8 + num27 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				float num29 = num27;
				SKRect sKRect4 = new SKRect(_layout.Cx - num29, _layout.Cy - num29, _layout.Cx + num29, _layout.Cy + num29);
				canvas.DrawArc(sKRect4, num5 + 90f, 180f, true, Paint_Needle);
				break;
			}
			case GaugeNeedleStyle.RectNoTail:
			{
				float num34 = _layout.NeedleWidth / 4f;
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + _layout.NeedleTipRadius * num7 + num34 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + _layout.NeedleTipRadius * num8 + num34 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx + _layout.NeedleTipRadius * num7 + num34 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + _layout.NeedleTipRadius * num8 + num34 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx + num34 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + num34 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.LineTo(_layout.Cx + num34 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + num34 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				float num35 = num34;
				SKRect sKRect6 = new SKRect(_layout.Cx - num35, _layout.Cy - num35, _layout.Cx + num35, _layout.Cy + num35);
				canvas.DrawArc(sKRect6, num5 + 90f, 180f, true, Paint_Needle);
				break;
			}
			case GaugeNeedleStyle.DropCounterweight:
			{
				float num17 = _layout.NeedleWidth / 2f;
				float num18 = _layout.Size * 0.13f;
				float num19 = num17 * 1.3f;
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + _layout.NeedleTipRadius * num7, _layout.Cy + _layout.NeedleTipRadius * num8);
				_pathPointer.LineTo(_layout.Cx + num17 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + num17 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				if (ShouldDrawCounterweight())
				{
					_pathPointer.LineTo(_layout.Cx - num18 * num7, _layout.Cy - num18 * num8);
				}
				else
				{
					_pathPointer.LineTo(_layout.Cx, _layout.Cy);
				}
				_pathPointer.LineTo(_layout.Cx + num17 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + num17 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				if (ShouldDrawCounterweight())
				{
					float num20 = _layout.Cx - num18 * num7;
					float num21 = _layout.Cy - num18 * num8;
					canvas.DrawCircle(num20, num21, num19, Paint_Needle);
				}
				else
				{
					float num22 = num17;
					SKRect sKRect2 = new SKRect(_layout.Cx - num22, _layout.Cy - num22, _layout.Cx + num22, _layout.Cy + num22);
					canvas.DrawArc(sKRect2, num5 + 90f, 180f, true, Paint_Needle);
				}
				break;
			}
			case GaugeNeedleStyle.WithCounterweightV2:
			{
				float num30 = _layout.NeedleWidth / 2f;
				float num31 = num30 * 1.6f;
				float num32 = _layout.Size * 0.12f;
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + _layout.NeedleTipRadius * num7, _layout.Cy + _layout.NeedleTipRadius * num8);
				_pathPointer.LineTo(_layout.Cx + num30 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + num30 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				if (ShouldDrawCounterweight())
				{
					_pathPointer.LineTo(_layout.Cx - num32 * num7 + num31 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy - num32 * num8 + num31 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
					_pathPointer.LineTo(_layout.Cx - num32 * num7, _layout.Cy - num32 * num8);
					_pathPointer.LineTo(_layout.Cx - num32 * num7 + num31 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy - num32 * num8 + num31 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				}
				else
				{
					_pathPointer.LineTo(_layout.Cx, _layout.Cy);
					float num33 = num30;
					SKRect sKRect5 = new SKRect(_layout.Cx - num33, _layout.Cy - num33, _layout.Cx + num33, _layout.Cy + num33);
					canvas.DrawArc(sKRect5, num5 + 90f, 180f, true, Paint_Needle);
				}
				_pathPointer.LineTo(_layout.Cx + num30 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + num30 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				break;
			}
			case GaugeNeedleStyle.SwallowTail:
			{
				float num23 = _layout.NeedleWidth / 2f;
				float num24 = _layout.Size * 0.13f;
				float num25 = num23 * 1.3f;
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + _layout.NeedleTipRadius * num7, _layout.Cy + _layout.NeedleTipRadius * num8);
				_pathPointer.LineTo(_layout.Cx + num23 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy + num23 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
				if (ShouldDrawCounterweight())
				{
					_pathPointer.LineTo(_layout.Cx - num24 * num7 + num23 * (float)Math.Cos((double)num6 - Math.PI / 2.0), _layout.Cy - num24 * num8 + num23 * (float)Math.Sin((double)num6 - Math.PI / 2.0));
					_pathPointer.LineTo(_layout.Cx - (num24 - num25) * num7, _layout.Cy - (num24 - num25) * num8);
					_pathPointer.LineTo(_layout.Cx - num24 * num7 + num23 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy - num24 * num8 + num23 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				}
				else
				{
					_pathPointer.LineTo(_layout.Cx, _layout.Cy);
					float num26 = num23;
					SKRect sKRect3 = new SKRect(_layout.Cx - num26, _layout.Cy - num26, _layout.Cx + num26, _layout.Cy + num26);
					canvas.DrawArc(sKRect3, num5 + 90f, 180f, true, Paint_Needle);
				}
				_pathPointer.LineTo(_layout.Cx + num23 * (float)Math.Cos((double)num6 + Math.PI / 2.0), _layout.Cy + num23 * (float)Math.Sin((double)num6 + Math.PI / 2.0));
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				break;
			}
			case GaugeNeedleStyle.ProgressFill:
			{
				float num52 = _layout.SweepAngle * value3;
				if (num52 >= 0.0001f)
				{
					UpdateShader(ref Paint_Fill, ViewModel.GaugeNeedleShader, liveDataModel.ItemSKColor);
					Paint_Fill.Color = liveDataModel.ItemSKColor;
					canvas.DrawArc(_layout.ProgressRect, _layout.StartAngle, num52, false, Paint_Fill);
					DrawProgressRangeArc(canvas, value3, ViewModel.GaugeBlueRangeVisible, ViewModel.GaugeBlueRangeStartValue, ViewModel.GaugeBlueRangeEndValue, GaugeBlueRangeColor);
					DrawProgressRangeArc(canvas, value3, ViewModel.GaugeGreenRangeVisible, ViewModel.GaugeGreenRangeStartValue, ViewModel.GaugeGreenRangeEndValue, GaugeGreenRangeColor);
					DrawProgressRangeArc(canvas, value3, ViewModel.GaugeRedRangeVisible, ViewModel.GaugeRedRangeStartValue, ViewModel.GaugeRedRangeEndValue, GaugeRedRangeColor);
				}
				break;
			}
			case GaugeNeedleStyle.ProgressFillWithPointer:
			{
				float num11 = _layout.SweepAngle * value3;
				if (num11 >= 0.0001f)
				{
					canvas.DrawArc(_layout.ProgressRect, _layout.StartAngle, num11, false, Paint_Fill);
				}
				float num12 = _layout.FillWidth * 0.5f;
				float num13 = _layout.ProgressRadius + num12;
				float num14 = (float)Math.Clamp(ViewModel?.ProgressFillWithPointerLength ?? 1.0, 0.0, 1.0);
				float num15 = Math.Max(0f, _layout.ProgressRadius * (1f - num14));
				_pathPointer.Reset();
				_pathPointer.MoveTo(_layout.Cx + num13 * num7 + num12 * num9, _layout.Cy + num13 * num8 + num12 * num10);
				_pathPointer.LineTo(_layout.Cx + num13 * num7 - num12 * num9, _layout.Cy + num13 * num8 - num12 * num10);
				_pathPointer.LineTo(_layout.Cx + num15 * num7 - num12 * num9, _layout.Cy + num15 * num8 - num12 * num10);
				_pathPointer.LineTo(_layout.Cx + num15 * num7 + num12 * num9, _layout.Cy + num15 * num8 + num12 * num10);
				_pathPointer.Close();
				canvas.DrawPath(_pathPointer, Paint_Needle);
				if (num14 > 0.98f)
				{
					float num16 = num12;
					SKRect sKRect = new SKRect(_layout.Cx - num16, _layout.Cy - num16, _layout.Cx + num16, _layout.Cy + num16);
					canvas.DrawArc(sKRect, num5 + 90f, 180f, true, Paint_Needle);
				}
				break;
			}
			}
		}
	}

	private bool ShouldDrawCounterweight()
	{
		GaugeShapeType gaugeShapeType = ViewModel.GaugeShapeType;
		if ((uint)(gaugeShapeType - 3) <= 3u)
		{
			return false;
		}
		return true;
	}

	private void DrawNeedleKnob(SKCanvas canvas)
	{
		if (ViewModel.GaugeNeedleStyle != GaugeNeedleStyle.ProgressFill)
		{
			float num = _layout.Size * 0.055f * (float)(ViewModel.GaugeNeedleKnobWidthRatio / 100.0);
			if (Paint_NeedleKnob == null)
			{
				UpdateShader(ref Paint_NeedleKnob, ViewModel.GaugeKnobShader, GaugeKnobColor);
			}
			Paint_NeedleKnob.Style = SKPaintStyle.Fill;
			Paint_NeedleKnob.IsAntialias = true;
			Paint_NeedleKnob.Color = GaugeKnobColor;
			canvas.DrawCircle(_layout.Cx, _layout.Cy, num, Paint_NeedleKnob);
		}
	}

	private void DrawMinMaxMarkers(SKCanvas canvas)
	{
		DashboardItemViewModel viewModel = ViewModel;
		if (viewModel == null || !viewModel.ShowMinMaxPointers)
		{
			return;
		}
		ObservableCollection<LiveDataChartModelV2> liveDataModels = ViewModel.LiveDataModels;
		if (liveDataModels == null || liveDataModels.Count == 0)
		{
			return;
		}
		double min = _layout.Min;
		double max = _layout.Max;
		if (!double.IsFinite(min) || !double.IsFinite(max))
		{
			return;
		}
		double num = Math.Min(min, max);
		double num2 = Math.Max(min, max);
		double num3 = num2 - num;
		if (num3 <= double.Epsilon)
		{
			return;
		}
		bool inverted = min > max;
		if (Paint_MinMax == null)
		{
			Paint_MinMax = new SKPaint
			{
				Style = SKPaintStyle.Fill,
				IsAntialias = true
			};
		}
		else
		{
			Paint_MinMax.Style = SKPaintStyle.Fill;
			Paint_MinMax.IsAntialias = true;
		}
		float minMaxRadius = _layout.MinMaxRadius;
		float markerSize = _layout.MarkerSize;
		float markerHalfWidth = markerSize * 0.65f;
		bool flag = liveDataModels.Count == 1;
		for (int num4 = 0; num4 < liveDataModels.Count; num4++)
		{
			LiveDataChartModelV2 liveDataChartModelV = liveDataModels[num4];
			if (liveDataChartModelV != null)
			{
				SKColor color = (flag ? MinMaxPointersColor : liveDataChartModelV.ItemSKColor);
				if (color.Alpha != 0)
				{
					Paint_MinMax.Color = color;
					DrawMinMaxMarkerValue(canvas, liveDataChartModelV.MinimumTotal, num, num2, num3, inverted, minMaxRadius, markerSize, markerHalfWidth);
					DrawMinMaxMarkerValue(canvas, liveDataChartModelV.MaximumTotal, num, num2, num3, inverted, minMaxRadius, markerSize, markerHalfWidth);
				}
			}
		}
	}

	private void DrawMinMaxMarkerValue(SKCanvas canvas, double value, double lo, double hi, double range, bool inverted, float tipRadius, float markerLength, float markerHalfWidth)
	{
		if (double.IsFinite(value))
		{
			float num = (float)((Math.Clamp(value, lo, hi) - lo) / range);
			if (inverted)
			{
				num = 1f - num;
			}
			num = Math.Clamp(num, 0f, 1f);
			float num2 = (_layout.StartAngle + _layout.SweepAngle * num) * ((float)Math.PI / 180f);
			float num3 = MathF.Cos(num2);
			float num4 = MathF.Sin(num2);
			float num5 = 0f - num4;
			float num6 = num3;
			float num7 = _layout.Cx + tipRadius * num3;
			float num8 = _layout.Cy + tipRadius * num4;
			float num9 = Math.Max(0f, tipRadius - markerLength);
			float num10 = _layout.Cx + num9 * num3;
			float num11 = _layout.Cy + num9 * num4;
			float num12 = num10 + markerHalfWidth * num5;
			float num13 = num11 + markerHalfWidth * num6;
			float num14 = num10 - markerHalfWidth * num5;
			float num15 = num11 - markerHalfWidth * num6;
			_pathGeneral.Reset();
			_pathGeneral.MoveTo(num7, num8);
			_pathGeneral.LineTo(num12, num13);
			_pathGeneral.LineTo(num14, num15);
			_pathGeneral.Close();
			canvas.DrawPath(_pathGeneral, Paint_MinMax);
		}
	}

	private void DrawTexts(SKCanvas canvas)
	{
		GaugeShapeType gaugeShapeType;
		if (ViewModel.GaugeNeedleStyle == GaugeNeedleStyle.ProgressFill)
		{
			gaugeShapeType = ViewModel.GaugeShapeType;
			if ((uint)gaugeShapeType <= 2u || gaugeShapeType == GaugeShapeType.ThreeFourth)
			{
				DrawTextsCenteredProgressCircle(canvas);
				return;
			}
		}
		gaugeShapeType = ViewModel.GaugeShapeType;
		if ((uint)(gaugeShapeType - 1) <= 1u || (uint)(gaugeShapeType - 4) <= 3u)
		{
			DrawTextsCenteredProgressCircle(canvas);
		}
		else
		{
			DrawTextsBottomUp(canvas);
		}
	}

	private (double dx, double dy) GetUserTextOffsetPercentBased()
	{
		if (ViewModel == null || _layout.ScaleRadius <= 0f)
		{
			return (dx: 0.0, dy: 0.0);
		}
		double num = ViewModel.GaugeTextXOffset;
		if (!double.IsFinite(num))
		{
			num = 0.0;
		}
		double num2 = ViewModel.GaugeTextYOffset;
		if (!double.IsFinite(num2))
		{
			num2 = 0.0;
		}
		double num3 = (double)_layout.ScaleRadius * 2.0;
		double num4 = (double)_layout.ScaleRadius * 2.0;
		double item = num3 * num / 100.0;
		double item2 = num4 * num2 / 100.0;
		return (dx: item, dy: item2);
	}

	public (double offsetX, double offsetY) GetAutoGaugeTextOffset()
	{
		if (ViewModel == null || _layout.ScaleRadius <= 0f)
		{
			return (offsetX: 0.0, offsetY: 0.0);
		}
		float scaleRadius = _layout.ScaleRadius;
		double num = 0.0;
		double num2 = 0.0;
		switch (ViewModel.GaugeShapeType)
		{
		case GaugeShapeType.DefaultCircle:
			num = 0.0;
			num2 = 0.0;
			break;
		case GaugeShapeType.DefaultCircleRight:
			num = (double)(0f - scaleRadius) * 0.5;
			num2 = 0.0;
			break;
		case GaugeShapeType.DefaultCircleLeft:
			num = (double)scaleRadius * 0.5;
			num2 = 0.0;
			break;
		case GaugeShapeType.HalfTop:
			num = 0.0;
			num2 = (double)(0f - scaleRadius) * 0.5;
			break;
		case GaugeShapeType.HalfBottom:
			num = 0.0;
			num2 = (double)scaleRadius * 0.5;
			break;
		case GaugeShapeType.HalfLeft:
			num = (double)(0f - scaleRadius) * 0.5;
			num2 = 0.0;
			break;
		case GaugeShapeType.HalfRight:
			num = (double)scaleRadius * 0.5;
			num2 = 0.0;
			break;
		case GaugeShapeType.ThreeFourth:
			num = (double)scaleRadius * 0.5;
			num2 = (double)scaleRadius * 0.5;
			break;
		default:
			num = 0.0;
			num2 = 0.0;
			break;
		}
		return (offsetX: num, offsetY: num2);
	}

	private void DrawTextsCenteredProgressCircle(SKCanvas canvas)
	{
		if (ViewModel == null)
		{
			return;
		}
		if (ViewModel.LiveDataModels != null && ViewModel.LiveDataModels.Count > 1)
		{
			DrawTextsCenteredProgressCircleMulti(canvas);
			return;
		}
		string text = ViewModel?.Title;
		string text2 = null;
		string text3 = ViewModel?.FirstLiveDataModel?.Units;
		if (ViewModel?.LiveDataModels != null && ViewModel.LiveDataModels.Count == 1)
		{
			text2 = ViewModel.FirstLiveDataModel?.TextValue;
		}
		bool flag = !string.IsNullOrEmpty(text) && _layout.TitleFontSize > 0f && TitleTextColor.Alpha > 0 && ViewModel.DashboardItemTitlePosition == DashboardItemTitlePositions.Inside;
		bool flag2 = !string.IsNullOrEmpty(text2) && _layout.ValueFontSize > 0f && ValueColor.Alpha > 0;
		bool flag3 = !string.IsNullOrEmpty(text3) && _layout.UnitsFontSize > 0f && UnitsTextColor.Alpha > 0;
		if (!flag && !flag2 && !flag3)
		{
			return;
		}
		if (Paint_Value == null)
		{
			Paint_Value = new SKPaint();
		}
		Paint_Value.IsAntialias = true;
		Paint_Value.Color = ValueColor;
		Font_Value.Size = _layout.ValueFontSize;
		switch (ViewModel.ValueFontName)
		{
		case FontNames.Monospace:
			Font_Value.Typeface = SkiaFonts.MonospaceFont;
			break;
		case FontNames.LCD:
			Font_Value.Typeface = SkiaFonts.LCDFont;
			break;
		case FontNames.Default:
			Font_Value.Typeface = SkiaFonts.Default;
			break;
		}
		Font_Value.Embolden = ViewModel.ValueFontAttributesBold;
		Font_Value.SkewX = (ViewModel.ValueFontAttributesItalic ? (-0.25f) : 0f);
		if (Paint_Title == null)
		{
			Paint_Title = new SKPaint();
		}
		Paint_Title.IsAntialias = true;
		Paint_Title.Color = TitleTextColor;
		Font_Title.Size = _layout.TitleFontSize;
		Font_Title.Embolden = ViewModel.TitleFontAttributesBold;
		Font_Title.SkewX = (ViewModel.TitleFontAttributesItalic ? (-0.25f) : 0f);
		switch (ViewModel.TitleFontName)
		{
		case FontNames.Monospace:
			Font_Title.Typeface = SkiaFonts.MonospaceFont;
			break;
		case FontNames.LCD:
			Font_Title.Typeface = SkiaFonts.LCDFont;
			break;
		case FontNames.Default:
			Font_Title.Typeface = SkiaFonts.Default;
			break;
		}
		if (Paint_Units == null)
		{
			Paint_Units = new SKPaint();
		}
		Paint_Units.IsAntialias = true;
		Paint_Units.Color = UnitsTextColor;
		Font_Units.Size = _layout.UnitsFontSize;
		Font_Units.Embolden = ViewModel.UnitsFontAttributesBold;
		Font_Units.SkewX = (ViewModel.UnitsFontAttributesItalic ? (-0.25f) : 0f);
		switch (ViewModel.UnitsFontName)
		{
		case FontNames.Monospace:
			Font_Units.Typeface = SkiaFonts.MonospaceFont;
			break;
		case FontNames.LCD:
			Font_Units.Typeface = SkiaFonts.LCDFont;
			break;
		case FontNames.Default:
			Font_Units.Typeface = SkiaFonts.Default;
			break;
		}
		if (lines_TVU == null)
		{
			lines_TVU = new List<LineDef>(3);
		}
		lines_TVU.Clear();
		if (flag)
		{
			lines_TVU.Add(new LineDef
			{
				Text = text,
				Font = Font_Title,
				Paint = Paint_Title
			});
		}
		if (flag2)
		{
			lines_TVU.Add(new LineDef
			{
				Text = text2,
				Font = Font_Value,
				Paint = Paint_Value
			});
		}
		if (flag3)
		{
			lines_TVU.Add(new LineDef
			{
				Text = text3,
				Font = Font_Units,
				Paint = Paint_Units
			});
		}
		if (lines_TVU.Count == 0)
		{
			return;
		}
		int count = lines_TVU.Count;
		SKRect[] array = new SKRect[count];
		float[] array2 = new float[count];
		float num = 0f;
		for (int num2 = 0; num2 < count; num2++)
		{
			LineDef lineDef = lines_TVU[num2];
			SKRect sKRect = default;
			lineDef.Font.MeasureText(lineDef.Text, out sKRect, lineDef.Paint);
			array[num2] = sKRect;
			num += (array2[num2] = sKRect.Height) * ((num2 < count - 1) ? 1.35f : 1f);
		}
		float num3 = _layout.Cy - num * 0.5f;
		float cx = _layout.Cx;
		float num4 = num3;
		(double dx, double dy) userTextOffsetPercentBased = GetUserTextOffsetPercentBased();
		double item = userTextOffsetPercentBased.dx;
		double item2 = userTextOffsetPercentBased.dy;
		(double offsetX, double offsetY) autoGaugeTextOffset = GetAutoGaugeTextOffset();
		double item3 = autoGaugeTextOffset.offsetX;
		double item4 = autoGaugeTextOffset.offsetY;
		cx = cx + (float)item3 + (float)item;
		num4 = num4 + (float)item4 + (float)item2;
		for (int num5 = 0; num5 < count; num5++)
		{
			LineDef lineDef2 = lines_TVU[num5];
			SKRect sKRect2 = array[num5];
			float num6 = num4 - sKRect2.Top;
			if ((num5 == 0) & flag)
			{
				DrawTextSmart(canvas, lineDef2.Text, cx, num6, SKTextAlign.Center, lineDef2.Font, lineDef2.Paint);
			}
			else
			{
				canvas.DrawText(lineDef2.Text, cx, num6, SKTextAlign.Center, lineDef2.Font, lineDef2.Paint);
			}
			num4 += array2[num5] * ((num5 < count - 1) ? 1.35f : 1f);
		}
	}

	private void DrawTextsBottomUp(SKCanvas canvas)
	{
		if (ViewModel == null)
		{
			return;
		}
		if (ViewModel?.LiveDataModels != null && ViewModel.LiveDataModels.Count > 1)
		{
			DrawTextsBottomUpMulti(canvas);
			return;
		}
		float num = _layout.Cx + _layout.ValueTextXOffset;
		float num2 = 4f;
		float num3 = Math.Min(_layout.Cy + _layout.InnerBgRadius - num2, _layout.Height - num2);
		(double dx, double dy) userTextOffsetPercentBased = GetUserTextOffsetPercentBased();
		double item = userTextOffsetPercentBased.dx;
		double item2 = userTextOffsetPercentBased.dy;
		(double offsetX, double offsetY) autoGaugeTextOffset = GetAutoGaugeTextOffset();
		double item3 = autoGaugeTextOffset.offsetX;
		double item4 = autoGaugeTextOffset.offsetY;
		num = num + (float)item3 + (float)item;
		num3 = num3 + (float)item4 + (float)item2;
		if (Paint_Title == null)
		{
			Paint_Title = new SKPaint
			{
				IsAntialias = true
			};
		}
		if (Paint_Units == null)
		{
			Paint_Units = new SKPaint
			{
				IsAntialias = true
			};
		}
		if (Paint_Value == null)
		{
			Paint_Value = new SKPaint
			{
				IsAntialias = true
			};
		}
		Font_Title.Embolden = ViewModel.TitleFontAttributesBold;
		Font_Title.SkewX = (ViewModel.TitleFontAttributesItalic ? (-0.25f) : 0f);
		Font_Units.Embolden = ViewModel.UnitsFontAttributesBold;
		Font_Units.SkewX = (ViewModel.UnitsFontAttributesItalic ? (-0.25f) : 0f);
		Font_Value.Embolden = ViewModel.ValueFontAttributesBold;
		Font_Value.SkewX = (ViewModel.ValueFontAttributesItalic ? (-0.25f) : 0f);
		switch (ViewModel.ValueFontName)
		{
		case FontNames.Monospace:
			Font_Value.Typeface = SkiaFonts.MonospaceFont;
			break;
		case FontNames.LCD:
			Font_Value.Typeface = SkiaFonts.LCDFont;
			break;
		case FontNames.Default:
			Font_Value.Typeface = SkiaFonts.Default;
			break;
		}
		string text = ViewModel.FirstLiveDataModel?.Units;
		if (!string.IsNullOrEmpty(text) && _layout.UnitsFontSize > 0f && UnitsTextColor.Alpha > 0)
		{
			Font_Units.Size = _layout.UnitsFontSize;
			Paint_Units.Color = UnitsTextColor;
			switch (ViewModel.UnitsFontName)
			{
			case FontNames.Monospace:
				Font_Units.Typeface = SkiaFonts.MonospaceFont;
				break;
			case FontNames.LCD:
				Font_Units.Typeface = SkiaFonts.LCDFont;
				break;
			case FontNames.Default:
				Font_Units.Typeface = SkiaFonts.Default;
				break;
			}
			SKRect sKRect = default;
			Font_Units.MeasureText(text, out sKRect, Paint_Units);
			float num4 = num3 - sKRect.Bottom;
			canvas.DrawText(text, num, num4, SKTextAlign.Center, Font_Units, Paint_Units);
			float height = sKRect.Height;
			num3 -= height * 1.35f;
		}
		if (!string.IsNullOrEmpty(ViewModel.Title) && _layout.TitleFontSize > 0f && TitleTextColor.Alpha > 0)
		{
			Font_Title.Size = _layout.TitleFontSize;
			Paint_Title.Color = TitleTextColor;
			switch (ViewModel.TitleFontName)
			{
			case FontNames.Monospace:
				Font_Title.Typeface = SkiaFonts.MonospaceFont;
				break;
			case FontNames.LCD:
				Font_Title.Typeface = SkiaFonts.LCDFont;
				break;
			case FontNames.Default:
				Font_Title.Typeface = SkiaFonts.Default;
				break;
			}
			string title = ViewModel.Title;
			SKRect sKRect2 = default;
			Font_Title.MeasureText(title, out sKRect2, Paint_Title);
			float baselineY = num3 - sKRect2.Bottom;
			DrawTextSmart(canvas, title, num, baselineY, SKTextAlign.Center, Font_Title, Paint_Title);
			float height2 = sKRect2.Height;
			num3 -= height2 * 1.35f;
		}
		if (ViewModel.LiveDataModels == null || ViewModel.LiveDataModels.Count != 1 || !(_layout.ValueFontSize > 0f) || ValueColor.Alpha <= 0)
		{
			return;
		}
		string text2 = ViewModel.FirstLiveDataModel?.TextValue;
		if (!string.IsNullOrEmpty(text2))
		{
			Font_Value.Size = _layout.ValueFontSize;
			Paint_Value.Color = ValueColor;
			switch (ViewModel.ValueFontName)
			{
			case FontNames.Monospace:
				Font_Value.Typeface = SkiaFonts.MonospaceFont;
				break;
			case FontNames.LCD:
				Font_Value.Typeface = SkiaFonts.LCDFont;
				break;
			case FontNames.Default:
				Font_Value.Typeface = SkiaFonts.Default;
				break;
			}
			SKRect sKRect3 = default;
			Font_Value.MeasureText(text2, out sKRect3, Paint_Value);
			float num5 = num3 - sKRect3.Bottom;
			canvas.DrawText(text2, num, num5, SKTextAlign.Center, Font_Value, Paint_Value);
		}
	}

	private void DrawTextsCenteredProgressCircleMulti(SKCanvas canvas)
	{
		if (ViewModel == null)
		{
			return;
		}
		bool flag = !string.IsNullOrEmpty(ViewModel.Title) && _layout.TitleFontSize > 0f && TitleTextColor.Alpha > 0 && ViewModel.DashboardItemTitlePosition == DashboardItemTitlePositions.Inside;
		if (!BuildMultiValueTextRuns())
		{
			if (flag)
			{
				DrawOnlyCenteredTitle(canvas);
			}
			return;
		}
		EnsureMultiTextPaints();
		EnsureTitlePaint();
		float num = MeasureMultiValueRuns(out var lineBounds);
		float height = lineBounds.Height;
		SKRect sKRect = default;
		float num2 = 0f;
		if (flag)
		{
			Font_Title.MeasureText(ViewModel.Title, out sKRect, Paint_Title);
			num2 = sKRect.Height;
		}
		float num3 = 0f;
		if (flag)
		{
			num3 += num2 * 1.35f;
		}
		num3 += height;
		float cx = _layout.Cx;
		float num4 = _layout.Cy - num3 * 0.5f;
		(double dx, double dy) userTextOffsetPercentBased = GetUserTextOffsetPercentBased();
		double item = userTextOffsetPercentBased.dx;
		double item2 = userTextOffsetPercentBased.dy;
		(double offsetX, double offsetY) autoGaugeTextOffset = GetAutoGaugeTextOffset();
		double item3 = autoGaugeTextOffset.offsetX;
		double item4 = autoGaugeTextOffset.offsetY;
		cx = cx + (float)item3 + (float)item;
		num4 = num4 + (float)item4 + (float)item2;
		if (flag)
		{
			float baselineY = num4 - sKRect.Top;
			DrawTextSmart(canvas, ViewModel.Title, cx, baselineY, SKTextAlign.Center, Font_Title, Paint_Title);
			num4 += num2 * 1.35f;
		}
		float baselineY2 = num4 - lineBounds.Top;
		DrawMultiValueRuns(canvas, cx - num * 0.5f, baselineY2);
	}

	private void DrawTextsBottomUpMulti(SKCanvas canvas)
	{
		if (ViewModel != null && BuildMultiValueTextRuns())
		{
			EnsureMultiTextPaints();
			EnsureTitlePaint();
			float num = _layout.Cx + _layout.ValueTextXOffset;
			float num2 = 4f;
			float num3 = Math.Min(_layout.Cy + _layout.InnerBgRadius - num2, _layout.Height - num2);
			(double dx, double dy) userTextOffsetPercentBased = GetUserTextOffsetPercentBased();
			double item = userTextOffsetPercentBased.dx;
			double item2 = userTextOffsetPercentBased.dy;
			(double offsetX, double offsetY) autoGaugeTextOffset = GetAutoGaugeTextOffset();
			double item3 = autoGaugeTextOffset.offsetX;
			double item4 = autoGaugeTextOffset.offsetY;
			num = num + (float)item3 + (float)item;
			num3 = num3 + (float)item4 + (float)item2;
			if (!string.IsNullOrEmpty(ViewModel.Title) && _layout.TitleFontSize > 0f && TitleTextColor.Alpha > 0)
			{
				SKRect sKRect = default;
				Font_Title.MeasureText(ViewModel.Title, out sKRect, Paint_Title);
				float baselineY = num3 - sKRect.Bottom;
				DrawTextSmart(canvas, ViewModel.Title, num, baselineY, SKTextAlign.Center, Font_Title, Paint_Title);
				num3 -= sKRect.Height * 1.35f;
			}
			float num4 = MeasureMultiValueRuns(out var lineBounds);
			float baselineY2 = num3 - lineBounds.Bottom;
			DrawMultiValueRuns(canvas, num - num4 * 0.5f, baselineY2);
		}
	}

	private void DrawOnlyCenteredTitle(SKCanvas canvas)
	{
		if (ViewModel != null)
		{
			EnsureTitlePaint();
			if (!string.IsNullOrEmpty(ViewModel.Title) && !(_layout.TitleFontSize <= 0f) && TitleTextColor.Alpha != 0 && ViewModel.DashboardItemTitlePosition == DashboardItemTitlePositions.Inside)
			{
				SKRect sKRect = default;
				Font_Title.MeasureText(ViewModel.Title, out sKRect, Paint_Title);
				float cx = _layout.Cx;
				float num = _layout.Cy - sKRect.Height * 0.5f;
				(double dx, double dy) userTextOffsetPercentBased = GetUserTextOffsetPercentBased();
				double item = userTextOffsetPercentBased.dx;
				double item2 = userTextOffsetPercentBased.dy;
				(double offsetX, double offsetY) autoGaugeTextOffset = GetAutoGaugeTextOffset();
				double item3 = autoGaugeTextOffset.offsetX;
				double item4 = autoGaugeTextOffset.offsetY;
				cx = cx + (float)item3 + (float)item;
				float baselineY = num + (float)item4 + (float)item2 - sKRect.Top;
				DrawTextSmart(canvas, ViewModel.Title, cx, baselineY, SKTextAlign.Center, Font_Title, Paint_Title);
			}
		}
	}

	private bool BuildMultiValueTextRuns()
	{
		_multiTextRuns.Clear();
		ObservableCollection<LiveDataChartModelV2> observableCollection = ViewModel?.LiveDataModels;
		if (observableCollection == null || observableCollection.Count <= 1)
		{
			return false;
		}
		bool flag = AreAllUnitsSameForMultiValueText();
		string text = (flag ? (observableCollection[0].Units ?? string.Empty) : string.Empty);
		bool flag2 = _layout.ValueFontSize > 0f;
		bool flag3 = _layout.UnitsFontSize > 0f;
		for (int num = 0; num < observableCollection.Count; num++)
		{
			LiveDataChartModelV2 liveDataChartModelV = observableCollection[num];
			if (num > 0)
			{
				_multiTextRuns.Add(new MultiTextRun
				{
					Text = " / ",
					Kind = MultiTextRunKind.Separator,
					Color = UnitsTextColor
				});
			}
			string textValue = liveDataChartModelV.TextValue;
			if (flag2 && !string.IsNullOrEmpty(textValue) && liveDataChartModelV.ItemSKColor.Alpha > 0)
			{
				_multiTextRuns.Add(new MultiTextRun
				{
					Text = textValue,
					Kind = MultiTextRunKind.Value,
					Color = liveDataChartModelV.ItemSKColor
				});
			}
			if (!flag & flag3)
			{
				string units = liveDataChartModelV.Units;
				if (!string.IsNullOrEmpty(units) && liveDataChartModelV.ItemSKColor.Alpha > 0)
				{
					_multiTextRuns.Add(new MultiTextRun
					{
						Text = " ",
						Kind = MultiTextRunKind.Units,
						Color = liveDataChartModelV.ItemSKColor
					});
					_multiTextRuns.Add(new MultiTextRun
					{
						Text = units,
						Kind = MultiTextRunKind.Units,
						Color = liveDataChartModelV.ItemSKColor
					});
				}
			}
		}
		if ((flag & flag3) && !string.IsNullOrEmpty(text) && UnitsTextColor.Alpha > 0)
		{
			_multiTextRuns.Add(new MultiTextRun
			{
				Text = " ",
				Kind = MultiTextRunKind.Units,
				Color = UnitsTextColor
			});
			_multiTextRuns.Add(new MultiTextRun
			{
				Text = text,
				Kind = MultiTextRunKind.Units,
				Color = UnitsTextColor
			});
		}
		return _multiTextRuns.Count > 0;
	}

	private bool AreAllUnitsSameForMultiValueText()
	{
		ObservableCollection<LiveDataChartModelV2> observableCollection = ViewModel?.LiveDataModels;
		if (observableCollection == null || observableCollection.Count <= 1)
		{
			return true;
		}
		string text = observableCollection[0].Units ?? string.Empty;
		for (int num = 1; num < observableCollection.Count; num++)
		{
			string text2 = observableCollection[num].Units ?? string.Empty;
			if (!string.Equals(text, text2, StringComparison.Ordinal))
			{
				return false;
			}
		}
		return true;
	}

	private void EnsureMultiTextPaints()
	{
		if (Paint_MultiValue == null)
		{
			Paint_MultiValue = new SKPaint
			{
				IsAntialias = true
			};
		}
		if (Paint_MultiUnits == null)
		{
			Paint_MultiUnits = new SKPaint
			{
				IsAntialias = true
			};
		}
		if (Paint_MultiSeparator == null)
		{
			Paint_MultiSeparator = new SKPaint
			{
				IsAntialias = true
			};
		}
		Font_MultiValue.Size = _layout.ValueFontSize;
		Font_MultiValue.Typeface = GetGaugeTypeface(ViewModel.ValueFontName);
		Font_MultiValue.Embolden = ViewModel.ValueFontAttributesBold;
		Font_MultiValue.SkewX = (ViewModel.ValueFontAttributesItalic ? (-0.25f) : 0f);
		Font_MultiUnits.Size = _layout.UnitsFontSize;
		Font_MultiUnits.Typeface = GetGaugeTypeface(ViewModel.UnitsFontName);
		Font_MultiUnits.Embolden = ViewModel.UnitsFontAttributesBold;
		Font_MultiUnits.SkewX = (ViewModel.UnitsFontAttributesItalic ? (-0.25f) : 0f);
		Font_MultiSeparator.Size = _layout.ValueFontSize;
		Font_MultiSeparator.Typeface = GetGaugeTypeface(ViewModel.ValueFontName);
		Font_MultiSeparator.Embolden = ViewModel.ValueFontAttributesBold;
		Font_MultiSeparator.SkewX = (ViewModel.ValueFontAttributesItalic ? (-0.25f) : 0f);
	}

	private void EnsureTitlePaint()
	{
		if (Paint_Title == null)
		{
			Paint_Title = new SKPaint
			{
				IsAntialias = true
			};
		}
		Paint_Title.Color = TitleTextColor;
		Font_Title.Size = _layout.TitleFontSize;
		Font_Title.Typeface = GetGaugeTypeface(ViewModel.TitleFontName);
		Font_Title.Embolden = ViewModel.TitleFontAttributesBold;
		Font_Title.SkewX = (ViewModel.TitleFontAttributesItalic ? (-0.25f) : 0f);
	}

	private static SKTypeface GetGaugeTypeface(FontNames fontName)
	{
		return fontName switch
		{
			FontNames.Monospace => SkiaFonts.MonospaceFont, 
			FontNames.LCD => SkiaFonts.LCDFont, 
			_ => SkiaFonts.Default, 
		};
	}

	private SKPaint GetMultiTextRunPaint(MultiTextRunKind kind)
	{
		return kind switch
		{
			MultiTextRunKind.Units => Paint_MultiUnits, 
			MultiTextRunKind.Separator => Paint_MultiSeparator, 
			_ => Paint_MultiValue, 
		};
	}

	private SKFont GetMultiTextRunFont(MultiTextRunKind kind)
	{
		return kind switch
		{
			MultiTextRunKind.Units => Font_MultiUnits, 
			MultiTextRunKind.Separator => Font_MultiSeparator, 
			_ => Font_MultiValue, 
		};
	}

	private float MeasureMultiValueRuns(out SKRect lineBounds)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		bool flag = false;
		for (int num4 = 0; num4 < _multiTextRuns.Count; num4++)
		{
			MultiTextRun value = _multiTextRuns[num4];
			if (string.IsNullOrEmpty(value.Text))
			{
				value.Advance = 0f;
				_multiTextRuns[num4] = value;
				continue;
			}
			SKPaint multiTextRunPaint = GetMultiTextRunPaint(value.Kind);
			SKFont multiTextRunFont = GetMultiTextRunFont(value.Kind);
			value.Advance = multiTextRunFont.MeasureText(value.Text, multiTextRunPaint);
			_multiTextRuns[num4] = value;
			SKRect sKRect = default;
			multiTextRunFont.MeasureText(value.Text, out sKRect, multiTextRunPaint);
			num += value.Advance;
			if (!flag)
			{
				num2 = sKRect.Top;
				num3 = sKRect.Bottom;
				flag = true;
				continue;
			}
			if (sKRect.Top < num2)
			{
				num2 = sKRect.Top;
			}
			if (sKRect.Bottom > num3)
			{
				num3 = sKRect.Bottom;
			}
		}
		lineBounds = (flag ? new SKRect(0f, num2, num, num3) : SKRect.Empty);
		return num;
	}

	private void DrawMultiValueRuns(SKCanvas canvas, float leftX, float baselineY)
	{
		float num = leftX;
		for (int num2 = 0; num2 < _multiTextRuns.Count; num2++)
		{
			MultiTextRun multiTextRun = _multiTextRuns[num2];
			if (!string.IsNullOrEmpty(multiTextRun.Text))
			{
				SKPaint multiTextRunPaint = GetMultiTextRunPaint(multiTextRun.Kind);
				SKFont multiTextRunFont = GetMultiTextRunFont(multiTextRun.Kind);
				multiTextRunPaint.Color = multiTextRun.Color;
				canvas.DrawText(multiTextRun.Text, num, baselineY, SKTextAlign.Left, multiTextRunFont, multiTextRunPaint);
				num += multiTextRun.Advance;
			}
		}
	}

	private static bool NeedsShaping(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return false;
		}
		foreach (char c2 in s)
		{
			UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c2);
			if (unicodeCategory == UnicodeCategory.NonSpacingMark || unicodeCategory == UnicodeCategory.SpacingCombiningMark || unicodeCategory == UnicodeCategory.EnclosingMark)
			{
				return true;
			}
			if (c2 == '\u200d' || c2 == '\ufe0e' || c2 == '\ufe0f')
			{
				return true;
			}
			int num2 = c2;
			if ((num2 >= 1424 && num2 <= 2303) || (num2 >= 2304 && num2 <= 3583) || (num2 >= 3584 && num2 <= 3711) || (num2 >= 3712 && num2 <= 3839) || (num2 >= 6016 && num2 <= 6143) || (num2 >= 4096 && num2 <= 4255) || (num2 >= 3840 && num2 <= 4095))
			{
				return true;
			}
		}
		return false;
	}

	private static void EnsureTypefaceForText(SKFont font, string text, string preferredFamily = null)
	{
		if (string.IsNullOrEmpty(text) || font.ContainsGlyphs(text))
		{
			return;
		}
		foreach (char c2 in text)
		{
			using SKTypeface sKTypeface = SKFontManager.Default.MatchCharacter(preferredFamily, SKFontStyle.Normal, null, c2) ?? SKFontManager.Default.MatchCharacter(c2);
			if (sKTypeface != null)
			{
				font.Typeface = sKTypeface;
				break;
			}
		}
	}

	private static float AdjustXForAlignment(float x, SKTextAlign align, SKTextBlob blob)
	{
		SKRect bounds = blob.Bounds;
		return align switch
		{
			SKTextAlign.Center => x - (bounds.Left + bounds.Right) * 0.5f, 
			SKTextAlign.Right => x - bounds.Right, 
			_ => x - bounds.Left, 
		};
	}

	private void DrawTextSmart(SKCanvas canvas, string text, float x, float baselineY, SKTextAlign textAlign, SKFont font, SKPaint paint, string androidPreferredFamily = "sans-serif")
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = font.Typeface?.FamilyName?.ToLowerInvariant() ?? "";
		bool flag = true;
		for (int num = 0; num < text.Length; num++)
		{
			if (text[num] > '\u007f')
			{
				flag = false;
				break;
			}
		}
		if (flag || text2.Contains("lcd"))
		{
			if (OperatingSystem.IsAndroid())
			{
				EnsureTypefaceForText(font, text, androidPreferredFamily);
			}
			else
			{
				EnsureTypefaceForText(font, text);
			}
			canvas.DrawText(text, x, baselineY, textAlign, font, paint);
			return;
		}
		bool flag2 = NeedsShaping(text);
		if (OperatingSystem.IsAndroid())
		{
			EnsureTypefaceForText(font, text, androidPreferredFamily);
		}
		else
		{
			EnsureTypefaceForText(font, text);
		}
		if (!flag2)
		{
			canvas.DrawText(text, x, baselineY, textAlign, font, paint);
			return;
		}
		SKTypeface sKTypeface = font.Typeface ?? SKTypeface.Default;
		nint handle = sKTypeface.Handle;
		if (!_shaperCache.TryGetValue(handle, out SKShaper value))
		{
			value = new SKShaper(sKTypeface);
			_shaperCache.Add(handle, value);
		}
		using SKTextBlob sKTextBlob = ToTextBlobCompat(value.Shape(text, font), font);
		float num2 = AdjustXForAlignment(x, textAlign, sKTextBlob);
		canvas.DrawText(sKTextBlob, num2, baselineY, paint);
	}

	private static SKTextBlob ToTextBlobCompat(SKShaper.Result result, SKFont font)
	{
		uint[] codepoints = result.Codepoints;
		SKPoint[] points = result.Points;
		using SKTextBlobBuilder sKTextBlobBuilder = new SKTextBlobBuilder();
		SKRawRunBuffer<SKPoint> sKRawRunBuffer = sKTextBlobBuilder.AllocateRawPositionedRun(font, codepoints.Length);
		Span<ushort> glyphs = sKRawRunBuffer.Glyphs;
		Span<SKPoint> positions = sKRawRunBuffer.Positions;
		for (int num = 0; num < codepoints.Length; num++)
		{
			glyphs[num] = (ushort)codepoints[num];
			positions[num] = points[num];
		}
		return sKTextBlobBuilder.Build();
	}

	private void DrawInnerBackground(SKCanvas canvas)
	{
		if ((ViewModel?.GaugeInnerBackgroundColor ?? Colors.Transparent) == Colors.Transparent)
		{
			return;
		}
		if (Paint_InnerBackground == null)
		{
			UpdateShader(ref Paint_InnerBackground, ViewModel.GaugeInnerBackgroundShader, GaugeInnerBackground);
		}
		Paint_InnerBackground.Style = SKPaintStyle.Fill;
		Paint_InnerBackground.IsAntialias = true;
		Paint_InnerBackground.Color = GaugeInnerBackground;
		if (_layout.IsFullCircle)
		{
			canvas.DrawCircle(_layout.Cx, _layout.Cy, _layout.InnerBgRadius, Paint_InnerBackground);
			return;
		}
		_pathGeneral.Reset();
		float num = _layout.StartAngle * ((float)Math.PI / 180f);
		float num2 = _layout.Cx + _layout.InnerBgRadius * MathF.Cos(num);
		float num3 = _layout.Cy + _layout.InnerBgRadius * MathF.Sin(num);
		_pathGeneral.MoveTo(num2, num3);
		_pathGeneral.ArcTo(new SKRect(_layout.Cx - _layout.InnerBgRadius, _layout.Cy - _layout.InnerBgRadius, _layout.Cx + _layout.InnerBgRadius, _layout.Cy + _layout.InnerBgRadius), _layout.StartAngle, _layout.SweepAngle, false);
		GaugeShapeType gaugeShapeType = ViewModel.GaugeShapeType;
		if ((uint)(gaugeShapeType - 3) <= 3u)
		{
			_pathGeneral.LineTo(_layout.Cx, _layout.Cy);
		}
		else
		{
			_pathGeneral.Close();
		}
		canvas.DrawPath(_pathGeneral, Paint_InnerBackground);
	}

	private float GetValueTextY(float cy, float radius)
	{
		if (ViewModel.GaugeNeedleStyle == GaugeNeedleStyle.ProgressFill)
		{
			_ = ViewModel.GaugeShapeType;
			float num = 0.1f;
			return cy + num * radius;
		}
		return cy + ViewModel.GaugeShapeType switch
		{
			GaugeShapeType.DefaultCircle => 1f, 
			GaugeShapeType.ThreeFourth => 0.3f, 
			GaugeShapeType.DefaultCircleRight => 0.1f, 
			GaugeShapeType.DefaultCircleLeft => 0.1f, 
			GaugeShapeType.HalfTop => 0.1f, 
			GaugeShapeType.HalfBottom => 0.4f, 
			GaugeShapeType.HalfLeft => -0.1f, 
			GaugeShapeType.HalfRight => -0.1f, 
			_ => 0.6f, 
		} * radius;
	}

	private float GetValueTextX(float radius)
	{
		if (ViewModel.GaugeNeedleStyle == GaugeNeedleStyle.ProgressFill)
		{
			switch (ViewModel.GaugeShapeType)
			{
			case GaugeShapeType.DefaultCircle:
			case GaugeShapeType.HalfTop:
			case GaugeShapeType.HalfBottom:
			case GaugeShapeType.ThreeFourth:
				return 0f;
			case GaugeShapeType.HalfLeft:
				return -0.2f * radius;
			case GaugeShapeType.HalfRight:
				return 0.2f * radius;
			case GaugeShapeType.DefaultCircleRight:
				return -0.2f * radius;
			case GaugeShapeType.DefaultCircleLeft:
				return -0.2f * radius;
			default:
				return 0f;
			}
		}
		float num;
		switch (ViewModel.GaugeShapeType)
		{
		case GaugeShapeType.DefaultCircle:
		case GaugeShapeType.ThreeFourth:
			num = 0f;
			break;
		case GaugeShapeType.DefaultCircleRight:
			num = -0.2f;
			break;
		case GaugeShapeType.DefaultCircleLeft:
			num = -0.2f;
			break;
		case GaugeShapeType.HalfTop:
			num = 0f;
			break;
		case GaugeShapeType.HalfBottom:
			num = 0f;
			break;
		case GaugeShapeType.HalfLeft:
			num = ScaleRadiusFactor * -1f;
			break;
		case GaugeShapeType.HalfRight:
			num = ScaleRadiusFactor;
			break;
		default:
			num = 0.6f;
			break;
		}
		return num * radius;
	}

	private void SubscribeViewModel(DashboardItemViewModel? vm)
	{
		IFrameTicker ticker = _ticker;
		if (ticker != null && ticker.IsRunning)
		{
			_ticker.Stop();
		}
		if (_lastViewModel != null)
		{
			_lastViewModel.PropertyChanged -= OnViewModelPropertyChanged;
		}
		if (_subscribedCollection != null)
		{
			_subscribedCollection.CollectionChanged -= OnLiveDataModelsCollectionChanged;
			_subscribedCollection = null;
		}
		foreach (LiveDataChartModelV2 key in _needleStates.Keys)
		{
			key.PropertyChanged -= OnModelValueChanged;
		}
		_needleStates.Clear();
		_lastViewModel = vm;
		if (vm == null)
		{
			return;
		}
		vm.PropertyChanged += OnViewModelPropertyChanged;
		if (vm.LiveDataModels == null)
		{
			return;
		}
		_subscribedCollection = vm.LiveDataModels;
		_subscribedCollection.CollectionChanged += OnLiveDataModelsCollectionChanged;
		foreach (LiveDataChartModelV2 liveDataModel in vm.LiveDataModels)
		{
			AttachLiveDataModel(liveDataModel);
		}
	}

	private void AttachLiveDataModel(LiveDataChartModelV2 model)
	{
		if (model != null)
		{
			model.PropertyChanged -= OnModelValueChanged;
			model.PropertyChanged += OnModelValueChanged;
			double num = NormalizeGaugeValue(model.FloatValue);
			_needleStates[model] = new NeedleState
			{
				Current = num,
				Target = num
			};
		}
	}

	private void DetachLiveDataModel(LiveDataChartModelV2 model)
	{
		if (model != null)
		{
			model.PropertyChanged -= OnModelValueChanged;
			_needleStates.Remove(model);
		}
	}

	private void OnLiveDataModelsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnLiveDataModelsCollectionChanged(sender, e);
			});
		}
		else
		{
			if (_isDisposed || Handler == null || sender != _subscribedCollection)
			{
				return;
			}
			if (e.Action == NotifyCollectionChangedAction.Reset)
			{
				foreach (LiveDataChartModelV2 key in _needleStates.Keys)
				{
					key.PropertyChanged -= OnModelValueChanged;
				}
				_needleStates.Clear();
				if (ViewModel?.LiveDataModels != null)
				{
					foreach (LiveDataChartModelV2 liveDataModel in ViewModel.LiveDataModels)
					{
						AttachLiveDataModel(liveDataModel);
					}
				}
			}
			else
			{
				if (e.OldItems != null)
				{
					foreach (object oldItem in e.OldItems)
					{
						if (oldItem is LiveDataChartModelV2 model)
						{
							DetachLiveDataModel(model);
						}
					}
				}
				if (e.NewItems != null)
				{
					foreach (object newItem in e.NewItems)
					{
						if (newItem is LiveDataChartModelV2 model2)
						{
							AttachLiveDataModel(model2);
						}
					}
				}
			}
			InvalidateSurface();
		}
	}

	private void OnModelValueChanged(object sender, PropertyChangedEventArgs e)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnModelValueChanged(sender, e);
			});
		}
		else
		{
			if (_isDisposed || Handler == null || _lastViewModel == null || !(sender is LiveDataChartModelV2 liveDataChartModelV) || !_needleStates.TryGetValue(liveDataChartModelV, out NeedleState value))
			{
				return;
			}
			if (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == "FloatValue")
			{
				double target = NormalizeGaugeValue(liveDataChartModelV.FloatValue);
				DashboardItemViewModel viewModel = ViewModel;
				if (viewModel == null || viewModel.AnimateNeedle)
				{
					value.Target = target;
					if (Math.Abs(value.Target - value.Current) >= 0.0001 && _ticker != null && !_ticker.IsRunning)
					{
						_ticker.Start();
					}
				}
				else
				{
					value.Current = (value.Target = target);
					IFrameTicker ticker = _ticker;
					if (ticker != null && ticker.IsRunning)
					{
						_ticker.Stop();
					}
				}
			}
			InvalidateSurface();
		}
	}

	public void Dispose()
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(Dispose);
		}
		else
		{
			if (_isDisposed)
			{
				return;
			}
			_isDisposed = true;
			DisposeTicker();
			SubscribeViewModel(null);
			foreach (ShaderPaintState value in _shaderPaintStates.Values)
			{
				value.Filter?.Dispose();
			}
			_shaderPaintStates.Clear();
			foreach (SKShaper value2 in _shaperCache.Values)
			{
				value2.Dispose();
			}
			_shaperCache.Clear();
			Paint_DrawGaugeRange?.Dispose();
			Paint_DrawScale?.Dispose();
			Paint_Ticks?.Dispose();
			Paint_Labels?.Dispose();
			Paint_Needle?.Dispose();
			Paint_Fill?.Dispose();
			Paint_NeedleKnob?.Dispose();
			Paint_MinMax?.Dispose();
			Paint_Value?.Dispose();
			Paint_Title?.Dispose();
			Paint_InnerBackground?.Dispose();
			Paint_Units?.Dispose();
			Paint_MultiValue?.Dispose();
			Paint_MultiUnits?.Dispose();
			Paint_MultiSeparator?.Dispose();
			_pathGeneral.Dispose();
			_pathPointer.Dispose();
			Font_Labels.Dispose();
			Font_Value.Dispose();
			Font_Title.Dispose();
			Font_Units.Dispose();
			Font_MultiValue.Dispose();
			Font_MultiUnits.Dispose();
			Font_MultiSeparator.Dispose();
		}
	}
}
