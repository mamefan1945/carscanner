using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_Units.xaml")]
public class WelcomePage_Units : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public WelcomePage_Units()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Units.xaml.cs", 12);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Units");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Units.xaml.cs", 33);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Units.xaml.cs", 50);
		btnNext.IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BrandSelectorPage, new BrandSelectorPageNavigationArgs(AppRoutes.WelcomePages.WelcomePage_FuelConsumption));
		await Task.Delay(1000);
		btnNext.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		FuelConsumptionUnits fuelConsumptionUnits = FuelConsumptionUnits.LitersPer100km;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		FuelConsumptionUnits fuelConsumptionUnits2 = FuelConsumptionUnits.KmPerLiter;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		FuelConsumptionUnits fuelConsumptionUnits3 = FuelConsumptionUnits.MilesPerGallon;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem9 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		TranslateExtension translateExtension15 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem10 = new SettingsRadioItem();
		TranslateExtension translateExtension17 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem11 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension18 = new TranslateExtension();
		Label label6 = new Label();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem12 = new SettingsRadioItem();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem13 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		TranslateExtension translateExtension21 = new TranslateExtension();
		Label label7 = new Label();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem14 = new SettingsRadioItem();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem15 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		TranslateExtension translateExtension24 = new TranslateExtension();
		Label label8 = new Label();
		BindingExtension bindingExtension19 = new BindingExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem16 = new SettingsRadioItem();
		BindingExtension bindingExtension20 = new BindingExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem17 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		TranslateExtension translateExtension25 = new TranslateExtension();
		Label label9 = new Label();
		BindingExtension bindingExtension21 = new BindingExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem18 = new SettingsRadioItem();
		BindingExtension bindingExtension22 = new BindingExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem19 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		TranslateExtension translateExtension26 = new TranslateExtension();
		Label label10 = new Label();
		BindingExtension bindingExtension23 = new BindingExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem20 = new SettingsRadioItem();
		BindingExtension bindingExtension24 = new BindingExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem21 = new SettingsRadioItem();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension27 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		WelcomePage_Units welcomePage_Units;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_Units = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_Units, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_Units);
		if (welcomePage_Units.StyleId == null)
		{
			welcomePage_Units.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsRadioItem7.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsRadioItem8.transientNamescope = nameScope;
		settingsRadioItem9.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsRadioItem10.transientNamescope = nameScope;
		settingsRadioItem11.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsRadioItem12.transientNamescope = nameScope;
		settingsRadioItem13.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		settingsRadioItem14.transientNamescope = nameScope;
		settingsRadioItem15.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		settingsRadioItem16.transientNamescope = nameScope;
		settingsRadioItem17.transientNamescope = nameScope;
		label9.transientNamescope = nameScope;
		settingsRadioItem18.transientNamescope = nameScope;
		settingsRadioItem19.transientNamescope = nameScope;
		label10.transientNamescope = nameScope;
		settingsRadioItem20.transientNamescope = nameScope;
		settingsRadioItem21.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		page = welcomePage_Units;
		btnNext = settingsButton;
		translateExtension.Text = "settingsRoot_Units";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_Units.SetBinding(Page.TitleProperty, binding);
		welcomePage_Units.SetValue(BindableObject.BindingContextProperty, current);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = welcomePage_Units;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 34)));
		object obj2 = staticResourceExtension31.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = welcomePage_Units;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(18, 24)));
		object obj4 = staticResourceExtension32.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension2.Text = "settingsUnits_SpeedDistanceTemperatureVolume";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		translateExtension3.Text = "settingsUnits_KM";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Use_km";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Use_km, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Use_km = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Use_km")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding);
		staticResourceExtension3.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = settingsRadioItem;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_Units;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 21)));
		object obj6 = staticResourceExtension33.ProvideValue(xamlServiceProvider3);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension4.Text = "settingsUnits_MILES";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "Use_km";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Use_km, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Use_km = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Use_km")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		staticResourceExtension4.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = settingsRadioItem2;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = welcomePage_Units;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 21)));
		object obj8 = staticResourceExtension34.ProvideValue(xamlServiceProvider4);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = label2;
		array5[1] = verticalStackLayout;
		array5[2] = scrollView;
		array5[3] = grid;
		array5[4] = welcomePage_Units;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 24)));
		object obj10 = staticResourceExtension35.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension5.Text = "settingsUnits_UnitsForFuel";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label2);
		translateExtension6.Text = "settingsUnits_UnitsForFuel_L100km";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "FuelConsumptionUnit";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, FuelConsumptionUnits>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelConsumptionUnit, true) : default((FuelConsumptionUnits, bool)), (SharedSettings P_0, FuelConsumptionUnits P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelConsumptionUnit = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelConsumptionUnit")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding3);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, fuelConsumptionUnits);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		translateExtension7.Text = "settingsUnits_UnitsForFuel_kmL";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding7);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "FuelConsumptionUnit";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, FuelConsumptionUnits>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelConsumptionUnit, true) : default((FuelConsumptionUnits, bool)), (SharedSettings P_0, FuelConsumptionUnits P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelConsumptionUnit = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelConsumptionUnit")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding4);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, fuelConsumptionUnits2);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension8.Text = "settingsUnits_UnitsForFuel_MPG";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "FuelConsumptionUnit";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, FuelConsumptionUnits>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelConsumptionUnit, true) : default((FuelConsumptionUnits, bool)), (SharedSettings P_0, FuelConsumptionUnits P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelConsumptionUnit = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelConsumptionUnit")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding5);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, fuelConsumptionUnits3);
		verticalStackLayout.Children.Add(settingsRadioItem5);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = label3;
		array6[1] = verticalStackLayout;
		array6[2] = scrollView;
		array6[3] = grid;
		array6[4] = welcomePage_Units;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 24)));
		object obj12 = staticResourceExtension36.ProvideValue(xamlServiceProvider6);
		label3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension9.Text = "settingsUnits_Volume";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding9);
		verticalStackLayout.Children.Add(label3);
		translateExtension10.Text = "settingsUnits_Liters";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "UseLitersForVolume";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseLitersForVolume, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseLitersForVolume = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseLitersForVolume")
		});
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension6.TypedBinding;
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		staticResourceExtension7.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = settingsRadioItem6;
		array7[1] = verticalStackLayout;
		array7[2] = scrollView;
		array7[3] = grid;
		array7[4] = welcomePage_Units;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 21)));
		object obj14 = staticResourceExtension37.ProvideValue(xamlServiceProvider7);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		verticalStackLayout.Children.Add(settingsRadioItem6);
		translateExtension11.Text = "settingsUnits_Gallons";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem7.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "UseLitersForVolume";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseLitersForVolume, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseLitersForVolume = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseLitersForVolume")
		});
		bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
		bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
		bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
		bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
		bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
		bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
		bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
		bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension7.TypedBinding;
		settingsRadioItem7.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		staticResourceExtension8.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = settingsRadioItem7;
		array8[1] = verticalStackLayout;
		array8[2] = scrollView;
		array8[3] = grid;
		array8[4] = welcomePage_Units;
		object obj15;
		xamlServiceProvider8.Add(typeFromHandle8, obj15 = new SimpleValueTargetProvider(array8, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 21)));
		object obj16 = staticResourceExtension38.ProvideValue(xamlServiceProvider8);
		settingsRadioItem7.SetValue(SettingsRadioItem.ValueProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		verticalStackLayout.Children.Add(settingsRadioItem7);
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "ShowUSGallonSelector";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowUSGallonSelector, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowUSGallonSelector")
		});
		bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
		bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
		bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
		bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
		bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
		bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
		bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
		bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
		BindingBase typedBinding8 = bindingExtension8.TypedBinding;
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = label4;
		array9[1] = verticalStackLayout;
		array9[2] = scrollView;
		array9[3] = grid;
		array9[4] = welcomePage_Units;
		object obj17;
		xamlServiceProvider9.Add(typeFromHandle9, obj17 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 21)));
		object obj18 = staticResourceExtension39.ProvideValue(xamlServiceProvider9);
		label4.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension12.Text = "settingsUnits_USGallonSelector";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding12);
		verticalStackLayout.Children.Add(label4);
		translateExtension13.Text = "settingsUnits_USGallonSelector_US";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsRadioItem8.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "UseUSGallon";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseUSGallon, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseUSGallon = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseUSGallon")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension9.TypedBinding;
		settingsRadioItem8.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding9);
		bindingExtension10.Mode = BindingMode.OneWay;
		bindingExtension10.Path = "ShowUSGallonSelector";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowUSGallonSelector, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowUSGallonSelector")
		});
		bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
		bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
		bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
		bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
		bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
		bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
		bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
		bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension10.TypedBinding;
		settingsRadioItem8.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		staticResourceExtension10.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = settingsRadioItem8;
		array10[1] = verticalStackLayout;
		array10[2] = scrollView;
		array10[3] = grid;
		array10[4] = welcomePage_Units;
		object obj19;
		xamlServiceProvider10.Add(typeFromHandle10, obj19 = new SimpleValueTargetProvider(array10, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 21)));
		object obj20 = staticResourceExtension40.ProvideValue(xamlServiceProvider10);
		settingsRadioItem8.SetValue(SettingsRadioItem.ValueProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		verticalStackLayout.Children.Add(settingsRadioItem8);
		translateExtension14.Text = "settingsUnits_USGallonSelector_Imperial";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsRadioItem9.SetBinding(SettingsItemBase.TitleProperty, binding14);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "UseUSGallon";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseUSGallon, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseUSGallon = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseUSGallon")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding11 = bindingExtension11.TypedBinding;
		settingsRadioItem9.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding11);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "ShowUSGallonSelector";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowUSGallonSelector, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowUSGallonSelector")
		});
		bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
		bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
		bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
		bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
		bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
		bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
		bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
		bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension12.TypedBinding;
		settingsRadioItem9.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		staticResourceExtension11.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = settingsRadioItem9;
		array11[1] = verticalStackLayout;
		array11[2] = scrollView;
		array11[3] = grid;
		array11[4] = welcomePage_Units;
		object obj21;
		xamlServiceProvider11.Add(typeFromHandle11, obj21 = new SimpleValueTargetProvider(array11, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 21)));
		object obj22 = staticResourceExtension41.ProvideValue(xamlServiceProvider11);
		settingsRadioItem9.SetValue(SettingsRadioItem.ValueProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		verticalStackLayout.Children.Add(settingsRadioItem9);
		staticResourceExtension12.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = label5;
		array12[1] = verticalStackLayout;
		array12[2] = scrollView;
		array12[3] = grid;
		array12[4] = welcomePage_Units;
		object obj23;
		xamlServiceProvider12.Add(typeFromHandle12, obj23 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(68, 24)));
		object obj24 = staticResourceExtension42.ProvideValue(xamlServiceProvider12);
		label5.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		translateExtension15.Text = "settingsUnits_PressureUnits";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding15);
		verticalStackLayout.Children.Add(label5);
		translateExtension16.Text = "settingsUnits_PressureUnits_kpa";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsRadioItem10.SetBinding(SettingsItemBase.TitleProperty, binding16);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "Pressure_use_kpa";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Pressure_use_kpa, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Pressure_use_kpa = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Pressure_use_kpa")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding13 = bindingExtension13.TypedBinding;
		settingsRadioItem10.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding13);
		staticResourceExtension13.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 5];
		array13[0] = settingsRadioItem10;
		array13[1] = verticalStackLayout;
		array13[2] = scrollView;
		array13[3] = grid;
		array13[4] = welcomePage_Units;
		object obj25;
		xamlServiceProvider13.Add(typeFromHandle13, obj25 = new SimpleValueTargetProvider(array13, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(72, 21)));
		object obj26 = staticResourceExtension43.ProvideValue(xamlServiceProvider13);
		settingsRadioItem10.SetValue(SettingsRadioItem.ValueProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		verticalStackLayout.Children.Add(settingsRadioItem10);
		translateExtension17.Text = "settingsUnits_PressureUnits_psi";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsRadioItem11.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "Pressure_use_kpa";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Pressure_use_kpa, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Pressure_use_kpa = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Pressure_use_kpa")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension14.TypedBinding;
		settingsRadioItem11.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding14);
		staticResourceExtension14.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = settingsRadioItem11;
		array14[1] = verticalStackLayout;
		array14[2] = scrollView;
		array14[3] = grid;
		array14[4] = welcomePage_Units;
		object obj27;
		xamlServiceProvider14.Add(typeFromHandle14, obj27 = new SimpleValueTargetProvider(array14, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 21)));
		object obj28 = staticResourceExtension44.ProvideValue(xamlServiceProvider14);
		settingsRadioItem11.SetValue(SettingsRadioItem.ValueProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		verticalStackLayout.Children.Add(settingsRadioItem11);
		staticResourceExtension15.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = label6;
		array15[1] = verticalStackLayout;
		array15[2] = scrollView;
		array15[3] = grid;
		array15[4] = welcomePage_Units;
		object obj29;
		xamlServiceProvider15.Add(typeFromHandle15, obj29 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 24)));
		object obj30 = staticResourceExtension45.ProvideValue(xamlServiceProvider15);
		label6.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		translateExtension18.Text = "settingsUnits_FlowUnits";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding18);
		verticalStackLayout.Children.Add(label6);
		translateExtension19.Text = "settingsUnits_FlowUnits_gsec";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsRadioItem12.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "Flow_use_grams_sec";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Flow_use_grams_sec, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Flow_use_grams_sec = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Flow_use_grams_sec")
		});
		bindingExtension15.TypedBinding.Mode = bindingExtension15.Mode;
		bindingExtension15.TypedBinding.Converter = bindingExtension15.Converter;
		bindingExtension15.TypedBinding.ConverterParameter = bindingExtension15.ConverterParameter;
		bindingExtension15.TypedBinding.StringFormat = bindingExtension15.StringFormat;
		bindingExtension15.TypedBinding.Source = bindingExtension15.Source;
		bindingExtension15.TypedBinding.UpdateSourceEventName = bindingExtension15.UpdateSourceEventName;
		bindingExtension15.TypedBinding.FallbackValue = bindingExtension15.FallbackValue;
		bindingExtension15.TypedBinding.TargetNullValue = bindingExtension15.TargetNullValue;
		BindingBase typedBinding15 = bindingExtension15.TypedBinding;
		settingsRadioItem12.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding15);
		staticResourceExtension16.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 5];
		array16[0] = settingsRadioItem12;
		array16[1] = verticalStackLayout;
		array16[2] = scrollView;
		array16[3] = grid;
		array16[4] = welcomePage_Units;
		object obj31;
		xamlServiceProvider16.Add(typeFromHandle16, obj31 = new SimpleValueTargetProvider(array16, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 21)));
		object obj32 = staticResourceExtension46.ProvideValue(xamlServiceProvider16);
		settingsRadioItem12.SetValue(SettingsRadioItem.ValueProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? obj32 : obj32);
		verticalStackLayout.Children.Add(settingsRadioItem12);
		translateExtension20.Text = "settingsUnits_FlowUnits_kgh";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsRadioItem13.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "Flow_use_grams_sec";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Flow_use_grams_sec, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Flow_use_grams_sec = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Flow_use_grams_sec")
		});
		bindingExtension16.TypedBinding.Mode = bindingExtension16.Mode;
		bindingExtension16.TypedBinding.Converter = bindingExtension16.Converter;
		bindingExtension16.TypedBinding.ConverterParameter = bindingExtension16.ConverterParameter;
		bindingExtension16.TypedBinding.StringFormat = bindingExtension16.StringFormat;
		bindingExtension16.TypedBinding.Source = bindingExtension16.Source;
		bindingExtension16.TypedBinding.UpdateSourceEventName = bindingExtension16.UpdateSourceEventName;
		bindingExtension16.TypedBinding.FallbackValue = bindingExtension16.FallbackValue;
		bindingExtension16.TypedBinding.TargetNullValue = bindingExtension16.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension16.TypedBinding;
		settingsRadioItem13.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding16);
		staticResourceExtension17.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = settingsRadioItem13;
		array17[1] = verticalStackLayout;
		array17[2] = scrollView;
		array17[3] = grid;
		array17[4] = welcomePage_Units;
		object obj33;
		xamlServiceProvider17.Add(typeFromHandle17, obj33 = new SimpleValueTargetProvider(array17, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 21)));
		object obj34 = staticResourceExtension47.ProvideValue(xamlServiceProvider17);
		settingsRadioItem13.SetValue(SettingsRadioItem.ValueProperty, (obj34 == null || !typeof(BindingBase).IsAssignableFrom(obj34.GetType())) ? obj34 : obj34);
		verticalStackLayout.Children.Add(settingsRadioItem13);
		staticResourceExtension18.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 5];
		array18[0] = label7;
		array18[1] = verticalStackLayout;
		array18[2] = scrollView;
		array18[3] = grid;
		array18[4] = welcomePage_Units;
		object obj35;
		xamlServiceProvider18.Add(typeFromHandle18, obj35 = new SimpleValueTargetProvider(array18, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 24)));
		object obj36 = staticResourceExtension48.ProvideValue(xamlServiceProvider18);
		label7.SetValue(VisualElement.StyleProperty, (obj36 == null || !typeof(BindingBase).IsAssignableFrom(obj36.GetType())) ? obj36 : obj36);
		translateExtension21.Text = "settingsUnits_TemperatureUnits";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding21);
		verticalStackLayout.Children.Add(label7);
		translateExtension22.Text = "settingsUnits_TemperatureUnits_C";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsRadioItem14.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "Use_celcium";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Use_celcium, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Use_celcium = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Use_celcium")
		});
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension17.TypedBinding;
		settingsRadioItem14.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding17);
		staticResourceExtension19.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 5];
		array19[0] = settingsRadioItem14;
		array19[1] = verticalStackLayout;
		array19[2] = scrollView;
		array19[3] = grid;
		array19[4] = welcomePage_Units;
		object obj37;
		xamlServiceProvider19.Add(typeFromHandle19, obj37 = new SimpleValueTargetProvider(array19, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 21)));
		object obj38 = staticResourceExtension49.ProvideValue(xamlServiceProvider19);
		settingsRadioItem14.SetValue(SettingsRadioItem.ValueProperty, (obj38 == null || !typeof(BindingBase).IsAssignableFrom(obj38.GetType())) ? obj38 : obj38);
		verticalStackLayout.Children.Add(settingsRadioItem14);
		translateExtension23.Text = "settingsUnits_TemperatureUnits_F";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsRadioItem15.SetBinding(SettingsItemBase.TitleProperty, binding23);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "Use_celcium";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.Use_celcium, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Use_celcium = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Use_celcium")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension18.TypedBinding;
		settingsRadioItem15.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding18);
		staticResourceExtension20.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 5];
		array20[0] = settingsRadioItem15;
		array20[1] = verticalStackLayout;
		array20[2] = scrollView;
		array20[3] = grid;
		array20[4] = welcomePage_Units;
		object obj39;
		xamlServiceProvider20.Add(typeFromHandle20, obj39 = new SimpleValueTargetProvider(array20, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 21)));
		object obj40 = staticResourceExtension50.ProvideValue(xamlServiceProvider20);
		settingsRadioItem15.SetValue(SettingsRadioItem.ValueProperty, (obj40 == null || !typeof(BindingBase).IsAssignableFrom(obj40.GetType())) ? obj40 : obj40);
		verticalStackLayout.Children.Add(settingsRadioItem15);
		staticResourceExtension21.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 5];
		array21[0] = label8;
		array21[1] = verticalStackLayout;
		array21[2] = scrollView;
		array21[3] = grid;
		array21[4] = welcomePage_Units;
		object obj41;
		xamlServiceProvider21.Add(typeFromHandle21, obj41 = new SimpleValueTargetProvider(array21, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(100, 24)));
		object obj42 = staticResourceExtension51.ProvideValue(xamlServiceProvider21);
		label8.SetValue(VisualElement.StyleProperty, (obj42 == null || !typeof(BindingBase).IsAssignableFrom(obj42.GetType())) ? obj42 : obj42);
		translateExtension24.Text = "settingsUnits_AccelerationUnits";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		label8.SetBinding(Label.TextProperty, binding24);
		verticalStackLayout.Children.Add(label8);
		settingsRadioItem16.SetValue(SettingsItemBase.TitleProperty, "g");
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "AccelerationUseG";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AccelerationUseG, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AccelerationUseG = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AccelerationUseG")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		settingsRadioItem16.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding19);
		staticResourceExtension22.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 5];
		array22[0] = settingsRadioItem16;
		array22[1] = verticalStackLayout;
		array22[2] = scrollView;
		array22[3] = grid;
		array22[4] = welcomePage_Units;
		object obj43;
		xamlServiceProvider22.Add(typeFromHandle22, obj43 = new SimpleValueTargetProvider(array22, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 21)));
		object obj44 = staticResourceExtension52.ProvideValue(xamlServiceProvider22);
		settingsRadioItem16.SetValue(SettingsRadioItem.ValueProperty, (obj44 == null || !typeof(BindingBase).IsAssignableFrom(obj44.GetType())) ? obj44 : obj44);
		verticalStackLayout.Children.Add(settingsRadioItem16);
		settingsRadioItem17.SetValue(SettingsItemBase.TitleProperty, "m/sec^2");
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "AccelerationUseG";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AccelerationUseG, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AccelerationUseG = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AccelerationUseG")
		});
		bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
		bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
		bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
		bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
		bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
		bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
		bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
		bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension20.TypedBinding;
		settingsRadioItem17.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding20);
		staticResourceExtension23.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 5];
		array23[0] = settingsRadioItem17;
		array23[1] = verticalStackLayout;
		array23[2] = scrollView;
		array23[3] = grid;
		array23[4] = welcomePage_Units;
		object obj45;
		xamlServiceProvider23.Add(typeFromHandle23, obj45 = new SimpleValueTargetProvider(array23, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 21)));
		object obj46 = staticResourceExtension53.ProvideValue(xamlServiceProvider23);
		settingsRadioItem17.SetValue(SettingsRadioItem.ValueProperty, (obj46 == null || !typeof(BindingBase).IsAssignableFrom(obj46.GetType())) ? obj46 : obj46);
		verticalStackLayout.Children.Add(settingsRadioItem17);
		staticResourceExtension24.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 5];
		array24[0] = label9;
		array24[1] = verticalStackLayout;
		array24[2] = scrollView;
		array24[3] = grid;
		array24[4] = welcomePage_Units;
		object obj47;
		xamlServiceProvider24.Add(typeFromHandle24, obj47 = new SimpleValueTargetProvider(array24, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj47);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj47);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 24)));
		object obj48 = staticResourceExtension54.ProvideValue(xamlServiceProvider24);
		label9.SetValue(VisualElement.StyleProperty, (obj48 == null || !typeof(BindingBase).IsAssignableFrom(obj48.GetType())) ? obj48 : obj48);
		translateExtension25.Text = "settingsUnits_PowerUnits";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		label9.SetBinding(Label.TextProperty, binding25);
		verticalStackLayout.Children.Add(label9);
		settingsRadioItem18.SetValue(SettingsItemBase.TitleProperty, "hp");
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "UseHoursePower";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseHoursePower, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseHoursePower = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseHoursePower")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension21.TypedBinding;
		settingsRadioItem18.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding21);
		staticResourceExtension25.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 5];
		array25[0] = settingsRadioItem18;
		array25[1] = verticalStackLayout;
		array25[2] = scrollView;
		array25[3] = grid;
		array25[4] = welcomePage_Units;
		object obj49;
		xamlServiceProvider25.Add(typeFromHandle25, obj49 = new SimpleValueTargetProvider(array25, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj49);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj49);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
		object obj50 = staticResourceExtension55.ProvideValue(xamlServiceProvider25);
		settingsRadioItem18.SetValue(SettingsRadioItem.ValueProperty, (obj50 == null || !typeof(BindingBase).IsAssignableFrom(obj50.GetType())) ? obj50 : obj50);
		verticalStackLayout.Children.Add(settingsRadioItem18);
		settingsRadioItem19.SetValue(SettingsItemBase.TitleProperty, "kW");
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "UseHoursePower";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseHoursePower, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseHoursePower = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseHoursePower")
		});
		bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
		bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
		bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
		bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
		bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
		bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
		bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
		bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension22.TypedBinding;
		settingsRadioItem19.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding22);
		staticResourceExtension26.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 5];
		array26[0] = settingsRadioItem19;
		array26[1] = verticalStackLayout;
		array26[2] = scrollView;
		array26[3] = grid;
		array26[4] = welcomePage_Units;
		object obj51;
		xamlServiceProvider26.Add(typeFromHandle26, obj51 = new SimpleValueTargetProvider(array26, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj51);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj51);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(118, 21)));
		object obj52 = staticResourceExtension56.ProvideValue(xamlServiceProvider26);
		settingsRadioItem19.SetValue(SettingsRadioItem.ValueProperty, (obj52 == null || !typeof(BindingBase).IsAssignableFrom(obj52.GetType())) ? obj52 : obj52);
		verticalStackLayout.Children.Add(settingsRadioItem19);
		staticResourceExtension27.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 5];
		array27[0] = label10;
		array27[1] = verticalStackLayout;
		array27[2] = scrollView;
		array27[3] = grid;
		array27[4] = welcomePage_Units;
		object obj53;
		xamlServiceProvider27.Add(typeFromHandle27, obj53 = new SimpleValueTargetProvider(array27, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj53);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj53);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 24)));
		object obj54 = staticResourceExtension57.ProvideValue(xamlServiceProvider27);
		label10.SetValue(VisualElement.StyleProperty, (obj54 == null || !typeof(BindingBase).IsAssignableFrom(obj54.GetType())) ? obj54 : obj54);
		translateExtension26.Text = "settingsUnits_TorqueUnits";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		label10.SetBinding(Label.TextProperty, binding26);
		verticalStackLayout.Children.Add(label10);
		settingsRadioItem20.SetValue(SettingsItemBase.TitleProperty, "Nm");
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "UseNmForTorque";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseNmForTorque, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseNmForTorque = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseNmForTorque")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension23.TypedBinding;
		settingsRadioItem20.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding23);
		staticResourceExtension28.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 5];
		array28[0] = settingsRadioItem20;
		array28[1] = verticalStackLayout;
		array28[2] = scrollView;
		array28[3] = grid;
		array28[4] = welcomePage_Units;
		object obj55;
		xamlServiceProvider28.Add(typeFromHandle28, obj55 = new SimpleValueTargetProvider(array28, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj55);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj55);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 21)));
		object obj56 = staticResourceExtension58.ProvideValue(xamlServiceProvider28);
		settingsRadioItem20.SetValue(SettingsRadioItem.ValueProperty, (obj56 == null || !typeof(BindingBase).IsAssignableFrom(obj56.GetType())) ? obj56 : obj56);
		verticalStackLayout.Children.Add(settingsRadioItem20);
		settingsRadioItem21.SetValue(SettingsItemBase.TitleProperty, "ft*lbs");
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "UseNmForTorque";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseNmForTorque, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseNmForTorque = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseNmForTorque")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		settingsRadioItem21.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding24);
		staticResourceExtension29.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 5];
		array29[0] = settingsRadioItem21;
		array29[1] = verticalStackLayout;
		array29[2] = scrollView;
		array29[3] = grid;
		array29[4] = welcomePage_Units;
		object obj57;
		xamlServiceProvider29.Add(typeFromHandle29, obj57 = new SimpleValueTargetProvider(array29, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj57);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj57);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(128, 21)));
		object obj58 = staticResourceExtension59.ProvideValue(xamlServiceProvider29);
		settingsRadioItem21.SetValue(SettingsRadioItem.ValueProperty, (obj58 == null || !typeof(BindingBase).IsAssignableFrom(obj58.GetType())) ? obj58 : obj58);
		verticalStackLayout.Children.Add(settingsRadioItem21);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension27.Text = "common_Next";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding27);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension30.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 3];
		array30[0] = settingsButton;
		array30[1] = grid;
		array30[2] = welcomePage_Units;
		object obj59;
		xamlServiceProvider30.Add(typeFromHandle30, obj59 = new SimpleValueTargetProvider(array30, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_Units));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj59);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj59);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(136, 13)));
		object obj60 = staticResourceExtension60.ProvideValue(xamlServiceProvider30);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj60 == null || !typeof(BindingBase).IsAssignableFrom(obj60.GetType())) ? obj60 : obj60);
		settingsButton.Tapped += welcomePage_Units.btnNext_Tapped;
		grid.Children.Add(settingsButton);
		welcomePage_Units.SetValue(ContentPage.ContentProperty, grid);
	}
}
