using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\ConnectionPermissionsPage.xaml")]
public class ConnectionPermissionsPage : AutoAdjustableContentPage, IQueryAttributable
{
	private PageRoute NextPage;

	private bool _DisplayBluetooth = true;

	private bool _DisplayBatteryOptimization;

	private bool _DisplayGPS = true;

	private string grantedSign = "✅";

	private string restrictedSign = "❌";

	private bool nextTapped_Lock;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel cellBluetooth;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel cellGPS;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel cellBatteryOptimization;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnAppPermissions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public bool DisplayBluetooth
	{
		get
		{
			return _DisplayBluetooth;
		}
		set
		{
			if (_DisplayBluetooth != value)
			{
				_DisplayBluetooth = value;
				cellBluetooth.IsVisible = _DisplayBluetooth;
			}
		}
	}

	public bool DisplayGPS
	{
		get
		{
			return _DisplayGPS;
		}
		set
		{
			if (_DisplayGPS != value)
			{
				_DisplayGPS = value;
				cellGPS.IsVisible = _DisplayGPS;
			}
		}
	}

	public bool DisplayBatteryOptimization
	{
		get
		{
			return _DisplayBatteryOptimization;
		}
		set
		{
			if (_DisplayBatteryOptimization != value)
			{
				_DisplayBatteryOptimization = value;
				cellBatteryOptimization.IsVisible = _DisplayBatteryOptimization;
			}
		}
	}

