using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using CommunityToolkit.Maui.Core.Platform;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\AllSensorsPage.xaml")]
public class AllSensorsPage : AutoAdjustableContentPage
{
	private List<LiveDataBaseModel> AllModelsList = new List<LiveDataBaseModel>();

	private List<LiveDataBaseModel> VisibleModels = new List<LiveDataBaseModel>();

	private Timer _scrollTimer;

	private Timer _filterTimer;

	private object scrollLock = new object();

	private bool firstScrolled;

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private string _Filter = "";

	private volatile bool goBackRequested;

	private bool _UpdateOnlyVisible = true;

	private int scrolledFirst;

	private int scrolledLast;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout filterPanel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CheckBoxWithLabel cbUpdateVisible;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LegacyCollectionView lv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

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

	public bool UpdateOnlyVisible
	{
		get
		{
			return _UpdateOnlyVisible;
		}
		set
		{
			if (_UpdateOnlyVisible != value)
			{
				_UpdateOnlyVisible = value;
				SharedSettings.Current.LiveDataListPageUpdateOnlyVisible = value;
				OnPropertyChanged("UpdateOnlyVisible");
				cbUpdateVisible.IsEnabled = false;
				UpdateRequests();
				cbUpdateVisible.IsEnabled = true;
			}
		}
	}

