using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml")]
public class DashboardItemEditorPage : AutoAdjustableContentPage, IQueryAttributable
{
	private BaseDashboardItemView origView;

	private List<BaseDashboardPage> pages;

	private int currentPageIdx;

	private bool pageLoadStarted;

	private bool pageLoadFinished;

	public static string Clipboard = "";

	private double origWidth;

	private double origHeight;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ToolbarItem btnCopyPasteMenu;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private BaseDashboardItemView previewItem;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.ScrollView scrollView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker itemTypePicker;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SectionSingleDataSource sectionSingleDataSource;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SectionMultiDataSources multiDataSource;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SectionBarChartSources barChartDataSource;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnTitleColorIndicator;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnValueAndUnits;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnGauge;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnLinearGauge;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnChart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnBarChart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnList;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnFrameAndBackground;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSounds;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSizeAndPosition;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnMinMaxAvg;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnApplyTo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPasteStyle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCopyStyle;

	public DashboardItemViewModel Model { get; private set; }

	public DashboardItemEditorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 48);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("DashboardItemEditor");
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		DashboardItemEditorPageNavigationArgs required = NavigationArgumentReader.GetRequired<DashboardItemEditorPageNavigationArgs>(query);
		ApplyArguments(required);
	}

	private void ApplyArguments(DashboardItemEditorPageNavigationArgs args)
	{
		origView = args.OrigView;
		pages = args.Pages;
		currentPageIdx = args.CurrentPageIdx;
		Model = origView.VM;
		origWidth = origView.Width;
		origHeight = origView.Height;
		if (!double.IsFinite(origWidth) || origWidth < 0.0)
		{
			origWidth = 100.0;
		}
		if (!double.IsFinite(origHeight) || origHeight < 0.0)
		{
			origHeight = 100.0;
		}
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoadStarted)
		{
			pageLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 92);
			InitializeComponent();
			if (string.IsNullOrEmpty(Clipboard))
			{
				btnPasteStyle.IsVisible = false;
			}
			else
			{
				btnPasteStyle.IsVisible = true;
			}
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 99);
			try
			{
				if (pages[currentPageIdx] is Dash_CustomPage)
				{
					btnSizeAndPosition.IsVisible = true;
				}
				else
				{
					btnSizeAndPosition.IsVisible = false;
				}
			}
			catch (Exception)
			{
			}
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 115);
			DashboardItemTypes[] itemsSource = new DashboardItemTypes[10]
			{
				DashboardItemTypes.TextVertical,
				DashboardItemTypes.TextHorizontal,
				DashboardItemTypes.Chart,
				DashboardItemTypes.Gauge,
				DashboardItemTypes.LinearGauge,
				DashboardItemTypes.MultiPidBarChart,
				DashboardItemTypes.ColorIndicator,
				DashboardItemTypes.Action,
				DashboardItemTypes.List,
				DashboardItemTypes.EmptyPlace
			};
			BindingContext = Model;
			itemTypePicker.ItemsSource = itemsSource;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 130);
			Model.PropertyChanged -= Model_PropertyChanged;
			SizeChanged += DashboardItemEditorPage_SizeChanged;
			Model.PropertyChanged += Model_PropertyChanged;
			SetSourceSectionFromItemType();
			pageLoadFinished = true;
			DashboardItemEditorPage_SizeChanged(this, EventArgs.Empty);
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 137);
			if (OperatingSystem.IsIOS())
			{
				IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
				if (iOSService != null)
				{
					iOSService.PopGestureEnabled = false;
				}
			}
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
	{
		if (OperatingSystem.IsIOS())
		{
			IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
			if (iOSService != null)
			{
				iOSService.PopGestureEnabled = true;
			}
		}
		base.OnNavigatingFrom(args);
	}

	private void ElementVisible_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible" && Content is VerticalStackLayout view)
		{
			view.InvalidateMeasure();
		}
	}

	private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ItemType")
		{
			SetSourceSectionFromItemType();
			SetVisibleSections();
		}
	}

	private void SetVisibleSections()
	{
		if (Model != null && App.GetCurrentPage() == this)
		{
			switch (Model.ItemType)
			{
			case DashboardItemTypes.TextVertical:
			case DashboardItemTypes.TextHorizontal:
				btnValueAndUnits.IsVisible = true;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = true;
				btnApplyTo.IsVisible = true;
				btnTitle.IsVisible = true;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.ColorIndicator:
				btnValueAndUnits.IsVisible = false;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = false;
				btnApplyTo.IsVisible = true;
				btnTitle.IsVisible = false;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = true;
				break;
			case DashboardItemTypes.Action:
				btnValueAndUnits.IsVisible = false;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = false;
				btnApplyTo.IsVisible = true;
				btnTitle.IsVisible = true;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.Chart:
				btnValueAndUnits.IsVisible = true;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = true;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = true;
				btnApplyTo.IsVisible = true;
				btnTitle.IsVisible = true;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.Gauge:
				btnValueAndUnits.IsVisible = true;
				btnGauge.IsVisible = true;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = true;
				btnApplyTo.IsVisible = true;
				btnTitle.IsVisible = true;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.LinearGauge:
				btnValueAndUnits.IsVisible = true;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = true;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = true;
				btnApplyTo.IsVisible = true;
				btnTitle.IsVisible = true;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.MultiPidBarChart:
				btnTitle.IsVisible = true;
				btnValueAndUnits.IsVisible = true;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = true;
				btnMinMaxAvg.IsVisible = true;
				btnApplyTo.IsVisible = true;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.List:
				btnTitle.IsVisible = true;
				btnValueAndUnits.IsVisible = false;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = false;
				btnList.IsVisible = true;
				btnTitleColorIndicator.IsVisible = false;
				break;
			case DashboardItemTypes.EmptyPlace:
				btnValueAndUnits.IsVisible = false;
				btnGauge.IsVisible = false;
				btnLinearGauge.IsVisible = false;
				btnChart.IsVisible = false;
				btnBarChart.IsVisible = false;
				btnMinMaxAvg.IsVisible = false;
				btnApplyTo.IsVisible = false;
				btnTitle.IsVisible = false;
				btnList.IsVisible = false;
				btnTitleColorIndicator.IsVisible = false;
				break;
			}
			rootLayout.InvalidateMeasure();
		}
	}

	private void SetSourceSectionFromItemType()
	{
		switch (Model.ItemType)
		{
		case DashboardItemTypes.TextVertical:
		case DashboardItemTypes.TextHorizontal:
			sectionSingleDataSource.IsVisible = true;
			multiDataSource.IsVisible = false;
			barChartDataSource.IsVisible = false;
			break;
		case DashboardItemTypes.MultiPidBarChart:
			sectionSingleDataSource.IsVisible = false;
			multiDataSource.IsVisible = false;
			barChartDataSource.IsVisible = true;
			break;
		case DashboardItemTypes.Chart:
		case DashboardItemTypes.Gauge:
		case DashboardItemTypes.LinearGauge:
		case DashboardItemTypes.List:
			sectionSingleDataSource.IsVisible = false;
			multiDataSource.IsVisible = true;
			barChartDataSource.IsVisible = false;
			break;
		default:
			sectionSingleDataSource.IsVisible = true;
			multiDataSource.IsVisible = false;
			barChartDataSource.IsVisible = false;
			break;
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 379);
		if (scrollView == null)
		{
			return base.OnBackButtonPressed();
		}
		if (scrollView.Content == rootLayout)
		{
			if (Model != null)
			{
				Model.PropertyChanged -= Model_PropertyChanged;
			}
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
			if (pages != null && currentPageIdx >= 0 && currentPageIdx < pages.Count)
			{
				BaseDashboardPage baseDashboardPage = pages[currentPageIdx];
				if (baseDashboardPage != null && baseDashboardPage is Dash_CustomPage dash_CustomPage)
				{
					dash_CustomPage.UpdateViewItem(origView);
				}
			}
			return base.OnBackButtonPressed();
		}
		try
		{
			scrollView.Content = rootLayout;
			AnimateRootLayout();
			return true;
		}
		catch (Exception)
		{
			return base.OnBackButtonPressed();
		}
	}

	private async void AnimateRootLayout()
	{
		await rootLayout.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await rootLayout.TranslateTo(0.0, 0.0);
	}

	private void DashboardItemEditorPage_SizeChanged(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("DashboardItemEditorPage_SizeChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 422);
		if (!pageLoadFinished)
		{
			return;
		}
		LifecycleLogger.LogFire("DashboardItemEditorPage_SizeChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 425);
		SetVisibleSections();
		if (Height > Width)
		{
			LifecycleLogger.LogFire("DashboardItemEditorPage_SizeChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 429);
			rootGrid.ColumnDefinitions.Clear();
			rootGrid.RowDefinitions.Clear();
			double num = ((origHeight < Height / 3.0) ? origHeight : (Height / 3.0));
			double num2 = Math.Max(rootGrid.Width, origWidth);
			if (!double.IsFinite(num) || num <= 0.0)
			{
				num = 100.0;
			}
			if (!double.IsFinite(num2) || num2 <= 0.0)
			{
				num2 = 100.0;
			}
			rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = num
			});
			rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			rootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetColumn((BindableObject)previewItem, 0);
			Grid.SetRow((BindableObject)previewItem, 0);
			Grid.SetColumn((BindableObject)scrollView, 0);
			Grid.SetRow((BindableObject)scrollView, 1);
			previewItem.WidthRequest = num2;
			previewItem.HeightRequest = num;
		}
		else
		{
			LifecycleLogger.LogFire("DashboardItemEditorPage_SizeChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 451);
			rootGrid.ColumnDefinitions.Clear();
			rootGrid.RowDefinitions.Clear();
			double num3 = ((origWidth < Width / 2.0) ? origWidth : (Width / 2.0));
			double num4 = Math.Max(rootGrid.Height, origHeight);
			if (!double.IsFinite(num4) || num4 <= 0.0)
			{
				num4 = 100.0;
			}
			if (!double.IsFinite(num3) || num3 <= 0.0)
			{
				num3 = 100.0;
			}
			rootGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = num3
			});
			rootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			Grid.SetColumn((BindableObject)previewItem, 0);
			Grid.SetRow((BindableObject)previewItem, 0);
			Grid.SetColumn((BindableObject)scrollView, 1);
			Grid.SetRow((BindableObject)scrollView, 0);
			previewItem.WidthRequest = num3;
			previewItem.HeightRequest = num4;
		}
	}

	private void LockControl(object sender)
	{
		if (sender is Microsoft.Maui.Controls.VisualElement visualElement)
		{
			visualElement.IsEnabled = false;
		}
	}

	private async Task UnlockControl(object sender)
	{
		await Task.Delay(500);
		if (sender is Microsoft.Maui.Controls.VisualElement visualElement)
		{
			visualElement.IsEnabled = true;
		}
	}

	private async Task SetLoadingContent()
	{
		scrollView.Content = new Label
		{
			Text = Translate.GetString("common_Loading"),
			HorizontalTextAlignment = TextAlignment.Center,
			VerticalOptions = LayoutOptions.Center
		};
		await Task.Delay(15);
	}

	private async void btnFrameAndBackground_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnFrameAndBackground_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 500);
		LockControl(sender);
		await SetLoadingContent();
		SectionBackground section = new SectionBackground();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnTitle_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnTitle_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 513);
		LockControl(sender);
		await SetLoadingContent();
		SectionTitle section = new SectionTitle();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnValueAndUnits_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnValueAndUnits_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 526);
		LockControl(sender);
		await SetLoadingContent();
		SectionValueAndUnits section = new SectionValueAndUnits();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnGauge_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnGauge_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 539);
		LockControl(sender);
		await SetLoadingContent();
		SectionCircularGauge section = new SectionCircularGauge();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnLinearGauge_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnLinearGauge_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 552);
		LockControl(sender);
		await SetLoadingContent();
		SectionLinearGauge section = new SectionLinearGauge();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnChart_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnChart_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 565);
		LockControl(sender);
		await SetLoadingContent();
		SectionChart section = new SectionChart();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnSounds_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSounds_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 578);
		LockControl(sender);
		await SetLoadingContent();
		SectionSounds section = new SectionSounds();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnSizeAndPosition_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSizeAndPosition_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 591);
		LockControl(sender);
		await SetLoadingContent();
		SectionSizeAndPosition section = new SectionSizeAndPosition();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnApplyTo_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnApplyTo_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 604);
		LockControl(sender);
		await SetLoadingContent();
		SectionApplyTo section = new SectionApplyTo(new List<BaseDashboardPage>(pages), currentPageIdx);
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnMinMaxAvg_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnMinMaxAvg_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 617);
		LockControl(sender);
		await SetLoadingContent();
		SectionMinMaxAvg section = new SectionMinMaxAvg();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnBarChart_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnBarChart_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 630);
		LockControl(sender);
		await SetLoadingContent();
		SectionBarChart section = new SectionBarChart();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private void btnCopyStyle_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCopyStyle_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 645);
		CopyStyle();
	}

	private void CopyStyle()
	{
		if (BindingContext != null && BindingContext is DashboardItemViewModel vm)
		{
			CopyStyle(vm);
			btnPasteStyle.IsVisible = true;
			rootLayout.InvalidateMeasure();
		}
	}

	public static void CopyStyle(DashboardItemViewModel vm)
	{
		Clipboard = JsonConvert.SerializeObject(vm.Item, new JsonSerializerSettings
		{
			Converters = { (JsonConverter)new MauiColorJsonConverter() }
		});
	}

	private async void btnBack_Clicked(object sender, EventArgs e)
	{
		if (scrollView.Content == rootLayout)
		{
			if (Model != null)
			{
				Model.PropertyChanged -= Model_PropertyChanged;
			}
			DashboardXamlPage.Instance?.SaveDashboardConfiguration();
			if (pages != null && currentPageIdx >= 0 && currentPageIdx < pages.Count)
			{
				BaseDashboardPage baseDashboardPage = pages[currentPageIdx];
				if (baseDashboardPage != null && baseDashboardPage is Dash_CustomPage dash_CustomPage)
				{
					dash_CustomPage.UpdateViewItem(origView);
				}
			}
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
			await AppNavigation.GoBackAsync();
		}
		else
		{
			scrollView.Content = rootLayout;
			AnimateRootLayout();
		}
	}

	private async void btnCopyPasteMenu_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCopyPasteMenu_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 695);
		string copy = App.LocalizationManager["DashboardItemEditor_CopyStyle"];
		string paste = App.LocalizationManager["DashboardItemEditor_PasteStyle"];
		string text = await ActionSheetHelper.DisplayActionSheetCustom(buttons: (!string.IsNullOrEmpty(Clipboard)) ? new string[2] { copy, paste } : new string[1] { copy }, page: this, title: App.LocalizationManager["common_SelectAction"], cancel: App.LocalizationManager["common_Cancel"], destruction: null);
		if (text == copy)
		{
			CopyStyle();
		}
		else if (text == paste)
		{
			PasteStyle();
		}
	}

	private void btnPasteStyle_Tapped(object sender, EventArgs e)
	{
		PasteStyle();
	}

	private void PasteStyle()
	{
		if (BindingContext != null && BindingContext is DashboardItemViewModel vm && !string.IsNullOrEmpty(Clipboard))
		{
			PasteStyle(vm);
		}
	}

	private async void btnList_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnList_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 734);
		LockControl(sender);
		await SetLoadingContent();
		SectionList section = new SectionList();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	private async void btnTitleColorIndicator_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnTitleColorIndicator_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 747);
		LockControl(sender);
		await SetLoadingContent();
		SectionColorIndicatorTitle section = new SectionColorIndicatorTitle();
		scrollView.Content = section;
		await section.TranslateTo(Width, 0.0, 0u);
		await scrollView.ScrollToAsync(0.0, 0.0, animated: false);
		await section.TranslateTo(0.0, 0.0);
		await UnlockControl(sender);
	}

	public static void PasteStyle(DashboardItemViewModel vm)
	{
		LifecycleLogger.LogFire("PasteStyle", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\ItemEditor\\DashboardItemEditorPage.xaml.cs", 760);
		if (string.IsNullOrEmpty(Clipboard))
		{
			return;
		}
		try
		{
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.Converters.Add(new MauiColorJsonConverter());
			DashboardItem dashboardItem = JsonConvert.DeserializeObject<DashboardItem>(Clipboard, jsonSerializerSettings);
			if (dashboardItem == null)
			{
				return;
			}
			Type type = dashboardItem.GetType();
			List<PropertyInfo> markedProperties = SectionApplyTo.GetMarkedProperties<VisualStyleAttribute>(dashboardItem.GetType());
			List<PropertyInfo> markedProperties2 = SectionApplyTo.GetMarkedProperties<ColorStyleAttribute>(dashboardItem.GetType());
			List<string> list = (from propertyInfo in markedProperties.Concat(markedProperties2)
				select propertyInfo.Name).Distinct().ToList();
			Type type2 = vm.GetType();
			foreach (string item in list)
			{
				object value = type.GetProperty(item).GetValue(dashboardItem);
				type2.GetProperty(item)?.SetValue(vm, value);
			}
			for (int num = 0; num < dashboardItem.DataSources.Count && num < vm.LiveDataModels.Count; num++)
			{
				vm.LiveDataModels[num].ItemColor = dashboardItem.DataSources[num].ItemColor;
			}
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("btnCopyPasteMenu")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("previewItem")]
	[MemberNotNull("scrollView")]
	[MemberNotNull("rootLayout")]
	[MemberNotNull("itemTypePicker")]
	[MemberNotNull("sectionSingleDataSource")]
	[MemberNotNull("multiDataSource")]
	[MemberNotNull("barChartDataSource")]
	[MemberNotNull("btnTitle")]
	[MemberNotNull("btnTitleColorIndicator")]
	[MemberNotNull("btnValueAndUnits")]
	[MemberNotNull("btnGauge")]
	[MemberNotNull("btnLinearGauge")]
	[MemberNotNull("btnChart")]
	[MemberNotNull("btnBarChart")]
	[MemberNotNull("btnList")]
	[MemberNotNull("btnFrameAndBackground")]
	[MemberNotNull("btnSounds")]
	[MemberNotNull("btnSizeAndPosition")]
	[MemberNotNull("btnMinMaxAvg")]
	[MemberNotNull("btnApplyTo")]
	[MemberNotNull("btnPasteStyle")]
	[MemberNotNull("btnCopyStyle")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DashboardItemTypeToLocalizedTitleConverter value = new DashboardItemTypeToLocalizedTitleConverter();
		ToolbarItem toolbarItem = new ToolbarItem();
		BaseDashboardItemView baseDashboardItemView = new BaseDashboardItemView();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		SectionSingleDataSource sectionSingleDataSource = new SectionSingleDataSource();
		SectionMultiDataSources sectionMultiDataSources = new SectionMultiDataSources();
		SectionBarChartSources sectionBarChartSources = new SectionBarChartSources();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsAction settingsAction2 = new SettingsAction();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsAction settingsAction3 = new SettingsAction();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsAction settingsAction4 = new SettingsAction();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsAction settingsAction5 = new SettingsAction();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsAction settingsAction6 = new SettingsAction();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsAction settingsAction7 = new SettingsAction();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsAction settingsAction8 = new SettingsAction();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsAction settingsAction9 = new SettingsAction();
		TranslateExtension translateExtension13 = new TranslateExtension();
		SettingsAction settingsAction10 = new SettingsAction();
		TranslateExtension translateExtension14 = new TranslateExtension();
		SettingsAction settingsAction11 = new SettingsAction();
		TranslateExtension translateExtension15 = new TranslateExtension();
		SettingsAction settingsAction12 = new SettingsAction();
		TranslateExtension translateExtension16 = new TranslateExtension();
		SettingsAction settingsAction13 = new SettingsAction();
		TranslateExtension translateExtension17 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension18 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		Microsoft.Maui.Controls.ScrollView scrollView = new Microsoft.Maui.Controls.ScrollView();
		Grid grid = new Grid();
		DashboardItemEditorPage dashboardItemEditorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dashboardItemEditorPage = this) ?? new NameScope());
		NameScope.SetNameScope(dashboardItemEditorPage, nameScope);
		toolbarItem.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCopyPasteMenu", (object)toolbarItem);
		if (toolbarItem.StyleId == null)
		{
			toolbarItem.StyleId = "btnCopyPasteMenu";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootGrid";
		}
		baseDashboardItemView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("previewItem", (object)baseDashboardItemView);
		if (baseDashboardItemView.StyleId == null)
		{
			baseDashboardItemView.StyleId = "previewItem";
		}
		scrollView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("scrollView", (object)scrollView);
		if (scrollView.StyleId == null)
		{
			scrollView.StyleId = "scrollView";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootLayout", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "rootLayout";
		}
		settingsPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("itemTypePicker", (object)settingsPicker);
		if (settingsPicker.StyleId == null)
		{
			settingsPicker.StyleId = "itemTypePicker";
		}
		sectionSingleDataSource.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("sectionSingleDataSource", (object)sectionSingleDataSource);
		if (sectionSingleDataSource.StyleId == null)
		{
			sectionSingleDataSource.StyleId = "sectionSingleDataSource";
		}
		sectionMultiDataSources.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("multiDataSource", (object)sectionMultiDataSources);
		if (sectionMultiDataSources.StyleId == null)
		{
			sectionMultiDataSources.StyleId = "multiDataSource";
		}
		sectionBarChartSources.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("barChartDataSource", (object)sectionBarChartSources);
		if (sectionBarChartSources.StyleId == null)
		{
			sectionBarChartSources.StyleId = "barChartDataSource";
		}
		label.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnTitle", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnTitle";
		}
		settingsAction2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnTitleColorIndicator", (object)settingsAction2);
		if (settingsAction2.StyleId == null)
		{
			settingsAction2.StyleId = "btnTitleColorIndicator";
		}
		settingsAction3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnValueAndUnits", (object)settingsAction3);
		if (settingsAction3.StyleId == null)
		{
			settingsAction3.StyleId = "btnValueAndUnits";
		}
		settingsAction4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnGauge", (object)settingsAction4);
		if (settingsAction4.StyleId == null)
		{
			settingsAction4.StyleId = "btnGauge";
		}
		settingsAction5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnLinearGauge", (object)settingsAction5);
		if (settingsAction5.StyleId == null)
		{
			settingsAction5.StyleId = "btnLinearGauge";
		}
		settingsAction6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnChart", (object)settingsAction6);
		if (settingsAction6.StyleId == null)
		{
			settingsAction6.StyleId = "btnChart";
		}
		settingsAction7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBarChart", (object)settingsAction7);
		if (settingsAction7.StyleId == null)
		{
			settingsAction7.StyleId = "btnBarChart";
		}
		settingsAction8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnList", (object)settingsAction8);
		if (settingsAction8.StyleId == null)
		{
			settingsAction8.StyleId = "btnList";
		}
		settingsAction9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnFrameAndBackground", (object)settingsAction9);
		if (settingsAction9.StyleId == null)
		{
			settingsAction9.StyleId = "btnFrameAndBackground";
		}
		settingsAction10.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSounds", (object)settingsAction10);
		if (settingsAction10.StyleId == null)
		{
			settingsAction10.StyleId = "btnSounds";
		}
		settingsAction11.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSizeAndPosition", (object)settingsAction11);
		if (settingsAction11.StyleId == null)
		{
			settingsAction11.StyleId = "btnSizeAndPosition";
		}
		settingsAction12.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnMinMaxAvg", (object)settingsAction12);
		if (settingsAction12.StyleId == null)
		{
			settingsAction12.StyleId = "btnMinMaxAvg";
		}
		settingsAction13.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnApplyTo", (object)settingsAction13);
		if (settingsAction13.StyleId == null)
		{
			settingsAction13.StyleId = "btnApplyTo";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPasteStyle", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnPasteStyle";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCopyStyle", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnCopyStyle";
		}
		btnCopyPasteMenu = toolbarItem;
		rootGrid = grid;
		previewItem = baseDashboardItemView;
		this.scrollView = scrollView;
		rootLayout = verticalStackLayout;
		itemTypePicker = settingsPicker;
		this.sectionSingleDataSource = sectionSingleDataSource;
		multiDataSource = sectionMultiDataSources;
		barChartDataSource = sectionBarChartSources;
		btnTitle = settingsAction;
		btnTitleColorIndicator = settingsAction2;
		btnValueAndUnits = settingsAction3;
		btnGauge = settingsAction4;
		btnLinearGauge = settingsAction5;
		btnChart = settingsAction6;
		btnBarChart = settingsAction7;
		btnList = settingsAction8;
		btnFrameAndBackground = settingsAction9;
		btnSounds = settingsAction10;
		btnSizeAndPosition = settingsAction11;
		btnMinMaxAvg = settingsAction12;
		btnApplyTo = settingsAction13;
		btnPasteStyle = settingsButton;
		btnCopyStyle = settingsButton2;
		translateExtension.Text = "DashboardItemEditor";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dashboardItemEditorPage.SetBinding(Microsoft.Maui.Controls.Page.TitleProperty, binding);
		dashboardItemEditorPage.SetValue(Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page.UseSafeAreaProperty, true);
		dashboardItemEditorPage.SetValue(Microsoft.Maui.Controls.NavigationPage.HasBackButtonProperty, false);
		dashboardItemEditorPage.Resources.Add("DashboardItemTypeToLocalizedTitleConverter", value);
		toolbarItem.Clicked += dashboardItemEditorPage.btnCopyPasteMenu_Clicked;
		toolbarItem.SetValue(MenuItem.TextProperty, "⋮");
		dashboardItemEditorPage.ToolbarItems.Add(toolbarItem);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		baseDashboardItemView.SetValue(Grid.RowProperty, 0);
		grid.Children.Add(baseDashboardItemView);
		scrollView.SetValue(Grid.RowProperty, 1);
		scrollView.SetValue(Microsoft.Maui.Controls.ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = dashboardItemEditorPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardItemEditorPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 54)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "DashboardItemEditor_DisplayType";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding2);
		staticResourceExtension2.Key = "DashboardItemTypeToLocalizedTitleConverter";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "DashboardItemTypeToLocalizedTitleConverter"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = settingsPicker;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = dashboardItemEditorPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, SettingsPicker.ItemDisplayConverterProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardItemEditorPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
		object obj4 = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "ItemType";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ItemType, true) : default((DashboardItemTypes, bool)), (DashboardItemViewModel P_0, DashboardItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ItemType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ItemType")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsPicker);
		verticalStackLayout.Children.Add(sectionSingleDataSource);
		verticalStackLayout.Children.Add(sectionMultiDataSources);
		verticalStackLayout.Children.Add(sectionBarChartSources);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = dashboardItemEditorPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, Microsoft.Maui.Controls.VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardItemEditorPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 24)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		label.SetValue(Microsoft.Maui.Controls.VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "DashboardItemEditor_Appearance";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label);
		translateExtension4.Text = "DashboardItemEditor_Title";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsAction.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction.Tapped += dashboardItemEditorPage.btnTitle_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		translateExtension5.Text = "DashboardItemEditor_Title";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsAction2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsAction2.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction2.Tapped += dashboardItemEditorPage.btnTitleColorIndicator_Tapped;
		verticalStackLayout.Children.Add(settingsAction2);
		translateExtension6.Text = "DashboardItemEditor_Value";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsAction3.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsAction3.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction3.Tapped += dashboardItemEditorPage.btnValueAndUnits_Tapped;
		verticalStackLayout.Children.Add(settingsAction3);
		translateExtension7.Text = "DashboardItemEditor_GaugeOptions";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsAction4.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsAction4.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction4.Tapped += dashboardItemEditorPage.btnGauge_Tapped;
		verticalStackLayout.Children.Add(settingsAction4);
		translateExtension8.Text = "DashboardItemEditor_LinearOptions";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsAction5.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsAction5.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction5.Tapped += dashboardItemEditorPage.btnLinearGauge_Tapped;
		verticalStackLayout.Children.Add(settingsAction5);
		translateExtension9.Text = "DashboardItemEditor_ChartOptions";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsAction6.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsAction6.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction6.Tapped += dashboardItemEditorPage.btnChart_Tapped;
		verticalStackLayout.Children.Add(settingsAction6);
		translateExtension10.Text = "DashboardItemEditor_ItemType_MultiPidBarChart";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsAction7.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsAction7.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction7.Tapped += dashboardItemEditorPage.btnBarChart_Tapped;
		verticalStackLayout.Children.Add(settingsAction7);
		translateExtension11.Text = "DashboardItemEditor_ListOptions";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsAction8.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsAction8.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction8.Tapped += dashboardItemEditorPage.btnList_Tapped;
		verticalStackLayout.Children.Add(settingsAction8);
		translateExtension12.Text = "DashboardItemEditor_BackgroundAndBorder";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsAction9.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsAction9.Tapped += dashboardItemEditorPage.btnFrameAndBackground_Tapped;
		verticalStackLayout.Children.Add(settingsAction9);
		translateExtension13.Text = "DashboardItemEditor_SoundWarnings";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsAction10.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsAction10.Tapped += dashboardItemEditorPage.btnSounds_Tapped;
		verticalStackLayout.Children.Add(settingsAction10);
		translateExtension14.Text = "DashboardItemEditor_ItemSizeAndPosition";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsAction11.SetBinding(SettingsItemBase.TitleProperty, binding14);
		settingsAction11.Tapped += dashboardItemEditorPage.btnSizeAndPosition_Tapped;
		verticalStackLayout.Children.Add(settingsAction11);
		translateExtension15.Text = "DashboardItemEditor_MinMaxAvg";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsAction12.SetBinding(SettingsItemBase.TitleProperty, binding15);
		settingsAction12.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction12.Tapped += dashboardItemEditorPage.btnMinMaxAvg_Tapped;
		verticalStackLayout.Children.Add(settingsAction12);
		translateExtension16.Text = "DashboardItemEditor_ApplyTo";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsAction13.SetBinding(SettingsItemBase.TitleProperty, binding16);
		settingsAction13.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsAction13.Tapped += dashboardItemEditorPage.btnApplyTo_Tapped;
		verticalStackLayout.Children.Add(settingsAction13);
		translateExtension17.Text = "DashboardItemEditor_PasteStyle";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsButton.SetValue(Microsoft.Maui.Controls.VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton.Tapped += dashboardItemEditorPage.btnPasteStyle_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension18.Text = "DashboardItemEditor_CopyStyle";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding18);
		settingsButton2.Tapped += dashboardItemEditorPage.btnCopyStyle_Tapped;
		verticalStackLayout.Children.Add(settingsButton2);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		dashboardItemEditorPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
