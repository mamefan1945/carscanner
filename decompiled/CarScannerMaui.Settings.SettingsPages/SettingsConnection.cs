using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsConnection.xaml")]
public class SettingsConnection : ContentPage
{
	private volatile bool wasLoaded;

	private volatile bool loadStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnWiFiTroubleshooting;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnSelectBTLE;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnSelectBT;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnSelectBTMFI;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnConnectionGuide;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnAdapterRecommendations;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbPowerWarning;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnBackgroudFix;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnAdvancedInit;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnOptimizations;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnAdvancedELM327;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnCompatibility;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnExportLog;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnELMErrors;

	public SettingsConnection()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 14);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Adapter");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 36);
			InitializeComponent();
			if (OperatingSystem.IsAndroid() && OperatingSystem.IsAndroidVersionAtLeast(23) && !PlatformHelper.DroidService.PowerHacks_IsIgnoringPowerOptimization())
			{
				lbPowerWarning.IsVisible = true;
			}
			else
			{
				lbPowerWarning.IsVisible = false;
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private async void btnSelectBTLE_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBTLE_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 64);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BTLEDeviceSelectorPage);
	}

	private async void btnSelectBT_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBT_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 70);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BTDeviceSelectorPage);
	}

	private async void btnSelectBTMFI_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBTMFI_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 76);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BTDeviceSelectorPage);
	}

	private async void btnConnectionGuide_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnConnectionGuide_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 82);
		try
		{
			switch (SharedSettings.Current.ConnectionType)
			{
			case ConnectionTypes.Bluetooth:
				await Launcher.Default.OpenAsync(new Uri("https://www.carscanner.info/android-bluetooth/"));
				break;
			case ConnectionTypes.BluetoothLE:
				await Launcher.OpenAsync(new Uri("https://www.carscanner.info/ios-bt4/"));
				break;
			case ConnectionTypes.WiFi:
				await Launcher.OpenAsync(new Uri("https://www.carscanner.info/wifi/"));
				break;
			}
		}
		catch
		{
		}
	}

	private async void btnAdapterRecommendations_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAdapterRecommendations_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 112);
		try
		{
			if (App.CurrentLanguageCode == "ru" || App.CurrentLanguageCode == "RU")
			{
				await Launcher.OpenAsync("https://www.carscanner.info/ru/choosing-obdii-adapter/");
			}
			else
			{
				await Launcher.OpenAsync("https://www.carscanner.info/choosing-obdii-adapter/");
			}
		}
		catch
		{
		}
	}

	private async void btnBackgroudFix_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnBackgroudFix_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 131);
		if (!OperatingSystem.IsAndroid())
		{
			return;
		}
		if (PlatformHelper.DroidService.PowerHacks_CanShowPowerManagerActivity())
		{
			PlatformHelper.DroidService.PowerHacks_LaunchPowerManagerActivity();
			return;
		}
		try
		{
			await Launcher.OpenAsync(new Uri("https://dontkillmyapp.com?app=Car Scanner ELM OBD2"));
		}
		catch
		{
		}
	}

	private async void btnExportLog_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnExportLog_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 151);
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
		{
			try
			{
				string text = await SharedSettings.Current.GetSettingsReport();
				await App.OBDReader.DebugWrite("\r\n[///**** CONTACT DEVELOPER REPORT:");
				await App.OBDReader.DebugWrite(text);
				await App.OBDReader.DebugWrite("\r\n[***/// END OF CONTACT DEVELOPER REPORT]");
			}
			catch (Exception)
			{
			}
			try
			{
				PCLDebugStream.CurrentInstance.Close();
			}
			catch (Exception)
			{
			}
			try
			{
				await Share.RequestAsync(new ShareFileRequest(new ShareFile(PCLDebugStream.GetFilepath()))
				{
					PresentationSourceBounds = ((DeviceInfo.Platform == DevicePlatform.iOS && DeviceInfo.Idiom == DeviceIdiom.Tablet) ? new Rect(0.0, 20.0, 0.0, 0.0) : Rect.Zero)
				});
			}
			catch (Exception ex3)
			{
				await DisplayAlert("Error", ex3.Message, "OK");
			}
		}
		else
		{
			await DisplayAlert(Translate.GetString("common_PleaseDisconnectFirst"), "", "OK");
		}
	}

	private async void btnELMErrors_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnELMErrors_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 201);
		btnELMErrors.IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsELMFailPage);
		await Task.Delay(500);
		btnELMErrors.IsEnabled = true;
	}

	private async void btnWiFiTroubleshooting_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnWiFiTroubleshooting_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 210);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/ios-wifi-troubleshooting/");
		}
		catch
		{
		}
	}

	private async void btnAdvancedELM327_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAdvancedELM327_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 220);
		VisualElement el = sender as VisualElement;
		if (el != null)
		{
			el.IsEnabled = false;
		}
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsConnectionELM327Advanced);
		if (el != null)
		{
			el.IsEnabled = true;
		}
	}

	private async void btnAdvancedInit_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAdvancedInit_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 231);
		VisualElement el = sender as VisualElement;
		if (el != null)
		{
			el.IsEnabled = false;
		}
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsConnectionInit);
		if (el != null)
		{
			el.IsEnabled = true;
		}
	}

	private async void btnOptimizations_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOptimizations_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 243);
		VisualElement el = sender as VisualElement;
		if (el != null)
		{
			el.IsEnabled = false;
		}
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsConnectionOptimizations);
		if (el != null)
		{
			el.IsEnabled = true;
		}
	}

	private async void btnCompatibility_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCompatibility_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnection.xaml.cs", 254);
		VisualElement el = sender as VisualElement;
		if (el != null)
		{
			el.IsEnabled = false;
		}
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsConnectionCompatibility);
		if (el != null)
		{
			el.IsEnabled = true;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("btnWiFiTroubleshooting")]
	[MemberNotNull("btnSelectBTLE")]
	[MemberNotNull("btnSelectBT")]
	[MemberNotNull("btnSelectBTMFI")]
	[MemberNotNull("btnConnectionGuide")]
	[MemberNotNull("btnAdapterRecommendations")]
	[MemberNotNull("lbPowerWarning")]
	[MemberNotNull("btnBackgroudFix")]
	[MemberNotNull("btnAdvancedInit")]
	[MemberNotNull("btnOptimizations")]
	[MemberNotNull("btnAdvancedELM327")]
	[MemberNotNull("btnCompatibility")]
	[MemberNotNull("btnExportLog")]
	[MemberNotNull("btnELMErrors")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BoolToNegativeConverter value = new BoolToNegativeConverter();
		EmptyStringToNotSelectedConverter emptyStringToNotSelectedConverter = new EmptyStringToNotSelectedConverter();
		ConnectionTypeToWiFiVisibleBoolConverter connectionTypeToWiFiVisibleBoolConverter = new ConnectionTypeToWiFiVisibleBoolConverter();
		ConnectionTypeToBTLEVisibleBoolConverter connectionTypeToBTLEVisibleBoolConverter = new ConnectionTypeToBTLEVisibleBoolConverter();
		ConnectionTypeToBTVisibleBoolConverter connectionTypeToBTVisibleBoolConverter = new ConnectionTypeToBTVisibleBoolConverter();
		ConnectionTypeToMFIBluetoothConverter connectionTypeToMFIBluetoothConverter = new ConnectionTypeToMFIBluetoothConverter();
		ConnectionTypeToUSBConverter connectionTypeToUSBConverter = new ConnectionTypeToUSBConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		BindingExtension bindingExtension = new BindingExtension();
		ConnectionTypes connectionTypes = ConnectionTypes.WiFi;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		BindingExtension bindingExtension2 = new BindingExtension();
		ConnectionTypes connectionTypes2 = ConnectionTypes.Bluetooth;
		On obj = new On();
		On obj2 = new On();
		OnPlatform<bool> onPlatform = new OnPlatform<bool>();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		BindingExtension bindingExtension3 = new BindingExtension();
		ConnectionTypes connectionTypes3 = ConnectionTypes.BluetoothLE;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		BindingExtension bindingExtension4 = new BindingExtension();
		ConnectionTypes connectionTypes4 = ConnectionTypes.MFI_OBDLinkMXPlus;
		On obj3 = new On();
		On obj4 = new On();
		OnPlatform<bool> onPlatform2 = new OnPlatform<bool>();
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		BindingExtension bindingExtension5 = new BindingExtension();
		ConnectionTypes connectionTypes5 = ConnectionTypes.USB;
		On obj5 = new On();
		On obj6 = new On();
		OnPlatform<bool> onPlatform3 = new OnPlatform<bool>();
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		On obj7 = new On();
		On obj8 = new On();
		OnPlatform<bool> onPlatform4 = new OnPlatform<bool>();
		SettingsAction settingsAction = new SettingsAction();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Label label5 = new Label();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		On obj9 = new On();
		On obj10 = new On();
		OnPlatform<bool> onPlatform5 = new OnPlatform<bool>();
		Label label6 = new Label();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		TranslateExtension translateExtension10 = new TranslateExtension();
		On obj11 = new On();
		On obj12 = new On();
		OnPlatform<bool> onPlatform6 = new OnPlatform<bool>();
		Label label7 = new Label();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		Label label8 = new Label();
		TranslateExtension translateExtension11 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsLabel settingsLabel2 = new SettingsLabel();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer2 = new TapGestureRecognizer();
		Label label9 = new Label();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		TranslateExtension translateExtension13 = new TranslateExtension();
		On obj13 = new On();
		On obj14 = new On();
		OnPlatform<bool> onPlatform7 = new OnPlatform<bool>();
		Label label10 = new Label();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Label label11 = new Label();
		TranslateExtension translateExtension15 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsLabel settingsLabel3 = new SettingsLabel();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		TranslateExtension translateExtension16 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer3 = new TapGestureRecognizer();
		Label label12 = new Label();
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
		TranslateExtension translateExtension17 = new TranslateExtension();
		Label label13 = new Label();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
		Label label14 = new Label();
		TranslateExtension translateExtension18 = new TranslateExtension();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension20 = new TranslateExtension();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		TranslateExtension translateExtension22 = new TranslateExtension();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
		TranslateExtension translateExtension24 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension25 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
		TranslateExtension translateExtension28 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		Span span = new Span();
		Span span2 = new Span();
		TranslateExtension translateExtension29 = new TranslateExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label15 = new Label();
		TranslateExtension translateExtension30 = new TranslateExtension();
		On obj15 = new On();
		On obj16 = new On();
		OnPlatform<bool> onPlatform8 = new OnPlatform<bool>();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension31 = new TranslateExtension();
		SettingsAction settingsAction2 = new SettingsAction();
		TranslateExtension translateExtension32 = new TranslateExtension();
		SettingsAction settingsAction3 = new SettingsAction();
		TranslateExtension translateExtension33 = new TranslateExtension();
		SettingsAction settingsAction4 = new SettingsAction();
		TranslateExtension translateExtension34 = new TranslateExtension();
		SettingsAction settingsAction5 = new SettingsAction();
		TranslateExtension translateExtension35 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		On obj17 = new On();
		On obj18 = new On();
		OnPlatform<bool> onPlatform9 = new OnPlatform<bool>();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension36 = new TranslateExtension();
		TranslateExtension translateExtension37 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		On obj19 = new On();
		On obj20 = new On();
		OnPlatform<bool> onPlatform10 = new OnPlatform<bool>();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension38 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		On obj21 = new On();
		On obj22 = new On();
		OnPlatform<bool> onPlatform11 = new OnPlatform<bool>();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension39 = new TranslateExtension();
		TranslateExtension translateExtension40 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension41 = new TranslateExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension42 = new TranslateExtension();
		SettingsAction settingsAction6 = new SettingsAction();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout6 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsConnection settingsConnection;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsConnection = this) ?? new NameScope());
		NameScope.SetNameScope(settingsConnection, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsConnection);
		if (settingsConnection.StyleId == null)
		{
			settingsConnection.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout6.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnWiFiTroubleshooting", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnWiFiTroubleshooting";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSelectBTLE", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "btnSelectBTLE";
		}
		label5.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		settingsLabel2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSelectBT", (object)settingsLabel2);
		if (settingsLabel2.StyleId == null)
		{
			settingsLabel2.StyleId = "btnSelectBT";
		}
		label9.transientNamescope = nameScope;
		tapGestureRecognizer2.transientNamescope = nameScope;
		label10.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		label11.transientNamescope = nameScope;
		settingsLabel3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSelectBTMFI", (object)settingsLabel3);
		if (settingsLabel3.StyleId == null)
		{
			settingsLabel3.StyleId = "btnSelectBTMFI";
		}
		label12.transientNamescope = nameScope;
		tapGestureRecognizer3.transientNamescope = nameScope;
		label13.transientNamescope = nameScope;
		verticalStackLayout5.transientNamescope = nameScope;
		label14.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		settingsShortTextEntry2.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnConnectionGuide", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnConnectionGuide";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAdapterRecommendations", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnAdapterRecommendations";
		}
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		label15.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbPowerWarning", (object)label15);
		if (label15.StyleId == null)
		{
			label15.StyleId = "lbPowerWarning";
		}
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnBackgroudFix", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnBackgroudFix";
		}
		settingsAction2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAdvancedInit", (object)settingsAction2);
		if (settingsAction2.StyleId == null)
		{
			settingsAction2.StyleId = "btnAdvancedInit";
		}
		settingsAction3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOptimizations", (object)settingsAction3);
		if (settingsAction3.StyleId == null)
		{
			settingsAction3.StyleId = "btnOptimizations";
		}
		settingsAction4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAdvancedELM327", (object)settingsAction4);
		if (settingsAction4.StyleId == null)
		{
			settingsAction4.StyleId = "btnAdvancedELM327";
		}
		settingsAction5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCompatibility", (object)settingsAction5);
		if (settingsAction5.StyleId == null)
		{
			settingsAction5.StyleId = "btnCompatibility";
		}
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnExportLog", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnExportLog";
		}
		settingsAction6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnELMErrors", (object)settingsAction6);
		if (settingsAction6.StyleId == null)
		{
			settingsAction6.StyleId = "btnELMErrors";
		}
		boxView.transientNamescope = nameScope;
		page = settingsConnection;
		btnWiFiTroubleshooting = settingsAction;
		btnSelectBTLE = settingsLabel;
		btnSelectBT = settingsLabel2;
		btnSelectBTMFI = settingsLabel3;
		btnConnectionGuide = settingsButton;
		btnAdapterRecommendations = settingsButton2;
		lbPowerWarning = label15;
		btnBackgroudFix = settingsButton3;
		btnAdvancedInit = settingsAction2;
		btnOptimizations = settingsAction3;
		btnAdvancedELM327 = settingsAction4;
		btnCompatibility = settingsAction5;
		btnExportLog = settingsButton4;
		btnELMErrors = settingsAction6;
		translateExtension.Text = "settingsRoot_Adapter";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsConnection.SetBinding(Page.TitleProperty, binding);
		settingsConnection.SetValue(BindableObject.BindingContextProperty, current);
		settingsConnection.Resources.Add("BoolToNegativeConverter", value);
		settingsConnection.Resources.Add("EmptyStringToNotSelectedConverter", emptyStringToNotSelectedConverter);
		settingsConnection.Resources.Add("ConnectionTypeToWiFiVisibleBoolConverter", connectionTypeToWiFiVisibleBoolConverter);
		settingsConnection.Resources.Add("ConnectionTypeToBTLEVisibleBoolConverter", connectionTypeToBTLEVisibleBoolConverter);
		settingsConnection.Resources.Add("ConnectionTypeToBTVisibleBoolConverter", connectionTypeToBTVisibleBoolConverter);
		settingsConnection.Resources.Add("ConnectionTypeToMFIBluetoothConverter", connectionTypeToMFIBluetoothConverter);
		settingsConnection.Resources.Add("ConnectionTypeToUSBConverter", connectionTypeToUSBConverter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout6;
		array[1] = scrollView;
		array[2] = settingsConnection;
		object obj23;
		xamlServiceProvider.Add(typeFromHandle, obj23 = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 30)));
		object obj24 = staticResourceExtension43.ProvideValue(xamlServiceProvider);
		verticalStackLayout6.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = label;
		array2[1] = verticalStackLayout6;
		array2[2] = scrollView;
		array2[3] = settingsConnection;
		object obj25;
		xamlServiceProvider2.Add(typeFromHandle2, obj25 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 20)));
		object obj26 = staticResourceExtension44.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		translateExtension2.Text = "settingsAdapter_ConnectionType";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout6.Children.Add(label);
		settingsRadioItem.SetValue(SettingsItemBase.TitleProperty, "Wi-Fi");
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "ConnectionType";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), (SharedSettings P_0, ConnectionTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ConnectionType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, connectionTypes);
		verticalStackLayout6.Children.Add(settingsRadioItem);
		settingsRadioItem2.SetValue(SettingsItemBase.TitleProperty, "Bluetooth");
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ConnectionType";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), (SharedSettings P_0, ConnectionTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ConnectionType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, connectionTypes2);
		obj.Platform = new List<string>(1) { "iOS" };
		obj.Value = "false";
		onPlatform.Platforms.Add(obj);
		obj2.Platform = new List<string>(1) { "Android" };
		obj2.Value = "true";
		onPlatform.Platforms.Add(obj2);
		settingsRadioItem2.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform);
		verticalStackLayout6.Children.Add(settingsRadioItem2);
		settingsRadioItem3.SetValue(SettingsItemBase.TitleProperty, "Bluetooth LE (4.0+)");
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "ConnectionType";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), (SharedSettings P_0, ConnectionTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ConnectionType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, connectionTypes3);
		verticalStackLayout6.Children.Add(settingsRadioItem3);
		settingsRadioItem4.SetValue(SettingsItemBase.TitleProperty, "Bluetooth MFi");
		settingsRadioItem4.SetValue(SettingsItemBase.DescriptionProperty, "OBDLink MX+, vLinker FS, vLinker MS");
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "ConnectionType";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), (SharedSettings P_0, ConnectionTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ConnectionType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, connectionTypes4);
		obj3.Platform = new List<string>(1) { "iOS" };
		obj3.Value = "true";
		onPlatform2.Platforms.Add(obj3);
		obj4.Platform = new List<string>(1) { "Android" };
		obj4.Value = "false";
		onPlatform2.Platforms.Add(obj4);
		settingsRadioItem4.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform2);
		verticalStackLayout6.Children.Add(settingsRadioItem4);
		settingsRadioItem5.SetValue(SettingsItemBase.TitleProperty, "USB");
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "ConnectionType";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), (SharedSettings P_0, ConnectionTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ConnectionType = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, connectionTypes5);
		obj5.Platform = new List<string>(1) { "iOS" };
		obj5.Value = "false";
		onPlatform3.Platforms.Add(obj5);
		obj6.Platform = new List<string>(1) { "Android" };
		obj6.Value = "true";
		onPlatform3.Platforms.Add(obj6);
		settingsRadioItem5.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform3);
		verticalStackLayout6.Children.Add(settingsRadioItem5);
		bindingExtension6.Mode = BindingMode.OneWay;
		staticResourceExtension3.Key = "ConnectionTypeToWiFiVisibleBoolConverter";
		bindingExtension6.Converter = connectionTypeToWiFiVisibleBoolConverter;
		bindingExtension6.Path = "ConnectionType";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		staticResourceExtension4.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = verticalStackLayout;
		array3[1] = verticalStackLayout6;
		array3[2] = scrollView;
		array3[3] = settingsConnection;
		object obj27;
		xamlServiceProvider3.Add(typeFromHandle3, obj27 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 153)));
		object obj28 = staticResourceExtension45.ProvideValue(xamlServiceProvider3);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label2;
		array4[1] = verticalStackLayout;
		array4[2] = verticalStackLayout6;
		array4[3] = scrollView;
		array4[4] = settingsConnection;
		object obj29;
		xamlServiceProvider4.Add(typeFromHandle4, obj29 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 24)));
		object obj30 = staticResourceExtension46.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		label2.SetValue(Label.TextProperty, "Wi-Fi");
		verticalStackLayout.Children.Add(label2);
		translateExtension3.Text = "settingsAdapter_WiFiServer";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding3);
		settingsLongTextEntry.SetValue(SettingsLongTextEntry.EntryPlaceholderProperty, "192.168.0.10");
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "WiFiServer";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.WiFiServer, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.WiFiServer = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "WiFiServer")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsLongTextEntry);
		translateExtension4.Text = "settingsAdapter_WiFiPort";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding4);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "WiFiPort";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.WiFiPort, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.WiFiPort = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "WiFiPort")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		label3.SetValue(View.MarginProperty, new Thickness(0.0, -2.0, 0.0, 0.0));
		staticResourceExtension6.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = label3;
		array5[1] = verticalStackLayout;
		array5[2] = verticalStackLayout6;
		array5[3] = scrollView;
		array5[4] = settingsConnection;
		object obj31;
		xamlServiceProvider5.Add(typeFromHandle5, obj31 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 21)));
		object obj32 = staticResourceExtension47.ProvideValue(xamlServiceProvider5);
		label3.SetValue(VisualElement.StyleProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? obj32 : obj32);
		translateExtension5.Text = "settingsAdapter_DefaultWiFi_Servers";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label3);
		translateExtension6.Text = "settingsAdapter_WiFiTroubleshooting";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsAction.Tapped += settingsConnection.btnWiFiTroubleshooting_Tapped;
		obj7.Platform = new List<string>(1) { "iOS" };
		obj7.Value = "true";
		onPlatform4.Platforms.Add(obj7);
		obj8.Platform = new List<string>(1) { "Android" };
		obj8.Value = "false";
		onPlatform4.Platforms.Add(obj8);
		settingsAction.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform4);
		verticalStackLayout.Children.Add(settingsAction);
		verticalStackLayout6.Children.Add(verticalStackLayout);
		bindingExtension9.Mode = BindingMode.OneWay;
		staticResourceExtension7.Key = "ConnectionTypeToBTLEVisibleBoolConverter";
		bindingExtension9.Converter = connectionTypeToBTLEVisibleBoolConverter;
		bindingExtension9.Path = "ConnectionType";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = verticalStackLayout2;
		array6[1] = verticalStackLayout6;
		array6[2] = scrollView;
		array6[3] = settingsConnection;
		object obj33;
		xamlServiceProvider6.Add(typeFromHandle6, obj33 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj33);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj33);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 153)));
		object obj34 = staticResourceExtension48.ProvideValue(xamlServiceProvider6);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj34 == null || !typeof(BindingBase).IsAssignableFrom(obj34.GetType())) ? obj34 : obj34);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = label4;
		array7[1] = verticalStackLayout2;
		array7[2] = verticalStackLayout6;
		array7[3] = scrollView;
		array7[4] = settingsConnection;
		object obj35;
		xamlServiceProvider7.Add(typeFromHandle7, obj35 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 24)));
		object obj36 = staticResourceExtension49.ProvideValue(xamlServiceProvider7);
		label4.SetValue(VisualElement.StyleProperty, (obj36 == null || !typeof(BindingBase).IsAssignableFrom(obj36.GetType())) ? obj36 : obj36);
		label4.SetValue(Label.TextProperty, "Bluetooth LE (4.0+)");
		verticalStackLayout2.Children.Add(label4);
		translateExtension7.Text = "settingsAdapter_BTLEDeviceName";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsLabel.Tapped += settingsConnection.btnSelectBTLE_Tapped;
		staticResourceExtension10.Key = "EmptyStringToNotSelectedConverter";
		bindingExtension10.Converter = emptyStringToNotSelectedConverter;
		bindingExtension10.Mode = BindingMode.OneWay;
		bindingExtension10.Path = "BTLEDeviceName";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTLEDeviceName, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTLEDeviceName")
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
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, typedBinding10);
		verticalStackLayout2.Children.Add(settingsLabel);
		label5.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension11.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = label5;
		array8[1] = verticalStackLayout2;
		array8[2] = verticalStackLayout6;
		array8[3] = scrollView;
		array8[4] = settingsConnection;
		object obj37;
		xamlServiceProvider8.Add(typeFromHandle8, obj37 = new SimpleValueTargetProvider(array8, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj37);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj37);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 21)));
		object obj38 = staticResourceExtension50.ProvideValue(xamlServiceProvider8);
		label5.SetValue(Label.FontSizeProperty, (obj38 == null || !typeof(BindingBase).IsAssignableFrom(obj38.GetType())) ? ((object)(double)obj38) : obj38);
		label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension12.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = label5;
		array9[1] = verticalStackLayout2;
		array9[2] = verticalStackLayout6;
		array9[3] = scrollView;
		array9[4] = settingsConnection;
		object obj39;
		xamlServiceProvider9.Add(typeFromHandle9, obj39 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj39);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj39);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 21)));
		object obj40 = staticResourceExtension51.ProvideValue(xamlServiceProvider9);
		label5.SetValue(VisualElement.StyleProperty, (obj40 == null || !typeof(BindingBase).IsAssignableFrom(obj40.GetType())) ? obj40 : obj40);
		translateExtension8.Text = "settingsAdapter_TapToSelect";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding8);
		staticResourceExtension13.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = appThemeBindingExtension;
		array10[1] = label5;
		array10[2] = verticalStackLayout2;
		array10[3] = verticalStackLayout6;
		array10[4] = scrollView;
		array10[5] = settingsConnection;
		object obj41;
		xamlServiceProvider10.Add(typeFromHandle10, obj41 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(118, 21)));
		object dark = staticResourceExtension52.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension14.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 6];
		array11[0] = appThemeBindingExtension;
		array11[1] = label5;
		array11[2] = verticalStackLayout2;
		array11[3] = verticalStackLayout6;
		array11[4] = scrollView;
		array11[5] = settingsConnection;
		object obj42;
		xamlServiceProvider11.Add(typeFromHandle11, obj42 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(118, 21)));
		object light = staticResourceExtension53.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label5, Label.TextColorProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(118, 21)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
		label5.SetBinding(Label.TextColorProperty, binding9);
		tapGestureRecognizer.Tapped += settingsConnection.btnSelectBTLE_Tapped;
		label5.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout2.Children.Add(label5);
		staticResourceExtension15.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = label6;
		array12[1] = verticalStackLayout2;
		array12[2] = verticalStackLayout6;
		array12[3] = scrollView;
		array12[4] = settingsConnection;
		object obj43;
		xamlServiceProvider13.Add(typeFromHandle12, obj43 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(125, 24)));
		object obj44 = staticResourceExtension54.ProvideValue(xamlServiceProvider13);
		label6.SetValue(VisualElement.StyleProperty, (obj44 == null || !typeof(BindingBase).IsAssignableFrom(obj44.GetType())) ? obj44 : obj44);
		translateExtension9.Text = "settingsAdapter_iosBleHint";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding10);
		obj9.Platform = new List<string>(1) { "iOS" };
		obj9.Value = "true";
		onPlatform5.Platforms.Add(obj9);
		obj10.Platform = new List<string>(1) { "Android" };
		obj10.Value = "false";
		onPlatform5.Platforms.Add(obj10);
		label6.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform5);
		verticalStackLayout2.Children.Add(label6);
		staticResourceExtension16.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 5];
		array13[0] = label7;
		array13[1] = verticalStackLayout2;
		array13[2] = verticalStackLayout6;
		array13[3] = scrollView;
		array13[4] = settingsConnection;
		object obj45;
		xamlServiceProvider14.Add(typeFromHandle13, obj45 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(134, 24)));
		object obj46 = staticResourceExtension55.ProvideValue(xamlServiceProvider14);
		label7.SetValue(VisualElement.StyleProperty, (obj46 == null || !typeof(BindingBase).IsAssignableFrom(obj46.GetType())) ? obj46 : obj46);
		translateExtension10.Text = "settingsAdapter_droidBleHint";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding11);
		obj11.Platform = new List<string>(1) { "iOS" };
		obj11.Value = "false";
		onPlatform6.Platforms.Add(obj11);
		obj12.Platform = new List<string>(1) { "Android" };
		obj12.Value = "true";
		onPlatform6.Platforms.Add(obj12);
		label7.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform6);
		verticalStackLayout2.Children.Add(label7);
		verticalStackLayout6.Children.Add(verticalStackLayout2);
		bindingExtension11.Mode = BindingMode.OneWay;
		staticResourceExtension17.Key = "ConnectionTypeToBTVisibleBoolConverter";
		bindingExtension11.Converter = connectionTypeToBTVisibleBoolConverter;
		bindingExtension11.Path = "ConnectionType";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		staticResourceExtension18.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 4];
		array14[0] = verticalStackLayout3;
		array14[1] = verticalStackLayout6;
		array14[2] = scrollView;
		array14[3] = settingsConnection;
		object obj47;
		xamlServiceProvider15.Add(typeFromHandle14, obj47 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj47);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj47);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(145, 151)));
		object obj48 = staticResourceExtension56.ProvideValue(xamlServiceProvider15);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj48 == null || !typeof(BindingBase).IsAssignableFrom(obj48.GetType())) ? obj48 : obj48);
		staticResourceExtension19.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = label8;
		array15[1] = verticalStackLayout3;
		array15[2] = verticalStackLayout6;
		array15[3] = scrollView;
		array15[4] = settingsConnection;
		object obj49;
		xamlServiceProvider16.Add(typeFromHandle15, obj49 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj49);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj49);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(146, 24)));
		object obj50 = staticResourceExtension57.ProvideValue(xamlServiceProvider16);
		label8.SetValue(VisualElement.StyleProperty, (obj50 == null || !typeof(BindingBase).IsAssignableFrom(obj50.GetType())) ? obj50 : obj50);
		label8.SetValue(Label.TextProperty, "Bluetooth");
		verticalStackLayout3.Children.Add(label8);
		translateExtension11.Text = "settingsAdapter_BTLEDeviceName";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsLabel2.Tapped += settingsConnection.btnSelectBT_Tapped;
		staticResourceExtension20.Key = "EmptyStringToNotSelectedConverter";
		bindingExtension12.Converter = emptyStringToNotSelectedConverter;
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "BTDeviceNameWithAddress";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTDeviceNameWithAddress, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTDeviceNameWithAddress")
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
		settingsLabel2.SetBinding(SettingsLabel.ValueProperty, typedBinding12);
		verticalStackLayout3.Children.Add(settingsLabel2);
		label9.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension21.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 5];
		array16[0] = label9;
		array16[1] = verticalStackLayout3;
		array16[2] = verticalStackLayout6;
		array16[3] = scrollView;
		array16[4] = settingsConnection;
		object obj51;
		xamlServiceProvider17.Add(typeFromHandle16, obj51 = new SimpleValueTargetProvider(array16, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj51);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj51);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(154, 21)));
		object obj52 = staticResourceExtension58.ProvideValue(xamlServiceProvider17);
		label9.SetValue(Label.FontSizeProperty, (obj52 == null || !typeof(BindingBase).IsAssignableFrom(obj52.GetType())) ? ((object)(double)obj52) : obj52);
		label9.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension22.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = label9;
		array17[1] = verticalStackLayout3;
		array17[2] = verticalStackLayout6;
		array17[3] = scrollView;
		array17[4] = settingsConnection;
		object obj53;
		xamlServiceProvider18.Add(typeFromHandle17, obj53 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj53);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj53);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(156, 21)));
		object obj54 = staticResourceExtension59.ProvideValue(xamlServiceProvider18);
		label9.SetValue(VisualElement.StyleProperty, (obj54 == null || !typeof(BindingBase).IsAssignableFrom(obj54.GetType())) ? obj54 : obj54);
		translateExtension12.Text = "settingsAdapter_TapToSelect";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label9.SetBinding(Label.TextProperty, binding13);
		staticResourceExtension23.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 6];
		array18[0] = appThemeBindingExtension2;
		array18[1] = label9;
		array18[2] = verticalStackLayout3;
		array18[3] = verticalStackLayout6;
		array18[4] = scrollView;
		array18[5] = settingsConnection;
		object obj55;
		xamlServiceProvider19.Add(typeFromHandle18, obj55 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj55);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj55);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(158, 21)));
		object dark2 = staticResourceExtension60.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension24.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 6];
		array19[0] = appThemeBindingExtension2;
		array19[1] = label9;
		array19[2] = verticalStackLayout3;
		array19[3] = verticalStackLayout6;
		array19[4] = scrollView;
		array19[5] = settingsConnection;
		object obj56;
		xamlServiceProvider20.Add(typeFromHandle19, obj56 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj56);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj56);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(158, 21)));
		object light2 = staticResourceExtension61.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label9, Label.TextColorProperty));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(158, 21)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider21);
		label9.SetBinding(Label.TextColorProperty, binding14);
		tapGestureRecognizer2.Tapped += settingsConnection.btnSelectBT_Tapped;
		label9.GestureRecognizers.Add(tapGestureRecognizer2);
		verticalStackLayout3.Children.Add(label9);
		staticResourceExtension25.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 5];
		array20[0] = label10;
		array20[1] = verticalStackLayout3;
		array20[2] = verticalStackLayout6;
		array20[3] = scrollView;
		array20[4] = settingsConnection;
		object obj57;
		xamlServiceProvider22.Add(typeFromHandle20, obj57 = new SimpleValueTargetProvider(array20, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj57);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj57);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(164, 24)));
		object obj58 = staticResourceExtension62.ProvideValue(xamlServiceProvider22);
		label10.SetValue(VisualElement.StyleProperty, (obj58 == null || !typeof(BindingBase).IsAssignableFrom(obj58.GetType())) ? obj58 : obj58);
		translateExtension13.Text = "settingsAdapter_droidBleHint";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		label10.SetBinding(Label.TextProperty, binding15);
		obj13.Platform = new List<string>(1) { "iOS" };
		obj13.Value = "false";
		onPlatform7.Platforms.Add(obj13);
		obj14.Platform = new List<string>(1) { "Android" };
		obj14.Value = "true";
		onPlatform7.Platforms.Add(obj14);
		label10.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform7);
		verticalStackLayout3.Children.Add(label10);
		verticalStackLayout6.Children.Add(verticalStackLayout3);
		bindingExtension13.Mode = BindingMode.OneWay;
		staticResourceExtension26.Key = "ConnectionTypeToMFIBluetoothConverter";
		bindingExtension13.Converter = connectionTypeToMFIBluetoothConverter;
		bindingExtension13.Path = "ConnectionType";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout4.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		staticResourceExtension27.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 4];
		array21[0] = verticalStackLayout4;
		array21[1] = verticalStackLayout6;
		array21[2] = scrollView;
		array21[3] = settingsConnection;
		object obj59;
		xamlServiceProvider23.Add(typeFromHandle21, obj59 = new SimpleValueTargetProvider(array21, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj59);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj59);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 150)));
		object obj60 = staticResourceExtension63.ProvideValue(xamlServiceProvider23);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj60 == null || !typeof(BindingBase).IsAssignableFrom(obj60.GetType())) ? obj60 : obj60);
		staticResourceExtension28.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 5];
		array22[0] = label11;
		array22[1] = verticalStackLayout4;
		array22[2] = verticalStackLayout6;
		array22[3] = scrollView;
		array22[4] = settingsConnection;
		object obj61;
		xamlServiceProvider24.Add(typeFromHandle22, obj61 = new SimpleValueTargetProvider(array22, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj61);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj61);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(176, 24)));
		object obj62 = staticResourceExtension64.ProvideValue(xamlServiceProvider24);
		label11.SetValue(VisualElement.StyleProperty, (obj62 == null || !typeof(BindingBase).IsAssignableFrom(obj62.GetType())) ? obj62 : obj62);
		translateExtension14.Text = "settingsAdapter_BTLESelectDevice";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label11.SetBinding(Label.TextProperty, binding16);
		verticalStackLayout4.Children.Add(label11);
		translateExtension15.Text = "settingsAdapter_BTLEDeviceName";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsLabel3.Tapped += settingsConnection.btnSelectBTMFI_Tapped;
		staticResourceExtension29.Key = "EmptyStringToNotSelectedConverter";
		bindingExtension14.Converter = emptyStringToNotSelectedConverter;
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "BTDeviceName";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTDeviceName, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTDeviceName")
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
		settingsLabel3.SetBinding(SettingsLabel.ValueProperty, typedBinding14);
		verticalStackLayout4.Children.Add(settingsLabel3);
		label12.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension30.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 5];
		array23[0] = label12;
		array23[1] = verticalStackLayout4;
		array23[2] = verticalStackLayout6;
		array23[3] = scrollView;
		array23[4] = settingsConnection;
		object obj63;
		xamlServiceProvider25.Add(typeFromHandle23, obj63 = new SimpleValueTargetProvider(array23, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj63);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj63);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 21)));
		object obj64 = staticResourceExtension65.ProvideValue(xamlServiceProvider25);
		label12.SetValue(Label.FontSizeProperty, (obj64 == null || !typeof(BindingBase).IsAssignableFrom(obj64.GetType())) ? ((object)(double)obj64) : obj64);
		label12.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension31.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 5];
		array24[0] = label12;
		array24[1] = verticalStackLayout4;
		array24[2] = verticalStackLayout6;
		array24[3] = scrollView;
		array24[4] = settingsConnection;
		object obj65;
		xamlServiceProvider26.Add(typeFromHandle24, obj65 = new SimpleValueTargetProvider(array24, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj65);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj65);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(187, 21)));
		object obj66 = staticResourceExtension66.ProvideValue(xamlServiceProvider26);
		label12.SetValue(VisualElement.StyleProperty, (obj66 == null || !typeof(BindingBase).IsAssignableFrom(obj66.GetType())) ? obj66 : obj66);
		translateExtension16.Text = "settingsAdapter_TapToSelect";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		label12.SetBinding(Label.TextProperty, binding18);
		staticResourceExtension32.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 6];
		array25[0] = appThemeBindingExtension3;
		array25[1] = label12;
		array25[2] = verticalStackLayout4;
		array25[3] = verticalStackLayout6;
		array25[4] = scrollView;
		array25[5] = settingsConnection;
		object obj67;
		xamlServiceProvider27.Add(typeFromHandle25, obj67 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj67);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj67);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(189, 21)));
		object dark3 = staticResourceExtension67.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension33.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 6];
		array26[0] = appThemeBindingExtension3;
		array26[1] = label12;
		array26[2] = verticalStackLayout4;
		array26[3] = verticalStackLayout6;
		array26[4] = scrollView;
		array26[5] = settingsConnection;
		object obj68;
		xamlServiceProvider28.Add(typeFromHandle26, obj68 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj68);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj68);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(189, 21)));
		object light3 = staticResourceExtension68.ProvideValue(xamlServiceProvider28);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		xamlServiceProvider29.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label12, Label.TextColorProperty));
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(189, 21)));
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider29);
		label12.SetBinding(Label.TextColorProperty, binding19);
		tapGestureRecognizer3.Tapped += settingsConnection.btnSelectBTMFI_Tapped;
		label12.GestureRecognizers.Add(tapGestureRecognizer3);
		verticalStackLayout4.Children.Add(label12);
		staticResourceExtension34.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 5];
		array27[0] = label13;
		array27[1] = verticalStackLayout4;
		array27[2] = verticalStackLayout6;
		array27[3] = scrollView;
		array27[4] = settingsConnection;
		object obj69;
		xamlServiceProvider30.Add(typeFromHandle27, obj69 = new SimpleValueTargetProvider(array27, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj69);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj69);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(196, 24)));
		object obj70 = staticResourceExtension69.ProvideValue(xamlServiceProvider30);
		label13.SetValue(VisualElement.StyleProperty, (obj70 == null || !typeof(BindingBase).IsAssignableFrom(obj70.GetType())) ? obj70 : obj70);
		translateExtension17.Text = "settingsAdapter_BT_MFI_Hint";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		label13.SetBinding(Label.TextProperty, binding20);
		verticalStackLayout4.Children.Add(label13);
		verticalStackLayout6.Children.Add(verticalStackLayout4);
		bindingExtension15.Mode = BindingMode.OneWay;
		staticResourceExtension35.Key = "ConnectionTypeToUSBConverter";
		bindingExtension15.Converter = connectionTypeToUSBConverter;
		bindingExtension15.Path = "ConnectionType";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout5.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		staticResourceExtension36.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 4];
		array28[0] = verticalStackLayout5;
		array28[1] = verticalStackLayout6;
		array28[2] = scrollView;
		array28[3] = settingsConnection;
		object obj71;
		xamlServiceProvider31.Add(typeFromHandle28, obj71 = new SimpleValueTargetProvider(array28, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj71);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj71);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(201, 141)));
		object obj72 = staticResourceExtension70.ProvideValue(xamlServiceProvider31);
		verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj72 == null || !typeof(BindingBase).IsAssignableFrom(obj72.GetType())) ? obj72 : obj72);
		staticResourceExtension37.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 5];
		array29[0] = label14;
		array29[1] = verticalStackLayout5;
		array29[2] = verticalStackLayout6;
		array29[3] = scrollView;
		array29[4] = settingsConnection;
		object obj73;
		xamlServiceProvider32.Add(typeFromHandle29, obj73 = new SimpleValueTargetProvider(array29, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj73);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj73);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(202, 24)));
		object obj74 = staticResourceExtension71.ProvideValue(xamlServiceProvider32);
		label14.SetValue(VisualElement.StyleProperty, (obj74 == null || !typeof(BindingBase).IsAssignableFrom(obj74.GetType())) ? obj74 : obj74);
		label14.SetValue(Label.TextProperty, "USB");
		verticalStackLayout5.Children.Add(label14);
		translateExtension18.Text = "settingsAdapter_USBSpeed";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding21);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		translateExtension19.Text = "settingsAdapter_USBSpeedDescription";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.DescriptionProperty, binding22);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "USBSpeed";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.USBSpeed, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.USBSpeed = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "USBSpeed")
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
		verticalStackLayout5.Children.Add(settingsNumericEntry2);
		translateExtension20.Text = "settingsAdapter_USBVid";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		translateExtension21.Text = "settingsAdapter_USBVidPidDescription";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.DescriptionProperty, binding24);
		settingsShortTextEntry.SetValue(SettingsEntryItemBase.DescriptionColorProperty, Colors.Red);
		settingsShortTextEntry.SetValue(SettingsEntryItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "USBVid";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.USBVid, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.USBVid = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "USBVid")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding17);
		verticalStackLayout5.Children.Add(settingsShortTextEntry);
		translateExtension22.Text = "settingsAdapter_USBPid";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding25);
		translateExtension23.Text = "settingsAdapter_USBVidPidDescription";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry2.SetBinding(SettingsEntryItemBase.DescriptionProperty, binding26);
		settingsShortTextEntry2.SetValue(SettingsEntryItemBase.DescriptionColorProperty, Colors.Red);
		settingsShortTextEntry2.SetValue(SettingsEntryItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "USBPid";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.USBPid, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.USBPid = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "USBPid")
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
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding18);
		verticalStackLayout5.Children.Add(settingsShortTextEntry2);
		verticalStackLayout6.Children.Add(verticalStackLayout5);
		translateExtension24.Text = "settingsAdapter_btnConnectionGuide";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding27);
		settingsButton.Tapped += settingsConnection.btnConnectionGuide_Tapped;
		verticalStackLayout6.Children.Add(settingsButton);
		translateExtension25.Text = "settingsAdapter_Recomendations";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding28);
		settingsButton2.Tapped += settingsConnection.btnAdapterRecommendations_Tapped;
		verticalStackLayout6.Children.Add(settingsButton2);
		translateExtension26.Text = "settingsAdapter_ConnectOnLaunch";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding29);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "ConnectOnLaunch";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectOnLaunch, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ConnectOnLaunch = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectOnLaunch")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding19);
		verticalStackLayout6.Children.Add(settingsCheckBox);
		translateExtension27.Text = "settingsAdapter_OpenDashboardOnLaunch";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding30);
		bindingExtension20.Mode = BindingMode.OneWay;
		bindingExtension20.Path = "ConnectOnLaunch";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectOnLaunch, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectOnLaunch")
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
		settingsCheckBox2.SetBinding(VisualElement.IsVisibleProperty, typedBinding20);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "OpenDashboardOnLaunch";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.OpenDashboardOnLaunch, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.OpenDashboardOnLaunch = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "OpenDashboardOnLaunch")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding21);
		verticalStackLayout6.Children.Add(settingsCheckBox2);
		label15.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		label15.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension38.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension72 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 4];
		array30[0] = label15;
		array30[1] = verticalStackLayout6;
		array30[2] = scrollView;
		array30[3] = settingsConnection;
		object obj75;
		xamlServiceProvider33.Add(typeFromHandle30, obj75 = new SimpleValueTargetProvider(array30, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj75);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj75);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(240, 17)));
		object obj76 = staticResourceExtension72.ProvideValue(xamlServiceProvider33);
		label15.SetValue(VisualElement.StyleProperty, (obj76 == null || !typeof(BindingBase).IsAssignableFrom(obj76.GetType())) ? obj76 : obj76);
		span.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		translateExtension28.Text = "common_WARNING";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding31);
		staticResourceExtension39.Key = "DarkError";
		StaticResourceExtension staticResourceExtension73 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 7];
		array31[0] = appThemeBindingExtension4;
		array31[1] = span;
		array31[2] = formattedString;
		array31[3] = label15;
		array31[4] = verticalStackLayout6;
		array31[5] = scrollView;
		array31[6] = settingsConnection;
		object obj77;
		xamlServiceProvider34.Add(typeFromHandle31, obj77 = new SimpleValueTargetProvider(array31, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj77);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj77);
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(246, 29)));
		object dark4 = staticResourceExtension73.ProvideValue(xamlServiceProvider34);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension40.Key = "LightError";
		StaticResourceExtension staticResourceExtension74 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 7];
		array32[0] = appThemeBindingExtension4;
		array32[1] = span;
		array32[2] = formattedString;
		array32[3] = label15;
		array32[4] = verticalStackLayout6;
		array32[5] = scrollView;
		array32[6] = settingsConnection;
		object obj78;
		xamlServiceProvider35.Add(typeFromHandle32, obj78 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider35.Add(typeof(IReferenceProvider), obj78);
		xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj78);
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(246, 29)));
		object light4 = staticResourceExtension74.ProvideValue(xamlServiceProvider35);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		xamlServiceProvider36.Add(typeof(IProvideValueTarget), new ValueTargetProvider(span, Span.TextColorProperty));
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(246, 29)));
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider36);
		span.SetBinding(Span.TextColorProperty, binding32);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		span3.SetValue(Span.FontAttributesProperty, FontAttributes.None);
		translateExtension29.Text = "settingsAdapter_droid_PowerOptimizationLabel";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		span3.SetBinding(Span.TextProperty, binding33);
		formattedString.Spans.Add(span3);
		label15.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout6.Children.Add(label15);
		translateExtension30.Text = "settingsAdapter_droid_BackgroundTroubleshooting";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding34);
		settingsButton3.Tapped += settingsConnection.btnBackgroudFix_Tapped;
		obj15.Platform = new List<string>(1) { "iOS" };
		obj15.Value = "false";
		onPlatform8.Platforms.Add(obj15);
		obj16.Platform = new List<string>(1) { "Android" };
		obj16.Value = "true";
		onPlatform8.Platforms.Add(obj16);
		settingsButton3.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform8);
		verticalStackLayout6.Children.Add(settingsButton3);
		translateExtension31.Text = "settingsAdapter_btnEcuInit";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		settingsAction2.SetBinding(SettingsItemBase.TitleProperty, binding35);
		settingsAction2.Tapped += settingsConnection.btnAdvancedInit_Tapped;
		verticalStackLayout6.Children.Add(settingsAction2);
		translateExtension32.Text = "settingsAdapter_btnOptimizations";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsAction3.SetBinding(SettingsItemBase.TitleProperty, binding36);
		settingsAction3.Tapped += settingsConnection.btnOptimizations_Tapped;
		verticalStackLayout6.Children.Add(settingsAction3);
		translateExtension33.Text = "settingsAdapter_btnAdvancedElm327";
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		settingsAction4.SetBinding(SettingsItemBase.TitleProperty, binding37);
		settingsAction4.Tapped += settingsConnection.btnAdvancedELM327_Tapped;
		verticalStackLayout6.Children.Add(settingsAction4);
		translateExtension34.Text = "settingsAdapter_btnCompatibilityPatches";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
		settingsAction5.SetBinding(SettingsItemBase.TitleProperty, binding38);
		settingsAction5.Tapped += settingsConnection.btnCompatibility_Tapped;
		verticalStackLayout6.Children.Add(settingsAction5);
		translateExtension35.Text = "settingsAdapter_droid_StartBackgroundService";
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)translateExtension35).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding39);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "AndroidStartBackgroundService";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidStartBackgroundService, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidStartBackgroundService = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidStartBackgroundService")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding22);
		obj17.Platform = new List<string>(1) { "iOS" };
		obj17.Value = "false";
		onPlatform9.Platforms.Add(obj17);
		obj18.Platform = new List<string>(1) { "Android" };
		obj18.Value = "true";
		onPlatform9.Platforms.Add(obj18);
		settingsCheckBox3.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform9);
		verticalStackLayout6.Children.Add(settingsCheckBox3);
		translateExtension36.Text = "settingsAdapter_droid_RequestWakeLock_Title";
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)translateExtension36).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding40);
		translateExtension37.Text = "settingsAdapter_droid_RequestWakeLock_Description";
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)translateExtension37).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.DescriptionProperty, binding41);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "AndroidRequestWakeLock";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidRequestWakeLock, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidRequestWakeLock = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidRequestWakeLock")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding23);
		obj19.Platform = new List<string>(1) { "iOS" };
		obj19.Value = "false";
		onPlatform10.Platforms.Add(obj19);
		obj20.Platform = new List<string>(1) { "Android" };
		obj20.Value = "true";
		onPlatform10.Platforms.Add(obj20);
		settingsCheckBox4.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform10);
		verticalStackLayout6.Children.Add(settingsCheckBox4);
		translateExtension38.Text = "settingsAdapter_DroidDisplayConnectionStatusInStatusBar";
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)translateExtension38).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding42);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "DroidDisplayConnectionStatusInStatusBar";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DroidDisplayConnectionStatusInStatusBar, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DroidDisplayConnectionStatusInStatusBar = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DroidDisplayConnectionStatusInStatusBar")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding24);
		obj21.Platform = new List<string>(1) { "iOS" };
		obj21.Value = "false";
		onPlatform11.Platforms.Add(obj21);
		obj22.Platform = new List<string>(1) { "Android" };
		obj22.Value = "true";
		onPlatform11.Platforms.Add(obj22);
		settingsCheckBox5.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform11);
		verticalStackLayout6.Children.Add(settingsCheckBox5);
		translateExtension39.Text = "settingsAdapter_StopConnectionAttemptsAfterFailsMinutes";
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)translateExtension39).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding43);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		translateExtension40.Text = "settingsAdapter_StopConnectionAttemptsAfterFailsMinutes_Hint";
		BindingBase binding44 = ((IMarkupExtension<BindingBase>)translateExtension40).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.DescriptionProperty, binding44);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("99999", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry3.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry3.SetValue(minimumProperty, result2);
		bindingExtension25.Path = "StopConnectionAttemptsAfterFailsMinutes";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.StopConnectionAttemptsAfterFailsMinutes, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StopConnectionAttemptsAfterFailsMinutes = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "StopConnectionAttemptsAfterFailsMinutes")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding25);
		verticalStackLayout6.Children.Add(settingsNumericEntry3);
		translateExtension41.Text = "settingsAdapter_ExportLog";
		BindingBase binding45 = ((IMarkupExtension<BindingBase>)translateExtension41).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding45);
		settingsButton4.Tapped += settingsConnection.btnExportLog_Tapped;
		verticalStackLayout6.Children.Add(settingsButton4);
		translateExtension42.Text = "settingsAdapter_ELM_Errors";
		BindingBase binding46 = ((IMarkupExtension<BindingBase>)translateExtension42).ProvideValue((IServiceProvider)null);
		settingsAction6.SetBinding(SettingsItemBase.TitleProperty, binding46);
		settingsAction6.Tapped += settingsConnection.btnELMErrors_Tapped;
		verticalStackLayout6.Children.Add(settingsAction6);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		xamlServiceProvider37.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(343, 17)));
		object obj79 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider37);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj79 == null || !typeof(BindingBase).IsAssignableFrom(obj79.GetType())) ? ((object)(bool)obj79) : obj79);
		staticResourceExtension41.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension75 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 5];
		array33[0] = appThemeBindingExtension5;
		array33[1] = boxView;
		array33[2] = verticalStackLayout6;
		array33[3] = scrollView;
		array33[4] = settingsConnection;
		object obj80;
		xamlServiceProvider38.Add(typeFromHandle33, obj80 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj80);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj80);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(346, 17)));
		object light5 = staticResourceExtension75.ProvideValue(xamlServiceProvider38);
		appThemeBindingExtension5.Light = light5;
		staticResourceExtension42.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension76 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 5];
		array34[0] = appThemeBindingExtension5;
		array34[1] = boxView;
		array34[2] = verticalStackLayout6;
		array34[3] = scrollView;
		array34[4] = settingsConnection;
		object obj81;
		xamlServiceProvider39.Add(typeFromHandle34, obj81 = new SimpleValueTargetProvider(array34, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnection));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj81);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj81);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(346, 17)));
		object dark5 = staticResourceExtension76.ProvideValue(xamlServiceProvider39);
		appThemeBindingExtension5.Dark = dark5;
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		xamlServiceProvider40.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(346, 17)));
		BindingBase binding47 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider40);
		boxView.SetBinding(BoxView.ColorProperty, binding47);
		verticalStackLayout6.Children.Add(boxView);
		scrollView.Content = verticalStackLayout6;
		settingsConnection.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
