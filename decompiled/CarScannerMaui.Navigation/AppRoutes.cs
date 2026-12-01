using System.Collections.Generic;
using CarScannerMaui.Coding;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Coding.PagesV2;
using CarScannerMaui.Coding.PagesV2.VAG_MQB;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.ItemEditor;
using CarScannerMaui.DataRecorder;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.DTC;
using CarScannerMaui.DTCv2;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.Pages;
using CarScannerMaui.Settings.SettingsPages;
using Microsoft.Maui.Controls;

namespace CarScannerMaui.Navigation;

public static class AppRoutes
{
	public static class Roots
	{
		private const string SectionName = "Root";

		public static readonly RootRoute WelcomePage_Language = Create<WelcomePage_Language>();

		public static readonly RootRoute WelcomePage_EULA = Create<WelcomePage_EULA>();

		public static readonly RootRoute CrashPage = Create<CrashPage>();

		public static readonly RootRoute SimpleMainPage = Create<SimpleMainPage>();

		private static RootRoute Create<TPage>() where TPage : Page
		{
			return new RootRoute("//Root/" + typeof(TPage).Name);
		}
	}

	public static class WelcomePages
	{
		private const string SectionName = "WelcomePages";

		public static readonly PageRoute<WelcomePage_AdapterInfo> WelcomePage_AdapterInfo = Create<WelcomePage_AdapterInfo>();

		public static readonly PageRoute<WelcomePage_FuelConsumption> WelcomePage_FuelConsumption = Create<WelcomePage_FuelConsumption>();

		public static readonly PageRoute<WelcomePage_Interface> WelcomePage_Interface = Create<WelcomePage_Interface>();

		public static readonly PageRoute<WelcomePage_Privacy> WelcomePage_Privacy = Create<WelcomePage_Privacy>();

		public static readonly PageRoute<WelcomePage_Units> WelcomePage_Units = Create<WelcomePage_Units>();

