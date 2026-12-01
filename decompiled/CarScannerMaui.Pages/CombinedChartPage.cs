using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Controls.FastChart;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.Settings.SettingsPages;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\CombinedChartPage.xaml")]
public class CombinedChartPage : AutoAdjustableContentPage
{
	private const int MAX_ITEMS = 25;

	private volatile bool interfaceLoadStarted;

	private volatile bool interfaceLoadFinished;

	private ToolbarItem toolbarSettings;

	private ToolbarItem toolbarChart;

	private ToolbarItem toolbarLegend;

	private Queue<Color> chartColors = new Queue<Color>(new Color[36]
	{
		Color.FromArgb("#F44336"),
		Color.FromArgb("#2962FF"),
		Color.FromArgb("#43A047"),
		Color.FromArgb("#00ACC1"),
		Color.FromArgb("#6D4C41"),
		Color.FromArgb("#8E24AA"),
		Color.FromArgb("#FFB300"),
		Color.FromArgb("#C0CA33"),
		Color.FromArgb("#757575"),
		Color.FromArgb("#5E35B1"),
		Color.FromArgb("#3949AB"),
		Color.FromArgb("#1E88E5"),
		Color.FromArgb("#039BE5"),
		Color.FromArgb("#00897B"),
		Color.FromArgb("#7CB342"),
		Color.FromArgb("#FDD835"),
		Color.FromArgb("#FB8C00"),
		Color.FromArgb("#F4511E"),
		Color.FromArgb("#546E7A"),
		Color.FromArgb("#00C853"),
		Color.FromArgb("#AA00FF"),
		Color.FromArgb("#6200EA"),
		Color.FromArgb("#0091EA"),
		Color.FromArgb("#00B8D4"),
		Color.FromArgb("#D81B60"),
		Colors.Gray,
		Color.FromArgb("#00838F"),
		Color.FromArgb("#A1887F"),
		Color.FromArgb("#7E57C2"),
		Color.FromArgb("#C2185B"),
		Color.FromArgb("#558B2F"),
		Color.FromArgb("#E53935"),
		Color.FromArgb("#394A59"),
		Color.FromArgb("#FFA726"),
		Color.FromArgb("#90A4AE"),
		Color.FromArgb("#26C6DA")
	});

	private bool IsChartLegendVisible = true;

	private bool IsChartVisible = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private FastLineChart chart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private TapGestureRecognizer chartTapGestureRecognizer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton btnHint;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LegacyCollectionView list;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	private DashboardItemViewModel Model { get; set; }

