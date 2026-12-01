using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using ZLinq;
using ZLinq.Linq;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\Selectors\\MultiPidSelectorSimple.xaml")]
public class MultiPidSelectorSimple : AutoAdjustableContentPage, IQueryAttributable
{
	private readonly NavigationResultController<List<IPID>> _navigationResult = new NavigationResultController<List<IPID>>();

	private IEnumerable<PID> pids;

	private Func<PID, bool> additionalFilter;

	private IEnumerable<IPID> preselectedPIDs;

	private bool wasLoaded;

	private bool loadStarted;

	private ToolbarItem tb_countItem;

	private ToolbarItem tb_check;

	private ToolbarItem tb_uncheck;

	private List<PidWithSelected> allPids;

	private Timer _filterTimer;

	private string _Filter = "";

	private volatile bool goBackRequested;

	private List<IPID> SelectedPids;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LegacyCollectionView lv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOK;

	public int MaxItems { get; set; }

	public SmartCollection<PidWithSelected> FilteredPidsCollection { get; private set; } = new SmartCollection<PidWithSelected>();

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			if (!(_Filter == value))
			{
				_Filter = value;
				OnPropertyChanged("Filter");
				_filterTimer.Stop();
				_filterTimer.Start();
			}
		}
	}

	public MultiPidSelectorSimple()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorSimple.xaml.cs", 17);
		_filterTimer = new Timer(700.0);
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorSimple.xaml.cs", 65);
			BindingContext = this;
			if (pids == null)
			{
				allPids = new List<PidWithSelected>(App.OBDReader.CurrentCarData.LiveDataPIDs.Count + CustomPIDViewModel.CurrentProfile.PidCollection.Count + CustomPIDViewModel.CurrentCustom.PidCollection.Count);
				allPids.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Select((PID pid2) => new PidWithSelected(pid2)));
				allPids.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Select((CustomPID pid2) => new PidWithSelected(pid2)));
				allPids.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Select((CustomPID pid2) => new PidWithSelected(pid2)));
			}
			else
			{
				allPids = new List<PidWithSelected>(pids.Select((PID pid2) => new PidWithSelected(pid2)));
			}
			if (additionalFilter != null)
			{
				allPids = new List<PidWithSelected>(allPids.Where((PidWithSelected pidWithSelected) => additionalFilter((PID)pidWithSelected.Pid)));
			}
			FilteredPidsCollection.Reset(allPids);
			if (preselectedPIDs != null)
			{
				foreach (PidWithSelected pid in allPids)
				{
					if (preselectedPIDs.Any((IPID iPID) => iPID == pid.Pid))
					{
						pid.Selected = true;
					}
				}
			}
			InitializeComponent();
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
			UpdateToolbar();
			Disappearing += MultiPidSelectorSimple_Disappearing;
			ToolbarItems.Add(new ToolbarItem("", "toolbar_filter.png", () =>
			{
				searchBar.IsVisible = !searchBar.IsVisible;
			}, ToolbarItemOrder.Primary));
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

	private void MultiPidSelectorSimple_Disappearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("MultiPidSelectorSimple_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorSimple.xaml.cs", 139);
		try
		{
			_filterTimer?.Stop();
		}
		catch
		{
		}
	}

	private void ToolbarChecked_Tapped()
	{
		LifecycleLogger.LogFire("ToolbarChecked_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorSimple.xaml.cs", 151);
		int num = allPids.AsValueEnumerable().Count((PidWithSelected pidWithSelected) => pidWithSelected.Selected);
		int count = MaxItems - num;
		foreach (PidWithSelected item in FilteredPidsCollection.Take(count))
		{
			if (!item.Selected)
			{
				item.Selected = true;
			}
		}
		UpdateToolbar();
	}

	private void ToolbarUnchecked_Tapped()
	{
		LifecycleLogger.LogFire("ToolbarUnchecked_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorSimple.xaml.cs", 168);
		foreach (PidWithSelected allPid in allPids)
		{
			allPid.Selected = false;
		}
		UpdateToolbar();
	}

	private void UpdateToolbar()
	{
		if (MaxItems > 0 && MaxItems != int.MaxValue)
		{
			int value = allPids.AsValueEnumerable().Count((PidWithSelected pidWithSelected) => pidWithSelected.Selected);
			string text = $"{value}/{MaxItems}";
			tb_countItem.Text = text;
		}
		else
		{
			string text2 = allPids.AsValueEnumerable().Count((PidWithSelected pidWithSelected) => pidWithSelected.Selected).ToString();
			tb_countItem.Text = text2;
		}
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\MultiPidSelectorSimple.xaml.cs", 215);
		lv.IsEnabled = false;
		if (sender is Grid { BindingContext: var bindingContext } bindable && bindingContext is PidWithSelected pid)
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
				pid.Selected = !pid.Selected;
			}
			else if (pid.Selected)
			{
				pid.Selected = false;
			}
			else if (allPids.AsValueEnumerable().Count((PidWithSelected pidWithSelected) => pidWithSelected.Selected) < MaxItems)
			{
				pid.Selected = true;
			}
			UpdateToolbar();
		}
		lv.IsEnabled = true;
	}

	private void _filterTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			List<PidWithSelected> filteredPids = GetFilteredPids();
			FilteredPidsCollection.Reset(filteredPids);
		});
	}

	private List<PidWithSelected> GetFilteredPids()
	{
		if (string.IsNullOrEmpty(_Filter))
		{
			return allPids;
		}
		string[] array = _Filter.Trim().Split(new char[1] { ' ' });
		IEnumerable<PidWithSelected> source = allPids;
		string[] array2 = array;
		foreach (string word in array2)
		{
			source = source.Where((PidWithSelected pidWithSelected) => pidWithSelected != null && ((!string.IsNullOrEmpty(pidWithSelected.Pid.Name) && pidWithSelected.Pid.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(pidWithSelected.Pid.ShortName) && pidWithSelected.Pid.ShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)));
		}
		return source.ToList();
	}

	private async void btnOK_Clicked(object sender, EventArgs e)
	{
		allPids.AsValueEnumerable().Count((PidWithSelected pidWithSelected) => pidWithSelected.Selected);
		lv.IsEnabled = false;
		SelectedPids = (from pidWithSelected in allPids.AsValueEnumerable()
			where pidWithSelected.Selected
			select pidWithSelected.Pid).ToList<ListWhereSelect<PidWithSelected, IPID>, IPID>();
		await _navigationResult.CompleteAndGoBackAsync(SelectedPids);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
		try
		{
			_filterTimer?.Stop();
		}
		catch
		{
		}
		_navigationResult.CompleteDefaultIfPending();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		MultiPidSelectorSimpleNavigationArgs required = NavigationArgumentReader.GetRequired<MultiPidSelectorSimpleNavigationArgs>(query);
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
	[MemberNotNull("btnOK")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DataTemplate dataTemplate = new DataTemplate();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		LegacyCollectionView legacyCollectionView = new LegacyCollectionView();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		MultiPidSelectorSimple multiPidSelectorSimple;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(multiPidSelectorSimple = this) ?? new NameScope());
		NameScope.SetNameScope(multiPidSelectorSimple, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)multiPidSelectorSimple);
		if (multiPidSelectorSimple.StyleId == null)
		{
			multiPidSelectorSimple.StyleId = "page";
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
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOK", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnOK";
		}
		page = multiPidSelectorSimple;
		searchBar = customEntry;
		lv = legacyCollectionView;
		btnOK = settingsButton;
		translateExtension.Text = "pidSelector_SelectPid";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		multiPidSelectorSimple.SetBinding(Page.TitleProperty, binding);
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
		object[] array = new object[0 + 2];
		array[0] = dataTemplate;
		array[1] = multiPidSelectorSimple;
		object[] parentValues = array;
		MultiPidSelectorSimple root = multiPidSelectorSimple;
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
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension3 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Label label = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope40 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope40);
			tapGestureRecognizer.transientNamescope = nameScope40;
			checkBox.transientNamescope = nameScope40;
			label.transientNamescope = nameScope40;
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
			staticResourceExtension9.Key = "LightNavBarBackground";
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
			{
				Key = "LightNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length;
			object[] array6 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array6, 2, length);
			array6[0] = appThemeBindingExtension2;
			array6[1] = grid2;
			object obj7;
			xamlServiceProvider8.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope40, nameScope40, nameScope40, nameScope7, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 17)));
			object light2 = staticResourceExtension13.ProvideValue(xamlServiceProvider8);
			appThemeBindingExtension2.Light = light2;
			staticResourceExtension10.Key = "DarkNavBarBackground";
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
			{
				Key = "DarkNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length2;
			object[] array7 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array7, 2, length2);
			array7[0] = appThemeBindingExtension2;
			array7[1] = grid2;
			object obj8;
			xamlServiceProvider9.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope40, nameScope40, nameScope40, nameScope7, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 17)));
			object dark2 = staticResourceExtension14.ProvideValue(xamlServiceProvider9);
			appThemeBindingExtension2.Dark = dark2;
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 17)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider10);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension3.Mode = BindingMode.OneWay;
			bindingExtension3.Path = "Selected";
			bindingExtension3.TypedBinding = new TypedBinding<PidWithSelected, bool>((PidWithSelected P_0) => (P_0 != null) ? (P_0.Selected, true) : default((bool, bool)), null, new Tuple<Func<PidWithSelected, object>, string>[1]
			{
				new Tuple<Func<PidWithSelected, object>, string>((PidWithSelected P_0) => P_0, "Selected")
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
			grid2.Children.Add(checkBox);
			label.SetValue(Grid.ColumnProperty, 1);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 21)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
			((IDynamicResourceHandler)label).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
			label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
			bindingExtension4.Mode = BindingMode.OneTime;
			bindingExtension4.Path = "Pid.Name";
			bindingExtension4.TypedBinding = new TypedBinding<PidWithSelected, string>((PidWithSelected P_0) =>
			{
				object obj11 = P_0;
				if (obj11 != null)
				{
					obj11 = ((PidWithSelected)obj11).Pid;
					if (obj11 != null)
					{
						return (((IPID)obj11).Name, true);
					}
				}
				return ((string, bool))default;
			}, null, null);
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
			staticResourceExtension11.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length3;
			object[] array8 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array8, 3, length3);
			array8[0] = appThemeBindingExtension3;
			array8[1] = label;
			array8[2] = grid2;
			object obj9;
			xamlServiceProvider12.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope40, nameScope40, nameScope40, nameScope40, nameScope7, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
			object dark3 = staticResourceExtension15.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension12.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length4;
			object[] array9 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array9, 3, length4);
			array9[0] = appThemeBindingExtension3;
			array9[1] = label;
			array9[2] = grid2;
			object obj10;
			xamlServiceProvider13.Add(typeFromHandle10, obj10 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope40, nameScope40, nameScope40, nameScope40, nameScope7, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj10);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj10);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
			object light3 = staticResourceExtension16.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider14);
			label.SetBinding(Label.TextColorProperty, binding6);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label);
			return grid2;
		};
		multiPidSelectorSimple.Resources.Add("LightPidTemplate", dataTemplate);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 4.0);
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		staticResourceExtension.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = customEntry;
		array2[1] = grid;
		array2[2] = multiPidSelectorSimple;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, multiPidSelectorSimple));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 13)));
		object obj2 = staticResourceExtension5.ProvideValue(xamlServiceProvider);
		customEntry.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Filter";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settingsPages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(MultiPidSelectorSimple).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		customEntry.SetBinding(Entry.TextProperty, binding2);
		grid.Children.Add(customEntry);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		legacyCollectionView.SetValue(View.MarginProperty, new Thickness(3.0, 0.0));
		staticResourceExtension2.Key = "LightPidTemplate";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "LightPidTemplate"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = appThemeBindingExtension;
		array3[1] = legacyCollectionView;
		array3[2] = grid;
		array3[3] = multiPidSelectorSimple;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, multiPidSelectorSimple));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 13)));
		object light = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		staticResourceExtension3.Key = "LightPidTemplate";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "LightPidTemplate"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension;
		array4[1] = legacyCollectionView;
		array4[2] = grid;
		array4[3] = multiPidSelectorSimple;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, multiPidSelectorSimple));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 13)));
		object dark = staticResourceExtension7.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(legacyCollectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 13)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		legacyCollectionView.SetBinding(ItemsView.ItemTemplateProperty, binding3);
		bindingExtension2.Path = "FilteredPidsCollection";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver2.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settingsPages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider6.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(MultiPidSelectorSimple).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		legacyCollectionView.SetBinding(ItemsView.ItemsSourceProperty, binding4);
		grid.Children.Add(legacyCollectionView);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension4.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsButton;
		array5[1] = grid;
		array5[2] = multiPidSelectorSimple;
		object obj5;
		xamlServiceProvider7.Add(typeFromHandle6, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, multiPidSelectorSimple));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 13)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider7);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += multiPidSelectorSimple.btnOK_Clicked;
		grid.Children.Add(settingsButton);
		multiPidSelectorSimple.SetValue(ContentPage.ContentProperty, grid);
	}
}
