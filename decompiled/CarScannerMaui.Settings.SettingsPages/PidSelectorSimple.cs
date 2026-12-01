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

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\Selectors\\PidSelectorSimple.xaml")]
public class PidSelectorSimple : AutoAdjustableContentPage, IQueryAttributable
{
	private readonly NavigationResultController<IPID> _navigationResult = new NavigationResultController<IPID>();

	private IEnumerable<PID> pids;

	private Func<PID, bool> additionalFilter;

	private IPID preselectedPID;

	private bool loadStarted;

	private bool wasLoaded;

	private List<PID> allPids;

	private Timer _filterTimer;

	private IPID PreselectedPID;

	private bool _firstScrolled;

	private string _Filter = "";

	private volatile bool goBackRequested;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LegacyCollectionView lv;

	public SmartCollection<PID> FilteredPidsCollection { get; private set; } = new SmartCollection<PID>();

	public IPID SelectedPID { get; private set; }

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

	public PidSelectorSimple()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorSimple.xaml.cs", 22);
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorSimple.xaml.cs", 74);
			BindingContext = this;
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
			FilteredPidsCollection.Reset(allPids);
			PreselectedPID = preselectedPID;
			InitializeComponent();
			Disappearing += PidSelectorSimple_Disappearing;
			ToolbarItems.Add(new ToolbarItem("", "toolbar_filter.png", () =>
			{
				searchBar.IsVisible = !searchBar.IsVisible;
			}));
			if (!_firstScrolled)
			{
				_firstScrolled = true;
				if (PreselectedPID != null && PreselectedPID is PID item)
				{
					int num = FilteredPidsCollection.IndexOf(item);
					if (num >= 0)
					{
						lv.ScrollTo(num, -1, ScrollToPosition.Center, animate: false);
					}
				}
			}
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

