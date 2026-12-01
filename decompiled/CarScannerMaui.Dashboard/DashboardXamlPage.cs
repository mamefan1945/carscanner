using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.CarPlay;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Dashboard.ItemEditor;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CarScannerMaui.Settings.SettingsPages;
using CarScannerMaui.ViewModels;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Converters;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using MR.Gestures;
using Newtonsoft.Json;

namespace CarScannerMaui.Dashboard;

[XamlFilePath("Dashboard\\DashboardXamlPage.xaml")]
public class DashboardXamlPage : Microsoft.Maui.Controls.ContentPage
{
	private enum TopBarStates
	{
		Hidden,
		AnimatingHide,
		AnimatingShow,
		Visible
	}

	private const bool EnableDynamicSafeArea = true;

	private const bool EnableStatusBarManagement = true;

	private const bool EnableTopBarAutoHide = true;

	private const bool EnableTopBarAnimation = true;

	private const bool EnableSwipeNavigation = true;

	private const bool EnableDashboardBackground = true;

	private const bool EnableAdvertising = true;

	private const bool ShowFullscreenDebugPanel = true;

	private const int MrGesturesTapDelayMs = 250;

	private const uint TopBarAnimationDurationMs = 250u;

	private static readonly TimeSpan TopBarAutoHideDelay = TimeSpan.FromSeconds(5L);

	private const string InAppPurchasePageRoute = "InAppPurchasePageV2";

	private const string InAppPurchasePageRusRoute = "InAppPurchasePageRUS";

	private const string BackRoute = "..";

	private const bool ForceModernDashboardPageSafeArea = true;

	private bool? _manualFullscreenOverride;

	private readonly Stopwatch _layoutStopwatch = Stopwatch.StartNew();

	private int _fullScreenChangeNumber;

	private volatile bool _isPageVisible;

	private bool _pageLoadStarted;

	private bool _pageLoadFinished;

	private bool _isExiting;

	private bool _gestureSettingsApplied;

	private int _previousMsUntilTapped;

	private volatile TopBarStates _topBarState;

	private IDispatcherTimer? _topBarTimer;

	private int _currentIdx;

	private bool _pageSwitchQueued;

	private bool _isSwitchingPage;

	private bool _isModalUiOpen;

	private Point _panDistance = new Point(0.0, 0.0);

	private const double SwipeMinDistance = 100.0;

	private bool _itemsListPopupOpened;

	private bool _pagesPopupOpened;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Grid layoutGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private MR.Gestures.Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Grid topBarGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Grid gridButtonsBackground;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnBack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnPrev;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnNext;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Microsoft.Maui.Controls.Button btnHud;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private IconTintButton btnSettings;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	internal bool EffectiveNavigationFullscreen { get; private set; }

	public static DashboardXamlPage? Instance
	{
		get
		{
			ShellSection shellSection = Shell.Current?.CurrentItem?.CurrentItem;
			if (shellSection == null)
			{
				return null;
			}
			return shellSection.Stack.OfType<DashboardXamlPage>().LastOrDefault((DashboardXamlPage page) => page._pageLoadFinished);
		}
	}

	public bool FontScalingEnabled => SharedSettings.Current.FontAutoScalingDashboard;

	public Microsoft.Maui.Controls.Grid RootGrid => rootGrid;

	public int CurrentIdx
	{
		get
		{
			return _currentIdx;
		}
		set
		{
			if (_currentIdx != value)
			{
				_currentIdx = value;
				OnPropertyChanged("CurrentIdx");
				OnPropertyChanged("CurrentIdxPlus");
				OnPropertyChanged("PagesCounter");
			}
		}
	}

	public string PagesCounter
	{
		get
		{
			if (Pages.Count != 0)
			{
				return $"{CurrentIdxPlus}/{Pages.Count}";
			}
			return "0/0";
		}
	}

	public int CurrentIdxPlus => CurrentIdx + 1;

	public ObservableCollection<BaseDashboardPage> Pages { get; } = new ObservableCollection<BaseDashboardPage>();

