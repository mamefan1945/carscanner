using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using CommunityToolkit.Maui.Converters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_FuelConsumption.xaml")]
public class WelcomePage_FuelConsumption : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public WelcomePage_FuelConsumption()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_FuelConsumption.xaml.cs", 14);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_FuelConsumption");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_FuelConsumption.xaml.cs", 35);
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
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_FuelConsumption.xaml.cs", 51);
		btnNext.IsEnabled = false;
		RegionInfo regionInfo;
		try
		{
			regionInfo = RegionInfo.CurrentRegion;
		}
		catch (Exception)
		{
			regionInfo = null;
		}
		string[] array = new string[30]
		{
			"AT", "BE", "BG", "CY", "CZ", "DE", "DK", "ES", "EE", "FI",
			"FR", "GB", "GR", "HR", "HU", "IE", "IT", "LT", "LU", "LV",
			"MT", "NL", "PL", "PT", "RO", "SK", "SI", "SE", "UK", "US"
		};
		bool flag = false;
		bool adsProductPurchased = SharedSettings.Current.AdsProductPurchased;
		bool flag2 = regionInfo == null || array.Contains(regionInfo.TwoLetterISORegionName);
		bool flag3 = OperatingSystem.IsIOS();
		if (adsProductPurchased)
		{
			flag = false;
		}
		else if (flag3 && PlatformHelper.IOSService.TrackingRequestHelper_ShouldRequestTracking())
		{
			flag = true;
		}
		else if (flag2)
		{
			flag = true;
		}
		if (PlatformHelper.AppMarket == Markets.RUS)
		{
			flag = false;
		}
		if (PlatformHelper.AppMarket == Markets.GooglePlay && !adsProductPurchased)
		{
			PlatformHelper.CommonService.DisplayUMPConsentRequest();
			flag = false;
		}
		if (!flag)
		{
			await AppNavigation.SetRootPageAsync(new SimpleMainPage());
		}
		else
		{
			await AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_Privacy);
		}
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
		FuelTypeConverter value = new FuelTypeConverter();
		FuelPriceConverter value2 = new FuelPriceConverter();
		CustomFuelToTrueConverter value3 = new CustomFuelToTrueConverter();
		FuelTypes fuelTypes = FuelTypes.Gasoline;
		FuelTypes fuelTypes2 = FuelTypes.Diesel;
		FuelTypes fuelTypes3 = FuelTypes.Ethanol;
		FuelTypes fuelTypes4 = FuelTypes.Methanol;
		FuelTypes fuelTypes5 = FuelTypes.Propan;
		FuelTypes fuelTypes6 = FuelTypes.Methan;
		FuelTypes fuelTypes7 = FuelTypes.FlexFuelOBDII;
		FuelTypes fuelTypes8 = FuelTypes.Custom;
		EnumToBoolConverter enumToBoolConverter = new EnumToBoolConverter();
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
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		FuelTypes fuelTypes9 = FuelTypes.Gasoline;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		FuelTypes fuelTypes10 = FuelTypes.Diesel;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		FuelTypes fuelTypes11 = FuelTypes.EvNoFuel;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		FuelTypes fuelTypes12 = FuelTypes.Ethanol;
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		FuelTypes fuelTypes13 = FuelTypes.Methanol;
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		FuelTypes fuelTypes14 = FuelTypes.Propan;
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		FuelTypes fuelTypes15 = FuelTypes.Methan;
		SettingsRadioItem settingsRadioItem9 = new SettingsRadioItem();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		FuelTypes fuelTypes16 = FuelTypes.FlexFuelOBDII;
		SettingsRadioItem settingsRadioItem10 = new SettingsRadioItem();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		FuelTypes fuelTypes17 = FuelTypes.Custom;
		SettingsRadioItem settingsRadioItem11 = new SettingsRadioItem();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension16 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension17 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension18 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension20 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		TranslateExtension translateExtension23 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		Type typeFromHandle = typeof(double);
		double num = 0.1;
		double num2 = 0.2;
		double num3 = 0.3;
		double num4 = 0.4;
		double num5 = 0.5;
		double num6 = 0.6;
		double num7 = 0.7;
		double num8 = 0.8;
		double num9 = 0.9;
		double num10 = 1.0;
		double num11 = 1.1;
		double num12 = 1.2;
		double num13 = 1.3;
		double num14 = 1.4;
		double num15 = 1.5;
		double num16 = 1.6;
		double num17 = 1.7;
		double num18 = 1.8;
		double num19 = 1.9;
		double num20 = 2.0;
		double num21 = 2.1;
		double num22 = 2.2;
		double num23 = 2.3;
		double num24 = 2.4;
		double num25 = 2.5;
		double num26 = 2.6;
		double num27 = 2.7;
		double num28 = 2.8;
		double num29 = 2.9;
		double num30 = 3.0;
		double num31 = 3.1;
		double num32 = 3.2;
		double num33 = 3.3;
		double num34 = 3.4;
		double num35 = 3.5;
		double num36 = 3.6;
		double num37 = 3.7;
		double num38 = 3.8;
		double num39 = 3.9;
		double num40 = 4.0;
		double num41 = 4.1;
		double num42 = 4.2;
		double num43 = 4.3;
		double num44 = 4.4;
		double num45 = 4.5;
		double num46 = 4.6;
		double num47 = 4.7;
		double num48 = 4.8;
		double num49 = 4.9;
		double num50 = 5.0;
		double num51 = 5.1;
		double num52 = 5.2;
		double num53 = 5.3;
		double num54 = 5.4;
		double num55 = 5.5;
		double num56 = 5.6;
		double num57 = 5.7;
		double num58 = 5.8;
		double num59 = 5.9;
		double num60 = 6.0;
		double num61 = 6.1;
		double num62 = 6.2;
		double num63 = 6.3;
		double num64 = 6.4;
		double num65 = 6.5;
		double num66 = 6.6;
		double num67 = 6.7;
		double num68 = 6.8;
		double num69 = 6.9;
		double num70 = 7.0;
		double num71 = 7.1;
		double num72 = 7.2;
		double num73 = 7.3;
		double num74 = 7.4;
		double num75 = 7.5;
		double num76 = 7.6;
		double num77 = 7.7;
		double num78 = 7.8;
		double num79 = 7.9;
		double num80 = 8.0;
		double num81 = 8.1;
		double num82 = 8.2;
		double num83 = 8.3;
		double num84 = 8.4;
		double num85 = 8.5;
		double num86 = 8.6;
		double num87 = 8.7;
		double num88 = 8.8;
		double num89 = 8.9;
		double num90 = 9.0;
		double num91 = 9.1;
		double num92 = 9.2;
		double num93 = 9.3;
		double num94 = 9.4;
		double num95 = 9.5;
		double num96 = 9.6;
		double num97 = 9.7;
		double num98 = 9.8;
		double num99 = 9.9;
		double num100 = 10.0;
		double num101 = 10.1;
		double num102 = 10.2;
		double num103 = 10.3;
		double num104 = 10.4;
		double num105 = 10.5;
		double num106 = 10.6;
		double num107 = 10.7;
		double num108 = 10.8;
		double num109 = 10.9;
		double num110 = 11.0;
		double num111 = 11.1;
		double num112 = 11.2;
		double num113 = 11.3;
		double num114 = 11.4;
		double num115 = 11.5;
		double num116 = 11.6;
		double num117 = 11.7;
		double num118 = 11.8;
		double num119 = 11.9;
		double num120 = 12.0;
		double num121 = 12.1;
		double num122 = 12.2;
		double num123 = 12.3;
		double num124 = 12.4;
		double num125 = 12.5;
		double num126 = 12.6;
		double num127 = 12.7;
		double num128 = 12.8;
		double num129 = 12.9;
		double[] value4 = new double[129]
		{
			num, num2, num3, num4, num5, num6, num7, num8, num9, num10,
			num11, num12, num13, num14, num15, num16, num17, num18, num19, num20,
			num21, num22, num23, num24, num25, num26, num27, num28, num29, num30,
			num31, num32, num33, num34, num35, num36, num37, num38, num39, num40,
			num41, num42, num43, num44, num45, num46, num47, num48, num49, num50,
			num51, num52, num53, num54, num55, num56, num57, num58, num59, num60,
			num61, num62, num63, num64, num65, num66, num67, num68, num69, num70,
			num71, num72, num73, num74, num75, num76, num77, num78, num79, num80,
			num81, num82, num83, num84, num85, num86, num87, num88, num89, num90,
			num91, num92, num93, num94, num95, num96, num97, num98, num99, num100,
			num101, num102, num103, num104, num105, num106, num107, num108, num109, num110,
			num111, num112, num113, num114, num115, num116, num117, num118, num119, num120,
			num121, num122, num123, num124, num125, num126, num127, num128, num129
		};
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension24 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		Type typeFromHandle2 = typeof(int);
		int num130 = 1;
		int num131 = 2;
		int num132 = 3;
		int num133 = 4;
		int num134 = 5;
		int num135 = 6;
		int num136 = 7;
		int num137 = 8;
		int num138 = 9;
		int num139 = 10;
		int num140 = 11;
		int num141 = 12;
		int num142 = 13;
		int num143 = 14;
		int num144 = 15;
		int num145 = 16;
		int[] value5 = new int[16]
		{
			num130, num131, num132, num133, num134, num135, num136, num137, num138, num139,
			num140, num141, num142, num143, num144, num145
		};
		SettingsPicker settingsPicker2 = new SettingsPicker();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension25 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		WelcomePage_FuelConsumption welcomePage_FuelConsumption;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_FuelConsumption = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_FuelConsumption, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_FuelConsumption);
		if (welcomePage_FuelConsumption.StyleId == null)
		{
			welcomePage_FuelConsumption.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsRadioItem7.transientNamescope = nameScope;
		settingsRadioItem8.transientNamescope = nameScope;
		settingsRadioItem9.transientNamescope = nameScope;
		settingsRadioItem10.transientNamescope = nameScope;
		settingsRadioItem11.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		page = welcomePage_FuelConsumption;
		btnNext = settingsButton;
		translateExtension.Text = "settingsRoot_FuelConsumption";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_FuelConsumption.SetBinding(Page.TitleProperty, binding);
		welcomePage_FuelConsumption.SetValue(BindableObject.BindingContextProperty, current);
		welcomePage_FuelConsumption.Resources.Add("FuelTypeConverter", value);
		welcomePage_FuelConsumption.Resources.Add("FuelPriceConverter", value2);
		welcomePage_FuelConsumption.Resources.Add("CustomFuelToTrueConverter", value3);
		enumToBoolConverter.TrueValues.Add(fuelTypes);
		enumToBoolConverter.TrueValues.Add(fuelTypes2);
		enumToBoolConverter.TrueValues.Add(fuelTypes3);
		enumToBoolConverter.TrueValues.Add(fuelTypes4);
		enumToBoolConverter.TrueValues.Add(fuelTypes5);
		enumToBoolConverter.TrueValues.Add(fuelTypes6);
		enumToBoolConverter.TrueValues.Add(fuelTypes7);
		enumToBoolConverter.TrueValues.Add(fuelTypes8);
		ICommunityToolkitValueConverter value6 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter).ProvideValue((IServiceProvider)null);
		welcomePage_FuelConsumption.Resources.Add("CombustionEngineFuelTypeToTrueConverter", value6);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2;
		int num146;
		object[] array = (array2 = new object[(num146 = 0) + 4]);
		array[0] = verticalStackLayout2;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = welcomePage_FuelConsumption;
		object obj;
		xamlServiceProvider.Add(typeFromHandle3, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 34)));
		object obj2 = staticResourceExtension19.ProvideValue(xamlServiceProvider);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4;
		int num147;
		object[] array3 = (array4 = new object[(num147 = 0) + 5]);
		array3[0] = label;
		array3[1] = verticalStackLayout2;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_FuelConsumption;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle4, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 24)));
		object obj4 = staticResourceExtension20.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension2.Text = "settingsFuel_FuelConsumptionMode";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout2.Children.Add(label);
		translateExtension3.Text = "settingsFuel_RecordFuelConsumptionWhenSelected";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "AlwaysRecordFuelConsumption";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AlwaysRecordFuelConsumption, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AlwaysRecordFuelConsumption = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AlwaysRecordFuelConsumption")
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
		staticResourceExtension3.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6;
		int num148;
		object[] array5 = (array6 = new object[(num148 = 0) + 5]);
		array5[0] = settingsRadioItem;
		array5[1] = verticalStackLayout2;
		array5[2] = scrollView;
		array5[3] = grid;
		array5[4] = welcomePage_FuelConsumption;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array5, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 21)));
		object obj6 = staticResourceExtension21.ProvideValue(xamlServiceProvider3);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		verticalStackLayout2.Children.Add(settingsRadioItem);
		translateExtension4.Text = "settingsFuel_AlwaysRecordFuel";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "AlwaysRecordFuelConsumption";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AlwaysRecordFuelConsumption, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AlwaysRecordFuelConsumption = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AlwaysRecordFuelConsumption")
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
		staticResourceExtension4.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array8;
		int num149;
		object[] array7 = (array8 = new object[(num149 = 0) + 5]);
		array7[0] = settingsRadioItem2;
		array7[1] = verticalStackLayout2;
		array7[2] = scrollView;
		array7[3] = grid;
		array7[4] = welcomePage_FuelConsumption;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array7, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 21)));
		object obj8 = staticResourceExtension22.ProvideValue(xamlServiceProvider4);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		verticalStackLayout2.Children.Add(settingsRadioItem2);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "AlwaysRecordFuelConsumption";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AlwaysRecordFuelConsumption, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AlwaysRecordFuelConsumption")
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
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		staticResourceExtension5.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array10;
		int num150;
		object[] array9 = (array10 = new object[(num150 = 0) + 5]);
		array9[0] = label2;
		array9[1] = verticalStackLayout2;
		array9[2] = scrollView;
		array9[3] = grid;
		array9[4] = welcomePage_FuelConsumption;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 21)));
		object obj10 = staticResourceExtension23.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension5.Text = "settingsFuel_AlwaysRecordFuelWarning";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding5);
		staticResourceExtension6.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array12;
		int num151;
		object[] array11 = (array12 = new object[(num151 = 0) + 6]);
		array11[0] = appThemeBindingExtension;
		array11[1] = label2;
		array11[2] = verticalStackLayout2;
		array11[3] = scrollView;
		array11[4] = grid;
		array11[5] = welcomePage_FuelConsumption;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 21)));
		object light = staticResourceExtension24.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Light = light;
		staticResourceExtension7.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array14;
		int num152;
		object[] array13 = (array14 = new object[(num152 = 0) + 6]);
		array13[0] = appThemeBindingExtension;
		array13[1] = label2;
		array13[2] = verticalStackLayout2;
		array13[3] = scrollView;
		array13[4] = grid;
		array13[5] = welcomePage_FuelConsumption;
		object obj12;
		xamlServiceProvider7.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 21)));
		object dark = staticResourceExtension25.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(54, 21)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label2.SetBinding(Label.TextColorProperty, binding6);
		verticalStackLayout2.Children.Add(label2);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array16;
		int num153;
		object[] array15 = (array16 = new object[(num153 = 0) + 5]);
		array15[0] = verticalStackLayout;
		array15[1] = verticalStackLayout2;
		array15[2] = scrollView;
		array15[3] = grid;
		array15[4] = welcomePage_FuelConsumption;
		object obj13;
		xamlServiceProvider9.Add(typeFromHandle10, obj13 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 38)));
		object obj14 = staticResourceExtension26.ProvideValue(xamlServiceProvider9);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array18;
		int num154;
		object[] array17 = (array18 = new object[(num154 = 0) + 6]);
		array17[0] = label3;
		array17[1] = verticalStackLayout;
		array17[2] = verticalStackLayout2;
		array17[3] = scrollView;
		array17[4] = grid;
		array17[5] = welcomePage_FuelConsumption;
		object obj15;
		xamlServiceProvider10.Add(typeFromHandle11, obj15 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(64, 28)));
		object obj16 = staticResourceExtension27.ProvideValue(xamlServiceProvider10);
		label3.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension6.Text = "settingsFuel_VehicleFuel";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding7);
		verticalStackLayout.Children.Add(label3);
		translateExtension7.Text = "settingsFuel_Gasoline";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "FuelType";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding4);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, fuelTypes9);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		translateExtension8.Text = "settingsFuel_Diesel";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "FuelType";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding5);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, fuelTypes10);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension9.Text = "settingsFuel_EV";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "FuelType";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, fuelTypes11);
		verticalStackLayout.Children.Add(settingsRadioItem5);
		translateExtension10.Text = "settingsFuel_Ethanol";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "FuelType";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, fuelTypes12);
		verticalStackLayout.Children.Add(settingsRadioItem6);
		translateExtension11.Text = "settingsFuel_Methanol";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem7.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "FuelType";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem7.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding8);
		settingsRadioItem7.SetValue(SettingsRadioItem.ValueProperty, fuelTypes13);
		verticalStackLayout.Children.Add(settingsRadioItem7);
		translateExtension12.Text = "settingsFuel_Propan";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsRadioItem8.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "FuelType";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem8.SetValue(SettingsRadioItem.ValueProperty, fuelTypes14);
		verticalStackLayout.Children.Add(settingsRadioItem8);
		translateExtension13.Text = "settingsFuel_Methan";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsRadioItem9.SetBinding(SettingsItemBase.TitleProperty, binding14);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "FuelType";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem9.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		settingsRadioItem9.SetValue(SettingsRadioItem.ValueProperty, fuelTypes15);
		verticalStackLayout.Children.Add(settingsRadioItem9);
		translateExtension14.Text = "settingsFuel_FlexFuelOBDII";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsRadioItem10.SetBinding(SettingsItemBase.TitleProperty, binding15);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "FuelType";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem10.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding11);
		settingsRadioItem10.SetValue(SettingsRadioItem.ValueProperty, fuelTypes16);
		verticalStackLayout.Children.Add(settingsRadioItem10);
		translateExtension15.Text = "settingsFuel_Custom";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsRadioItem11.SetBinding(SettingsItemBase.TitleProperty, binding16);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "FuelType";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsRadioItem11.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding12);
		settingsRadioItem11.SetValue(SettingsRadioItem.ValueProperty, fuelTypes17);
		verticalStackLayout.Children.Add(settingsRadioItem11);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		translateExtension16.Text = "settingsFuel_CustomFuelAF";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding17);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		bindingExtension13.Mode = BindingMode.OneWay;
		staticResourceExtension10.Key = "CustomFuelToTrueConverter";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "CustomFuelToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array20;
		int num155;
		object[] array19 = (array20 = new object[(num155 = 0) + 6]);
		array19[0] = bindingExtension13;
		array19[1] = settingsNumericEntry;
		array19[2] = verticalStackLayout2;
		array19[3] = scrollView;
		array19[4] = grid;
		array19[5] = welcomePage_FuelConsumption;
		object obj17;
		xamlServiceProvider11.Add(typeFromHandle12, obj17 = new SimpleValueTargetProvider(array19, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 21)));
		object converter = staticResourceExtension28.ProvideValue(xamlServiceProvider11);
		bindingExtension13.Converter = (IValueConverter)converter;
		bindingExtension13.Path = "FuelType";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsNumericEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "CustomFuelAF";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.CustomFuelAF, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomFuelAF = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CustomFuelAF")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding14);
		verticalStackLayout2.Children.Add(settingsNumericEntry);
		translateExtension17.Text = "settingsFuel_CustomFuelDensity";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding18);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension15.Mode = BindingMode.OneWay;
		staticResourceExtension11.Key = "CustomFuelToTrueConverter";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "CustomFuelToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array22;
		int num156;
		object[] array21 = (array22 = new object[(num156 = 0) + 6]);
		array21[0] = bindingExtension15;
		array21[1] = settingsNumericEntry2;
		array21[2] = verticalStackLayout2;
		array21[3] = scrollView;
		array21[4] = grid;
		array21[5] = welcomePage_FuelConsumption;
		object obj18;
		xamlServiceProvider12.Add(typeFromHandle13, obj18 = new SimpleValueTargetProvider(array21, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 21)));
		object converter2 = staticResourceExtension29.ProvideValue(xamlServiceProvider12);
		bindingExtension15.Converter = (IValueConverter)converter2;
		bindingExtension15.Path = "FuelType";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsNumericEntry2.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.00000001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(minimumProperty2, result2);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "CustomFuelDensity";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.CustomFuelDensity, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomFuelDensity = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CustomFuelDensity")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding16);
		verticalStackLayout2.Children.Add(settingsNumericEntry2);
		translateExtension18.Text = "settingsFuel_HybridCar";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding19);
		staticResourceExtension12.Key = "CombustionEngineFuelTypeToTrueConverter";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "CombustionEngineFuelTypeToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array24;
		int num157;
		object[] array23 = (array24 = new object[(num157 = 0) + 6]);
		array23[0] = bindingExtension17;
		array23[1] = settingsCheckBox;
		array23[2] = verticalStackLayout2;
		array23[3] = scrollView;
		array23[4] = grid;
		array23[5] = welcomePage_FuelConsumption;
		object obj19;
		xamlServiceProvider13.Add(typeFromHandle14, obj19 = new SimpleValueTargetProvider(array23, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(119, 21)));
		object converter3 = staticResourceExtension30.ProvideValue(xamlServiceProvider13);
		bindingExtension17.Converter = (IValueConverter)converter3;
		bindingExtension17.Path = "FuelType";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), (SharedSettings P_0, FuelTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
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
		settingsCheckBox.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "FuelHybridCar";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelHybridCar, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelHybridCar = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelHybridCar")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding18);
		verticalStackLayout2.Children.Add(settingsCheckBox);
		translateExtension19.Text = "settingsFuel_FuelPriceL";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding20);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		bindingExtension19.Mode = BindingMode.OneWay;
		bindingExtension19.Path = "UseLitersForVolume";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseLitersForVolume, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseLitersForVolume")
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
		settingsNumericEntry3.SetBinding(VisualElement.IsVisibleProperty, typedBinding19);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry3.SetValue(minimumProperty3, result3);
		bindingExtension20.Mode = BindingMode.TwoWay;
		staticResourceExtension13.Key = "FuelPriceConverter";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "FuelPriceConverter"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array26;
		int num158;
		object[] array25 = (array26 = new object[(num158 = 0) + 6]);
		array25[0] = bindingExtension20;
		array25[1] = settingsNumericEntry3;
		array25[2] = verticalStackLayout2;
		array25[3] = scrollView;
		array25[4] = grid;
		array25[5] = welcomePage_FuelConsumption;
		object obj20;
		xamlServiceProvider14.Add(typeFromHandle15, obj20 = new SimpleValueTargetProvider(array25, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(127, 21)));
		object converter4 = staticResourceExtension31.ProvideValue(xamlServiceProvider14);
		bindingExtension20.Converter = (IValueConverter)converter4;
		bindingExtension20.Path = "FuelPriceForLitre";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, decimal>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelPriceForLitre, true) : default((decimal, bool)), (SharedSettings P_0, decimal P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelPriceForLitre = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelPriceForLitre")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding20);
		verticalStackLayout2.Children.Add(settingsNumericEntry3);
		translateExtension20.Text = "settingsFuel_FuelPriceG";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding21);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		bindingExtension21.Mode = BindingMode.OneWay;
		staticResourceExtension14.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array28;
		int num159;
		object[] array27 = (array28 = new object[(num159 = 0) + 6]);
		array27[0] = bindingExtension21;
		array27[1] = settingsNumericEntry4;
		array27[2] = verticalStackLayout2;
		array27[3] = scrollView;
		array27[4] = grid;
		array27[5] = welcomePage_FuelConsumption;
		object obj21;
		xamlServiceProvider15.Add(typeFromHandle16, obj21 = new SimpleValueTargetProvider(array27, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 21)));
		object converter5 = staticResourceExtension32.ProvideValue(xamlServiceProvider15);
		bindingExtension21.Converter = (IValueConverter)converter5;
		bindingExtension21.Path = "UseLitersForVolume";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseLitersForVolume, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseLitersForVolume")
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
		settingsNumericEntry4.SetBinding(VisualElement.IsVisibleProperty, typedBinding21);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry4.SetValue(minimumProperty4, result4);
		bindingExtension22.Mode = BindingMode.TwoWay;
		staticResourceExtension15.Key = "FuelPriceConverter";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "FuelPriceConverter"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array30;
		int num160;
		object[] array29 = (array30 = new object[(num160 = 0) + 6]);
		array29[0] = bindingExtension22;
		array29[1] = settingsNumericEntry4;
		array29[2] = verticalStackLayout2;
		array29[3] = scrollView;
		array29[4] = grid;
		array29[5] = welcomePage_FuelConsumption;
		object obj22;
		xamlServiceProvider16.Add(typeFromHandle17, obj22 = new SimpleValueTargetProvider(array29, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 21)));
		object converter6 = staticResourceExtension33.ProvideValue(xamlServiceProvider16);
		bindingExtension22.Converter = (IValueConverter)converter6;
		bindingExtension22.Path = "FuelPriceForLitre";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, decimal>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelPriceForLitre, true) : default((decimal, bool)), (SharedSettings P_0, decimal P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelPriceForLitre = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelPriceForLitre")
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding22);
		verticalStackLayout2.Children.Add(settingsNumericEntry4);
		translateExtension21.Text = "settingsFuel_EnergyPrice";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding22);
		settingsNumericEntry5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry5.SetValue(minimumProperty5, result5);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "EnergyPricePerkWh";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, decimal>((SharedSettings P_0) => (P_0 != null) ? (P_0.EnergyPricePerkWh, true) : default((decimal, bool)), (SharedSettings P_0, decimal P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EnergyPricePerkWh = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EnergyPricePerkWh")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding23);
		verticalStackLayout2.Children.Add(settingsNumericEntry5);
		translateExtension22.Text = "settingsFuel_PriceCurrency";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "Currency";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.Currency, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Currency = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Currency")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding24);
		verticalStackLayout2.Children.Add(settingsShortTextEntry);
		translateExtension23.Text = "settingsFuel_EngineDisplacement";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding24);
		staticResourceExtension16.Key = "CombustionEngineFuelTypeToTrueConverter";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "CombustionEngineFuelTypeToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array32;
		int num161;
		object[] array31 = (array32 = new object[(num161 = 0) + 6]);
		array31[0] = bindingExtension25;
		array31[1] = settingsPicker;
		array31[2] = verticalStackLayout2;
		array31[3] = scrollView;
		array31[4] = grid;
		array31[5] = welcomePage_FuelConsumption;
		object obj23;
		xamlServiceProvider17.Add(typeFromHandle18, obj23 = new SimpleValueTargetProvider(array31, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 21)));
		object converter7 = staticResourceExtension34.ProvideValue(xamlServiceProvider17);
		bindingExtension25.Converter = (IValueConverter)converter7;
		bindingExtension25.Mode = BindingMode.OneWay;
		bindingExtension25.Path = "FuelType";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		settingsPicker.SetBinding(VisualElement.IsVisibleProperty, typedBinding25);
		settingsPicker.SetValue(SettingsPicker.ItemStringFormatProperty, "{0:F1}");
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "EngineDisplacement";
		bindingExtension26.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.EngineDisplacement, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EngineDisplacement = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EngineDisplacement")
		});
		bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
		bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
		bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
		bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
		bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
		bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
		bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
		bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
		BindingBase typedBinding26 = bindingExtension26.TypedBinding;
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding26);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value4);
		verticalStackLayout2.Children.Add(settingsPicker);
		translateExtension24.Text = "settingsFuel_NumberOfCylinders";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding25);
		staticResourceExtension17.Key = "CombustionEngineFuelTypeToTrueConverter";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "CombustionEngineFuelTypeToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array34;
		int num162;
		object[] array33 = (array34 = new object[(num162 = 0) + 6]);
		array33[0] = bindingExtension27;
		array33[1] = settingsPicker2;
		array33[2] = verticalStackLayout2;
		array33[3] = scrollView;
		array33[4] = grid;
		array33[5] = welcomePage_FuelConsumption;
		object obj24;
		xamlServiceProvider18.Add(typeFromHandle19, obj24 = new SimpleValueTargetProvider(array33, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(284, 21)));
		object converter8 = staticResourceExtension35.ProvideValue(xamlServiceProvider18);
		bindingExtension27.Converter = (IValueConverter)converter8;
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "FuelType";
		bindingExtension27.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelType")
		});
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension27.TypedBinding;
		settingsPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		bindingExtension28.Mode = BindingMode.TwoWay;
		bindingExtension28.Path = "EngineCylinders";
		bindingExtension28.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.EngineCylinders, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EngineCylinders = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EngineCylinders")
		});
		bindingExtension28.TypedBinding.Mode = bindingExtension28.Mode;
		bindingExtension28.TypedBinding.Converter = bindingExtension28.Converter;
		bindingExtension28.TypedBinding.ConverterParameter = bindingExtension28.ConverterParameter;
		bindingExtension28.TypedBinding.StringFormat = bindingExtension28.StringFormat;
		bindingExtension28.TypedBinding.Source = bindingExtension28.Source;
		bindingExtension28.TypedBinding.UpdateSourceEventName = bindingExtension28.UpdateSourceEventName;
		bindingExtension28.TypedBinding.FallbackValue = bindingExtension28.FallbackValue;
		bindingExtension28.TypedBinding.TargetNullValue = bindingExtension28.TargetNullValue;
		BindingBase typedBinding28 = bindingExtension28.TypedBinding;
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding28);
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value5);
		verticalStackLayout2.Children.Add(settingsPicker2);
		scrollView.Content = verticalStackLayout2;
		grid.Children.Add(scrollView);
		translateExtension25.Text = "common_Next";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding26);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension18.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array36;
		int num163;
		object[] array35 = (array36 = new object[(num163 = 0) + 3]);
		array35[0] = settingsButton;
		array35[1] = grid;
		array35[2] = welcomePage_FuelConsumption;
		object obj25;
		xamlServiceProvider19.Add(typeFromHandle20, obj25 = new SimpleValueTargetProvider(array35, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_FuelConsumption));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(315, 13)));
		object obj26 = staticResourceExtension36.ProvideValue(xamlServiceProvider19);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		settingsButton.Tapped += welcomePage_FuelConsumption.btnNext_Tapped;
		grid.Children.Add(settingsButton);
		welcomePage_FuelConsumption.SetValue(ContentPage.ContentProperty, grid);
	}
}