	public ConnectionPermissionsPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 13);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		ConnectionPermissionsPageNavigationArgs required = NavigationArgumentReader.GetRequired<ConnectionPermissionsPageNavigationArgs>(query);
		NextPage = required.NextPage;
		DisplayBluetooth = required.DisplayBluetooth;
		DisplayGPS = required.DisplayGPS;
		DisplayBatteryOptimization = required.DisplayBatteryOptimization;
	}

	public async ValueTask UpdateCurrentStatus()
	{
		await AndroidUpdatePermissionsStatus();
	}

	private async void cellBluetooth_Tapped(object sender, EventArgs e)
	{
		await RequestAndroid12BluetoothPermission();
		await AndroidUpdatePermissionsStatus();
		if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
		{
			PermissionHelper.OpenPermissionsSettings();
		}
	}

	private async void cellGPS_Tapped(object sender, EventArgs e)
	{
		await RequestAndroidGPSPermission();
		await AndroidUpdatePermissionsStatus();
	}

	private async Task AndroidRequestRequiredPermissions()
	{
		if (!OperatingSystem.IsAndroid())
		{
			return;
		}
		LifecycleLogger.LogFire("AndroidRequestRequiredPermissions", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 110);
		if (DisplayBluetooth)
		{
			await RequestAndroid12BluetoothPermission();
		}
		if (DisplayGPS)
		{
			await RequestAndroidGPSPermission();
		}
		if (DisplayBatteryOptimization)
		{
			IPlatformSpecificServiceDroid droidService = PlatformHelper.DroidService;
			if (droidService != null && !droidService.PowerHacks_IsIgnoringPowerOptimization())
			{
				PlatformHelper.DroidService.PowerHacks_LaunchPowerManagerActivity();
			}
		}
	}

	private async Task RequestAndroidGPSPermission()
	{
		if (OperatingSystem.IsAndroid())
		{
			LifecycleLogger.LogFire("RequestAndroidGPSPermission", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 130);
			if (PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0) && await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
			{
				await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
			}
		}
	}

	private async Task RequestAndroid12BluetoothPermission()
	{
		LifecycleLogger.LogFire("RequestAndroid12BluetoothPermission", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 144);
		if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
		{
			await PlatformHelper.DroidService.RequestBluetoothPermissionAndroid12Async();
			_ = 1;
		}
	}

	public async ValueTask AndroidUpdatePermissionsStatus()
	{
		LifecycleLogger.LogFire("AndroidUpdatePermissionsStatus", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 165);
		if (!OperatingSystem.IsAndroid())
		{
			return;
		}
		UpdateBatteryStatus();
		if (PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
		{
			if (await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() == PermissionStatus.Granted)
			{
				cellBluetooth.Value = grantedSign;
			}
			else
			{
				cellBluetooth.Value = restrictedSign;
			}
		}
		else
		{
			cellBluetooth.Value = grantedSign;
		}
		if (PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0))
		{
			if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted)
			{
				cellGPS.Value = grantedSign;
			}
			else
			{
				cellGPS.Value = restrictedSign;
			}
		}
		else
		{
			cellGPS.Value = grantedSign;
		}
	}

	private void btnAppPermissions_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAppPermissions_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 211);
		PermissionHelper.OpenPermissionsSettings();
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 219);
		if (nextTapped_Lock)
		{
			return;
		}
		nextTapped_Lock = true;
		try
		{
			_ = 2;
			try
			{
				await AndroidRequestRequiredPermissions();
				if (NextPage != null)
				{
					await AppNavigation.GoToAsync(NextPage);
				}
				else
				{
					await AppNavigation.GoBackAsync();
				}
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			await Task.Delay(500);
			nextTapped_Lock = false;
		}
	}

	private async void ContentPage_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\ConnectionPermissionsPage.xaml.cs", 245);
		await UpdateCurrentStatus();
	}

	private void cellBatteryOptimization_Tapped(object sender, EventArgs e)
	{
		PlatformHelper.DroidService?.PowerHacks_LaunchPowerManagerActivity();
	}

	private void UpdateBatteryStatus()
	{
		if (OperatingSystem.IsAndroid() && OperatingSystem.IsAndroidVersionAtLeast(23))
		{
			if (PlatformHelper.DroidService.PowerHacks_IsIgnoringPowerOptimization())
			{
				cellBatteryOptimization.Value = grantedSign;
			}
			else
			{
				cellBatteryOptimization.Value = restrictedSign;
			}
		}
		else if (cellBatteryOptimization != null)
		{
			cellBatteryOptimization.IsVisible = false;
		}
	}

	private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
	{
		App.Instance.AppResumed -= Instance_AppResumed;
		App.Instance.AppResumed += Instance_AppResumed;
	}

	private void ContentPage_NavigatedFrom(object sender, NavigatedFromEventArgs e)
	{
		App.Instance.AppResumed -= Instance_AppResumed;
	}

	private void Instance_AppResumed(object? sender, EventArgs e)
	{
		MainThreadHelper.InvokeOnMainThread(async () =>
		{
			await UpdateCurrentStatus();
		});
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cellBluetooth")]
	[MemberNotNull("cellGPS")]
	[MemberNotNull("cellBatteryOptimization")]
	[MemberNotNull("btnAppPermissions")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension4 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsLabel settingsLabel2 = new SettingsLabel();
		TranslateExtension translateExtension5 = new TranslateExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsLabel settingsLabel3 = new SettingsLabel();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label2 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid = new Grid();
		ConnectionPermissionsPage connectionPermissionsPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(connectionPermissionsPage = this) ?? new NameScope());
		NameScope.SetNameScope(connectionPermissionsPage, nameScope);
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cellBluetooth", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "cellBluetooth";
		}
		settingsLabel2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cellGPS", (object)settingsLabel2);
		if (settingsLabel2.StyleId == null)
		{
			settingsLabel2.StyleId = "cellGPS";
		}
		settingsLabel3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cellBatteryOptimization", (object)settingsLabel3);
		if (settingsLabel3.StyleId == null)
		{
			settingsLabel3.StyleId = "cellBatteryOptimization";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAppPermissions", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnAppPermissions";
		}
		label2.transientNamescope = nameScope;
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnNext";
		}
		cellBluetooth = settingsLabel;
		cellGPS = settingsLabel2;
		cellBatteryOptimization = settingsLabel3;
		btnAppPermissions = settingsButton;
		btnNext = settingsButton2;
		translateExtension.Text = "common_AppPermissions";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		connectionPermissionsPage.SetBinding(Page.TitleProperty, binding);
		connectionPermissionsPage.Loaded += connectionPermissionsPage.ContentPage_Loaded;
		connectionPermissionsPage.NavigatedFrom += connectionPermissionsPage.ContentPage_NavigatedFrom;
		connectionPermissionsPage.NavigatedTo += connectionPermissionsPage.ContentPage_NavigatedTo;
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = connectionPermissionsPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 34)));
		object obj2 = staticResourceExtension8.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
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
		array2[4] = connectionPermissionsPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(18, 24)));
		object obj4 = staticResourceExtension9.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension2.Text = "permissions_PermissionsExplanation12";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		translateExtension3.Text = "settings_DeviceSelector_Android_NearbyDevicesExplanation";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsLabel.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("bluetooth48.png"));
		settingsLabel.Tapped += connectionPermissionsPage.cellBluetooth_Tapped;
		staticResourceExtension3.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = settingsLabel;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = connectionPermissionsPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, SettingsLabel.ValueFontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 21)));
		object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider3);
		settingsLabel.SetValue(SettingsLabel.ValueFontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
		settingsLabel.SetValue(SettingsItemBase.ValueVerticalAlignmentProperty, LayoutOptions.Center);
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension4.Text = "settings_DroidLocationDevicesExplanation";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsLabel2.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("gps48.png"));
		settingsLabel2.Tapped += connectionPermissionsPage.cellGPS_Tapped;
		staticResourceExtension4.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = settingsLabel2;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = connectionPermissionsPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, SettingsLabel.ValueFontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 21)));
		object obj8 = staticResourceExtension11.ProvideValue(xamlServiceProvider4);
		settingsLabel2.SetValue(SettingsLabel.ValueFontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
		settingsLabel2.SetValue(SettingsItemBase.ValueVerticalAlignmentProperty, LayoutOptions.Center);
		verticalStackLayout.Children.Add(settingsLabel2);
		translateExtension5.Text = "settingsAdapter_droid_BackgroundTroubleshooting";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.TitleProperty, binding5);
		translateExtension6.Text = "settingsAdapter_droid_PowerOptimizationLabel";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.DescriptionProperty, binding6);
		settingsLabel3.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("battery48.png"));
		settingsLabel3.Tapped += connectionPermissionsPage.cellBatteryOptimization_Tapped;
		staticResourceExtension5.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = settingsLabel3;
		array5[1] = verticalStackLayout;
		array5[2] = scrollView;
		array5[3] = grid;
		array5[4] = connectionPermissionsPage;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, SettingsLabel.ValueFontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 21)));
		object obj10 = staticResourceExtension12.ProvideValue(xamlServiceProvider5);
		settingsLabel3.SetValue(SettingsLabel.ValueFontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
		settingsLabel3.SetValue(SettingsItemBase.ValueVerticalAlignmentProperty, LayoutOptions.Center);
		verticalStackLayout.Children.Add(settingsLabel3);
		translateExtension7.Text = "common_AppPermissions";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton.Tapped += connectionPermissionsPage.btnAppPermissions_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		label2.SetValue(Label.FontAttributesProperty, FontAttributes.Bold | FontAttributes.Italic);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = label2;
		array6[1] = verticalStackLayout;
		array6[2] = scrollView;
		array6[3] = grid;
		array6[4] = connectionPermissionsPage;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 21)));
		object obj12 = staticResourceExtension13.ProvideValue(xamlServiceProvider6);
		label2.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension8.Text = "permissions_TapNextToGrantPermissions";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout.Children.Add(label2);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension9.Text = "common_Next";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton2.SetValue(Grid.RowProperty, 1);
		staticResourceExtension7.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = settingsButton2;
		array7[1] = grid;
		array7[2] = connectionPermissionsPage;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, connectionPermissionsPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 13)));
		object obj14 = staticResourceExtension14.ProvideValue(xamlServiceProvider7);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		settingsButton2.Tapped += connectionPermissionsPage.btnNext_Tapped;
		grid.Children.Add(settingsButton2);
		connectionPermissionsPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