	public DashboardXamlPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 88);
		Pages.CollectionChanged += Pages_CollectionChanged;
		Shell.SetNavBarIsVisible(this, value: false);
		SafeAreaEdges = SafeAreaEdges.None;
		if (SharedSettings.Current.DashboardTheme == DashboardThemes.Light)
		{
			BackgroundColor = Colors.White;
		}
		else
		{
			BackgroundColor = Colors.Black;
		}
		Content = new Microsoft.Maui.Controls.ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Loaded += DashboardXamlPage_Loaded;
		Unloaded += DashboardXamlPageV3_Unloaded;
	}

	private void Pages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("CurrentIdx");
		OnPropertyChanged("CurrentIdxPlus");
		OnPropertyChanged("PagesCounter");
	}

	protected override void OnAppearing()
	{
		LifecycleLogger.LogFire("OnAppearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 139);
		base.OnAppearing();
		_isPageVisible = true;
		ApplyDashboardStatusBarAppearance();
		NavigationBarThemeManager.Apply(this);
		ConfigureTopBarTimer();
		if (_pageLoadFinished)
		{
			MainAppRequestProducer.Delegate = UpdateRequestsDelegate;
		}
		if (_pageLoadFinished && _topBarState == TopBarStates.Visible)
		{
			RestartTopBarTimer();
		}
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		base.OnNavigatedTo(args);
		LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 157);
		ApplyDashboardStatusBarAppearance();
		ApplyMrGesturesSettings();
		PlatformHelper.CommonService.HideStatusBar();
		if (_pageLoadFinished)
		{
			ApplyCurrentLayoutMode();
			if (_topBarState == TopBarStates.Visible)
			{
				RestartTopBarTimer();
			}
		}
		else
		{
			InitializeComponent();
			btnBack.ScaleX = ((!App.LocalizationManager.DefaultCulture.TextInfo.IsRightToLeft) ? 1 : (-1));
			activityFrame.IsVisible = true;
			topBarGrid.IsVisible = false;
			ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
			ApplyDashboardThemeAtPageInit();
		}
		ConfigureTopBarTimer();
		if (_pageLoadFinished)
		{
			ApplyCurrentLayoutMode();
			if (_topBarState == TopBarStates.Visible)
			{
				RestartTopBarTimer();
			}
		}
		else
		{
			if (_pageLoadStarted)
			{
				return;
			}
			_pageLoadStarted = true;
			try
			{
				InitializePage();
				if (OperatingSystem.IsIOS())
				{
					IPlatformSpecificServiceIOS iOSService = PlatformHelper.IOSService;
					if (iOSService != null)
					{
						iOSService.PopGestureEnabled = false;
					}
				}
				_pageLoadFinished = true;
			}
			catch (Exception)
			{
				_pageLoadStarted = false;
				MainAppRequestProducer.Delegate = null;
				activityFrame.IsVisible = false;
			}
		}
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

	protected override void OnDisappearing()
	{
		LifecycleLogger.LogFire("OnDisappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 247);
		_isPageVisible = false;
		RestoreDashboardStatusBarAppearance();
		StopTopBarTimer();
		try
		{
			topBarGrid.CancelAnimations();
		}
		catch (Exception)
		{
		}
		RestoreMrGesturesSettings();
		base.OnDisappearing();
	}

	protected override bool OnBackButtonPressed()
	{
		HandleBackButtonAsync();
		return true;
	}

	private void DashboardXamlPage_Loaded(object? sender, EventArgs e)
	{
		ConfigureTopBarTimer();
		if (_pageLoadFinished && _isPageVisible && !_isExiting)
		{
			MainAppRequestProducer.Delegate = UpdateRequestsDelegate;
			if (_topBarState == TopBarStates.Visible)
			{
				RestartTopBarTimer();
			}
		}
	}

	private void DashboardXamlPageV3_Unloaded(object? sender, EventArgs e)
	{
		LifecycleLogger.Log($"[DASH] Unloaded: id={GetHashCode()}", "DashboardXamlPageV3_Unloaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 286, writeToLog: true);
		DisposeTopBarTimer();
		RestoreMrGesturesSettings();
		RestoreDashboardStatusBarAppearance();
		if (MainAppRequestProducer.Delegate?.Target == this)
		{
			MainAppRequestProducer.Delegate = null;
		}
	}

	private void InitializePage()
	{
		LifecycleLogger.LogFire("InitializePage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 298);
		_manualFullscreenOverride = null;
		MainAppRequestProducer.Delegate = UpdateRequestsDelegate;
		PlatformHelper.CommonService.HideStatusBar();
		LoadDashboardBackground();
		SetFullScreen(requestedState: false);
		BaseDashboardPage[] array = DashboardConfirurationHelper.Load().Select(BaseDashboardPage.BuildPageFromModel).ToArray();
		Pages.Clear();
		BaseDashboardPage[] array2 = array;
		foreach (BaseDashboardPage item in array2)
		{
			Pages.Add(item);
		}
		UpdatePageIndexes();
		if (Pages.Count == 0)
		{
			throw new InvalidOperationException("Dashboard configuration does not contain any pages.");
		}
		int dashboardLastPage = SharedSettings.Current.DashboardLastPage;
		CurrentIdx = ((dashboardLastPage >= 0 && dashboardLastPage < Pages.Count) ? dashboardLastPage : 0);
		ChangePage(Pages[CurrentIdx], null);
		OnPropertyChanged("CurrentIdx");
		OnPropertyChanged("CurrentIdxPlus");
		OnPropertyChanged("PagesCounter");
		SetHUD();
		activityFrame.IsVisible = false;
		ShowTopBarAsync();
	}

	private void ApplyDashboardThemeAtPageInit()
	{
		bool flag = SharedSettings.Current.DashboardTheme == DashboardThemes.Light;
		BackgroundColor = (flag ? Colors.White : Colors.Black);
		ApplyDashboardStatusBarAppearance();
		NavigationBarThemeManager.Apply(this);
	}

	private void ApplyDashboardStatusBarAppearance()
	{
		if (OperatingSystem.IsAndroid())
		{
			PlatformHelper.DroidService?.ApplyDashboardStatusBar(SharedSettings.Current.DashboardTheme == DashboardThemes.Light);
		}
	}

	private void RestoreDashboardStatusBarAppearance()
	{
		if (OperatingSystem.IsAndroid())
		{
			PlatformHelper.DroidService?.RestoreDashboardStatusBar();
		}
	}

	private void LoadDashboardBackground()
	{
		try
		{
			string[] array = (from path in Directory.GetFiles(FileSystemHelper.LocalStoragePath)
				where Path.GetFileNameWithoutExtension(path).Contains("dashbg", StringComparison.OrdinalIgnoreCase)
				orderby path
				select path).ToArray();
			if (array.Length == 0)
			{
				return;
			}
			string text = array[0];
			if (File.Exists(text))
			{
				Microsoft.Maui.Controls.Image image = new Microsoft.Maui.Controls.Image
				{
					IsOpaque = true,
					Aspect = Aspect.AspectFill,
					IsAnimationPlaying = true,
					Source = text,
					InputTransparent = true
				};
				Microsoft.Maui.Controls.Grid.SetRow((BindableObject)image, 1);
				layoutGrid.Children.Insert(0, image);
			}
			for (int num = 1; num < array.Length; num++)
			{
				try
				{
					File.Delete(array[num]);
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void ConfigureTopBarTimer()
	{
		if (_topBarTimer == null && Dispatcher != null)
		{
			_topBarTimer = Dispatcher.CreateTimer();
			_topBarTimer.Interval = TopBarAutoHideDelay;
			_topBarTimer.IsRepeating = false;
			_topBarTimer.Tick += TopBarTimer_Tick;
			LifecycleLogger.Log("[DASH] TopBar timer created", "ConfigureTopBarTimer", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 431, writeToLog: true);
		}
	}

	private void ApplyMrGesturesSettings()
	{
		if (!_gestureSettingsApplied)
		{
			_previousMsUntilTapped = MR.Gestures.Settings.MsUntilTapped;
			MR.Gestures.Settings.MsUntilTapped = 250;
			_gestureSettingsApplied = true;
		}
	}

	private void RestoreMrGesturesSettings()
	{
		if (_gestureSettingsApplied)
		{
			MR.Gestures.Settings.MsUntilTapped = _previousMsUntilTapped;
			_gestureSettingsApplied = false;
		}
	}

	private void ApplyCurrentLayoutMode()
	{
		bool fullScreen = _topBarState == TopBarStates.Hidden && SharedSettings.Current.DashboardUseFullscreen;
		SetFullScreen(fullScreen);
	}

	private async Task HandleBackButtonAsync()
	{
		if (_topBarState == TopBarStates.Visible)
		{
			await ExitDashboardAsync();
		}
		else
		{
			await ShowTopBarAsync();
		}
	}

	private async Task ExitDashboardAsync()
	{
		if (_isExiting)
		{
			return;
		}
		_isExiting = true;
		try
		{
			if (MainAppRequestProducer.Delegate?.Target == this)
			{
				MainAppRequestProducer.Delegate = null;
			}
			StopTopBarTimer();
			foreach (BaseDashboardPage page in Pages)
			{
				UnsubscribeFromDashboardItemsEvents(page);
				page.ClearResources();
			}
			SetFullScreen(requestedState: false);
			PlatformHelper.CommonService.ShowStatusBar();
			RestoreDashboardStatusBarAppearance();
			_ = Instance;
			await AppNavigation.GoBackAsync();
			if (OperatingSystem.IsAndroid())
			{
				PlatformHelper.DroidService?.ReleaseDashboardStatusBar();
			}
			await Task.Delay(500);
			NavigationBarThemeManager.Apply();
		}
		catch
		{
			_isExiting = false;
			throw;
		}
	}

	public void SaveDashboardConfiguration()
	{
		DashboardConfirurationHelper.Save(Pages);
	}

	private void btnPrev_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPrev_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 561);
		RestartTopBarTimer();
		PrevPage();
	}

	private void PrevPage()
	{
		LifecycleLogger.LogFire("PrevPage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 568);
		BaseDashboardPage baseDashboardPage = rootGrid.Children.FirstOrDefault((IView view) => view is BaseDashboardPage) as BaseDashboardPage;
		int num = Pages.IndexOf(baseDashboardPage);
		num--;
		if (num < 0)
		{
			num = Pages.Count - 1;
		}
		BaseDashboardPage newPage = Pages[num];
		RequestChangePage(newPage, baseDashboardPage);
	}

	private void btnNext_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 580);
		RestartTopBarTimer();
		NextPage();
	}

	private void NextPage()
	{
		LifecycleLogger.LogFire("NextPage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 587);
		BaseDashboardPage baseDashboardPage = rootGrid.Children.FirstOrDefault((IView view) => view is BaseDashboardPage) as BaseDashboardPage;
		int num = Pages.IndexOf(baseDashboardPage);
		num++;
		if (num >= Pages.Count)
		{
			num = 0;
		}
		BaseDashboardPage newPage = Pages[num];
		RequestChangePage(newPage, baseDashboardPage);
	}

	public void UpdatePage()
	{
		ChangePage(Pages[CurrentIdx], Pages[CurrentIdx]);
	}

	private void RequestChangePage(BaseDashboardPage newPage, BaseDashboardPage? oldPage)
	{
		if (newPage == null || App.GetCurrentPage() != this || _isModalUiOpen || _isSwitchingPage || _pageSwitchQueued)
		{
			return;
		}
		_pageSwitchQueued = true;
		Dispatcher.Dispatch(async () =>
		{
			try
			{
				await Task.Yield();
				if (App.GetCurrentPage() == this && !_isModalUiOpen)
				{
					_isSwitchingPage = true;
					ChangePage(newPage, oldPage);
				}
			}
			finally
			{
				_isSwitchingPage = false;
				_pageSwitchQueued = false;
			}
		});
	}

	public void ChangePage(BaseDashboardPage newPage, BaseDashboardPage? oldPage)
	{
		LifecycleLogger.LogFire("ChangePage", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 660);
		if (oldPage != null)
		{
			oldPage.Panning -= NewPage_Panning;
			oldPage.Panned -= NewPage_Panned;
			if (oldPage.EditMode)
			{
				oldPage.EditMode = false;
			}
			if (oldPage is Dash_CustomPage dash_CustomPage)
			{
				dash_CustomPage.DraggingControl = null;
			}
			UnsubscribeFromDashboardItemsEvents(oldPage);
		}
		if (newPage.WasLoaded)
		{
			SubscribeForDashboardItemsEvents(newPage);
		}
		else
		{
			newPage.PageLoaded -= NewPage_PageLoaded;
			newPage.PageLoaded += NewPage_PageLoaded;
		}
		Microsoft.Maui.Controls.Grid.SetRow((BindableObject)newPage, 1);
		if (oldPage != null)
		{
			rootGrid.Children.Remove(oldPage);
		}
		newPage.IgnoreSafeArea = false;
		newPage.SafeAreaEdges = SafeAreaEdges.None;
		Microsoft.Maui.Controls.Grid.SetRow((BindableObject)newPage, 1);
		if (oldPage != null)
		{
			rootGrid.Children.Remove(oldPage);
		}
		rootGrid.Children.Insert(0, newPage);
		int currentIdx = Pages.IndexOf(newPage);
		CurrentIdx = currentIdx;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
		SharedSettings.Current.DashboardLastPage = CurrentIdx;
		newPage.Panning -= NewPage_Panning;
		newPage.Panned -= NewPage_Panned;
		newPage.Panning += NewPage_Panning;
		newPage.Panned += NewPage_Panned;
	}

	private void NewPage_Panned(object? sender, PanEventArgs e)
	{
		if (Pages[CurrentIdx].EditMode)
		{
			e.Handled = false;
			return;
		}
		if (topBarGrid.IsVisible)
		{
			RestartTopBarTimer();
		}
		_panDistance = new Point(_panDistance.X + e.DeltaDistance.X, _panDistance.Y + e.DeltaDistance.Y);
		if (Math.Abs(_panDistance.X) > Math.Abs(_panDistance.Y) && Math.Abs(_panDistance.X) >= 100.0)
		{
			if (_panDistance.X < 0.0)
			{
				NextPage();
			}
			else if (_panDistance.X > 0.0)
			{
				PrevPage();
			}
			e.Handled = true;
		}
		_panDistance = new Point(0.0, 0.0);
	}

	private void NewPage_Panning(object? sender, PanEventArgs e)
	{
		if (Pages[CurrentIdx].EditMode)
		{
			e.Handled = false;
		}
		else
		{
			_panDistance = new Point(_panDistance.X + e.DeltaDistance.X, _panDistance.Y + e.DeltaDistance.Y);
		}
	}

	private void NewPage_PageLoaded(object? sender, EventArgs e)
	{
		if (sender != null && sender is BaseDashboardPage baseDashboardPage)
		{
			baseDashboardPage.PageLoaded -= NewPage_PageLoaded;
			SubscribeForDashboardItemsEvents(baseDashboardPage);
		}
	}

	public void SubscribeForDashboardItemsEvents(BaseDashboardPage newPage)
	{
		if (newPage == null || newPage.ViewsItems == null)
		{
			return;
		}
		try
		{
			ObservableCollection<BaseDashboardItemView> viewsItems = newPage.ViewsItems;
			foreach (BaseDashboardItemView item in viewsItems)
			{
				if (item != null)
				{
					item.DoubleTapped -= Item_DoubleTapped;
				}
				if (item != null)
				{
					item.LongPressing -= Item_LongPressing;
				}
				if (item != null)
				{
					item.Tapped -= Item_Tapped;
				}
			}
			foreach (BaseDashboardItemView item2 in viewsItems)
			{
				if (item2 != null)
				{
					item2.DoubleTapped += Item_DoubleTapped;
				}
				if (item2 != null)
				{
					item2.LongPressing += Item_LongPressing;
				}
				if (item2 != null)
				{
					item2.Tapped += Item_Tapped;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void Item_Tapped(object? sender, TapEventArgs e)
	{
		ShowTopBarAsync();
		if (Pages[CurrentIdx] is Dash_CustomPage { GestureMode: Dash_CustomPage.GestureModes.MoveAndResize } dash_CustomPage)
		{
			dash_CustomPage.DisableMoveAndResizeMode();
		}
		if (sender is BaseDashboardItemView { VM: not null } baseDashboardItemView && baseDashboardItemView.VM.ItemType == DashboardItemTypes.Action && baseDashboardItemView.VM.FirstLiveDataModel != null && baseDashboardItemView.VM.FirstLiveDataModel.IsAction)
		{
			baseDashboardItemView.VM.FirstLiveDataModel?.Action?.Execute(null);
		}
	}

	public void UnsubscribeFromDashboardItemsEvents(BaseDashboardPage page)
	{
		foreach (BaseDashboardItemView viewsItem in page.ViewsItems)
		{
			viewsItem.DoubleTapped -= Item_DoubleTapped;
			viewsItem.LongPressing -= Item_LongPressing;
			viewsItem.Tapped -= Item_Tapped;
		}
	}

	private async void Item_LongPressing(object? sender, LongPressEventArgs e)
	{
		LifecycleLogger.LogFire("Item_LongPressing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 868);
		await Task.Yield();
		await Task.Delay(50);
		if (Pages[CurrentIdx] is Dash_CustomPage { DraggingControl: not null })
		{
			e.Handled = false;
			return;
		}
		await OpenItemContextMenu(sender);
		e.Handled = true;
	}

	private async void Item_DoubleTapped(object? sender, TapEventArgs e)
	{
		LifecycleLogger.LogFire("Item_DoubleTapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 883);
		await OpenItemContextMenu(sender);
	}

	private async Task OpenItemContextMenu(object? sender)
	{
		if (sender == null || !(sender is BaseDashboardItemView baseDashboardItemView))
		{
			return;
		}
		if (Pages[CurrentIdx] is Dash_CustomPage dash_CustomPage)
		{
			if (dash_CustomPage.DraggingControl == baseDashboardItemView)
			{
				dash_CustomPage.DraggingControl = null;
			}
			if (dash_CustomPage.DraggingControl == null)
			{
				_isModalUiOpen = true;
				await DisplayActionSheetCustom(baseDashboardItemView);
				_isModalUiOpen = false;
			}
		}
		else
		{
			DisplayActionSheetTemplated(baseDashboardItemView);
		}
	}

	private async Task DisplayActionSheetCustom(BaseDashboardItemView dashItemView)
	{
		LifecycleLogger.LogFire("DisplayActionSheetCustom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 913);
		RestartTopBarTimer();
		try
		{
			BaseDashboardPage baseDashboardPage = Pages[CurrentIdx];
			if (baseDashboardPage is Dash_CustomPage custPage)
			{
				string act_addItem = App.LocalizationManager["Dashboard_AddNewItem"];
				string act_moveAndResize = App.LocalizationManager["DashboardItem_Act_MoveAndResize"];
				string act_up = App.LocalizationManager["DashboardItem_Act_Up"];
				string act_down = App.LocalizationManager["DashboardItem_Act_Down"];
				string act_edit = App.LocalizationManager["DashboardItem_Act_Customize"];
				string act_chooseType = App.LocalizationManager["DashboardItem_Act_ChangeType"];
				string act_delete = App.LocalizationManager["common_Delete"];
				string act_page_customization = App.LocalizationManager["DashboardItem_Act_PageCustomization"];
				string act_sensor = App.LocalizationManager["DashboardItem_Act_SelectSensor"];
				string act_copyStyle = App.LocalizationManager["DashboardItemEditor_CopyStyle"];
				string act_pasteStyle = App.LocalizationManager["DashboardItemEditor_PasteStyle"];
				string act_rename = App.LocalizationManager["common_Rename"];
				List<string> list = new List<string>(8) { act_edit, act_moveAndResize, act_rename };
				int num = baseDashboardPage.ViewsItems.IndexOf(dashItemView);
				if (baseDashboardPage.ViewsItems.Count > 1 && num < baseDashboardPage.ViewsItems.Count - 1)
				{
					list.Add(act_up);
				}
				if (num > 0)
				{
					list.Add(act_down);
				}
				if (dashItemView.VM.ItemType == DashboardItemTypes.EmptyPlace)
				{
					list.Add(act_sensor);
				}
				else if (dashItemView.VM.ItemType != DashboardItemTypes.EmptyPlace && (dashItemView.VM.LiveDataModels.Count == 1 || dashItemView.VM.ItemType == DashboardItemTypes.MultiPidBarChart))
				{
					list.Add(act_sensor);
				}
				list.Add(act_chooseType);
				list.Add(act_copyStyle);
				if (!string.IsNullOrEmpty(DashboardItemEditorPage.Clipboard))
				{
					list.Add(act_pasteStyle);
				}
				string destruction = null;
				if (OperatingSystem.IsIOS())
				{
					destruction = act_delete;
				}
				if (OperatingSystem.IsAndroid())
				{
					list.Add(act_delete);
					destruction = null;
				}
				list.Add(act_addItem);
				_isModalUiOpen = true;
				string result = await this.DisplayActionSheetCustom(App.LocalizationManager["common_SelectAction"], App.LocalizationManager["common_Cancel"], destruction, list.ToArray());
				LifecycleLogger.Log(result, "DisplayActionSheetCustom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 967);
				_isModalUiOpen = false;
				await Task.Yield();
				await Task.Delay(50);
				if (result == act_moveAndResize)
				{
					custPage.DraggingControl = dashItemView;
				}
				else if (result == act_chooseType)
				{
					await DisplayActionSheetChangeType(dashItemView);
				}
				else if (result == act_down)
				{
					if (Pages[CurrentIdx] is Dash_CustomPage dash_CustomPage)
					{
						dash_CustomPage.MoveItemDown(dashItemView);
						SaveDashboardConfiguration();
					}
				}
				else if (result == act_up)
				{
					if (Pages[CurrentIdx] is Dash_CustomPage dash_CustomPage2)
					{
						dash_CustomPage2.MoveItemUp(dashItemView);
						SaveDashboardConfiguration();
					}
				}
				else if (result == act_edit)
				{
					await OpenItemEditor(dashItemView);
				}
				else if (result == act_delete)
				{
					if (Pages[CurrentIdx] is Dash_CustomPage dash_CustomPage3)
					{
						dash_CustomPage3.DeleteItem(dashItemView);
						SaveDashboardConfiguration();
					}
				}
				else if (result == act_sensor)
				{
					DashboardItemViewModel vM = dashItemView.VM;
					await SelectPidAsync(vM);
				}
				else if (result == act_page_customization)
				{
					btnSettings_Clicked(btnSettings, EventArgs.Empty);
				}
				else if (result == act_copyStyle)
				{
					DashboardItemEditorPage.CopyStyle(dashItemView.VM);
				}
				else if (result == act_pasteStyle)
				{
					DashboardItemEditorPage.PasteStyle(dashItemView.VM);
					custPage.UpdateViewItem(dashItemView);
					DashboardConfirurationHelper.Save(Pages);
				}
				else if (result == act_addItem)
				{
					await custPage.AskUserToAddNewItemAsync(new Point(custPage.Width / 3.0, custPage.Height / 3.0));
				}
				else if (result == act_rename)
				{
					_ = App.LocalizationManager["common_Cancel"];
					string text = await DisplayPromptAsync(App.LocalizationManager["DashboardItemEditor_OverrideName"], "", "OK", App.LocalizationManager["common_Cancel"], null, -1, Keyboard.Text, dashItemView.VM.Title);
					if (text != null && text != dashItemView.VM.Title)
					{
						dashItemView.VM.OverrideName = true;
						dashItemView.VM.CustomName = text;
						SaveDashboardConfiguration();
					}
				}
			}
		}
		catch (Exception)
		{
		}
		RestartTopBarTimer();
	}

	private async Task SelectPidAsync(DashboardItemViewModel dashVm)
	{
		LifecycleLogger.LogFire("SelectPidAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1054);
		if (dashVm == null)
		{
			return;
		}
		if (dashVm.ItemType == DashboardItemTypes.MultiPidBarChart)
		{
			LifecycleLogger.LogFire("SelectPidAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1059);
			if (await SelectMultiplePidsAsync(dashVm))
			{
				SaveDashboardConfiguration();
				OBDRequestProducerStatic.UpdateOBDReaderRequests();
			}
			return;
		}
		LifecycleLogger.LogFire("SelectPidAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1068);
		if (!(await SelectSinglePidAsync(dashVm)))
		{
			return;
		}
		if (dashVm.ItemType == DashboardItemTypes.EmptyPlace)
		{
			if (dashVm.FirstLiveDataModel != null && dashVm.FirstLiveDataModel.SelectedPID != null && dashVm.FirstLiveDataModel.SelectedPID is CustomPID { IsAction: not false })
			{
				dashVm.ItemType = DashboardItemTypes.Action;
			}
			else
			{
				dashVm.ItemType = DashboardItemTypes.TextVertical;
			}
		}
		SaveDashboardConfiguration();
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private static async Task<bool> SelectMultiplePidsAsync(DashboardItemViewModel dashVm)
	{
		LifecycleLogger.LogFire("SelectMultiplePidsAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1091);
		List<IPID> list = await PIDSelector.SelectMultiplePIDsAsync(dashVm.LiveDataModels.Select((LiveDataChartModelV2 liveDataChartModelV) => liveDataChartModelV.SelectedPID).ToList(), (PID pID) => pID is IPIDFloatValue);
		if (list == null)
		{
			return false;
		}
		dashVm.LiveDataModels.Clear();
		foreach (IPID item in list)
		{
			dashVm.LiveDataModels.Add(new LiveDataChartModelV2
			{
				SelectedPID = item
			});
		}
		if (dashVm.LiveDataModels.Count == 0)
		{
			dashVm.LiveDataModels.Add(new LiveDataChartModelV2
			{
				SelectedPID = PID.Empty
			});
		}
		if (dashVm.LiveDataModels.Count == 1)
		{
			dashVm.CustomName = dashVm.LiveDataModels[0].ShortName;
		}
		return true;
	}

	private async Task<bool> SelectSinglePidAsync(DashboardItemViewModel dashVm)
	{
		LifecycleLogger.LogFire("SelectSinglePidAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1114);
		IPID iPID = null;
		switch (dashVm.ItemType)
		{
		case DashboardItemTypes.Chart:
		case DashboardItemTypes.Gauge:
		case DashboardItemTypes.LinearGauge:
		case DashboardItemTypes.MultiPidBarChart:
		case DashboardItemTypes.ColorIndicator:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID, (PID pID) => pID is IPIDFloatValue);
			break;
		case DashboardItemTypes.Action:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID, (PID pID) => pID is CustomPID customPID && customPID.IsAction);
			break;
		case DashboardItemTypes.TextVertical:
		case DashboardItemTypes.TextHorizontal:
			iPID = await PIDSelector.SelectPIDAsync(dashVm.FirstLiveDataModel.SelectedPID, (PID pID) => !(pID is CustomPID customPID) || !customPID.IsAction);
			break;
		case DashboardItemTypes.EmptyPlace:
			iPID = await PIDSelector.SelectPIDAsync();
			break;
		}
		if (iPID == null)
		{
			return false;
		}
		dashVm.FirstLiveDataModel.SelectedPID = iPID;
		dashVm.CustomName = iPID.ShortName;
		return true;
	}

	private async void DisplayActionSheetTemplated(BaseDashboardItemView dashItemView)
	{
		LifecycleLogger.LogFire("DisplayActionSheetTemplated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1154);
		try
		{
			string act_move = App.LocalizationManager["DashboardItem_Act_Move"];
			string act_edit = App.LocalizationManager["DashboardItem_Act_Customize"];
			string act_chooseType = App.LocalizationManager["DashboardItem_Act_ChangeType"];
			string act_page_customization = App.LocalizationManager["DashboardItem_Act_PageCustomization"];
			string act_sensor = App.LocalizationManager["DashboardItem_Act_SelectSensor"];
			string act_copyStyle = App.LocalizationManager["DashboardItemEditor_CopyStyle"];
			string act_pasteStyle = App.LocalizationManager["DashboardItemEditor_PasteStyle"];
			string act_rename = App.LocalizationManager["common_Rename"];
			List<string> list = new List<string>(8);
			list.Add(act_edit);
			if (dashItemView.VM.ItemType == DashboardItemTypes.EmptyPlace)
			{
				list.Add(act_sensor);
			}
			else if (dashItemView.VM.ItemType != DashboardItemTypes.EmptyPlace && (dashItemView.VM.LiveDataModels.Count == 1 || dashItemView.VM.ItemType == DashboardItemTypes.MultiPidBarChart))
			{
				list.Add(act_sensor);
			}
			list.Add(act_chooseType);
			if (Pages[CurrentIdx].ItemsCount > 1)
			{
				list.Add(act_move);
			}
			list.Add(act_rename);
			list.Add(act_copyStyle);
			if (!string.IsNullOrEmpty(DashboardItemEditorPage.Clipboard))
			{
				list.Add(act_pasteStyle);
			}
			list.Add(act_page_customization);
			_isModalUiOpen = true;
			string result = await this.DisplayActionSheetCustom(list.ToArray());
			LifecycleLogger.Log(result, "DisplayActionSheetTemplated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1192);
			_isModalUiOpen = false;
			await Task.Yield();
			await Task.Delay(50);
			if (result == act_edit)
			{
				await OpenItemEditor(dashItemView);
			}
			else if (result == act_page_customization)
			{
				btnSettings_Clicked(btnSettings, EventArgs.Empty);
			}
			else if (result == act_chooseType)
			{
				await DisplayActionSheetChangeType(dashItemView);
			}
			else if (result == act_move)
			{
				Pages[CurrentIdx].StartItemSwap(dashItemView);
			}
			else if (result == act_sensor)
			{
				DashboardItemViewModel vM = dashItemView.VM;
				await SelectPidAsync(vM);
			}
			else if (result == act_copyStyle)
			{
				try
				{
					DashboardItemEditorPage.CopyStyle(dashItemView.VM);
				}
				catch (Exception)
				{
				}
			}
			else if (result == act_pasteStyle)
			{
				try
				{
					DashboardItemEditorPage.PasteStyle(dashItemView.VM);
					DashboardConfirurationHelper.Save(Pages);
				}
				catch (Exception)
				{
				}
			}
			else if (result == act_rename)
			{
				_ = App.LocalizationManager["common_Cancel"];
				string text = await DisplayPromptAsync(App.LocalizationManager["DashboardItemEditor_OverrideName"], "", "OK", App.LocalizationManager["common_Cancel"], null, -1, Keyboard.Text, dashItemView.VM.Title);
				if (text != null && text != dashItemView.VM.Title)
				{
					dashItemView.VM.OverrideName = true;
					dashItemView.VM.CustomName = text;
					SaveDashboardConfiguration();
				}
			}
		}
		catch (Exception)
		{
		}
		RestartTopBarTimer();
	}

	public async Task OpenItemEditor(BaseDashboardItemView dashItemView)
	{
		try
		{
			SetFullScreen(requestedState: false);
			await AppNavigation.GoToAsync(AppRoutes.Dashboard.DashboardItemEditorPage, new DashboardItemEditorPageNavigationArgs(dashItemView, new List<BaseDashboardPage>(Pages), CurrentIdx));
		}
		catch (Exception)
		{
			ApplyCurrentLayoutMode();
		}
	}

	private async Task DisplayActionSheetChangeType(BaseDashboardItemView dashItemView)
	{
		LifecycleLogger.LogFire("DisplayActionSheetChangeType", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1277);
		RestartTopBarTimer();
		string act_textVertical = App.LocalizationManager["DashboardItemEditor_ItemType_TextVertical"];
		string act_textHorizontal = App.LocalizationManager["DashboardItemEditor_ItemType_TextHorizontal"];
		string act_chart = App.LocalizationManager["DashboardItemEditor_ItemType_Chart"];
		string act_gauge = App.LocalizationManager["DashboardItemEditor_ItemType_Gauge"];
		string act_linear = App.LocalizationManager["DashboardItemEditor_ItemType_LinearGauge"];
		_isModalUiOpen = true;
		string text = await this.DisplayActionSheetCustom(App.LocalizationManager["DashboardItemEditor_DisplayType"], Translate.GetString("common_Cancel"), null, act_textVertical, act_textHorizontal, act_chart, act_gauge, act_linear);
		LifecycleLogger.Log(text, "DisplayActionSheetChangeType", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1286);
		_isModalUiOpen = false;
		if (text == act_textVertical)
		{
			dashItemView.VM.ItemType = DashboardItemTypes.TextVertical;
			SaveDashboardConfiguration();
		}
		else if (text == act_textHorizontal)
		{
			dashItemView.VM.ItemType = DashboardItemTypes.TextHorizontal;
			SaveDashboardConfiguration();
		}
		else if (text == act_chart)
		{
			dashItemView.VM.ItemType = DashboardItemTypes.Chart;
			SaveDashboardConfiguration();
		}
		else if (text == act_gauge)
		{
			dashItemView.VM.ItemType = DashboardItemTypes.Gauge;
			SaveDashboardConfiguration();
		}
		else if (text == act_linear)
		{
			dashItemView.VM.ItemType = DashboardItemTypes.LinearGauge;
			SaveDashboardConfiguration();
		}
		RestartTopBarTimer();
	}

	private void UpdateRequestsDelegate(List<OBDRequest> requests)
	{
		for (int num = 0; num < Pages.Count; num++)
		{
			if (num != CurrentIdx && !Pages[num].UpdateInBackground)
			{
				continue;
			}
			foreach (DashboardItemViewModel itemsModel in Pages[num].ItemsModels)
			{
				foreach (LiveDataChartModelV2 liveDataModel in itemsModel.LiveDataModels)
				{
					LiveDataPIDModel.GetRequests(liveDataModel.SelectedPID, requests);
				}
			}
		}
	}

	private void RestartTopBarTimer()
	{
		if (_isPageVisible && !_isExiting && Handler != null)
		{
			ConfigureTopBarTimer();
			if (_topBarTimer != null)
			{
				_topBarTimer.Stop();
				_topBarTimer.Start();
			}
		}
	}

	private void StopTopBarTimer()
	{
		_topBarTimer?.Stop();
	}

	private void DisposeTopBarTimer()
	{
		if (_topBarTimer != null)
		{
			_topBarTimer.Stop();
			_topBarTimer.Tick -= TopBarTimer_Tick;
			_topBarTimer = null;
		}
	}

	private async Task HideTopBarAsync()
	{
		if (!_isPageVisible || _isExiting || Handler == null || _topBarState != TopBarStates.Visible)
		{
			return;
		}
		StopTopBarTimer();
		_topBarState = TopBarStates.AnimatingHide;
		try
		{
			await topBarGrid.FadeToAsync(0.0);
			if (_isPageVisible && !_isExiting && Handler != null)
			{
				topBarGrid.IsVisible = false;
				topBarGrid.Opacity = 1.0;
				_topBarState = TopBarStates.Hidden;
				SetFullScreen(SharedSettings.Current.DashboardUseFullscreen);
			}
		}
		finally
		{
			if (_topBarState == TopBarStates.AnimatingHide)
			{
				topBarGrid.CancelAnimations();
				topBarGrid.Opacity = 1.0;
				topBarGrid.IsVisible = true;
				_topBarState = TopBarStates.Visible;
				if (_isPageVisible && !_isExiting && Handler != null)
				{
					RestartTopBarTimer();
				}
			}
		}
	}

	private async void TopBarTimer_Tick(object? sender, EventArgs e)
	{
		LifecycleLogger.Log($"[DASH] TopBar timer tick: visible={_isPageVisible}; handler={Handler != null}; state={_topBarState}; active={App.IsActive}", "TopBarTimer_Tick", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1427, writeToLog: true);
		if (_isExiting || !_isPageVisible || Handler == null || _topBarState != TopBarStates.Visible)
		{
			return;
		}
		try
		{
			await HideTopBarAsync();
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("[DASH] TopBar auto-hide failed: " + ex, "TopBarTimer_Tick", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1437, writeToLog: true);
			if (_isPageVisible && !_isExiting && _topBarState == TopBarStates.Visible)
			{
				RestartTopBarTimer();
			}
		}
	}

	private void SetFullScreen(bool requestedState)
	{
		if (Dispatcher.IsDispatchRequired)
		{
			Dispatcher.Dispatch(() =>
			{
				SetFullScreen(requestedState);
			});
		}
		else
		{
			if (!_isPageVisible || Handler == null)
			{
				return;
			}
			bool flag = (EffectiveNavigationFullscreen = _manualFullscreenOverride.GetValueOrDefault(requestedState));
			layoutGrid.SafeAreaEdges = (flag ? SafeAreaEdges.None : SafeAreaEdges.Default);
			if (OperatingSystem.IsAndroid())
			{
				if (flag)
				{
					PlatformHelper.DroidService?.Window_SetFullscreenOn();
				}
				else
				{
					PlatformHelper.DroidService?.Window_SetFullscreenOff();
				}
				NavigationBarThemeManager.Apply(this);
				ApplyDashboardStatusBarAppearance();
			}
		}
	}

	internal async Task ShowTopBarAsync()
	{
		if (_topBarState == TopBarStates.Hidden)
		{
			try
			{
				SetFullScreen(requestedState: false);
				_topBarState = TopBarStates.AnimatingShow;
				topBarGrid.Opacity = 0.0;
				topBarGrid.IsVisible = true;
				await topBarGrid.FadeToAsync(1.0);
				topBarGrid.Opacity = 1.0;
				return;
			}
			catch (Exception)
			{
				return;
			}
			finally
			{
				topBarGrid.Opacity = 1.0;
				_topBarState = TopBarStates.Visible;
				if (_isPageVisible && Handler != null)
				{
					RestartTopBarTimer();
				}
			}
		}
		if (_topBarState == TopBarStates.Visible && _isPageVisible && Handler != null)
		{
			RestartTopBarTimer();
		}
	}

	private async void btnBack_Clicked(object sender, EventArgs e)
	{
		await ExitDashboardAsync();
	}

	private async void btnSettings_Clicked(object sender, EventArgs e)
	{
		if (!_pageLoadFinished)
		{
			return;
		}
		LifecycleLogger.LogFire("btnSettings_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1584);
		try
		{
			await DisplayActionSheetPageSettings();
		}
		catch (Exception ex)
		{
			LifecycleLogger.Log("Dashboard->DisplayActionSheetPageSettings Exception: " + ex.ToString(), "btnSettings_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1591);
		}
	}

	private async Task DisplayActionSheetPageSettings()
	{
		LifecycleLogger.LogFire("DisplayActionSheetPageSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1597);
		string act_addItem = App.LocalizationManager["Dashboard_AddNewItem"];
		string act_addPage = App.LocalizationManager["Dashboard_AddPage"];
		string act_changeTemplate = App.LocalizationManager["Dashboard_ChangeTemplate"];
		string act_rename = App.LocalizationManager["Dashboard_Rename"];
		string act_delete = App.LocalizationManager["Dashboard_Delete"];
		string act_rearrange = Translate.GetString("Dashboard_RearrangeItems");
		string act_itemsOrder = Translate.GetString("Dashboard_ItemsOrder");
		string act_fullscreen = Translate.GetString("Dashboard_ToggleFullScreen");
		string act_BackgroundUpdate = (Pages[CurrentIdx].UpdateInBackground ? Translate.GetString("Dashboard_DisableUpdatePageInBackground") : Translate.GetString("Dashboard_UpdatePageInBackground"));
		List<string> list = new List<string>(9);
		if (Pages[CurrentIdx].DashboardType == DashboardTypes.Custom)
		{
			list.Add(act_addItem);
		}
		list.Add(act_addPage);
		list.Add(act_changeTemplate);
		list.Add(act_rename);
		list.Add(act_itemsOrder);
		if (Pages[CurrentIdx] is Dash_CustomPage)
		{
			list.Add(act_rearrange);
		}
		string destruction = null;
		if (Pages.Count > 1)
		{
			if (OperatingSystem.IsAndroid())
			{
				list.Add(act_delete);
			}
			else
			{
				destruction = act_delete;
			}
		}
		list.Add(act_BackgroundUpdate);
		list.Add(act_fullscreen);
		string act_CarPlayPageStyle = Translate.GetString("Dashboard_CarPlayStyle");
		if (OperatingSystem.IsAndroid())
		{
			act_CarPlayPageStyle = act_CarPlayPageStyle.Replace("CarPlay", "AndroidAuto");
		}
		if (CarPlayManager.Instance != null && CarPlayManager.Instance.IsEnhancedDashboardSupported && Pages != null && CurrentIdx >= 0 && CurrentIdx < Pages.Count)
		{
			BaseDashboardPage baseDashboardPage = Pages[CurrentIdx];
			if (baseDashboardPage != null && baseDashboardPage.PageModel != null)
			{
				switch (baseDashboardPage.PageModel.CarPlayStyle)
				{
				case CarPlayDashboardStyle.Automatic:
					act_CarPlayPageStyle = act_CarPlayPageStyle + " " + Translate.GetString("Dashboard_CarPlayStyle_Automatic");
					break;
				case CarPlayDashboardStyle.Card:
					act_CarPlayPageStyle = act_CarPlayPageStyle + " " + Translate.GetString("Dashboard_CarPlayStyle_Card");
					break;
				case CarPlayDashboardStyle.ImageGrid:
					act_CarPlayPageStyle = act_CarPlayPageStyle + " " + Translate.GetString("Dashboard_CarPlayStyle_ImageGrid");
					break;
				case CarPlayDashboardStyle.Mixed:
					act_CarPlayPageStyle = act_CarPlayPageStyle + " " + Translate.GetString("Dashboard_CarPlayStyle_Mixed");
					break;
				case CarPlayDashboardStyle.TextTable:
					act_CarPlayPageStyle = act_CarPlayPageStyle + " " + Translate.GetString("Dashboard_CarPlayStyle_TextTable");
					break;
				}
				list.Add(act_CarPlayPageStyle);
			}
		}
		_isModalUiOpen = true;
		string text = await this.DisplayActionSheetCustom(App.LocalizationManager["common_SelectAction"], App.LocalizationManager["common_Cancel"], destruction, list.ToArray());
		_isModalUiOpen = false;
		LifecycleLogger.Log(text, "DisplayActionSheetPageSettings", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1678);
		if (text == act_addPage)
		{
			string addEmptyPage = Translate.GetString("Dashboard_AddEmptyPage");
			string addPageAndSelectSensors = Translate.GetString("Dashboard_AddPageAndSelectSensors");
			string selectSensorsAndSelectPage = Translate.GetString("Dashboard_SelectSensorsAndAddPage");
			string copyCurrentPage = Translate.GetString("Dashboard_CopyPage");
			string[] buttons = new string[4] { addEmptyPage, addPageAndSelectSensors, selectSensorsAndSelectPage, copyCurrentPage };
			_isModalUiOpen = true;
			string text2 = await this.DisplayActionSheetCustom(App.LocalizationManager["common_SelectAction"], App.LocalizationManager["common_Cancel"], destruction, buttons);
			_isModalUiOpen = false;
			if (text2 == addEmptyPage)
			{
				await AddNewEmptyPage();
			}
			else if (text2 == addPageAndSelectSensors)
			{
				await AddPageAndSelectSensors();
			}
			else if (text2 == selectSensorsAndSelectPage)
			{
				await SelectSensorsAndSelectPage();
			}
			else if (text2 == copyCurrentPage)
			{
				await CopyCurrentPage();
			}
		}
		else if (text == act_changeTemplate)
		{
			await ChangePageTemplate();
		}
		else if (text == act_delete)
		{
			await DeleteCurrentPageAsync();
		}
		else if (text == act_rename)
		{
			await RenameCurrentPageAsync();
		}
		else if (text == act_rearrange)
		{
			if (Pages[CurrentIdx] is Dash_CustomPage dash_CustomPage)
			{
				ArrangeDashboardItemsGrid5(Math.Min(dash_CustomPage.Width, dash_CustomPage.Height), Math.Max(dash_CustomPage.Width, dash_CustomPage.Height), dash_CustomPage.ItemsModels.Select((DashboardItemViewModel dashboardItemViewModel) => dashboardItemViewModel.Item).ToList());
				foreach (BaseDashboardItemView viewsItem in dash_CustomPage.ViewsItems)
				{
					dash_CustomPage.UpdateViewItem(viewsItem);
				}
				SaveDashboardConfiguration();
			}
		}
		else if (text == act_BackgroundUpdate)
		{
			Pages[CurrentIdx].UpdateInBackground = !Pages[CurrentIdx].UpdateInBackground;
			DashboardConfirurationHelper.Save(Pages);
		}
		else if (text == act_addItem)
		{
			if (Pages[CurrentIdx] is Dash_CustomPage dash_CustomPage2)
			{
				await dash_CustomPage2.AskUserToAddNewItemAsync(new Point(dash_CustomPage2.Width / 3.0, dash_CustomPage2.Height / 3.0));
			}
		}
		else if (text == act_itemsOrder)
		{
			DisplayItemsOrderPopup();
		}
		else if (text == act_fullscreen)
		{
			SharedSettings.Current.DashboardUseFullscreen = !SharedSettings.Current.DashboardUseFullscreen;
		}
		else if (text == act_CarPlayPageStyle)
		{
			await SelectPageCarPlayStyle();
		}
		RestartTopBarTimer();
	}

	private async Task SelectPageCarPlayStyle()
	{
		string act_auto = Translate.GetString("Dashboard_CarPlayStyle_Automatic");
		string act_card = Translate.GetString("Dashboard_CarPlayStyle_Card");
		string act_text = Translate.GetString("Dashboard_CarPlayStyle_TextTable");
		string act_imageGrid = Translate.GetString("Dashboard_CarPlayStyle_ImageGrid");
		string act_mixed = Translate.GetString("Dashboard_CarPlayStyle_Mixed");
		List<string> list = new List<string>(5) { act_auto, act_text, act_card, act_imageGrid };
		if (CarPlayManager.Instance != null && CarPlayManager.Instance.IsMixedDashboardPageSupported)
		{
			list.Add(act_mixed);
		}
		string text = await this.DisplayActionSheetCustom(Translate.GetString("Dashboard_CarPlayStyle"), Translate.GetString("common_Cancel"), null, list.ToArray());
		if (Pages != null && CurrentIdx >= 0 && CurrentIdx <= Pages.Count && Pages[CurrentIdx] != null)
		{
			if (text == act_auto)
			{
				Pages[CurrentIdx].PageModel.CarPlayStyle = CarPlayDashboardStyle.Automatic;
			}
			else if (text == act_card)
			{
				Pages[CurrentIdx].PageModel.CarPlayStyle = CarPlayDashboardStyle.Card;
			}
			else if (text == act_text)
			{
				Pages[CurrentIdx].PageModel.CarPlayStyle = CarPlayDashboardStyle.TextTable;
			}
			else if (text == act_imageGrid)
			{
				Pages[CurrentIdx].PageModel.CarPlayStyle = CarPlayDashboardStyle.ImageGrid;
			}
			else if (text == act_mixed)
			{
				Pages[CurrentIdx].PageModel.CarPlayStyle = CarPlayDashboardStyle.Mixed;
			}
			SaveDashboardConfiguration();
		}
	}

	private async void DisplayItemsOrderPopup()
	{
		LifecycleLogger.LogFire("DisplayItemsOrderPopup", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1803);
		RestartTopBarTimer();
		BaseDashboardPage baseDashboardPage = Pages[CurrentIdx];
		if (_itemsListPopupOpened)
		{
			return;
		}
		_itemsListPopupOpened = true;
		try
		{
			PopupOptions popupOptions = new PopupOptions
			{
				CanBeDismissedByTappingOutsideOfPopup = false,
				PageOverlayColor = Colors.DarkGray.WithAlpha(0.8f),
				Shape = null
			};
			DashboardPageReorderPopup dashboardPageReorderPopup = new DashboardPageReorderPopup(baseDashboardPage);
			double num = Math.Min(Width, Height);
			dashboardPageReorderPopup.WidthRequest = num * 0.8;
			await this.ShowPopupAsync(dashboardPageReorderPopup, popupOptions);
			RestartTopBarTimer();
		}
		catch (Exception)
		{
		}
		finally
		{
			await Task.Delay(750);
			_itemsListPopupOpened = false;
			RestartTopBarTimer();
		}
	}

	private async Task ChangePageTemplate()
	{
		LifecycleLogger.LogFire("ChangePageTemplate", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1843);
		BaseDashboardPage oldPage = Pages[CurrentIdx];
		SetFullScreen(requestedState: false);
		DashboardTypes? dashboardTypes = await DashboardTemplateSelectorPage.SelectTemplateAsync(oldPage.DashboardType);
		if (!dashboardTypes.HasValue)
		{
			return;
		}
		BaseDashboardPage baseDashboardPage = BaseDashboardPage.BuildPageFromModel(new DashboardPageModel
		{
			DashboardType = dashboardTypes.Value,
			Title = oldPage.Title,
			CarPlayStyle = oldPage.CarPlayStyle
		});
		int itemsCount = baseDashboardPage.ItemsCount;
		if (baseDashboardPage.DashboardType == DashboardTypes.Custom)
		{
			for (int num = 0; num < oldPage.ItemsCount; num++)
			{
				baseDashboardPage.ItemsModels.Add(new DashboardItemViewModel(oldPage.ItemsModels[num].Item));
			}
		}
		else
		{
			for (int num2 = 0; num2 < itemsCount && num2 < oldPage.ItemsCount; num2++)
			{
				baseDashboardPage.ItemsModels[num2] = new DashboardItemViewModel(oldPage.ItemsModels[num2].Item);
			}
		}
		if (dashboardTypes == DashboardTypes.Custom)
		{
			ArrangeDashboardItemsGrid5(rootGrid.Width, rootGrid.Height, baseDashboardPage.ItemsModels.Select((DashboardItemViewModel dashboardItemViewModel) => dashboardItemViewModel.Item).ToList());
		}
		int index = Pages.IndexOf(oldPage);
		Pages[index] = baseDashboardPage;
		ChangePage(baseDashboardPage, oldPage);
		SaveDashboardConfiguration();
	}

	private async Task RenameCurrentPageAsync()
	{
		BaseDashboardPage page = Pages[CurrentIdx];
		string text = await DisplayPromptAsync(App.LocalizationManager["Dashboard_EnterNewName"], "", "OK", "Cancel", null, -1, Keyboard.Text, page.Title);
		if (text != null && text != page.Title)
		{
			page.Title = text;
			SaveDashboardConfiguration();
		}
	}

	private async Task DeleteCurrentPageAsync()
	{
		LifecycleLogger.LogFire("DeleteCurrentPageAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 1896);
		if (Pages.Count == 1)
		{
			return;
		}
		_isModalUiOpen = true;
		if (await DisplayAlert(App.LocalizationManager["Dashboard_DeletePageQuestion"], "", App.LocalizationManager["common_Yes"], App.LocalizationManager["common_Cancel"]))
		{
			_isModalUiOpen = false;
			await Task.Yield();
			await Task.Yield();
			await Task.Yield();
			int num = CurrentIdx + 1;
			if (num >= Pages.Count)
			{
				num = Pages.Count - 2;
			}
			BaseDashboardPage baseDashboardPage = Pages[num];
			BaseDashboardPage oldPage = Pages[CurrentIdx];
			int currentIdx = CurrentIdx;
			ChangePage(baseDashboardPage, oldPage);
			Pages.RemoveAt(currentIdx);
			CurrentIdx = Pages.IndexOf(baseDashboardPage);
			SaveDashboardConfiguration();
		}
		_isModalUiOpen = false;
	}

	private async Task<bool> CanAddDashboardPageAsync()
	{
		if (SharedSettings.Current.AdsProductPurchased || Pages.Count < 3)
		{
			return true;
		}
		if (await DisplayAlertAsync("Car Scanner Pro", Translate.GetString("carPlay_DashboardOnlyFirst3AvailableInFree") + "\n" + Translate.GetString("inapp_WouldYouLikeProPrice"), "OK", Translate.GetString("common_Cancel")))
		{
			SetFullScreen(requestedState: false);
			await OpenInAppPurchasePageAsync();
		}
		return false;
	}

	private Task OpenInAppPurchasePageAsync()
	{
		if (PlatformHelper.AppMarket == Markets.RUS)
		{
			return AppNavigation.GoToAsync(AppRoutes.MainPages.InAppPurchasePageRUS);
		}
		return AppNavigation.GoToAsync(AppRoutes.MainPages.InAppPurchasePageV2);
	}

	private async Task AddNewEmptyPage()
	{
		if (await CanAddDashboardPageAsync())
		{
			SetFullScreen(requestedState: false);
			DashboardTypes? dashboardTypes = await DashboardTemplateSelectorPage.SelectTemplateAsync();
			if (dashboardTypes.HasValue)
			{
				BaseDashboardPage baseDashboardPage = BaseDashboardPage.BuildPageFromModel(new DashboardPageModel
				{
					DashboardType = dashboardTypes.Value,
					Title = string.Format(Translate.GetString("Dashboard_PageN"), Pages.Count + 1),
					CarPlayStyle = CarPlayDashboardStyle.Card
				});
				Pages.Add(baseDashboardPage);
				ChangePage(baseDashboardPage, Pages[CurrentIdx]);
				SaveDashboardConfiguration();
			}
		}
	}

	private async Task AddPageAndSelectSensors()
	{
		if (!(await CanAddDashboardPageAsync()))
		{
			return;
		}
		SetFullScreen(requestedState: false);
		DashboardTypes? dashboardTypes = await DashboardTemplateSelectorPage.SelectTemplateAsync();
		if (!dashboardTypes.HasValue)
		{
			return;
		}
		DashboardPageModel pageModel = new DashboardPageModel
		{
			DashboardType = dashboardTypes.Value,
			Title = string.Format(Translate.GetString("Dashboard_PageN"), Pages.Count + 1),
			CarPlayStyle = CarPlayDashboardStyle.Card
		};
		BaseDashboardPage newPage = BaseDashboardPage.BuildPageFromModel(pageModel);
		List<IPID> selectedSensors;
		if (dashboardTypes.Value == DashboardTypes.Custom)
		{
			selectedSensors = await PIDSelector.SelectMultiplePIDsAsync(null, null, int.MaxValue);
		}
		else if (newPage.ItemsCount == 1)
		{
			selectedSensors = new List<IPID>(1);
			IPID iPID = await PIDSelector.SelectPIDAsync();
			if (iPID != null)
			{
				selectedSensors.Add(iPID);
			}
		}
		else
		{
			selectedSensors = await PIDSelector.SelectMultiplePIDsAsync(null, null, newPage.ItemsCount);
		}
		if (selectedSensors != null && selectedSensors.Count > 0)
		{
			foreach (IPID item in selectedSensors)
			{
				pageModel.Items.Add(BuildDashboardItemFromPid(item));
			}
		}
		newPage.ClearResources();
		newPage = BaseDashboardPage.BuildPageFromModel(pageModel);
		Pages.Add(newPage);
		try
		{
			ChangePage(newPage, Pages[CurrentIdx]);
			SaveDashboardConfiguration();
		}
		catch (Exception)
		{
		}
	}

	private async Task SelectSensorsAndSelectPage()
	{
		if (!(await CanAddDashboardPageAsync()))
		{
			return;
		}
		SetFullScreen(requestedState: false);
		List<IPID> selectedSensors = await PIDSelector.SelectMultiplePIDsAsync(null, null, int.MaxValue);
		if (selectedSensors == null || selectedSensors.Count <= 0)
		{
			return;
		}
		int count = selectedSensors.Count;
		DashboardTypes? dashboardTypes = await DashboardTemplateSelectorPage.SelectTemplateAsync(null, count);
		if (!dashboardTypes.HasValue)
		{
			return;
		}
		DashboardPageModel dashboardPageModel = new DashboardPageModel
		{
			DashboardType = dashboardTypes.Value,
			Title = string.Format(Translate.GetString("Dashboard_PageN"), Pages.Count + 1),
			CarPlayStyle = CarPlayDashboardStyle.Card
		};
		foreach (IPID item2 in selectedSensors)
		{
			DashboardItem item = BuildDashboardItemFromPid(item2);
			dashboardPageModel.Items.Add(item);
		}
		BaseDashboardPage baseDashboardPage = BaseDashboardPage.BuildPageFromModel(dashboardPageModel);
		Pages.Add(baseDashboardPage);
		ChangePage(baseDashboardPage, Pages[CurrentIdx]);
		SaveDashboardConfiguration();
	}

	private async Task CopyCurrentPage()
	{
		if (await CanAddDashboardPageAsync())
		{
			BaseDashboardPage baseDashboardPage = Pages[CurrentIdx];
			DashboardPageModel value = new DashboardPageModel
			{
				DashboardType = baseDashboardPage.DashboardType,
				ItemsCount = baseDashboardPage.ItemsCount,
				Items = baseDashboardPage.ItemsModels.Select((DashboardItemViewModel itemModel) => itemModel.Item).ToList(),
				Title = string.Format(Translate.GetString("Dashboard_PageN"), Pages.Count + 1),
				UpdateInBackground = baseDashboardPage.UpdateInBackground,
				CarPlayStyle = baseDashboardPage.CarPlayStyle
			};
			JsonSerializerSettings jsonSerializerSettings = new JsonSerializerSettings();
			jsonSerializerSettings.Converters.Add(new MauiColorJsonConverter());
			value = JsonConvert.DeserializeObject<DashboardPageModel>(JsonConvert.SerializeObject(value, jsonSerializerSettings), jsonSerializerSettings);
			if (value != null)
			{
				BaseDashboardPage baseDashboardPage2 = BaseDashboardPage.BuildPageFromModel(value);
				Pages.Add(baseDashboardPage2);
				ChangePage(baseDashboardPage2, Pages[CurrentIdx]);
				SaveDashboardConfiguration();
			}
		}
	}

	private DashboardItem BuildDashboardItemFromPid(IPID pid)
	{
		DashboardItem dashboardItem = new DashboardItem();
		dashboardItem.CustomName = pid.ShortName;
		dashboardItem.Minimum = pid.Minimum;
		dashboardItem.Maximum = pid.Maximum;
		dashboardItem.DataSources.Add(new DashboardItemDataSource
		{
			PID_Id = pid.Id
		});
		if (pid is CustomPID { IsAction: not false })
		{
			dashboardItem.ItemType = DashboardItemTypes.Action;
		}
		else
		{
			dashboardItem.ItemType = DashboardItemTypes.TextVertical;
		}
		dashboardItem.ApplyCurrentTheme();
		return dashboardItem;
	}

	private void btnHud_Clicked(object sender, EventArgs e)
	{
		SharedSettings.Current.DashboardHUDMode = !SharedSettings.Current.DashboardHUDMode;
		SetHUD();
	}

	private void SetHUD()
	{
		if (SharedSettings.Current.DashboardHUDMode)
		{
			rootGrid.ScaleX = -1.0;
			btnHud.Background = Colors.Red;
		}
		else
		{
			rootGrid.ScaleX = 1.0;
			btnHud.Background = Colors.Transparent;
		}
	}

	public static void ArrangeDashboardItemsGrid5(double areaWidth, double areaHeight, IList<DashboardItem> dashboardItems)
	{
		int count = dashboardItems.Count;
		if (count != 0)
		{
			int num = (int)Math.Ceiling(Math.Sqrt(count));
			int num2 = (int)Math.Ceiling((double)count / (double)num);
			double num3 = areaWidth / (double)num;
			double num4 = areaHeight / (double)num2;
			double num5 = Math.Floor(num3 / 5.0) * 5.0;
			double num6 = Math.Floor(num4 / 5.0) * 5.0;
			for (int num7 = 0; num7 < count; num7++)
			{
				int num8 = num7 % num;
				int num9 = num7 / num;
				double positionX = Math.Floor((double)num8 * num5 / 5.0) * 5.0;
				double positionY = Math.Floor((double)num9 * num6 / 5.0) * 5.0;
				DashboardItem dashboardItem = dashboardItems[num7];
				dashboardItem.PositionX = positionX;
				dashboardItem.PositionY = positionY;
				dashboardItem.DesiredWidth = num5;
				dashboardItem.DesiredHeight = num6;
			}
		}
	}

	private async void DisplayPagesListPopupAsync()
	{
		LifecycleLogger.LogFire("DisplayPagesListPopupAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardXamlPage.xaml.cs", 2192);
		if (_pagesPopupOpened)
		{
			return;
		}
		_pagesPopupOpened = true;
		try
		{
			PopupOptions popupOptions = new PopupOptions
			{
				CanBeDismissedByTappingOutsideOfPopup = false,
				PageOverlayColor = Colors.DarkGray.WithAlpha(0.8f),
				Shape = null
			};
			PageListPopup pageListPopup = new PageListPopup(Pages);
			double num = Math.Min(Width, Height);
			pageListPopup.WidthRequest = num * 0.8;
			pageListPopup.HeightRequest = num * 0.8;
			await this.ShowPopupAsync(pageListPopup, popupOptions);
		}
		catch (Exception)
		{
		}
		finally
		{
			await Task.Delay(750);
			UpdatePageIndexes();
			_pagesPopupOpened = false;
			RestartTopBarTimer();
		}
	}

	private void labelPageIdx_Tapped(object sender, TappedEventArgs e)
	{
		UpdatePageIndexes();
		DisplayPagesListPopupAsync();
	}

	public void UpdatePageIndexes()
	{
		for (int num = 0; num < Pages.Count; num++)
		{
			Pages[num].PageIndex = num;
		}
	}

	private void btnDebugFullscreenOn_Clicked(object sender, EventArgs e)
	{
		_manualFullscreenOverride = true;
		SetFullScreen(requestedState: true);
	}

	private void btnDebugFullscreenOff_Clicked(object sender, EventArgs e)
	{
		_manualFullscreenOverride = false;
		SetFullScreen(requestedState: false);
	}

	private void DumpDashboardHierarchy(string reason)
	{
		BaseDashboardPage baseDashboardPage = rootGrid.Children.OfType<BaseDashboardPage>().FirstOrDefault();
		if (baseDashboardPage == null)
		{
			return;
		}
		_ = baseDashboardPage.IgnoreSafeArea;
		for (int num = 0; num < baseDashboardPage.ViewsItems.Count; num++)
		{
			BaseDashboardItemView baseDashboardItemView = baseDashboardPage.ViewsItems[num];
			if (baseDashboardItemView.InnerContentView != null)
			{
				_ = baseDashboardItemView.InnerContentView is Layout;
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("layoutGrid")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("topBarGrid")]
	[MemberNotNull("gridButtonsBackground")]
	[MemberNotNull("btnBack")]
	[MemberNotNull("btnPrev")]
	[MemberNotNull("btnNext")]
	[MemberNotNull("btnHud")]
	[MemberNotNull("btnSettings")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		MR.Gestures.Grid grid = new MR.Gestures.Grid();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		Microsoft.Maui.Controls.Grid grid2 = new Microsoft.Maui.Controls.Grid();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		Microsoft.Maui.Controls.Button button = new Microsoft.Maui.Controls.Button();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		Microsoft.Maui.Controls.Button button2 = new Microsoft.Maui.Controls.Button();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Microsoft.Maui.Controls.Label label = new Microsoft.Maui.Controls.Label();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		Microsoft.Maui.Controls.Button button3 = new Microsoft.Maui.Controls.Button();
		Microsoft.Maui.Controls.Grid grid3 = new Microsoft.Maui.Controls.Grid();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		Microsoft.Maui.Controls.Button button4 = new Microsoft.Maui.Controls.Button();
		BindingExtension bindingExtension7 = new BindingExtension();
		IconTintButton iconTintButton = new IconTintButton();
		Microsoft.Maui.Controls.HorizontalStackLayout horizontalStackLayout = new Microsoft.Maui.Controls.HorizontalStackLayout();
		Microsoft.Maui.Controls.Grid grid4 = new Microsoft.Maui.Controls.Grid();
		ActivityFrame activityFrame = new ActivityFrame();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Microsoft.Maui.Controls.Grid grid5 = new Microsoft.Maui.Controls.Grid();
		DashboardXamlPage dashboardXamlPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dashboardXamlPage = this) ?? new NameScope());
		NameScope.SetNameScope(dashboardXamlPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dashboardXamlPage);
		if (dashboardXamlPage.StyleId == null)
		{
			dashboardXamlPage.StyleId = "page";
		}
		grid5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("layoutGrid", (object)grid5);
		if (grid5.StyleId == null)
		{
			grid5.StyleId = "layoutGrid";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootGrid";
		}
		grid4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("topBarGrid", (object)grid4);
		if (grid4.StyleId == null)
		{
			grid4.StyleId = "topBarGrid";
		}
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridButtonsBackground", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "gridButtonsBackground";
		}
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBack", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnBack";
		}
		grid3.transientNamescope = nameScope;
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPrev", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnPrev";
		}
		label.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		button3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)button3);
		if (button3.StyleId == null)
		{
			button3.StyleId = "btnNext";
		}
		horizontalStackLayout.transientNamescope = nameScope;
		button4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnHud", (object)button4);
		if (button4.StyleId == null)
		{
			button4.StyleId = "btnHud";
		}
		iconTintButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSettings", (object)iconTintButton);
		if (iconTintButton.StyleId == null)
		{
			iconTintButton.StyleId = "btnSettings";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		page = dashboardXamlPage;
		layoutGrid = grid5;
		rootGrid = grid;
		topBarGrid = grid4;
		gridButtonsBackground = grid2;
		btnBack = button;
		btnPrev = button2;
		btnNext = button3;
		btnHud = button4;
		btnSettings = iconTintButton;
		this.activityFrame = activityFrame;
		ad = complexAdViewV;
		dashboardXamlPage.SetValue(Page.TitleProperty, "DashboardXamlPage");
		dashboardXamlPage.SetValue(Microsoft.Maui.Controls.ContentPage.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		dashboardXamlPage.SetValue(Shell.NavBarIsVisibleProperty, false);
		grid5.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid5.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("Default"));
		grid.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		grid.SetValue(Microsoft.Maui.Controls.Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		grid5.Children.Add(grid);
		grid4.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = grid4;
		array[1] = grid5;
		array[2] = dashboardXamlPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, BindableObject.BindingContextProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		grid4.SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		grid4.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid4.SetValue(Microsoft.Maui.Controls.Layout.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		grid4.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		grid2.SetValue(Microsoft.Maui.Controls.Grid.ColumnSpanProperty, 3);
		grid2.SetValue(VisualElement.BackgroundColorProperty, Colors.Gray);
		grid2.SetValue(VisualElement.OpacityProperty, 0.8);
		grid4.Children.Add(grid2);
		button.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		button.Clicked += dashboardXamlPage.btnBack_Clicked;
		bindingExtension.Mode = BindingMode.OneTime;
		bindingExtension.Path = "FontScalingEnabled";
		bindingExtension.TypedBinding = new TypedBinding<DashboardXamlPage, bool>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.FontScalingEnabled, true) : default((bool, bool)), null, null);
		bindingExtension.TypedBinding.Mode = bindingExtension.Mode;
		bindingExtension.TypedBinding.Converter = bindingExtension.Converter;
		bindingExtension.TypedBinding.ConverterParameter = bindingExtension.ConverterParameter;
		bindingExtension.TypedBinding.StringFormat = bindingExtension.StringFormat;
		bindingExtension.TypedBinding.Source = bindingExtension.Source;
		bindingExtension.TypedBinding.UpdateSourceEventName = bindingExtension.UpdateSourceEventName;
		bindingExtension.TypedBinding.FallbackValue = bindingExtension.FallbackValue;
		bindingExtension.TypedBinding.TargetNullValue = bindingExtension.TargetNullValue;
		BindingBase typedBinding = bindingExtension.TypedBinding;
		button.SetBinding(Microsoft.Maui.Controls.Button.FontAutoScalingEnabledProperty, typedBinding);
		staticResourceExtension.Key = "BackNavigationButton";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "BackNavigationButton"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = button;
		array2[1] = grid4;
		array2[2] = grid5;
		array2[3] = dashboardXamlPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 17)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		button.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		button.SetValue(Microsoft.Maui.Controls.Button.TextColorProperty, Colors.White);
		grid4.Children.Add(button);
		grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
		grid3.SetValue(Microsoft.Maui.Controls.Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
		grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		button2.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 0);
		button2.Clicked += dashboardXamlPage.btnPrev_Clicked;
		button2.SetValue(Microsoft.Maui.Controls.Button.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension2.Mode = BindingMode.OneTime;
		bindingExtension2.Path = "FontScalingEnabled";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardXamlPage, bool>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.FontScalingEnabled, true) : default((bool, bool)), null, null);
		bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
		bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
		bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
		bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
		bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
		bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
		bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
		bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
		BindingBase typedBinding2 = bindingExtension2.TypedBinding;
		button2.SetBinding(Microsoft.Maui.Controls.Button.FontAutoScalingEnabledProperty, typedBinding2);
		staticResourceExtension2.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = button2;
		array3[1] = grid3;
		array3[2] = grid4;
		array3[3] = grid5;
		array3[4] = dashboardXamlPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, Microsoft.Maui.Controls.Button.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 21)));
		object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
		button2.SetValue(Microsoft.Maui.Controls.Button.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
		button2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		staticResourceExtension3.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = button2;
		array4[1] = grid3;
		array4[2] = grid4;
		array4[3] = grid5;
		array4[4] = dashboardXamlPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 21)));
		object obj8 = staticResourceExtension10.ProvideValue(xamlServiceProvider4);
		button2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		button2.SetValue(Microsoft.Maui.Controls.Button.TextProperty, " << ");
		button2.SetValue(Microsoft.Maui.Controls.Button.TextColorProperty, Colors.White);
		grid3.Children.Add(button2);
		label.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 1);
		label.SetValue(Microsoft.Maui.Controls.Label.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension3.Mode = BindingMode.OneTime;
		bindingExtension3.Path = "FontScalingEnabled";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardXamlPage, bool>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.FontScalingEnabled, true) : default((bool, bool)), null, null);
		bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
		bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
		bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
		bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
		bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
		bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
		bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
		bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension3.TypedBinding;
		label.SetBinding(Microsoft.Maui.Controls.Label.FontAutoScalingEnabledProperty, typedBinding3);
		staticResourceExtension4.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = label;
		array5[1] = grid3;
		array5[2] = grid4;
		array5[3] = grid5;
		array5[4] = dashboardXamlPage;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, Microsoft.Maui.Controls.Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 21)));
		object obj10 = staticResourceExtension11.ProvideValue(xamlServiceProvider5);
		label.SetValue(Microsoft.Maui.Controls.Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "PagesCounter";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardXamlPage, string>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.PagesCounter, true) : default((string, bool)), null, new Tuple<Func<DashboardXamlPage, object>, string>[1]
		{
			new Tuple<Func<DashboardXamlPage, object>, string>((DashboardXamlPage P_0) => P_0, "PagesCounter")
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
		label.SetBinding(Microsoft.Maui.Controls.Label.TextProperty, typedBinding4);
		label.SetValue(Microsoft.Maui.Controls.Label.TextColorProperty, Colors.White);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		tapGestureRecognizer.Tapped += dashboardXamlPage.labelPageIdx_Tapped;
		label.GestureRecognizers.Add(tapGestureRecognizer);
		grid3.Children.Add(label);
		button3.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 2);
		button3.Clicked += dashboardXamlPage.btnNext_Clicked;
		button3.SetValue(Microsoft.Maui.Controls.Button.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension5.Mode = BindingMode.OneTime;
		bindingExtension5.Path = "FontScalingEnabled";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardXamlPage, bool>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.FontScalingEnabled, true) : default((bool, bool)), null, null);
		bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
		bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
		bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
		bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
		bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
		bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
		bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
		bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
		BindingBase typedBinding5 = bindingExtension5.TypedBinding;
		button3.SetBinding(Microsoft.Maui.Controls.Button.FontAutoScalingEnabledProperty, typedBinding5);
		staticResourceExtension5.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = button3;
		array6[1] = grid3;
		array6[2] = grid4;
		array6[3] = grid5;
		array6[4] = dashboardXamlPage;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, Microsoft.Maui.Controls.Button.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(91, 21)));
		object obj12 = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
		button3.SetValue(Microsoft.Maui.Controls.Button.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
		button3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		staticResourceExtension6.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = button3;
		array7[1] = grid3;
		array7[2] = grid4;
		array7[3] = grid5;
		array7[4] = dashboardXamlPage;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 21)));
		object obj14 = staticResourceExtension13.ProvideValue(xamlServiceProvider7);
		button3.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		button3.SetValue(Microsoft.Maui.Controls.Button.TextProperty, " >> ");
		button3.SetValue(Microsoft.Maui.Controls.Button.TextColorProperty, Colors.White);
		grid3.Children.Add(button3);
		grid4.Children.Add(grid3);
		horizontalStackLayout.SetValue(Microsoft.Maui.Controls.Grid.ColumnProperty, 2);
		horizontalStackLayout.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		button4.Clicked += dashboardXamlPage.btnHud_Clicked;
		button4.SetValue(Microsoft.Maui.Controls.Button.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension6.Mode = BindingMode.OneTime;
		bindingExtension6.Path = "FontScalingEnabled";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardXamlPage, bool>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.FontScalingEnabled, true) : default((bool, bool)), null, null);
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension6.TypedBinding;
		button4.SetBinding(Microsoft.Maui.Controls.Button.FontAutoScalingEnabledProperty, typedBinding6);
		staticResourceExtension7.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = button4;
		array8[1] = horizontalStackLayout;
		array8[2] = grid4;
		array8[3] = grid5;
		array8[4] = dashboardXamlPage;
		object obj15;
		xamlServiceProvider8.Add(typeFromHandle8, obj15 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dashboardXamlPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 21)));
		object obj16 = staticResourceExtension14.ProvideValue(xamlServiceProvider8);
		button4.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		button4.SetValue(Microsoft.Maui.Controls.Button.TextProperty, "HUD");
		button4.SetValue(Microsoft.Maui.Controls.Button.TextColorProperty, Colors.White);
		horizontalStackLayout.Children.Add(button4);
		iconTintButton.SetValue(IconTintButton.DisabledTintColorProperty, Colors.White);
		iconTintButton.SetValue(IconTintButton.EnabledTintColorProperty, Colors.White);
		bindingExtension7.Mode = BindingMode.OneTime;
		bindingExtension7.Path = "FontScalingEnabled";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardXamlPage, bool>((DashboardXamlPage P_0) => (P_0 != null) ? (P_0.FontScalingEnabled, true) : default((bool, bool)), null, null);
		bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
		bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
		bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
		bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
		bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
		bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
		bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
		bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension7.TypedBinding;
		iconTintButton.SetBinding(IconTintButton.FontAutoScalingEnabledProperty, typedBinding7);
		iconTintButton.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		iconTintButton.SetValue(IconTintButton.IconHeightProperty, 32.0);
		iconTintButton.SetValue(IconTintButton.IconSourceProperty, ImageSource.FromFile("main_settings.png"));
		iconTintButton.SetValue(IconTintButton.IconWidthProperty, 32.0);
		iconTintButton.SetValue(IconTintButton.OrientationProperty, StackOrientation.Horizontal);
		iconTintButton.Tapped += dashboardXamlPage.btnSettings_Clicked;
		horizontalStackLayout.Children.Add(iconTintButton);
		grid4.Children.Add(horizontalStackLayout);
		grid5.Children.Add(grid4);
		activityFrame.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 1);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		activityFrame.SetValue(Microsoft.Maui.Controls.ContentView.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid5.Children.Add(activityFrame);
		complexAdViewV.SetValue(Microsoft.Maui.Controls.Grid.RowProperty, 2);
		complexAdViewV.SetValue(Microsoft.Maui.Controls.ContentView.SafeAreaEdgesProperty, new SafeAreaEdgesTypeConverter().ConvertFromInvariantString("None"));
		grid5.Children.Add(complexAdViewV);
		dashboardXamlPage.SetValue(Microsoft.Maui.Controls.ContentPage.ContentProperty, grid5);
	}
}