	public CombinedChartPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 17);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnLiveData");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!interfaceLoadStarted)
		{
			interfaceLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 35);
			InitializeComponent();
			toolbarSettings = new ToolbarItem("", "toolbar_settings.png", btnSettingsClicked);
			toolbarChart = new ToolbarItem("", "toolbar_charts.png", btnChartClicked);
			toolbarLegend = new ToolbarItem("", "toolbar_legend.png", btnLegendClicked);
			ToolbarItems.Add(toolbarLegend);
			ToolbarItems.Add(toolbarSettings);
			ToolbarItems.Add(toolbarChart);
			if (SharedSettings.Current.AdsProductPurchased)
			{
				ad.IsVisible = false;
			}
			else
			{
				ad.IsVisible = true;
			}
			DashboardItem dashboardItem = new DashboardItem
			{
				ItemType = DashboardItemTypes.Chart,
				UseCustomInterval = false,
				UseCustomMinMax = false
			};
			if (!string.IsNullOrEmpty(SharedSettings.Current.MultiPidsSelected))
			{
				string[] array = SharedSettings.Current.MultiPidsSelected.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
				for (int num = 0; num < 25 && num < array.Length; num++)
				{
					if (int.TryParse(array[num].Trim(), out var id) && LiveDataPIDModel.PIDCollection.FirstOrDefault((PID pID) => pID.Id == id) != null)
					{
						dashboardItem.DataSources.Add(new DashboardItemDataSource
						{
							PID_Id = id,
							ItemColor = chartColors.Dequeue()
						});
					}
				}
			}
			if (dashboardItem.DataSources.Count == 0)
			{
				dashboardItem.DataSources.Add(new DashboardItemDataSource
				{
					PID_Id = PID.Empty.Id,
					ItemColor = chartColors.Dequeue()
				});
			}
			Model = new DashboardItemViewModel(dashboardItem)
			{
				LiveDataShowTime = SharedSettings.Current.LiveDataShowTime
			};
			BindingContext = Model;
			MainAppRequestProducer.Delegate = AddRequestsDelegate;
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
			if (Model.LiveDataModels.Count == 0 || Model.LiveDataModels.All((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID == PID.Empty))
			{
				btnHint.IsVisible = true;
				chart.IsVisible = false;
				list.IsVisible = false;
			}
			else
			{
				btnHint.IsVisible = false;
				chart.IsVisible = true;
				list.IsVisible = true;
			}
			interfaceLoadFinished = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 162);
		if (interfaceLoadStarted)
		{
			MainAppRequestProducer.Delegate = null;
			if (Model != null && Model.LiveDataModels != null)
			{
				foreach (LiveDataChartModelV2 liveDataModel in Model.LiveDataModels)
				{
					liveDataModel?.Unsubscribe();
				}
			}
			chart?.UnsubscribeAndClear();
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
		}
		return base.OnBackButtonPressed();
	}

	private async void btnSettingsClicked()
	{
		LifecycleLogger.LogFire("btnSettingsClicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 184);
		List<IPID> preSelectedPid = Model.LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID).ToList();
		int maxItems = 25;
		if (!SharedSettings.Current.AdsProductPurchased)
		{
			maxItems = 2;
		}
		List<IPID> list = await PIDSelector.SelectMultiplePIDsAsync(preSelectedPid, (PID pid) => pid is IPIDFloatValue, maxItems);
		if (list != null)
		{
			if (list.Count == 0)
			{
				list.Add(PID.Empty);
			}
			SharedSettings.Current.MultiPidsSelected = string.Join(";", list.Select((IPID iPID) => iPID.Id.ToString()));
			SincronizeModels(list);
			UpdateInterface();
		}
	}

	private void SincronizeModels(List<IPID> pids)
	{
		LifecycleLogger.LogFire("SincronizeModels", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 208);
		List<LiveDataChartModelV2> list = new List<LiveDataChartModelV2>();
		foreach (LiveDataChartModelV2 model in Model.LiveDataModels)
		{
			if (!pids.Any((IPID iPID) => iPID == model.SelectedPID))
			{
				list.Add(model);
			}
		}
		foreach (LiveDataChartModelV2 item2 in list)
		{
			chartColors.Enqueue(item2.ItemColor);
			Model.LiveDataModels.Remove(item2);
			item2.Unsubscribe();
		}
		foreach (IPID pid in pids)
		{
			if (chartColors.Count != 0 && !Model.LiveDataModels.Any((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID == pid))
			{
				LiveDataChartModelV2 item = new LiveDataChartModelV2
				{
					SelectedPID = pid,
					ItemColor = chartColors.Dequeue()
				};
				Model.LiveDataModels.Add(item);
			}
		}
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private void AddRequestsDelegate(List<OBDRequest> requests)
	{
		foreach (LiveDataChartModelV2 liveDataModel in Model.LiveDataModels)
		{
			LiveDataPIDModel.GetRequests(liveDataModel.SelectedPID, requests);
		}
	}

	private void btnChartClicked()
	{
		IsChartVisible = !IsChartVisible;
		UpdateInterface();
	}

	private void btnLegendClicked()
	{
		IsChartLegendVisible = !IsChartLegendVisible;
		UpdateInterface();
	}

	private void btnHint_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnHint_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 277);
		btnSettingsClicked();
	}

	private void ContentPagePlus_Loaded(object sender, EventArgs e)
	{
		if (interfaceLoadFinished)
		{
			if (Model.LiveDataModels.Count == 0 || Model.LiveDataModels.All((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID == PID.Empty))
			{
				btnHint.IsVisible = true;
				chart.IsVisible = false;
				list.IsVisible = false;
			}
			else
			{
				btnHint.IsVisible = false;
			}
		}
	}

	private void chartTapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		chart.ShowUnitsOnYAxes = !chart.ShowUnitsOnYAxes;
	}

	private void UpdateInterface()
	{
		LifecycleLogger.LogFire("UpdateInterface", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\CombinedChartPage.xaml.cs", 305);
		list.IsVisible = IsChartLegendVisible;
		chart.IsVisible = IsChartVisible;
		if (IsChartLegendVisible && !IsChartVisible)
		{
			rootGrid.ColumnDefinitions.Clear();
			rootGrid.RowDefinitions.Clear();
			rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Star
			});
			rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			Grid.SetRow((BindableObject)list, 0);
			Grid.SetColumn((BindableObject)list, 0);
			Grid.SetRow((BindableObject)ad, 1);
			Grid.SetColumn((BindableObject)ad, 0);
			Grid.SetColumnSpan((BindableObject)ad, 1);
			list.MaximumHeightRequest = double.PositiveInfinity;
			list.MaximumWidthRequest = double.PositiveInfinity;
			ToolbarItems.Clear();
			ToolbarItems.Add(toolbarChart);
			ToolbarItems.Add(toolbarSettings);
		}
		else if (!IsChartLegendVisible && IsChartVisible)
		{
			rootGrid.ColumnDefinitions.Clear();
			rootGrid.RowDefinitions.Clear();
			rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Star
			});
			rootGrid.RowDefinitions.Add(new RowDefinition
			{
				Height = GridLength.Auto
			});
			Grid.SetRow((BindableObject)chart, 0);
			Grid.SetColumn((BindableObject)chart, 0);
			Grid.SetRow((BindableObject)ad, 1);
			Grid.SetColumn((BindableObject)ad, 0);
			Grid.SetColumnSpan((BindableObject)ad, 1);
			ToolbarItems.Clear();
			ToolbarItems.Add(toolbarLegend);
			ToolbarItems.Add(toolbarSettings);
		}
		else
		{
			if (Width > Height)
			{
				rootGrid.ColumnDefinitions.Clear();
				rootGrid.RowDefinitions.Clear();
				rootGrid.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Star
				});
				rootGrid.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
				rootGrid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = GridLength.Star
				});
				rootGrid.ColumnDefinitions.Add(new ColumnDefinition
				{
					Width = GridLength.Auto
				});
				Grid.SetRow((BindableObject)chart, 0);
				Grid.SetColumn((BindableObject)chart, 0);
				Grid.SetRow((BindableObject)list, 0);
				Grid.SetColumn((BindableObject)list, 1);
				Grid.SetRow((BindableObject)ad, 1);
				Grid.SetColumn((BindableObject)ad, 0);
				Grid.SetColumnSpan((BindableObject)ad, 2);
				if (IsChartVisible)
				{
					double maximumWidthRequest = rootGrid.Width * 0.4;
					list.MaximumWidthRequest = maximumWidthRequest;
					list.MaximumHeightRequest = double.PositiveInfinity;
				}
				else
				{
					list.MaximumWidthRequest = double.PositiveInfinity;
					list.MaximumHeightRequest = double.PositiveInfinity;
				}
			}
			else
			{
				rootGrid.ColumnDefinitions.Clear();
				rootGrid.RowDefinitions.Clear();
				rootGrid.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Star
				});
				rootGrid.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
				rootGrid.RowDefinitions.Add(new RowDefinition
				{
					Height = GridLength.Auto
				});
				Grid.SetRow((BindableObject)chart, 0);
				Grid.SetRow((BindableObject)list, 1);
				Grid.SetRow((BindableObject)ad, 2);
				Grid.SetColumn((BindableObject)chart, 0);
				Grid.SetColumn((BindableObject)list, 0);
				Grid.SetColumn((BindableObject)ad, 0);
				Grid.SetColumnSpan((BindableObject)ad, 1);
				if (IsChartVisible)
				{
					double maximumHeightRequest = rootGrid.Height * 0.4;
					list.MaximumWidthRequest = rootGrid.Width;
					list.MaximumHeightRequest = maximumHeightRequest;
				}
			}
			ToolbarItems.Clear();
			ToolbarItems.Add(toolbarChart);
			ToolbarItems.Add(toolbarLegend);
			ToolbarItems.Add(toolbarSettings);
		}
		if (Model.LiveDataModels.Count == 0)
		{
			btnHint.IsVisible = true;
		}
		else if (Model.LiveDataModels.Count == 1 && Model.LiveDataModels[0].SelectedPID == PID.Empty)
		{
			btnHint.IsVisible = true;
		}
		else
		{
			btnHint.IsVisible = false;
		}
		rootGrid.InvalidateMeasure();
	}

	private void ContentPagePlus_SizeChanged(object sender, EventArgs e)
	{
		if (interfaceLoadFinished)
		{
			UpdateInterface();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("chart")]
	[MemberNotNull("chartTapGestureRecognizer")]
	[MemberNotNull("btnHint")]
	[MemberNotNull("list")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		LiveDataListDataTemplateSelector liveDataListDataTemplateSelector = new LiveDataListDataTemplateSelector();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SharedSettings current = SharedSettings.Current;
		BindingExtension bindingExtension3 = new BindingExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		FastLineChart fastLineChart = new FastLineChart();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		IconTintButton iconTintButton = new IconTintButton();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		LegacyCollectionView legacyCollectionView = new LegacyCollectionView();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid = new Grid();
		CombinedChartPage combinedChartPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(combinedChartPage = this) ?? new NameScope());
		NameScope.SetNameScope(combinedChartPage, nameScope);
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootGrid";
		}
		fastLineChart.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart", (object)fastLineChart);
		if (fastLineChart.StyleId == null)
		{
			fastLineChart.StyleId = "chart";
		}
		tapGestureRecognizer.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chartTapGestureRecognizer", (object)tapGestureRecognizer);
		if (tapGestureRecognizer.StyleId == null)
		{
			tapGestureRecognizer.StyleId = "chartTapGestureRecognizer";
		}
		iconTintButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnHint", (object)iconTintButton);
		if (iconTintButton.StyleId == null)
		{
			iconTintButton.StyleId = "btnHint";
		}
		legacyCollectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("list", (object)legacyCollectionView);
		if (legacyCollectionView.StyleId == null)
		{
			legacyCollectionView.StyleId = "list";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		rootGrid = grid;
		chart = fastLineChart;
		chartTapGestureRecognizer = tapGestureRecognizer;
		btnHint = iconTintButton;
		list = legacyCollectionView;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnLiveData";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		combinedChartPage.SetBinding(Page.TitleProperty, binding);
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = combinedChartPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Page.PaddingProperty, new NameScope[2] { nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 5)));
		object obj2 = staticResourceExtension25.ProvideValue(xamlServiceProvider);
		combinedChartPage.SetValue(Page.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		combinedChartPage.Loaded += combinedChartPage.ContentPagePlus_Loaded;
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		NameScope _scope70 = nameScope;
		NameScope _scope71 = nameScope;
		NameScope _scope72 = nameScope;
		NameScope _scope73 = nameScope;
		NameScope _scope74 = nameScope;
		NameScope _scope75 = nameScope;
		NameScope _scope76 = nameScope;
		NameScope _scope77 = nameScope;
		NameScope _scope78 = nameScope;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		NameScope _scope82 = nameScope;
		NameScope _scope83 = nameScope;
		NameScope _scope84 = nameScope;
		NameScope _scope85 = nameScope;
		NameScope _scope86 = nameScope;
		NameScope _scope87 = nameScope;
		NameScope _scope88 = nameScope;
		NameScope _scope89 = nameScope;
		NameScope _scope90 = nameScope;
		NameScope _scope91 = nameScope;
		NameScope _scope92 = nameScope;
		NameScope _scope93 = nameScope;
		NameScope _scope94 = nameScope;
		NameScope _scope95 = nameScope;
		NameScope _scope96 = nameScope;
		NameScope _scope97 = nameScope;
		NameScope _scope98 = nameScope;
		NameScope _scope99 = nameScope;
		NameScope _scope100 = nameScope;
		NameScope _scope101 = nameScope;
		NameScope _scope102 = nameScope;
		NameScope _scope103 = nameScope;
		NameScope _scope104 = nameScope;
		NameScope _scope105 = nameScope;
		NameScope _scope106 = nameScope;
		NameScope _scope107 = nameScope;
		NameScope _scope108 = nameScope;
		NameScope _scope109 = nameScope;
		NameScope _scope110 = nameScope;
		NameScope _scope111 = nameScope;
		NameScope _scope112 = nameScope;
		NameScope _scope113 = nameScope;
		NameScope _scope114 = nameScope;
		NameScope _scope115 = nameScope;
		NameScope _scope116 = nameScope;
		NameScope _scope117 = nameScope;
		NameScope _scope118 = nameScope;
		NameScope _scope119 = nameScope;
		NameScope _scope120 = nameScope;
		NameScope _scope121 = nameScope;
		NameScope _scope122 = nameScope;
		NameScope _scope123 = nameScope;
		NameScope _scope124 = nameScope;
		NameScope _scope125 = nameScope;
		NameScope _scope126 = nameScope;
		NameScope _scope127 = nameScope;
		NameScope _scope128 = nameScope;
		NameScope _scope129 = nameScope;
		NameScope _scope130 = nameScope;
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate;
		array2[1] = combinedChartPage;
		object[] parentValues = array2;
		CombinedChartPage root = combinedChartPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			NameScope nameScope53 = _scope51;
			NameScope nameScope54 = _scope52;
			NameScope nameScope55 = _scope53;
			NameScope nameScope56 = _scope54;
			NameScope nameScope57 = _scope55;
			NameScope nameScope58 = _scope56;
			NameScope nameScope59 = _scope57;
			NameScope nameScope60 = _scope58;
			NameScope nameScope61 = _scope59;
			NameScope nameScope62 = _scope60;
			NameScope nameScope63 = _scope61;
			NameScope nameScope64 = _scope62;
			NameScope nameScope65 = _scope63;
			NameScope nameScope66 = _scope64;
			NameScope nameScope67 = _scope65;
			NameScope nameScope68 = _scope66;
			NameScope nameScope69 = _scope67;
			NameScope nameScope70 = _scope68;
			NameScope nameScope71 = _scope69;
			NameScope nameScope72 = _scope70;
			NameScope nameScope73 = _scope71;
			NameScope nameScope74 = _scope72;
			NameScope nameScope75 = _scope73;
			NameScope nameScope76 = _scope74;
			NameScope nameScope77 = _scope75;
			NameScope nameScope78 = _scope76;
			NameScope nameScope79 = _scope77;
			NameScope nameScope80 = _scope78;
			NameScope nameScope81 = _scope79;
			NameScope nameScope82 = _scope80;
			NameScope nameScope83 = _scope81;
			NameScope nameScope84 = _scope82;
			NameScope nameScope85 = _scope83;
			NameScope nameScope86 = _scope84;
			NameScope nameScope87 = _scope85;
			NameScope nameScope88 = _scope86;
			NameScope nameScope89 = _scope87;
			NameScope nameScope90 = _scope88;
			NameScope nameScope91 = _scope89;
			NameScope nameScope92 = _scope90;
			NameScope nameScope93 = _scope91;
			NameScope nameScope94 = _scope92;
			NameScope nameScope95 = _scope93;
			NameScope nameScope96 = _scope94;
			NameScope nameScope97 = _scope95;
			NameScope nameScope98 = _scope96;
			NameScope nameScope99 = _scope97;
			NameScope nameScope100 = _scope98;
			NameScope nameScope101 = _scope99;
			NameScope nameScope102 = _scope100;
			NameScope nameScope103 = _scope101;
			NameScope nameScope104 = _scope102;
			NameScope nameScope105 = _scope103;
			NameScope nameScope106 = _scope104;
			NameScope nameScope107 = _scope105;
			NameScope nameScope108 = _scope106;
			NameScope nameScope109 = _scope107;
			NameScope nameScope110 = _scope108;
			NameScope nameScope111 = _scope109;
			NameScope nameScope112 = _scope110;
			NameScope nameScope113 = _scope111;
			NameScope nameScope114 = _scope112;
			NameScope nameScope115 = _scope113;
			NameScope nameScope116 = _scope114;
			NameScope nameScope117 = _scope115;
			NameScope nameScope118 = _scope116;
			NameScope nameScope119 = _scope117;
			NameScope nameScope120 = _scope118;
			NameScope nameScope121 = _scope119;
			NameScope nameScope122 = _scope120;
			NameScope nameScope123 = _scope121;
			NameScope nameScope124 = _scope122;
			NameScope nameScope125 = _scope123;
			NameScope nameScope126 = _scope124;
			NameScope nameScope127 = _scope125;
			NameScope nameScope128 = _scope126;
			NameScope nameScope129 = _scope127;
			NameScope nameScope130 = _scope128;
			NameScope nameScope131 = _scope129;
			NameScope nameScope132 = _scope130;
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			BindingExtension bindingExtension8 = new BindingExtension();
			Grid grid2 = new Grid();
			StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension();
			BindingExtension bindingExtension10 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension11 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension();
			BindingExtension bindingExtension12 = new BindingExtension();
			BindingExtension bindingExtension13 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			Grid grid4 = new Grid();
			NameScope nameScope133 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope133);
			grid2.transientNamescope = nameScope133;
			label.transientNamescope = nameScope133;
			label2.transientNamescope = nameScope133;
			formattedString.transientNamescope = nameScope133;
			span.transientNamescope = nameScope133;
			span2.transientNamescope = nameScope133;
			span3.transientNamescope = nameScope133;
			label3.transientNamescope = nameScope133;
			formattedString2.transientNamescope = nameScope133;
			span4.transientNamescope = nameScope133;
			span5.transientNamescope = nameScope133;
			grid3.transientNamescope = nameScope133;
			grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid4.SetValue(Grid.ColumnSpacingProperty, 5.0);
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid4.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid4.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid4.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			grid2.SetValue(Grid.RowProperty, 0);
			grid2.SetValue(Grid.RowSpanProperty, 2);
			grid2.SetValue(Grid.ColumnProperty, 0);
			bindingExtension8.Mode = BindingMode.OneWay;
			bindingExtension8.Path = "ItemColor";
			bindingExtension8.TypedBinding = new TypedBinding<LiveDataChartModelV2, Color>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ItemColor, true) : default((Color, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ItemColor")
			});
			bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
			bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
			bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
			bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
			bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
			bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
			bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
			bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
			BindingBase typedBinding7 = bindingExtension8.TypedBinding;
			grid2.SetBinding(VisualElement.BackgroundColorProperty, typedBinding7);
			grid2.SetValue(VisualElement.HeightRequestProperty, 25.0);
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
			grid2.SetValue(VisualElement.WidthRequestProperty, 25.0);
			grid4.Children.Add(grid2);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension49.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length;
			object[] array27 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array27, 2, length);
			array27[0] = label;
			array27[1] = grid4;
			object obj29;
			xamlServiceProvider35.Add(typeFromHandle26, obj29 = new SimpleValueTargetProvider(array27, Label.FontSizeProperty, new NameScope[6] { nameScope133, nameScope133, nameScope133, nameScope11, nameScope10, nameScope2 }, root));
			xamlServiceProvider35.Add(typeof(IReferenceProvider), obj29);
			xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj29);
			xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
			object obj30 = staticResourceExtension54.ProvideValue(xamlServiceProvider35);
			label.SetValue(Label.FontSizeProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? ((object)(double)obj30) : obj30);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "SelectedPID.Name";
			bindingExtension9.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) =>
			{
				object obj37 = P_0;
				if (obj37 != null)
				{
					obj37 = ((LiveDataChartModelV2)obj37).SelectedPID;
					if (obj37 != null)
					{
						return (((IPID)obj37).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<LiveDataChartModelV2, object>, string>[2]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "SelectedPID"),
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0.SelectedPID, "Name")
			});
			bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
			bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
			bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
			bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
			bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
			bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
			bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
			bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
			BindingBase typedBinding8 = bindingExtension9.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding8);
			grid4.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension50.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IProvideValueTarget);
			int length2;
			object[] array28 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array28, 2, length2);
			array28[0] = label2;
			array28[1] = grid4;
			object obj31;
			xamlServiceProvider36.Add(typeFromHandle27, obj31 = new SimpleValueTargetProvider(array28, Label.FontSizeProperty, new NameScope[6] { nameScope133, nameScope133, nameScope133, nameScope11, nameScope10, nameScope2 }, root));
			xamlServiceProvider36.Add(typeof(IReferenceProvider), obj31);
			xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj31);
			xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 21)));
			object obj32 = staticResourceExtension55.ProvideValue(xamlServiceProvider36);
			label2.SetValue(Label.FontSizeProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? ((object)(double)obj32) : obj32);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension10.Mode = BindingMode.OneWay;
			bindingExtension10.Path = "TextValue";
			bindingExtension10.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "TextValue")
			});
			bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
			bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
			bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
			bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
			bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
			bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
			bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
			bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
			BindingBase typedBinding9 = bindingExtension10.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding9);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension11.Mode = BindingMode.OneWay;
			bindingExtension11.Path = "Units";
			bindingExtension11.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Units")
			});
			bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
			bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
			bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
			bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
			bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
			bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
			bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
			bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
			BindingBase typedBinding10 = bindingExtension11.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding10);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid4.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension51.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length3;
			object[] array29 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array29, 2, length3);
			array29[0] = label3;
			array29[1] = grid4;
			object obj33;
			xamlServiceProvider37.Add(typeFromHandle28, obj33 = new SimpleValueTargetProvider(array29, Label.FontSizeProperty, new NameScope[6] { nameScope133, nameScope133, nameScope133, nameScope11, nameScope10, nameScope2 }, root));
			xamlServiceProvider37.Add(typeof(IReferenceProvider), obj33);
			xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj33);
			xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 21)));
			object obj34 = staticResourceExtension56.ProvideValue(xamlServiceProvider37);
			label3.SetValue(Label.FontSizeProperty, (obj34 == null || !typeof(BindingBase).IsAssignableFrom(obj34.GetType())) ? ((object)(double)obj34) : obj34);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension12.Mode = BindingMode.OneWay;
			bindingExtension12.Path = "ShowPing";
			bindingExtension12.TypedBinding = new TypedBinding<LiveDataChartModelV2, bool>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ShowPing")
			});
			bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
			bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
			bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
			bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
			bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
			bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
			bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
			bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
			BindingBase typedBinding11 = bindingExtension12.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension13.Mode = BindingMode.OneWay;
			bindingExtension13.Path = "Ping";
			bindingExtension13.TypedBinding = new TypedBinding<LiveDataChartModelV2, long>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Ping, true) : default((long, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Ping")
			});
			bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
			bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
			bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
			bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
			bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
			bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
			bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
			bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
			BindingBase typedBinding12 = bindingExtension13.TypedBinding;
			span4.SetBinding(Span.TextProperty, typedBinding12);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid4.Children.Add(label3);
			grid3.SetValue(Grid.RowProperty, 2);
			grid3.SetValue(Grid.ColumnProperty, 0);
			grid3.SetValue(Grid.ColumnSpanProperty, 2);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension52.Key = "DarkBackgroundPrimary";
			StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
			{
				Key = "DarkBackgroundPrimary"
			};
			XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length4;
			object[] array30 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array30, 3, length4);
			array30[0] = appThemeBindingExtension10;
			array30[1] = grid3;
			array30[2] = grid4;
			object obj35;
			xamlServiceProvider38.Add(typeFromHandle29, obj35 = new SimpleValueTargetProvider(array30, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope133, nameScope133, nameScope133, nameScope133, nameScope11, nameScope10, nameScope2 }, root));
			xamlServiceProvider38.Add(typeof(IReferenceProvider), obj35);
			xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj35);
			xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
			object dark10 = staticResourceExtension57.ProvideValue(xamlServiceProvider38);
			appThemeBindingExtension10.Dark = dark10;
			staticResourceExtension53.Key = "LightBackgroundPrimary";
			StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
			{
				Key = "LightBackgroundPrimary"
			};
			XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
			Type? typeFromHandle30 = typeof(IProvideValueTarget);
			int length5;
			object[] array31 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array31, 3, length5);
			array31[0] = appThemeBindingExtension10;
			array31[1] = grid3;
			array31[2] = grid4;
			object obj36;
			xamlServiceProvider39.Add(typeFromHandle30, obj36 = new SimpleValueTargetProvider(array31, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope133, nameScope133, nameScope133, nameScope133, nameScope11, nameScope10, nameScope2 }, root));
			xamlServiceProvider39.Add(typeof(IReferenceProvider), obj36);
			xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj36);
			xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
			object light10 = staticResourceExtension58.ProvideValue(xamlServiceProvider39);
			appThemeBindingExtension10.Light = light10;
			XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
			xamlServiceProvider40.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 21)));
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider40);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding13);
			grid3.SetValue(VisualElement.HeightRequestProperty, 4.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid4.Children.Add(grid3);
			return grid4;
		};
		combinedChartPage.Resources.Add("mobileLightTemplate", dataTemplate);
		NameScope _scope131 = nameScope;
		NameScope _scope132 = nameScope;
		NameScope _scope133 = nameScope;
		NameScope _scope134 = nameScope;
		NameScope _scope135 = nameScope;
		NameScope _scope136 = nameScope;
		NameScope _scope137 = nameScope;
		NameScope _scope138 = nameScope;
		NameScope _scope139 = nameScope;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		NameScope _scope143 = nameScope;
		NameScope _scope144 = nameScope;
		NameScope _scope145 = nameScope;
		NameScope _scope146 = nameScope;
		NameScope _scope147 = nameScope;
		NameScope _scope148 = nameScope;
		NameScope _scope149 = nameScope;
		NameScope _scope150 = nameScope;
		NameScope _scope151 = nameScope;
		NameScope _scope152 = nameScope;
		NameScope _scope153 = nameScope;
		NameScope _scope154 = nameScope;
		NameScope _scope155 = nameScope;
		NameScope _scope156 = nameScope;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope;
		NameScope _scope161 = nameScope;
		NameScope _scope162 = nameScope;
		NameScope _scope163 = nameScope;
		NameScope _scope164 = nameScope;
		NameScope _scope165 = nameScope;
		NameScope _scope166 = nameScope;
		NameScope _scope167 = nameScope;
		NameScope _scope168 = nameScope;
		NameScope _scope169 = nameScope;
		NameScope _scope170 = nameScope;
		NameScope _scope171 = nameScope;
		NameScope _scope172 = nameScope;
		NameScope _scope173 = nameScope;
		NameScope _scope174 = nameScope;
		NameScope _scope175 = nameScope;
		NameScope _scope176 = nameScope;
		NameScope _scope177 = nameScope;
		NameScope _scope178 = nameScope;
		NameScope _scope179 = nameScope;
		NameScope _scope180 = nameScope;
		NameScope _scope181 = nameScope;
		NameScope _scope182 = nameScope;
		NameScope _scope183 = nameScope;
		NameScope _scope184 = nameScope;
		NameScope _scope185 = nameScope;
		NameScope _scope186 = nameScope;
		NameScope _scope187 = nameScope;
		NameScope _scope188 = nameScope;
		NameScope _scope189 = nameScope;
		NameScope _scope190 = nameScope;
		NameScope _scope191 = nameScope;
		NameScope _scope192 = nameScope;
		NameScope _scope193 = nameScope;
		NameScope _scope194 = nameScope;
		NameScope _scope195 = nameScope;
		NameScope _scope196 = nameScope;
		NameScope _scope197 = nameScope;
		NameScope _scope198 = nameScope;
		NameScope _scope199 = nameScope;
		NameScope _scope200 = nameScope;
		NameScope _scope201 = nameScope;
		NameScope _scope202 = nameScope;
		NameScope _scope203 = nameScope;
		NameScope _scope204 = nameScope;
		NameScope _scope205 = nameScope;
		NameScope _scope206 = nameScope;
		NameScope _scope207 = nameScope;
		NameScope _scope208 = nameScope;
		NameScope _scope209 = nameScope;
		NameScope _scope210 = nameScope;
		NameScope _scope211 = nameScope;
		NameScope _scope212 = nameScope;
		NameScope _scope213 = nameScope;
		NameScope _scope214 = nameScope;
		NameScope _scope215 = nameScope;
		NameScope _scope216 = nameScope;
		NameScope _scope217 = nameScope;
		NameScope _scope218 = nameScope;
		NameScope _scope219 = nameScope;
		NameScope _scope220 = nameScope;
		NameScope _scope221 = nameScope;
		NameScope _scope222 = nameScope;
		NameScope _scope223 = nameScope;
		NameScope _scope224 = nameScope;
		NameScope _scope225 = nameScope;
		NameScope _scope226 = nameScope;
		NameScope _scope227 = nameScope;
		NameScope _scope228 = nameScope;
		NameScope _scope229 = nameScope;
		NameScope _scope230 = nameScope;
		NameScope _scope231 = nameScope;
		NameScope _scope232 = nameScope;
		NameScope _scope233 = nameScope;
		NameScope _scope234 = nameScope;
		NameScope _scope235 = nameScope;
		NameScope _scope236 = nameScope;
		NameScope _scope237 = nameScope;
		NameScope _scope238 = nameScope;
		NameScope _scope239 = nameScope;
		NameScope _scope240 = nameScope;
		NameScope _scope241 = nameScope;
		NameScope _scope242 = nameScope;
		NameScope _scope243 = nameScope;
		NameScope _scope244 = nameScope;
		NameScope _scope245 = nameScope;
		NameScope _scope246 = nameScope;
		NameScope _scope247 = nameScope;
		NameScope _scope248 = nameScope;
		NameScope _scope249 = nameScope;
		NameScope _scope250 = nameScope;
		NameScope _scope251 = nameScope;
		NameScope _scope252 = nameScope;
		NameScope _scope253 = nameScope;
		NameScope _scope254 = nameScope;
		NameScope _scope255 = nameScope;
		NameScope _scope256 = nameScope;
		NameScope _scope257 = nameScope;
		NameScope _scope258 = nameScope;
		NameScope _scope259 = nameScope;
		NameScope _scope260 = nameScope;
		NameScope _scope261 = nameScope;
		object[] array3 = new object[0 + 2];
		array3[0] = dataTemplate2;
		array3[1] = combinedChartPage;
		object[] parentValues2 = array3;
		CombinedChartPage root2 = combinedChartPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope131;
			NameScope nameScope3 = _scope132;
			NameScope nameScope4 = _scope133;
			NameScope nameScope5 = _scope134;
			NameScope nameScope6 = _scope135;
			NameScope nameScope7 = _scope136;
			NameScope nameScope8 = _scope137;
			NameScope nameScope9 = _scope138;
			NameScope nameScope10 = _scope139;
			NameScope nameScope11 = _scope140;
			NameScope nameScope12 = _scope141;
			NameScope nameScope13 = _scope142;
			NameScope nameScope14 = _scope143;
			NameScope nameScope15 = _scope144;
			NameScope nameScope16 = _scope145;
			NameScope nameScope17 = _scope146;
			NameScope nameScope18 = _scope147;
			NameScope nameScope19 = _scope148;
			NameScope nameScope20 = _scope149;
			NameScope nameScope21 = _scope150;
			NameScope nameScope22 = _scope151;
			NameScope nameScope23 = _scope152;
			NameScope nameScope24 = _scope153;
			NameScope nameScope25 = _scope154;
			NameScope nameScope26 = _scope155;
			NameScope nameScope27 = _scope156;
			NameScope nameScope28 = _scope157;
			NameScope nameScope29 = _scope158;
			NameScope nameScope30 = _scope159;
			NameScope nameScope31 = _scope160;
			NameScope nameScope32 = _scope161;
			NameScope nameScope33 = _scope162;
			NameScope nameScope34 = _scope163;
			NameScope nameScope35 = _scope164;
			NameScope nameScope36 = _scope165;
			NameScope nameScope37 = _scope166;
			NameScope nameScope38 = _scope167;
			NameScope nameScope39 = _scope168;
			NameScope nameScope40 = _scope169;
			NameScope nameScope41 = _scope170;
			NameScope nameScope42 = _scope171;
			NameScope nameScope43 = _scope172;
			NameScope nameScope44 = _scope173;
			NameScope nameScope45 = _scope174;
			NameScope nameScope46 = _scope175;
			NameScope nameScope47 = _scope176;
			NameScope nameScope48 = _scope177;
			NameScope nameScope49 = _scope178;
			NameScope nameScope50 = _scope179;
			NameScope nameScope51 = _scope180;
			NameScope nameScope52 = _scope181;
			NameScope nameScope53 = _scope182;
			NameScope nameScope54 = _scope183;
			NameScope nameScope55 = _scope184;
			NameScope nameScope56 = _scope185;
			NameScope nameScope57 = _scope186;
			NameScope nameScope58 = _scope187;
			NameScope nameScope59 = _scope188;
			NameScope nameScope60 = _scope189;
			NameScope nameScope61 = _scope190;
			NameScope nameScope62 = _scope191;
			NameScope nameScope63 = _scope192;
			NameScope nameScope64 = _scope193;
			NameScope nameScope65 = _scope194;
			NameScope nameScope66 = _scope195;
			NameScope nameScope67 = _scope196;
			NameScope nameScope68 = _scope197;
			NameScope nameScope69 = _scope198;
			NameScope nameScope70 = _scope199;
			NameScope nameScope71 = _scope200;
			NameScope nameScope72 = _scope201;
			NameScope nameScope73 = _scope202;
			NameScope nameScope74 = _scope203;
			NameScope nameScope75 = _scope204;
			NameScope nameScope76 = _scope205;
			NameScope nameScope77 = _scope206;
			NameScope nameScope78 = _scope207;
			NameScope nameScope79 = _scope208;
			NameScope nameScope80 = _scope209;
			NameScope nameScope81 = _scope210;
			NameScope nameScope82 = _scope211;
			NameScope nameScope83 = _scope212;
			NameScope nameScope84 = _scope213;
			NameScope nameScope85 = _scope214;
			NameScope nameScope86 = _scope215;
			NameScope nameScope87 = _scope216;
			NameScope nameScope88 = _scope217;
			NameScope nameScope89 = _scope218;
			NameScope nameScope90 = _scope219;
			NameScope nameScope91 = _scope220;
			NameScope nameScope92 = _scope221;
			NameScope nameScope93 = _scope222;
			NameScope nameScope94 = _scope223;
			NameScope nameScope95 = _scope224;
			NameScope nameScope96 = _scope225;
			NameScope nameScope97 = _scope226;
			NameScope nameScope98 = _scope227;
			NameScope nameScope99 = _scope228;
			NameScope nameScope100 = _scope229;
			NameScope nameScope101 = _scope230;
			NameScope nameScope102 = _scope231;
			NameScope nameScope103 = _scope232;
			NameScope nameScope104 = _scope233;
			NameScope nameScope105 = _scope234;
			NameScope nameScope106 = _scope235;
			NameScope nameScope107 = _scope236;
			NameScope nameScope108 = _scope237;
			NameScope nameScope109 = _scope238;
			NameScope nameScope110 = _scope239;
			NameScope nameScope111 = _scope240;
			NameScope nameScope112 = _scope241;
			NameScope nameScope113 = _scope242;
			NameScope nameScope114 = _scope243;
			NameScope nameScope115 = _scope244;
			NameScope nameScope116 = _scope245;
			NameScope nameScope117 = _scope246;
			NameScope nameScope118 = _scope247;
			NameScope nameScope119 = _scope248;
			NameScope nameScope120 = _scope249;
			NameScope nameScope121 = _scope250;
			NameScope nameScope122 = _scope251;
			NameScope nameScope123 = _scope252;
			NameScope nameScope124 = _scope253;
			NameScope nameScope125 = _scope254;
			NameScope nameScope126 = _scope255;
			NameScope nameScope127 = _scope256;
			NameScope nameScope128 = _scope257;
			NameScope nameScope129 = _scope258;
			NameScope nameScope130 = _scope259;
			NameScope nameScope131 = _scope260;
			NameScope nameScope132 = _scope261;
			BindingExtension bindingExtension8 = new BindingExtension();
			Grid grid2 = new Grid();
			StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
			BindingExtension bindingExtension9 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension();
			BindingExtension bindingExtension10 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension11 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			Grid grid4 = new Grid();
			NameScope nameScope133 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope133);
			grid2.transientNamescope = nameScope133;
			label.transientNamescope = nameScope133;
			label2.transientNamescope = nameScope133;
			formattedString.transientNamescope = nameScope133;
			span.transientNamescope = nameScope133;
			span2.transientNamescope = nameScope133;
			span3.transientNamescope = nameScope133;
			grid3.transientNamescope = nameScope133;
			grid4.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 3.0));
			grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid4.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid4.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowProperty, 0);
			grid2.SetValue(Grid.RowSpanProperty, 2);
			grid2.SetValue(Grid.ColumnProperty, 0);
			bindingExtension8.Mode = BindingMode.OneWay;
			bindingExtension8.Path = "ItemColor";
			bindingExtension8.TypedBinding = new TypedBinding<LiveDataChartModelV2, Color>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.ItemColor, true) : default((Color, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "ItemColor")
			});
			bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
			bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
			bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
			bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
			bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
			bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
			bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
			bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
			BindingBase typedBinding7 = bindingExtension8.TypedBinding;
			grid2.SetBinding(VisualElement.BackgroundColorProperty, typedBinding7);
			grid2.SetValue(VisualElement.HeightRequestProperty, 25.0);
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.SetValue(VisualElement.WidthRequestProperty, 25.0);
			grid4.Children.Add(grid2);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension49.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length;
			object[] array27 = new object[(length = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array27, 2, length);
			array27[0] = label;
			array27[1] = grid4;
			object obj29;
			xamlServiceProvider35.Add(typeFromHandle26, obj29 = new SimpleValueTargetProvider(array27, Label.FontSizeProperty, new NameScope[6] { nameScope133, nameScope133, nameScope133, nameScope14, nameScope10, nameScope2 }, root2));
			xamlServiceProvider35.Add(typeof(IReferenceProvider), obj29);
			xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj29);
			xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 21)));
			object obj30 = staticResourceExtension53.ProvideValue(xamlServiceProvider35);
			label.SetValue(Label.FontSizeProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? ((object)(double)obj30) : obj30);
			bindingExtension9.Mode = BindingMode.OneWay;
			bindingExtension9.Path = "SelectedPID.Name";
			bindingExtension9.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) =>
			{
				object obj35 = P_0;
				if (obj35 != null)
				{
					obj35 = ((LiveDataChartModelV2)obj35).SelectedPID;
					if (obj35 != null)
					{
						return (((IPID)obj35).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<LiveDataChartModelV2, object>, string>[2]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "SelectedPID"),
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0.SelectedPID, "Name")
			});
			bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
			bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
			bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
			bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
			bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
			bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
			bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
			bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
			BindingBase typedBinding8 = bindingExtension9.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding8);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid4.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 2);
			staticResourceExtension50.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IProvideValueTarget);
			int length2;
			object[] array28 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array28, 2, length2);
			array28[0] = label2;
			array28[1] = grid4;
			object obj31;
			xamlServiceProvider36.Add(typeFromHandle27, obj31 = new SimpleValueTargetProvider(array28, Label.FontSizeProperty, new NameScope[6] { nameScope133, nameScope133, nameScope133, nameScope14, nameScope10, nameScope2 }, root2));
			xamlServiceProvider36.Add(typeof(IReferenceProvider), obj31);
			xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj31);
			xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 21)));
			object obj32 = staticResourceExtension54.ProvideValue(xamlServiceProvider36);
			label2.SetValue(Label.FontSizeProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? ((object)(double)obj32) : obj32);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			bindingExtension10.Mode = BindingMode.OneWay;
			bindingExtension10.Path = "TextValue";
			bindingExtension10.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "TextValue")
			});
			bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
			bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
			bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
			bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
			bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
			bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
			bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
			bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
			BindingBase typedBinding9 = bindingExtension10.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding9);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension11.Mode = BindingMode.OneWay;
			bindingExtension11.Path = "Units";
			bindingExtension11.TypedBinding = new TypedBinding<LiveDataChartModelV2, string>((LiveDataChartModelV2 P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<LiveDataChartModelV2, object>, string>[1]
			{
				new Tuple<Func<LiveDataChartModelV2, object>, string>((LiveDataChartModelV2 P_0) => P_0, "Units")
			});
			bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
			bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
			bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
			bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
			bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
			bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
			bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
			bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
			BindingBase typedBinding10 = bindingExtension11.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding10);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid4.Children.Add(label2);
			grid3.SetValue(Grid.RowProperty, 2);
			grid3.SetValue(Grid.ColumnProperty, 0);
			grid3.SetValue(Grid.ColumnSpanProperty, 3);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension51.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length3;
			object[] array29 = new object[(length3 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array29, 3, length3);
			array29[0] = appThemeBindingExtension10;
			array29[1] = grid3;
			array29[2] = grid4;
			object obj33;
			xamlServiceProvider37.Add(typeFromHandle28, obj33 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope133, nameScope133, nameScope133, nameScope133, nameScope14, nameScope10, nameScope2 }, root2));
			xamlServiceProvider37.Add(typeof(IReferenceProvider), obj33);
			xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj33);
			xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			object dark10 = staticResourceExtension55.ProvideValue(xamlServiceProvider37);
			appThemeBindingExtension10.Dark = dark10;
			staticResourceExtension52.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IProvideValueTarget);
			int length4;
			object[] array30 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array30, 3, length4);
			array30[0] = appThemeBindingExtension10;
			array30[1] = grid3;
			array30[2] = grid4;
			object obj34;
			xamlServiceProvider38.Add(typeFromHandle29, obj34 = new SimpleValueTargetProvider(array30, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope133, nameScope133, nameScope133, nameScope133, nameScope14, nameScope10, nameScope2 }, root2));
			xamlServiceProvider38.Add(typeof(IReferenceProvider), obj34);
			xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj34);
			xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			object light10 = staticResourceExtension56.ProvideValue(xamlServiceProvider38);
			appThemeBindingExtension10.Light = light10;
			XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
			xamlServiceProvider39.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider39);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding13);
			grid3.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid4.Children.Add(grid3);
			return grid4;
		};
		combinedChartPage.Resources.Add("tabletLightTemplate", dataTemplate2);
		staticResourceExtension2.Key = "mobileLightTemplate";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "mobileLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = liveDataListDataTemplateSelector;
		array4[1] = combinedChartPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array4, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("MobileTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(136, 13)));
		object mobileTemplate = staticResourceExtension26.ProvideValue(xamlServiceProvider2);
		liveDataListDataTemplateSelector.MobileTemplate = (DataTemplate)mobileTemplate;
		staticResourceExtension3.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 2];
		array5[0] = liveDataListDataTemplateSelector;
		array5[1] = combinedChartPage;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array5, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("TabletTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 13)));
		object tabletTemplate = staticResourceExtension27.ProvideValue(xamlServiceProvider3);
		liveDataListDataTemplateSelector.TabletTemplate = (DataTemplate)tabletTemplate;
		combinedChartPage.Resources.Add("LightTemplateSelector", liveDataListDataTemplateSelector);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(new GridLength(0.6, GridUnitType.Star)), new RowDefinition(new GridLength(0.4, GridUnitType.Star)), new RowDefinition(GridLength.Auto)));
		grid.SizeChanged += combinedChartPage.ContentPagePlus_SizeChanged;
		fastLineChart.SetValue(View.MarginProperty, new Thickness(0.0, 0.0));
		staticResourceExtension4.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = fastLineChart;
		array6[2] = grid;
		array6[3] = combinedChartPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 13)));
		object dark = staticResourceExtension28.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension5.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = appThemeBindingExtension;
		array7[1] = fastLineChart;
		array7[2] = grid;
		array7[3] = combinedChartPage;
		object obj6;
		xamlServiceProvider5.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 13)));
		object light = staticResourceExtension29.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.AdditionalYAxisGridLineColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisGridLineColorProperty, binding2);
		fastLineChart.SetValue(FastLineChart.AdditionalYAxisGridLineThicknessProperty, 2.0);
		staticResourceExtension6.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = appThemeBindingExtension2;
		array8[1] = fastLineChart;
		array8[2] = grid;
		array8[3] = combinedChartPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		object dark2 = staticResourceExtension30.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension7.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = appThemeBindingExtension2;
		array9[1] = fastLineChart;
		array9[2] = grid;
		array9[3] = combinedChartPage;
		object obj8;
		xamlServiceProvider8.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		object light2 = staticResourceExtension31.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.AdditionalYAxisLabelColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisLabelColorProperty, binding3);
		staticResourceExtension8.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = fastLineChart;
		array10[1] = grid;
		array10[2] = combinedChartPage;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array10, FastLineChart.AdditionalYAxisLabelFontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(152, 13)));
		object obj10 = staticResourceExtension32.ProvideValue(xamlServiceProvider10);
		fastLineChart.SetValue(FastLineChart.AdditionalYAxisLabelFontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
		fastLineChart.SetValue(FastLineChart.AdditionalYAxisLineThicknessProperty, 2.0);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "AdditionalYAxisUnits";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.AdditionalYAxisUnits, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "AdditionalYAxisUnits")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisUnitsProperty, typedBinding);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "IsSecondaryYAxisVisible";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsSecondaryYAxisVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsSecondaryYAxisVisible")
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
		fastLineChart.SetBinding(FastLineChart.AdditionalYAxisVisibilityProperty, typedBinding2);
		fastLineChart.SetValue(FastLineChart.ChartLineWidthProperty, 2.5);
		bindingExtension3.Source = current;
		bindingExtension3.Path = "ChartDisplayStyle";
		bindingExtension3.Mode = BindingMode.OneWay;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("chart", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dashboardVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver.Add("fastChart", "clr-namespace:CarScannerMaui.Controls.FastChart");
		xmlNamespaceResolver.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("shset", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider11.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver, typeof(CombinedChartPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider11);
		fastLineChart.SetBinding(FastLineChart.ChartTypeProperty, binding4);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "LiveDataShowTime";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LiveDataShowTime, true) : default((int, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LiveDataShowTime")
		});
		bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
		bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
		bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
		bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
		bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
		bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
		bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
		bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension4.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.DisplayedTimeRangeSecondsProperty, typedBinding3);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "ChartLines";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, SmartCollection<ChartLineSource>>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartLines, true) : default((SmartCollection<ChartLineSource>, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartLines")
		});
		bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
		bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
		bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
		bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
		bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
		bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
		bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
		bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
		BindingBase typedBinding4 = bindingExtension5.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.LinesProperty, typedBinding4);
		staticResourceExtension9.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = appThemeBindingExtension3;
		array11[1] = fastLineChart;
		array11[2] = grid;
		array11[3] = combinedChartPage;
		object obj11;
		xamlServiceProvider12.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(160, 13)));
		object dark3 = staticResourceExtension33.ProvideValue(xamlServiceProvider12);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension10.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = appThemeBindingExtension3;
		array12[1] = fastLineChart;
		array12[2] = grid;
		array12[3] = combinedChartPage;
		object obj12;
		xamlServiceProvider13.Add(typeFromHandle11, obj12 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(160, 13)));
		object light3 = staticResourceExtension34.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.MainYAxisGridLineColorProperty));
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(160, 13)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider14);
		fastLineChart.SetBinding(FastLineChart.MainYAxisGridLineColorProperty, binding5);
		fastLineChart.SetValue(FastLineChart.MainYAxisGridLineThicknessProperty, 2.0);
		staticResourceExtension11.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 4];
		array13[0] = appThemeBindingExtension4;
		array13[1] = fastLineChart;
		array13[2] = grid;
		array13[3] = combinedChartPage;
		object obj13;
		xamlServiceProvider15.Add(typeFromHandle12, obj13 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(163, 13)));
		object dark4 = staticResourceExtension35.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension12.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 4];
		array14[0] = appThemeBindingExtension4;
		array14[1] = fastLineChart;
		array14[2] = grid;
		array14[3] = combinedChartPage;
		object obj14;
		xamlServiceProvider16.Add(typeFromHandle13, obj14 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(163, 13)));
		object light4 = staticResourceExtension36.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		xamlServiceProvider17.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.MainYAxisLabelColorProperty));
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(163, 13)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider17);
		fastLineChart.SetBinding(FastLineChart.MainYAxisLabelColorProperty, binding6);
		staticResourceExtension13.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 3];
		array15[0] = fastLineChart;
		array15[1] = grid;
		array15[2] = combinedChartPage;
		object obj15;
		xamlServiceProvider18.Add(typeFromHandle14, obj15 = new SimpleValueTargetProvider(array15, FastLineChart.MainYAxisLabelFontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(165, 13)));
		object obj16 = staticResourceExtension37.ProvideValue(xamlServiceProvider18);
		fastLineChart.SetValue(FastLineChart.MainYAxisLabelFontSizeProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? ((object)(double)obj16) : obj16);
		fastLineChart.SetValue(FastLineChart.MainYAxisLineThicknessProperty, 2.0);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "MainYAxisUnits";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MainYAxisUnits, true) : default((string, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MainYAxisUnits")
		});
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding5 = bindingExtension6.TypedBinding;
		fastLineChart.SetBinding(FastLineChart.MainYAxisUnitsProperty, typedBinding5);
		staticResourceExtension14.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 4];
		array16[0] = appThemeBindingExtension5;
		array16[1] = fastLineChart;
		array16[2] = grid;
		array16[3] = combinedChartPage;
		object obj17;
		xamlServiceProvider19.Add(typeFromHandle15, obj17 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(168, 13)));
		object dark5 = staticResourceExtension38.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension15.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 4];
		array17[0] = appThemeBindingExtension5;
		array17[1] = fastLineChart;
		array17[2] = grid;
		array17[3] = combinedChartPage;
		object obj18;
		xamlServiceProvider20.Add(typeFromHandle16, obj18 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(168, 13)));
		object light5 = staticResourceExtension39.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.XAxisGridLineColorProperty));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(168, 13)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider21);
		fastLineChart.SetBinding(FastLineChart.XAxisGridLineColorProperty, binding7);
		fastLineChart.SetValue(FastLineChart.XAxisGridLineThicknessProperty, 2.0);
		staticResourceExtension16.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 4];
		array18[0] = appThemeBindingExtension6;
		array18[1] = fastLineChart;
		array18[2] = grid;
		array18[3] = combinedChartPage;
		object obj19;
		xamlServiceProvider22.Add(typeFromHandle17, obj19 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(171, 13)));
		object dark6 = staticResourceExtension40.ProvideValue(xamlServiceProvider22);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension17.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 4];
		array19[0] = appThemeBindingExtension6;
		array19[1] = fastLineChart;
		array19[2] = grid;
		array19[3] = combinedChartPage;
		object obj20;
		xamlServiceProvider23.Add(typeFromHandle18, obj20 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(171, 13)));
		object light6 = staticResourceExtension41.ProvideValue(xamlServiceProvider23);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		xamlServiceProvider24.Add(typeof(IProvideValueTarget), new ValueTargetProvider(fastLineChart, FastLineChart.XAxisLabelColorProperty));
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(171, 13)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider24);
		fastLineChart.SetBinding(FastLineChart.XAxisLabelColorProperty, binding8);
		staticResourceExtension18.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 3];
		array20[0] = fastLineChart;
		array20[1] = grid;
		array20[2] = combinedChartPage;
		object obj21;
		xamlServiceProvider25.Add(typeFromHandle19, obj21 = new SimpleValueTargetProvider(array20, FastLineChart.XAxisLabelFontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(173, 13)));
		object obj22 = staticResourceExtension42.ProvideValue(xamlServiceProvider25);
		fastLineChart.SetValue(FastLineChart.XAxisLabelFontSizeProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? ((object)(double)obj22) : obj22);
		fastLineChart.SetValue(FastLineChart.XAxisLineThicknessProperty, 2.0);
		tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 2);
		tapGestureRecognizer.Tapped += combinedChartPage.chartTapGestureRecognizer_Tapped;
		fastLineChart.GestureRecognizers.Add(tapGestureRecognizer);
		grid.Children.Add(fastLineChart);
		iconTintButton.SetValue(Grid.RowProperty, 0);
		iconTintButton.SetValue(Grid.RowSpanProperty, 2);
		staticResourceExtension19.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 4];
		array21[0] = appThemeBindingExtension7;
		array21[1] = iconTintButton;
		array21[2] = grid;
		array21[3] = combinedChartPage;
		object obj23;
		xamlServiceProvider26.Add(typeFromHandle20, obj23 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(187, 13)));
		object dark7 = staticResourceExtension43.ProvideValue(xamlServiceProvider26);
		appThemeBindingExtension7.Dark = dark7;
		staticResourceExtension20.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 4];
		array22[0] = appThemeBindingExtension7;
		array22[1] = iconTintButton;
		array22[2] = grid;
		array22[3] = combinedChartPage;
		object obj24;
		xamlServiceProvider27.Add(typeFromHandle21, obj24 = new SimpleValueTargetProvider(array22, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(187, 13)));
		object light7 = staticResourceExtension44.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension7.Light = light7;
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		xamlServiceProvider28.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton, IconTintButton.EnabledTintColorProperty));
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(187, 13)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider28);
		iconTintButton.SetBinding(IconTintButton.EnabledTintColorProperty, binding9);
		iconTintButton.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		iconTintButton.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("main_settings.png"));
		iconTintButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("false"));
		iconTintButton.Tapped += combinedChartPage.btnHint_Tapped;
		translateExtension2.Text = "CombinedChart_TapGearToSelect";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		iconTintButton.SetBinding(IconTintButton.TextProperty, binding10);
		staticResourceExtension21.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 4];
		array23[0] = appThemeBindingExtension8;
		array23[1] = iconTintButton;
		array23[2] = grid;
		array23[3] = combinedChartPage;
		object obj25;
		xamlServiceProvider29.Add(typeFromHandle22, obj25 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 13)));
		object dark8 = staticResourceExtension45.ProvideValue(xamlServiceProvider29);
		appThemeBindingExtension8.Dark = dark8;
		staticResourceExtension22.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 4];
		array24[0] = appThemeBindingExtension8;
		array24[1] = iconTintButton;
		array24[2] = grid;
		array24[3] = combinedChartPage;
		object obj26;
		xamlServiceProvider30.Add(typeFromHandle23, obj26 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 13)));
		object light8 = staticResourceExtension46.ProvideValue(xamlServiceProvider30);
		appThemeBindingExtension8.Light = light8;
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		xamlServiceProvider31.Add(typeof(IProvideValueTarget), new ValueTargetProvider(iconTintButton, IconTintButton.TextColorProperty));
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(194, 13)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider31);
		iconTintButton.SetBinding(IconTintButton.TextColorProperty, binding11);
		iconTintButton.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(iconTintButton);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		legacyCollectionView.SetValue(View.MarginProperty, new Thickness(5.0, 0.0));
		legacyCollectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		staticResourceExtension23.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 4];
		array25[0] = appThemeBindingExtension9;
		array25[1] = legacyCollectionView;
		array25[2] = grid;
		array25[3] = combinedChartPage;
		object obj27;
		xamlServiceProvider32.Add(typeFromHandle24, obj27 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(202, 13)));
		object dark9 = staticResourceExtension47.ProvideValue(xamlServiceProvider32);
		appThemeBindingExtension9.Dark = dark9;
		staticResourceExtension24.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 4];
		array26[0] = appThemeBindingExtension9;
		array26[1] = legacyCollectionView;
		array26[2] = grid;
		array26[3] = combinedChartPage;
		object obj28;
		xamlServiceProvider33.Add(typeFromHandle25, obj28 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, combinedChartPage));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(202, 13)));
		object light9 = staticResourceExtension48.ProvideValue(xamlServiceProvider33);
		appThemeBindingExtension9.Light = light9;
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(legacyCollectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(202, 13)));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider34);
		legacyCollectionView.SetBinding(ItemsView.ItemTemplateProperty, binding12);
		bindingExtension7.Path = "LiveDataModels";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, ObservableCollection<LiveDataChartModelV2>>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LiveDataModels, true) : default((ObservableCollection<LiveDataChartModelV2>, bool)), (DashboardItemViewModel P_0, ObservableCollection<LiveDataChartModelV2> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LiveDataModels = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LiveDataModels")
		});
		bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
		bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
		bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
		bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
		bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
		bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
		bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
		bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension7.TypedBinding;
		legacyCollectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding6);
		legacyCollectionView.SetValue(ItemsView.VerticalScrollBarVisibilityProperty, ScrollBarVisibility.Never);
		grid.Children.Add(legacyCollectionView);
		complexAdViewV.SetValue(Grid.RowProperty, 2);
		grid.Children.Add(complexAdViewV);
		combinedChartPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