		public static readonly PageRoute<WelcomePage_RusActivation> WelcomePage_RusActivation = Create<WelcomePage_RusActivation>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[6] { WelcomePage_AdapterInfo, WelcomePage_FuelConsumption, WelcomePage_Interface, WelcomePage_Privacy, WelcomePage_Units, WelcomePage_RusActivation });

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("WelcomePages/" + typeof(TPage).Name);
		}
	}

	public static class Selectors
	{
		private const string SectionName = "Selectors";

		public static readonly PageRoute<BrandSelectorPage, BrandSelectorPageNavigationArgs> BrandSelectorPage = Create<BrandSelectorPage, BrandSelectorPageNavigationArgs>();

		public static readonly PageRoute<BTDeviceSelectorPage> BTDeviceSelectorPage = Create<BTDeviceSelectorPage>();

		public static readonly PageRoute<BTLEDeviceSelectorPage> BTLEDeviceSelectorPage = Create<BTLEDeviceSelectorPage>();

		public static readonly PageRoute<ProfileSelectorPage, ProfileSelectorPageNavigationArgs> ProfileSelectorPage = Create<ProfileSelectorPage, ProfileSelectorPageNavigationArgs>();

		public static readonly PageRoute<PidSelectorSimple, PidSelectorSimpleNavigationArgs> PidSelectorSimple = Create<PidSelectorSimple, PidSelectorSimpleNavigationArgs>();

		public static readonly PageRoute<PidSelectorPageWithLiveData, PidSelectorPageWithLiveDataNavigationArgs> PidSelectorPageWithLiveData = Create<PidSelectorPageWithLiveData, PidSelectorPageWithLiveDataNavigationArgs>();

		public static readonly PageRoute<MultiPidSelectorSimple, MultiPidSelectorSimpleNavigationArgs> MultiPidSelectorSimple = Create<MultiPidSelectorSimple, MultiPidSelectorSimpleNavigationArgs>();

		public static readonly PageRoute<MultiPidSelectorWithLiveData, MultiPidSelectorWithLiveDataNavigationArgs> MultiPidSelectorWithLiveData = Create<MultiPidSelectorWithLiveData, MultiPidSelectorWithLiveDataNavigationArgs>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[8] { BrandSelectorPage, BTDeviceSelectorPage, BTLEDeviceSelectorPage, ProfileSelectorPage, PidSelectorSimple, PidSelectorPageWithLiveData, MultiPidSelectorSimple, MultiPidSelectorWithLiveData });

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("Selectors/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("Selectors/" + typeof(TPage).Name);
		}
	}

	public static class Settings
	{
		private const string SectionName = "Settings";

		public static readonly PageRoute<ContactDeveloperAnswerPage, ContactDeveloperAnswerNavigationArgs> ContactDeveloperAnswerPage = new PageRoute<ContactDeveloperAnswerPage, ContactDeveloperAnswerNavigationArgs>(GetRoute<ContactDeveloperAnswerPage>());

		public static readonly PageRoute<ContactDeveloperChooseQuestionPage> ContactDeveloperChooseQuestionPage = new PageRoute<ContactDeveloperChooseQuestionPage>(GetRoute<ContactDeveloperChooseQuestionPage>());

		public static readonly PageRoute<ContactDeveloperFormPage, ContactDeveloperFormNavigationArgs> ContactDeveloperFormPage = new PageRoute<ContactDeveloperFormPage, ContactDeveloperFormNavigationArgs>(GetRoute<ContactDeveloperFormPage>());

		public static readonly PageRoute<CustomCodingEditor, CustomCodingEditorNavigationArgs> CustomCodingEditor = new PageRoute<CustomCodingEditor, CustomCodingEditorNavigationArgs>(GetRoute<CustomCodingEditor>());

		public static readonly PageRoute<CustomPIDEditor, CustomPidEditorNavigationArgs> CustomPIDEditor = new PageRoute<CustomPIDEditor, CustomPidEditorNavigationArgs>(GetRoute<CustomPIDEditor>());

		public static readonly PageRoute<DroidPermissionRequestPage> DroidPermissionRequestPage = new PageRoute<DroidPermissionRequestPage>(GetRoute<DroidPermissionRequestPage>());

		public static readonly PageRoute<SettingsAbrp> SettingsAbrp = new PageRoute<SettingsAbrp>(GetRoute<SettingsAbrp>());

		public static readonly PageRoute<SettingsBackupPage> SettingsBackupPage = new PageRoute<SettingsBackupPage>(GetRoute<SettingsBackupPage>());

		public static readonly PageRoute<SettingsConnection> SettingsConnection = new PageRoute<SettingsConnection>(GetRoute<SettingsConnection>());

		public static readonly PageRoute<SettingsConnectionCompatibility> SettingsConnectionCompatibility = new PageRoute<SettingsConnectionCompatibility>(GetRoute<SettingsConnectionCompatibility>());

		public static readonly PageRoute<SettingsConnectionELM327Advanced> SettingsConnectionELM327Advanced = new PageRoute<SettingsConnectionELM327Advanced>(GetRoute<SettingsConnectionELM327Advanced>());

		public static readonly PageRoute<SettingsConnectionInit> SettingsConnectionInit = new PageRoute<SettingsConnectionInit>(GetRoute<SettingsConnectionInit>());

		public static readonly PageRoute<SettingsConnectionOptimizations> SettingsConnectionOptimizations = new PageRoute<SettingsConnectionOptimizations>(GetRoute<SettingsConnectionOptimizations>());

		public static readonly PageRoute<SettingsCustomCodingsListPage> SettingsCustomCodingsListPage = new PageRoute<SettingsCustomCodingsListPage>(GetRoute<SettingsCustomCodingsListPage>());

		public static readonly PageRoute<SettingsDashboard> SettingsDashboard = new PageRoute<SettingsDashboard>(GetRoute<SettingsDashboard>());

		public static readonly PageRoute<SettingsELMFailPage> SettingsELMFailPage = new PageRoute<SettingsELMFailPage>(GetRoute<SettingsELMFailPage>());

		public static readonly PageRoute<SettingsFuelCalibration> SettingsFuelCalibration = new PageRoute<SettingsFuelCalibration>(GetRoute<SettingsFuelCalibration>());

		public static readonly PageRoute<SettingsFuelRate> SettingsFuelRate = new PageRoute<SettingsFuelRate>(GetRoute<SettingsFuelRate>());

		public static readonly PageRoute<SettingsGarage> SettingsGarage = new PageRoute<SettingsGarage>(GetRoute<SettingsGarage>());

		public static readonly PageRoute<SettingsInfo> SettingsInfo = new PageRoute<SettingsInfo>(GetRoute<SettingsInfo>());

		public static readonly PageRoute<SettingsInterface> SettingsInterface = new PageRoute<SettingsInterface>(GetRoute<SettingsInterface>());

		public static readonly PageRoute<SettingsMainScreenConfiguration> SettingsMainScreenConfiguration = new PageRoute<SettingsMainScreenConfiguration>(GetRoute<SettingsMainScreenConfiguration>());

		public static readonly PageRoute<SettingsPidOverridePage, SettingsPidOverrideNavigationArgs> SettingsPidOverridePage = new PageRoute<SettingsPidOverridePage, SettingsPidOverrideNavigationArgs>(GetRoute<SettingsPidOverridePage>());

		public static readonly PageRoute<SettingsRootPage> SettingsRootPage = new PageRoute<SettingsRootPage>(GetRoute<SettingsRootPage>());

		public static readonly PageRoute<SettingsSensors> SettingsSensors = new PageRoute<SettingsSensors>(GetRoute<SettingsSensors>());

		public static readonly PageRoute<SettingsSensorsList, SettingsSensorsListNavigationArgs> SettingsSensorsList = new PageRoute<SettingsSensorsList, SettingsSensorsListNavigationArgs>(GetRoute<SettingsSensorsList>());

		public static readonly PageRoute<SettingsUnits> SettingsUnits = new PageRoute<SettingsUnits>(GetRoute<SettingsUnits>());

		public static readonly PageRoute<SettingsVehicleOptions> SettingsVehicleOptions = new PageRoute<SettingsVehicleOptions>(GetRoute<SettingsVehicleOptions>());

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[28]
		{
			ContactDeveloperAnswerPage, ContactDeveloperChooseQuestionPage, ContactDeveloperFormPage, CustomCodingEditor, CustomPIDEditor, DroidPermissionRequestPage, SettingsAbrp, SettingsBackupPage, SettingsConnection, SettingsConnectionCompatibility,
			SettingsConnectionELM327Advanced, SettingsConnectionInit, SettingsConnectionOptimizations, SettingsCustomCodingsListPage, SettingsDashboard, SettingsELMFailPage, SettingsFuelCalibration, SettingsFuelRate, SettingsGarage, SettingsInfo,
			SettingsInterface, SettingsMainScreenConfiguration, SettingsPidOverridePage, SettingsRootPage, SettingsSensors, SettingsSensorsList, SettingsUnits, SettingsVehicleOptions
		});

		private static string GetRoute<TPage>() where TPage : Page
		{
			return "Settings/" + typeof(TPage).Name;
		}
	}

	public static class MainPages
	{
		private const string SectionName = "MainPages";

		public static readonly PageRoute<AllSensorsPage> AllSensorsPage = Create<AllSensorsPage>();

		public static readonly PageRoute<CombinedChartPage> CombinedChartPage = Create<CombinedChartPage>();

		public static readonly PageRoute<EcoTestPage> EcoTestPage = Create<EcoTestPage>();

		public static readonly PageRoute<EcuInfoPage> EcuInfoPage = Create<EcuInfoPage>();

		public static readonly PageRoute<FreezeFramePage> FreezeFramePage = Create<FreezeFramePage>();

		public static readonly PageRoute<LiveDataChartPage, LiveDataChartPageNavigationArgs> LiveDataChartPage = Create<LiveDataChartPage, LiveDataChartPageNavigationArgs>();

		public static readonly PageRoute<Mode06Page> Mode06Page = Create<Mode06Page>();

		public static readonly PageRoute<SpeedTestPage> SpeedTestPage = Create<SpeedTestPage>();

		public static readonly PageRoute<TerminalPage> TerminalPage = Create<TerminalPage>();

		public static readonly PageRoute<TripsPage> TripsPage = Create<TripsPage>();

		public static readonly PageRoute<InAppPurchasePageV2> InAppPurchasePageV2 = Create<InAppPurchasePageV2>();

		public static readonly PageRoute<InAppPurchasePageRUS> InAppPurchasePageRUS = Create<InAppPurchasePageRUS>();

		public static readonly PageRoute<PageEULA> PageEULA = Create<PageEULA>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[13]
		{
			AllSensorsPage, CombinedChartPage, EcoTestPage, EcuInfoPage, FreezeFramePage, LiveDataChartPage, Mode06Page, SpeedTestPage, TerminalPage, TripsPage,
			InAppPurchasePageV2, InAppPurchasePageRUS, PageEULA
		});

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("MainPages/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("MainPages/" + typeof(TPage).Name);
		}
	}

	public static class FirstSetupPages
	{
		private const string SectionName = "FirstSetupPages";

		public static readonly PageRoute<FirstTimeConnectionPage> FirstTimeConnectionPage = Create<FirstTimeConnectionPage>();

		public static readonly PageRoute<ConnectionPermissionsPage, ConnectionPermissionsPageNavigationArgs> ConnectionPermissionsPage = Create<ConnectionPermissionsPage, ConnectionPermissionsPageNavigationArgs>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[2] { FirstTimeConnectionPage, ConnectionPermissionsPage });

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("FirstSetupPages/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("FirstSetupPages/" + typeof(TPage).Name);
		}
	}

	public static class Coding
	{
		private const string SectionName = "Coding";

		public static readonly PageRoute<CodingBackupPage> CodingBackupPage = Create<CodingBackupPage>();

		public static readonly PageRoute<CodingListPageV2, CodingListPageV2NavigationArgs> CodingListPageV2 = Create<CodingListPageV2, CodingListPageV2NavigationArgs>();

		public static readonly PageRoute<CodingModeSelectionV2> CodingModeSelectionV2 = Create<CodingModeSelectionV2>();

		public static readonly PageRoute<CodingServiceProcedurePage, ICodingContainer> CodingServiceProcedurePage = Create<CodingServiceProcedurePage, ICodingContainer>();

		public static readonly PageRoute<CodingWithHexInput, ICodingContainer> CodingWithHexInput = Create<CodingWithHexInput, ICodingContainer>();

		public static readonly PageRoute<LongCodingPage, ICodingContainer> LongCodingPage = Create<LongCodingPage, ICodingContainer>();

		public static readonly PageRoute<ToyotaTPMS2APage, ICodingContainer> ToyotaTPMS2APage = Create<ToyotaTPMS2APage, ICodingContainer>();

		public static readonly PageRoute<TPMS4WheelsPage, ICodingContainer> TPMS4WheelsPage = Create<TPMS4WheelsPage, ICodingContainer>();

		public static readonly PageRoute<UniversalCodingPageV2, ICodingContainer> UniversalCodingPageV2 = Create<UniversalCodingPageV2, ICodingContainer>();

		public static readonly PageRoute<CodingA5CustomizationPage, ICodingContainer> CodingA5CustomizationPage = Create<CodingA5CustomizationPage, ICodingContainer>();

		public static readonly PageRoute<CodingLightConfigurationPage, ICodingContainer> CodingLightConfigurationPage = Create<CodingLightConfigurationPage, ICodingContainer>();

		public static readonly PageRoute<CodingWithColorSelectionPage, ICodingContainer> CodingWithColorSelectionPage = Create<CodingWithColorSelectionPage, ICodingContainer>();

		public static readonly PageRoute<DataSetDumperPage, ICodingContainer> DataSetDumperPage = Create<DataSetDumperPage, ICodingContainer>();

		public static readonly PageRoute<FPAProfileCodingPage, ICodingContainer> FPAProfileCodingPage = Create<FPAProfileCodingPage, ICodingContainer>();

		public static readonly PageRoute<MQBTailGatePageCustomization, ICodingContainer> MQBTailGatePageCustomization = Create<MQBTailGatePageCustomization, ICodingContainer>();

		public static readonly PageRoute<VagRKDSPage, ICodingContainer> VagRKDSPage = Create<VagRKDSPage, ICodingContainer>();

		public static readonly PageRoute<ItemWithValueSelectorPage, ItemWithValueSelectorPageNavigationArgs> ItemWithValueSelectorPage = Create<ItemWithValueSelectorPage, ItemWithValueSelectorPageNavigationArgs>();

		public static readonly PageRoute<FPAProfileEditor, FPAProfile> FPAProfileEditor = Create<FPAProfileEditor, FPAProfile>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[18]
		{
			CodingBackupPage, CodingListPageV2, CodingModeSelectionV2, CodingServiceProcedurePage, CodingWithHexInput, ItemWithValueSelectorPage, LongCodingPage, ToyotaTPMS2APage, TPMS4WheelsPage, UniversalCodingPageV2,
			CodingA5CustomizationPage, CodingLightConfigurationPage, CodingWithColorSelectionPage, DataSetDumperPage, FPAProfileCodingPage, FPAProfileEditor, MQBTailGatePageCustomization, VagRKDSPage
		});

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("Coding/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("Coding/" + typeof(TPage).Name);
		}
	}

	public static class DTC
	{
		private const string SectionName = "DTC";

		public static readonly PageRoute<DTCWizardStartPage> DTCWizardStartPage = Create<DTCWizardStartPage>();

		public static readonly PageRoute<DTCWizardSetupPage, DTCWizardSetupPage.DTCMode> DTCWizardSetupPage = Create<DTCWizardSetupPage, DTCWizardSetupPage.DTCMode>();

		public static readonly PageRoute<DTCWizardResultsPage, DTCWizardResultsPageNavigationArgs> DTCWizardResultsPage = Create<DTCWizardResultsPage, DTCWizardResultsPageNavigationArgs>();

		public static readonly PageRoute<DTCv3Setup> DTCv3Setup = Create<DTCv3Setup>();

		public static readonly PageRoute<DTCv3Results, DTCv3ResultsNavigationArgs> DTCv3Results = Create<DTCv3Results, DTCv3ResultsNavigationArgs>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[5] { DTCWizardStartPage, DTCWizardSetupPage, DTCWizardResultsPage, DTCv3Setup, DTCv3Results });

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("DTC/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("DTC/" + typeof(TPage).Name);
		}
	}

	public static class DataRecorder
	{
		private const string SectionName = "DataRecorder";

		public static readonly PageRoute<DataRecorderDTCViewerPage, IDataRecordContainer> DataRecorderDTCViewerPage = Create<DataRecorderDTCViewerPage, IDataRecordContainer>();

		public static readonly PageRoute<DataRecorderFilesListPage> DataRecorderFilesListPage = Create<DataRecorderFilesListPage>();

		public static readonly PageRoute<DataRecorderMapWithChartPage, IDataRecordContainer> DataRecorderMapWithChartPage = Create<DataRecorderMapWithChartPage, IDataRecordContainer>();

		public static readonly PageRoute<DataRecorderMultiChartPage, IDataRecordContainer> DataRecorderMultiChartPage = Create<DataRecorderMultiChartPage, IDataRecordContainer>();

		public static readonly PageRoute<DataRecorderSeparateChartsPage, IDataRecordContainer> DataRecorderSeparateChartsPage = Create<DataRecorderSeparateChartsPage, IDataRecordContainer>();

		public static readonly PageRoute<DataRecorderSpeedTestViewerPage, IDataRecordContainer> DataRecorderSpeedTestViewerPage = Create<DataRecorderSpeedTestViewerPage, IDataRecordContainer>();

		public static readonly PageRoute<DataRecordItemsSelectorPage, IDataRecordContainer> DataRecordItemsSelectorPage = Create<DataRecordItemsSelectorPage, IDataRecordContainer>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[7] { DataRecorderDTCViewerPage, DataRecorderFilesListPage, DataRecorderMapWithChartPage, DataRecorderMultiChartPage, DataRecorderSeparateChartsPage, DataRecorderSpeedTestViewerPage, DataRecordItemsSelectorPage });

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("DataRecorder/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("DataRecorder/" + typeof(TPage).Name);
		}
	}

	public static class Dashboard
	{
		private const string SectionName = "Dashboard";

		public static readonly PageRoute<DashboardXamlPage> DashboardXamlPage = Create<DashboardXamlPage>();

		public static readonly PageRoute<DashboardItemEditorPage, DashboardItemEditorPageNavigationArgs> DashboardItemEditorPage = Create<DashboardItemEditorPage, DashboardItemEditorPageNavigationArgs>();

		public static readonly PageRoute<DashboardItemTypeSelector, DashboardItemTypeSelectorNavigationArgs> DashboardItemTypeSelector = Create<DashboardItemTypeSelector, DashboardItemTypeSelectorNavigationArgs>();

		public static readonly PageRoute<DashboardTemplateSelectorPage, DashboardTemplateSelectorPageNavigationArgs> DashboardTemplateSelectorPage = Create<DashboardTemplateSelectorPage, DashboardTemplateSelectorPageNavigationArgs>();

		public static readonly PageRoute<ColorPickerPage, ColorPickerPageNavigationArgs> ColorPickerPage = Create<ColorPickerPage, ColorPickerPageNavigationArgs>();

		internal static IReadOnlyList<PageRoute> All { get; } = new _003C_003Ez__ReadOnlyArray<PageRoute>(new PageRoute[5] { DashboardXamlPage, DashboardItemEditorPage, DashboardItemTypeSelector, DashboardTemplateSelectorPage, ColorPickerPage });

		private static PageRoute<TPage> Create<TPage>() where TPage : Page
		{
			return new PageRoute<TPage>("Dashboard/" + typeof(TPage).Name);
		}

		private static PageRoute<TPage, TArgument> Create<TPage, TArgument>() where TPage : Page where TArgument : notnull
		{
			return new PageRoute<TPage, TArgument>("Dashboard/" + typeof(TPage).Name);
		}
	}

	internal static IReadOnlyList<PageRoute> All { get; }

	static AppRoutes()
	{
		List<PageRoute> list = new List<PageRoute>();
		list.AddRange(Settings.All);
		list.AddRange(Selectors.All);
		list.AddRange(WelcomePages.All);
		list.AddRange(MainPages.All);
		list.AddRange(FirstSetupPages.All);
		list.AddRange(Coding.All);
		list.AddRange(DTC.All);
		list.AddRange(DataRecorder.All);
		list.AddRange(Dashboard.All);
		All = new _003C_003Ez__ReadOnlyList<PageRoute>(list);
	}
}