	public AllSensorsPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 31);
		_UpdateOnlyVisible = SharedSettings.Current.LiveDataListPageUpdateOnlyVisible;
		_scrollTimer = new Timer(300.0);
		_scrollTimer.Elapsed += _scrollTimer_Elapsed;
		_scrollTimer.AutoReset = false;
		_filterTimer = new Timer(700.0);
		_filterTimer.Elapsed += _filterTimer_Elapsed;
		_filterTimer.AutoReset = false;
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnAllSensors");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 60);
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 62);
			InitializeComponent();
			ToolbarItems.Add(new ToolbarItem("", "toolbar_filter.png", () =>
			{
				filterPanel.IsVisible = !filterPanel.IsVisible;
			}));
			if (!App.OBDSimulator.IsActive)
			{
				ToolbarItems.Add(new ToolbarItem("", "toolbar_export.png", () =>
				{
					ExportSnapshotAsText();
				}));
			}
			if (SharedSettings.Current.AdsProductPurchased)
			{
				ad.IsVisible = false;
			}
			else
			{
				ad.IsVisible = true;
			}
			BindingContext = this;
			Disappearing += AllSensorsPage_Disappearing;
			Appearing += AllSensorsPage_Appearing;
			lv.Scrolled -= lv_Scrolled;
			lv.Scrolled += lv_Scrolled;
			wasLoaded = true;
		}
		LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 91);
		base.OnNavigatedTo(args);
		LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 93);
		if (wasLoaded)
		{
			OnNavigatedToContinuationAsync();
		}
	}

	private async void OnNavigatedToContinuationAsync()
	{
		if (!SharedSettings.Current.InfoShowed_AllSensors)
		{
			SharedSettings.Current.InfoShowed_AllSensors = true;
		}
		InitializeModels();
		await Task.Delay(1000);
		if (scrolledFirst == 0 && scrolledLast == 0)
		{
			lv.ScrollTo(0);
		}
		try
		{
			_scrollTimer?.Start();
		}
		catch
		{
		}
	}

	private void AllSensorsPage_Appearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("AllSensorsPage_Appearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 142);
		lv.Scrolled -= lv_Scrolled;
		lv.Scrolled += lv_Scrolled;
		LifecycleLogger.LogFire("AllSensorsPage_Appearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 146);
	}

	private void AllSensorsPage_Disappearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("AllSensorsPage_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 153);
		try
		{
			_filterTimer?.Stop();
			_scrollTimer?.Stop();
			if (lv != null)
			{
				lv.Scrolled -= lv_Scrolled;
			}
		}
		catch
		{
		}
		LifecycleLogger.LogFire("AllSensorsPage_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 162);
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 169);
		MainAppRequestProducer.Delegate = null;
		foreach (LiveDataBaseModel allModels in AllModelsList)
		{
			allModels.Unsubscribe();
		}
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
		return base.OnBackButtonPressed();
	}

	private void _filterTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			List<LiveDataBaseModel> filteredModels = GetFilteredModels();
			ModelsCollection.Reset(filteredModels);
			scrolledFirst = 0;
			scrolledLast = Math.Max(0, filteredModels.Count - 1);
			if (!UpdateOnlyVisible)
			{
				UpdateRequests();
			}
			else
			{
				if (filteredModels.Count != 0)
				{
					UpdateRequests();
					lv.ScrollTo(filteredModels.FirstOrDefault(), null, ScrollToPosition.Center, animate: false);
					try
					{
						_scrollTimer?.Stop();
						_scrollTimer?.Start();
						return;
					}
					catch
					{
						return;
					}
				}
				VisibleModels.Clear();
				UpdateRequests();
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
		try
		{
			if (AllModelsList.Count == 0)
			{
				string format = Translate.GetString("AllSensors_LoadingSensorsList");
				int num = LiveDataPIDModel.PIDCollection.Count - 1;
				List<LiveDataBaseModel> list = new List<LiveDataBaseModel>(num);
				activityFrame.Text = string.Format(format, 0, num);
				new List<OBDRequest>(num);
				for (int num2 = 0; num2 < num; num2++)
				{
					if (goBackRequested)
					{
						return;
					}
					try
					{
						LiveDataBaseModel liveDataBaseModel = new LiveDataBaseModel();
						list.Add(liveDataBaseModel);
						liveDataBaseModel.SelectedPID = LiveDataPIDModel.PIDCollection[num2 + 1];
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
				activityFrame.Text = string.Format(format, num, num);
				if (!UpdateOnlyVisible)
				{
					UpdateRequests();
				}
				activityFrame.IsVisible = false;
				return;
			}
			foreach (LiveDataBaseModel allModels in AllModelsList)
			{
				allModels.Subscribe();
			}
			UpdateRequests();
			_ = goBackRequested;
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
		lock (scrollLock)
		{
			int num = ModelsCollection?.Count ?? 0;
			if (num == 0)
			{
				if (VisibleModels.Count != 0)
				{
					VisibleModels = new List<LiveDataBaseModel>();
				}
			}
			else
			{
				int num2 = scrolledFirst;
				int num3 = scrolledLast;
				if (num2 == 0 && num3 == 0 && !firstScrolled && UpdateOnlyVisible && lv != null)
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
				VisibleModels = list2;
			}
		}
		if (UpdateOnlyVisible)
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
		if (scrolledFirst != scrolledLast)
		{
			firstScrolled = true;
		}
		try
		{
			_scrollTimer?.Stop();
			_scrollTimer?.Start();
		}
		catch
		{
		}
	}

	private void UpdateRequests()
	{
		MainAppRequestProducer.Delegate = AddRequestsDelegate;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\AllSensorsPage.xaml.cs", 513);
		lv.IsEnabled = false;
		if (sender is Grid { BindingContext: var bindingContext } bindable && bindingContext is LiveDataBaseModel model)
		{
			if (SharedSettings.Current.UIAnimations)
			{
				await bindable.ScaleTo(0.95, 100u);
				await bindable.ScaleTo(1.0, 100u);
			}
			if (model.SelectedPID != null)
			{
				if (model.IsAction)
				{
					model.Action?.Execute(null);
				}
				else
				{
					_scrollTimer?.Stop();
					_filterTimer?.Stop();
					_ = model.SelectedPID;
					foreach (LiveDataBaseModel allModels in AllModelsList)
					{
						allModels.Unsubscribe();
					}
					await AppNavigation.GoToAsync(AppRoutes.MainPages.LiveDataChartPage, new LiveDataChartPageNavigationArgs(model.SelectedPID));
				}
			}
		}
		lv.IsEnabled = true;
	}

	private void searchBar_Completed(object sender, EventArgs e)
	{
		if (sender is ITextInput textInput)
		{
			textInput.HideKeyboardAsync();
		}
	}

	private void Grid_Loaded(object sender, EventArgs e)
	{
		if (sender is BindableObject { BindingContext: LiveDataBaseModel bindingContext } && !firstScrolled)
		{
			VisibleModels.Add(bindingContext);
		}
	}

	private void AddRequestsDelegate(List<OBDRequest> requests)
	{
		foreach (LiveDataBaseModel item in UpdateOnlyVisible ? new List<LiveDataBaseModel>(VisibleModels) : AllModelsList)
		{
			IPID iPID = item?.SelectedPID;
			if (iPID != null)
			{
				LiveDataPIDModel.GetRequests(iPID, requests);
			}
		}
	}

	private async void ExportSnapshotAsText()
	{
		try
		{
			List<LiveDataBaseModel> list = ((!UpdateOnlyVisible) ? AllModelsList : new List<LiveDataBaseModel>(VisibleModels));
			StringBuilder stringBuilder = new StringBuilder(12 + list.Count * 4);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 4, stringBuilder2);
			handler.AppendFormatted(App.AppTitle);
			handler.AppendLiteral("\r\n");
			handler.AppendFormatted(Title);
			handler.AppendLiteral(" ");
			handler.AppendFormatted(DateTime.Now);
			handler.AppendLiteral("\r\n");
			handler.AppendFormatted(Translate.GetString("settingsInterface_AllSensors_UpdateOnlyVisible"));
			handler.AppendLiteral("=");
			stringBuilder2.Append(ref handler);
			if (UpdateOnlyVisible)
			{
				stringBuilder.Append(Translate.GetString("common_Yes"));
			}
			else
			{
				stringBuilder.Append(Translate.GetString("common_No"));
			}
			if (App.OBDReader.CarInfoModel != null && App.OBDReader.CarInfoModel.IsVINAvailable && string.IsNullOrEmpty(App.OBDReader.CarInfoModel.VIN))
			{
				stringBuilder.Append(Translate.GetString("\r\nVIN: "));
				stringBuilder.Append(App.OBDReader.CarInfoModel.VIN);
			}
			stringBuilder.Append("\r\n");
			stringBuilder.Append(Translate.GetString("main_SelectedConnectionProfile"));
			stringBuilder.Append(SharedSettings.Current.SelectedBrand);
			stringBuilder.Append(" ");
			stringBuilder.Append(SharedSettings.Current.SelectedProfileV2Name);
			foreach (LiveDataBaseModel item in list)
			{
				stringBuilder.Append("\r\n");
				stringBuilder.Append(item.Name);
				stringBuilder.Append(": ");
				stringBuilder.Append(item.TextValueWithUnits);
			}
			await Share.RequestAsync(stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("filterPanel")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("cbUpdateVisible")]
	[MemberNotNull("lv")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		LiveDataListDataTemplateSelector liveDataListDataTemplateSelector = new LiveDataListDataTemplateSelector();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		CheckBoxWithLabel checkBoxWithLabel = new CheckBoxWithLabel();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		Grid grid = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		LegacyCollectionView legacyCollectionView = new LegacyCollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid2 = new Grid();
		AllSensorsPage allSensorsPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(allSensorsPage = this) ?? new NameScope());
		NameScope.SetNameScope(allSensorsPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)allSensorsPage);
		if (allSensorsPage.StyleId == null)
		{
			allSensorsPage.StyleId = "page";
		}
		grid2.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("filterPanel", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "filterPanel";
		}
		customEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("searchBar", (object)customEntry);
		if (customEntry.StyleId == null)
		{
			customEntry.StyleId = "searchBar";
		}
		checkBoxWithLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cbUpdateVisible", (object)checkBoxWithLabel);
		if (checkBoxWithLabel.StyleId == null)
		{
			checkBoxWithLabel.StyleId = "cbUpdateVisible";
		}
		grid.transientNamescope = nameScope;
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
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		page = allSensorsPage;
		filterPanel = verticalStackLayout;
		searchBar = customEntry;
		cbUpdateVisible = checkBoxWithLabel;
		lv = legacyCollectionView;
		this.activityFrame = activityFrame;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnAllSensors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		allSensorsPage.SetBinding(Page.TitleProperty, binding);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = allSensorsPage;
		object[] parentValues = array;
		AllSensorsPage root = allSensorsPage;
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
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			RowDefinition rowDefinition = new RowDefinition();
			RowDefinition rowDefinition2 = new RowDefinition();
			RowDefinition rowDefinition3 = new RowDefinition();
			StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			Grid grid4 = new Grid();
			NameScope nameScope99 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope99);
			tapGestureRecognizer.transientNamescope = nameScope99;
			label.transientNamescope = nameScope99;
			label2.transientNamescope = nameScope99;
			formattedString.transientNamescope = nameScope99;
			span.transientNamescope = nameScope99;
			span2.transientNamescope = nameScope99;
			span3.transientNamescope = nameScope99;
			label3.transientNamescope = nameScope99;
			formattedString2.transientNamescope = nameScope99;
			span4.transientNamescope = nameScope99;
			span5.transientNamescope = nameScope99;
			grid3.transientNamescope = nameScope99;
			grid4.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			grid4.Loaded += root.Grid_Loaded;
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid4.GestureRecognizers.Add(tapGestureRecognizer);
			rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid4.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
			rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid4.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
			rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
			((DefinitionCollection<RowDefinition>)grid4.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
			label.SetValue(Grid.RowProperty, 0);
			staticResourceExtension37.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle22 = typeof(IProvideValueTarget);
			int length;
			object[] array21 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array21, 2, length);
			array21[0] = label;
			array21[1] = grid4;
			object obj21;
			xamlServiceProvider29.Add(typeFromHandle22, obj21 = new SimpleValueTargetProvider(array21, Label.FontSizeProperty, new NameScope[6] { nameScope99, nameScope99, nameScope99, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 21)));
			object obj22 = staticResourceExtension42.ProvideValue(xamlServiceProvider29);
			label.SetValue(Label.FontSizeProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? ((object)(double)obj22) : obj22);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "SelectedPID.Name";
			bindingExtension4.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) =>
			{
				object obj29 = P_0;
				if (obj29 != null)
				{
					obj29 = ((LiveDataBaseModel)obj29).SelectedPID;
					if (obj29 != null)
					{
						return (((IPID)obj29).Name, true);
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
			BindingBase typedBinding = bindingExtension4.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding);
			grid4.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension38.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle23 = typeof(IProvideValueTarget);
			int length2;
			object[] array22 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array22, 2, length2);
			array22[0] = label2;
			array22[1] = grid4;
			object obj23;
			xamlServiceProvider30.Add(typeFromHandle23, obj23 = new SimpleValueTargetProvider(array22, Label.FontSizeProperty, new NameScope[6] { nameScope99, nameScope99, nameScope99, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 21)));
			object obj24 = staticResourceExtension43.ProvideValue(xamlServiceProvider30);
			label2.SetValue(Label.FontSizeProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? ((object)(double)obj24) : obj24);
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
			BindingBase typedBinding2 = bindingExtension5.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding2);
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
			BindingBase typedBinding3 = bindingExtension6.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid4.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension39.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length3;
			object[] array23 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array23, 2, length3);
			array23[0] = label3;
			array23[1] = grid4;
			object obj25;
			xamlServiceProvider31.Add(typeFromHandle24, obj25 = new SimpleValueTargetProvider(array23, Label.FontSizeProperty, new NameScope[6] { nameScope99, nameScope99, nameScope99, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider31.Add(typeof(IReferenceProvider), obj25);
			xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj25);
			xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 21)));
			object obj26 = staticResourceExtension44.ProvideValue(xamlServiceProvider31);
			label3.SetValue(Label.FontSizeProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? ((object)(double)obj26) : obj26);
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
			BindingBase typedBinding4 = bindingExtension7.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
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
			BindingBase typedBinding5 = bindingExtension8.TypedBinding;
			span4.SetBinding(Span.TextProperty, typedBinding5);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid4.Children.Add(label3);
			grid3.SetValue(Grid.RowProperty, 2);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 3.0, 0.0, 0.0));
			staticResourceExtension40.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length4;
			object[] array24 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array24, 3, length4);
			array24[0] = appThemeBindingExtension8;
			array24[1] = grid3;
			array24[2] = grid4;
			object obj27;
			xamlServiceProvider32.Add(typeFromHandle25, obj27 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope99, nameScope99, nameScope99, nameScope99, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider32.Add(typeof(IReferenceProvider), obj27);
			xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj27);
			xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 21)));
			object dark8 = staticResourceExtension45.ProvideValue(xamlServiceProvider32);
			appThemeBindingExtension8.Dark = dark8;
			staticResourceExtension41.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length5;
			object[] array25 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array25, 3, length5);
			array25[0] = appThemeBindingExtension8;
			array25[1] = grid3;
			array25[2] = grid4;
			object obj28;
			xamlServiceProvider33.Add(typeFromHandle26, obj28 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope99, nameScope99, nameScope99, nameScope99, nameScope8, nameScope7, nameScope2 }, root));
			xamlServiceProvider33.Add(typeof(IReferenceProvider), obj28);
			xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj28);
			xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 21)));
			object light8 = staticResourceExtension46.ProvideValue(xamlServiceProvider33);
			appThemeBindingExtension8.Light = light8;
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(65, 21)));
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider34);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding13);
			grid3.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid4.Children.Add(grid3);
			return grid4;
		};
		allSensorsPage.Resources.Add("mobileLightTemplate", dataTemplate);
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
		object[] array2 = new object[0 + 2];
		array2[0] = dataTemplate2;
		array2[1] = allSensorsPage;
		object[] parentValues2 = array2;
		AllSensorsPage root2 = allSensorsPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope97;
			NameScope nameScope3 = _scope98;
			NameScope nameScope4 = _scope99;
			NameScope nameScope5 = _scope100;
			NameScope nameScope6 = _scope101;
			NameScope nameScope7 = _scope102;
			NameScope nameScope8 = _scope103;
			NameScope nameScope9 = _scope104;
			NameScope nameScope10 = _scope105;
			NameScope nameScope11 = _scope106;
			NameScope nameScope12 = _scope107;
			NameScope nameScope13 = _scope108;
			NameScope nameScope14 = _scope109;
			NameScope nameScope15 = _scope110;
			NameScope nameScope16 = _scope111;
			NameScope nameScope17 = _scope112;
			NameScope nameScope18 = _scope113;
			NameScope nameScope19 = _scope114;
			NameScope nameScope20 = _scope115;
			NameScope nameScope21 = _scope116;
			NameScope nameScope22 = _scope117;
			NameScope nameScope23 = _scope118;
			NameScope nameScope24 = _scope119;
			NameScope nameScope25 = _scope120;
			NameScope nameScope26 = _scope121;
			NameScope nameScope27 = _scope122;
			NameScope nameScope28 = _scope123;
			NameScope nameScope29 = _scope124;
			NameScope nameScope30 = _scope125;
			NameScope nameScope31 = _scope126;
			NameScope nameScope32 = _scope127;
			NameScope nameScope33 = _scope128;
			NameScope nameScope34 = _scope129;
			NameScope nameScope35 = _scope130;
			NameScope nameScope36 = _scope131;
			NameScope nameScope37 = _scope132;
			NameScope nameScope38 = _scope133;
			NameScope nameScope39 = _scope134;
			NameScope nameScope40 = _scope135;
			NameScope nameScope41 = _scope136;
			NameScope nameScope42 = _scope137;
			NameScope nameScope43 = _scope138;
			NameScope nameScope44 = _scope139;
			NameScope nameScope45 = _scope140;
			NameScope nameScope46 = _scope141;
			NameScope nameScope47 = _scope142;
			NameScope nameScope48 = _scope143;
			NameScope nameScope49 = _scope144;
			NameScope nameScope50 = _scope145;
			NameScope nameScope51 = _scope146;
			NameScope nameScope52 = _scope147;
			NameScope nameScope53 = _scope148;
			NameScope nameScope54 = _scope149;
			NameScope nameScope55 = _scope150;
			NameScope nameScope56 = _scope151;
			NameScope nameScope57 = _scope152;
			NameScope nameScope58 = _scope153;
			NameScope nameScope59 = _scope154;
			NameScope nameScope60 = _scope155;
			NameScope nameScope61 = _scope156;
			NameScope nameScope62 = _scope157;
			NameScope nameScope63 = _scope158;
			NameScope nameScope64 = _scope159;
			NameScope nameScope65 = _scope160;
			NameScope nameScope66 = _scope161;
			NameScope nameScope67 = _scope162;
			NameScope nameScope68 = _scope163;
			NameScope nameScope69 = _scope164;
			NameScope nameScope70 = _scope165;
			NameScope nameScope71 = _scope166;
			NameScope nameScope72 = _scope167;
			NameScope nameScope73 = _scope168;
			NameScope nameScope74 = _scope169;
			NameScope nameScope75 = _scope170;
			NameScope nameScope76 = _scope171;
			NameScope nameScope77 = _scope172;
			NameScope nameScope78 = _scope173;
			NameScope nameScope79 = _scope174;
			NameScope nameScope80 = _scope175;
			NameScope nameScope81 = _scope176;
			NameScope nameScope82 = _scope177;
			NameScope nameScope83 = _scope178;
			NameScope nameScope84 = _scope179;
			NameScope nameScope85 = _scope180;
			NameScope nameScope86 = _scope181;
			NameScope nameScope87 = _scope182;
			NameScope nameScope88 = _scope183;
			NameScope nameScope89 = _scope184;
			NameScope nameScope90 = _scope185;
			NameScope nameScope91 = _scope186;
			NameScope nameScope92 = _scope187;
			NameScope nameScope93 = _scope188;
			NameScope nameScope94 = _scope189;
			NameScope nameScope95 = _scope190;
			NameScope nameScope96 = _scope191;
			NameScope nameScope97 = _scope192;
			NameScope nameScope98 = _scope193;
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension6 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
			BindingExtension bindingExtension7 = new BindingExtension();
			BindingExtension bindingExtension8 = new BindingExtension();
			Span span4 = new Span();
			Span span5 = new Span();
			FormattedString formattedString2 = new FormattedString();
			Label label3 = new Label();
			StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
			Grid grid3 = new Grid();
			Grid grid4 = new Grid();
			NameScope nameScope99 = new NameScope();
			NameScope.SetNameScope(grid4, nameScope99);
			tapGestureRecognizer.transientNamescope = nameScope99;
			label.transientNamescope = nameScope99;
			label2.transientNamescope = nameScope99;
			formattedString.transientNamescope = nameScope99;
			span.transientNamescope = nameScope99;
			span2.transientNamescope = nameScope99;
			span3.transientNamescope = nameScope99;
			label3.transientNamescope = nameScope99;
			formattedString2.transientNamescope = nameScope99;
			span4.transientNamescope = nameScope99;
			span5.transientNamescope = nameScope99;
			grid3.transientNamescope = nameScope99;
			grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
			grid4.Loaded += root2.Grid_Loaded;
			grid4.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root2.TapGestureRecognizer_Tapped;
			grid4.GestureRecognizers.Add(tapGestureRecognizer);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 0);
			staticResourceExtension37.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
			Type? typeFromHandle22 = typeof(IProvideValueTarget);
			int length;
			object[] array21 = new object[(length = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array21, 2, length);
			array21[0] = label;
			array21[1] = grid4;
			object obj21;
			xamlServiceProvider29.Add(typeFromHandle22, obj21 = new SimpleValueTargetProvider(array21, Label.FontSizeProperty, new NameScope[6] { nameScope99, nameScope99, nameScope99, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider29.Add(typeof(IReferenceProvider), obj21);
			xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj21);
			xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 21)));
			object obj22 = staticResourceExtension42.ProvideValue(xamlServiceProvider29);
			label.SetValue(Label.FontSizeProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? ((object)(double)obj22) : obj22);
			bindingExtension4.Mode = BindingMode.OneWay;
			bindingExtension4.Path = "SelectedPID.Name";
			bindingExtension4.TypedBinding = new TypedBinding<LiveDataBaseModel, string>((LiveDataBaseModel P_0) =>
			{
				object obj29 = P_0;
				if (obj29 != null)
				{
					obj29 = ((LiveDataBaseModel)obj29).SelectedPID;
					if (obj29 != null)
					{
						return (((IPID)obj29).Name, true);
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
			BindingBase typedBinding = bindingExtension4.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding);
			grid4.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			staticResourceExtension38.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle23 = typeof(IProvideValueTarget);
			int length2;
			object[] array22 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array22, 2, length2);
			array22[0] = label2;
			array22[1] = grid4;
			object obj23;
			xamlServiceProvider30.Add(typeFromHandle23, obj23 = new SimpleValueTargetProvider(array22, Label.FontSizeProperty, new NameScope[6] { nameScope99, nameScope99, nameScope99, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 21)));
			object obj24 = staticResourceExtension43.ProvideValue(xamlServiceProvider30);
			label2.SetValue(Label.FontSizeProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? ((object)(double)obj24) : obj24);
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
			BindingBase typedBinding2 = bindingExtension5.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding2);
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
			BindingBase typedBinding3 = bindingExtension6.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding3);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			grid4.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 1);
			label3.SetValue(Grid.ColumnProperty, 1);
			label3.SetValue(VisualElement.FlowDirectionProperty, new FlowDirectionConverter().ConvertFromInvariantString("LeftToRight"));
			label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension39.Key = "TinyFontSize";
			StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
			{
				Key = "TinyFontSize"
			};
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			Type? typeFromHandle24 = typeof(IProvideValueTarget);
			int length3;
			object[] array23 = new object[(length3 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array23, 2, length3);
			array23[0] = label3;
			array23[1] = grid4;
			object obj25;
			xamlServiceProvider31.Add(typeFromHandle24, obj25 = new SimpleValueTargetProvider(array23, Label.FontSizeProperty, new NameScope[6] { nameScope99, nameScope99, nameScope99, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider31.Add(typeof(IReferenceProvider), obj25);
			xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj25);
			xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 21)));
			object obj26 = staticResourceExtension44.ProvideValue(xamlServiceProvider31);
			label3.SetValue(Label.FontSizeProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? ((object)(double)obj26) : obj26);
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
			BindingBase typedBinding4 = bindingExtension7.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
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
			BindingBase typedBinding5 = bindingExtension8.TypedBinding;
			span4.SetBinding(Span.TextProperty, typedBinding5);
			formattedString2.Spans.Add(span4);
			span5.SetValue(Span.TextProperty, "ms");
			formattedString2.Spans.Add(span5);
			label3.SetValue(Label.FormattedTextProperty, formattedString2);
			grid4.Children.Add(label3);
			grid3.SetValue(Grid.RowProperty, 2);
			grid3.SetValue(Grid.ColumnProperty, 0);
			grid3.SetValue(Grid.ColumnSpanProperty, 2);
			grid3.SetValue(View.MarginProperty, new Thickness(0.0, 5.0, 0.0, 0.0));
			staticResourceExtension40.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length4;
			object[] array24 = new object[(length4 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array24, 3, length4);
			array24[0] = appThemeBindingExtension8;
			array24[1] = grid3;
			array24[2] = grid4;
			object obj27;
			xamlServiceProvider32.Add(typeFromHandle25, obj27 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope99, nameScope99, nameScope99, nameScope99, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider32.Add(typeof(IReferenceProvider), obj27);
			xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj27);
			xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 21)));
			object dark8 = staticResourceExtension45.ProvideValue(xamlServiceProvider32);
			appThemeBindingExtension8.Dark = dark8;
			staticResourceExtension41.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IProvideValueTarget);
			int length5;
			object[] array25 = new object[(length5 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array25, 3, length5);
			array25[0] = appThemeBindingExtension8;
			array25[1] = grid3;
			array25[2] = grid4;
			object obj28;
			xamlServiceProvider33.Add(typeFromHandle26, obj28 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope99, nameScope99, nameScope99, nameScope99, nameScope11, nameScope7, nameScope2 }, root2));
			xamlServiceProvider33.Add(typeof(IReferenceProvider), obj28);
			xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj28);
			xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 21)));
			object light8 = staticResourceExtension46.ProvideValue(xamlServiceProvider33);
			appThemeBindingExtension8.Light = light8;
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid3, VisualElement.BackgroundColorProperty));
			xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 21)));
			BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider34);
			grid3.SetBinding(VisualElement.BackgroundColorProperty, binding13);
			grid3.SetValue(VisualElement.HeightRequestProperty, 1.0);
			grid3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid4.Children.Add(grid3);
			return grid4;
		};
		allSensorsPage.Resources.Add("tabletLightTemplate", dataTemplate2);
		staticResourceExtension.Key = "mobileLightTemplate";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "mobileLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = liveDataListDataTemplateSelector;
		array3[1] = allSensorsPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("MobileTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 13)));
		object mobileTemplate = staticResourceExtension19.ProvideValue(xamlServiceProvider);
		liveDataListDataTemplateSelector.MobileTemplate = (DataTemplate)mobileTemplate;
		staticResourceExtension2.Key = "tabletLightTemplate";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "tabletLightTemplate"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = liveDataListDataTemplateSelector;
		array4[1] = allSensorsPage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array4, typeof(LiveDataListDataTemplateSelector).GetRuntimeProperty("TabletTemplate"), new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(133, 13)));
		object tabletTemplate = staticResourceExtension20.ProvideValue(xamlServiceProvider2);
		liveDataListDataTemplateSelector.TabletTemplate = (DataTemplate)tabletTemplate;
		allSensorsPage.Resources.Add("LightTemplateSelector", liveDataListDataTemplateSelector);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		verticalStackLayout.SetValue(Grid.RowProperty, 0);
		staticResourceExtension3.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = verticalStackLayout;
		array5[1] = grid2;
		array5[2] = allSensorsPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array5, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(140, 13)));
		object obj4 = staticResourceExtension21.ProvideValue(xamlServiceProvider3);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
		staticResourceExtension4.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension;
		array6[1] = verticalStackLayout;
		array6[2] = grid2;
		array6[3] = allSensorsPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 13)));
		object light = staticResourceExtension22.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Light = light;
		staticResourceExtension5.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = appThemeBindingExtension;
		array7[1] = verticalStackLayout;
		array7[2] = grid2;
		array7[3] = allSensorsPage;
		object obj6;
		xamlServiceProvider5.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 13)));
		object dark = staticResourceExtension23.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(verticalStackLayout, VisualElement.BackgroundProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		verticalStackLayout.SetBinding(VisualElement.BackgroundProperty, binding2);
		verticalStackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		verticalStackLayout.SetValue(StackBase.SpacingProperty, 5.0);
		staticResourceExtension6.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension2;
		array8[1] = customEntry;
		array8[2] = verticalStackLayout;
		array8[3] = grid2;
		array8[4] = allSensorsPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 17)));
		object light2 = staticResourceExtension24.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Light = light2;
		staticResourceExtension7.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension2;
		array9[1] = customEntry;
		array9[2] = verticalStackLayout;
		array9[3] = grid2;
		array9[4] = allSensorsPage;
		object obj8;
		xamlServiceProvider8.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 17)));
		object dark2 = staticResourceExtension25.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension2.Dark = dark2;
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(customEntry, VisualElement.BackgroundColorProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(147, 17)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
		customEntry.SetBinding(VisualElement.BackgroundColorProperty, binding3);
		customEntry.SetValue(InputView.IsSpellCheckEnabledProperty, false);
		customEntry.SetValue(Entry.IsTextPredictionEnabledProperty, false);
		customEntry.SetValue(VisualElement.MinimumHeightRequestProperty, 20.0);
		customEntry.SetValue(Entry.PlaceholderProperty, "\ud83d\udd0e");
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Filter";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider10.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver, typeof(AllSensorsPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
		customEntry.SetBinding(Entry.TextProperty, binding4);
		staticResourceExtension8.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = appThemeBindingExtension3;
		array10[1] = customEntry;
		array10[2] = verticalStackLayout;
		array10[3] = grid2;
		array10[4] = allSensorsPage;
		object obj9;
		xamlServiceProvider11.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 17)));
		object dark3 = staticResourceExtension26.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension9.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = appThemeBindingExtension3;
		array11[1] = customEntry;
		array11[2] = verticalStackLayout;
		array11[3] = grid2;
		array11[4] = allSensorsPage;
		object obj10;
		xamlServiceProvider12.Add(typeFromHandle10, obj10 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 17)));
		object light3 = staticResourceExtension27.ProvideValue(xamlServiceProvider12);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(customEntry, Entry.TextColorProperty));
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 17)));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider13);
		customEntry.SetBinding(Entry.TextColorProperty, binding5);
		verticalStackLayout.Children.Add(customEntry);
		staticResourceExtension10.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = appThemeBindingExtension4;
		array12[1] = checkBoxWithLabel;
		array12[2] = verticalStackLayout;
		array12[3] = grid2;
		array12[4] = allSensorsPage;
		object obj11;
		xamlServiceProvider14.Add(typeFromHandle11, obj11 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(158, 17)));
		object light4 = staticResourceExtension28.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension4.Light = light4;
		staticResourceExtension11.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 5];
		array13[0] = appThemeBindingExtension4;
		array13[1] = checkBoxWithLabel;
		array13[2] = verticalStackLayout;
		array13[3] = grid2;
		array13[4] = allSensorsPage;
		object obj12;
		xamlServiceProvider15.Add(typeFromHandle12, obj12 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(158, 17)));
		object dark4 = staticResourceExtension29.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension4.Dark = dark4;
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		xamlServiceProvider16.Add(typeof(IProvideValueTarget), new ValueTargetProvider(checkBoxWithLabel, CheckBoxWithLabel.CheckboxColorProperty));
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(158, 17)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider16);
		checkBoxWithLabel.SetBinding(CheckBoxWithLabel.CheckboxColorProperty, binding6);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "UpdateOnlyVisible";
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider17.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver2, typeof(AllSensorsPage).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider17);
		checkBoxWithLabel.SetBinding(CheckBoxWithLabel.IsCheckedProperty, binding7);
		translateExtension2.Text = "settingsInterface_AllSensors_UpdateOnlyVisible";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		checkBoxWithLabel.SetBinding(CheckBoxWithLabel.LabelTextProperty, binding8);
		staticResourceExtension12.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = appThemeBindingExtension5;
		array14[1] = checkBoxWithLabel;
		array14[2] = verticalStackLayout;
		array14[3] = grid2;
		array14[4] = allSensorsPage;
		object obj13;
		xamlServiceProvider18.Add(typeFromHandle14, obj13 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(162, 17)));
		object dark5 = staticResourceExtension30.ProvideValue(xamlServiceProvider18);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension13.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = appThemeBindingExtension5;
		array15[1] = checkBoxWithLabel;
		array15[2] = verticalStackLayout;
		array15[3] = grid2;
		array15[4] = allSensorsPage;
		object obj14;
		xamlServiceProvider19.Add(typeFromHandle15, obj14 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(162, 17)));
		object light5 = staticResourceExtension31.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		xamlServiceProvider20.Add(typeof(IProvideValueTarget), new ValueTargetProvider(checkBoxWithLabel, CheckBoxWithLabel.LabelTextColorProperty));
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(162, 17)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider20);
		checkBoxWithLabel.SetBinding(CheckBoxWithLabel.LabelTextColorProperty, binding9);
		verticalStackLayout.Children.Add(checkBoxWithLabel);
		grid.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 7.0));
		staticResourceExtension14.Key = "DarkDivider";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "DarkDivider"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 5];
		array16[0] = appThemeBindingExtension6;
		array16[1] = grid;
		array16[2] = verticalStackLayout;
		array16[3] = grid2;
		array16[4] = allSensorsPage;
		object obj15;
		xamlServiceProvider21.Add(typeFromHandle16, obj15 = new SimpleValueTargetProvider(array16, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(167, 17)));
		object dark6 = staticResourceExtension32.ProvideValue(xamlServiceProvider21);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension15.Key = "LightDivider";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "LightDivider"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = appThemeBindingExtension6;
		array17[1] = grid;
		array17[2] = verticalStackLayout;
		array17[3] = grid2;
		array17[4] = allSensorsPage;
		object obj16;
		xamlServiceProvider22.Add(typeFromHandle17, obj16 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(167, 17)));
		object light6 = staticResourceExtension33.ProvideValue(xamlServiceProvider22);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		xamlServiceProvider23.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(167, 17)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider23);
		grid.SetBinding(VisualElement.BackgroundColorProperty, binding10);
		grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
		verticalStackLayout.Children.Add(grid);
		grid2.Children.Add(verticalStackLayout);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		staticResourceExtension16.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 3];
		array18[0] = legacyCollectionView;
		array18[1] = grid2;
		array18[2] = allSensorsPage;
		object obj17;
		xamlServiceProvider24.Add(typeFromHandle18, obj17 = new SimpleValueTargetProvider(array18, View.MarginProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 13)));
		object obj18 = staticResourceExtension34.ProvideValue(xamlServiceProvider24);
		legacyCollectionView.SetValue(View.MarginProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? ((object)(Thickness)obj18) : obj18);
		legacyCollectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		staticResourceExtension17.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 4];
		array19[0] = appThemeBindingExtension7;
		array19[1] = legacyCollectionView;
		array19[2] = grid2;
		array19[3] = allSensorsPage;
		object obj19;
		xamlServiceProvider25.Add(typeFromHandle19, obj19 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 13)));
		object light7 = staticResourceExtension35.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension7.Light = light7;
		staticResourceExtension18.Key = "LightTemplateSelector";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "LightTemplateSelector"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 4];
		array20[0] = appThemeBindingExtension7;
		array20[1] = legacyCollectionView;
		array20[2] = grid2;
		array20[3] = allSensorsPage;
		object obj20;
		xamlServiceProvider26.Add(typeFromHandle20, obj20 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, allSensorsPage));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 13)));
		object dark7 = staticResourceExtension36.ProvideValue(xamlServiceProvider26);
		appThemeBindingExtension7.Dark = dark7;
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		xamlServiceProvider27.Add(typeof(IProvideValueTarget), new ValueTargetProvider(legacyCollectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 13)));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider27);
		legacyCollectionView.SetBinding(ItemsView.ItemTemplateProperty, binding11);
		bindingExtension3.Path = "ModelsCollection";
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider28.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver3, typeof(AllSensorsPage).Assembly));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider28);
		legacyCollectionView.SetBinding(ItemsView.ItemsSourceProperty, binding12);
		legacyCollectionView.SetValue(ItemsView.ItemsUpdatingScrollModeProperty, ItemsUpdatingScrollMode.KeepItemsInView);
		legacyCollectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		grid2.Children.Add(legacyCollectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		grid2.Children.Add(activityFrame);
		complexAdViewV.SetValue(Grid.RowProperty, 2);
		grid2.Children.Add(complexAdViewV);
		allSensorsPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
