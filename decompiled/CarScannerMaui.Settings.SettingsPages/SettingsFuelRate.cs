using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CommunityToolkit.Maui.Converters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsFuelRate.xaml")]
public class SettingsFuelRate : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetStatistics;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnCalibration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox zeroConsPanel;

	public SettingsFuelRate()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelRate.xaml.cs", 10);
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelRate.xaml.cs", 32);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private async void btnResetStatistics_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetStatistics_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelRate.xaml.cs", 45);
		if (await DisplayAlert(Translate.GetString("TripsPage_RemoveTitle"), "", "OK", Translate.GetString("common_Cancel")))
		{
			await DriveCycleRepository.Instance.DeleteCurrentCarTripsAsync();
			DriveStats.Update();
		}
	}

	private async void btnCalibration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCalibration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelRate.xaml.cs", 56);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsFuelCalibration);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("btnResetStatistics")]
	[MemberNotNull("btnCalibration")]
	[MemberNotNull("zeroConsPanel")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BoolToNegativeConverter boolToNegativeConverter = new BoolToNegativeConverter();
		MultiBooleanToTrueConverter value = new MultiBooleanToTrueConverter();
		DecimalFuelPriceForLitreToStringConverter value2 = new DecimalFuelPriceForLitreToStringConverter();
		CustomFuelToTrueConverter customFuelToTrueConverter = new CustomFuelToTrueConverter();
		FuelPriceConverter fuelPriceConverter = new FuelPriceConverter();
		ZeroConsumptionPIDIdtoPIDConverter zeroConsumptionPIDIdtoPIDConverter = new ZeroConsumptionPIDIdtoPIDConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes = FuelFlowCalculationSchemes.Auto;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes2 = FuelFlowCalculationSchemes.LOAD_ABS;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes3 = FuelFlowCalculationSchemes.MAP;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes4 = FuelFlowCalculationSchemes.Injector;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes5 = FuelFlowCalculationSchemes.CycleConsumption;
		EnumToBoolConverter enumToBoolConverter = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes6 = FuelFlowCalculationSchemes.Auto;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes7 = FuelFlowCalculationSchemes.LOAD_ABS;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes8 = FuelFlowCalculationSchemes.MAP;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes9 = FuelFlowCalculationSchemes.MAF;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes10 = FuelFlowCalculationSchemes.Injector;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes11 = FuelFlowCalculationSchemes.CycleConsumption;
		EnumToBoolConverter enumToBoolConverter2 = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes12 = FuelFlowCalculationSchemes.LOAD_ABS;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes13 = FuelFlowCalculationSchemes.LOAD_ABS;
		EnumToBoolConverter enumToBoolConverter3 = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes14 = FuelFlowCalculationSchemes.MAP;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes15 = FuelFlowCalculationSchemes.MAP;
		EnumToBoolConverter enumToBoolConverter4 = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes16 = FuelFlowCalculationSchemes.MAF;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes17 = FuelFlowCalculationSchemes.MAF;
		EnumToBoolConverter enumToBoolConverter5 = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes18 = FuelFlowCalculationSchemes.Injector;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes19 = FuelFlowCalculationSchemes.Injector;
		EnumToBoolConverter enumToBoolConverter6 = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes20 = FuelFlowCalculationSchemes.CycleConsumption;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes21 = FuelFlowCalculationSchemes.CycleConsumption;
		EnumToBoolConverter enumToBoolConverter7 = new EnumToBoolConverter();
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes22 = FuelFlowCalculationSchemes.FuelRate;
		FuelFlowCalculationSchemes fuelFlowCalculationSchemes23 = FuelFlowCalculationSchemes.FuelRate;
		EnumToBoolConverter enumToBoolConverter8 = new EnumToBoolConverter();
		FuelTypes fuelTypes = FuelTypes.Gasoline;
		FuelTypes fuelTypes2 = FuelTypes.Diesel;
		FuelTypes fuelTypes3 = FuelTypes.Ethanol;
		FuelTypes fuelTypes4 = FuelTypes.Methanol;
		FuelTypes fuelTypes5 = FuelTypes.Propan;
		FuelTypes fuelTypes6 = FuelTypes.Methan;
		FuelTypes fuelTypes7 = FuelTypes.FlexFuelOBDII;
		FuelTypes fuelTypes8 = FuelTypes.Custom;
		EnumToBoolConverter enumToBoolConverter9 = new EnumToBoolConverter();
		FuelTypes fuelTypes9 = FuelTypes.EvNoFuel;
		FuelTypes fuelTypes10 = FuelTypes.EvNoFuel;
		EnumToBoolConverter enumToBoolConverter10 = new EnumToBoolConverter();
		FuelTypeConverter fuelTypeConverter = new FuelTypeConverter();
		FuelFlowCalculationSchemeConverter fuelFlowCalculationSchemeConverter = new FuelFlowCalculationSchemeConverter();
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
		TranslateExtension translateExtension6 = new TranslateExtension();
		List<EnumOption<FuelTypes>> fuelTypesList = StaticLists.FuelTypesList;
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension8 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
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
		double[] value3 = new double[129]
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
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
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
		int[] value4 = new int[16]
		{
			num130, num131, num132, num133, num134, num135, num136, num137, num138, num139,
			num140, num141, num142, num143, num144, num145
		};
		SettingsPicker settingsPicker3 = new SettingsPicker();
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension14 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		TranslateExtension translateExtension17 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry6 = new SettingsNumericEntry();
		TranslateExtension translateExtension19 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		TranslateExtension translateExtension20 = new TranslateExtension();
		List<EnumOption<FuelFlowCalculationSchemes>> fuelFlowCalculationSchemesList = StaticLists.FuelFlowCalculationSchemesList;
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
		TranslateExtension translateExtension21 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsLongPicker settingsLongPicker2 = new SettingsLongPicker();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry7 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		TranslateExtension translateExtension26 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry8 = new SettingsNumericEntry();
		TranslateExtension translateExtension28 = new TranslateExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry9 = new SettingsNumericEntry();
		TranslateExtension translateExtension29 = new TranslateExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry10 = new SettingsNumericEntry();
		TranslateExtension translateExtension30 = new TranslateExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry11 = new SettingsNumericEntry();
		TranslateExtension translateExtension31 = new TranslateExtension();
		BindingExtension bindingExtension40 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry12 = new SettingsNumericEntry();
		TranslateExtension translateExtension32 = new TranslateExtension();
		BindingExtension bindingExtension41 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry13 = new SettingsNumericEntry();
		TranslateExtension translateExtension33 = new TranslateExtension();
		BindingExtension bindingExtension42 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry14 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		TranslateExtension translateExtension34 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension35 = new TranslateExtension();
		BindingExtension bindingExtension43 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		TranslateExtension translateExtension36 = new TranslateExtension();
		BindingExtension bindingExtension44 = new BindingExtension();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		TranslateExtension translateExtension37 = new TranslateExtension();
		BindingExtension bindingExtension45 = new BindingExtension();
		SettingsCheckBox settingsCheckBox8 = new SettingsCheckBox();
		TranslateExtension translateExtension38 = new TranslateExtension();
		BindingExtension bindingExtension46 = new BindingExtension();
		SettingsCheckBox settingsCheckBox9 = new SettingsCheckBox();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsFuelRate settingsFuelRate;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsFuelRate = this) ?? new NameScope());
		NameScope.SetNameScope(settingsFuelRate, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsFuelRate);
		if (settingsFuelRate.StyleId == null)
		{
			settingsFuelRate.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetStatistics", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnResetStatistics";
		}
		settingsNumericEntry6.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCalibration", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnCalibration";
		}
		settingsLongPicker.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("zeroConsPanel", (object)settingsCheckBox3);
		if (settingsCheckBox3.StyleId == null)
		{
			settingsCheckBox3.StyleId = "zeroConsPanel";
		}
		settingsCheckBox4.transientNamescope = nameScope;
		settingsLongPicker2.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsNumericEntry7.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsNumericEntry8.transientNamescope = nameScope;
		settingsNumericEntry9.transientNamescope = nameScope;
		settingsNumericEntry10.transientNamescope = nameScope;
		settingsNumericEntry11.transientNamescope = nameScope;
		settingsNumericEntry12.transientNamescope = nameScope;
		settingsNumericEntry13.transientNamescope = nameScope;
		settingsNumericEntry14.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		settingsCheckBox8.transientNamescope = nameScope;
		settingsCheckBox9.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		page = settingsFuelRate;
		btnResetStatistics = settingsButton;
		btnCalibration = settingsAction;
		zeroConsPanel = settingsCheckBox3;
		translateExtension.Text = "settingsRoot_FuelConsumption";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsFuelRate.SetBinding(Page.TitleProperty, binding);
		settingsFuelRate.SetValue(BindableObject.BindingContextProperty, current);
		settingsFuelRate.Resources.Add("BoolToNegativeConverter", boolToNegativeConverter);
		settingsFuelRate.Resources.Add("MultiBooleanToTrueConverter", value);
		settingsFuelRate.Resources.Add("DecimalFuelPriceForLitreToStringConverter", value2);
		settingsFuelRate.Resources.Add("CustomFuelToTrueConverter", customFuelToTrueConverter);
		settingsFuelRate.Resources.Add("FuelPriceConverter", fuelPriceConverter);
		settingsFuelRate.Resources.Add("ZeroConsumptionPIDIdtoPIDConverter", zeroConsumptionPIDIdtoPIDConverter);
		enumToBoolConverter.TrueValues.Add(fuelFlowCalculationSchemes);
		enumToBoolConverter.TrueValues.Add(fuelFlowCalculationSchemes2);
		enumToBoolConverter.TrueValues.Add(fuelFlowCalculationSchemes3);
		enumToBoolConverter.TrueValues.Add(fuelFlowCalculationSchemes4);
		enumToBoolConverter.TrueValues.Add(fuelFlowCalculationSchemes5);
		ICommunityToolkitValueConverter value5 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("EngineDisplacementToVisibleTrueConverter", value5);
		enumToBoolConverter2.TrueValues.Add(fuelFlowCalculationSchemes6);
		enumToBoolConverter2.TrueValues.Add(fuelFlowCalculationSchemes7);
		enumToBoolConverter2.TrueValues.Add(fuelFlowCalculationSchemes8);
		enumToBoolConverter2.TrueValues.Add(fuelFlowCalculationSchemes9);
		enumToBoolConverter2.TrueValues.Add(fuelFlowCalculationSchemes10);
		enumToBoolConverter2.TrueValues.Add(fuelFlowCalculationSchemes11);
		ICommunityToolkitValueConverter communityToolkitValueConverter = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter2).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("ZeroConsumptionToVisibleTrueConverter", communityToolkitValueConverter);
		enumToBoolConverter3.TrueValues.Add(fuelFlowCalculationSchemes12);
		enumToBoolConverter3.TrueValues.Add(fuelFlowCalculationSchemes13);
		ICommunityToolkitValueConverter value6 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter3).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("FuelSchemeLOAD_ABSToTrueConverter", value6);
		enumToBoolConverter4.TrueValues.Add(fuelFlowCalculationSchemes14);
		enumToBoolConverter4.TrueValues.Add(fuelFlowCalculationSchemes15);
		ICommunityToolkitValueConverter communityToolkitValueConverter2 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter4).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("FuelSchemeMAPToTrueConverter", communityToolkitValueConverter2);
		enumToBoolConverter5.TrueValues.Add(fuelFlowCalculationSchemes16);
		enumToBoolConverter5.TrueValues.Add(fuelFlowCalculationSchemes17);
		ICommunityToolkitValueConverter value7 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter5).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("FuelSchemeMAFToTrueConverter", value7);
		enumToBoolConverter6.TrueValues.Add(fuelFlowCalculationSchemes18);
		enumToBoolConverter6.TrueValues.Add(fuelFlowCalculationSchemes19);
		ICommunityToolkitValueConverter value8 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter6).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("FuelSchemeInjectorToTrueConverter", value8);
		enumToBoolConverter7.TrueValues.Add(fuelFlowCalculationSchemes20);
		enumToBoolConverter7.TrueValues.Add(fuelFlowCalculationSchemes21);
		ICommunityToolkitValueConverter value9 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter7).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("FuelSchemeCycleConsumptionToTrueConverter", value9);
		enumToBoolConverter8.TrueValues.Add(fuelFlowCalculationSchemes22);
		enumToBoolConverter8.TrueValues.Add(fuelFlowCalculationSchemes23);
		ICommunityToolkitValueConverter value10 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter8).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("FuelSchemeFuelRateToTrueConverter", value10);
		enumToBoolConverter9.TrueValues.Add(fuelTypes);
		enumToBoolConverter9.TrueValues.Add(fuelTypes2);
		enumToBoolConverter9.TrueValues.Add(fuelTypes3);
		enumToBoolConverter9.TrueValues.Add(fuelTypes4);
		enumToBoolConverter9.TrueValues.Add(fuelTypes5);
		enumToBoolConverter9.TrueValues.Add(fuelTypes6);
		enumToBoolConverter9.TrueValues.Add(fuelTypes7);
		enumToBoolConverter9.TrueValues.Add(fuelTypes8);
		ICommunityToolkitValueConverter communityToolkitValueConverter3 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter9).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("CombustionEngineFuelTypeToTrueConverter", communityToolkitValueConverter3);
		enumToBoolConverter10.TrueValues.Add(fuelTypes9);
		enumToBoolConverter10.TrueValues.Add(fuelTypes10);
		ICommunityToolkitValueConverter communityToolkitValueConverter4 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter10).ProvideValue((IServiceProvider)null);
		settingsFuelRate.Resources.Add("EvNoFuelToTrueConverter", communityToolkitValueConverter4);
		settingsFuelRate.Resources.Add("FuelTypeConverter", fuelTypeConverter);
		settingsFuelRate.Resources.Add("FuelFlowCalculationSchemeConverter", fuelFlowCalculationSchemeConverter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2;
		int num146;
		object[] array = (array2 = new object[(num146 = 0) + 3]);
		array[0] = verticalStackLayout2;
		array[1] = scrollView;
		array[2] = settingsFuelRate;
		object obj;
		xamlServiceProvider.Add(typeFromHandle3, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 30)));
		object obj2 = staticResourceExtension27.ProvideValue(xamlServiceProvider);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4;
		int num147;
		object[] array3 = (array4 = new object[(num147 = 0) + 4]);
		array3[0] = label;
		array3[1] = verticalStackLayout2;
		array3[2] = scrollView;
		array3[3] = settingsFuelRate;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle4, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 20)));
		object obj4 = staticResourceExtension28.ProvideValue(xamlServiceProvider2);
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
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array6;
		int num148;
		object[] array5 = (array6 = new object[(num148 = 0) + 4]);
		array5[0] = settingsRadioItem;
		array5[1] = verticalStackLayout2;
		array5[2] = scrollView;
		array5[3] = settingsFuelRate;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array5, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(128, 17)));
		object obj6 = staticResourceExtension29.ProvideValue(xamlServiceProvider3);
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
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array8;
		int num149;
		object[] array7 = (array8 = new object[(num149 = 0) + 4]);
		array7[0] = settingsRadioItem2;
		array7[1] = verticalStackLayout2;
		array7[2] = scrollView;
		array7[3] = settingsFuelRate;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array7, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 17)));
		object obj8 = staticResourceExtension30.ProvideValue(xamlServiceProvider4);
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
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array10;
		int num150;
		object[] array9 = (array10 = new object[(num150 = 0) + 4]);
		array9[0] = label2;
		array9[1] = verticalStackLayout2;
		array9[2] = scrollView;
		array9[3] = settingsFuelRate;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(135, 17)));
		object obj10 = staticResourceExtension31.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension5.Text = "settingsFuel_AlwaysRecordFuelWarning";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding5);
		staticResourceExtension6.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array12;
		int num151;
		object[] array11 = (array12 = new object[(num151 = 0) + 5]);
		array11[0] = appThemeBindingExtension;
		array11[1] = label2;
		array11[2] = verticalStackLayout2;
		array11[3] = scrollView;
		array11[4] = settingsFuelRate;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 17)));
		object light = staticResourceExtension32.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Light = light;
		staticResourceExtension7.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array14;
		int num152;
		object[] array13 = (array14 = new object[(num152 = 0) + 5]);
		array13[0] = appThemeBindingExtension;
		array13[1] = label2;
		array13[2] = verticalStackLayout2;
		array13[3] = scrollView;
		array13[4] = settingsFuelRate;
		object obj12;
		xamlServiceProvider7.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 17)));
		object dark = staticResourceExtension33.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 17)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label2.SetBinding(Label.TextColorProperty, binding6);
		verticalStackLayout2.Children.Add(label2);
		translateExtension6.Text = "settingsFuel_VehicleFuel";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsPicker.SetValue(SettingsPicker.ItemDisplayPropertyProperty, "DisplayText");
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, fuelTypesList);
		bindingExtension4.Mode = BindingMode.TwoWay;
		staticResourceExtension8.Key = "FuelTypeConverter";
		bindingExtension4.Converter = fuelTypeConverter;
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding4);
		verticalStackLayout2.Children.Add(settingsPicker);
		translateExtension7.Text = "settingsFuel_HybridCar";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding8);
		staticResourceExtension9.Key = "CombustionEngineFuelTypeToTrueConverter";
		bindingExtension5.Converter = communityToolkitValueConverter3;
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
		settingsCheckBox.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "FuelHybridCar";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelHybridCar, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelHybridCar = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelHybridCar")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding6);
		verticalStackLayout2.Children.Add(settingsCheckBox);
		translateExtension8.Text = "settingsFuel_EngineDisplacement";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding9);
		staticResourceExtension10.Key = "CombustionEngineFuelTypeToTrueConverter";
		bindingExtension7.Converter = communityToolkitValueConverter3;
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Path = "FuelType";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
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
		settingsPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		settingsPicker2.SetValue(SettingsPicker.ItemStringFormatProperty, "{0:F1}");
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "EngineDisplacement";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.EngineDisplacement, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EngineDisplacement = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EngineDisplacement")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding8);
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value3);
		verticalStackLayout2.Children.Add(settingsPicker2);
		translateExtension9.Text = "settingsFuel_NumberOfCylinders";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding10);
		staticResourceExtension11.Key = "CombustionEngineFuelTypeToTrueConverter";
		bindingExtension9.Converter = communityToolkitValueConverter3;
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "FuelType";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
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
		settingsPicker3.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "EngineCylinders";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.EngineCylinders, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EngineCylinders = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EngineCylinders")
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
		settingsPicker3.SetBinding(SettingsPicker.ValueProperty, typedBinding10);
		settingsPicker3.SetValue(SettingsPicker.ItemsSourceProperty, value4);
		verticalStackLayout2.Children.Add(settingsPicker3);
		translateExtension10.Text = "settingsFuel_InvertBatteryPowerSign";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension11.Mode = BindingMode.OneWay;
		staticResourceExtension12.Key = "EvNoFuelToTrueConverter";
		bindingExtension11.Converter = communityToolkitValueConverter4;
		bindingExtension11.Path = "FuelType";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, FuelTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelType, true) : default((FuelTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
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
		settingsCheckBox2.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "EV_Power_InvertValue";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.EV_Power_InvertValue, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EV_Power_InvertValue = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EV_Power_InvertValue")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding12);
		verticalStackLayout2.Children.Add(settingsCheckBox2);
		translateExtension11.Text = "settingsFuel_CustomFuelAF";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding12);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		bindingExtension13.Mode = BindingMode.OneWay;
		staticResourceExtension13.Key = "CustomFuelToTrueConverter";
		bindingExtension13.Converter = customFuelToTrueConverter;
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
		translateExtension12.Text = "settingsFuel_CustomFuelDensity";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding13);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension15.Mode = BindingMode.OneWay;
		staticResourceExtension14.Key = "CustomFuelToTrueConverter";
		bindingExtension15.Converter = customFuelToTrueConverter;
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
		translateExtension13.Text = "settingsFuel_FuelPriceL";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding14);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		bindingExtension17.Mode = BindingMode.OneWay;
		bindingExtension17.Path = "UseLitersForVolume";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseLitersForVolume, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseLitersForVolume")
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
		settingsNumericEntry3.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry3.SetValue(minimumProperty3, result3);
		bindingExtension18.Mode = BindingMode.TwoWay;
		staticResourceExtension15.Key = "FuelPriceConverter";
		bindingExtension18.Converter = fuelPriceConverter;
		bindingExtension18.Path = "FuelPriceForLitre";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, decimal>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelPriceForLitre, true) : default((decimal, bool)), (SharedSettings P_0, decimal P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelPriceForLitre = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelPriceForLitre")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding18);
		verticalStackLayout2.Children.Add(settingsNumericEntry3);
		translateExtension14.Text = "settingsFuel_FuelPriceG";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding15);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		bindingExtension19.Mode = BindingMode.OneWay;
		staticResourceExtension16.Key = "BoolToNegativeConverter";
		bindingExtension19.Converter = boolToNegativeConverter;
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
		settingsNumericEntry4.SetBinding(VisualElement.IsVisibleProperty, typedBinding19);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry4.SetValue(minimumProperty4, result4);
		bindingExtension20.Mode = BindingMode.TwoWay;
		staticResourceExtension17.Key = "FuelPriceConverter";
		bindingExtension20.Converter = fuelPriceConverter;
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding20);
		verticalStackLayout2.Children.Add(settingsNumericEntry4);
		translateExtension15.Text = "settingsFuel_EnergyPrice";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding16);
		settingsNumericEntry5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 4);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.0001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry5.SetValue(minimumProperty5, result5);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "EnergyPricePerkWh";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, decimal>((SharedSettings P_0) => (P_0 != null) ? (P_0.EnergyPricePerkWh, true) : default((decimal, bool)), (SharedSettings P_0, decimal P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EnergyPricePerkWh = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "EnergyPricePerkWh")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding21);
		verticalStackLayout2.Children.Add(settingsNumericEntry5);
		translateExtension16.Text = "settingsFuel_PriceCurrency";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding17);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "Currency";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.Currency, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Currency = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Currency")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding22);
		verticalStackLayout2.Children.Add(settingsShortTextEntry);
		translateExtension17.Text = "settingsFuel_ResetStatsBtn";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding18);
		settingsButton.Tapped += settingsFuelRate.btnResetStatistics_Tapped;
		verticalStackLayout2.Children.Add(settingsButton);
		translateExtension18.Text = "settingsFuel_MergeDriveCyclesTime";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsNumericEntry6.SetBinding(SettingsEntryItemBase.TitleProperty, binding19);
		settingsNumericEntry6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("10000", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericEntry6.SetValue(maximumProperty, result6);
		BindableProperty minimumProperty6 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericEntry6.SetValue(minimumProperty6, result7);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "MergeDriveCyclesTime";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.MergeDriveCyclesTime, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MergeDriveCyclesTime = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "MergeDriveCyclesTime")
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
		settingsNumericEntry6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding23);
		verticalStackLayout2.Children.Add(settingsNumericEntry6);
		translateExtension19.Text = "settingsFuel_FuelCalibration";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding20);
		settingsAction.Tapped += settingsFuelRate.btnCalibration_Tapped;
		verticalStackLayout2.Children.Add(settingsAction);
		translateExtension20.Text = "settingsFuel_FuelRateCalculationScheme";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding21);
		settingsLongPicker.SetValue(SettingsLongPicker.ItemDisplayPropertyProperty, "DisplayText");
		settingsLongPicker.SetValue(SettingsLongPicker.ItemsSourceProperty, fuelFlowCalculationSchemesList);
		bindingExtension24.Mode = BindingMode.TwoWay;
		staticResourceExtension18.Key = "FuelFlowCalculationSchemeConverter";
		bindingExtension24.Converter = fuelFlowCalculationSchemeConverter;
		bindingExtension24.Path = "FuelFlowCalculationScheme";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, FuelFlowCalculationSchemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelFlowCalculationScheme, true) : default((FuelFlowCalculationSchemes, bool)), (SharedSettings P_0, FuelFlowCalculationSchemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelFlowCalculationScheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelFlowCalculationScheme")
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
		settingsLongPicker.SetBinding(SettingsLongPicker.ValueProperty, typedBinding24);
		verticalStackLayout2.Children.Add(settingsLongPicker);
		translateExtension21.Text = "settingsFuel_DetectZeroConsumption";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension25.Mode = BindingMode.OneWay;
		staticResourceExtension19.Key = "ZeroConsumptionToVisibleTrueConverter";
		bindingExtension25.Converter = communityToolkitValueConverter;
		bindingExtension25.Path = "FuelFlowCalculationScheme";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, FuelFlowCalculationSchemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelFlowCalculationScheme, true) : default((FuelFlowCalculationSchemes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelFlowCalculationScheme")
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
		settingsCheckBox3.SetBinding(VisualElement.IsEnabledProperty, typedBinding25);
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "DetectZeroFuelConsumption";
		bindingExtension26.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DetectZeroFuelConsumption, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DetectZeroFuelConsumption = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DetectZeroFuelConsumption")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding26);
		verticalStackLayout2.Children.Add(settingsCheckBox3);
		translateExtension22.Text = "settingsFuel_UseCustomPIDForZeroConsumption";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding23);
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "DetectZeroFuelConsumption";
		bindingExtension27.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DetectZeroFuelConsumption, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DetectZeroFuelConsumption")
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
		settingsCheckBox4.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		bindingExtension28.Mode = BindingMode.TwoWay;
		bindingExtension28.Path = "UseCustomPIDForZeroConsumption";
		bindingExtension28.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseCustomPIDForZeroConsumption, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomPIDForZeroConsumption = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseCustomPIDForZeroConsumption")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding28);
		verticalStackLayout2.Children.Add(settingsCheckBox4);
		translateExtension23.Text = "settingsFuel_ChooseZeroConsumptionPID";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsLongPicker2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding24);
		bindingExtension29.Mode = BindingMode.OneWay;
		bindingExtension29.Path = "UseCustomPIDForZeroConsumption";
		bindingExtension29.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseCustomPIDForZeroConsumption, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseCustomPIDForZeroConsumption")
		});
		bindingExtension29.TypedBinding.Mode = bindingExtension29.Mode;
		bindingExtension29.TypedBinding.Converter = bindingExtension29.Converter;
		bindingExtension29.TypedBinding.ConverterParameter = bindingExtension29.ConverterParameter;
		bindingExtension29.TypedBinding.StringFormat = bindingExtension29.StringFormat;
		bindingExtension29.TypedBinding.Source = bindingExtension29.Source;
		bindingExtension29.TypedBinding.UpdateSourceEventName = bindingExtension29.UpdateSourceEventName;
		bindingExtension29.TypedBinding.FallbackValue = bindingExtension29.FallbackValue;
		bindingExtension29.TypedBinding.TargetNullValue = bindingExtension29.TargetNullValue;
		BindingBase typedBinding29 = bindingExtension29.TypedBinding;
		settingsLongPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding29);
		settingsLongPicker2.SetValue(SettingsLongPicker.ItemDisplayPropertyProperty, "Name");
		bindingExtension30.Mode = BindingMode.OneWay;
		bindingExtension30.Path = "ZeroConsumptionPIDCollection";
		bindingExtension30.TypedBinding = new TypedBinding<SharedSettings, List<PID>>((SharedSettings P_0) => (P_0 != null) ? (P_0.ZeroConsumptionPIDCollection, true) : default((List<PID>, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ZeroConsumptionPIDCollection")
		});
		bindingExtension30.TypedBinding.Mode = bindingExtension30.Mode;
		bindingExtension30.TypedBinding.Converter = bindingExtension30.Converter;
		bindingExtension30.TypedBinding.ConverterParameter = bindingExtension30.ConverterParameter;
		bindingExtension30.TypedBinding.StringFormat = bindingExtension30.StringFormat;
		bindingExtension30.TypedBinding.Source = bindingExtension30.Source;
		bindingExtension30.TypedBinding.UpdateSourceEventName = bindingExtension30.UpdateSourceEventName;
		bindingExtension30.TypedBinding.FallbackValue = bindingExtension30.FallbackValue;
		bindingExtension30.TypedBinding.TargetNullValue = bindingExtension30.TargetNullValue;
		BindingBase typedBinding30 = bindingExtension30.TypedBinding;
		settingsLongPicker2.SetBinding(SettingsLongPicker.ItemsSourceProperty, typedBinding30);
		bindingExtension31.Mode = BindingMode.TwoWay;
		staticResourceExtension20.Key = "ZeroConsumptionPIDIdtoPIDConverter";
		bindingExtension31.Converter = zeroConsumptionPIDIdtoPIDConverter;
		bindingExtension31.Path = "ZeroConsumptionPIDId";
		bindingExtension31.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ZeroConsumptionPIDId, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ZeroConsumptionPIDId = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ZeroConsumptionPIDId")
		});
		bindingExtension31.TypedBinding.Mode = bindingExtension31.Mode;
		bindingExtension31.TypedBinding.Converter = bindingExtension31.Converter;
		bindingExtension31.TypedBinding.ConverterParameter = bindingExtension31.ConverterParameter;
		bindingExtension31.TypedBinding.StringFormat = bindingExtension31.StringFormat;
		bindingExtension31.TypedBinding.Source = bindingExtension31.Source;
		bindingExtension31.TypedBinding.UpdateSourceEventName = bindingExtension31.UpdateSourceEventName;
		bindingExtension31.TypedBinding.FallbackValue = bindingExtension31.FallbackValue;
		bindingExtension31.TypedBinding.TargetNullValue = bindingExtension31.TargetNullValue;
		BindingBase typedBinding31 = bindingExtension31.TypedBinding;
		settingsLongPicker2.SetBinding(SettingsLongPicker.ValueProperty, typedBinding31);
		verticalStackLayout2.Children.Add(settingsLongPicker2);
		translateExtension24.Text = "settingsFuel_ZeroConsumptionTreatValue";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding25);
		bindingExtension32.Mode = BindingMode.OneWay;
		bindingExtension32.Path = "UseCustomPIDForZeroConsumption";
		bindingExtension32.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseCustomPIDForZeroConsumption, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseCustomPIDForZeroConsumption")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding32 = bindingExtension32.TypedBinding;
		settingsCheckBox5.SetBinding(VisualElement.IsEnabledProperty, typedBinding32);
		bindingExtension33.Mode = BindingMode.TwoWay;
		bindingExtension33.Path = "ZeroConsumptionWhenZero";
		bindingExtension33.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ZeroConsumptionWhenZero, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ZeroConsumptionWhenZero = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ZeroConsumptionWhenZero")
		});
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding33 = bindingExtension33.TypedBinding;
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding33);
		verticalStackLayout2.Children.Add(settingsCheckBox5);
		translateExtension25.Text = "settingsFuel_InjectorPerformance";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsNumericEntry7.SetBinding(SettingsEntryItemBase.TitleProperty, binding26);
		settingsNumericEntry7.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("5000", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericEntry7.SetValue(maximumProperty2, result8);
		BindableProperty minimumProperty7 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result9);
		settingsNumericEntry7.SetValue(minimumProperty7, result9);
		bindingExtension34.Mode = BindingMode.TwoWay;
		bindingExtension34.Path = "InjectorFlow";
		bindingExtension34.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.InjectorFlow, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InjectorFlow = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "InjectorFlow")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding34 = bindingExtension34.TypedBinding;
		settingsNumericEntry7.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding34);
		verticalStackLayout2.Children.Add(settingsNumericEntry7);
		bindingExtension35.Mode = BindingMode.OneWay;
		staticResourceExtension21.Key = "FuelSchemeMAPToTrueConverter";
		bindingExtension35.Converter = communityToolkitValueConverter2;
		bindingExtension35.Path = "FuelFlowCalculationScheme";
		bindingExtension35.TypedBinding = new TypedBinding<SharedSettings, FuelFlowCalculationSchemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelFlowCalculationScheme, true) : default((FuelFlowCalculationSchemes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelFlowCalculationScheme")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding35 = bindingExtension35.TypedBinding;
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding35);
		staticResourceExtension22.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array16;
		int num153;
		object[] array15 = (array16 = new object[(num153 = 0) + 4]);
		array15[0] = verticalStackLayout;
		array15[1] = verticalStackLayout2;
		array15[2] = scrollView;
		array15[3] = settingsFuelRate;
		object obj13;
		xamlServiceProvider9.Add(typeFromHandle10, obj13 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(425, 152)));
		object obj14 = staticResourceExtension34.ProvideValue(xamlServiceProvider9);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		staticResourceExtension23.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array18;
		int num154;
		object[] array17 = (array18 = new object[(num154 = 0) + 5]);
		array17[0] = label3;
		array17[1] = verticalStackLayout;
		array17[2] = verticalStackLayout2;
		array17[3] = scrollView;
		array17[4] = settingsFuelRate;
		object obj15;
		xamlServiceProvider10.Add(typeFromHandle11, obj15 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(426, 24)));
		object obj16 = staticResourceExtension35.ProvideValue(xamlServiceProvider10);
		label3.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension26.Text = "settingsFuel_VolumetricEfficiency";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding27);
		verticalStackLayout.Children.Add(label3);
		translateExtension27.Text = "settingsFuel_VE1000";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsNumericEntry8.SetBinding(SettingsEntryItemBase.TitleProperty, binding28);
		settingsNumericEntry8.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result10);
		settingsNumericEntry8.SetValue(maximumProperty3, result10);
		BindableProperty minimumProperty8 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result11);
		settingsNumericEntry8.SetValue(minimumProperty8, result11);
		bindingExtension36.Mode = BindingMode.TwoWay;
		bindingExtension36.Path = "VE1000";
		bindingExtension36.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE1000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE1000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE1000")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding36 = bindingExtension36.TypedBinding;
		settingsNumericEntry8.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding36);
		verticalStackLayout.Children.Add(settingsNumericEntry8);
		translateExtension28.Text = "settingsFuel_VE2000";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsNumericEntry9.SetBinding(SettingsEntryItemBase.TitleProperty, binding29);
		settingsNumericEntry9.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result12);
		settingsNumericEntry9.SetValue(maximumProperty4, result12);
		BindableProperty minimumProperty9 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result13);
		settingsNumericEntry9.SetValue(minimumProperty9, result13);
		bindingExtension37.Mode = BindingMode.TwoWay;
		bindingExtension37.Path = "VE2000";
		bindingExtension37.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE2000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE2000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE2000")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		settingsNumericEntry9.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding37);
		verticalStackLayout.Children.Add(settingsNumericEntry9);
		translateExtension29.Text = "settingsFuel_VE3000";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsNumericEntry10.SetBinding(SettingsEntryItemBase.TitleProperty, binding30);
		settingsNumericEntry10.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty5 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result14);
		settingsNumericEntry10.SetValue(maximumProperty5, result14);
		BindableProperty minimumProperty10 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result15);
		settingsNumericEntry10.SetValue(minimumProperty10, result15);
		bindingExtension38.Mode = BindingMode.TwoWay;
		bindingExtension38.Path = "VE3000";
		bindingExtension38.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE3000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE3000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE3000")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding38 = bindingExtension38.TypedBinding;
		settingsNumericEntry10.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding38);
		verticalStackLayout.Children.Add(settingsNumericEntry10);
		translateExtension30.Text = "settingsFuel_VE4000";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		settingsNumericEntry11.SetBinding(SettingsEntryItemBase.TitleProperty, binding31);
		settingsNumericEntry11.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty6 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result16);
		settingsNumericEntry11.SetValue(maximumProperty6, result16);
		BindableProperty minimumProperty11 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result17);
		settingsNumericEntry11.SetValue(minimumProperty11, result17);
		bindingExtension39.Mode = BindingMode.TwoWay;
		bindingExtension39.Path = "VE4000";
		bindingExtension39.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE4000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE4000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE4000")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding39 = bindingExtension39.TypedBinding;
		settingsNumericEntry11.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding39);
		verticalStackLayout.Children.Add(settingsNumericEntry11);
		translateExtension31.Text = "settingsFuel_VE5000";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		settingsNumericEntry12.SetBinding(SettingsEntryItemBase.TitleProperty, binding32);
		settingsNumericEntry12.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty7 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result18);
		settingsNumericEntry12.SetValue(maximumProperty7, result18);
		BindableProperty minimumProperty12 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result19);
		settingsNumericEntry12.SetValue(minimumProperty12, result19);
		bindingExtension40.Mode = BindingMode.TwoWay;
		bindingExtension40.Path = "VE5000";
		bindingExtension40.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE5000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE5000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE5000")
		});
		bindingExtension40.TypedBinding.Mode = bindingExtension40.Mode;
		bindingExtension40.TypedBinding.Converter = bindingExtension40.Converter;
		bindingExtension40.TypedBinding.ConverterParameter = bindingExtension40.ConverterParameter;
		bindingExtension40.TypedBinding.StringFormat = bindingExtension40.StringFormat;
		bindingExtension40.TypedBinding.Source = bindingExtension40.Source;
		bindingExtension40.TypedBinding.UpdateSourceEventName = bindingExtension40.UpdateSourceEventName;
		bindingExtension40.TypedBinding.FallbackValue = bindingExtension40.FallbackValue;
		bindingExtension40.TypedBinding.TargetNullValue = bindingExtension40.TargetNullValue;
		BindingBase typedBinding40 = bindingExtension40.TypedBinding;
		settingsNumericEntry12.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding40);
		verticalStackLayout.Children.Add(settingsNumericEntry12);
		translateExtension32.Text = "settingsFuel_VE6000";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsNumericEntry13.SetBinding(SettingsEntryItemBase.TitleProperty, binding33);
		settingsNumericEntry13.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty8 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result20);
		settingsNumericEntry13.SetValue(maximumProperty8, result20);
		BindableProperty minimumProperty13 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result21);
		settingsNumericEntry13.SetValue(minimumProperty13, result21);
		bindingExtension41.Mode = BindingMode.TwoWay;
		bindingExtension41.Path = "VE6000";
		bindingExtension41.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE6000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE6000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE6000")
		});
		bindingExtension41.TypedBinding.Mode = bindingExtension41.Mode;
		bindingExtension41.TypedBinding.Converter = bindingExtension41.Converter;
		bindingExtension41.TypedBinding.ConverterParameter = bindingExtension41.ConverterParameter;
		bindingExtension41.TypedBinding.StringFormat = bindingExtension41.StringFormat;
		bindingExtension41.TypedBinding.Source = bindingExtension41.Source;
		bindingExtension41.TypedBinding.UpdateSourceEventName = bindingExtension41.UpdateSourceEventName;
		bindingExtension41.TypedBinding.FallbackValue = bindingExtension41.FallbackValue;
		bindingExtension41.TypedBinding.TargetNullValue = bindingExtension41.TargetNullValue;
		BindingBase typedBinding41 = bindingExtension41.TypedBinding;
		settingsNumericEntry13.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding41);
		verticalStackLayout.Children.Add(settingsNumericEntry13);
		translateExtension33.Text = "settingsFuel_VE7000";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		settingsNumericEntry14.SetBinding(SettingsEntryItemBase.TitleProperty, binding34);
		settingsNumericEntry14.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty9 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result22);
		settingsNumericEntry14.SetValue(maximumProperty9, result22);
		BindableProperty minimumProperty14 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result23);
		settingsNumericEntry14.SetValue(minimumProperty14, result23);
		bindingExtension42.Mode = BindingMode.TwoWay;
		bindingExtension42.Path = "VE7000";
		bindingExtension42.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VE7000, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VE7000 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VE7000")
		});
		bindingExtension42.TypedBinding.Mode = bindingExtension42.Mode;
		bindingExtension42.TypedBinding.Converter = bindingExtension42.Converter;
		bindingExtension42.TypedBinding.ConverterParameter = bindingExtension42.ConverterParameter;
		bindingExtension42.TypedBinding.StringFormat = bindingExtension42.StringFormat;
		bindingExtension42.TypedBinding.Source = bindingExtension42.Source;
		bindingExtension42.TypedBinding.UpdateSourceEventName = bindingExtension42.UpdateSourceEventName;
		bindingExtension42.TypedBinding.FallbackValue = bindingExtension42.FallbackValue;
		bindingExtension42.TypedBinding.TargetNullValue = bindingExtension42.TargetNullValue;
		BindingBase typedBinding42 = bindingExtension42.TypedBinding;
		settingsNumericEntry14.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding42);
		verticalStackLayout.Children.Add(settingsNumericEntry14);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		staticResourceExtension24.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array20;
		int num155;
		object[] array19 = (array20 = new object[(num155 = 0) + 4]);
		array19[0] = label4;
		array19[1] = verticalStackLayout2;
		array19[2] = scrollView;
		array19[3] = settingsFuelRate;
		object obj17;
		xamlServiceProvider11.Add(typeFromHandle12, obj17 = new SimpleValueTargetProvider(array19, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(471, 20)));
		object obj18 = staticResourceExtension36.ProvideValue(xamlServiceProvider11);
		label4.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension34.Text = "settingsFuel_CompatibilityPatches";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding35);
		verticalStackLayout2.Children.Add(label4);
		translateExtension35.Text = "settingsFuel_FilterWrongAFValues";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension35).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding36);
		bindingExtension43.Mode = BindingMode.TwoWay;
		bindingExtension43.Path = "FilterWrongAFValues";
		bindingExtension43.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.FilterWrongAFValues, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FilterWrongAFValues = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FilterWrongAFValues")
		});
		bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
		bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
		bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
		bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
		bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
		bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
		bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
		bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
		BindingBase typedBinding43 = bindingExtension43.TypedBinding;
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding43);
		verticalStackLayout2.Children.Add(settingsCheckBox6);
		translateExtension36.Text = "settingsFuel_FilterRPM300";
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)translateExtension36).ProvideValue((IServiceProvider)null);
		settingsCheckBox7.SetBinding(SettingsItemBase.TitleProperty, binding37);
		bindingExtension44.Mode = BindingMode.TwoWay;
		bindingExtension44.Path = "FilterRPM300";
		bindingExtension44.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.FilterRPM300, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FilterRPM300 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FilterRPM300")
		});
		bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
		bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
		bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
		bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
		bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
		bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
		bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
		bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
		BindingBase typedBinding44 = bindingExtension44.TypedBinding;
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding44);
		verticalStackLayout2.Children.Add(settingsCheckBox7);
		translateExtension37.Text = "settingsFuel_UseFixedAFR";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension37).ProvideValue((IServiceProvider)null);
		settingsCheckBox8.SetBinding(SettingsItemBase.TitleProperty, binding38);
		bindingExtension45.Mode = BindingMode.TwoWay;
		bindingExtension45.Path = "FuelFlowUseFixedAFR";
		bindingExtension45.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelFlowUseFixedAFR, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelFlowUseFixedAFR = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelFlowUseFixedAFR")
		});
		bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
		bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
		bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
		bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
		bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
		bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
		bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
		bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
		BindingBase typedBinding45 = bindingExtension45.TypedBinding;
		settingsCheckBox8.SetBinding(SettingsCheckBox.ValueProperty, typedBinding45);
		verticalStackLayout2.Children.Add(settingsCheckBox8);
		translateExtension38.Text = "settingsFuel_DefaultSearchOrder";
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)translateExtension38).ProvideValue((IServiceProvider)null);
		settingsCheckBox9.SetBinding(SettingsItemBase.TitleProperty, binding39);
		bindingExtension46.Mode = BindingMode.TwoWay;
		bindingExtension46.Path = "SensorsSearchOrderDefault";
		bindingExtension46.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SensorsSearchOrderDefault, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SensorsSearchOrderDefault = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SensorsSearchOrderDefault")
		});
		bindingExtension46.TypedBinding.Mode = bindingExtension46.Mode;
		bindingExtension46.TypedBinding.Converter = bindingExtension46.Converter;
		bindingExtension46.TypedBinding.ConverterParameter = bindingExtension46.ConverterParameter;
		bindingExtension46.TypedBinding.StringFormat = bindingExtension46.StringFormat;
		bindingExtension46.TypedBinding.Source = bindingExtension46.Source;
		bindingExtension46.TypedBinding.UpdateSourceEventName = bindingExtension46.UpdateSourceEventName;
		bindingExtension46.TypedBinding.FallbackValue = bindingExtension46.FallbackValue;
		bindingExtension46.TypedBinding.TargetNullValue = bindingExtension46.TargetNullValue;
		BindingBase typedBinding46 = bindingExtension46.TypedBinding;
		settingsCheckBox9.SetBinding(SettingsCheckBox.ValueProperty, typedBinding46);
		verticalStackLayout2.Children.Add(settingsCheckBox9);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(479, 17)));
		object obj19 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? ((object)(bool)obj19) : obj19);
		staticResourceExtension25.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array22;
		int num156;
		object[] array21 = (array22 = new object[(num156 = 0) + 5]);
		array21[0] = appThemeBindingExtension2;
		array21[1] = boxView;
		array21[2] = verticalStackLayout2;
		array21[3] = scrollView;
		array21[4] = settingsFuelRate;
		object obj20;
		xamlServiceProvider13.Add(typeFromHandle13, obj20 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(482, 17)));
		object light2 = staticResourceExtension37.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension2.Light = light2;
		staticResourceExtension26.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array24;
		int num157;
		object[] array23 = (array24 = new object[(num157 = 0) + 5]);
		array23[0] = appThemeBindingExtension2;
		array23[1] = boxView;
		array23[2] = verticalStackLayout2;
		array23[3] = scrollView;
		array23[4] = settingsFuelRate;
		object obj21;
		xamlServiceProvider14.Add(typeFromHandle14, obj21 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelRate));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(482, 17)));
		object dark2 = staticResourceExtension38.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension2.Dark = dark2;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(482, 17)));
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider15);
		boxView.SetBinding(BoxView.ColorProperty, binding40);
		verticalStackLayout2.Children.Add(boxView);
		scrollView.Content = verticalStackLayout2;
		settingsFuelRate.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
