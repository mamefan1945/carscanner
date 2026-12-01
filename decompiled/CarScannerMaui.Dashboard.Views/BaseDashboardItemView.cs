using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.ViewModels;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Graphics;
using MR.Gestures;

namespace CarScannerMaui.Dashboard.Views;

[XamlFilePath("Dashboard\\Views\\BaseDashboardItemView.xaml")]
public class BaseDashboardItemView : MR.Gestures.ContentView
{
	private enum BackgroundColorIndicatorState
	{
		Default,
		Gradient,
		Low,
		High
	}

	private BackgroundColorIndicatorState _currentIndicatorState;

	private DashboardItemViewModel _prevViewModel;

	private DashboardItemTypes? _lastType;

	private static string[] BackgroundRelatedProperties = new string[18]
	{
		"ActualMaxFloatValue", "ActualMinFloatValue", "BackgroundColor", "ShowGradientBackground", "GradientColor1", "GradientColor2", "GradientEndPoint", "GradientStartPoint", "GradientOffsetPoint1", "GradientOffsetPoint2",
		"HighWarningBackgroundColor", "LowWarningBackgroundColor", "LowWarningBackgroundStart", "HighWarningBackgroundStart", "LowWarningBackgroundChangeColor", "HighWarningBackgroundChangeColor", "IsGradientRadial", "GradientRadialRadius"
	};

	private Microsoft.Maui.Controls.BoxView _gradientLayer;

	private Microsoft.Maui.Controls.BoxView _lowWarningLayer;

	private Microsoft.Maui.Controls.BoxView _highWarningLayer;

	private BackgroundColorIndicatorState _currentState;

	private Microsoft.Maui.Controls.Grid dragResizeOverlay;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Border RootBorder;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Grid RootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPresenter InnerContentPresenter;

	public DashboardItemViewModel VM { get; private set; }

	public View? InnerContentView
	{
		get
		{
			if (InnerContentPresenter == null)
			{
				return null;
			}
			return InnerContentPresenter.Content;
		}
	}

	public BaseDashboardItemView()
	{
		InitializeComponent();
	}

	protected override void OnBindingContextChanged()
	{
		base.OnBindingContextChanged();
		if (_prevViewModel != null)
		{
			_prevViewModel.PropertyChanged -= ViewModel_PropertyChanged;
		}
		if (BindingContext != null && BindingContext is DashboardItemViewModel vM)
		{
			VM = vM;
			VM.PropertyChanged += ViewModel_PropertyChanged;
		}
		else
		{
			VM = null;
		}
		_prevViewModel = VM;
		UpdateBackground(force: true);
		UpdateInnerContent(force: true);
	}