	private void PidSelectorSimple_Disappearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("PidSelectorSimple_Disappearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorSimple.xaml.cs", 134);
		try
		{
			_filterTimer?.Stop();
		}
		catch
		{
		}
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\PidSelectorSimple.xaml.cs", 152);
		lv.IsEnabled = false;
		if (sender is Grid { BindingContext: var bindingContext } bindable && bindingContext is PID pid)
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
			SelectedPID = pid;
			await _navigationResult.CompleteAndGoBackAsync(pid);
		}
		lv.IsEnabled = true;
	}

	private void _filterTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		MainThread.BeginInvokeOnMainThread(() =>
		{
			List<PID> filteredPids = GetFilteredPids();
			FilteredPidsCollection.Reset(filteredPids);
		});
	}

	private List<PID> GetFilteredPids()
	{
		if (string.IsNullOrEmpty(_Filter))
		{
			return allPids;
		}
		string[] array = _Filter.Trim().Split(new char[1] { ' ' });
		IEnumerable<PID> source = allPids;
		string[] array2 = array;
		foreach (string word in array2)
		{
			source = source.Where((PID pID) => pID != null && ((!string.IsNullOrEmpty(pID.Name) && pID.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(pID.ShortName) && pID.ShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)));
		}
		return source.ToList();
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
		PidSelectorSimpleNavigationArgs required = NavigationArgumentReader.GetRequired<PidSelectorSimpleNavigationArgs>(query);
		pids = required.Pids;
		additionalFilter = required.AdditionalFilter;
		preselectedPID = required.PreSelectedPid;
		_navigationResult.Initialize(required.ResultSource);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("lv")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		LegacyCollectionView legacyCollectionView = new LegacyCollectionView();
		Grid grid = new Grid();
		PidSelectorSimple pidSelectorSimple;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(pidSelectorSimple = this) ?? new NameScope());
		NameScope.SetNameScope(pidSelectorSimple, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)pidSelectorSimple);
		if (pidSelectorSimple.StyleId == null)
		{
			pidSelectorSimple.StyleId = "page";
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
		page = pidSelectorSimple;
		searchBar = customEntry;
		lv = legacyCollectionView;
		legacyCollectionView.Resources = resourceDictionary;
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
		object[] array = new object[0 + 5];
		array[0] = dataTemplate;
		array[1] = resourceDictionary;
		array[2] = legacyCollectionView;
		array[3] = grid;
		array[4] = pidSelectorSimple;
		object[] parentValues = array;
		PidSelectorSimple root = pidSelectorSimple;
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
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Label label = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope33 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope33);
			tapGestureRecognizer.transientNamescope = nameScope33;
			label.transientNamescope = nameScope33;
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
			staticResourceExtension7.Key = "LightNavBarBackground";
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
			{
				Key = "LightNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length;
			object[] array5 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array5, 2, length);
			array5[0] = appThemeBindingExtension2;
			array5[1] = grid2;
			object obj5;
			xamlServiceProvider7.Add(typeFromHandle6, obj5 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope33, nameScope33, nameScope33, nameScope30, nameScope29, nameScope18, nameScope7, nameScope2 }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 29)));
			object light2 = staticResourceExtension11.ProvideValue(xamlServiceProvider7);
			appThemeBindingExtension2.Light = light2;
			staticResourceExtension8.Key = "DarkNavBarBackground";
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
			{
				Key = "DarkNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length2;
			object[] array6 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array6, 2, length2);
			array6[0] = appThemeBindingExtension2;
			array6[1] = grid2;
			object obj6;
			xamlServiceProvider8.Add(typeFromHandle7, obj6 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope33, nameScope33, nameScope33, nameScope30, nameScope29, nameScope18, nameScope7, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj6);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj6);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 29)));
			object dark2 = staticResourceExtension12.ProvideValue(xamlServiceProvider8);
			appThemeBindingExtension2.Dark = dark2;
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 29)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			label.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 33)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
			((IDynamicResourceHandler)label).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension3.Mode = BindingMode.OneTime;
			bindingExtension3.Path = "Name";
			bindingExtension3.TypedBinding = new TypedBinding<PID, string>((PID P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, null);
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
			staticResourceExtension9.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length3;
			object[] array7 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array7, 3, length3);
			array7[0] = appThemeBindingExtension3;
			array7[1] = label;
			array7[2] = grid2;
			object obj7;
			xamlServiceProvider11.Add(typeFromHandle8, obj7 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope33, nameScope33, nameScope33, nameScope33, nameScope30, nameScope29, nameScope18, nameScope7, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 33)));
			object dark3 = staticResourceExtension13.ProvideValue(xamlServiceProvider11);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension10.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length4;
			object[] array8 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array8, 3, length4);
			array8[0] = appThemeBindingExtension3;
			array8[1] = label;
			array8[2] = grid2;
			object obj8;
			xamlServiceProvider12.Add(typeFromHandle9, obj8 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope33, nameScope33, nameScope33, nameScope33, nameScope30, nameScope29, nameScope18, nameScope7, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 33)));
			object light3 = staticResourceExtension14.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 33)));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider13);
			label.SetBinding(Label.TextColorProperty, binding6);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label);
			return grid2;
		};
		resourceDictionary.Add("LightPidTemplate", dataTemplate);
		translateExtension.Text = "pidSelector_SelectPid";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		pidSelectorSimple.SetBinding(Page.TitleProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("True"));
		staticResourceExtension.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = customEntry;
		array2[1] = grid;
		array2[2] = pidSelectorSimple;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, pidSelectorSimple));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(24, 13)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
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
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(PidSelectorSimple).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		customEntry.SetBinding(Entry.TextProperty, binding2);
		grid.Children.Add(customEntry);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		legacyCollectionView.SetValue(View.MarginProperty, new Thickness(3.0, 0.0));
		staticResourceExtension2.Key = "LightPidTemplate";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "LightPidTemplate"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = appThemeBindingExtension;
		array3[1] = legacyCollectionView;
		array3[2] = grid;
		array3[3] = pidSelectorSimple;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pidSelectorSimple));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 13)));
		object light = staticResourceExtension5.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		staticResourceExtension3.Key = "LightPidTemplate";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "LightPidTemplate"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension;
		array4[1] = legacyCollectionView;
		array4[2] = grid;
		array4[3] = pidSelectorSimple;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pidSelectorSimple));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 13)));
		object dark = staticResourceExtension6.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(legacyCollectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 13)));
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
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider6.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(PidSelectorSimple).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider6);
		legacyCollectionView.SetBinding(ItemsView.ItemsSourceProperty, binding4);
		legacyCollectionView.Resources = resourceDictionary;
		grid.Children.Add(legacyCollectionView);
		pidSelectorSimple.SetValue(ContentPage.ContentProperty, grid);
	}
}
