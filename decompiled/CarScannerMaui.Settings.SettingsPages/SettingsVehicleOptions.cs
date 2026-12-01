using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsVehicleOptions.xaml")]
public class SettingsVehicleOptions : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private PermissionStatus? _HasGPSPermission;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSpeedCalibrationAuto;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCancelSpeedCalibrationAuto;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnGPSPermissionStatus;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker droidGpsServiceSelector;

	public PermissionStatus HasGPSPermission
	{
		get
		{
			if (!_HasGPSPermission.HasValue)
			{
				PermissionHelper.CheckLocationPermissionStatus((PermissionStatus status) =>
				{
					HasGPSPermission = status;
				});
			}
			return _HasGPSPermission.GetValueOrDefault();
		}
		private set
		{
			_HasGPSPermission = value;
			OnPropertyChanged("HasGPSPermission");
		}
	}

	public SettingsVehicleOptions()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsVehicleOptions.xaml.cs", 10);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_VehicleOptions");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsVehicleOptions.xaml.cs", 29);
			InitializeComponent();
			if (OperatingSystem.IsIOS())
			{
				droidGpsServiceSelector.IsVisible = false;
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private async Task CheckGPSPermission()
	{
		LifecycleLogger.LogFire("CheckGPSPermission", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsVehicleOptions.xaml.cs", 43);
		HasGPSPermission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
	}

	private void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsVehicleOptions.xaml.cs", 65);
		CheckGPSPermission();
	}

	private void btnGPSPermissionStatus_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnGPSPermissionStatus_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsVehicleOptions.xaml.cs", 71);
		PermissionHelper.OpenPermissionsSettings();
	}

	private async void btnSpeedCalibrationAuto_Tapped(object sender, EventArgs e)
	{
		if (!SharedSettings.Current.UseGPS)
		{
			await DisplayAlert(Translate.GetString("settingsVehicleOptions_EnableGPSSpeedFirst_Title"), Translate.GetString("settingsVehicleOptions_EnableGPSSpeedFirst_Text"), "OK");
		}
		else if (await DisplayAlert(Translate.GetString("settingsVehicleOptions_AutoSpeedCalibration_Title"), Translate.GetString("settingsVehicleOptions_AutoSpeedCalibration_Text"), "OK", Translate.GetString("common_Cancel")))
		{
			SharedSettings.Current.SpeedCorrectionFactor = 1.0;
			SpeedCalibrationModelV2.Instance = new SpeedCalibrationModelV2();
			SharedSettings.Current.SpeedCalibrationTaskPending = true;
		}
	}

	private void page_NavigatedTo(object sender, NavigatedToEventArgs e)
	{
		App.Instance.AppResumed -= Instance_AppResumed;
		App.Instance.AppResumed += Instance_AppResumed;
	}

	private void page_NavigatedFrom(object sender, NavigatedFromEventArgs e)
	{
		App.Instance.AppResumed -= Instance_AppResumed;
	}

	private void Instance_AppResumed(object? sender, EventArgs e)
	{
		MainThreadHelper.InvokeOnMainThread(async () =>
		{
			await CheckGPSPermission();
		});
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("btnSpeedCalibrationAuto")]
	[MemberNotNull("btnCancelSpeedCalibrationAuto")]
	[MemberNotNull("btnGPSPermissionStatus")]
	[MemberNotNull("droidGpsServiceSelector")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BoolToIntConverter boolToIntConverter = new BoolToIntConverter();
		PermissionStatusToColorConverter permissionStatusToColorConverter = new PermissionStatusToColorConverter();
		PermissionStatusToStringConverter permissionStatusToStringConverter = new PermissionStatusToStringConverter();
		Type typeFromHandle = typeof(DTCSearchEngines);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		Type typeFromHandle2 = typeof(DroidGpsServiceTypes);
		EnumValuesExtension enumValuesExtension2 = new EnumValuesExtension();
		DroidGpsServiceTypes droidGpsServiceTypes = DroidGpsServiceTypes.Auto;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		DroidGpsServiceTypes droidGpsServiceTypes2 = DroidGpsServiceTypes.AOSP;
		EnumMapping enumMapping2 = new EnumMapping();
		DroidGpsServiceTypes droidGpsServiceTypes3 = DroidGpsServiceTypes.GMSFused;
		EnumMapping enumMapping3 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		SharedSettings current2 = SharedSettings.Current;
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension17 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension18 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		TranslateExtension translateExtension22 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BoostCalculationMethods boostCalculationMethods = BoostCalculationMethods.Auto;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BoostCalculationMethods boostCalculationMethods2 = BoostCalculationMethods.MAF;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		BoostCalculationMethods boostCalculationMethods3 = BoostCalculationMethods.MAP;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		BoostCalculationMethods boostCalculationMethods4 = BoostCalculationMethods.LOAD_ABS;
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension27 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension28 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		TranslateExtension translateExtension29 = new TranslateExtension();
		TranslateExtension translateExtension30 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		Type typeFromHandle3 = typeof(string);
		string text = "1/4";
		string text2 = "1/1";
		string[] value = new string[2] { text, text2 };
		SettingsPicker settingsPicker3 = new SettingsPicker();
		TranslateExtension translateExtension31 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		Type typeFromHandle4 = typeof(string);
		string text3 = "1";
		string text4 = "2";
		string[] value2 = new string[2] { text3, text4 };
		SettingsPicker settingsPicker4 = new SettingsPicker();
		TranslateExtension translateExtension32 = new TranslateExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension33 = new TranslateExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry6 = new SettingsNumericEntry();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsVehicleOptions settingsVehicleOptions;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsVehicleOptions = this) ?? new NameScope());
		NameScope.SetNameScope(settingsVehicleOptions, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsVehicleOptions);
		if (settingsVehicleOptions.StyleId == null)
		{
			settingsVehicleOptions.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSpeedCalibrationAuto", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnSpeedCalibrationAuto";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancelSpeedCalibrationAuto", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnCancelSpeedCalibrationAuto";
		}
		label2.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnGPSPermissionStatus", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "btnGPSPermissionStatus";
		}
		settingsCheckBox2.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("droidGpsServiceSelector", (object)settingsPicker);
		if (settingsPicker.StyleId == null)
		{
			settingsPicker.StyleId = "droidGpsServiceSelector";
		}
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		settingsPicker4.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		settingsNumericEntry6.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		page = settingsVehicleOptions;
		btnSpeedCalibrationAuto = settingsAction;
		btnCancelSpeedCalibrationAuto = settingsButton;
		btnGPSPermissionStatus = settingsLabel;
		droidGpsServiceSelector = settingsPicker;
		translateExtension.Text = "settingsRoot_VehicleOptions";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsVehicleOptions.SetBinding(Page.TitleProperty, binding);
		settingsVehicleOptions.SetValue(BindableObject.BindingContextProperty, current);
		settingsVehicleOptions.Loaded += settingsVehicleOptions.page_Loaded;
		settingsVehicleOptions.NavigatedFrom += settingsVehicleOptions.page_NavigatedFrom;
		settingsVehicleOptions.NavigatedTo += settingsVehicleOptions.page_NavigatedTo;
		settingsVehicleOptions.Resources.Add("BoolToIntConverter", boolToIntConverter);
		settingsVehicleOptions.Resources.Add("PermissionStatusToColorConverter", permissionStatusToColorConverter);
		settingsVehicleOptions.Resources.Add("PermissionStatusToStringConverter", permissionStatusToStringConverter);
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 1]);
		array[0] = settingsVehicleOptions;
		object obj;
		xamlServiceProvider.Add(typeFromHandle5, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsVehicleOptions).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 10)));
		IEnumerable value3 = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		settingsVehicleOptions.Resources.Add("SearchEngines", value3);
		enumValuesExtension2.EnumType = typeFromHandle2;
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 1]);
		array3[0] = settingsVehicleOptions;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle7, obj2 = new SimpleValueTargetProvider(array3, null, new NameScope[3] { nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver2.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider2.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SettingsVehicleOptions).Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 10)));
		IEnumerable value4 = ((IMarkupExtension<IEnumerable>)enumValuesExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		settingsVehicleOptions.Resources.Add("DroidGpsServiceTypesValues", value4);
		enumMapping.SetValue(EnumMapping.FromProperty, droidGpsServiceTypes);
		translateExtension2.Text = "common_Auto";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, droidGpsServiceTypes2);
		enumMapping2.SetValue(EnumMapping.ToProperty, "AOSP");
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, droidGpsServiceTypes3);
		enumMapping3.SetValue(EnumMapping.ToProperty, "GMS/Fused");
		enumMappingConverter.Mappings.Add(enumMapping3);
		settingsVehicleOptions.Resources.Add("DroidGpsServiceTypesConverter", enumMappingConverter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 3]);
		array5[0] = verticalStackLayout;
		array5[1] = scrollView;
		array5[2] = settingsVehicleOptions;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle9, obj3 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 30)));
		object obj4 = staticResourceExtension18.ProvideValue(xamlServiceProvider3);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension3.Text = "settingsVehicleOptions_FuelTankCapacity";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding3);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "FuelTankCapacity";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.FuelTankCapacity, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelTankCapacity = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FuelTankCapacity")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array8;
		int num4;
		object[] array7 = (array8 = new object[(num4 = 0) + 4]);
		array7[0] = label;
		array7[1] = verticalStackLayout;
		array7[2] = scrollView;
		array7[3] = settingsVehicleOptions;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle10, obj5 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 20)));
		object obj6 = staticResourceExtension19.ProvideValue(xamlServiceProvider4);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension4.Text = "settingsVehicleOptions_DisplayAFR";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout.Children.Add(label);
		translateExtension5.Text = "settingsVehicleOptions_AFR_Stoichiometric";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ShowAirFuelBasedOnStoichiometric";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowAirFuelBasedOnStoichiometric, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowAirFuelBasedOnStoichiometric = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowAirFuelBasedOnStoichiometric")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		staticResourceExtension3.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array10;
		int num5;
		object[] array9 = (array10 = new object[(num5 = 0) + 4]);
		array9[0] = settingsRadioItem;
		array9[1] = verticalStackLayout;
		array9[2] = scrollView;
		array9[3] = settingsVehicleOptions;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle11, obj7 = new SimpleValueTargetProvider(array9, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 17)));
		object obj8 = staticResourceExtension20.ProvideValue(xamlServiceProvider5);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension6.Text = "settingsVehicleOptions_AFR_RawValue";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "ShowAirFuelBasedOnStoichiometric";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowAirFuelBasedOnStoichiometric, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowAirFuelBasedOnStoichiometric = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowAirFuelBasedOnStoichiometric")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding3);
		staticResourceExtension4.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12;
		int num6;
		object[] array11 = (array12 = new object[(num6 = 0) + 4]);
		array11[0] = settingsRadioItem2;
		array11[1] = verticalStackLayout;
		array11[2] = scrollView;
		array11[3] = settingsVehicleOptions;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle12, obj9 = new SimpleValueTargetProvider(array11, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 17)));
		object obj10 = staticResourceExtension21.ProvideValue(xamlServiceProvider6);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension7.Text = "settingsVehicleOptions_SpeedCorrectionFactor";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding7);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "SpeedCorrectionFactor";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.SpeedCorrectionFactor, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SpeedCorrectionFactor = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SpeedCorrectionFactor")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension8.Text = "settingsVehicleOptions_AutoSpeedCalibration";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsAction.Tapped += settingsVehicleOptions.btnSpeedCalibrationAuto_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		translateExtension9.Text = "settingsVehicleOptions_CancelAutoSpeedCalibration";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "SpeedCalibrationTaskPending";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SpeedCalibrationTaskPending, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SpeedCalibrationTaskPending")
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
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsButton);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array14;
		int num7;
		object[] array13 = (array14 = new object[(num7 = 0) + 4]);
		array13[0] = label2;
		array13[1] = verticalStackLayout;
		array13[2] = scrollView;
		array13[3] = settingsVehicleOptions;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle13, obj11 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 20)));
		object obj12 = staticResourceExtension22.ProvideValue(xamlServiceProvider7);
		label2.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		label2.SetValue(Label.TextProperty, "GPS");
		verticalStackLayout.Children.Add(label2);
		translateExtension10.Text = "settingsVehicleOptions_UseGPS";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "UseGPS";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseGPS, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseGPS = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseGPS")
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
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension11.Text = "settingsVehicleOptions_GPSPermissionStatus";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding11);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array16;
		int num8;
		object[] array15 = (array16 = new object[(num8 = 0) + 4]);
		array15[0] = settingsLabel;
		array15[1] = verticalStackLayout;
		array15[2] = scrollView;
		array15[3] = settingsVehicleOptions;
		object obj13;
		xamlServiceProvider8.Add(typeFromHandle14, obj13 = new SimpleValueTargetProvider(array15, BindableObject.BindingContextProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj13);
		object obj14 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		settingsLabel.SetValue(BindableObject.BindingContextProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Source = current2;
		bindingExtension7.Path = "UseGPS";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseGPS, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseGPS")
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
		settingsLabel.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		settingsLabel.Tapped += settingsVehicleOptions.btnGPSPermissionStatus_Tapped;
		bindingExtension8.Mode = BindingMode.OneWay;
		staticResourceExtension6.Key = "PermissionStatusToColorConverter";
		bindingExtension8.Converter = permissionStatusToColorConverter;
		bindingExtension8.Path = "HasGPSPermission";
		bindingExtension8.TypedBinding = new TypedBinding<SettingsVehicleOptions, PermissionStatus>((SettingsVehicleOptions P_0) => (P_0 != null) ? (P_0.HasGPSPermission, true) : default((PermissionStatus, bool)), null, new Tuple<Func<SettingsVehicleOptions, object>, string>[1]
		{
			new Tuple<Func<SettingsVehicleOptions, object>, string>((SettingsVehicleOptions P_0) => P_0, "HasGPSPermission")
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
		settingsLabel.SetBinding(SettingsLabel.ValueFontColorProperty, typedBinding8);
		bindingExtension9.Mode = BindingMode.OneWay;
		staticResourceExtension7.Key = "PermissionStatusToStringConverter";
		bindingExtension9.Converter = permissionStatusToStringConverter;
		bindingExtension9.Path = "HasGPSPermission";
		bindingExtension9.TypedBinding = new TypedBinding<SettingsVehicleOptions, PermissionStatus>((SettingsVehicleOptions P_0) => (P_0 != null) ? (P_0.HasGPSPermission, true) : default((PermissionStatus, bool)), null, new Tuple<Func<SettingsVehicleOptions, object>, string>[1]
		{
			new Tuple<Func<SettingsVehicleOptions, object>, string>((SettingsVehicleOptions P_0) => P_0, "HasGPSPermission")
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
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension12.Text = "settingsVehicleOptions_RecordGPS";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension10.Path = "UseGPS";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseGPS, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseGPS = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseGPS")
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
		settingsCheckBox2.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "RecordLocationData";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.RecordLocationData, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.RecordLocationData = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "RecordLocationData")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding11);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension13.Text = "settingsVehicleOptions_DroidGpsService";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "UseGPS";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseGPS, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseGPS")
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
		settingsPicker.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		staticResourceExtension8.Key = "DroidGpsServiceTypesConverter";
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension9.Key = "DroidGpsServiceTypesValues";
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value4);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "DroidGpsService";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, DroidGpsServiceTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DroidGpsService, true) : default((DroidGpsServiceTypes, bool)), (SharedSettings P_0, DroidGpsServiceTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DroidGpsService = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DroidGpsService")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding13);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension14.Text = "settingsVehicleOptions_GpsMinHorizontalAccuracy";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding14);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("1000", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry3.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry3.SetValue(minimumProperty, result2);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "GpsMinHorizontalAccuracy";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.GpsMinHorizontalAccuracy, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GpsMinHorizontalAccuracy = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "GpsMinHorizontalAccuracy")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsNumericEntry3);
		translateExtension15.Text = "settingsVehicleOptions_GpsMinVerticalAccuracy";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding15);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("1000", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry4.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry4.SetValue(minimumProperty2, result4);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "GpsMinVerticalAccuracy";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.GpsMinVerticalAccuracy, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GpsMinVerticalAccuracy = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "GpsMinVerticalAccuracy")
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding15);
		verticalStackLayout.Children.Add(settingsNumericEntry4);
		translateExtension16.Text = "settingsVehicleOptions_GpsMinSpeedAccuracy";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding16);
		settingsNumericEntry5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 2);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("5", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry5.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.01", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericEntry5.SetValue(minimumProperty3, result6);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "GpsMinSpeedAccuracy";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, double>((SharedSettings P_0) => (P_0 != null) ? (P_0.GpsMinSpeedAccuracy, true) : default((double, bool)), (SharedSettings P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GpsMinSpeedAccuracy = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "GpsMinSpeedAccuracy")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding16);
		verticalStackLayout.Children.Add(settingsNumericEntry5);
		staticResourceExtension10.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array18;
		int num9;
		object[] array17 = (array18 = new object[(num9 = 0) + 4]);
		array17[0] = label3;
		array17[1] = verticalStackLayout;
		array17[2] = scrollView;
		array17[3] = settingsVehicleOptions;
		object obj15;
		xamlServiceProvider9.Add(typeFromHandle15, obj15 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 20)));
		object obj16 = staticResourceExtension23.ProvideValue(xamlServiceProvider9);
		label3.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension17.Text = "main_btnDtcErrors";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding17);
		verticalStackLayout.Children.Add(label3);
		translateExtension18.Text = "settingsVehicleOptionsDTCSearchEngine";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding18);
		staticResourceExtension11.Key = "SearchEngines";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value3);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "DTCSearchEngine";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, DTCSearchEngines>((SharedSettings P_0) => (P_0 != null) ? (P_0.DTCSearchEngine, true) : default((DTCSearchEngines, bool)), (SharedSettings P_0, DTCSearchEngines P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DTCSearchEngine = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DTCSearchEngine")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding17);
		verticalStackLayout.Children.Add(settingsPicker2);
		translateExtension19.Text = "settingsVehicleOptions_HideDTCWithUncomplitedTests";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "HideDTCWithUncomplitedTests";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideDTCWithUncomplitedTests, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideDTCWithUncomplitedTests = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideDTCWithUncomplitedTests")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding18);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension20.Text = "settingsVehicleOptions_SkipArchiveDTC";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "HideArchiveDTC";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideArchiveDTC, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideArchiveDTC = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideArchiveDTC")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding19);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		translateExtension21.Text = "settingsVehicleOptions_VWTPOpenSessionForDTC";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding21);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "VWTP20OpenSessionForDTCOperations";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.VWTP20OpenSessionForDTCOperations, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VWTP20OpenSessionForDTCOperations = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VWTP20OpenSessionForDTCOperations")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding20);
		verticalStackLayout.Children.Add(settingsCheckBox5);
		staticResourceExtension12.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array20;
		int num10;
		object[] array19 = (array20 = new object[(num10 = 0) + 4]);
		array19[0] = label4;
		array19[1] = verticalStackLayout;
		array19[2] = scrollView;
		array19[3] = settingsVehicleOptions;
		object obj17;
		xamlServiceProvider10.Add(typeFromHandle16, obj17 = new SimpleValueTargetProvider(array19, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 20)));
		object obj18 = staticResourceExtension24.ProvideValue(xamlServiceProvider10);
		label4.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension22.Text = "settingsVehicleOptions_SelectBoostCalculationMethod";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding22);
		verticalStackLayout.Children.Add(label4);
		translateExtension23.Text = "common_Auto";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding23);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "BoostCalculationMethod";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, BoostCalculationMethods>((SharedSettings P_0) => (P_0 != null) ? (P_0.BoostCalculationMethod, true) : default((BoostCalculationMethods, bool)), (SharedSettings P_0, BoostCalculationMethods P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BoostCalculationMethod = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BoostCalculationMethod")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding21);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, boostCalculationMethods);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		translateExtension24.Text = "settingsFuel_MAF";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding24);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "BoostCalculationMethod";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, BoostCalculationMethods>((SharedSettings P_0) => (P_0 != null) ? (P_0.BoostCalculationMethod, true) : default((BoostCalculationMethods, bool)), (SharedSettings P_0, BoostCalculationMethods P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BoostCalculationMethod = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BoostCalculationMethod")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding22);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, boostCalculationMethods2);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension25.Text = "settingsFuel_MAP";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding25);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "BoostCalculationMethod";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, BoostCalculationMethods>((SharedSettings P_0) => (P_0 != null) ? (P_0.BoostCalculationMethod, true) : default((BoostCalculationMethods, bool)), (SharedSettings P_0, BoostCalculationMethods P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BoostCalculationMethod = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BoostCalculationMethod")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding23);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, boostCalculationMethods3);
		verticalStackLayout.Children.Add(settingsRadioItem5);
		translateExtension26.Text = "settingsFuel_LoadABS";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding26);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "BoostCalculationMethod";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, BoostCalculationMethods>((SharedSettings P_0) => (P_0 != null) ? (P_0.BoostCalculationMethod, true) : default((BoostCalculationMethods, bool)), (SharedSettings P_0, BoostCalculationMethods P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BoostCalculationMethod = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BoostCalculationMethod")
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
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding24);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, boostCalculationMethods4);
		verticalStackLayout.Children.Add(settingsRadioItem6);
		staticResourceExtension13.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array22;
		int num11;
		object[] array21 = (array22 = new object[(num11 = 0) + 4]);
		array21[0] = label5;
		array21[1] = verticalStackLayout;
		array21[2] = scrollView;
		array21[3] = settingsVehicleOptions;
		object obj19;
		xamlServiceProvider11.Add(typeFromHandle17, obj19 = new SimpleValueTargetProvider(array21, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(141, 20)));
		object obj20 = staticResourceExtension25.ProvideValue(xamlServiceProvider11);
		label5.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		translateExtension27.Text = "settingsFuel_CompatibilityPatches";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding27);
		verticalStackLayout.Children.Add(label5);
		translateExtension28.Text = "settingsVehicleOptions_IgnoreSupportedFlagForPIDs0166_0183";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding28);
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "IgnoreSupportedFlagForPIDs0166_0183";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.IgnoreSupportedFlagForPIDs0166_0183, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IgnoreSupportedFlagForPIDs0166_0183 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "IgnoreSupportedFlagForPIDs0166_0183")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding25);
		verticalStackLayout.Children.Add(settingsCheckBox6);
		translateExtension29.Text = "settingsVehicleOptions_RPMScaling";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding29);
		translateExtension30.Text = "settingsVehicleOptions_RPMScaling_Description";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.DescriptionProperty, binding30);
		settingsPicker3.SetValue(SettingsItemBase.DescriptionColorProperty, Colors.Red);
		bindingExtension26.Mode = BindingMode.TwoWay;
		staticResourceExtension14.Key = "BoolToIntConverter";
		bindingExtension26.Converter = boolToIntConverter;
		bindingExtension26.Path = "UseRPMFix";
		bindingExtension26.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseRPMFix, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseRPMFix = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseRPMFix")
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
		settingsPicker3.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding26);
		settingsPicker3.SetValue(SettingsPicker.ItemsSourceProperty, value);
		verticalStackLayout.Children.Add(settingsPicker3);
		translateExtension31.Text = "settingsVehicleOptions_SpeedPidLength";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		settingsPicker4.SetBinding(SettingsItemBase.TitleProperty, binding31);
		bindingExtension27.Mode = BindingMode.TwoWay;
		staticResourceExtension15.Key = "BoolToIntConverter";
		bindingExtension27.Converter = boolToIntConverter;
		bindingExtension27.Path = "SpeedPID2Bytes";
		bindingExtension27.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SpeedPID2Bytes, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SpeedPID2Bytes = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SpeedPID2Bytes")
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
		settingsPicker4.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding27);
		settingsPicker4.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		verticalStackLayout.Children.Add(settingsPicker4);
		translateExtension32.Text = "settingsVehicleOptions_SkipHeadersDTC";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding32);
		bindingExtension28.Path = "ShowExperimental";
		bindingExtension28.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowExperimental = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsLongTextEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding28);
		bindingExtension29.Mode = BindingMode.TwoWay;
		bindingExtension29.Path = "SkipHeadersDTC";
		bindingExtension29.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.SkipHeadersDTC, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SkipHeadersDTC = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SkipHeadersDTC")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding29);
		verticalStackLayout.Children.Add(settingsLongTextEntry);
		translateExtension33.Text = "settingsVehicleOptions_FramesToCalculateAcceleration";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		settingsNumericEntry6.SetBinding(SettingsEntryItemBase.TitleProperty, binding33);
		settingsNumericEntry6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension30.Path = "ShowExperimental";
		bindingExtension30.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowExperimental = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsNumericEntry6.SetBinding(VisualElement.IsVisibleProperty, typedBinding30);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("2", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericEntry6.SetValue(minimumProperty4, result7);
		bindingExtension31.Mode = BindingMode.TwoWay;
		bindingExtension31.Path = "AccelerationItems";
		bindingExtension31.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.AccelerationItems, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AccelerationItems = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AccelerationItems")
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
		settingsNumericEntry6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding31);
		verticalStackLayout.Children.Add(settingsNumericEntry6);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(193, 17)));
		object obj21 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? ((object)(bool)obj21) : obj21);
		staticResourceExtension16.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array24;
		int num12;
		object[] array23 = (array24 = new object[(num12 = 0) + 5]);
		array23[0] = appThemeBindingExtension;
		array23[1] = boxView;
		array23[2] = verticalStackLayout;
		array23[3] = scrollView;
		array23[4] = settingsVehicleOptions;
		object obj22;
		xamlServiceProvider13.Add(typeFromHandle18, obj22 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(196, 17)));
		object light = staticResourceExtension26.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension.Light = light;
		staticResourceExtension17.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array26;
		int num13;
		object[] array25 = (array26 = new object[(num13 = 0) + 5]);
		array25[0] = appThemeBindingExtension;
		array25[1] = boxView;
		array25[2] = verticalStackLayout;
		array25[3] = scrollView;
		array25[4] = settingsVehicleOptions;
		object obj23;
		xamlServiceProvider14.Add(typeFromHandle19, obj23 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsVehicleOptions));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(196, 17)));
		object dark = staticResourceExtension27.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(196, 17)));
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider15);
		boxView.SetBinding(BoxView.ColorProperty, binding34);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsVehicleOptions.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
