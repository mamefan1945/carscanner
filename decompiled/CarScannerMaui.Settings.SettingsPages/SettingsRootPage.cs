using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Coding;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsRootPage.xaml")]
public class SettingsRootPage : ContentPagePlus
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ScrollView scrollView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnCoding;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnECUInfo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnConnectionProfile;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnDashboardSettings;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnVehicleOptions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction settingsAbrp;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSensors;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnRate;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnBuy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSubscriptions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnBackup;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnTerminal;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSettingsInfo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnCustomCodings;

	public string ConnectionDescription { get; set; } = "";

	public SettingsRootPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 25);
		UpdateConnectionDescription();
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnSettings");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!MainThread.IsMainThread)
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				OnNavigatedTo(args);
			});
			return;
		}
		if (!wasLoaded)
		{
			if (loadStarted)
			{
				return;
			}
			loadStarted = true;
			InitializeComponent();
			NavigatedTo += SettingsRootPage_NavigatedTo;
			NavigatedFrom += SettingsRootPage_NavigatedFrom;
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				btnRate.IsVisible = false;
			}
			if (!SharedSettings.Current.AdsProductPurchased || (SharedSettings.Current.AdsProductPurchased && SharedSettings.Current.WhitelistDeviceActivated))
			{
				btnBuy.IsVisible = true;
			}
			else
			{
				btnBuy.IsVisible = false;
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private void LockElement(object sender)
	{
		rootLayout.IsEnabled = false;
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = false;
		}
	}

	private async Task UnlockElement(object sender)
	{
		await Task.Delay(1000);
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = true;
		}
		rootLayout.IsEnabled = true;
	}

	private void SettingsRootPage_NavigatedFrom(object? sender, NavigatedFromEventArgs e)
	{
		LifecycleLogger.LogFire("SettingsRootPage_NavigatedFrom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 186);
		SharedSettings.Current.PropertyChanged -= Current_PropertyChanged;
		SharedSettings.Current.PropertyChanged += Current_PropertyChanged;
	}

	private void SettingsRootPage_NavigatedTo(object? sender, NavigatedToEventArgs e)
	{
		LifecycleLogger.LogFire("SettingsRootPage_NavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 194);
		SharedSettings.Current.PropertyChanged -= Current_PropertyChanged;
		SharedSettings.Current.PropertyChanged += Current_PropertyChanged;
		UpdateConnectionDescription();
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 204);
		SharedSettings.Current.PropertyChanged -= Current_PropertyChanged;
		return base.OnBackButtonPressed();
	}

	private void Current_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		bool flag;
		switch (e.PropertyName)
		{
		case "ConnectionType":
		case "BTDeviceName":
		case "BTLEDeviceName":
		case "WiFiServer":
		case "WiFiPort":
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			UpdateConnectionDescription();
		}
	}

	private void UpdateConnectionDescription()
	{
		switch (SharedSettings.Current.ConnectionType)
		{
		case ConnectionTypes.WiFi:
			ConnectionDescription = "Wi-Fi: " + SharedSettings.Current.WiFiServer + ":" + SharedSettings.Current.WiFiPort;
			break;
		case ConnectionTypes.Bluetooth:
		case ConnectionTypes.MFI_OBDLinkMXPlus:
			if (string.IsNullOrEmpty(SharedSettings.Current.BTDeviceName))
			{
				ConnectionDescription = "Bluetooth";
			}
			else
			{
				ConnectionDescription = "Bluetooth: " + SharedSettings.Current.BTDeviceName;
			}
			break;
		case ConnectionTypes.BluetoothLE:
			if (string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceName))
			{
				ConnectionDescription = "Bluetooth LE (4.0)";
			}
			else
			{
				ConnectionDescription = "Bluetooth LE (4.0): " + SharedSettings.Current.BTLEDeviceName;
			}
			break;
		case ConnectionTypes.USB:
		{
			string text = $"baud={SharedSettings.Current.USBSpeed}";
			if (!string.IsNullOrEmpty(SharedSettings.Current.USBVid))
			{
				string text2 = SharedSettings.Current.USBVid;
				if (!text2.StartsWith("0x"))
				{
					text2 = "0x" + text2;
				}
				text = text + ";vid=" + text2;
			}
			if (!string.IsNullOrEmpty(SharedSettings.Current.USBPid))
			{
				string text3 = SharedSettings.Current.USBPid;
				if (!text3.StartsWith("0x"))
				{
					text3 = "0x" + text3;
				}
				text = text + ";pid=" + text3;
			}
			ConnectionDescription = "USB (" + text + ")";
			break;
		}
		}
		OnPropertyChanged("ConnectionDescription");
	}

	private async void SettingsConnection_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsConnection_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 283);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsConnection);
		await UnlockElement(sender);
	}

	private async void SettingsInterface_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsInterface_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 292);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsInterface);
		await UnlockElement(sender);
	}

	private async void SettingsUnits_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsUnits_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 300);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsUnits);
		await UnlockElement(sender);
	}

	private async void SettingsFuel_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsFuel_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 310);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsFuelRate);
		await UnlockElement(sender);
	}

	private async void btnDashboardSettings_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDashboardSettings_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 318);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsDashboard);
		await UnlockElement(sender);
	}

	private async void btnSettingsInfo_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSettingsInfo_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 326);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsInfo);
		await UnlockElement(sender);
	}

	private async void btnConnectionProfile_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnConnectionProfile_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 334);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BrandSelectorPage, new BrandSelectorPageNavigationArgs(null));
		await UnlockElement(sender);
	}

	private async void btnVehicleOptions_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnVehicleOptions_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 342);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsVehicleOptions);
		await UnlockElement(sender);
	}

	private async void btnSensors_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSensors_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 350);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensors);
		await UnlockElement(sender);
	}

	private async void btnBackup_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnBackup_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 359);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsBackupPage);
		await UnlockElement(sender);
	}

	private async void btnMyCars_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnMyCars_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 367);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsGarage);
		await UnlockElement(sender);
	}

	private async void SettingsAction_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsAction_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 387);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperChooseQuestionPage);
		await UnlockElement(sender);
	}

	private async void btnTerminal_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnTerminal_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 395);
		if (App.OBDSimulator.IsActive)
		{
			await AppNavigation.GoToAsync(AppRoutes.MainPages.TerminalPage);
		}
		else if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
		{
			if (await DisplayAlertAsync(Translate.GetString("terminal_ConnectToELMOnlyTitle"), Translate.GetString("terminal_ConnectToELMOnlyText"), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToRootAsync();
				await SimpleMainPage.Instance.StartConnection(InitECU: false);
				if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToELM)
				{
					await AppNavigation.GoToAsync(AppRoutes.MainPages.TerminalPage);
				}
			}
		}
		else if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU || App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToELM)
		{
			await AppNavigation.GoToAsync(AppRoutes.MainPages.TerminalPage);
		}
	}

	private async void btnCoding_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCoding_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 424);
		if (!CodingListModel.IsCodingAvailable(checkVin: false))
		{
			await DisplayAlertAsync(Translate.GetString("coding_ModeNotSupportedTitle"), Translate.GetString("coding_ModeNotSupportedText"), "OK");
			return;
		}
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
		OBDRequestProducerStatic.CurrentWorkingMode = WorkingModes.Exclusive;
		await AppNavigation.GoToAsync(AppRoutes.Coding.CodingModeSelectionV2);
	}

	private async void btnECUInfo_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnECUInfo_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 437);
		await AppNavigation.GoToAsync(AppRoutes.MainPages.EcuInfoPage);
	}

	private async void btnBuy_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnBuy_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 443);
		LockElement(sender);
		if (PlatformHelper.AppMarket != Markets.RUS)
		{
			await AppNavigation.GoToAsync(AppRoutes.MainPages.InAppPurchasePageV2);
		}
		else
		{
			await AppNavigation.GoToAsync(AppRoutes.MainPages.InAppPurchasePageRUS);
		}
		await UnlockElement(sender);
	}

	private async void btnSubscriptions_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSubscriptions_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 458);
		try
		{
			await Launcher.OpenAsync("https://play.google.com/store/account/subscriptions");
		}
		catch (Exception)
		{
		}
	}

	private void btnRate_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnRate_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 471);
		PlatformHelper.CommonService.RequestRating(forceOpenMarket: true);
	}

	private async void btnCustomCodings_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCustomCodings_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 477);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsCustomCodingsListPage);
		await UnlockElement(sender);
	}

	private async void settingsAbrp_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("settingsAbrp_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsRootPage.xaml.cs", 485);
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsAbrp);
		await UnlockElement(sender);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("scrollView")]
	[MemberNotNull("rootLayout")]
	[MemberNotNull("btnCoding")]
	[MemberNotNull("btnECUInfo")]
	[MemberNotNull("btnConnectionProfile")]
	[MemberNotNull("btnDashboardSettings")]
	[MemberNotNull("btnVehicleOptions")]
	[MemberNotNull("settingsAbrp")]
	[MemberNotNull("btnSensors")]
	[MemberNotNull("btnRate")]
	[MemberNotNull("btnBuy")]
	[MemberNotNull("btnSubscriptions")]
	[MemberNotNull("btnBackup")]
	[MemberNotNull("btnTerminal")]
	[MemberNotNull("btnSettingsInfo")]
	[MemberNotNull("btnCustomCodings")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		BoolToNegativeConverter value = new BoolToNegativeConverter();
		EmptyStringToNotSelectedConverter value2 = new EmptyStringToNotSelectedConverter();
		ConnectionSettingsToStringMultiConverter value3 = new ConnectionSettingsToStringMultiConverter();
		OBDReaderConnectedToECUAndCodingAvailableStatusToTrue value4 = new OBDReaderConnectedToECUAndCodingAvailableStatusToTrue();
		OBDReaderConnectedToECUAndIdentsAvailableStatusToTrue value5 = new OBDReaderConnectedToECUAndIdentsAvailableStatusToTrue();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		OBDDataReader oBDReader = App.OBDReader;
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsAction settingsAction = new SettingsAction();
		TranslateExtension translateExtension3 = new TranslateExtension();
		OBDDataReader oBDReader2 = App.OBDReader;
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsAction settingsAction2 = new SettingsAction();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsAction settingsAction3 = new SettingsAction();
		TranslateExtension translateExtension5 = new TranslateExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsAction settingsAction4 = new SettingsAction();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SharedSettings current2 = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsAction settingsAction5 = new SettingsAction();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsAction settingsAction6 = new SettingsAction();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsAction settingsAction7 = new SettingsAction();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsAction settingsAction8 = new SettingsAction();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsAction settingsAction9 = new SettingsAction();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsAction settingsAction10 = new SettingsAction();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsAction settingsAction11 = new SettingsAction();
		TranslateExtension translateExtension13 = new TranslateExtension();
		SettingsAction settingsAction12 = new SettingsAction();
		TranslateExtension translateExtension14 = new TranslateExtension();
		SettingsAction settingsAction13 = new SettingsAction();
		TranslateExtension translateExtension15 = new TranslateExtension();
		SharedSettings current3 = SharedSettings.Current;
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsAction settingsAction14 = new SettingsAction();
		TranslateExtension translateExtension16 = new TranslateExtension();
		SharedSettings current4 = SharedSettings.Current;
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsAction settingsAction15 = new SettingsAction();
		TranslateExtension translateExtension17 = new TranslateExtension();
		SettingsAction settingsAction16 = new SettingsAction();
		TranslateExtension translateExtension18 = new TranslateExtension();
		SettingsAction settingsAction17 = new SettingsAction();
		TranslateExtension translateExtension19 = new TranslateExtension();
		SettingsAction settingsAction18 = new SettingsAction();
		TranslateExtension translateExtension20 = new TranslateExtension();
		SettingsAction settingsAction19 = new SettingsAction();
		TranslateExtension translateExtension21 = new TranslateExtension();
		SharedSettings current5 = SharedSettings.Current;
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsAction settingsAction20 = new SettingsAction();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsRootPage settingsRootPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsRootPage = this) ?? new NameScope());
		NameScope.SetNameScope(settingsRootPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsRootPage);
		if (settingsRootPage.StyleId == null)
		{
			settingsRootPage.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("scrollView", (object)scrollView);
		if (scrollView.StyleId == null)
		{
			scrollView.StyleId = "scrollView";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootLayout", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "rootLayout";
		}
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCoding", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnCoding";
		}
		settingsAction2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnECUInfo", (object)settingsAction2);
		if (settingsAction2.StyleId == null)
		{
			settingsAction2.StyleId = "btnECUInfo";
		}
		settingsAction3.transientNamescope = nameScope;
		settingsAction4.transientNamescope = nameScope;
		settingsAction5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnConnectionProfile", (object)settingsAction5);
		if (settingsAction5.StyleId == null)
		{
			settingsAction5.StyleId = "btnConnectionProfile";
		}
		settingsAction6.transientNamescope = nameScope;
		settingsAction7.transientNamescope = nameScope;
		settingsAction8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDashboardSettings", (object)settingsAction8);
		if (settingsAction8.StyleId == null)
		{
			settingsAction8.StyleId = "btnDashboardSettings";
		}
		settingsAction9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnVehicleOptions", (object)settingsAction9);
		if (settingsAction9.StyleId == null)
		{
			settingsAction9.StyleId = "btnVehicleOptions";
		}
		settingsAction10.transientNamescope = nameScope;
		settingsAction11.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("settingsAbrp", (object)settingsAction11);
		if (settingsAction11.StyleId == null)
		{
			settingsAction11.StyleId = "settingsAbrp";
		}
		settingsAction12.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSensors", (object)settingsAction12);
		if (settingsAction12.StyleId == null)
		{
			settingsAction12.StyleId = "btnSensors";
		}
		settingsAction13.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRate", (object)settingsAction13);
		if (settingsAction13.StyleId == null)
		{
			settingsAction13.StyleId = "btnRate";
		}
		settingsAction14.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBuy", (object)settingsAction14);
		if (settingsAction14.StyleId == null)
		{
			settingsAction14.StyleId = "btnBuy";
		}
		settingsAction15.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSubscriptions", (object)settingsAction15);
		if (settingsAction15.StyleId == null)
		{
			settingsAction15.StyleId = "btnSubscriptions";
		}
		settingsAction16.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBackup", (object)settingsAction16);
		if (settingsAction16.StyleId == null)
		{
			settingsAction16.StyleId = "btnBackup";
		}
		settingsAction17.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnTerminal", (object)settingsAction17);
		if (settingsAction17.StyleId == null)
		{
			settingsAction17.StyleId = "btnTerminal";
		}
		settingsAction18.transientNamescope = nameScope;
		settingsAction19.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSettingsInfo", (object)settingsAction19);
		if (settingsAction19.StyleId == null)
		{
			settingsAction19.StyleId = "btnSettingsInfo";
		}
		settingsAction20.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCustomCodings", (object)settingsAction20);
		if (settingsAction20.StyleId == null)
		{
			settingsAction20.StyleId = "btnCustomCodings";
		}
		boxView.transientNamescope = nameScope;
		page = settingsRootPage;
		this.scrollView = scrollView;
		rootLayout = verticalStackLayout;
		btnCoding = settingsAction;
		btnECUInfo = settingsAction2;
		btnConnectionProfile = settingsAction5;
		btnDashboardSettings = settingsAction8;
		btnVehicleOptions = settingsAction9;
		settingsAbrp = settingsAction11;
		btnSensors = settingsAction12;
		btnRate = settingsAction13;
		btnBuy = settingsAction14;
		btnSubscriptions = settingsAction15;
		btnBackup = settingsAction16;
		btnTerminal = settingsAction17;
		btnSettingsInfo = settingsAction19;
		btnCustomCodings = settingsAction20;
		translateExtension.Text = "main_btnSettings";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsRootPage.SetBinding(Page.TitleProperty, binding);
		settingsRootPage.Resources.Add("BoolToNegativeConverter", value);
		settingsRootPage.Resources.Add("EmptyStringToNotSelectedConverter", value2);
		settingsRootPage.Resources.Add("ConnectionSettingsToStringMultiConverter", value3);
		settingsRootPage.Resources.Add("OBDReaderConnectedToECUAndCodingAvailableStatusToTrue", value4);
		settingsRootPage.Resources.Add("OBDReaderConnectedToECUAndIdentsAvailableStatusToTrue", value5);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = settingsRootPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(24, 50)));
		object obj2 = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "main_btnCoding";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsAction.SetValue(BindableObject.BindingContextProperty, oBDReader);
		settingsAction.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_coding.png"));
		bindingExtension.Mode = BindingMode.OneWay;
		staticResourceExtension2.Key = "OBDReaderConnectedToECUAndCodingAvailableStatusToTrue";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "OBDReaderConnectedToECUAndCodingAvailableStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = bindingExtension;
		array2[1] = settingsAction;
		array2[2] = verticalStackLayout;
		array2[3] = scrollView;
		array2[4] = settingsRootPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 17)));
		object converter = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		bindingExtension.Converter = (IValueConverter)converter;
		bindingExtension.Path = "CurrentStatus";
		bindingExtension.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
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
		settingsAction.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		settingsAction.Tapped += settingsRootPage.btnCoding_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		translateExtension3.Text = "main_btnEcuIdents";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsAction2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsAction2.SetValue(BindableObject.BindingContextProperty, oBDReader2);
		settingsAction2.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_report.png"));
		bindingExtension2.Mode = BindingMode.OneWay;
		staticResourceExtension3.Key = "OBDReaderConnectedToECUAndIdentsAvailableStatusToTrue";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "OBDReaderConnectedToECUAndIdentsAvailableStatusToTrue"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = bindingExtension2;
		array3[1] = settingsAction2;
		array3[2] = verticalStackLayout;
		array3[3] = scrollView;
		array3[4] = settingsRootPage;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 17)));
		object converter2 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
		bindingExtension2.Converter = (IValueConverter)converter2;
		bindingExtension2.Path = "CurrentStatus";
		bindingExtension2.TypedBinding = new TypedBinding<OBDDataReader, OBDDataReaderStatus>((OBDDataReader P_0) => (P_0 != null) ? (P_0.CurrentStatus, true) : default((OBDDataReaderStatus, bool)), null, new Tuple<Func<OBDDataReader, object>, string>[1]
		{
			new Tuple<Func<OBDDataReader, object>, string>((OBDDataReader P_0) => P_0, "CurrentStatus")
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
		settingsAction2.SetBinding(VisualElement.IsVisibleProperty, typedBinding2);
		settingsAction2.Tapped += settingsRootPage.btnECUInfo_Tapped;
		verticalStackLayout.Children.Add(settingsAction2);
		translateExtension4.Text = "main_btnGarage";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsAction3.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsAction3.SetValue(BindableObject.BindingContextProperty, current);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "CurrentCarName";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsRootPage).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider4);
		settingsAction3.SetBinding(SettingsItemBase.DescriptionProperty, binding5);
		settingsAction3.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_mycars.png"));
		settingsAction3.Tapped += settingsRootPage.btnMyCars_Tapped;
		verticalStackLayout.Children.Add(settingsAction3);
		translateExtension5.Text = "settingsRoot_Adapter";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsAction4.SetBinding(SettingsItemBase.TitleProperty, binding6);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = settingsAction4;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = settingsRootPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array4, BindableObject.BindingContextProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		object obj6 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		settingsAction4.SetValue(BindableObject.BindingContextProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "ConnectionDescription";
		bindingExtension4.TypedBinding = new TypedBinding<SettingsRootPage, string>((SettingsRootPage P_0) => (P_0 != null) ? (P_0.ConnectionDescription, true) : default((string, bool)), null, new Tuple<Func<SettingsRootPage, object>, string>[1]
		{
			new Tuple<Func<SettingsRootPage, object>, string>((SettingsRootPage P_0) => P_0, "ConnectionDescription")
		});
		bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
		bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
		bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
		bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
		bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
		bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
		bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
		bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
		BindingBase typedBinding3 = bindingExtension4.TypedBinding;
		settingsAction4.SetBinding(SettingsItemBase.DescriptionProperty, typedBinding3);
		settingsAction4.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_connection.png"));
		settingsAction4.Tapped += settingsRootPage.SettingsConnection_Tapped;
		verticalStackLayout.Children.Add(settingsAction4);
		translateExtension6.Text = "settingsRoot_ConnectionProfile";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsAction5.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsAction5.SetValue(BindableObject.BindingContextProperty, current2);
		bindingExtension5.Mode = BindingMode.OneWay;
		staticResourceExtension4.Key = "EmptyStringToNotSelectedConverter";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "EmptyStringToNotSelectedConverter"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = bindingExtension5;
		array5[1] = settingsAction5;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = settingsRootPage;
		object obj7;
		xamlServiceProvider6.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array5, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 17)));
		object converter3 = staticResourceExtension10.ProvideValue(xamlServiceProvider6);
		bindingExtension5.Converter = (IValueConverter)converter3;
		bindingExtension5.Path = "BrandAndProfile";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider7.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SettingsRootPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider7);
		settingsAction5.SetBinding(SettingsItemBase.DescriptionProperty, binding8);
		settingsAction5.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_connectionprofile.png"));
		settingsAction5.Tapped += settingsRootPage.btnConnectionProfile_Tapped;
		verticalStackLayout.Children.Add(settingsAction5);
		translateExtension7.Text = "settingsRoot_Interface";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsAction6.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsAction6.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_interface.png"));
		settingsAction6.Tapped += settingsRootPage.SettingsInterface_Tapped;
		verticalStackLayout.Children.Add(settingsAction6);
		translateExtension8.Text = "settingsRoot_Units";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsAction7.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsAction7.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_units.png"));
		settingsAction7.Tapped += settingsRootPage.SettingsUnits_Tapped;
		verticalStackLayout.Children.Add(settingsAction7);
		translateExtension9.Text = "settingsRoot_Dashboard";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsAction8.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsAction8.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_dashboard.png"));
		settingsAction8.Tapped += settingsRootPage.btnDashboardSettings_Tapped;
		verticalStackLayout.Children.Add(settingsAction8);
		translateExtension10.Text = "settingsRoot_VehicleOptions";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsAction9.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsAction9.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_vehicleoptions.png"));
		settingsAction9.Tapped += settingsRootPage.btnVehicleOptions_Tapped;
		verticalStackLayout.Children.Add(settingsAction9);
		translateExtension11.Text = "settingsRoot_FuelConsumption";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsAction10.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsAction10.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_fuel.png"));
		settingsAction10.Tapped += settingsRootPage.SettingsFuel_Tapped;
		verticalStackLayout.Children.Add(settingsAction10);
		translateExtension12.Text = "settingsRoot_Abrp";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsAction11.SetBinding(SettingsItemBase.TitleProperty, binding14);
		settingsAction11.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_abrp.png"));
		settingsAction11.Tapped += settingsRootPage.settingsAbrp_Tapped;
		verticalStackLayout.Children.Add(settingsAction11);
		translateExtension13.Text = "settingsRoot_Sensors";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsAction12.SetBinding(SettingsItemBase.TitleProperty, binding15);
		settingsAction12.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_sensors.png"));
		settingsAction12.Tapped += settingsRootPage.btnSensors_Tapped;
		verticalStackLayout.Children.Add(settingsAction12);
		translateExtension14.Text = "settingsRoot_Rate";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsAction13.SetBinding(SettingsItemBase.TitleProperty, binding16);
		settingsAction13.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_rate.png"));
		settingsAction13.Tapped += settingsRootPage.btnRate_Tapped;
		verticalStackLayout.Children.Add(settingsAction13);
		translateExtension15.Text = "settingsRoot_Buy";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsAction14.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsAction14.SetValue(BindableObject.BindingContextProperty, current3);
		settingsAction14.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_purchase.png"));
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "AdsProductPurchased";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AdsProductPurchased, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AdsProductPurchased")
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
		settingsAction14.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
		settingsAction14.Tapped += settingsRootPage.btnBuy_Tapped;
		verticalStackLayout.Children.Add(settingsAction14);
		translateExtension16.Text = "settingsRoot_ManageSubscriptions";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsAction15.SetBinding(SettingsItemBase.TitleProperty, binding18);
		settingsAction15.SetValue(BindableObject.BindingContextProperty, current4);
		settingsAction15.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_purchase.png"));
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Path = "ManageSubscriptionsVisible";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ManageSubscriptionsVisible, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ManageSubscriptionsVisible")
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
		settingsAction15.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		settingsAction15.Tapped += settingsRootPage.btnSubscriptions_Tapped;
		verticalStackLayout.Children.Add(settingsAction15);
		translateExtension17.Text = "settingsRoot_BackupTitle";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsAction16.SetBinding(SettingsItemBase.TitleProperty, binding19);
		settingsAction16.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_backup.png"));
		settingsAction16.Tapped += settingsRootPage.btnBackup_Tapped;
		verticalStackLayout.Children.Add(settingsAction16);
		translateExtension18.Text = "settingsRoot_Terminal";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsAction17.SetBinding(SettingsItemBase.TitleProperty, binding20);
		settingsAction17.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_terminal.png"));
		settingsAction17.Tapped += settingsRootPage.btnTerminal_Tapped;
		verticalStackLayout.Children.Add(settingsAction17);
		translateExtension19.Text = "settingsRoot_ContactDeveloper";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsAction18.SetBinding(SettingsItemBase.TitleProperty, binding21);
		settingsAction18.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_contact.png"));
		settingsAction18.Tapped += settingsRootPage.SettingsAction_Tapped;
		verticalStackLayout.Children.Add(settingsAction18);
		translateExtension20.Text = "settingsRoot_Info";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsAction19.SetBinding(SettingsItemBase.TitleProperty, binding22);
		settingsAction19.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_info.png"));
		settingsAction19.Tapped += settingsRootPage.btnSettingsInfo_Tapped;
		verticalStackLayout.Children.Add(settingsAction19);
		translateExtension21.Text = "settingsRoot_CustomCodings";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsAction20.SetBinding(SettingsItemBase.TitleProperty, binding23);
		settingsAction20.SetValue(BindableObject.BindingContextProperty, current5);
		settingsAction20.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_customcodings.png"));
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "ShowExperimental";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsAction20.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		settingsAction20.Tapped += settingsRootPage.btnCustomCodings_Tapped;
		verticalStackLayout.Children.Add(settingsAction20);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(148, 17)));
		object obj8 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(bool)obj8) : obj8);
		staticResourceExtension5.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension;
		array6[1] = boxView;
		array6[2] = verticalStackLayout;
		array6[3] = scrollView;
		array6[4] = settingsRootPage;
		object obj9;
		xamlServiceProvider9.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 17)));
		object light = staticResourceExtension11.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension.Light = light;
		staticResourceExtension6.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension;
		array7[1] = boxView;
		array7[2] = verticalStackLayout;
		array7[3] = scrollView;
		array7[4] = settingsRootPage;
		object obj10;
		xamlServiceProvider10.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsRootPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 17)));
		object dark = staticResourceExtension12.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 17)));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
		boxView.SetBinding(BoxView.ColorProperty, binding24);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsRootPage.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
