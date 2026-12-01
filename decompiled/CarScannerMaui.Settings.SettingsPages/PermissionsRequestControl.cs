using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\PermissionsRequestControl.xaml")]
public class PermissionsRequestControl : ContentView
{
	private bool _DisplayBluetooth = true;

	private bool _DisplayGPS = true;

	private string grantedSign = "✅";

	private string restrictedSign = "❌";

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid gridDroidPermissions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel cellDroidBtPermission;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel cellDroidLocationPermission;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOpenPermissions;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnDroidPermissionsNext;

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
				cellDroidBtPermission.IsVisible = _DisplayBluetooth;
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
				cellDroidLocationPermission.IsVisible = _DisplayGPS;
			}
		}
	}

	public event EventHandler NextClicked;

	public PermissionsRequestControl()
	{
		InitializeComponent();
		Loaded += PermissionsRequestControl_Loaded;
	}

	private void PermissionsRequestControl_Loaded(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("PermissionsRequestControl_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\PermissionsRequestControl.xaml.cs", 16);
		Loaded -= PermissionsRequestControl_Loaded;
		AndroidUpdatePermissionsStatus();
	}

	private async void CellDroidBtPermission_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("CellDroidBtPermission_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\PermissionsRequestControl.xaml.cs", 56);
		await RequestAndroid12BluetoothPermission();
		await AndroidUpdatePermissionsStatus();
		if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
		{
			PermissionHelper.OpenPermissionsSettings();
		}
	}

	private async void CellDroidLocationPermission_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("CellDroidLocationPermission_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\PermissionsRequestControl.xaml.cs", 74);
		await RequestAndroidGPSPermission();
		await AndroidUpdatePermissionsStatus();
	}

	private async Task AndroidRequestRequiredPermissions()
	{
		if (DisplayBluetooth)
		{
			await RequestAndroid12BluetoothPermission();
		}
		if (DisplayGPS)
		{
			await RequestAndroidGPSPermission();
		}
	}

	private async Task RequestAndroidGPSPermission()
	{
		if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0) && await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
		{
			await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
		}
	}

	private async Task RequestAndroid12BluetoothPermission()
	{
		if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0) && await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() != PermissionStatus.Granted)
		{
			await PlatformHelper.DroidService.RequestBluetoothPermissionAndroid12Async();
			_ = 1;
		}
	}

	public async ValueTask AndroidUpdatePermissionsStatus()
	{
		if (!OperatingSystem.IsAndroid())
		{
			return;
		}
		if (PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
		{
			if (await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async() == PermissionStatus.Granted)
			{
				cellDroidBtPermission.Value = grantedSign;
			}
			else
			{
				cellDroidBtPermission.Value = restrictedSign;
			}
		}
		else
		{
			cellDroidBtPermission.Value = grantedSign;
		}
		if (PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0))
		{
			if (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>() == PermissionStatus.Granted)
			{
				cellDroidLocationPermission.Value = grantedSign;
			}
			else
			{
				cellDroidLocationPermission.Value = restrictedSign;
			}
		}
		else
		{
			cellDroidLocationPermission.Value = grantedSign;
		}
	}

	private async void btnDroidPermissionsNext_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDroidPermissionsNext_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\PermissionsRequestControl.xaml.cs", 172);
		await AndroidRequestRequiredPermissions();
		NextClicked?.Invoke(this, EventArgs.Empty);
	}

	private void btnOpenPermissions_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOpenPermissions_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\PermissionsRequestControl.xaml.cs", 179);
		PlatformHelper.CommonService.OpenPermissionsSettings();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("gridDroidPermissions")]
	[MemberNotNull("cellDroidBtPermission")]
	[MemberNotNull("cellDroidLocationPermission")]
	[MemberNotNull("btnOpenPermissions")]
	[MemberNotNull("btnDroidPermissionsNext")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsLabel settingsLabel2 = new SettingsLabel();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label2 = new Label();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Button button = new Button();
		Grid grid = new Grid();
		PermissionsRequestControl permissionsRequestControl;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(permissionsRequestControl = this) ?? new NameScope());
		NameScope.SetNameScope(permissionsRequestControl, nameScope);
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("gridDroidPermissions", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "gridDroidPermissions";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cellDroidBtPermission", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "cellDroidBtPermission";
		}
		settingsLabel2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cellDroidLocationPermission", (object)settingsLabel2);
		if (settingsLabel2.StyleId == null)
		{
			settingsLabel2.StyleId = "cellDroidLocationPermission";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOpenPermissions", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnOpenPermissions";
		}
		label2.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDroidPermissionsNext", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnDroidPermissionsNext";
		}
		gridDroidPermissions = grid;
		cellDroidBtPermission = settingsLabel;
		cellDroidLocationPermission = settingsLabel2;
		btnOpenPermissions = settingsButton;
		btnDroidPermissionsNext = button;
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = label;
		array[1] = verticalStackLayout;
		array[2] = scrollView;
		array[3] = grid;
		array[4] = permissionsRequestControl;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, permissionsRequestControl));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(11, 24)));
		object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension.Text = "settings_DroidPermissionsExplanation12";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout.Children.Add(label);
		translateExtension2.Text = "settings_DroidNearbyDevicesExplanation";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsLabel.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("bluetooth48.png"));
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension3.Text = "settings_DroidLocationDevicesExplanation";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsLabel2.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("gps48.png"));
		verticalStackLayout.Children.Add(settingsLabel2);
		translateExtension4.Text = "common_AppPermissions";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsButton.Tapped += permissionsRequestControl.btnOpenPermissions_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label2;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = permissionsRequestControl;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, permissionsRequestControl));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(24, 24)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		label2.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension5.Text = "settings_DroidTapNextToGrantPermissions";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label2);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 21)));
		object obj5 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? ((object)(bool)obj5) : obj5);
		staticResourceExtension3.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = appThemeBindingExtension;
		array3[1] = boxView;
		array3[2] = verticalStackLayout;
		array3[3] = scrollView;
		array3[4] = grid;
		array3[5] = permissionsRequestControl;
		object obj6;
		xamlServiceProvider4.Add(typeFromHandle3, obj6 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, permissionsRequestControl));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		object light = staticResourceExtension8.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Light = light;
		staticResourceExtension4.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = appThemeBindingExtension;
		array4[1] = boxView;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = grid;
		array4[5] = permissionsRequestControl;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, permissionsRequestControl));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		object dark = staticResourceExtension9.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		xamlServiceProvider6.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider6);
		boxView.SetBinding(BoxView.ColorProperty, binding6);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		button.SetValue(Grid.RowProperty, 1);
		button.Clicked += permissionsRequestControl.btnDroidPermissionsNext_Clicked;
		staticResourceExtension5.Key = "ConnectButtonStyle";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "ConnectButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = button;
		array5[1] = grid;
		array5[2] = permissionsRequestControl;
		object obj8;
		xamlServiceProvider7.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, permissionsRequestControl));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 13)));
		object obj9 = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
		button.SetValue(VisualElement.StyleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		translateExtension6.Text = "common_Next";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.TextProperty, binding7);
		button.SetValue(Button.TextColorProperty, Colors.White);
		grid.Children.Add(button);
		permissionsRequestControl.SetValue(ContentView.ContentProperty, grid);
	}
}
