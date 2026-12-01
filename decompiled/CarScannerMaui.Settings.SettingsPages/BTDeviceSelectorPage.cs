using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarScannerMaui.Bluetooth2;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Pages;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ViewModels;
using CommunityToolkit.Maui.Converters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\Selectors\\BTDeviceSelectorPage.xaml")]
public class BTDeviceSelectorPage : ContentPagePlus
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_52
	{
		internal object[] parentValues;

		internal BTDeviceSelectorPage root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal NameScope _scope85;

		internal NameScope _scope86;

		internal NameScope _scope87;

		internal NameScope _scope88;

		internal NameScope _scope89;

		internal NameScope _scope90;

		internal NameScope _scope91;

		internal NameScope _scope92;

		internal NameScope _scope93;

		internal NameScope _scope94;

		internal NameScope _scope95;

		internal NameScope _scope96;

		internal NameScope _scope97;

		internal NameScope _scope98;

		internal NameScope _scope99;

		internal NameScope _scope100;

		internal NameScope _scope101;

		internal NameScope _scope102;

		internal NameScope _scope103;

		internal NameScope _scope104;

		internal NameScope _scope105;

		internal NameScope _scope106;

		internal NameScope _scope107;

		internal NameScope _scope108;

		internal NameScope _scope109;

		internal NameScope _scope110;

		internal NameScope _scope111;

		internal NameScope _scope112;

		internal NameScope _scope113;

		internal NameScope _scope114;

		internal NameScope _scope115;

		internal NameScope _scope116;

		internal NameScope _scope117;

		internal NameScope _scope118;

		internal NameScope _scope119;

		internal NameScope _scope120;

		internal NameScope _scope121;

		internal NameScope _scope122;

		internal NameScope _scope123;

		internal NameScope _scope124;

		internal NameScope _scope125;

		internal NameScope _scope126;

		internal NameScope _scope127;

		internal NameScope _scope128;

		internal NameScope _scope129;

		internal NameScope _scope130;

		internal NameScope _scope131;

		internal NameScope _scope132;

		internal NameScope _scope133;

		internal NameScope _scope134;

		internal NameScope _scope135;

		internal NameScope _scope136;

		internal NameScope _scope137;

		internal NameScope _scope138;

		internal NameScope _scope139;

		internal NameScope _scope140;

		internal NameScope _scope141;

		internal NameScope _scope142;

		internal NameScope _scope143;

		internal NameScope _scope144;

		internal NameScope _scope145;

		internal NameScope _scope146;

		internal NameScope _scope147;

		internal NameScope _scope148;

		internal NameScope _scope149;

		internal NameScope _scope150;

		internal NameScope _scope151;

		internal NameScope _scope152;

		internal NameScope _scope153;

		internal NameScope _scope154;

		internal NameScope _scope155;

		internal NameScope _scope156;

		internal NameScope _scope157;

		internal NameScope _scope158;

		internal NameScope _scope159;

		internal NameScope _scope160;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			NameScope nameScope71 = _scope70;
			NameScope nameScope72 = _scope71;
			NameScope nameScope73 = _scope72;
			NameScope nameScope74 = _scope73;
			NameScope nameScope75 = _scope74;
			NameScope nameScope76 = _scope75;
			NameScope nameScope77 = _scope76;
			NameScope nameScope78 = _scope77;
			NameScope nameScope79 = _scope78;
			NameScope nameScope80 = _scope79;
			NameScope nameScope81 = _scope80;
			NameScope nameScope82 = _scope81;
			NameScope nameScope83 = _scope82;
			NameScope nameScope84 = _scope83;
			NameScope nameScope85 = _scope84;
			NameScope nameScope86 = _scope85;
			NameScope nameScope87 = _scope86;
			NameScope nameScope88 = _scope87;
			NameScope nameScope89 = _scope88;
			NameScope nameScope90 = _scope89;
			NameScope nameScope91 = _scope90;
			NameScope nameScope92 = _scope91;
			NameScope nameScope93 = _scope92;
			NameScope nameScope94 = _scope93;
			NameScope nameScope95 = _scope94;
			NameScope nameScope96 = _scope95;
			NameScope nameScope97 = _scope96;
			NameScope nameScope98 = _scope97;
			NameScope nameScope99 = _scope98;
			NameScope nameScope100 = _scope99;
			NameScope nameScope101 = _scope100;
			NameScope nameScope102 = _scope101;
			NameScope nameScope103 = _scope102;
			NameScope nameScope104 = _scope103;
			NameScope nameScope105 = _scope104;
			NameScope nameScope106 = _scope105;
			NameScope nameScope107 = _scope106;
			NameScope nameScope108 = _scope107;
			NameScope nameScope109 = _scope108;
			NameScope nameScope110 = _scope109;
			NameScope nameScope111 = _scope110;
			NameScope nameScope112 = _scope111;
			NameScope nameScope113 = _scope112;
			NameScope nameScope114 = _scope113;
			NameScope nameScope115 = _scope114;
			NameScope nameScope116 = _scope115;
			NameScope nameScope117 = _scope116;
			NameScope nameScope118 = _scope117;
			NameScope nameScope119 = _scope118;
			NameScope nameScope120 = _scope119;
			NameScope nameScope121 = _scope120;
			NameScope nameScope122 = _scope121;
			NameScope nameScope123 = _scope122;
			NameScope nameScope124 = _scope123;
			NameScope nameScope125 = _scope124;
			NameScope nameScope126 = _scope125;
			NameScope nameScope127 = _scope126;
			NameScope nameScope128 = _scope127;
			NameScope nameScope129 = _scope128;
			NameScope nameScope130 = _scope129;
			NameScope nameScope131 = _scope130;
			NameScope nameScope132 = _scope131;
			NameScope nameScope133 = _scope132;
			NameScope nameScope134 = _scope133;
			NameScope nameScope135 = _scope134;
			NameScope nameScope136 = _scope135;
			NameScope nameScope137 = _scope136;
			NameScope nameScope138 = _scope137;
			NameScope nameScope139 = _scope138;
			NameScope nameScope140 = _scope139;
			NameScope nameScope141 = _scope140;
			NameScope nameScope142 = _scope141;
			NameScope nameScope143 = _scope142;
			NameScope nameScope144 = _scope143;
			NameScope nameScope145 = _scope144;
			NameScope nameScope146 = _scope145;
			NameScope nameScope147 = _scope146;
			NameScope nameScope148 = _scope147;
			NameScope nameScope149 = _scope148;
			NameScope nameScope150 = _scope149;
			NameScope nameScope151 = _scope150;
			NameScope nameScope152 = _scope151;
			NameScope nameScope153 = _scope152;
			NameScope nameScope154 = _scope153;
			NameScope nameScope155 = _scope154;
			NameScope nameScope156 = _scope155;
			NameScope nameScope157 = _scope156;
			NameScope nameScope158 = _scope157;
			NameScope nameScope159 = _scope158;
			NameScope nameScope160 = _scope159;
			NameScope nameScope161 = _scope160;
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsLabel settingsLabel = new SettingsLabel();
			NameScope nameScope162 = new NameScope();
			NameScope.SetNameScope(settingsLabel, nameScope162);
			staticResourceExtension.Key = "EmptyStringToNonameConverter";
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
			{
				Key = "EmptyStringToNonameConverter"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array, 2, length);
			array[0] = bindingExtension;
			array[1] = settingsLabel;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope162, nameScope162, nameScope162, nameScope111, nameScope97, nameScope26, nameScope }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 25)));
			object converter = staticResourceExtension3.ProvideValue(xamlServiceProvider);
			bindingExtension.Converter = (IValueConverter)converter;
			bindingExtension.Path = "Name";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("System", "clr-namespace:System;assembly=netstandard");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_52).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
			settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding);
			settingsLabel.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			bindingExtension2.Path = "Id";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("System", "clr-namespace:System;assembly=netstandard");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver2.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_52).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider3);
			settingsLabel.SetBinding(SettingsItemBase.DescriptionProperty, binding2);
			staticResourceExtension2.Key = "IsValidToIconSourceConverter";
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
			{
				Key = "IsValidToIconSourceConverter"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array2, 2, length2);
			array2[0] = bindingExtension3;
			array2[1] = settingsLabel;
			object obj2;
			xamlServiceProvider4.Add(typeFromHandle4, obj2 = new SimpleValueTargetProvider(array2, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope162, nameScope162, nameScope162, nameScope111, nameScope97, nameScope26, nameScope }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj2);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj2);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(98, 25)));
			object converter2 = staticResourceExtension4.ProvideValue(xamlServiceProvider4);
			bindingExtension3.Converter = (IValueConverter)converter2;
			bindingExtension3.Path = "IsValid";
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("System", "clr-namespace:System;assembly=netstandard");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver3.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_52).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider5);
			settingsLabel.SetBinding(SettingsItemBase.IconSourceProperty, binding3);
			settingsLabel.Tapped += root.SettingsLabel_Tapped;
			return settingsLabel;
		}
	}

	private bool _pageActive;

	private bool _stateUpdateRunning;

	private bool _stateUpdatePending;

	private int _pageGeneration;

	private volatile bool _selectingDevice;

	private bool Droid12BTWarningShowed;

	private PermissionStatus _HasGPSPermission;

	private PermissionStatus _Android12HasBluetoothPermission;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label droid12WarningLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label droidGPSWarningLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView lvDevices;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnLocationPermissions;

	public PermissionStatus HasGPSPermission
	{
		get
		{
			if (OperatingSystem.IsIOS())
			{
				return PermissionStatus.Granted;
			}
			if (OperatingSystem.IsAndroid())
			{
				if (!PlatformHelper.IsPlatformVersionNewerOrEqual(23, 0))
				{
					return PermissionStatus.Granted;
				}
				if (PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
				{
					return PermissionStatus.Granted;
				}
			}
			return _HasGPSPermission;
		}
		private set
		{
			_HasGPSPermission = value;
			OnPropertyChanged("HasGPSPermission");
			OnPropertyChanged("DisplayPermissionsButton");
		}
	}

	internal BTDeviceSelectorViewModel Model { get; private set; } = new BTDeviceSelectorViewModel();

	public PermissionStatus Android12HasBluetoothPermission
	{
		get
		{
			return _Android12HasBluetoothPermission;
		}
		set
		{
			_Android12HasBluetoothPermission = value;
			OnPropertyChanged("Android12HasBluetoothPermission");
			OnPropertyChanged("DisplayPermissionsButton");
		}
	}

	public bool DisplayPermissionsButton
	{
		get
		{
			if (Android12HasBluetoothPermission == PermissionStatus.Granted && HasGPSPermission == PermissionStatus.Granted)
			{
				return false;
			}
			return true;
		}
	}

	public BTDeviceSelectorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 16);
		InitializeComponent();
		if (OperatingSystem.IsIOS())
		{
			droidGPSWarningLabel.IsVisible = false;
		}
		BindingContext = Model;
		Appearing += BTDeviceSelectorPage_Appearing;
		NavigatedFrom += BTDeviceSelectorPage_NavigatedFrom;
	}

	private bool IsCurrent(int generation)
	{
		if (_pageActive)
		{
			return generation == _pageGeneration;
		}
		return false;
	}

	private void RequestStateUpdate()
	{
		if (_pageActive && !_selectingDevice)
		{
			if (_stateUpdateRunning)
			{
				_stateUpdatePending = true;
			}
			else
			{
				UpdateStateOnAppearingAsync();
			}
		}
	}

	private async Task UpdateStateOnAppearingAsync()
	{
		if (!_pageActive || _stateUpdateRunning)
		{
			return;
		}
		_stateUpdateRunning = true;
		int generation = _pageGeneration;
		try
		{
			if (OperatingSystem.IsAndroid() && PlatformHelper.IsPlatformVersionNewerOrEqual(31, 0))
			{
				PermissionStatus permissionStatus = await PlatformHelper.DroidService.GetBluetoothStatusAndroid12Async();
				if (!IsCurrent(generation))
				{
					return;
				}
				Android12HasBluetoothPermission = permissionStatus;
				if (permissionStatus != PermissionStatus.Granted && !Droid12BTWarningShowed)
				{
					Droid12BTWarningShowed = true;
					permissionStatus = await PlatformHelper.DroidService.RequestBluetoothPermissionAndroid12Async();
					if (!IsCurrent(generation))
					{
						return;
					}
					Android12HasBluetoothPermission = permissionStatus;
					if (permissionStatus != PermissionStatus.Granted)
					{
						await DisplayAlert(Translate.GetString("settings_DeviceSelector_Android12BluetoothPermissionMissing_Title"), Translate.GetString("settings_DeviceSelector_Android_NearbyDevicesExplanation") + "\n" + Translate.GetString("settings_DeviceSelector_Android12BluetoothPermissionMissing_Text"), "OK");
						if (!IsCurrent(generation))
						{
							return;
						}
					}
				}
			}
			else
			{
				Android12HasBluetoothPermission = PermissionStatus.Granted;
			}
			PermissionStatus hasGPSPermission = await GetLocationPermissionStatusAsync();
			if (!IsCurrent(generation))
			{
				return;
			}
			HasGPSPermission = hasGPSPermission;
			if (OperatingSystem.IsAndroid() && HasGPSPermission != PermissionStatus.Granted && !SharedSettings.Current.BluetoothLocationWarningShowed)
			{
				SharedSettings.Current.BluetoothLocationWarningShowed = true;
				await DisplayAlert(App.Instance.Title, Translate.GetString("settings_DeviceSelector_LocationRequiredForBluetooth"), "OK");
				if (!IsCurrent(generation))
				{
					return;
				}
				HasGPSPermission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
				if (!IsCurrent(generation))
				{
					return;
				}
			}
			if (IsCurrent(generation) && !Model.IsScanning && Android12HasBluetoothPermission == PermissionStatus.Granted && HasGPSPermission == PermissionStatus.Granted)
			{
				Model.DiscoverDevices.Execute(null);
			}
		}
		catch (Exception value)
		{
			LifecycleLogger.Log($"BTDeviceSelectorPage.UpdateStateOnAppearingAsync: {value}", "UpdateStateOnAppearingAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 121, writeToLog: true);
		}
		finally
		{
			_stateUpdateRunning = false;
			bool num = _pageActive && (_pageGeneration != generation || _stateUpdatePending);
			_stateUpdatePending = false;
			if (num)
			{
				RequestStateUpdate();
			}
		}
	}

	private void BTDeviceSelectorPage_NavigatedFrom(object? sender, NavigatedFromEventArgs e)
	{
		LifecycleLogger.LogFire("BTDeviceSelectorPage_NavigatedFrom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 136);
		_pageActive = false;
		_pageGeneration++;
		_stateUpdatePending = false;
		App.Instance.AppResumed -= Instance_AppResumed;
		Model.StopDiscovery();
		Model.DetachEvents();
	}

	private void Instance_AppResumed(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("Instance_AppResumed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 149);
		MainThread.BeginInvokeOnMainThread(() =>
		{
			if (_pageActive)
			{
				RequestStateUpdate();
			}
		});
	}

	private static async Task<PermissionStatus> GetLocationPermissionStatusAsync()
	{
		TaskCompletionSource<PermissionStatus> tcs = new TaskCompletionSource<PermissionStatus>(TaskCreationOptions.RunContinuationsAsynchronously);
		await PermissionHelper.CheckLocationPermissionStatus((PermissionStatus status) =>
		{
			tcs.TrySetResult(status);
		});
		return (await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(10L))) != tcs.Task) ? (await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>()) : (await tcs.Task);
	}

	private void BTDeviceSelectorPage_Appearing(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BTDeviceSelectorPage_Appearing", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 200);
		_pageActive = true;
		_pageGeneration++;
		App.Instance.AppResumed -= Instance_AppResumed;
		App.Instance.AppResumed += Instance_AppResumed;
		Model.AttachEvents();
		RequestStateUpdate();
	}

	private async void SettingsLabel_Tapped(object sender, EventArgs e)
	{
		if (_selectingDevice || !(sender is BindableObject { BindingContext: IBluetooth2Device bindingContext }))
		{
			return;
		}
		_selectingDevice = true;
		try
		{
			await SelectDevice(bindingContext);
		}
		catch (Exception value)
		{
			LifecycleLogger.Log($"BTDeviceSelectorPage.SettingsLabel_Tapped: {value}", "SettingsLabel_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 227, writeToLog: true);
		}
		finally
		{
			await Task.Delay(500);
			_selectingDevice = false;
		}
	}

	private async Task SelectDevice(IBluetooth2Device device)
	{
		LifecycleLogger.LogFire("SelectDevice", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BTDeviceSelectorPage.xaml.cs", 238);
		if (device == null || !_pageActive)
		{
			return;
		}
		int generation = _pageGeneration;
		Model.StopDiscovery();
		SharedSettings.Current.BTDeviceID = device.Id;
		SharedSettings.Current.BTDeviceName = device.Name;
		if (!device.Paired)
		{
			device.Pair();
		}
		if (WrongDeviceChecker.BAD_ELM327_NAMES.Contains(device.Name))
		{
			await DisplayAlert(Translate.GetString("settings_DeviceSelector_BadDeviceSelected_Title"), Translate.GetString("settings_DeviceSelector_BadDeviceSelected_Text"), "OK");
			if (!IsCurrent(generation))
			{
				return;
			}
		}
		bool flag = false;
		if (OperatingSystem.IsAndroid() && device.Name == aa.a())
		{
			flag = await DisplayAlert("Bluetooth / Bluetooth LE (4.0)", string.Format(Translate.GetString("settings_DeviceSelector_WhitelistDeviceWrongBluetoothTypeSelected"), device.Name), "OK", Translate.GetString("common_Cancel"));
			if (!IsCurrent(generation))
			{
				return;
			}
		}
		if (flag)
		{
			SharedSettings.Current.ConnectionType = ConnectionTypes.BluetoothLE;
		}
		if (SharedSettings.Current.AdsProductPurchased && SharedSettings.Current.WhitelistDeviceActivated)
		{
			SharedSettings.Current.AdsProductPurchased = false;
			SimpleMainPage.Instance?.UpdateMainButtons();
			LiveDataPIDModel.SetShouldHideForSelectedPids();
		}
		SharedSettings.Current.WhitelistDeviceActivated = false;
		if (IsCurrent(generation))
		{
			await AppNavigation.GoBackAsync();
		}
	}

	private void btnLocationPermissions_Clicked(object sender, EventArgs e)
	{
		PermissionHelper.OpenPermissionsSettings();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("droid12WarningLabel")]
	[MemberNotNull("droidGPSWarningLabel")]
	[MemberNotNull("lvDevices")]
	[MemberNotNull("btnLocationPermissions")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		GuidToStringConverter value = new GuidToStringConverter();
		BoolToNegativeConverter value2 = new BoolToNegativeConverter();
		EmptyStringToNonameConverter value3 = new EmptyStringToNonameConverter();
		PermissionStatus permissionStatus = PermissionStatus.Unknown;
		PermissionStatus permissionStatus2 = PermissionStatus.Denied;
		PermissionStatus permissionStatus3 = PermissionStatus.Disabled;
		PermissionStatus permissionStatus4 = PermissionStatus.Restricted;
		GPSStateNotGrantedToTrueConverter gPSStateNotGrantedToTrueConverter = new GPSStateNotGrantedToTrueConverter();
		IsValidToIconSourceConverter value4 = new IsValidToIconSourceConverter();
		RowDefinition rowDefinition = new RowDefinition();
		RowDefinition rowDefinition2 = new RowDefinition();
		RowDefinition rowDefinition3 = new RowDefinition();
		RowDefinition rowDefinition4 = new RowDefinition();
		RowDefinition rowDefinition5 = new RowDefinition();
		RowDefinition rowDefinition6 = new RowDefinition();
		DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Label label = new Label();
		ReferenceExtension referenceExtension2 = new ReferenceExtension();
		DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		DynamicResourceExtension dynamicResourceExtension3 = new DynamicResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label3 = new Label();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		ReferenceExtension referenceExtension3 = new ReferenceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		Button button2 = new Button();
		Grid grid = new Grid();
		Grid grid2 = new Grid();
		BTDeviceSelectorPage bTDeviceSelectorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(bTDeviceSelectorPage = this) ?? new NameScope());
		NameScope.SetNameScope(bTDeviceSelectorPage, nameScope);
		((INameScope)nameScope).RegisterName("me", (object)bTDeviceSelectorPage);
		if (bTDeviceSelectorPage.StyleId == null)
		{
			bTDeviceSelectorPage.StyleId = "me";
		}
		grid2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("droid12WarningLabel", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "droid12WarningLabel";
		}
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("droidGPSWarningLabel", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "droidGPSWarningLabel";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lvDevices", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "lvDevices";
		}
		label3.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		button.transientNamescope = nameScope;
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnLocationPermissions", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnLocationPermissions";
		}
		me = bTDeviceSelectorPage;
		droid12WarningLabel = label;
		droidGPSWarningLabel = label2;
		lvDevices = collectionView;
		btnLocationPermissions = button2;
		translateExtension.Text = "settings_DeviceSelector";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		bTDeviceSelectorPage.SetBinding(Page.TitleProperty, binding);
		bTDeviceSelectorPage.Resources.Add("GuidToStringConverter", value);
		bTDeviceSelectorPage.Resources.Add("BoolToNegativeConverter", value2);
		bTDeviceSelectorPage.Resources.Add("EmptyStringToNonameConverter", value3);
		gPSStateNotGrantedToTrueConverter.TrueValues.Add(permissionStatus);
		gPSStateNotGrantedToTrueConverter.TrueValues.Add(permissionStatus2);
		gPSStateNotGrantedToTrueConverter.TrueValues.Add(permissionStatus3);
		gPSStateNotGrantedToTrueConverter.TrueValues.Add(permissionStatus4);
		ICommunityToolkitValueConverter value5 = ((IMarkupExtension<ICommunityToolkitValueConverter>)gPSStateNotGrantedToTrueConverter).ProvideValue((IServiceProvider)null);
		bTDeviceSelectorPage.Resources.Add("GPSStateNotGrantedToTrueConverter", value5);
		bTDeviceSelectorPage.Resources.Add("IsValidToIconSourceConverter", value4);
		rowDefinition.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition);
		rowDefinition2.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition2);
		rowDefinition3.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition3);
		rowDefinition4.SetValue(RowDefinition.HeightProperty, GridLength.Star);
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition4);
		rowDefinition5.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition5);
		rowDefinition6.SetValue(RowDefinition.HeightProperty, GridLength.Auto);
		((DefinitionCollection<RowDefinition>)grid2.GetValue(Grid.RowDefinitionsProperty)).Add(rowDefinition6);
		label.SetValue(Grid.RowProperty, 3);
		dynamicResourceExtension.Key = "NormalFontSize";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 13)));
		DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		((IDynamicResourceHandler)label).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = label;
		array[1] = grid2;
		array[2] = bTDeviceSelectorPage;
		object obj;
		xamlServiceProvider2.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 13)));
		object obj2 = staticResourceExtension14.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "LightError";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = appThemeBindingExtension;
		array2[1] = label;
		array2[2] = grid2;
		array2[3] = bTDeviceSelectorPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 13)));
		object light = staticResourceExtension15.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		staticResourceExtension3.Key = "DarkError";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = appThemeBindingExtension;
		array3[1] = label;
		array3[2] = grid2;
		array3[3] = bTDeviceSelectorPage;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 13)));
		object dark = staticResourceExtension16.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		label.SetBinding(Label.TextColorProperty, binding2);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		span.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		translateExtension2.Text = "settings_DeviceSelector_Android12BluetoothPermissionMissing_Title";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding3);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, "\n");
		formattedString.Spans.Add(span2);
		span3.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		translateExtension3.Text = "settings_DeviceSelector_Android12BluetoothPermissionMissing_Text";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		span3.SetBinding(Span.TextProperty, binding4);
		formattedString.Spans.Add(span3);
		label.SetValue(Label.FormattedTextProperty, formattedString);
		staticResourceExtension4.Key = "GPSStateNotGrantedToTrueConverter";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "GPSStateNotGrantedToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = bindingExtension;
		array4[1] = label;
		array4[2] = grid2;
		array4[3] = bTDeviceSelectorPage;
		object obj5;
		xamlServiceProvider6.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 21)));
		object converter = staticResourceExtension17.ProvideValue(xamlServiceProvider6);
		bindingExtension.Converter = (IValueConverter)converter;
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "Android12HasBluetoothPermission";
		referenceExtension.Name = "me";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = bindingExtension;
		array5[1] = label;
		array5[2] = grid2;
		array5[3] = bTDeviceSelectorPage;
		object obj6;
		xamlServiceProvider7.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj6);
		object source = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
		bindingExtension.Source = source;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider8.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label.SetBinding(VisualElement.IsVisibleProperty, binding5);
		grid2.Children.Add(label);
		label2.SetValue(Grid.RowProperty, 2);
		referenceExtension2.Name = "me";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = label2;
		array6[1] = grid2;
		array6[2] = bTDeviceSelectorPage;
		object obj7;
		xamlServiceProvider9.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array6, BindableObject.BindingContextProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj7);
		object obj8 = ((IMarkupExtension)referenceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
		label2.SetValue(BindableObject.BindingContextProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		dynamicResourceExtension2.Key = "NormalFontSize";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 13)));
		DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider10);
		((IDynamicResourceHandler)label2).SetDynamicResource(Label.FontSizeProperty, dynamicResource2.Key);
		label2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		bindingExtension2.Mode = BindingMode.OneWay;
		staticResourceExtension5.Key = "GPSStateNotGrantedToTrueConverter";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "GPSStateNotGrantedToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = bindingExtension2;
		array7[1] = label2;
		array7[2] = grid2;
		array7[3] = bTDeviceSelectorPage;
		object obj9;
		xamlServiceProvider11.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(79, 13)));
		object converter2 = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
		bindingExtension2.Converter = (IValueConverter)converter2;
		bindingExtension2.Path = "HasGPSPermission";
		bindingExtension2.TypedBinding = new TypedBinding<BTDeviceSelectorPage, PermissionStatus>((BTDeviceSelectorPage P_0) => (P_0 != null) ? (P_0.HasGPSPermission, true) : default((PermissionStatus, bool)), null, new Tuple<Func<BTDeviceSelectorPage, object>, string>[1]
		{
			new Tuple<Func<BTDeviceSelectorPage, object>, string>((BTDeviceSelectorPage P_0) => P_0, "HasGPSPermission")
		});
		bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
		bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
		bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
		bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
		bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
		bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
		bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
		bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
		BindingBase typedBinding = bindingExtension2.TypedBinding;
		label2.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		staticResourceExtension6.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = label2;
		array8[1] = grid2;
		array8[2] = bTDeviceSelectorPage;
		object obj10;
		xamlServiceProvider12.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(80, 13)));
		object obj11 = staticResourceExtension19.ProvideValue(xamlServiceProvider12);
		label2.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		translateExtension4.Text = "settings_DeviceSelector_LocationRequiredForBluetooth";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding6);
		staticResourceExtension7.Key = "LightError";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = appThemeBindingExtension2;
		array9[1] = label2;
		array9[2] = grid2;
		array9[3] = bTDeviceSelectorPage;
		object obj12;
		xamlServiceProvider13.Add(typeFromHandle10, obj12 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 13)));
		object light2 = staticResourceExtension20.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension2.Light = light2;
		staticResourceExtension8.Key = "DarkError";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 4];
		array10[0] = appThemeBindingExtension2;
		array10[1] = label2;
		array10[2] = grid2;
		array10[3] = bTDeviceSelectorPage;
		object obj13;
		xamlServiceProvider14.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 13)));
		object dark2 = staticResourceExtension21.ProvideValue(xamlServiceProvider14);
		appThemeBindingExtension2.Dark = dark2;
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 13)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label2.SetBinding(Label.TextColorProperty, binding7);
		grid2.Children.Add(label2);
		collectionView.SetValue(Grid.RowProperty, 3);
		bindingExtension3.Mode = BindingMode.OneWay;
		staticResourceExtension9.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = bindingExtension3;
		array11[1] = collectionView;
		array11[2] = grid2;
		array11[3] = bTDeviceSelectorPage;
		object obj14;
		xamlServiceProvider16.Add(typeFromHandle12, obj14 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 13)));
		object converter3 = staticResourceExtension22.ProvideValue(xamlServiceProvider16);
		bindingExtension3.Converter = (IValueConverter)converter3;
		bindingExtension3.Path = "IsPairing";
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider17.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver2, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider17);
		collectionView.SetBinding(VisualElement.IsEnabledProperty, binding8);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "IsBluetoothOn";
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver3.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider18.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver3, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider18);
		collectionView.SetBinding(VisualElement.IsVisibleProperty, binding9);
		bindingExtension5.Path = "DeviceList";
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver4.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver4.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider19.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver4, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider19);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding10);
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		NameScope _scope70 = nameScope;
		NameScope _scope71 = nameScope;
		NameScope _scope72 = nameScope;
		NameScope _scope73 = nameScope;
		NameScope _scope74 = nameScope;
		NameScope _scope75 = nameScope;
		NameScope _scope76 = nameScope;
		NameScope _scope77 = nameScope;
		NameScope _scope78 = nameScope;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		NameScope _scope82 = nameScope;
		NameScope _scope83 = nameScope;
		NameScope _scope84 = nameScope;
		NameScope _scope85 = nameScope;
		NameScope _scope86 = nameScope;
		NameScope _scope87 = nameScope;
		NameScope _scope88 = nameScope;
		NameScope _scope89 = nameScope;
		NameScope _scope90 = nameScope;
		NameScope _scope91 = nameScope;
		NameScope _scope92 = nameScope;
		NameScope _scope93 = nameScope;
		NameScope _scope94 = nameScope;
		NameScope _scope95 = nameScope;
		NameScope _scope96 = nameScope;
		NameScope _scope97 = nameScope;
		NameScope _scope98 = nameScope;
		NameScope _scope99 = nameScope;
		NameScope _scope100 = nameScope;
		NameScope _scope101 = nameScope;
		NameScope _scope102 = nameScope;
		NameScope _scope103 = nameScope;
		NameScope _scope104 = nameScope;
		NameScope _scope105 = nameScope;
		NameScope _scope106 = nameScope;
		NameScope _scope107 = nameScope;
		NameScope _scope108 = nameScope;
		NameScope _scope109 = nameScope;
		NameScope _scope110 = nameScope;
		NameScope _scope111 = nameScope;
		NameScope _scope112 = nameScope;
		NameScope _scope113 = nameScope;
		NameScope _scope114 = nameScope;
		NameScope _scope115 = nameScope;
		NameScope _scope116 = nameScope;
		NameScope _scope117 = nameScope;
		NameScope _scope118 = nameScope;
		NameScope _scope119 = nameScope;
		NameScope _scope120 = nameScope;
		NameScope _scope121 = nameScope;
		NameScope _scope122 = nameScope;
		NameScope _scope123 = nameScope;
		NameScope _scope124 = nameScope;
		NameScope _scope125 = nameScope;
		NameScope _scope126 = nameScope;
		NameScope _scope127 = nameScope;
		NameScope _scope128 = nameScope;
		NameScope _scope129 = nameScope;
		NameScope _scope130 = nameScope;
		NameScope _scope131 = nameScope;
		NameScope _scope132 = nameScope;
		NameScope _scope133 = nameScope;
		NameScope _scope134 = nameScope;
		NameScope _scope135 = nameScope;
		NameScope _scope136 = nameScope;
		NameScope _scope137 = nameScope;
		NameScope _scope138 = nameScope;
		NameScope _scope139 = nameScope;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		NameScope _scope143 = nameScope;
		NameScope _scope144 = nameScope;
		NameScope _scope145 = nameScope;
		NameScope _scope146 = nameScope;
		NameScope _scope147 = nameScope;
		NameScope _scope148 = nameScope;
		NameScope _scope149 = nameScope;
		NameScope _scope150 = nameScope;
		NameScope _scope151 = nameScope;
		NameScope _scope152 = nameScope;
		NameScope _scope153 = nameScope;
		NameScope _scope154 = nameScope;
		NameScope _scope155 = nameScope;
		NameScope _scope156 = nameScope;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope;
		object[] array12 = new object[0 + 4];
		array12[0] = dataTemplate;
		array12[1] = collectionView;
		array12[2] = grid2;
		array12[3] = bTDeviceSelectorPage;
		object[] parentValues = array12;
		BTDeviceSelectorPage root = bTDeviceSelectorPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			NameScope nameScope53 = _scope51;
			NameScope nameScope54 = _scope52;
			NameScope nameScope55 = _scope53;
			NameScope nameScope56 = _scope54;
			NameScope nameScope57 = _scope55;
			NameScope nameScope58 = _scope56;
			NameScope nameScope59 = _scope57;
			NameScope nameScope60 = _scope58;
			NameScope nameScope61 = _scope59;
			NameScope nameScope62 = _scope60;
			NameScope nameScope63 = _scope61;
			NameScope nameScope64 = _scope62;
			NameScope nameScope65 = _scope63;
			NameScope nameScope66 = _scope64;
			NameScope nameScope67 = _scope65;
			NameScope nameScope68 = _scope66;
			NameScope nameScope69 = _scope67;
			NameScope nameScope70 = _scope68;
			NameScope nameScope71 = _scope69;
			NameScope nameScope72 = _scope70;
			NameScope nameScope73 = _scope71;
			NameScope nameScope74 = _scope72;
			NameScope nameScope75 = _scope73;
			NameScope nameScope76 = _scope74;
			NameScope nameScope77 = _scope75;
			NameScope nameScope78 = _scope76;
			NameScope nameScope79 = _scope77;
			NameScope nameScope80 = _scope78;
			NameScope nameScope81 = _scope79;
			NameScope nameScope82 = _scope80;
			NameScope nameScope83 = _scope81;
			NameScope nameScope84 = _scope82;
			NameScope nameScope85 = _scope83;
			NameScope nameScope86 = _scope84;
			NameScope nameScope87 = _scope85;
			NameScope nameScope88 = _scope86;
			NameScope nameScope89 = _scope87;
			NameScope nameScope90 = _scope88;
			NameScope nameScope91 = _scope89;
			NameScope nameScope92 = _scope90;
			NameScope nameScope93 = _scope91;
			NameScope nameScope94 = _scope92;
			NameScope nameScope95 = _scope93;
			NameScope nameScope96 = _scope94;
			NameScope nameScope97 = _scope95;
			NameScope nameScope98 = _scope96;
			NameScope nameScope99 = _scope97;
			NameScope nameScope100 = _scope98;
			NameScope nameScope101 = _scope99;
			NameScope nameScope102 = _scope100;
			NameScope nameScope103 = _scope101;
			NameScope nameScope104 = _scope102;
			NameScope nameScope105 = _scope103;
			NameScope nameScope106 = _scope104;
			NameScope nameScope107 = _scope105;
			NameScope nameScope108 = _scope106;
			NameScope nameScope109 = _scope107;
			NameScope nameScope110 = _scope108;
			NameScope nameScope111 = _scope109;
			NameScope nameScope112 = _scope110;
			NameScope nameScope113 = _scope111;
			NameScope nameScope114 = _scope112;
			NameScope nameScope115 = _scope113;
			NameScope nameScope116 = _scope114;
			NameScope nameScope117 = _scope115;
			NameScope nameScope118 = _scope116;
			NameScope nameScope119 = _scope117;
			NameScope nameScope120 = _scope118;
			NameScope nameScope121 = _scope119;
			NameScope nameScope122 = _scope120;
			NameScope nameScope123 = _scope121;
			NameScope nameScope124 = _scope122;
			NameScope nameScope125 = _scope123;
			NameScope nameScope126 = _scope124;
			NameScope nameScope127 = _scope125;
			NameScope nameScope128 = _scope126;
			NameScope nameScope129 = _scope127;
			NameScope nameScope130 = _scope128;
			NameScope nameScope131 = _scope129;
			NameScope nameScope132 = _scope130;
			NameScope nameScope133 = _scope131;
			NameScope nameScope134 = _scope132;
			NameScope nameScope135 = _scope133;
			NameScope nameScope136 = _scope134;
			NameScope nameScope137 = _scope135;
			NameScope nameScope138 = _scope136;
			NameScope nameScope139 = _scope137;
			NameScope nameScope140 = _scope138;
			NameScope nameScope141 = _scope139;
			NameScope nameScope142 = _scope140;
			NameScope nameScope143 = _scope141;
			NameScope nameScope144 = _scope142;
			NameScope nameScope145 = _scope143;
			NameScope nameScope146 = _scope144;
			NameScope nameScope147 = _scope145;
			NameScope nameScope148 = _scope146;
			NameScope nameScope149 = _scope147;
			NameScope nameScope150 = _scope148;
			NameScope nameScope151 = _scope149;
			NameScope nameScope152 = _scope150;
			NameScope nameScope153 = _scope151;
			NameScope nameScope154 = _scope152;
			NameScope nameScope155 = _scope153;
			NameScope nameScope156 = _scope154;
			NameScope nameScope157 = _scope155;
			NameScope nameScope158 = _scope156;
			NameScope nameScope159 = _scope157;
			NameScope nameScope160 = _scope158;
			NameScope nameScope161 = _scope159;
			NameScope nameScope162 = _scope160;
			StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
			BindingExtension bindingExtension10 = new BindingExtension();
			BindingExtension bindingExtension11 = new BindingExtension();
			StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
			BindingExtension bindingExtension12 = new BindingExtension();
			SettingsLabel settingsLabel = new SettingsLabel();
			NameScope nameScope163 = new NameScope();
			NameScope.SetNameScope(settingsLabel, nameScope163);
			staticResourceExtension27.Key = "EmptyStringToNonameConverter";
			StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
			{
				Key = "EmptyStringToNonameConverter"
			};
			XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
			Type? typeFromHandle25 = typeof(IProvideValueTarget);
			int length;
			object[] array18 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array18, 2, length);
			array18[0] = bindingExtension10;
			array18[1] = settingsLabel;
			object obj22;
			xamlServiceProvider30.Add(typeFromHandle25, obj22 = new SimpleValueTargetProvider(array18, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope163, nameScope163, nameScope163, nameScope112, nameScope98, nameScope27, nameScope2 }, root));
			xamlServiceProvider30.Add(typeof(IReferenceProvider), obj22);
			xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj22);
			xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 25)));
			object converter6 = staticResourceExtension29.ProvideValue(xamlServiceProvider30);
			bindingExtension10.Converter = (IValueConverter)converter6;
			bindingExtension10.Path = "Name";
			XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
			Type? typeFromHandle26 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
			xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver9.Add("System", "clr-namespace:System;assembly=netstandard");
			xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver9.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver9.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver9.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xamlServiceProvider31.Add(typeFromHandle26, new XamlTypeResolver(xmlNamespaceResolver9, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_52).Assembly));
			BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider31);
			settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding18);
			settingsLabel.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			bindingExtension11.Path = "Id";
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle27 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
			xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver10.Add("System", "clr-namespace:System;assembly=netstandard");
			xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver10.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver10.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xamlServiceProvider32.Add(typeFromHandle27, new XamlTypeResolver(xmlNamespaceResolver10, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_52).Assembly));
			BindingBase binding19 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider32);
			settingsLabel.SetBinding(SettingsItemBase.DescriptionProperty, binding19);
			staticResourceExtension28.Key = "IsValidToIconSourceConverter";
			StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
			{
				Key = "IsValidToIconSourceConverter"
			};
			XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
			Type? typeFromHandle28 = typeof(IProvideValueTarget);
			int length2;
			object[] array19 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array19, 2, length2);
			array19[0] = bindingExtension12;
			array19[1] = settingsLabel;
			object obj23;
			xamlServiceProvider33.Add(typeFromHandle28, obj23 = new SimpleValueTargetProvider(array19, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope163, nameScope163, nameScope163, nameScope112, nameScope98, nameScope27, nameScope2 }, root));
			xamlServiceProvider33.Add(typeof(IReferenceProvider), obj23);
			xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj23);
			xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(98, 25)));
			object converter7 = staticResourceExtension30.ProvideValue(xamlServiceProvider33);
			bindingExtension12.Converter = (IValueConverter)converter7;
			bindingExtension12.Path = "IsValid";
			XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
			Type? typeFromHandle29 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver11 = new XmlNamespaceResolver();
			xmlNamespaceResolver11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver11.Add("System", "clr-namespace:System;assembly=netstandard");
			xmlNamespaceResolver11.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver11.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver11.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver11.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver11.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver11.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver11.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver11.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xmlNamespaceResolver11.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
			xamlServiceProvider34.Add(typeFromHandle29, new XamlTypeResolver(xmlNamespaceResolver11, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_52).Assembly));
			BindingBase binding20 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider34);
			settingsLabel.SetBinding(SettingsItemBase.IconSourceProperty, binding20);
			settingsLabel.Tapped += root.SettingsLabel_Tapped;
			return settingsLabel;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid2.Children.Add(collectionView);
		label3.SetValue(Grid.RowProperty, 3);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		dynamicResourceExtension3.Key = "HeaderFontSize";
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 13)));
		DynamicResource dynamicResource3 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider20);
		((IDynamicResourceHandler)label3).SetDynamicResource(Label.FontSizeProperty, dynamicResource3.Key);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		bindingExtension6.Mode = BindingMode.OneWay;
		staticResourceExtension10.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 4];
		array13[0] = bindingExtension6;
		array13[1] = label3;
		array13[2] = grid2;
		array13[3] = bTDeviceSelectorPage;
		object obj15;
		xamlServiceProvider21.Add(typeFromHandle16, obj15 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(109, 13)));
		object converter4 = staticResourceExtension23.ProvideValue(xamlServiceProvider21);
		bindingExtension6.Converter = (IValueConverter)converter4;
		bindingExtension6.Path = "IsBluetoothOn";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver5.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver5.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider22.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver5, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider22);
		label3.SetBinding(VisualElement.IsVisibleProperty, binding11);
		translateExtension5.Text = "settings_DeviceSelector_TurnOnBluetooth";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding12);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		label3.SetValue(Label.VerticalTextAlignmentProperty, TextAlignment.Center);
		grid2.Children.Add(label3);
		grid.SetValue(Grid.RowProperty, 4);
		grid.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		grid.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		button.SetValue(Grid.ColumnProperty, 0);
		bindingExtension7.Path = "DiscoverDevices";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver6.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver6.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider23.Add(typeFromHandle18, new XamlTypeResolver(xmlNamespaceResolver6, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider23);
		button.SetBinding(Button.CommandProperty, binding13);
		button.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		bindingExtension8.Mode = BindingMode.OneWay;
		staticResourceExtension11.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = bindingExtension8;
		array14[1] = button;
		array14[2] = grid;
		array14[3] = grid2;
		array14[4] = bTDeviceSelectorPage;
		object obj16;
		xamlServiceProvider24.Add(typeFromHandle19, obj16 = new SimpleValueTargetProvider(array14, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 17)));
		object converter5 = staticResourceExtension24.ProvideValue(xamlServiceProvider24);
		bindingExtension8.Converter = (IValueConverter)converter5;
		bindingExtension8.Path = "IsPairing";
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver7.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver7.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider25.Add(typeFromHandle20, new XamlTypeResolver(xmlNamespaceResolver7, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider25);
		button.SetBinding(VisualElement.IsEnabledProperty, binding14);
		staticResourceExtension12.Key = "ConnectButtonStyle";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "ConnectButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 4];
		array15[0] = button;
		array15[1] = grid;
		array15[2] = grid2;
		array15[3] = bTDeviceSelectorPage;
		object obj17;
		xamlServiceProvider26.Add(typeFromHandle21, obj17 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 17)));
		object obj18 = staticResourceExtension25.ProvideValue(xamlServiceProvider26);
		button.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension6.Text = "common_Refresh";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		button.SetBinding(Button.TextProperty, binding15);
		grid.Children.Add(button);
		button2.SetValue(Grid.ColumnProperty, 1);
		button2.Clicked += bTDeviceSelectorPage.btnLocationPermissions_Clicked;
		button2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		staticResourceExtension13.Key = "DemoButtonStyle";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "DemoButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 4];
		array16[0] = button2;
		array16[1] = grid;
		array16[2] = grid2;
		array16[3] = bTDeviceSelectorPage;
		object obj19;
		xamlServiceProvider27.Add(typeFromHandle22, obj19 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(131, 17)));
		object obj20 = staticResourceExtension26.ProvideValue(xamlServiceProvider27);
		button2.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		translateExtension7.Text = "common_AppPermissions";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		button2.SetBinding(Button.TextProperty, binding16);
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "DisplayPermissionsButton";
		referenceExtension3.Name = "me";
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 5];
		array17[0] = bindingExtension9;
		array17[1] = button2;
		array17[2] = grid;
		array17[3] = grid2;
		array17[4] = bTDeviceSelectorPage;
		object obj21;
		xamlServiceProvider28.Add(typeFromHandle23, obj21 = new SimpleValueTargetProvider(array17, typeof(BindingExtension).GetRuntimeProperty("Source"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, bTDeviceSelectorPage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj21);
		object source2 = ((IMarkupExtension)referenceExtension3).ProvideValue((IServiceProvider)xamlServiceProvider28);
		bindingExtension9.Source = source2;
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver8.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver8.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver8.Add("xess", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xamlServiceProvider29.Add(typeFromHandle24, new XamlTypeResolver(xmlNamespaceResolver8, typeof(BTDeviceSelectorPage).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider29);
		button2.SetBinding(VisualElement.IsVisibleProperty, binding17);
		grid.Children.Add(button2);
		grid2.Children.Add(grid);
		bTDeviceSelectorPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
