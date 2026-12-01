using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using ZLinq;
using ZLinq.Linq;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml")]
public class MultiPidSelectorWithLiveData : AutoAdjustableContentPage, IQueryAttributable
{
	private readonly NavigationResultController<List<IPID>> _navigationResult = new NavigationResultController<List<IPID>>();

	private int _resourcesCleared;

	private IEnumerable<PID> pids;

	private Func<PID, bool> additionalFilter;

	private IEnumerable<IPID> preselectedPIDs;

	private bool wasLoaded;

	private bool loadStarted;

	private ToolbarItem tb_countItem;

	private ToolbarItem tb_check;

	private ToolbarItem tb_uncheck;

	private bool _firstScrolled;

	private object scrollLock = new object();

	private int scrolledFirst;

	private int scrolledLast;

	private IEnumerable<IPID> PreselectedPIDs;

	private List<PID> allPids;

	private List<LiveDataBaseModel> AllModelsList = new List<LiveDataBaseModel>();

	private List<LiveDataBaseModel> VisibleModels = new List<LiveDataBaseModel>();

	private System.Timers.Timer _scrollTimer;

	private System.Timers.Timer _filterTimer;

	private string _Filter = "";

	private volatile bool goBackRequested;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LegacyCollectionView lv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOK;

	public int MaxItems { get; set; }

