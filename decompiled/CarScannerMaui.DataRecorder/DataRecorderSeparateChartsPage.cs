using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Syncfusion.Maui.Toolkit.Charts;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecorderSeparateChartsPage.xaml")]
public class DataRecorderSeparateChartsPage : AutoAdjustableContentPage, IQueryAttributable
{
	private enum UIStates
	{
		Undefined,
		Star,
		Scroll
	}

	private volatile bool pageLoadStarted;

	private volatile bool pageLoadFinished;

	private UIStates _currentUIState;

	private Grid chartsGrid;

	private ToolbarItem zoomModeButton;

	private ToolbarItem zoomInItem;

	private ToolbarItem zoomOutItem;

	private int itemsCount;

	private ZoomMode _ZoomMode;

	private double _ZoomPositionX = 0.5;

	private double _ZoomFactorX = 1.0;

	private double _ZoomPositionY = 0.5;

	private double _ZoomFactorY = 1.0;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid topGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ScrollView chartsScroll;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	private IDataRecordContainer Container { get; set; }

	public ZoomMode ZoomMode
	{
		get
		{
			return _ZoomMode;
		}
		set
		{
			if (_ZoomMode != value)
			{
				_ZoomMode = value;
				OnPropertyChanged("ZoomMode");
			}
		}
	}

	public double ZoomPositionX
	{
		get
		{
			return _ZoomPositionX;
		}
		set
		{
			if (value != _ZoomPositionX)
			{
				_ZoomPositionX = value;
				OnPropertyChanged("ZoomPositionX");
			}
		}
	}

	public double ZoomFactorX
	{
		get
		{
			return _ZoomFactorX;
		}
		set
		{
			if (value != _ZoomFactorX)
			{
				_ZoomFactorX = value;
				OnPropertyChanged("ZoomFactorX");
			}
		}
	}

	public double ZoomPositionY
	{
		get
		{
			return _ZoomPositionY;
		}
		set
		{
			if (value != _ZoomPositionY)
			{
				_ZoomPositionY = value;
				OnPropertyChanged("ZoomPositionY");
			}
		}
	}

	public double ZoomFactorY
	{
		get
		{
			return _ZoomFactorY;
		}
		set
		{
			if (value != _ZoomFactorY)
			{
				_ZoomFactorY = value;
				OnPropertyChanged("ZoomFactorY");
			}
		}
	}

	public DataRecorderSeparateChartsPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderSeparateChartsPage.xaml.cs", 16);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderSeparateChartsPage.xaml.cs", 28);
		Container = NavigationArgumentReader.GetRequired<IDataRecordContainer>(query);
		Title = Container.Title;
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			PlatformHelper.IOSService.PopGestureEnabled = true;
		}
		base.OnNavigatedFrom(args);
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoadStarted)
		{
			pageLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecorderSeparateChartsPage.xaml.cs", 51);
			if (OperatingSystem.IsIOS())
			{
				PlatformHelper.IOSService.PopGestureEnabled = false;
			}
			InitializeComponent();
			chartsGrid = new Grid
			{
				RowSpacing = 0.0,
				ColumnSpacing = 0.0
			};
			Grid.SetRow((BindableObject)chartsGrid, 0);
			ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
			zoomModeButton = new ToolbarItem("X", "", ChangeZoomMode);
			ToolbarItems.Add(zoomModeButton);
			zoomInItem = new ToolbarItem("+", "", btnZoomIn_Clicked);
			zoomOutItem = new ToolbarItem("-", "", btnZoomOut_Clicked);
			PrepareCharts();
			pageLoadFinished = true;
			OnSizeChangedOnly(chartsScroll, EventArgs.Empty);
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void OnSizeChangedOnly(object? sender, EventArgs e)
	{
		if (pageLoadFinished && !(Width <= 0.0) && !(Height <= 0.0))
		{
			if (chartsScroll.Content == null && chartsGrid.Parent == null)
			{
				chartsScroll.Content = chartsGrid;
			}
			if (Height > Width && itemsCount < 3)
			{
				ApplyStarUI();
			}
			else
			{
				ApplyScrollUI();
			}
			UpdateZoomToolbarVisibility();
		}
	}

	private void ApplyStarUI()
	{
		if (_currentUIState != UIStates.Star)
		{
			double num = topGrid.Height;
			if (ad.Height > 0.0)
			{
				num -= ad.Height;
			}
			chartsGrid.HeightRequest = num;
			chartsGrid.RowDefinitions.Clear();
			for (int num2 = 0; num2 < itemsCount; num2++)
			{
				chartsGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			}
			for (int num3 = 0; num3 < itemsCount; num3++)
			{
				Grid.SetRow((BindableObject)(chartsGrid.Children[num3] as View), num3);
			}
			_currentUIState = UIStates.Star;
		}
	}

	private void ApplyScrollUI()
	{
		if (_currentUIState != UIStates.Scroll)
		{
			chartsGrid.HeightRequest = SharedSettings.Current.DataRecordChartItemHeight * (double)itemsCount;
			chartsGrid.RowDefinitions.Clear();
			for (int num = 0; num < itemsCount; num++)
			{
				chartsGrid.RowDefinitions.Add(new RowDefinition(SharedSettings.Current.DataRecordChartItemHeight));
			}
			for (int num2 = 0; num2 < itemsCount; num2++)
			{
				Grid.SetRow((BindableObject)(chartsGrid.Children[num2] as View), num2);
			}
			_currentUIState = UIStates.Scroll;
			InvalidateMeasure();
		}
	}

	private void PrepareCharts()
	{
		List<DataRecord> list = Container.Records.Where((DataRecord dataRecord) => dataRecord.IsSelected).ToList();
		itemsCount = list.Count;
		double num = double.NaN;
		double num2 = double.NaN;
		foreach (DataRecord item in list)
		{
			if (item.Elements == null || item.Elements.Count == 0)
			{
				continue;
			}
			if (double.IsNaN(num))
			{
				num = item.Elements[0].SecondsAdded;
			}
			if (double.IsNaN(num2))
			{
				List<DataRecordElement> elements = item.Elements;
				num2 = elements[elements.Count - 1].SecondsAdded;
			}
			if (double.IsFinite(item.Elements[0].SecondsAdded) && item.Elements[0].SecondsAdded < num)
			{
				num = item.Elements[0].SecondsAdded;
			}
			List<DataRecordElement> elements2 = item.Elements;
			if (double.IsFinite(elements2[elements2.Count - 1].SecondsAdded))
			{
				List<DataRecordElement> elements3 = item.Elements;
				if (elements3[elements3.Count - 1].SecondsAdded > num2)
				{
					List<DataRecordElement> elements4 = item.Elements;
					num2 = elements4[elements4.Count - 1].SecondsAdded;
				}
			}
		}
		int chartVisibleTime = (int)Math.Ceiling(num2 - num);
		foreach (DataRecord item2 in list)
		{
			item2.ChartVisibleTime = chartVisibleTime;
		}
		double totalSeconds = Container.TimeStarted.TimeOfDay.TotalSeconds;
		double num3 = totalSeconds;
		foreach (DataRecord item3 in list)
		{
			if (item3.Elements != null && item3.Elements.Count != 0)
			{
				double secondsAdded = item3.Elements.Last().SecondsAdded;
				if (secondsAdded > num3)
				{
					num3 = secondsAdded;
				}
			}
		}
		chartsGrid.RowDefinitions.Clear();
		chartsGrid.Children.Clear();
		foreach (DataRecord item4 in list)
		{
			SeparateChartControl separateChartControl = new SeparateChartControl(totalSeconds, num3)
			{
				BindingContext = item4,
				VerticalOptions = LayoutOptions.Fill
			};
			separateChartControl.VisibleRangeUpdated += ChartControl_VisibleRangeUpdated;
			Grid.SetRow((BindableObject)separateChartControl, chartsGrid.RowDefinitions.Count - 1);
			chartsGrid.Add(separateChartControl);
		}
	}

	private void UpdateZoomToolbarVisibility()
	{
		if (_currentUIState == UIStates.Star)
		{
			if (ToolbarItems.Contains(zoomInItem))
			{
				ToolbarItems.Remove(zoomInItem);
			}
			if (ToolbarItems.Contains(zoomOutItem))
			{
				ToolbarItems.Remove(zoomOutItem);
			}
		}
		else
		{
			if (!ToolbarItems.Contains(zoomInItem))
			{
				ToolbarItems.Add(zoomInItem);
			}
			if (!ToolbarItems.Contains(zoomOutItem))
			{
				ToolbarItems.Add(zoomOutItem);
			}
		}
	}

	private void ChartControl_VisibleRangeUpdated(SeparateChartControl sender, double minimum, double maximum)
	{
		foreach (SeparateChartControl item in chartsGrid.Children.Select((IView view) => (SeparateChartControl)view))
		{
			if (item != sender)
			{
				item.SetMinMax(minimum, maximum);
			}
		}
	}

	private void ChangeZoomMode()
	{
		switch (ZoomMode)
		{
		case ZoomMode.X:
			ZoomMode = ZoomMode.Y;
			break;
		case ZoomMode.Y:
			ZoomMode = ZoomMode.XY;
			break;
		case ZoomMode.XY:
			ZoomMode = ZoomMode.X;
			break;
		}
		zoomModeButton.Text = ZoomMode.ToString();
		foreach (SeparateChartControl item in chartsGrid.Children.Select((IView view) => (SeparateChartControl)view))
		{
			item.SetZoomBehave(ZoomMode);
		}
	}

	private void btnZoomIn_Clicked()
	{
		SharedSettings.Current.DataRecordChartItemHeight += 10.0;
		if (_currentUIState == UIStates.Star)
		{
			return;
		}
		foreach (RowDefinition rowDefinition in chartsGrid.RowDefinitions)
		{
			rowDefinition.Height = new GridLength(SharedSettings.Current.DataRecordChartItemHeight);
		}
	}

	private void btnZoomOut_Clicked()
	{
		SharedSettings.Current.DataRecordChartItemHeight = Math.Max(10.0, SharedSettings.Current.DataRecordChartItemHeight - 10.0);
		if (_currentUIState == UIStates.Star)
		{
			return;
		}
		foreach (RowDefinition rowDefinition in chartsGrid.RowDefinitions)
		{
			rowDefinition.Height = new GridLength(SharedSettings.Current.DataRecordChartItemHeight);
		}
	}

	private void SfCartesianChart_ZoomStart(object sender, ChartZoomStartEventArgs e)
	{
		if (ZoomMode == ZoomMode.X || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorX = e.CurrentZoomFactor;
			ZoomPositionX = e.CurrentZoomPosition;
		}
		if (ZoomMode == ZoomMode.Y || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorY = e.CurrentZoomFactor;
			ZoomPositionY = e.CurrentZoomPosition;
		}
	}

	private void SfCartesianChart_ZoomEnd(object sender, ChartZoomEventArgs e)
	{
		if (ZoomMode == ZoomMode.X || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorX = e.CurrentZoomFactor;
			ZoomPositionX = e.CurrentZoomPosition;
		}
		if (ZoomMode == ZoomMode.Y || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorY = e.CurrentZoomFactor;
			ZoomPositionY = e.CurrentZoomPosition;
		}
	}

	private void SfCartesianChart_ZoomDelta(object sender, ChartZoomDeltaEventArgs e)
	{
		if (ZoomMode == ZoomMode.X || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorX = e.CurrentZoomFactor;
			ZoomPositionX = e.CurrentZoomPosition;
		}
		if (ZoomMode == ZoomMode.Y || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorY = e.CurrentZoomFactor;
			ZoomPositionY = e.CurrentZoomPosition;
		}
	}

	private void SfCartesianChart_ResetZoom(object sender, ChartResetZoomEventArgs e)
	{
		if (ZoomMode == ZoomMode.X || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorX = 1.0;
			ZoomPositionX = 0.0;
		}
		if (ZoomMode == ZoomMode.Y || ZoomMode == ZoomMode.XY)
		{
			ZoomFactorY = 1.0;
			ZoomPositionY = 0.5;
		}
	}

	private void ad_SizeChanged(object sender, EventArgs e)
	{
		if (_currentUIState == UIStates.Star)
		{
			double num = topGrid.Height;
			if (ad.Height > 0.0)
			{
				num -= ad.Height;
			}
			chartsGrid.HeightRequest = num;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("topGrid")]
	[MemberNotNull("chartsScroll")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		ScrollView scrollView = new ScrollView();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid = new Grid();
		DataRecorderSeparateChartsPage dataRecorderSeparateChartsPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecorderSeparateChartsPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecorderSeparateChartsPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dataRecorderSeparateChartsPage);
		if (dataRecorderSeparateChartsPage.StyleId == null)
		{
			dataRecorderSeparateChartsPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("topGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "topGrid";
		}
		scrollView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chartsScroll", (object)scrollView);
		if (scrollView.StyleId == null)
		{
			scrollView.StyleId = "chartsScroll";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		page = dataRecorderSeparateChartsPage;
		topGrid = grid;
		chartsScroll = scrollView;
		ad = complexAdViewV;
		dataRecorderSeparateChartsPage.SetValue(Page.PaddingProperty, new Thickness(5.0, 0.0));
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		scrollView.SizeChanged += dataRecorderSeparateChartsPage.OnSizeChangedOnly;
		scrollView.SetValue(View.VerticalOptionsProperty, LayoutOptions.Fill);
		grid.Children.Add(scrollView);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		complexAdViewV.SizeChanged += dataRecorderSeparateChartsPage.ad_SizeChanged;
		grid.Children.Add(complexAdViewV);
		dataRecorderSeparateChartsPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
