using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\FirstTimeConnectionPage.xaml")]
public class FirstTimeConnectionPage : AutoAdjustableContentPage
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnWiFiTroubleshooting;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnSelectBTLE;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnSelectBT;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnSelectBTMFI;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnConnectionProfile;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public FirstTimeConnectionPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FirstTimeConnectionPage.xaml.cs", 13);
		InitializeComponent();
	}

	private async void btnSelectBTLE_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBTLE_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FirstTimeConnectionPage.xaml.cs", 19);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BTLEDeviceSelectorPage);
	}

	private async void btnSelectBT_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBT_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FirstTimeConnectionPage.xaml.cs", 25);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BTDeviceSelectorPage);
	}

	private async void btnSelectBTMFI_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBTMFI_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FirstTimeConnectionPage.xaml.cs", 31);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BTLEDeviceSelectorPage);
	}

	private async void btnWiFiTroubleshooting_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnWiFiTroubleshooting_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FirstTimeConnectionPage.xaml.cs", 36);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/ios-wifi-troubleshooting/");
		}
		catch
		{
		}
	}

	private void LockElement(object sender)
	{
		rootLayout.IsEnabled = false;
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = false;
		}
	}

	private async void btnConnectionProfile_Tapped(object sender, EventArgs e)
	{
		LockElement(sender);
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BrandSelectorPage, new BrandSelectorPageNavigationArgs(null));
		UnlockELement(sender);
	}

	private void UnlockELement(object sender)
	{
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = true;
		}
		rootLayout.IsEnabled = true;
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\FirstTimeConnectionPage.xaml.cs", 67);
		btnNext.IsEnabled = false;
		if (SharedSettings.Current.ConnectionType == ConnectionTypes.Bluetooth && string.IsNullOrEmpty(SharedSettings.Current.BTDeviceID))
		{
			await DisplayAlert(Translate.GetString("main_NoBT_DeviceSelectedTitle"), Translate.GetString("main_NoBT_DeviceSelectedText"), "OK");
			btnSelectBT_Tapped(sender, e);
			btnNext.IsEnabled = true;
		}
		else if (SharedSettings.Current.ConnectionType == ConnectionTypes.BluetoothLE && string.IsNullOrEmpty(SharedSettings.Current.BTLEDeviceID))
		{
			await DisplayAlert(Translate.GetString("main_NoBTLE_DeviceSelectedTitle"), Translate.GetString("main_NoBTLE_DeviceSelectedText"), "OK");
			btnSelectBTLE_Tapped(sender, e);
			btnNext.IsEnabled = true;
		}
		else if (string.IsNullOrEmpty(SharedSettings.Current.SelectedProfileV2Name))
		{
			await DisplayAlert(Translate.GetString("welcome_ChooseConnectionProfileFirst_Title"), Translate.GetString("welcome_ChooseConnectionProfileFirst_Text"), "OK");
			btnNext.IsEnabled = true;
		}
		else
		{
			SharedSettings.Current.FirstConnectionAttempted = true;
			await AppNavigation.GoToRootAsync();
			await SimpleMainPage.Instance.StartConnection();
			await Task.Delay(1000);
			btnNext.IsEnabled = true;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("rootLayout")]
	[MemberNotNull("btnWiFiTroubleshooting")]
	[MemberNotNull("btnSelectBTLE")]
	[MemberNotNull("btnSelectBT")]
	[MemberNotNull("btnSelectBTMFI")]
	[MemberNotNull("btnConnectionProfile")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BoolToNegativeConverter value = new BoolToNegativeConverter();
		EmptyStringToNotSelectedConverter value2 = new EmptyStringToNotSelectedConverter();
		ConnectionTypeToWiFiVisibleBoolConverter value3 = new ConnectionTypeToWiFiVisibleBoolConverter();
		ConnectionTypeToBTLEVisibleBoolConverter value4 = new ConnectionTypeToBTLEVisibleBoolConverter();
		ConnectionTypeToBTVisibleBoolConverter value5 = new ConnectionTypeToBTVisibleBoolConverter();
		ConnectionTypeToMFIBluetoothConverter value6 = new ConnectionTypeToMFIBluetoothConverter();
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
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		On obj5 = new On();
		On obj6 = new On();
		OnPlatform<bool> onPlatform3 = new OnPlatform<bool>();
		SettingsAction settingsAction = new SettingsAction();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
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
		On obj7 = new On();
		On obj8 = new On();
		OnPlatform<bool> onPlatform4 = new OnPlatform<bool>();
		Label label6 = new Label();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		TranslateExtension translateExtension10 = new TranslateExtension();
		On obj9 = new On();
		On obj10 = new On();
		OnPlatform<bool> onPlatform5 = new OnPlatform<bool>();
		Label label7 = new Label();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		Label label8 = new Label();
		TranslateExtension translateExtension11 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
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
		On obj11 = new On();
		On obj12 = new On();
		OnPlatform<bool> onPlatform6 = new OnPlatform<bool>();
		Label label10 = new Label();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Label label11 = new Label();
		TranslateExtension translateExtension15 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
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
		TranslateExtension translateExtension18 = new TranslateExtension();
		Label label14 = new Label();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		SettingsAction settingsAction2 = new SettingsAction();
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
		TranslateExtension translateExtension19 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer4 = new TapGestureRecognizer();
		Label label15 = new Label();
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension();
		TranslateExtension translateExtension20 = new TranslateExtension();
		Label label16 = new Label();
		VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension21 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		FirstTimeConnectionPage firstTimeConnectionPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(firstTimeConnectionPage = this) ?? new NameScope());
		NameScope.SetNameScope(firstTimeConnectionPage, nameScope);
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootLayout", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootLayout";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout5.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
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
		label14.transientNamescope = nameScope;
		settingsAction2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnConnectionProfile", (object)settingsAction2);
		if (settingsAction2.StyleId == null)
		{
			settingsAction2.StyleId = "btnConnectionProfile";
		}
		label15.transientNamescope = nameScope;
		tapGestureRecognizer4.transientNamescope = nameScope;
		label16.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		rootLayout = grid;
		btnWiFiTroubleshooting = settingsAction;
		btnSelectBTLE = settingsLabel;
		btnSelectBT = settingsLabel2;
		btnSelectBTMFI = settingsLabel3;
		btnConnectionProfile = settingsAction2;
		btnNext = settingsButton;
		translateExtension.Text = "carPlay_Connection";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		firstTimeConnectionPage.SetBinding(Page.TitleProperty, binding);
		firstTimeConnectionPage.SetValue(BindableObject.BindingContextProperty, current);
		firstTimeConnectionPage.Resources.Add("BoolToNegativeConverter", value);
		firstTimeConnectionPage.Resources.Add("EmptyStringToNotSelectedConverter", value2);
		firstTimeConnectionPage.Resources.Add("ConnectionTypeToWiFiVisibleBoolConverter", value3);
		firstTimeConnectionPage.Resources.Add("ConnectionTypeToBTLEVisibleBoolConverter", value4);
		firstTimeConnectionPage.Resources.Add("ConnectionTypeToBTVisibleBoolConverter", value5);
		firstTimeConnectionPage.Resources.Add("ConnectionTypeToMFIBluetoothConverter", value6);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout5;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = firstTimeConnectionPage;
		object obj13;
		xamlServiceProvider.Add(typeFromHandle, obj13 = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 34)));
		object obj14 = staticResourceExtension45.ProvideValue(xamlServiceProvider);
		verticalStackLayout5.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout5;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = firstTimeConnectionPage;
		object obj15;
		xamlServiceProvider2.Add(typeFromHandle2, obj15 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 24)));
		object obj16 = staticResourceExtension46.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension2.Text = "settingsAdapter_ConnectionType";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout5.Children.Add(label);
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
		verticalStackLayout5.Children.Add(settingsRadioItem);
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
		verticalStackLayout5.Children.Add(settingsRadioItem2);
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
		verticalStackLayout5.Children.Add(settingsRadioItem3);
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
		verticalStackLayout5.Children.Add(settingsRadioItem4);
		bindingExtension5.Mode = BindingMode.OneWay;
		staticResourceExtension3.Key = "ConnectionTypeToWiFiVisibleBoolConverter";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "ConnectionTypeToWiFiVisibleBoolConverter"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = bindingExtension5;
		array3[1] = verticalStackLayout;
		array3[2] = verticalStackLayout5;
		array3[3] = scrollView;
		array3[4] = grid;
		array3[5] = firstTimeConnectionPage;
		object obj17;
		xamlServiceProvider3.Add(typeFromHandle3, obj17 = new SimpleValueTargetProvider(array3, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 38)));
		object converter = staticResourceExtension47.ProvideValue(xamlServiceProvider3);
		bindingExtension5.Converter = (IValueConverter)converter;
		bindingExtension5.Path = "ConnectionType";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		staticResourceExtension4.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = verticalStackLayout;
		array4[1] = verticalStackLayout5;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = firstTimeConnectionPage;
		object obj18;
		xamlServiceProvider4.Add(typeFromHandle4, obj18 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 157)));
		object obj19 = staticResourceExtension48.ProvideValue(xamlServiceProvider4);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = label2;
		array5[1] = verticalStackLayout;
		array5[2] = verticalStackLayout5;
		array5[3] = scrollView;
		array5[4] = grid;
		array5[5] = firstTimeConnectionPage;
		object obj20;
		xamlServiceProvider5.Add(typeFromHandle5, obj20 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 28)));
		object obj21 = staticResourceExtension49.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? obj21 : obj21);
		label2.SetValue(Label.TextProperty, "Wi-Fi");
		verticalStackLayout.Children.Add(label2);
		translateExtension3.Text = "settingsAdapter_WiFiServer";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding3);
		settingsLongTextEntry.SetValue(SettingsLongTextEntry.EntryPlaceholderProperty, "192.168.0.10");
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "WiFiServer";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.WiFiServer, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.WiFiServer = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "WiFiServer")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsLongTextEntry);
		translateExtension4.Text = "settingsAdapter_WiFiPort";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding4);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "WiFiPort";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.WiFiPort, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.WiFiPort = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "WiFiPort")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		label3.SetValue(View.MarginProperty, new Thickness(0.0, -2.0, 0.0, 0.0));
		staticResourceExtension6.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = label3;
		array6[1] = verticalStackLayout;
		array6[2] = verticalStackLayout5;
		array6[3] = scrollView;
		array6[4] = grid;
		array6[5] = firstTimeConnectionPage;
		object obj22;
		xamlServiceProvider6.Add(typeFromHandle6, obj22 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 25)));
		object obj23 = staticResourceExtension50.ProvideValue(xamlServiceProvider6);
		label3.SetValue(VisualElement.StyleProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? obj23 : obj23);
		translateExtension5.Text = "settingsAdapter_DefaultWiFi_Servers";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label3);
		translateExtension6.Text = "settingsAdapter_WiFiTroubleshooting";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsAction.Tapped += firstTimeConnectionPage.btnWiFiTroubleshooting_Tapped;
		obj5.Platform = new List<string>(1) { "iOS" };
		obj5.Value = "true";
		onPlatform3.Platforms.Add(obj5);
		obj6.Platform = new List<string>(1) { "Android" };
		obj6.Value = "false";
		onPlatform3.Platforms.Add(obj6);
		settingsAction.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform3);
		verticalStackLayout.Children.Add(settingsAction);
		verticalStackLayout5.Children.Add(verticalStackLayout);
		bindingExtension8.Mode = BindingMode.OneWay;
		staticResourceExtension7.Key = "ConnectionTypeToBTLEVisibleBoolConverter";
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension
		{
			Key = "ConnectionTypeToBTLEVisibleBoolConverter"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = bindingExtension8;
		array7[1] = verticalStackLayout2;
		array7[2] = verticalStackLayout5;
		array7[3] = scrollView;
		array7[4] = grid;
		array7[5] = firstTimeConnectionPage;
		object obj24;
		xamlServiceProvider7.Add(typeFromHandle7, obj24 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(91, 38)));
		object converter2 = staticResourceExtension51.ProvideValue(xamlServiceProvider7);
		bindingExtension8.Converter = (IValueConverter)converter2;
		bindingExtension8.Path = "ConnectionType";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = verticalStackLayout2;
		array8[1] = verticalStackLayout5;
		array8[2] = scrollView;
		array8[3] = grid;
		array8[4] = firstTimeConnectionPage;
		object obj25;
		xamlServiceProvider8.Add(typeFromHandle8, obj25 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(91, 157)));
		object obj26 = staticResourceExtension52.ProvideValue(xamlServiceProvider8);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = label4;
		array9[1] = verticalStackLayout2;
		array9[2] = verticalStackLayout5;
		array9[3] = scrollView;
		array9[4] = grid;
		array9[5] = firstTimeConnectionPage;
		object obj27;
		xamlServiceProvider9.Add(typeFromHandle9, obj27 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(92, 28)));
		object obj28 = staticResourceExtension53.ProvideValue(xamlServiceProvider9);
		label4.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		label4.SetValue(Label.TextProperty, "Bluetooth LE (4.0+)");
		verticalStackLayout2.Children.Add(label4);
		translateExtension7.Text = "settingsAdapter_BTLEDeviceName";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsLabel.Tapped += firstTimeConnectionPage.btnSelectBTLE_Tapped;
		staticResourceExtension10.Key = "EmptyStringToNotSelectedConverter";
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension
		{
			Key = "EmptyStringToNotSelectedConverter"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 7];
		array10[0] = bindingExtension9;
		array10[1] = settingsLabel;
		array10[2] = verticalStackLayout2;
		array10[3] = verticalStackLayout5;
		array10[4] = scrollView;
		array10[5] = grid;
		array10[6] = firstTimeConnectionPage;
		object obj29;
		xamlServiceProvider10.Add(typeFromHandle10, obj29 = new SimpleValueTargetProvider(array10, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 25)));
		object converter3 = staticResourceExtension54.ProvideValue(xamlServiceProvider10);
		bindingExtension9.Converter = (IValueConverter)converter3;
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "BTLEDeviceName";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTLEDeviceName, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTLEDeviceName")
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
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, typedBinding9);
		verticalStackLayout2.Children.Add(settingsLabel);
		label5.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension11.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 6];
		array11[0] = label5;
		array11[1] = verticalStackLayout2;
		array11[2] = verticalStackLayout5;
		array11[3] = scrollView;
		array11[4] = grid;
		array11[5] = firstTimeConnectionPage;
		object obj30;
		xamlServiceProvider11.Add(typeFromHandle11, obj30 = new SimpleValueTargetProvider(array11, Label.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(100, 25)));
		object obj31 = staticResourceExtension55.ProvideValue(xamlServiceProvider11);
		label5.SetValue(Label.FontSizeProperty, (obj31 == null || !typeof(BindingBase).IsAssignableFrom(obj31.GetType())) ? ((object)(double)obj31) : obj31);
		label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension12.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 6];
		array12[0] = label5;
		array12[1] = verticalStackLayout2;
		array12[2] = verticalStackLayout5;
		array12[3] = scrollView;
		array12[4] = grid;
		array12[5] = firstTimeConnectionPage;
		object obj32;
		xamlServiceProvider12.Add(typeFromHandle12, obj32 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 25)));
		object obj33 = staticResourceExtension56.ProvideValue(xamlServiceProvider12);
		label5.SetValue(VisualElement.StyleProperty, (obj33 == null || !typeof(BindingBase).IsAssignableFrom(obj33.GetType())) ? obj33 : obj33);
		translateExtension8.Text = "settingsAdapter_TapToSelect";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding8);
		staticResourceExtension13.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 7];
		array13[0] = appThemeBindingExtension;
		array13[1] = label5;
		array13[2] = verticalStackLayout2;
		array13[3] = verticalStackLayout5;
		array13[4] = scrollView;
		array13[5] = grid;
		array13[6] = firstTimeConnectionPage;
		object obj34;
		xamlServiceProvider13.Add(typeFromHandle13, obj34 = new SimpleValueTargetProvider(array13, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 25)));
		object dark = staticResourceExtension57.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension14.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 7];
		array14[0] = appThemeBindingExtension;
		array14[1] = label5;
		array14[2] = verticalStackLayout2;
		array14[3] = verticalStackLayout5;
		array14[4] = scrollView;
		array14[5] = grid;
		array14[6] = firstTimeConnectionPage;
		object obj35;
		xamlServiceProvider14.Add(typeFromHandle14, obj35 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj35);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj35);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 25)));
		object light = staticResourceExtension58.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label5, Label.TextColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 25)));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label5.SetBinding(Label.TextColorProperty, binding9);
		tapGestureRecognizer.Tapped += firstTimeConnectionPage.btnSelectBTLE_Tapped;
		label5.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout2.Children.Add(label5);
		staticResourceExtension15.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 6];
		array15[0] = label6;
		array15[1] = verticalStackLayout2;
		array15[2] = verticalStackLayout5;
		array15[3] = scrollView;
		array15[4] = grid;
		array15[5] = firstTimeConnectionPage;
		object obj36;
		xamlServiceProvider16.Add(typeFromHandle15, obj36 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 28)));
		object obj37 = staticResourceExtension59.ProvideValue(xamlServiceProvider16);
		label6.SetValue(VisualElement.StyleProperty, (obj37 == null || !typeof(BindingBase).IsAssignableFrom(obj37.GetType())) ? obj37 : obj37);
		translateExtension9.Text = "settingsAdapter_iosBleHint";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding10);
		obj7.Platform = new List<string>(1) { "iOS" };
		obj7.Value = "true";
		onPlatform4.Platforms.Add(obj7);
		obj8.Platform = new List<string>(1) { "Android" };
		obj8.Value = "false";
		onPlatform4.Platforms.Add(obj8);
		label6.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform4);
		verticalStackLayout2.Children.Add(label6);
		staticResourceExtension16.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 6];
		array16[0] = label7;
		array16[1] = verticalStackLayout2;
		array16[2] = verticalStackLayout5;
		array16[3] = scrollView;
		array16[4] = grid;
		array16[5] = firstTimeConnectionPage;
		object obj38;
		xamlServiceProvider17.Add(typeFromHandle16, obj38 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(120, 28)));
		object obj39 = staticResourceExtension60.ProvideValue(xamlServiceProvider17);
		label7.SetValue(VisualElement.StyleProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? obj39 : obj39);
		translateExtension10.Text = "settingsAdapter_droidBleHint";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding11);
		obj9.Platform = new List<string>(1) { "iOS" };
		obj9.Value = "false";
		onPlatform5.Platforms.Add(obj9);
		obj10.Platform = new List<string>(1) { "Android" };
		obj10.Value = "true";
		onPlatform5.Platforms.Add(obj10);
		label7.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform5);
		verticalStackLayout2.Children.Add(label7);
		verticalStackLayout5.Children.Add(verticalStackLayout2);
		bindingExtension10.Mode = BindingMode.OneWay;
		staticResourceExtension17.Key = "ConnectionTypeToBTVisibleBoolConverter";
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension
		{
			Key = "ConnectionTypeToBTVisibleBoolConverter"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 6];
		array17[0] = bindingExtension10;
		array17[1] = verticalStackLayout3;
		array17[2] = verticalStackLayout5;
		array17[3] = scrollView;
		array17[4] = grid;
		array17[5] = firstTimeConnectionPage;
		object obj40;
		xamlServiceProvider18.Add(typeFromHandle17, obj40 = new SimpleValueTargetProvider(array17, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj40);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 38)));
		object converter4 = staticResourceExtension61.ProvideValue(xamlServiceProvider18);
		bindingExtension10.Converter = (IValueConverter)converter4;
		bindingExtension10.Path = "ConnectionType";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		staticResourceExtension18.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 5];
		array18[0] = verticalStackLayout3;
		array18[1] = verticalStackLayout5;
		array18[2] = scrollView;
		array18[3] = grid;
		array18[4] = firstTimeConnectionPage;
		object obj41;
		xamlServiceProvider19.Add(typeFromHandle18, obj41 = new SimpleValueTargetProvider(array18, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj41);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj41);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 155)));
		object obj42 = staticResourceExtension62.ProvideValue(xamlServiceProvider19);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj42 == null || !typeof(BindingBase).IsAssignableFrom(obj42.GetType())) ? obj42 : obj42);
		staticResourceExtension19.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 6];
		array19[0] = label8;
		array19[1] = verticalStackLayout3;
		array19[2] = verticalStackLayout5;
		array19[3] = scrollView;
		array19[4] = grid;
		array19[5] = firstTimeConnectionPage;
		object obj43;
		xamlServiceProvider20.Add(typeFromHandle19, obj43 = new SimpleValueTargetProvider(array19, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj43);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj43);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 28)));
		object obj44 = staticResourceExtension63.ProvideValue(xamlServiceProvider20);
		label8.SetValue(VisualElement.StyleProperty, (obj44 == null || !typeof(BindingBase).IsAssignableFrom(obj44.GetType())) ? obj44 : obj44);
		label8.SetValue(Label.TextProperty, "Bluetooth");
		verticalStackLayout3.Children.Add(label8);
		translateExtension11.Text = "settingsAdapter_BTLEDeviceName";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsLabel2.Tapped += firstTimeConnectionPage.btnSelectBT_Tapped;
		staticResourceExtension20.Key = "EmptyStringToNotSelectedConverter";
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension
		{
			Key = "EmptyStringToNotSelectedConverter"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 7];
		array20[0] = bindingExtension11;
		array20[1] = settingsLabel2;
		array20[2] = verticalStackLayout3;
		array20[3] = verticalStackLayout5;
		array20[4] = scrollView;
		array20[5] = grid;
		array20[6] = firstTimeConnectionPage;
		object obj45;
		xamlServiceProvider21.Add(typeFromHandle20, obj45 = new SimpleValueTargetProvider(array20, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj45);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj45);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 25)));
		object converter5 = staticResourceExtension64.ProvideValue(xamlServiceProvider21);
		bindingExtension11.Converter = (IValueConverter)converter5;
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "BTDeviceNameWithAddress";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTDeviceNameWithAddress, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTDeviceNameWithAddress")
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
		settingsLabel2.SetBinding(SettingsLabel.ValueProperty, typedBinding11);
		verticalStackLayout3.Children.Add(settingsLabel2);
		label9.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension21.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 6];
		array21[0] = label9;
		array21[1] = verticalStackLayout3;
		array21[2] = verticalStackLayout5;
		array21[3] = scrollView;
		array21[4] = grid;
		array21[5] = firstTimeConnectionPage;
		object obj46;
		xamlServiceProvider22.Add(typeFromHandle21, obj46 = new SimpleValueTargetProvider(array21, Label.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj46);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj46);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(140, 25)));
		object obj47 = staticResourceExtension65.ProvideValue(xamlServiceProvider22);
		label9.SetValue(Label.FontSizeProperty, (obj47 == null || !typeof(BindingBase).IsAssignableFrom(obj47.GetType())) ? ((object)(double)obj47) : obj47);
		label9.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension22.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 6];
		array22[0] = label9;
		array22[1] = verticalStackLayout3;
		array22[2] = verticalStackLayout5;
		array22[3] = scrollView;
		array22[4] = grid;
		array22[5] = firstTimeConnectionPage;
		object obj48;
		xamlServiceProvider23.Add(typeFromHandle22, obj48 = new SimpleValueTargetProvider(array22, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj48);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj48);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(142, 25)));
		object obj49 = staticResourceExtension66.ProvideValue(xamlServiceProvider23);
		label9.SetValue(VisualElement.StyleProperty, (obj49 == null || !typeof(BindingBase).IsAssignableFrom(obj49.GetType())) ? obj49 : obj49);
		translateExtension12.Text = "settingsAdapter_TapToSelect";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label9.SetBinding(Label.TextProperty, binding13);
		staticResourceExtension23.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 7];
		array23[0] = appThemeBindingExtension2;
		array23[1] = label9;
		array23[2] = verticalStackLayout3;
		array23[3] = verticalStackLayout5;
		array23[4] = scrollView;
		array23[5] = grid;
		array23[6] = firstTimeConnectionPage;
		object obj50;
		xamlServiceProvider24.Add(typeFromHandle23, obj50 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj50);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj50);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 25)));
		object dark2 = staticResourceExtension67.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension24.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 7];
		array24[0] = appThemeBindingExtension2;
		array24[1] = label9;
		array24[2] = verticalStackLayout3;
		array24[3] = verticalStackLayout5;
		array24[4] = scrollView;
		array24[5] = grid;
		array24[6] = firstTimeConnectionPage;
		object obj51;
		xamlServiceProvider25.Add(typeFromHandle24, obj51 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj51);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj51);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 25)));
		object light2 = staticResourceExtension68.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		xamlServiceProvider26.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label9, Label.TextColorProperty));
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 25)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider26);
		label9.SetBinding(Label.TextColorProperty, binding14);
		tapGestureRecognizer2.Tapped += firstTimeConnectionPage.btnSelectBT_Tapped;
		label9.GestureRecognizers.Add(tapGestureRecognizer2);
		verticalStackLayout3.Children.Add(label9);
		staticResourceExtension25.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 6];
		array25[0] = label10;
		array25[1] = verticalStackLayout3;
		array25[2] = verticalStackLayout5;
		array25[3] = scrollView;
		array25[4] = grid;
		array25[5] = firstTimeConnectionPage;
		object obj52;
		xamlServiceProvider27.Add(typeFromHandle25, obj52 = new SimpleValueTargetProvider(array25, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj52);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj52);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(152, 28)));
		object obj53 = staticResourceExtension69.ProvideValue(xamlServiceProvider27);
		label10.SetValue(VisualElement.StyleProperty, (obj53 == null || !typeof(BindingBase).IsAssignableFrom(obj53.GetType())) ? obj53 : obj53);
		translateExtension13.Text = "settingsAdapter_droidBleHint";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		label10.SetBinding(Label.TextProperty, binding15);
		obj11.Platform = new List<string>(1) { "iOS" };
		obj11.Value = "false";
		onPlatform6.Platforms.Add(obj11);
		obj12.Platform = new List<string>(1) { "Android" };
		obj12.Value = "true";
		onPlatform6.Platforms.Add(obj12);
		label10.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform6);
		verticalStackLayout3.Children.Add(label10);
		verticalStackLayout5.Children.Add(verticalStackLayout3);
		bindingExtension12.Mode = BindingMode.OneWay;
		staticResourceExtension26.Key = "ConnectionTypeToMFIBluetoothConverter";
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension
		{
			Key = "ConnectionTypeToMFIBluetoothConverter"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 6];
		array26[0] = bindingExtension12;
		array26[1] = verticalStackLayout4;
		array26[2] = verticalStackLayout5;
		array26[3] = scrollView;
		array26[4] = grid;
		array26[5] = firstTimeConnectionPage;
		object obj54;
		xamlServiceProvider28.Add(typeFromHandle26, obj54 = new SimpleValueTargetProvider(array26, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj54);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj54);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(163, 38)));
		object converter6 = staticResourceExtension70.ProvideValue(xamlServiceProvider28);
		bindingExtension12.Converter = (IValueConverter)converter6;
		bindingExtension12.Path = "ConnectionType";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout4.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		staticResourceExtension27.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 5];
		array27[0] = verticalStackLayout4;
		array27[1] = verticalStackLayout5;
		array27[2] = scrollView;
		array27[3] = grid;
		array27[4] = firstTimeConnectionPage;
		object obj55;
		xamlServiceProvider29.Add(typeFromHandle27, obj55 = new SimpleValueTargetProvider(array27, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider29.Add(typeof(IReferenceProvider), obj55);
		xamlServiceProvider29.Add(typeof(IRootObjectProvider), obj55);
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(163, 154)));
		object obj56 = staticResourceExtension71.ProvideValue(xamlServiceProvider29);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj56 == null || !typeof(BindingBase).IsAssignableFrom(obj56.GetType())) ? obj56 : obj56);
		staticResourceExtension28.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension72 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array28 = new object[0 + 6];
		array28[0] = label11;
		array28[1] = verticalStackLayout4;
		array28[2] = verticalStackLayout5;
		array28[3] = scrollView;
		array28[4] = grid;
		array28[5] = firstTimeConnectionPage;
		object obj57;
		xamlServiceProvider30.Add(typeFromHandle28, obj57 = new SimpleValueTargetProvider(array28, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj57);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj57);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(164, 28)));
		object obj58 = staticResourceExtension72.ProvideValue(xamlServiceProvider30);
		label11.SetValue(VisualElement.StyleProperty, (obj58 == null || !typeof(BindingBase).IsAssignableFrom(obj58.GetType())) ? obj58 : obj58);
		translateExtension14.Text = "settingsAdapter_BTLESelectDevice";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label11.SetBinding(Label.TextProperty, binding16);
		verticalStackLayout4.Children.Add(label11);
		translateExtension15.Text = "settingsAdapter_BTLEDeviceName";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsLabel3.Tapped += firstTimeConnectionPage.btnSelectBTMFI_Tapped;
		staticResourceExtension29.Key = "EmptyStringToNotSelectedConverter";
		StaticResourceExtension staticResourceExtension73 = new StaticResourceExtension
		{
			Key = "EmptyStringToNotSelectedConverter"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 7];
		array29[0] = bindingExtension13;
		array29[1] = settingsLabel3;
		array29[2] = verticalStackLayout4;
		array29[3] = verticalStackLayout5;
		array29[4] = scrollView;
		array29[5] = grid;
		array29[6] = firstTimeConnectionPage;
		object obj59;
		xamlServiceProvider31.Add(typeFromHandle29, obj59 = new SimpleValueTargetProvider(array29, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj59);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj59);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(170, 25)));
		object converter7 = staticResourceExtension73.ProvideValue(xamlServiceProvider31);
		bindingExtension13.Converter = (IValueConverter)converter7;
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "BTDeviceName";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTDeviceName, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTDeviceName")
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
		settingsLabel3.SetBinding(SettingsLabel.ValueProperty, typedBinding13);
		verticalStackLayout4.Children.Add(settingsLabel3);
		label12.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension30.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension74 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 6];
		array30[0] = label12;
		array30[1] = verticalStackLayout4;
		array30[2] = verticalStackLayout5;
		array30[3] = scrollView;
		array30[4] = grid;
		array30[5] = firstTimeConnectionPage;
		object obj60;
		xamlServiceProvider32.Add(typeFromHandle30, obj60 = new SimpleValueTargetProvider(array30, Label.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj60);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj60);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(173, 25)));
		object obj61 = staticResourceExtension74.ProvideValue(xamlServiceProvider32);
		label12.SetValue(Label.FontSizeProperty, (obj61 == null || !typeof(BindingBase).IsAssignableFrom(obj61.GetType())) ? ((object)(double)obj61) : obj61);
		label12.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension31.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension75 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 6];
		array31[0] = label12;
		array31[1] = verticalStackLayout4;
		array31[2] = verticalStackLayout5;
		array31[3] = scrollView;
		array31[4] = grid;
		array31[5] = firstTimeConnectionPage;
		object obj62;
		xamlServiceProvider33.Add(typeFromHandle31, obj62 = new SimpleValueTargetProvider(array31, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj62);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj62);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(175, 25)));
		object obj63 = staticResourceExtension75.ProvideValue(xamlServiceProvider33);
		label12.SetValue(VisualElement.StyleProperty, (obj63 == null || !typeof(BindingBase).IsAssignableFrom(obj63.GetType())) ? obj63 : obj63);
		translateExtension16.Text = "settingsAdapter_TapToSelect";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		label12.SetBinding(Label.TextProperty, binding18);
		staticResourceExtension32.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension76 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 7];
		array32[0] = appThemeBindingExtension3;
		array32[1] = label12;
		array32[2] = verticalStackLayout4;
		array32[3] = verticalStackLayout5;
		array32[4] = scrollView;
		array32[5] = grid;
		array32[6] = firstTimeConnectionPage;
		object obj64;
		xamlServiceProvider34.Add(typeFromHandle32, obj64 = new SimpleValueTargetProvider(array32, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj64);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj64);
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 25)));
		object dark3 = staticResourceExtension76.ProvideValue(xamlServiceProvider34);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension33.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension77 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 7];
		array33[0] = appThemeBindingExtension3;
		array33[1] = label12;
		array33[2] = verticalStackLayout4;
		array33[3] = verticalStackLayout5;
		array33[4] = scrollView;
		array33[5] = grid;
		array33[6] = firstTimeConnectionPage;
		object obj65;
		xamlServiceProvider35.Add(typeFromHandle33, obj65 = new SimpleValueTargetProvider(array33, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider35.Add(typeof(IReferenceProvider), obj65);
		xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj65);
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 25)));
		object light3 = staticResourceExtension77.ProvideValue(xamlServiceProvider35);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		xamlServiceProvider36.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label12, Label.TextColorProperty));
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 25)));
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider36);
		label12.SetBinding(Label.TextColorProperty, binding19);
		tapGestureRecognizer3.Tapped += firstTimeConnectionPage.btnSelectBTMFI_Tapped;
		label12.GestureRecognizers.Add(tapGestureRecognizer3);
		verticalStackLayout4.Children.Add(label12);
		staticResourceExtension34.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension78 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 6];
		array34[0] = label13;
		array34[1] = verticalStackLayout4;
		array34[2] = verticalStackLayout5;
		array34[3] = scrollView;
		array34[4] = grid;
		array34[5] = firstTimeConnectionPage;
		object obj66;
		xamlServiceProvider37.Add(typeFromHandle34, obj66 = new SimpleValueTargetProvider(array34, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider37.Add(typeof(IReferenceProvider), obj66);
		xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj66);
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(185, 28)));
		object obj67 = staticResourceExtension78.ProvideValue(xamlServiceProvider37);
		label13.SetValue(VisualElement.StyleProperty, (obj67 == null || !typeof(BindingBase).IsAssignableFrom(obj67.GetType())) ? obj67 : obj67);
		translateExtension17.Text = "settingsAdapter_BT_MFI_Hint";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		label13.SetBinding(Label.TextProperty, binding20);
		verticalStackLayout4.Children.Add(label13);
		verticalStackLayout5.Children.Add(verticalStackLayout4);
		staticResourceExtension35.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension79 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array35 = new object[0 + 5];
		array35[0] = label14;
		array35[1] = verticalStackLayout5;
		array35[2] = scrollView;
		array35[3] = grid;
		array35[4] = firstTimeConnectionPage;
		object obj68;
		xamlServiceProvider38.Add(typeFromHandle35, obj68 = new SimpleValueTargetProvider(array35, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj68);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj68);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(188, 24)));
		object obj69 = staticResourceExtension79.ProvideValue(xamlServiceProvider38);
		label14.SetValue(VisualElement.StyleProperty, (obj69 == null || !typeof(BindingBase).IsAssignableFrom(obj69.GetType())) ? obj69 : obj69);
		translateExtension18.Text = "settingsRoot_ConnectionProfile";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		label14.SetBinding(Label.TextProperty, binding21);
		verticalStackLayout5.Children.Add(label14);
		bindingExtension14.Mode = BindingMode.OneWay;
		staticResourceExtension36.Key = "EmptyStringToNotSelectedConverter";
		StaticResourceExtension staticResourceExtension80 = new StaticResourceExtension
		{
			Key = "EmptyStringToNotSelectedConverter"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array36 = new object[0 + 6];
		array36[0] = bindingExtension14;
		array36[1] = settingsAction2;
		array36[2] = verticalStackLayout5;
		array36[3] = scrollView;
		array36[4] = grid;
		array36[5] = firstTimeConnectionPage;
		object obj70;
		xamlServiceProvider39.Add(typeFromHandle36, obj70 = new SimpleValueTargetProvider(array36, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj70);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj70);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(192, 21)));
		object converter8 = staticResourceExtension80.ProvideValue(xamlServiceProvider39);
		bindingExtension14.Converter = (IValueConverter)converter8;
		bindingExtension14.Path = "BrandAndProfile";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BrandAndProfile, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BrandAndProfile")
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
		settingsAction2.SetBinding(SettingsItemBase.TitleProperty, typedBinding14);
		settingsAction2.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("setv3_connectionprofile.png"));
		settingsAction2.Tapped += firstTimeConnectionPage.btnConnectionProfile_Tapped;
		staticResourceExtension37.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension81 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array37 = new object[0 + 6];
		array37[0] = appThemeBindingExtension4;
		array37[1] = settingsAction2;
		array37[2] = verticalStackLayout5;
		array37[3] = scrollView;
		array37[4] = grid;
		array37[5] = firstTimeConnectionPage;
		object obj71;
		xamlServiceProvider40.Add(typeFromHandle37, obj71 = new SimpleValueTargetProvider(array37, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider40.Add(typeof(IReferenceProvider), obj71);
		xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj71);
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(195, 21)));
		object dark4 = staticResourceExtension81.ProvideValue(xamlServiceProvider40);
		appThemeBindingExtension4.Dark = dark4;
		staticResourceExtension38.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension82 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array38 = new object[0 + 6];
		array38[0] = appThemeBindingExtension4;
		array38[1] = settingsAction2;
		array38[2] = verticalStackLayout5;
		array38[3] = scrollView;
		array38[4] = grid;
		array38[5] = firstTimeConnectionPage;
		object obj72;
		xamlServiceProvider41.Add(typeFromHandle38, obj72 = new SimpleValueTargetProvider(array38, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider41.Add(typeof(IReferenceProvider), obj72);
		xamlServiceProvider41.Add(typeof(IRootObjectProvider), obj72);
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(195, 21)));
		object light4 = staticResourceExtension82.ProvideValue(xamlServiceProvider41);
		appThemeBindingExtension4.Light = light4;
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		xamlServiceProvider42.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsAction2, SettingsItemBase.TitleColorProperty));
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(195, 21)));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider42);
		settingsAction2.SetBinding(SettingsItemBase.TitleColorProperty, binding22);
		verticalStackLayout5.Children.Add(settingsAction2);
		label15.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension39.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension83 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IProvideValueTarget);
		object[] array39 = new object[0 + 5];
		array39[0] = label15;
		array39[1] = verticalStackLayout5;
		array39[2] = scrollView;
		array39[3] = grid;
		array39[4] = firstTimeConnectionPage;
		object obj73;
		xamlServiceProvider43.Add(typeFromHandle39, obj73 = new SimpleValueTargetProvider(array39, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider43.Add(typeof(IReferenceProvider), obj73);
		xamlServiceProvider43.Add(typeof(IRootObjectProvider), obj73);
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(199, 21)));
		object obj74 = staticResourceExtension83.ProvideValue(xamlServiceProvider43);
		label15.SetValue(Label.FontSizeProperty, (obj74 == null || !typeof(BindingBase).IsAssignableFrom(obj74.GetType())) ? ((object)(double)obj74) : obj74);
		label15.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension40.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension84 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IProvideValueTarget);
		object[] array40 = new object[0 + 5];
		array40[0] = label15;
		array40[1] = verticalStackLayout5;
		array40[2] = scrollView;
		array40[3] = grid;
		array40[4] = firstTimeConnectionPage;
		object obj75;
		xamlServiceProvider44.Add(typeFromHandle40, obj75 = new SimpleValueTargetProvider(array40, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj75);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj75);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(201, 21)));
		object obj76 = staticResourceExtension84.ProvideValue(xamlServiceProvider44);
		label15.SetValue(VisualElement.StyleProperty, (obj76 == null || !typeof(BindingBase).IsAssignableFrom(obj76.GetType())) ? obj76 : obj76);
		translateExtension19.Text = "welcome_TapToSelectConnectionProfile";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		label15.SetBinding(Label.TextProperty, binding23);
		staticResourceExtension41.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension85 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IProvideValueTarget);
		object[] array41 = new object[0 + 6];
		array41[0] = appThemeBindingExtension5;
		array41[1] = label15;
		array41[2] = verticalStackLayout5;
		array41[3] = scrollView;
		array41[4] = grid;
		array41[5] = firstTimeConnectionPage;
		object obj77;
		xamlServiceProvider45.Add(typeFromHandle41, obj77 = new SimpleValueTargetProvider(array41, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider45.Add(typeof(IReferenceProvider), obj77);
		xamlServiceProvider45.Add(typeof(IRootObjectProvider), obj77);
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(203, 21)));
		object dark5 = staticResourceExtension85.ProvideValue(xamlServiceProvider45);
		appThemeBindingExtension5.Dark = dark5;
		staticResourceExtension42.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension86 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IProvideValueTarget);
		object[] array42 = new object[0 + 6];
		array42[0] = appThemeBindingExtension5;
		array42[1] = label15;
		array42[2] = verticalStackLayout5;
		array42[3] = scrollView;
		array42[4] = grid;
		array42[5] = firstTimeConnectionPage;
		object obj78;
		xamlServiceProvider46.Add(typeFromHandle42, obj78 = new SimpleValueTargetProvider(array42, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider46.Add(typeof(IReferenceProvider), obj78);
		xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj78);
		xamlServiceProvider46.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(203, 21)));
		object light5 = staticResourceExtension86.ProvideValue(xamlServiceProvider46);
		appThemeBindingExtension5.Light = light5;
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		xamlServiceProvider47.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label15, Label.TextColorProperty));
		xamlServiceProvider47.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(203, 21)));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider47);
		label15.SetBinding(Label.TextColorProperty, binding24);
		tapGestureRecognizer4.Tapped += firstTimeConnectionPage.btnConnectionProfile_Tapped;
		label15.GestureRecognizers.Add(tapGestureRecognizer4);
		verticalStackLayout5.Children.Add(label15);
		staticResourceExtension43.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension87 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IProvideValueTarget);
		object[] array43 = new object[0 + 5];
		array43[0] = label16;
		array43[1] = verticalStackLayout5;
		array43[2] = scrollView;
		array43[3] = grid;
		array43[4] = firstTimeConnectionPage;
		object obj79;
		xamlServiceProvider48.Add(typeFromHandle43, obj79 = new SimpleValueTargetProvider(array43, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider48.Add(typeof(IReferenceProvider), obj79);
		xamlServiceProvider48.Add(typeof(IRootObjectProvider), obj79);
		xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(211, 24)));
		object obj80 = staticResourceExtension87.ProvideValue(xamlServiceProvider48);
		label16.SetValue(VisualElement.StyleProperty, (obj80 == null || !typeof(BindingBase).IsAssignableFrom(obj80.GetType())) ? obj80 : obj80);
		translateExtension20.Text = "welcome_ConnectionProfileExplanation";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		label16.SetBinding(Label.TextProperty, binding25);
		verticalStackLayout5.Children.Add(label16);
		scrollView.Content = verticalStackLayout5;
		grid.Children.Add(scrollView);
		translateExtension21.Text = "common_Next";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding26);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension44.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension88 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IProvideValueTarget);
		object[] array44 = new object[0 + 3];
		array44[0] = settingsButton;
		array44[1] = grid;
		array44[2] = firstTimeConnectionPage;
		object obj81;
		xamlServiceProvider49.Add(typeFromHandle44, obj81 = new SimpleValueTargetProvider(array44, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, firstTimeConnectionPage));
		xamlServiceProvider49.Add(typeof(IReferenceProvider), obj81);
		xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj81);
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(219, 13)));
		object obj82 = staticResourceExtension88.ProvideValue(xamlServiceProvider49);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj82 == null || !typeof(BindingBase).IsAssignableFrom(obj82.GetType())) ? obj82 : obj82);
		settingsButton.Tapped += firstTimeConnectionPage.btnNext_Tapped;
		grid.Children.Add(settingsButton);
		firstTimeConnectionPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