	public SmartCollection<LiveDataBaseModel> ModelsCollection { get; private set; } = new SmartCollection<LiveDataBaseModel>();

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (_Filter == value)
			{
				return;
			}
			_Filter = value;
			OnPropertyChanged("Filter");
			try
			{
				_filterTimer?.Stop();
				_filterTimer?.Start();
			}
			catch
			{
			}
		}
	}

	public List<IPID> SelectedPIDs { get; private set; }

	public MultiPidSelectorWithLiveData()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml.cs", 19);
		_scrollTimer = new System.Timers.Timer(1000.0);
		_scrollTimer.Elapsed += _scrollTimer_Elapsed;
		_scrollTimer.AutoReset = false;
		_filterTimer = new System.Timers.Timer(1000.0);
		_filterTimer.Elapsed += _filterTimer_Elapsed;
		_filterTimer.AutoReset = false;
		BindingContext = this;
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("pidSelector_SelectPid");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			if (loadStarted)
			{
				return;
			}
			loadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml.cs", 79);
			InitializeComponent();
			if (pids == null)
			{
				allPids = new List<PID>(App.OBDReader.CurrentCarData.LiveDataPIDs.Count + CustomPIDViewModel.CurrentProfile.PidCollection.Count + CustomPIDViewModel.CurrentCustom.PidCollection.Count);
				allPids.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs);
				allPids.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
				allPids.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection);
			}
			else
			{
				allPids = new List<PID>(pids);
			}
			if (additionalFilter != null)
			{
				allPids = new List<PID>(allPids.Where((PID arg) => additionalFilter(arg)));
			}
			allPids = allPids.OrderBy((PID pID) => pID.Id).ToList();
			PreselectedPIDs = preselectedPIDs;
			tb_countItem = new ToolbarItem();
			if (OperatingSystem.IsAndroid())
			{
				tb_check = new ToolbarItem(Translate.GetString("common_SelectAll"), "toolbar_checked.png", ToolbarChecked_Tapped, ToolbarItemOrder.Secondary);
				tb_uncheck = new ToolbarItem(Translate.GetString("common_SelectNone"), "toolbar_unchecked.png", ToolbarUnchecked_Tapped, ToolbarItemOrder.Secondary);
			}
			else
			{
				tb_check = new ToolbarItem("", "toolbar_checked.png", ToolbarChecked_Tapped, ToolbarItemOrder.Primary);
				tb_uncheck = new ToolbarItem("", "toolbar_unchecked.png", ToolbarUnchecked_Tapped, ToolbarItemOrder.Primary);
			}
			ToolbarItems.Add(tb_countItem);
			ToolbarItems.Add(tb_check);
			ToolbarItems.Add(tb_uncheck);
			PIDSelectorRequestProducer.Delegate = AddRequestsDelegate;
			Disappearing += MultiPidSelectorWithLiveData_Disappearing;
			lv.Scrolled -= lv_Scrolled;
			lv.Scrolled += lv_Scrolled;
			ToolbarItems.Add(new ToolbarItem("", "toolbar_filter.png", () =>
			{
				searchBar.IsVisible = !searchBar.IsVisible;
			}, ToolbarItemOrder.Primary));
			InitializeModels();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (!wasLoaded)
		{
			return;
		}
		base.OnSizeAllocated(width, height);
		lv.InvalidateMeasure();
		foreach (Grid item in lv.GetVisualTreeDescendants().OfType<Grid>())
		{
			item.InvalidateMeasure();
		}
	}

	private void MultiPidSelectorWithLiveData_Disappearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("MultiPidSelectorWithLiveData_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml.cs", 152);
		try
		{
			_filterTimer?.Stop();
			_scrollTimer?.Stop();
		}
		catch
		{
		}
	}

	private void ToolbarChecked_Tapped()
	{
		int num = AllModelsList.AsValueEnumerable().Count((LiveDataBaseModel liveDataBaseModel) => liveDataBaseModel.IsSelected);
		int num2 = MaxItems - num;
		if (num2 <= 0)
		{
			UpdateToolbar();
			return;
		}
		foreach (LiveDataBaseModel item in ModelsCollection.Take(num2))
		{
			if (!item.IsSelected)
			{
				item.IsSelected = true;
			}
		}
		UpdateToolbar();
	}

	private void ToolbarUnchecked_Tapped()
	{
		foreach (LiveDataBaseModel allModels in AllModelsList)
		{
			allModels.IsSelected = false;
		}
		UpdateToolbar();
	}

	private void _filterTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			List<LiveDataBaseModel> filteredModels = GetFilteredModels();
			ModelsCollection.Reset(filteredModels);
			scrolledFirst = 0;
			scrolledLast = Math.Max(0, filteredModels.Count - 1);
			if (filteredModels.Count == 0)
			{
				VisibleModels.Clear();
				UpdateRequests();
				return;
			}
			lv.ScrollTo(filteredModels.FirstOrDefault(), null, ScrollToPosition.Center, animate: false);
			try
			{
				_scrollTimer?.Stop();
				_scrollTimer?.Start();
			}
			catch
			{
			}
		});
	}

	private void _scrollTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			PerformScrolledAction();
		});
	}

	private void InitializeModels()
	{
		LifecycleLogger.LogFire("InitializeModels", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml.cs", 241);
		try
		{
			if (AllModelsList.Count == 0)
			{
				string format = Translate.GetString("AllSensors_LoadingSensorsList");
				int count = allPids.Count;
				List<LiveDataBaseModel> list = new List<LiveDataBaseModel>(count);
				activityFrame.Text = string.Format(format, 0, count);
				new List<OBDRequest>(count);
				for (int num = 0; num < count; num++)
				{
					if (goBackRequested)
					{
						return;
					}
					try
					{
						LiveDataBaseModel liveDataBaseModel = new LiveDataBaseModel();
						list.Add(liveDataBaseModel);
						liveDataBaseModel.SelectedPID = allPids[num];
						if (PreselectedPIDs != null && PreselectedPIDs.AsValueEnumerable().Contains(liveDataBaseModel.SelectedPID))
						{
							liveDataBaseModel.IsSelected = true;
						}
					}
					catch (Exception)
					{
					}
				}
				foreach (LiveDataBaseModel item in list)
				{
					AllModelsList.Add(item);
				}
				ModelsCollection.Reset(AllModelsList);
				activityFrame.Text = string.Format(format, count, count);
				activityFrame.IsVisible = false;
				UpdateToolbar();
				_scrollTimer?.Start();
			}
			else
			{
				UpdateRequests();
				_ = goBackRequested;
			}
		}
		catch (Exception)
		{
		}
	}

	private List<LiveDataBaseModel> GetFilteredModels()
	{
		if (string.IsNullOrEmpty(_Filter))
		{
			return AllModelsList;
		}
		string[] array = _Filter.Trim().Split(new char[1] { ' ' });
		IEnumerable<LiveDataBaseModel> source = AllModelsList;
		string[] array2 = array;
		foreach (string word in array2)
		{
			source = source.Where((LiveDataBaseModel liveDataBaseModel) => liveDataBaseModel != null && liveDataBaseModel.SelectedPID != null && ((!string.IsNullOrEmpty(liveDataBaseModel.SelectedPID.Name) && liveDataBaseModel.SelectedPID.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(liveDataBaseModel.SelectedPID.ShortName) && liveDataBaseModel.SelectedPID.ShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)));
		}
		return source.ToList();
	}

	private void PerformScrolledAction()
	{
		bool flag = false;
		lock (scrollLock)
		{
			int num = ModelsCollection?.Count ?? 0;
			if (num == 0)
			{
				if (VisibleModels.Count != 0)
				{
					VisibleModels = new List<LiveDataBaseModel>();
					flag = true;
				}
			}
			else
			{
				int num2 = scrolledFirst;
				int num3 = scrolledLast;
				if (num2 == 0 && num3 == 0 && lv != null)
				{
					try
					{
						List<IVisualTreeElement> list = (from visualTreeElement in lv.GetVisualTreeDescendants()
							where visualTreeElement != null && visualTreeElement is Grid grid3 && grid3.Parent == lv
							select visualTreeElement).ToList();
						if (list != null && list.Count > 0)
						{
							Grid grid = (Grid)list[0];
							Grid grid2 = (Grid)list[list.Count - 1];
							LiveDataBaseModel item = (LiveDataBaseModel)grid.BindingContext;
							LiveDataBaseModel item2 = (LiveDataBaseModel)grid2.BindingContext;
							num2 = ModelsCollection.IndexOf(item);
							num3 = ModelsCollection.IndexOf(item2);
						}
					}
					catch
					{
					}
				}
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (num3 < 0)
				{
					num3 = 0;
				}
				if (num2 > num - 1)
				{
					num2 = num - 1;
				}
				if (num3 > num - 1)
				{
					num3 = num - 1;
				}
				if (num3 < num2)
				{
					num3 = num2;
				}
				int num4 = num3 - num2 + 1;
				if (num4 < 0)
				{
					num4 = 0;
				}
				List<LiveDataBaseModel> list2 = new List<LiveDataBaseModel>(num4);
				for (int num5 = num2; num5 <= num3 && num5 >= 0 && num5 < num; num5++)
				{
					LiveDataBaseModel liveDataBaseModel = ModelsCollection[num5];
					if (liveDataBaseModel != null)
					{
						list2.Add(liveDataBaseModel);
					}
				}
				flag = !ArrayHelpers.ListEquals(list2, VisibleModels);
				if (flag)
				{
					VisibleModels = list2;
				}
			}
		}
		if (flag)
		{
			UpdateRequests();
		}
	}

	private void lv_Scrolled(object sender, ItemsViewScrolledEventArgs e)
	{
		int num = ModelsCollection?.Count ?? 0;
		if (num == 0 || e.FirstVisibleItemIndex < 0 || e.LastVisibleItemIndex < 0 || e.FirstVisibleItemIndex > num - 1 || e.LastVisibleItemIndex > num - 1)
		{
			return;
		}
		scrolledFirst = e.FirstVisibleItemIndex;
		scrolledLast = e.LastVisibleItemIndex;
		try
		{
			_scrollTimer?.Stop();
			_scrollTimer?.Start();
		}
		catch
		{
		}
	}

	private void ClearResources()
	{
		if (Interlocked.Exchange(ref _resourcesCleared, 1) != 0)
		{
			return;
		}
		if (AllModelsList != null)
		{
			foreach (LiveDataBaseModel allModels in AllModelsList)
			{
				allModels.Dispose();
			}
		}
		PIDSelectorRequestProducer.Delegate = null;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
		try
		{
			_scrollTimer?.Stop();
			_filterTimer?.Stop();
			_scrollTimer?.Dispose();
			_filterTimer?.Dispose();
		}
		catch
		{
		}
	}

	private void UpdateRequests()
	{
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private void AddRequestsDelegate(List<OBDRequest> requests)
	{
		foreach (LiveDataBaseModel item in new List<LiveDataBaseModel>(VisibleModels))
		{
			IPID iPID = item?.SelectedPID;
			if (iPID != null)
			{
				LiveDataPIDModel.GetRequests(iPID, requests);
			}
		}
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml.cs", 502);
		lv.IsEnabled = false;
		if (sender is Grid { BindingContext: var bindingContext } bindable && bindingContext is LiveDataBaseModel { SelectedPID: not null } model)
		{
			if (SharedSettings.Current.UIAnimations)
			{
				try
				{
					await bindable.ScaleTo(0.95, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(200L));
					await bindable.ScaleTo(1.0, 100u).TimeoutAfter(TimeSpan.FromMilliseconds(200L));
				}
				catch (Exception)
				{
				}
			}
			if (MaxItems == int.MaxValue)
			{
				model.IsSelected = !model.IsSelected;
			}
			else if (model.IsSelected)
			{
				model.IsSelected = false;
			}
			else if (AllModelsList.AsValueEnumerable().Count((LiveDataBaseModel liveDataBaseModel) => liveDataBaseModel.IsSelected) < MaxItems)
			{
				model.IsSelected = true;
			}
		}
		UpdateToolbar();
		lv.IsEnabled = true;
	}

	private async void btnOK_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOK_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorWithLiveData.xaml.cs", 546);
		AllModelsList.AsValueEnumerable().Count((LiveDataBaseModel liveDataBaseModel) => liveDataBaseModel.IsSelected);
		SelectedPIDs = (from liveDataBaseModel in AllModelsList.AsValueEnumerable()
			where liveDataBaseModel.IsSelected
			select liveDataBaseModel.SelectedPID).ToList<ListWhereSelect<LiveDataBaseModel, IPID>, IPID>();
		ClearResources();
		await _navigationResult.CompleteAndGoBackAsync(SelectedPIDs);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
		ClearResources();
		_navigationResult.CompleteDefaultIfPending();
	}

	private void UpdateToolbar()
	{
		if (MaxItems > 0 && MaxItems != int.MaxValue)
		{
			int value = AllModelsList.AsValueEnumerable().Count((LiveDataBaseModel liveDataBaseModel) => liveDataBaseModel.IsSelected);
			string text = $"{value}/{MaxItems}";
			tb_countItem.Text = text;
		}
		else
		{
			string text2 = AllModelsList.AsValueEnumerable().Count((LiveDataBaseModel liveDataBaseModel) => liveDataBaseModel.IsSelected).ToString();
			tb_countItem.Text = text2;
		}
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		MultiPidSelectorWithLiveDataNavigationArgs required = NavigationArgumentReader.GetRequired<MultiPidSelectorWithLiveDataNavigationArgs>(query);
		pids = required.Pids;
		additionalFilter = required.AdditionalFilter;
		preselectedPIDs = required.PreSelectedPids;
		MaxItems = required.MaxItems;
		_navigationResult.Initialize(required.ResultSource);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("lv")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnOK")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		LiveDataListDataTemplateSelector liveDataListDataTemplateSelector = new LiveDataListDataTemplateSelector();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		LegacyCollectionView legacyCollectionView = new LegacyCollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		MultiPidSelectorWithLiveData multiPidSelectorWithLiveData;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(multiPidSelectorWithLiveData = this) ?? new NameScope());
		NameScope.SetNameScope(multiPidSelectorWithLiveData, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)multiPidSelectorWithLiveData);
		if (multiPidSelectorWithLiveData.StyleId == null)
		{
			multiPidSelectorWithLiveData.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("searchBar", (object)customEntry);
		if (customEntry.StyleId == null)
		{
			customEntry.StyleId = "searchBar";
		}
		legacyCollectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lv", (object)legacyCollectionView);
		if (legacyCollectionView.StyleId == null)
		{
			legacyCollectionView.StyleId = "lv";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOK", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnOK";
		}
		page = multiPidSelectorWithLiveData;
		searchBar = customEntry;
		lv = legacyCollectionView;
		this.activityFrame = activityFrame;
		btnOK = settingsButton;
		translateExtension.Text = "pidSelector_SelectPid";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		multiPidSelectorWithLiveData.SetBinding(Page.TitleProperty, binding);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = multiPidSelectorWithLiveData;
		object[] parentValues = array;
		MultiPidSelectorWithLiveData root = multiPidSelectorWithLiveData;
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
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension3 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope56 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope56);
			tapGestureRecognizer.transientNamescope = nameScope56;
			checkBox.transientNamescope = nameScope56;
			label.transientNamescope = nameScope56;
			label2.transientNamescope = nameScope56;
			formattedString.transientNamescope = nameScope56;
			span.transientNamescope = nameScope56;
			span2.transientNamescope = nameScope56;
			span3.transientNamescope = nameScope56;
			label3.transientNamescope = nameScope56;
			formattedString2.transientNamescope = nameScope56;
			span4.transientNamescope = nameScope56;
			span5.transientNamescope = nameScope56;
			grid2.transientNamescope = nameScope56;
			grid3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid3.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid3.GestureRecognizers.Add(tapGestureRecognizer);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "IsSelected";
			bindingExtension3.TypedBinding = new TypedBinding<LiveDataBaseModel, bool>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.IsSelected, true) : default((bool, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "IsSelected")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding = bindingExtension3.TypedBinding;
			checkBox.SetBinding(CheckBox.IsCheckedProperty, typedBinding);
			checkBox.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid3.Children.Add(checkBox);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension13.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length;
			object[] array9 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array9, 2, length);
			array9[0] = label;
			array9[1] = grid3;
			object obj9;
			xamlServiceProvider10.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array9, Label.FontSizeProperty, new NameScope[6] { nameScope56, nameScope56, nameScope56, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(36, 21)));
			object obj10 = staticResourceExtension18.ProvideValue(xamlServiceProvider10);
			label.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "SelectedPID.Name";
			bindingExtension4.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) =>
			{
				object obj17 = P_0;
				if (obj17 != null)
				{
					obj17 = ((LiveDataBaseModel)obj17).SelectedPID;
					if (obj17 != null)
					{
						return (((IPID)obj17).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<LiveDataBaseModel, object>, string>[2]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "SelectedPID"),
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0.SelectedPID, "Name")
			});
			bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
			bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
			bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
			bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
			bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
			bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
			bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
			bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension4.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding2);
			grid3.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension14.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length2;
			object[] array10 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length2);
			array10[0] = label2;
			array10[1] = grid3;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[6] { nameScope56, nameScope56, nameScope56, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 21)));
			object obj12 = staticResourceExtension19.ProvideValue(xamlServiceProvider11);
			label2.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "TextValue";
			bindingExtension5.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "TextValue")
			});
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension5.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension6.Mode = BindingMode.OneWay;
			bindingExtension6.Path = "Units";
			bindingExtension6.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Units")
			});
			bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
			bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
			bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
			bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
			bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
			bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
			bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
			bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
			BindingBase typedBinding4 = bindingExtension6.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding4);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(Grid.ColumnProperty, 1);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension15.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length3;
			object[] array11 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array11, 2, length3);
			array11[0] = label3;
			array11[1] = grid3;
			object obj13;
			xamlServiceProvider12.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[6] { nameScope56, nameScope56, nameScope56, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 21)));
			object obj14 = staticResourceExtension20.ProvideValue(xamlServiceProvider12);
			label3.SetValue(Label.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension7.Mode = BindingMode.OneWay;
			bindingExtension7.Path = "ShowPing";
			bindingExtension7.TypedBinding = new TypedBinding<LiveDataBaseModel, bool>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "ShowPing")
			});
			bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
			bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
			bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
			bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
			bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
			bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
			bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
			bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension7.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension8.Mode = BindingMode.OneWay;
			bindingExtension8.Path = "Ping";
			bindingExtension8.TypedBinding = new TypedBinding<LiveDataBaseModel, long>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Ping, true) : default((long, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Ping")
			});
			bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
			bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
			bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
			bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
			bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
			bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
			bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
			bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
			BindingBase typedBinding6 = bindingExtension8.TypedBinding;
			span4.SetBinding(Span.TextProperty, typedBinding6);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid3.Children.Add(label3);
			grid2.SetValue(Grid.RowProperty, 2);
			grid2.SetValue(Grid.ColumnProperty, 0);
			grid2.SetValue(Grid.ColumnSpanProperty, 2);
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension16.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length4;
			object[] array12 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length4);
			array12[0] = appThemeBindingExtension2;
			array12[1] = grid2;
			array12[2] = grid3;
			object obj15;
			xamlServiceProvider13.Add(typeFromHandle12, obj15 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope56, nameScope56, nameScope56, nameScope56, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 21)));
			object dark2 = staticResourceExtension21.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension17.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length5;
			object[] array13 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array13, 3, length5);
			array13[0] = appThemeBindingExtension2;
			array13[1] = grid2;
			array13[2] = grid3;
			object obj16;
			xamlServiceProvider14.Add(typeFromHandle13, obj16 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope56, nameScope56, nameScope56, nameScope56, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 21)));
			object light2 = staticResourceExtension22.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 21)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider15);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid3.Children.Add(grid2);
			return grid3;
		};
		multiPidSelectorWithLiveData.Resources.Add("mobileLightTemplate", dataTemplate);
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
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = multiPidSelectorWithLiveData;
		object[] parentValues2 = array2;
		MultiPidSelectorWithLiveData root2 = multiPidSelectorWithLiveData;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope54;
			NameScope nameScope3 = _scope55;
			NameScope nameScope4 = _scope56;
			NameScope nameScope5 = _scope57;
			NameScope nameScope6 = _scope58;
			NameScope nameScope7 = _scope59;
			NameScope nameScope8 = _scope60;
			NameScope nameScope9 = _scope61;
			NameScope nameScope10 = _scope62;
			NameScope nameScope11 = _scope63;
			NameScope nameScope12 = _scope64;
			NameScope nameScope13 = _scope65;
			NameScope nameScope14 = _scope66;
			NameScope nameScope15 = _scope67;
			NameScope nameScope16 = _scope68;
			NameScope nameScope17 = _scope69;
			NameScope nameScope18 = _scope70;
			NameScope nameScope19 = _scope71;
			NameScope nameScope20 = _scope72;
			NameScope nameScope21 = _scope73;
			NameScope nameScope22 = _scope74;
			NameScope nameScope23 = _scope75;
			NameScope nameScope24 = _scope76;
			NameScope nameScope25 = _scope77;
			NameScope nameScope26 = _scope78;
			NameScope nameScope27 = _scope79;
			NameScope nameScope28 = _scope80;
			NameScope nameScope29 = _scope81;
			NameScope nameScope30 = _scope82;
			NameScope nameScope31 = _scope83;
			NameScope nameScope32 = _scope84;
			NameScope nameScope33 = _scope85;
			NameScope nameScope34 = _scope86;
			NameScope nameScope35 = _scope87;
			NameScope nameScope36 = _scope88;
			NameScope nameScope37 = _scope89;
			NameScope nameScope38 = _scope90;
			NameScope nameScope39 = _scope91;
			NameScope nameScope40 = _scope92;
			NameScope nameScope41 = _scope93;
			NameScope nameScope42 = _scope94;
			NameScope nameScope43 = _scope95;
			NameScope nameScope44 = _scope96;
			NameScope nameScope45 = _scope97;
			NameScope nameScope46 = _scope98;
			NameScope nameScope47 = _scope99;
			NameScope nameScope48 = _scope100;
			NameScope nameScope49 = _scope101;
			NameScope nameScope50 = _scope102;
			NameScope nameScope51 = _scope103;
			NameScope nameScope52 = _scope104;
			NameScope nameScope53 = _scope105;
			NameScope nameScope54 = _scope106;
			NameScope nameScope55 = _scope107;
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension3 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope56 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope56);
			tapGestureRecognizer.transientNamescope = nameScope56;
			checkBox.transientNamescope = nameScope56;
			label.transientNamescope = nameScope56;
			label2.transientNamescope = nameScope56;
			formattedString.transientNamescope = nameScope56;
			span.transientNamescope = nameScope56;
			span2.transientNamescope = nameScope56;
			span3.transientNamescope = nameScope56;
			label3.transientNamescope = nameScope56;
			formattedString2.transientNamescope = nameScope56;
			span4.transientNamescope = nameScope56;
			span5.transientNamescope = nameScope56;
			grid2.transientNamescope = nameScope56;
			grid3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid3.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root2.TapGestureRecognizer_Tapped;
			grid3.GestureRecognizers.Add(tapGestureRecognizer);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "IsSelected";
			bindingExtension3.TypedBinding = new TypedBinding<LiveDataBaseModel, bool>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.IsSelected, true) : default((bool, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "IsSelected")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding = bindingExtension3.TypedBinding;
			checkBox.SetBinding(CheckBox.IsCheckedProperty, typedBinding);
			checkBox.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid3.Children.Add(checkBox);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 1);
			staticResourceExtension13.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length;
			object[] array9 = new object[(length = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array9, 2, length);
			array9[0] = label;
			array9[1] = grid3;
			object obj9;
			xamlServiceProvider10.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array9, Label.FontSizeProperty, new NameScope[6] { nameScope56, nameScope56, nameScope56, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 21)));
			object obj10 = staticResourceExtension18.ProvideValue(xamlServiceProvider10);
			label.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "SelectedPID.Name";
			bindingExtension4.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) =>
			{
				object obj17 = P_0;
				if (obj17 != null)
				{
					obj17 = ((LiveDataBaseModel)obj17).SelectedPID;
					if (obj17 != null)
					{
						return (((IPID)obj17).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<LiveDataBaseModel, object>, string>[2]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "SelectedPID"),
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0.SelectedPID, "Name")
			});
			bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
			bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
			bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
			bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
			bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
			bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
			bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
			bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension4.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding2);
			grid3.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 2);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension14.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length2;
			object[] array10 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array10, 2, length2);
			array10[0] = label2;
			array10[1] = grid3;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[6] { nameScope56, nameScope56, nameScope56, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 21)));
			object obj12 = staticResourceExtension19.ProvideValue(xamlServiceProvider11);
			label2.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "TextValue";
			bindingExtension5.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "TextValue")
			});
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension5.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension6.Mode = BindingMode.OneWay;
			bindingExtension6.Path = "Units";
			bindingExtension6.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Units")
			});
			bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
			bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
			bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
			bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
			bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
			bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
			bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
			bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
			BindingBase typedBinding4 = bindingExtension6.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding4);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			label3.SetValue(Grid.ColumnProperty, 2);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension15.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length3;
			object[] array11 = new object[(length3 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array11, 2, length3);
			array11[0] = label3;
			array11[1] = grid3;
			object obj13;
			xamlServiceProvider12.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[6] { nameScope56, nameScope56, nameScope56, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
			object obj14 = staticResourceExtension20.ProvideValue(xamlServiceProvider12);
			label3.SetValue(Label.FontSizeProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? ((object)(double)obj14) : obj14);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension7.Mode = BindingMode.OneWay;
			bindingExtension7.Path = "ShowPing";
			bindingExtension7.TypedBinding = new TypedBinding<LiveDataBaseModel, bool>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "ShowPing")
			});
			bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
			bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
			bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
			bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
			bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
			bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
			bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
			bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension7.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension8.Mode = BindingMode.OneWay;
			bindingExtension8.Path = "Ping";
			bindingExtension8.TypedBinding = new TypedBinding<LiveDataBaseModel, long>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Ping, true) : default((long, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Ping")
			});
			bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
			bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
			bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
			bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
			bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
			bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
			bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
			bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
			BindingBase typedBinding6 = bindingExtension8.TypedBinding;
			span4.SetBinding(Span.TextProperty, typedBinding6);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid3.Children.Add(label3);
			grid2.SetValue(Grid.RowProperty, 2);
			grid2.SetValue(Grid.ColumnProperty, 0);
			grid2.SetValue(Grid.ColumnSpanProperty, 3);
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension16.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length4;
			object[] array12 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array12, 3, length4);
			array12[0] = appThemeBindingExtension2;
			array12[1] = grid2;
			array12[2] = grid3;
			object obj15;
			xamlServiceProvider13.Add(typeFromHandle12, obj15 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope56, nameScope56, nameScope56, nameScope56, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(145, 21)));
			object dark2 = staticResourceExtension21.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension17.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length5;
			object[] array13 = new object[(length5 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array13, 3, length5);
			array13[0] = appThemeBindingExtension2;
			array13[1] = grid2;
			array13[2] = grid3;
			object obj16;
			xamlServiceProvider14.Add(typeFromHandle13, obj16 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope56, nameScope56, nameScope56, nameScope56, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(145, 21)));
			object light2 = staticResourceExtension22.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(145, 21)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider15);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid3.Children.Add(grid2);
			return grid3;
		};
		multiPidSelectorWithLiveData.Resources.Add("tabletLightTemplate", dataTemplate2);
		staticResourceExtension.Key = "mobileLightTemplate";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "mobileLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = liveDataListDataTemplateSelector;
		array3[1] = multiPidSelectorWithLiveData;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("MobileTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, multiPidSelectorWithLiveData));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 13)));
		object mobileTemplate = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		liveDataListDataTemplateSelector.MobileTemplate = (DataTemplate)mobileTemplate;
		staticResourceExtension2.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = liveDataListDataTemplateSelector;
		array4[1] = multiPidSelectorWithLiveData;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array4, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("TabletTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, multiPidSelectorWithLiveData));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(155, 13)));
		object tabletTemplate = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		liveDataListDataTemplateSelector.TabletTemplate = (DataTemplate)tabletTemplate;
		multiPidSelectorWithLiveData.Resources.Add("LightTemplateSelector", liveDataListDataTemplateSelector);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		staticResourceExtension3.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = customEntry;
		array5[1] = grid;
		array5[2] = multiPidSelectorWithLiveData;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, multiPidSelectorWithLiveData));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(164, 13)));
		object obj4 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
		customEntry.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Filter";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(MultiPidSelectorWithLiveData).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		customEntry.SetBinding(Entry.TextProperty, binding2);
		grid.Children.Add(customEntry);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		legacyCollectionView.SetValue(View.MarginProperty, new Thickness(3.0, 0.0));
		legacyCollectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		staticResourceExtension4.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = legacyCollectionView;
		array6[2] = grid;
		array6[3] = multiPidSelectorWithLiveData;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, multiPidSelectorWithLiveData));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(172, 13)));
		object light = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		staticResourceExtension5.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = appThemeBindingExtension;
		array7[1] = legacyCollectionView;
		array7[2] = grid;
		array7[3] = multiPidSelectorWithLiveData;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, multiPidSelectorWithLiveData));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(172, 13)));
		object dark = staticResourceExtension11.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(legacyCollectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(172, 13)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
		legacyCollectionView.SetBinding(ItemsView.ItemTemplateProperty, binding3);
		bindingExtension2.Path = "ModelsCollection";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider8.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver2, typeof(MultiPidSelectorWithLiveData).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
		legacyCollectionView.SetBinding(ItemsView.ItemsSourceProperty, binding4);
		legacyCollectionView.SetValue(ItemsView.ItemsUpdatingScrollModeProperty, ItemsUpdatingScrollMode.KeepItemsInView);
		legacyCollectionView.Scrolled += multiPidSelectorWithLiveData.lv_Scrolled;
		legacyCollectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		grid.Children.Add(legacyCollectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		grid.Children.Add(activityFrame);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension6.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = settingsButton;
		array8[1] = grid;
		array8[2] = multiPidSelectorWithLiveData;
		object obj7;
		xamlServiceProvider9.Add(typeFromHandle8, obj7 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, multiPidSelectorWithLiveData));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 13)));
		object obj8 = staticResourceExtension12.ProvideValue(xamlServiceProvider9);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		settingsButton.Tapped += multiPidSelectorWithLiveData.btnOK_Clicked;
		grid.Children.Add(settingsButton);
		multiPidSelectorWithLiveData.SetValue(ContentPage.ContentProperty, grid);
	}
}
