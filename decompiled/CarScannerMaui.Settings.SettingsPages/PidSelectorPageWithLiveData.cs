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

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\Selectors\\PidSelectorPageWithLiveData.xaml")]
public class PidSelectorPageWithLiveData : AutoAdjustableContentPage, IQueryAttributable
{
	private readonly NavigationResultController<IPID> _navigationResult = new NavigationResultController<IPID>();

	private int _resourcesCleared;

	private IEnumerable<PID> pids;

	private Func<PID, bool> additionalFilter;

	private bool wasLoaded;

	private bool loadStarted;

	private IPID PreselectedPID;

	private bool _firstScrolled;

	private object scrollLock = new object();

	private int scrolledFirst;

	private int scrolledLast;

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
				_filterTimer.Stop();
				_filterTimer.Start();
			}
			catch
			{
			}
		}
	}

	public IPID SelectedPID { get; private set; }

	public PidSelectorPageWithLiveData()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorPageWithLiveData.xaml.cs", 42);
		_scrollTimer = new System.Timers.Timer(750.0);
		_scrollTimer.Elapsed += _scrollTimer_Elapsed;
		_scrollTimer.AutoReset = false;
		_filterTimer = new System.Timers.Timer(750.0);
		_filterTimer.Elapsed += _filterTimer_Elapsed;
		_filterTimer.AutoReset = false;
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorPageWithLiveData.xaml.cs", 77);
			BindingContext = this;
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
			PIDSelectorRequestProducer.Delegate = AddRequestsDelegate;
			Disappearing += PidSelectorPageWithLiveData_Disappearing;
			ToolbarItems.Add(new ToolbarItem("", "toolbar_filter.png", () =>
			{
				searchBar.IsVisible = !searchBar.IsVisible;
			}));
			lv.Scrolled -= lv_Scrolled;
			lv.Scrolled += lv_Scrolled;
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

	private void PidSelectorPageWithLiveData_Disappearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("PidSelectorPageWithLiveData_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorPageWithLiveData.xaml.cs", 132);
		try
		{
			_filterTimer?.Stop();
			_scrollTimer?.Stop();
		}
		catch
		{
		}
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
			LiveDataBaseModel liveDataBaseModel = null;
			if (PreselectedPID != null)
			{
				liveDataBaseModel = filteredModels.FirstOrDefault((LiveDataBaseModel liveDataBaseModel2) => liveDataBaseModel2.SelectedPID == PreselectedPID);
			}
			if (liveDataBaseModel == null)
			{
				liveDataBaseModel = filteredModels.FirstOrDefault();
			}
			lv.ScrollTo(liveDataBaseModel, null, ScrollToPosition.Center, animate: false);
			try
			{
				_scrollTimer.Stop();
				_scrollTimer.Start();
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
		LifecycleLogger.LogFire("InitializeModels", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorPageWithLiveData.xaml.cs", 202);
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
				LiveDataBaseModel liveDataBaseModel2 = null;
				if (PreselectedPID != null)
				{
					liveDataBaseModel2 = ModelsCollection.FirstOrDefault((LiveDataBaseModel liveDataBaseModel3) => liveDataBaseModel3.SelectedPID == PreselectedPID);
					if (liveDataBaseModel2 != null)
					{
						lv.ScrollTo(liveDataBaseModel2, null, ScrollToPosition.MakeVisible, animate: false);
					}
				}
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
		try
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
		catch (Exception)
		{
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
			_scrollTimer.Stop();
			_scrollTimer.Start();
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

	protected override bool OnBackButtonPressed()
	{
		ClearResources();
		return base.OnBackButtonPressed();
	}

	private void UpdateRequests()
	{
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private void AddRequestsDelegate(List<OBDRequest> requests)
	{
		if (VisibleModels == null)
		{
			return;
		}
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
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorPageWithLiveData.xaml.cs", 493);
		lv.IsEnabled = false;
		if (sender is Grid { BindingContext: var bindingContext } bindable && bindingContext is LiveDataBaseModel { SelectedPID: not null } model)
		{
			try
			{
				_scrollTimer?.Stop();
				_filterTimer?.Stop();
			}
			catch
			{
			}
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
			IPID result = (SelectedPID = model.SelectedPID);
			ClearResources();
			await _navigationResult.CompleteAndGoBackAsync(result);
		}
		lv.IsEnabled = true;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		PidSelectorPageWithLiveDataNavigationArgs required = NavigationArgumentReader.GetRequired<PidSelectorPageWithLiveDataNavigationArgs>(query);
		pids = required.Pids;
		additionalFilter = required.AdditionalFilter;
		PreselectedPID = required.PreSelectedPid;
		_navigationResult.Initialize(required.ResultSource);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
		ClearResources();
		_navigationResult.CompleteDefaultIfPending();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("lv")]
	[MemberNotNull("activityFrame")]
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
		Grid grid = new Grid();
		PidSelectorPageWithLiveData pidSelectorPageWithLiveData;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(pidSelectorPageWithLiveData = this) ?? new NameScope());
		NameScope.SetNameScope(pidSelectorPageWithLiveData, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)pidSelectorPageWithLiveData);
		if (pidSelectorPageWithLiveData.StyleId == null)
		{
			pidSelectorPageWithLiveData.StyleId = "page";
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
		page = pidSelectorPageWithLiveData;
		searchBar = customEntry;
		lv = legacyCollectionView;
		this.activityFrame = activityFrame;
		translateExtension.Text = "pidSelector_SelectPid";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		pidSelectorPageWithLiveData.SetBinding(Page.TitleProperty, binding);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = pidSelectorPageWithLiveData;
		object[] parentValues = array;
		PidSelectorPageWithLiveData root = pidSelectorPageWithLiveData;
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
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope48 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope48);
			tapGestureRecognizer.transientNamescope = nameScope48;
			label.transientNamescope = nameScope48;
			label2.transientNamescope = nameScope48;
			formattedString.transientNamescope = nameScope48;
			span.transientNamescope = nameScope48;
			span2.transientNamescope = nameScope48;
			span3.transientNamescope = nameScope48;
			label3.transientNamescope = nameScope48;
			formattedString2.transientNamescope = nameScope48;
			span4.transientNamescope = nameScope48;
			span5.transientNamescope = nameScope48;
			grid2.transientNamescope = nameScope48;
			grid3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid3.GestureRecognizers.Add(tapGestureRecognizer);
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid3.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid3.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid3.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			label.SetValue(Grid.RowProperty, 0);
			staticResourceExtension11.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array8 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array8, 2, length);
			array8[0] = label;
			array8[1] = grid3;
			object obj7;
			xamlServiceProvider9.Add(typeFromHandle8, obj7 = new SimpleValueTargetProvider(array8, Label.FontSizeProperty, new NameScope[6] { nameScope48, nameScope48, nameScope48, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 21)));
			object obj8 = staticResourceExtension16.ProvideValue(xamlServiceProvider9);
			label.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "SelectedPID.Name";
			bindingExtension3.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) =>
			{
				object obj15 = P_0;
				if (obj15 != null)
				{
					obj15 = ((LiveDataBaseModel)obj15).SelectedPID;
					if (obj15 != null)
					{
						return (((IPID)obj15).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<LiveDataBaseModel, object>, string>[2]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "SelectedPID"),
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0.SelectedPID, "Name")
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
			label.SetBinding(Label.TextProperty, typedBinding);
			grid3.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension12.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array9 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array9, 2, length2);
			array9[0] = label2;
			array9[1] = grid3;
			object obj9;
			xamlServiceProvider10.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array9, Label.FontSizeProperty, new NameScope[6] { nameScope48, nameScope48, nameScope48, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 21)));
			object obj10 = staticResourceExtension17.ProvideValue(xamlServiceProvider10);
			label2.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "TextValue";
			bindingExtension4.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "TextValue")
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
			span.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "Units";
			bindingExtension5.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Units")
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
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension13.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array10 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length3);
			array10[0] = label3;
			array10[1] = grid3;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[6] { nameScope48, nameScope48, nameScope48, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 21)));
			object obj12 = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
			label3.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension6.Mode = BindingMode.OneWay;
			bindingExtension6.Path = "ShowPing";
			bindingExtension6.TypedBinding = new TypedBinding<LiveDataBaseModel, bool>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "ShowPing")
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
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension7.Mode = BindingMode.OneWay;
			bindingExtension7.Path = "Ping";
			bindingExtension7.TypedBinding = new TypedBinding<LiveDataBaseModel, long>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Ping, true) : default((long, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Ping")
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
			span4.SetBinding(Span.TextProperty, typedBinding5);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid3.Children.Add(label3);
			grid2.SetValue(Grid.RowProperty, 2);
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension14.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array11 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length4);
			array11[0] = appThemeBindingExtension2;
			array11[1] = grid2;
			array11[2] = grid3;
			object obj13;
			xamlServiceProvider12.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope48, nameScope48, nameScope48, nameScope48, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 21)));
			object dark2 = staticResourceExtension19.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension15.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array12 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length5);
			array12[0] = appThemeBindingExtension2;
			array12[1] = grid2;
			array12[2] = grid3;
			object obj14;
			xamlServiceProvider13.Add(typeFromHandle12, obj14 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope48, nameScope48, nameScope48, nameScope48, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 21)));
			object light2 = staticResourceExtension20.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 21)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider14);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid3.Children.Add(grid2);
			return grid3;
		};
		pidSelectorPageWithLiveData.Resources.Add("mobileLightTemplate", dataTemplate);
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
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = pidSelectorPageWithLiveData;
		object[] parentValues2 = array2;
		PidSelectorPageWithLiveData root2 = pidSelectorPageWithLiveData;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope46;
			NameScope nameScope3 = _scope47;
			NameScope nameScope4 = _scope48;
			NameScope nameScope5 = _scope49;
			NameScope nameScope6 = _scope50;
			NameScope nameScope7 = _scope51;
			NameScope nameScope8 = _scope52;
			NameScope nameScope9 = _scope53;
			NameScope nameScope10 = _scope54;
			NameScope nameScope11 = _scope55;
			NameScope nameScope12 = _scope56;
			NameScope nameScope13 = _scope57;
			NameScope nameScope14 = _scope58;
			NameScope nameScope15 = _scope59;
			NameScope nameScope16 = _scope60;
			NameScope nameScope17 = _scope61;
			NameScope nameScope18 = _scope62;
			NameScope nameScope19 = _scope63;
			NameScope nameScope20 = _scope64;
			NameScope nameScope21 = _scope65;
			NameScope nameScope22 = _scope66;
			NameScope nameScope23 = _scope67;
			NameScope nameScope24 = _scope68;
			NameScope nameScope25 = _scope69;
			NameScope nameScope26 = _scope70;
			NameScope nameScope27 = _scope71;
			NameScope nameScope28 = _scope72;
			NameScope nameScope29 = _scope73;
			NameScope nameScope30 = _scope74;
			NameScope nameScope31 = _scope75;
			NameScope nameScope32 = _scope76;
			NameScope nameScope33 = _scope77;
			NameScope nameScope34 = _scope78;
			NameScope nameScope35 = _scope79;
			NameScope nameScope36 = _scope80;
			NameScope nameScope37 = _scope81;
			NameScope nameScope38 = _scope82;
			NameScope nameScope39 = _scope83;
			NameScope nameScope40 = _scope84;
			NameScope nameScope41 = _scope85;
			NameScope nameScope42 = _scope86;
			NameScope nameScope43 = _scope87;
			NameScope nameScope44 = _scope88;
			NameScope nameScope45 = _scope89;
			NameScope nameScope46 = _scope90;
			NameScope nameScope47 = _scope91;
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope48 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope48);
			tapGestureRecognizer.transientNamescope = nameScope48;
			label.transientNamescope = nameScope48;
			label2.transientNamescope = nameScope48;
			formattedString.transientNamescope = nameScope48;
			span.transientNamescope = nameScope48;
			span2.transientNamescope = nameScope48;
			span3.transientNamescope = nameScope48;
			label3.transientNamescope = nameScope48;
			formattedString2.transientNamescope = nameScope48;
			span4.transientNamescope = nameScope48;
			span5.transientNamescope = nameScope48;
			grid2.transientNamescope = nameScope48;
			grid3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root2.TapGestureRecognizer_Tapped;
			grid3.GestureRecognizers.Add(tapGestureRecognizer);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 0);
			staticResourceExtension11.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array8 = new object[(length = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array8, 2, length);
			array8[0] = label;
			array8[1] = grid3;
			object obj7;
			xamlServiceProvider9.Add(typeFromHandle8, obj7 = new SimpleValueTargetProvider(array8, Label.FontSizeProperty, new NameScope[6] { nameScope48, nameScope48, nameScope48, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 21)));
			object obj8 = staticResourceExtension16.ProvideValue(xamlServiceProvider9);
			label.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "SelectedPID.Name";
			bindingExtension3.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) =>
			{
				object obj15 = P_0;
				if (obj15 != null)
				{
					obj15 = ((LiveDataBaseModel)obj15).SelectedPID;
					if (obj15 != null)
					{
						return (((IPID)obj15).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<LiveDataBaseModel, object>, string>[2]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "SelectedPID"),
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0.SelectedPID, "Name")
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
			label.SetBinding(Label.TextProperty, typedBinding);
			grid3.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension12.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array9 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array9, 2, length2);
			array9[0] = label2;
			array9[1] = grid3;
			object obj9;
			xamlServiceProvider10.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array9, Label.FontSizeProperty, new NameScope[6] { nameScope48, nameScope48, nameScope48, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 21)));
			object obj10 = staticResourceExtension17.ProvideValue(xamlServiceProvider10);
			label2.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "TextValue";
			bindingExtension4.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.TextValue, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "TextValue")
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
			span.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, " ");
			formattedString.Spans.Add(span2);
			bindingExtension5.Mode = BindingMode.OneWay;
			bindingExtension5.Path = "Units";
			bindingExtension5.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Units, true) : default((string, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Units")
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
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid3.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			label3.SetValue(Grid.ColumnProperty, 1);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension13.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array10 = new object[(length3 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array10, 2, length3);
			array10[0] = label3;
			array10[1] = grid3;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, Label.FontSizeProperty, new NameScope[6] { nameScope48, nameScope48, nameScope48, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 21)));
			object obj12 = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
			label3.SetValue(Label.FontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
			label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
			label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
			bindingExtension6.Mode = BindingMode.OneWay;
			bindingExtension6.Path = "ShowPing";
			bindingExtension6.TypedBinding = new TypedBinding<LiveDataBaseModel, bool>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "ShowPing")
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
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
			label3.SetValue(Label.TextColorProperty, Colors.Red);
			label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Start);
			bindingExtension7.Mode = BindingMode.OneWay;
			bindingExtension7.Path = "Ping";
			bindingExtension7.TypedBinding = new TypedBinding<LiveDataBaseModel, long>((LiveDataBaseModel P_0) => (P_0 != null) ? (P_0.Ping, true) : default((long, bool)), null, new Tuple<Func<LiveDataBaseModel, object>, string>[1]
			{
				new Tuple<Func<LiveDataBaseModel, object>, string>((LiveDataBaseModel P_0) => P_0, "Ping")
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
			span4.SetBinding(Span.TextProperty, typedBinding5);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid3.Children.Add(label3);
			grid2.SetValue(Grid.RowProperty, 2);
			grid2.SetValue(Grid.ColumnProperty, 0);
			grid2.SetValue(Grid.ColumnSpanProperty, 2);
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension14.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array11 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array11, 3, length4);
			array11[0] = appThemeBindingExtension2;
			array11[1] = grid2;
			array11[2] = grid3;
			object obj13;
			xamlServiceProvider12.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope48, nameScope48, nameScope48, nameScope48, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 21)));
			object dark2 = staticResourceExtension19.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension15.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array12 = new object[(length5 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array12, 3, length5);
			array12[0] = appThemeBindingExtension2;
			array12[1] = grid2;
			array12[2] = grid3;
			object obj14;
			xamlServiceProvider13.Add(typeFromHandle12, obj14 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope48, nameScope48, nameScope48, nameScope48, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj14);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj14);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 21)));
			object light2 = staticResourceExtension20.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 21)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider14);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid3.Children.Add(grid2);
			return grid3;
		};
		pidSelectorPageWithLiveData.Resources.Add("tabletLightTemplate", dataTemplate2);
		staticResourceExtension.Key = "mobileLightTemplate";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "mobileLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = liveDataListDataTemplateSelector;
		array3[1] = pidSelectorPageWithLiveData;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("MobileTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, pidSelectorPageWithLiveData));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 13)));
		object mobileTemplate = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		liveDataListDataTemplateSelector.MobileTemplate = (DataTemplate)mobileTemplate;
		staticResourceExtension2.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = liveDataListDataTemplateSelector;
		array4[1] = pidSelectorPageWithLiveData;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array4, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("TabletTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, pidSelectorPageWithLiveData));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(133, 13)));
		object tabletTemplate = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		liveDataListDataTemplateSelector.TabletTemplate = (DataTemplate)tabletTemplate;
		pidSelectorPageWithLiveData.Resources.Add("LightTemplateSelector", liveDataListDataTemplateSelector);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		staticResourceExtension3.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = customEntry;
		array5[1] = grid;
		array5[2] = pidSelectorPageWithLiveData;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, pidSelectorPageWithLiveData));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(142, 13)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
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
		xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(PidSelectorPageWithLiveData).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		customEntry.SetBinding(Entry.TextProperty, binding2);
		grid.Children.Add(customEntry);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		legacyCollectionView.SetValue(View.MarginProperty, new Thickness(3.0, 0.0));
		legacyCollectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		staticResourceExtension4.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = legacyCollectionView;
		array6[2] = grid;
		array6[3] = pidSelectorPageWithLiveData;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pidSelectorPageWithLiveData));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		object light = staticResourceExtension9.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		staticResourceExtension5.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = appThemeBindingExtension;
		array7[1] = legacyCollectionView;
		array7[2] = grid;
		array7[3] = pidSelectorPageWithLiveData;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pidSelectorPageWithLiveData));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(legacyCollectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(150, 13)));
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
		xamlServiceProvider8.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver2, typeof(PidSelectorPageWithLiveData).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
		legacyCollectionView.SetBinding(ItemsView.ItemsSourceProperty, binding4);
		legacyCollectionView.SetValue(ItemsView.ItemsUpdatingScrollModeProperty, ItemsUpdatingScrollMode.KeepItemsInView);
		legacyCollectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		grid.Children.Add(legacyCollectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		grid.Children.Add(activityFrame);
		pidSelectorPageWithLiveData.SetValue(ContentPage.ContentProperty, grid);
	}
}