	private void ViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ActualMinFloatValue" || e.PropertyName == "ActualMaxFloatValue")
		{
			UpdateBackground(force: false);
		}
		else if (BackgroundRelatedProperties.Contains(e.PropertyName))
		{
			UpdateBackground(force: true);
		}
		else if (e.PropertyName == "ItemType")
		{
			UpdateInnerContent(force: true);
		}
	}

	private void UpdateInnerContent(bool force)
	{
		if (VM != null && InnerContentPresenter != null)
		{
			DashboardItemTypes itemType = VM.ItemType;
			if (force || _lastType != itemType)
			{
				_lastType = itemType;
				InnerContentPresenter.Content = CreateContentByType(itemType);
			}
		}
	}

	private View CreateContentByType(DashboardItemTypes type)
	{
		View view = null;
		view = type switch
		{
			DashboardItemTypes.TextVertical => (View)new VerticalTextDashboardItemContentView(), 
			DashboardItemTypes.Chart => new ChartDashboardItemContentView(), 
			DashboardItemTypes.Gauge => new GaugeDashboardItemContent(), 
			DashboardItemTypes.MultiPidBarChart => new MultiChartDashboardItem(), 
			DashboardItemTypes.TextHorizontal => new HorizontalTextDashboardItemContentView(), 
			DashboardItemTypes.LinearGauge => new LinearGaugeDashboardItemContentView(), 
			DashboardItemTypes.EmptyPlace => new DashboardEmptyItemView(), 
			DashboardItemTypes.ColorIndicator => new DashboardIndicatorItemContentView(), 
			DashboardItemTypes.Action => new ActionDashboardItemView(), 
			DashboardItemTypes.List => new ListDashboardItem(), 
			_ => throw new NotImplementedException(), 
		};
		view.BindingContext = BindingContext;
		return view;
	}

	private void UpdateBackground(bool force)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				UpdateBackground(force);
			});
		}
		else
		{
			if (VM == null || RootBorder == null || RootGrid == null || VM.FirstLiveDataModel == null)
			{
				return;
			}
			DashboardItemViewModel vM = VM;
			LiveDataChartModelV2 firstLiveDataModel = vM.FirstLiveDataModel;
			BackgroundColorIndicatorState backgroundColorIndicatorState = BackgroundColorIndicatorState.Default;
			if (vM.HighWarningBackgroundChangeColor && firstLiveDataModel.IsFloatPID && vM.ActualMaxFloatValue > vM.HighWarningBackgroundStart)
			{
				backgroundColorIndicatorState = BackgroundColorIndicatorState.High;
			}
			else if (vM.LowWarningBackgroundChangeColor && firstLiveDataModel.IsFloatPID && vM.ActualMinFloatValue < vM.LowWarningBackgroundStart)
			{
				backgroundColorIndicatorState = BackgroundColorIndicatorState.Low;
			}
			else if (vM.ShowGradientBackground)
			{
				backgroundColorIndicatorState = BackgroundColorIndicatorState.Gradient;
			}
			if (!force && backgroundColorIndicatorState == _currentState)
			{
				return;
			}
			_currentState = backgroundColorIndicatorState;
			if (_gradientLayer != null)
			{
				_gradientLayer.IsVisible = false;
			}
			if (_lowWarningLayer != null)
			{
				_lowWarningLayer.IsVisible = false;
			}
			if (_highWarningLayer != null)
			{
				_highWarningLayer.IsVisible = false;
			}
			switch (backgroundColorIndicatorState)
			{
			case BackgroundColorIndicatorState.High:
				if (_highWarningLayer == null)
				{
					_highWarningLayer = new Microsoft.Maui.Controls.BoxView
					{
						HorizontalOptions = LayoutOptions.Fill,
						VerticalOptions = LayoutOptions.Fill,
						BackgroundColor = vM.HighWarningBackgroundColor,
						IsVisible = true,
						Margin = 0.0
					};
					if (!RootGrid.Children.Contains(_highWarningLayer))
					{
						RootGrid.Children.Insert(0, _highWarningLayer);
					}
				}
				else
				{
					_highWarningLayer.BackgroundColor = vM.HighWarningBackgroundColor;
					_highWarningLayer.IsVisible = true;
				}
				RootBorder.Background = Colors.Transparent;
				break;
			case BackgroundColorIndicatorState.Low:
				if (_lowWarningLayer == null)
				{
					_lowWarningLayer = new Microsoft.Maui.Controls.BoxView
					{
						HorizontalOptions = LayoutOptions.Fill,
						VerticalOptions = LayoutOptions.Fill,
						BackgroundColor = vM.LowWarningBackgroundColor,
						IsVisible = true,
						Margin = 0.0
					};
					if (!RootGrid.Children.Contains(_lowWarningLayer))
					{
						RootGrid.Children.Insert(0, _lowWarningLayer);
					}
				}
				else
				{
					_lowWarningLayer.BackgroundColor = vM.LowWarningBackgroundColor;
					_lowWarningLayer.IsVisible = true;
				}
				RootBorder.Background = Colors.Transparent;
				break;
			case BackgroundColorIndicatorState.Gradient:
				if (_gradientLayer == null)
				{
					_gradientLayer = new Microsoft.Maui.Controls.BoxView
					{
						HorizontalOptions = LayoutOptions.Fill,
						VerticalOptions = LayoutOptions.Fill,
						IsVisible = true,
						Margin = 0.0
					};
					if (!RootGrid.Children.Contains(_gradientLayer))
					{
						RootGrid.Children.Insert(0, _gradientLayer);
					}
					force = true;
				}
				if (force)
				{
					if (VM.IsGradientRadial)
					{
						_gradientLayer.Background = new RadialGradientBrush(new GradientStopCollection
						{
							new GradientStop(vM.GradientColor1, (float)vM.GradientOffsetPoint1),
							new GradientStop(vM.GradientColor2, (float)vM.GradientOffsetPoint2)
						}, new Point(vM.GradientStartPoint.X, vM.GradientStartPoint.Y), VM.GradientRadialRadius);
					}
					else
					{
						_gradientLayer.Background = new LinearGradientBrush(new GradientStopCollection
						{
							new GradientStop(vM.GradientColor1, (float)vM.GradientOffsetPoint1),
							new GradientStop(vM.GradientColor2, (float)vM.GradientOffsetPoint2)
						}, new Point(vM.GradientStartPoint.X, vM.GradientStartPoint.Y), new Point(vM.GradientEndPoint.X, vM.GradientEndPoint.Y));
					}
				}
				_gradientLayer.IsVisible = true;
				break;
			case BackgroundColorIndicatorState.Default:
				RootBorder.Background = vM.BackgroundColor;
				break;
			}
		}
	}

	public void ShowDragResizeFrame()
	{
		if (dragResizeOverlay != null)
		{
			RootGrid.Children.Remove(dragResizeOverlay);
			dragResizeOverlay = null;
		}
		Color color = new Color(Colors.Red.Red, Colors.Red.Green, Colors.Red.Blue, 0.8f);
		dragResizeOverlay = new Microsoft.Maui.Controls.Grid
		{
			RowSpacing = 0.0,
			Padding = 0.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Fill
		};
		Microsoft.Maui.Controls.Label item = new Microsoft.Maui.Controls.Label
		{
			Text = "\ud83d\udd90",
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
			TextColor = Colors.Red,
			FontSize = 30.0
		};
		Microsoft.Maui.Controls.Border child = new Microsoft.Maui.Controls.Border
		{
			Stroke = new SolidColorBrush(color),
			StrokeThickness = Width * 0.08,
			StrokeShape = new Rectangle
			{
				Fill = Colors.Transparent
			}
		};
		dragResizeOverlay.Add(child);
		dragResizeOverlay.Children.Add(item);
		Microsoft.Maui.Controls.Grid.SetRow((BindableObject)dragResizeOverlay, 0);
		Microsoft.Maui.Controls.Grid.SetColumn((BindableObject)dragResizeOverlay, 0);
		RootGrid.Children.Add(dragResizeOverlay);
	}

	public void ShowSwapFrame()
	{
		if (dragResizeOverlay != null)
		{
			RootGrid.Children.Remove(dragResizeOverlay);
			dragResizeOverlay = null;
		}
		Color color = new Color(Colors.Red.Red, Colors.Red.Green, Colors.Red.Blue, 0.8f);
		dragResizeOverlay = new Microsoft.Maui.Controls.Grid
		{
			RowSpacing = 0.0,
			Padding = 0.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Fill
		};
		Microsoft.Maui.Controls.Border child = new Microsoft.Maui.Controls.Border
		{
			Stroke = new SolidColorBrush(color),
			StrokeThickness = Math.Max(2.0, Width * 0.02),
			StrokeShape = new Rectangle
			{
				Fill = Colors.Transparent
			}
		};
		dragResizeOverlay.Add(child);
		Microsoft.Maui.Controls.Grid.SetRow((BindableObject)dragResizeOverlay, 0);
		Microsoft.Maui.Controls.Grid.SetColumn((BindableObject)dragResizeOverlay, 0);
		RootGrid.Children.Add(dragResizeOverlay);
	}

	public void HideDragResizeOrSwapFrame()
	{
		if (dragResizeOverlay != null)
		{
			RootGrid.Children.Remove(dragResizeOverlay);
			dragResizeOverlay = null;
		}
		dragResizeOverlay = new Microsoft.Maui.Controls.Grid
		{
			RowSpacing = 0.0,
			Padding = 0.0,
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Fill
		};
	}

	internal void ClearResources()
	{
		if (VM != null)
		{
			try
			{
				VM.Dispose();
			}
			catch (Exception)
			{
			}
		}
		BindingContext = null;
		_prevViewModel = null;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("RootBorder")]
	[MemberNotNull("RootGrid")]
	[MemberNotNull("InnerContentPresenter")]
	private void InitializeComponent()
	{
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		RoundRectangle roundRectangle = new RoundRectangle();
		BindingExtension bindingExtension4 = new BindingExtension();
		ContentPresenter contentPresenter = new ContentPresenter();
		Microsoft.Maui.Controls.Grid grid = new Microsoft.Maui.Controls.Grid();
		Microsoft.Maui.Controls.Border border = new Microsoft.Maui.Controls.Border();
		BaseDashboardItemView baseDashboardItemView;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(baseDashboardItemView = this) ?? new NameScope());
		NameScope.SetNameScope(baseDashboardItemView, nameScope);
		border.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RootBorder", (object)border);
		if (border.StyleId == null)
		{
			border.StyleId = "RootBorder";
		}
		roundRectangle.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "RootGrid";
		}
		contentPresenter.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("InnerContentPresenter", (object)contentPresenter);
		if (contentPresenter.StyleId == null)
		{
			contentPresenter.StyleId = "InnerContentPresenter";
		}
		RootBorder = border;
		RootGrid = grid;
		InnerContentPresenter = contentPresenter;
		baseDashboardItemView.SetValue(Microsoft.Maui.Controls.ContentView.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		border.SetValue(VisualElement.InputTransparentProperty, true);
		border.SetValue(Microsoft.Maui.Controls.Border.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "FrameColor";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FrameColor, true) : default((Color, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FrameColor")
		});
		bindingExtension.TypedBinding.Mode = bindingExtension.Mode;
		bindingExtension.TypedBinding.Converter = bindingExtension.Converter;
		bindingExtension.TypedBinding.ConverterParameter = bindingExtension.ConverterParameter;
		bindingExtension.TypedBinding.StringFormat = bindingExtension.StringFormat;
		bindingExtension.TypedBinding.Source = bindingExtension.Source;
		bindingExtension.TypedBinding.UpdateSourceEventName = bindingExtension.UpdateSourceEventName;
		bindingExtension.TypedBinding.FallbackValue = bindingExtension.FallbackValue;
		bindingExtension.TypedBinding.TargetNullValue = bindingExtension.TargetNullValue;
		BindingBase typedBinding = bindingExtension.TypedBinding;
		border.SetBinding(Microsoft.Maui.Controls.Border.StrokeProperty, typedBinding);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "FrameSize";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FrameSize, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FrameSize")
		});
		bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
		bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
		bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
		bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
		bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
		bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
		bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
		bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
		BindingBase typedBinding2 = bindingExtension2.TypedBinding;
		border.SetBinding(Microsoft.Maui.Controls.Border.StrokeThicknessProperty, typedBinding2);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "CornerRadius";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CornerRadius, true) : default((double, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CornerRadius")
		});
		bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
		bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
		bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
		bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
		bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
		bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
		bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
		bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension3.TypedBinding;
		roundRectangle.SetBinding(RoundRectangle.CornerRadiusProperty, typedBinding3);
		border.SetValue(Microsoft.Maui.Controls.Border.StrokeShapeProperty, roundRectangle);
		grid.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "ContentPadding";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ContentPadding, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ContentPadding")
		});
		bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
		bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
		bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
		bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
		bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
		bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
		bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
		bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
		BindingBase typedBinding4 = bindingExtension4.TypedBinding;
		contentPresenter.SetBinding(ContentPresenter.PaddingProperty, typedBinding4);
		grid.Children.Add(contentPresenter);
		border.SetValue(Microsoft.Maui.Controls.Border.ContentProperty, grid);
		baseDashboardItemView.SetValue(Microsoft.Maui.Controls.ContentView.ContentProperty, border);
	}
}
