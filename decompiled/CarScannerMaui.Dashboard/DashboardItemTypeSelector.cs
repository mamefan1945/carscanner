using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Devices;
using MR.Gestures;

namespace CarScannerMaui.Dashboard;

[XamlFilePath("Dashboard\\DashboardItemTypeSelector.xaml")]
public class DashboardItemTypeSelector : AutoAdjustableContentPage, IQueryAttributable
{
	private PID pid;

	private int _resourcesCleared;

	private readonly NavigationResultController<DashboardItem> _navigationResult = new NavigationResultController<DashboardItem>();

	private volatile bool pageLoaded;

	private volatile bool loadStarted;

	private List<LiveDataChartModelV2> _models = new List<LiveDataChartModelV2>();

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private UniformGridLayout uniformRoot;

	public DashboardItem SelectedItemType { get; set; }

	public DashboardItemTypeSelector()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardItemTypeSelector.xaml.cs", 21);
		Content = new Microsoft.Maui.Controls.ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("DashboardItemEditor_DisplayType");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoaded)
		{
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardItemTypeSelector.xaml.cs", 59);
			if (loadStarted)
			{
				return;
			}
			loadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardItemTypeSelector.xaml.cs", 64);
			InitializeComponent();
			DisplayInfo mainDisplayInfo = DeviceDisplay.MainDisplayInfo;
			double num = mainDisplayInfo.Width / mainDisplayInfo.Density;
			double num2 = mainDisplayInfo.Height / mainDisplayInfo.Density;
			double num3 = ((num < num2) ? num : num2);
			double itemSide = num3 * 0.5;
			List<DashboardItemTypes> list;
			if (pid is CustomPID { IsAction: not false })
			{
				list = new List<DashboardItemTypes>(1);
				list.Add(DashboardItemTypes.Action);
			}
			else
			{
				list = ((!(pid is IPIDFloatValue)) ? new List<DashboardItemTypes>
				{
					DashboardItemTypes.TextVertical,
					DashboardItemTypes.TextHorizontal
				} : new List<DashboardItemTypes>
				{
					DashboardItemTypes.TextVertical,
					DashboardItemTypes.TextHorizontal,
					DashboardItemTypes.Chart,
					DashboardItemTypes.Gauge,
					DashboardItemTypes.LinearGauge,
					DashboardItemTypes.MultiPidBarChart,
					DashboardItemTypes.ColorIndicator
				});
			}
			List<BaseDashboardItemView> list2 = list.Select((DashboardItemTypes type) =>
			{
				DashboardItem dashboardItem = new DashboardItem
				{
					DataSources = 
					{
						new DashboardItemDataSource
						{
							PID_Id = pid.Id
						}
					},
					ItemType = type,
					Minimum = (double.IsFinite(pid.Minimum) ? pid.Minimum : 0.0),
					Maximum = (double.IsFinite(pid.Maximum) ? pid.Maximum : 100.0)
				};
				if (type == DashboardItemTypes.Gauge)
				{
					dashboardItem.DashboardItemTitlePosition = DashboardItemTitlePositions.Bottom;
				}
				switch (SharedSettings.Current.DashboardTheme)
				{
				case DashboardThemes.CarScanner:
					dashboardItem.ApplyCarScannerTheme();
					break;
				case DashboardThemes.Dark:
					dashboardItem.ApplyDarkTheme();
					break;
				case DashboardThemes.Light:
					dashboardItem.ApplyLightTheme();
					break;
				}
				DashboardItemViewModel bindingContext2 = new DashboardItemViewModel(dashboardItem);
				BaseDashboardItemView baseDashboardItemView2 = new BaseDashboardItemView();
				baseDashboardItemView2.BindingContext = bindingContext2;
				baseDashboardItemView2.Tapped += DashView_Tapped;
				baseDashboardItemView2.HeightRequest = itemSide;
				baseDashboardItemView2.WidthRequest = itemSide;
				return baseDashboardItemView2;
			}).ToList();
			DashboardItem item = new DashboardItem
			{
				DataSources = 
				{
					new DashboardItemDataSource
					{
						PID_Id = pid.Id
					}
				},
				ItemType = DashboardItemTypes.Gauge,
				Minimum = (double.IsFinite(pid.Minimum) ? pid.Minimum : 0.0),
				Maximum = (double.IsFinite(pid.Maximum) ? pid.Maximum : 100.0),
				GaugeNeedleStyle = GaugeNeedleStyle.ProgressFill,
				DashboardItemTitlePosition = DashboardItemTitlePositions.Inside
			};
			switch (SharedSettings.Current.DashboardTheme)
			{
			case DashboardThemes.CarScanner:
				item.ApplyCarScannerTheme();
				break;
			case DashboardThemes.Dark:
				item.ApplyDarkTheme();
				break;
			case DashboardThemes.Light:
				item.ApplyLightTheme();
				break;
			}
			DashboardItemViewModel bindingContext = new DashboardItemViewModel(item);
			BaseDashboardItemView baseDashboardItemView = new BaseDashboardItemView
			{
				BindingContext = bindingContext
			};
			baseDashboardItemView.Tapped += DashView_Tapped;
			baseDashboardItemView.HeightRequest = itemSide;
			baseDashboardItemView.WidthRequest = itemSide;
			list2.Add(baseDashboardItemView);
			_models.Clear();
			foreach (BaseDashboardItemView item2 in list2)
			{
				try
				{
					uniformRoot.Children.Add(item2);
					_models.AddRange(item2.VM.LiveDataModels);
				}
				catch
				{
				}
			}
			PIDSelectorRequestProducer.Delegate = AddRequestsDelegate;
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
			pageLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private void AddRequestsDelegate(List<OBDRequest> requests)
	{
		foreach (LiveDataChartModelV2 model in _models)
		{
			model.GetRequests(requests);
		}
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void DashView_Tapped(object? sender, TapEventArgs e)
	{
		LifecycleLogger.LogFire("DashView_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardItemTypeSelector.xaml.cs", 207);
		if (sender is BaseDashboardItemView { VM: not null } baseDashboardItemView)
		{
			uniformRoot.IsEnabled = false;
			SelectedItemType = baseDashboardItemView.VM.Item;
			Clear();
			await _navigationResult.CompleteAndGoBackAsync(SelectedItemType);
		}
	}

	protected override void OnNavigatingFrom(NavigatingFromEventArgs args)
	{
		PIDSelectorRequestProducer.Delegate = null;
		base.OnNavigatingFrom(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
		Clear();
		_navigationResult.CompleteDefaultIfPending();
	}

	private void Clear()
	{
		if (Interlocked.Exchange(ref _resourcesCleared, 1) != 0)
		{
			return;
		}
		try
		{
			if (uniformRoot?.Children == null)
			{
				return;
			}
			foreach (IView child in uniformRoot.Children)
			{
				if (child is BaseDashboardItemView baseDashboardItemView)
				{
					baseDashboardItemView.ClearResources();
				}
			}
		}
		catch
		{
		}
	}

	public static async Task<DashboardItem> SelectItemType(IPID pid)
	{
		LifecycleLogger.LogFire("SelectItemType", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardItemTypeSelector.xaml.cs", 280);
		NavigationResultSource<DashboardItem> resultSource = new NavigationResultSource<DashboardItem>();
		DashboardItemTypeSelectorNavigationArgs args = new DashboardItemTypeSelectorNavigationArgs(pid, resultSource);
		await SafeNavigationService.RunAsync(() => AppNavigation.GoToAsync(AppRoutes.Dashboard.DashboardItemTypeSelector, args));
		return await resultSource.Task;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		DashboardItemTypeSelectorNavigationArgs required = NavigationArgumentReader.GetRequired<DashboardItemTypeSelectorNavigationArgs>(query);
		pid = (PID)required.Pid;
		_navigationResult.Initialize(required.ResultSource);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("uniformRoot")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		UniformGridLayout uniformGridLayout = new UniformGridLayout();
		Microsoft.Maui.Controls.ScrollView scrollView = new Microsoft.Maui.Controls.ScrollView();
		DashboardItemTypeSelector dashboardItemTypeSelector;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dashboardItemTypeSelector = this) ?? new NameScope());
		NameScope.SetNameScope(dashboardItemTypeSelector, nameScope);
		scrollView.transientNamescope = nameScope;
		uniformGridLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("uniformRoot", (object)uniformGridLayout);
		if (uniformGridLayout.StyleId == null)
		{
			uniformGridLayout.StyleId = "uniformRoot";
		}
		uniformRoot = uniformGridLayout;
		translateExtension.Text = "DashboardItemEditor_DisplayType";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dashboardItemTypeSelector.SetBinding(Microsoft.Maui.Controls.Page.TitleProperty, binding);
		dashboardItemTypeSelector.SetValue(Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page.UseSafeAreaProperty, true);
		uniformGridLayout.SetValue(UniformGridLayout.ColumnsProperty, 2);
		uniformGridLayout.SetValue(UniformGridLayout.HorizontalSpacingProperty, 5.0);
		uniformGridLayout.SetValue(UniformGridLayout.VerticalSpacingProperty, 15.0);
		scrollView.Content = uniformGridLayout;
		dashboardItemTypeSelector.SetValue(Microsoft.Maui.Controls.ContentPage.ContentProperty, scrollView);
	}
}
