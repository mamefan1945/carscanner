using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\EcoTestPage.xaml")]
public class EcoTestPage : AutoAdjustableContentPage
{
	public class TestGroup : ObservableCollection<ECUTest>
	{
		public string Title { get; set; } = string.Empty;
	}

	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_39
	{
		internal object[] parentValues;

		internal EcoTestPage root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			NameScope nameScope25 = new NameScope();
			NameScope.SetNameScope(label, nameScope25);
			staticResourceExtension.Key = "SettingsLabelTitle";
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
			{
				Key = "SettingsLabelTitle"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array, 1, length);
			array[0] = label;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[6] { nameScope25, nameScope25, nameScope19, nameScope16, nameScope14, nameScope }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 28)));
			object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
			label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
			bindingExtension.Path = "Title";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
			xmlNamespaceResolver.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_39).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
			label.SetBinding(Label.TextProperty, binding);
			return label;
		}
	}

	private bool wasLoaded;

	private bool loadStarted;

	private volatile bool _subscriptionsAttached;

	private int _extendedUpdateQueued;

	private PID_Status? pidSinceDTC;

	private PID_Status? pidCurrentCycle;

	private EcoTest22F501Adapter? _extendedAdapter;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	private TestGroup TestsSinceDTC { get; set; }

	private TestGroup TestsCurrentCycle { get; set; }

	public ObservableCollection<TestGroup> Groups { get; private set; } = new ObservableCollection<TestGroup>();

	public EcoTestPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\EcoTestPage.xaml.cs", 22);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnEmissionTests");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded && !loadStarted)
		{
			loadStarted = true;
			try
			{
				LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\EcoTestPage.xaml.cs", 50);
				InitializeComponent();
				ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
				ToolbarItems.Add(new ToolbarItem("", "toolbar_info.png", () =>
				{
					DisplayAlert(Title, App.LocalizationManager["EmissionTestsPage_InfoText"], "OK");
				}));
				BoolToStringsVariantsConverter boolToStringsVariantsConverter = (BoolToStringsVariantsConverter)Resources["CompleteConverter"];
				boolToStringsVariantsConverter.FalseValue = App.LocalizationManager["test_NotCompleted"];
				boolToStringsVariantsConverter.TrueValue = App.LocalizationManager["test_Completed"];
				BoolToStringsVariantsConverter boolToStringsVariantsConverter2 = (BoolToStringsVariantsConverter)Resources["AvailableConverter"];
				boolToStringsVariantsConverter2.FalseValue = App.LocalizationManager["test_NotAvailable"];
				boolToStringsVariantsConverter2.TrueValue = App.LocalizationManager["test_Available"];
				TestsSinceDTC = new TestGroup
				{
					Title = App.LocalizationManager["EmissionTestsPage_SinceDTCReset"]
				};
				TestsCurrentCycle = new TestGroup
				{
					Title = App.LocalizationManager["EmissionTestsPage_CurrentDriveCycle"]
				};
				cv.ItemsSource = Groups;
				Init();
				wasLoaded = true;
			}
			finally
			{
				loadStarted = false;
			}
		}
		if (wasLoaded)
		{
			AttachSubscriptions();
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		DetachSubscriptions();
		base.OnNavigatedFrom(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		if (!wasLoaded)
		{
			return;
		}
		cv.InvalidateMeasure();
		foreach (VerticalStackLayout item in cv.GetVisualTreeDescendants().OfType<VerticalStackLayout>())
		{
			item.InvalidateMeasure();
		}
	}

	private void Init()
	{
		_extendedAdapter = EcoTest22F501Adapter.TryCreate(LiveDataPIDModel.PIDCollection);
		if (_extendedAdapter != null)
		{
			Groups.Add(TestsSinceDTC);
		}
		else
		{
			pidSinceDTC = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 2) as PID_Status;
			PID_Status? pID_Status = pidSinceDTC;
			if (pID_Status != null && pID_Status.IsAvailable)
			{
				Groups.Add(TestsSinceDTC);
			}
		}
		pidCurrentCycle = App.OBDReader.CurrentCarData.LiveDataPIDs.FirstOrDefault((PID pID) => pID.Id == 89) as PID_Status;
		PID_Status? pID_Status2 = pidCurrentCycle;
		if (pID_Status2 != null && pID_Status2.IsAvailable)
		{
			Groups.Add(TestsCurrentCycle);
		}
	}

	private void AttachSubscriptions()
	{
		if (_subscriptionsAttached)
		{
			return;
		}
		_subscriptionsAttached = true;
		if (_extendedAdapter != null)
		{
			_extendedAdapter.DataChanged += ExtendedAdapter_DataChanged;
			_extendedAdapter.Start();
			_extendedAdapter.ApplyTo(TestsSinceDTC);
		}
		else
		{
			PID_Status? pID_Status = pidSinceDTC;
			if (pID_Status != null && pID_Status.IsAvailable)
			{
				pidSinceDTC.ValueChanged += PidSinceDTC_ValueChanged;
			}
		}
		PID_Status? pID_Status2 = pidCurrentCycle;
		if (pID_Status2 != null && pID_Status2.IsAvailable)
		{
			pidCurrentCycle.ValueChanged += PidCurrentCycle_ValueChanged;
		}
		MainAppRequestProducer.Delegate = UpdateRequestsDelegate;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private void DetachSubscriptions()
	{
		if (_subscriptionsAttached)
		{
			_subscriptionsAttached = false;
			if (_extendedAdapter != null)
			{
				_extendedAdapter.DataChanged -= ExtendedAdapter_DataChanged;
				_extendedAdapter.Stop();
			}
			if (pidSinceDTC != null)
			{
				pidSinceDTC.ValueChanged -= PidSinceDTC_ValueChanged;
			}
			if (pidCurrentCycle != null)
			{
				pidCurrentCycle.ValueChanged -= PidCurrentCycle_ValueChanged;
			}
			if (MainAppRequestProducer.Delegate?.Target == this)
			{
				MainAppRequestProducer.Delegate = null;
			}
		}
	}

	private void ExtendedAdapter_DataChanged(object? sender, EventArgs e)
	{
		if (Interlocked.Exchange(ref _extendedUpdateQueued, 1) != 0)
		{
			return;
		}
		MainThread.BeginInvokeOnMainThread(() =>
		{
			Interlocked.Exchange(ref _extendedUpdateQueued, 0);
			if (_subscriptionsAttached)
			{
				_extendedAdapter?.ApplyTo(TestsSinceDTC);
			}
		});
	}

	private void PidCurrentCycle_ValueChanged(object sender, PID e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (_subscriptionsAttached && e is PID_Status pID_Status)
			{
				UpdateGroup(TestsCurrentCycle, pID_Status.Value.ECUTests);
			}
		});
	}

	private void PidSinceDTC_ValueChanged(object sender, PID e)
	{
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			if (_subscriptionsAttached && e is PID_Status pID_Status)
			{
				UpdateGroup(TestsSinceDTC, pID_Status.Value.ECUTests);
			}
		});
	}

	private static void UpdateGroup(TestGroup group, IEnumerable<ECUTest>? tests)
	{
		if (tests == null)
		{
			return;
		}
		foreach (ECUTest t2 in tests)
		{
			ECUTest eCUTest = group.FirstOrDefault((ECUTest eCUTest2) => eCUTest2.Name == t2.Name);
			if (eCUTest == null)
			{
				group.Add(t2);
				continue;
			}
			if (eCUTest.Complete != t2.Complete)
			{
				eCUTest.Complete = t2.Complete;
			}
			if (eCUTest.Available != t2.Available)
			{
				eCUTest.Available = t2.Available;
			}
		}
	}

	private void UpdateRequestsDelegate(List<OBDRequest> requests)
	{
		if (_extendedAdapter != null)
		{
			LiveDataPIDModel.GetRequests(_extendedAdapter.RequestPid, requests);
		}
		else
		{
			PID_Status? pID_Status = pidSinceDTC;
			if (pID_Status != null && pID_Status.IsAvailable)
			{
				LiveDataPIDModel.GetRequests(pidSinceDTC, requests);
			}
		}
		PID_Status? pID_Status2 = pidCurrentCycle;
		if (pID_Status2 != null && pID_Status2.IsAvailable)
		{
			LiveDataPIDModel.GetRequests(pidCurrentCycle, requests);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		BoolToColorVariantsConverter boolToColorVariantsConverter = new BoolToColorVariantsConverter();
		BoolToStringsVariantsConverter value = new BoolToStringsVariantsConverter();
		BoolToStringsVariantsConverter value2 = new BoolToStringsVariantsConverter();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid = new Grid();
		EcoTestPage ecoTestPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(ecoTestPage = this) ?? new NameScope());
		NameScope.SetNameScope(ecoTestPage, nameScope);
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		cv = collectionView;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnEmissionTests";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		ecoTestPage.SetBinding(Page.TitleProperty, binding);
		boolToColorVariantsConverter.FalseValue = Colors.Red;
		boolToColorVariantsConverter.TrueValue = Colors.Green;
		ecoTestPage.Resources.Add("ColorConverter", boolToColorVariantsConverter);
		ecoTestPage.Resources.Add("CompleteConverter", value);
		ecoTestPage.Resources.Add("AvailableConverter", value2);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(GroupableItemsView.IsGroupedProperty, true);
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
		object[] array = new object[0 + 4];
		array[0] = dataTemplate;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = ecoTestPage;
		object[] parentValues = array;
		EcoTestPage root = ecoTestPage;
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
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			NameScope nameScope26 = new NameScope();
			NameScope.SetNameScope(label, nameScope26);
			staticResourceExtension.Key = "SettingsLabelTitle";
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
			{
				Key = "SettingsLabelTitle"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array3 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array3, 1, length);
			array3[0] = label;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope26, nameScope26, nameScope20, nameScope17, nameScope15, nameScope2 }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 28)));
			object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
			label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
			bindingExtension.Path = "Title";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("mr", "clr-namespace:MR.Gestures;assembly=MR.Gestures");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
			xmlNamespaceResolver.Add("profiles", "clr-namespace:CarScannerMaui.ProfilesV2");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_39).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
			label.SetBinding(Label.TextProperty, binding2);
			return label;
		};
		collectionView.SetValue(GroupableItemsView.GroupHeaderTemplateProperty, dataTemplate);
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
		object[] array2 = new object[0 + 4];
		array2[0] = dataTemplate2;
		array2[1] = collectionView;
		array2[2] = grid;
		array2[3] = ecoTestPage;
		object[] parentValues2 = array2;
		EcoTestPage root2 = ecoTestPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope24;
			NameScope nameScope3 = _scope25;
			NameScope nameScope4 = _scope26;
			NameScope nameScope5 = _scope27;
			NameScope nameScope6 = _scope28;
			NameScope nameScope7 = _scope29;
			NameScope nameScope8 = _scope30;
			NameScope nameScope9 = _scope31;
			NameScope nameScope10 = _scope32;
			NameScope nameScope11 = _scope33;
			NameScope nameScope12 = _scope34;
			NameScope nameScope13 = _scope35;
			NameScope nameScope14 = _scope36;
			NameScope nameScope15 = _scope37;
			NameScope nameScope16 = _scope38;
			NameScope nameScope17 = _scope39;
			NameScope nameScope18 = _scope40;
			NameScope nameScope19 = _scope41;
			NameScope nameScope20 = _scope42;
			NameScope nameScope21 = _scope43;
			NameScope nameScope22 = _scope44;
			NameScope nameScope23 = _scope45;
			NameScope nameScope24 = _scope46;
			NameScope nameScope25 = _scope47;
			BindingExtension bindingExtension = new BindingExtension();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			SettingsLabel settingsLabel = new SettingsLabel();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
			NameScope nameScope26 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout, nameScope26);
			settingsLabel.transientNamescope = nameScope26;
			grid2.transientNamescope = nameScope26;
			bindingExtension.Path = "Name";
			bindingExtension.TypedBinding = new TypedBinding<ECUTest, string>((ECUTest P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (ECUTest P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<ECUTest, object>, string>[1]
			{
				new Tuple<Func<ECUTest, object>, string>((ECUTest P_0) => P_0, "Name")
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
			settingsLabel.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
			bindingExtension2.Mode = BindingMode.OneWay;
			staticResourceExtension.Key = "AvailableConverter";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "AvailableConverter"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array3 = new object[(length = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array3, 3, length);
			array3[0] = bindingExtension2;
			array3[1] = settingsLabel;
			array3[2] = verticalStackLayout;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope26, nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 29)));
			object converter = staticResourceExtension10.ProvideValue(xamlServiceProvider);
			bindingExtension2.Converter = (IValueConverter)converter;
			bindingExtension2.Path = "Available";
			bindingExtension2.TypedBinding = new TypedBinding<ECUTest, bool>((ECUTest P_0) => (P_0 != null) ? (P_0.Available, true) : default((bool, bool)), null, new Tuple<Func<ECUTest, object>, string>[1]
			{
				new Tuple<Func<ECUTest, object>, string>((ECUTest P_0) => P_0, "Available")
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
			settingsLabel.SetBinding(SettingsItemBase.DescriptionProperty, typedBinding2);
			settingsLabel.SetValue(SettingsItemBase.DescriptionAlignmentProperty, TextAlignment.Start);
			bindingExtension3.Mode = BindingMode.OneWay;
			staticResourceExtension2.Key = "ColorConverter";
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
			{
				Key = "ColorConverter"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length2;
			object[] array4 = new object[(length2 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array4, 3, length2);
			array4[0] = bindingExtension3;
			array4[1] = settingsLabel;
			array4[2] = verticalStackLayout;
			object obj2;
			xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope26, nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 29)));
			object converter2 = staticResourceExtension11.ProvideValue(xamlServiceProvider2);
			bindingExtension3.Converter = (IValueConverter)converter2;
			bindingExtension3.Path = "Complete";
			bindingExtension3.TypedBinding = new TypedBinding<ECUTest, bool>((ECUTest P_0) => (P_0 != null) ? (P_0.Complete, true) : default((bool, bool)), null, new Tuple<Func<ECUTest, object>, string>[1]
			{
				new Tuple<Func<ECUTest, object>, string>((ECUTest P_0) => P_0, "Complete")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension3.TypedBinding;
			settingsLabel.SetBinding(SettingsItemBase.DescriptionColorProperty, typedBinding3);
			staticResourceExtension3.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length3;
			object[] array5 = new object[(length3 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array5, 2, length3);
			array5[0] = settingsLabel;
			array5[1] = verticalStackLayout;
			object obj3;
			xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array5, SettingsItemBase.DescriptionFontSizeProperty, new NameScope[7] { nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			object obj4 = staticResourceExtension12.ProvideValue(xamlServiceProvider3);
			settingsLabel.SetValue(SettingsItemBase.DescriptionFontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
			staticResourceExtension4.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length4;
			object[] array6 = new object[(length4 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array6, 2, length4);
			array6[0] = settingsLabel;
			array6[1] = verticalStackLayout;
			object obj5;
			xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array6, SettingsItemBase.TitleFontSizeProperty, new NameScope[7] { nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 29)));
			object obj6 = staticResourceExtension13.ProvideValue(xamlServiceProvider4);
			settingsLabel.SetValue(SettingsItemBase.TitleFontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			bindingExtension4.Mode = BindingMode.OneWay;
			staticResourceExtension5.Key = "ColorConverter";
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
			{
				Key = "ColorConverter"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length5;
			object[] array7 = new object[(length5 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array7, 3, length5);
			array7[0] = bindingExtension4;
			array7[1] = settingsLabel;
			array7[2] = verticalStackLayout;
			object obj7;
			xamlServiceProvider5.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope26, nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 29)));
			object converter3 = staticResourceExtension14.ProvideValue(xamlServiceProvider5);
			bindingExtension4.Converter = (IValueConverter)converter3;
			bindingExtension4.Path = "Available";
			bindingExtension4.TypedBinding = new TypedBinding<ECUTest, bool>((ECUTest P_0) => (P_0 != null) ? (P_0.Available, true) : default((bool, bool)), null, new Tuple<Func<ECUTest, object>, string>[1]
			{
				new Tuple<Func<ECUTest, object>, string>((ECUTest P_0) => P_0, "Available")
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
			settingsLabel.SetBinding(SettingsLabel.ValueFontColorProperty, typedBinding4);
			staticResourceExtension6.Key = "SubheaderFontSize";
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
			{
				Key = "SubheaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length6;
			object[] array8 = new object[(length6 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array8, 2, length6);
			array8[0] = settingsLabel;
			array8[1] = verticalStackLayout;
			object obj8;
			xamlServiceProvider6.Add(typeFromHandle6, obj8 = new SimpleValueTargetProvider(array8, SettingsLabel.ValueFontSizeProperty, new NameScope[7] { nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 29)));
			object obj9 = staticResourceExtension15.ProvideValue(xamlServiceProvider6);
			settingsLabel.SetValue(SettingsLabel.ValueFontSizeProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? ((object)(double)obj9) : obj9);
			bindingExtension5.Mode = BindingMode.OneWay;
			staticResourceExtension7.Key = "CompleteConverter";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "CompleteConverter"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length7;
			object[] array9 = new object[(length7 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array9, 3, length7);
			array9[0] = bindingExtension5;
			array9[1] = settingsLabel;
			array9[2] = verticalStackLayout;
			object obj10;
			xamlServiceProvider7.Add(typeFromHandle7, obj10 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope26, nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj10);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj10);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 29)));
			object converter4 = staticResourceExtension16.ProvideValue(xamlServiceProvider7);
			bindingExtension5.Converter = (IValueConverter)converter4;
			bindingExtension5.Path = "Complete";
			bindingExtension5.TypedBinding = new TypedBinding<ECUTest, bool>((ECUTest P_0) => (P_0 != null) ? (P_0.Complete, true) : default((bool, bool)), null, new Tuple<Func<ECUTest, object>, string>[1]
			{
				new Tuple<Func<ECUTest, object>, string>((ECUTest P_0) => P_0, "Complete")
			});
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension5.TypedBinding;
			settingsLabel.SetBinding(SettingsLabel.ValueProperty, typedBinding5);
			verticalStackLayout.Children.Add(settingsLabel);
			staticResourceExtension8.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length8;
			object[] array10 = new object[(length8 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array10, 3, length8);
			array10[0] = appThemeBindingExtension;
			array10[1] = grid2;
			array10[2] = verticalStackLayout;
			object obj11;
			xamlServiceProvider8.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope26, nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 31)));
			object dark = staticResourceExtension17.ProvideValue(xamlServiceProvider8);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension9.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length9;
			object[] array11 = new object[(length9 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array11, 3, length9);
			array11[0] = appThemeBindingExtension;
			array11[1] = grid2;
			array11[2] = verticalStackLayout;
			object obj12;
			xamlServiceProvider9.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope26, nameScope26, nameScope26, nameScope26, nameScope21, nameScope17, nameScope15, nameScope2 }, root2));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj12);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj12);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 31)));
			object light = staticResourceExtension18.ProvideValue(xamlServiceProvider9);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 31)));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding2);
			grid2.SetValue(VisualElement.HeightRequestProperty, 2.0);
			verticalStackLayout.Children.Add(grid2);
			return verticalStackLayout;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate2);
		grid.Children.Add(collectionView);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		grid.Children.Add(complexAdViewV);
		ecoTestPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
