using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsConnectionInit.xaml")]
public class SettingsConnectionInit : ContentPage
{
	private volatile bool wasLoaded;

	private volatile bool loadStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	public SettingsConnectionInit()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnectionInit.xaml.cs", 9);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsAdapter_btnEcuInit");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnectionInit.xaml.cs", 28);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid value = new ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid();
		ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid value2 = new ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid();
		ConnectionTypeToBTLEVisibleBoolConverter value3 = new ConnectionTypeToBTLEVisibleBoolConverter();
		BoolToNegativeConverter boolToNegativeConverter = new BoolToNegativeConverter();
		Type typeFromHandle = typeof(OBDonUDSModes);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		OBDonUDSModes oBDonUDSModes = OBDonUDSModes.Disable;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		OBDonUDSModes oBDonUDSModes2 = OBDonUDSModes.TryAddOrReplace;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping2 = new EnumMapping();
		OBDonUDSModes oBDonUDSModes3 = OBDonUDSModes.PreferOBDonUDS;
		TranslateExtension translateExtension4 = new TranslateExtension();
		EnumMapping enumMapping3 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		bool flag = true;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		bool flag2 = false;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		List<string> protocols = StaticLists.Protocols;
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		List<string> adaptiveTimingsList = StaticLists.AdaptiveTimingsList;
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		List<string> aTSTList = StaticLists.ATSTList;
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsLongPicker settingsLongPicker2 = new SettingsLongPicker();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension13 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsLongTextEditor settingsLongTextEditor = new SettingsLongTextEditor();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry2 = new SettingsShortTextEntry();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry3 = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension17 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension18 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry4 = new SettingsShortTextEntry();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsConnectionInit settingsConnectionInit;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsConnectionInit = this) ?? new NameScope());
		NameScope.SetNameScope(settingsConnectionInit, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsConnectionInit);
		if (settingsConnectionInit.StyleId == null)
		{
			settingsConnectionInit.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsLongPicker.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsLongPicker2.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsLongTextEditor.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		settingsShortTextEntry2.transientNamescope = nameScope;
		settingsShortTextEntry3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsShortTextEntry4.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		page = settingsConnectionInit;
		translateExtension.Text = "settingsAdapter_btnEcuInit";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsConnectionInit.SetBinding(Page.TitleProperty, binding);
		settingsConnectionInit.SetValue(BindableObject.BindingContextProperty, current);
		settingsConnectionInit.Resources.Add("ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid", value);
		settingsConnectionInit.Resources.Add("ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid", value2);
		settingsConnectionInit.Resources.Add("ConnectionTypeToBTLEVisibleBoolConverter", value3);
		settingsConnectionInit.Resources.Add("BoolToNegativeConverter", boolToNegativeConverter);
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = settingsConnectionInit;
		object obj;
		xamlServiceProvider.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, settingsConnectionInit));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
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
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsConnectionInit).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 10)));
		IEnumerable value4 = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		settingsConnectionInit.Resources.Add("OBDonUDSModesValues", value4);
		enumMapping.SetValue(EnumMapping.FromProperty, oBDonUDSModes);
		translateExtension2.Text = "common_OFF";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, oBDonUDSModes2);
		translateExtension3.Text = "settingsEcuInit_OBDonUDS_TryAddOrReplace";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping2.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, oBDonUDSModes3);
		translateExtension4.Text = "settingsEcuInit_OBDonUDS_PreferOBDonUDS";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		enumMapping3.SetBinding(EnumMapping.ToProperty, binding4);
		enumMappingConverter.Mappings.Add(enumMapping3);
		settingsConnectionInit.Resources.Add("OBDonUDSModesConverter", enumMappingConverter);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = verticalStackLayout;
		array2[1] = scrollView;
		array2[2] = settingsConnectionInit;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle4, obj2 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsConnectionInit));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 30)));
		object obj3 = staticResourceExtension13.ProvideValue(xamlServiceProvider2);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? obj3 : obj3);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = label;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = settingsConnectionInit;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle5, obj4 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionInit));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 20)));
		object obj5 = staticResourceExtension14.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? obj5 : obj5);
		translateExtension5.Text = "settingsEcuInit_InitMode";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout.Children.Add(label);
		translateExtension6.Text = "settingsEcuInit_InitMode_Default";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "UseDefaultInit";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseDefaultInit = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, flag);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension7.Text = "settingsEcuInit_InitMode_Custom";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "UseDefaultInit";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseDefaultInit = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, flag2);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension8.Text = "settingsEcuInit_ECUProtocol";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding8);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "UseDefaultInit";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsLongPicker.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		settingsLongPicker.SetValue(SettingsLongPicker.ItemsSourceProperty, protocols);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "ProtocolNumber";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ProtocolNumber, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ProtocolNumber = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ProtocolNumber")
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
		settingsLongPicker.SetBinding(SettingsLongPicker.SelectedIndexProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsLongPicker);
		translateExtension9.Text = "settingsEcuInit_ForceOnlyOneProtocol";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "UseDefaultInit";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		staticResourceExtension3.Key = "BoolToNegativeConverter";
		bindingExtension6.Converter = boolToNegativeConverter;
		bindingExtension6.Path = "ForceOnlyOneProtocol";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ForceOnlyOneProtocol, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ForceOnlyOneProtocol = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ForceOnlyOneProtocol")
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
		translateExtension10.Text = "settingsEcuInit_AdaptiveTimings";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Path = "UseDefaultInit";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsPicker.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, adaptiveTimingsList);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "AdaptiveTimings";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.AdaptiveTimings, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AdaptiveTimings = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AdaptiveTimings")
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
		settingsPicker.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension11.Text = "settingsEcuInit_ATST";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsLongPicker2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding11);
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "UseDefaultInit";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsLongPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		settingsLongPicker2.SetValue(SettingsLongPicker.ItemsSourceProperty, aTSTList);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "ATSTIdx";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ATSTIdx, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ATSTIdx = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ATSTIdx")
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
		settingsLongPicker2.SetBinding(SettingsLongPicker.SelectedIndexProperty, typedBinding10);
		verticalStackLayout.Children.Add(settingsLongPicker2);
		translateExtension12.Text = "settingsEcuInit_DecodePositiveResponse";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension11.Mode = BindingMode.OneWay;
		staticResourceExtension4.Key = "BoolToNegativeConverter";
		bindingExtension11.Converter = boolToNegativeConverter;
		bindingExtension11.Path = "UseDefaultInit";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		staticResourceExtension5.Key = "BoolToNegativeConverter";
		bindingExtension12.Converter = boolToNegativeConverter;
		bindingExtension12.Path = "CheckOnlyPositiveResponseMarker";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.CheckOnlyPositiveResponseMarker, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CheckOnlyPositiveResponseMarker = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CheckOnlyPositiveResponseMarker")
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
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension13.Text = "settingsEcuInit_CustomInitString";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsLongTextEditor.SetBinding(SettingsVerticalItemBase.TitleProperty, binding13);
		bindingExtension13.Mode = BindingMode.OneWay;
		staticResourceExtension6.Key = "BoolToNegativeConverter";
		bindingExtension13.Converter = boolToNegativeConverter;
		bindingExtension13.Path = "UseDefaultInit";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsLongTextEditor.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "CustomInitString";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.CustomInitString, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomInitString = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CustomInitString")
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
		settingsLongTextEditor.SetBinding(SettingsLongTextEditor.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsLongTextEditor);
		translateExtension14.Text = "settingsEcuInit_CustomHeader";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding14);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "DefaultFunctionalHeader";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.DefaultFunctionalHeader, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DefaultFunctionalHeader = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DefaultFunctionalHeader")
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
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding15);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		translateExtension15.Text = "settingsEcuInit_CustomPingPID";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding15);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "DetectECUConnectionPID";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.DetectECUConnectionPID, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DetectECUConnectionPID = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DetectECUConnectionPID")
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
		settingsShortTextEntry2.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding16);
		verticalStackLayout.Children.Add(settingsShortTextEntry2);
		translateExtension16.Text = "settingsEcuInit_TesterPresentPID";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding16);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "TesterPresentCommand";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.TesterPresentCommand, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TesterPresentCommand = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "TesterPresentCommand")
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
		settingsShortTextEntry3.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding17);
		verticalStackLayout.Children.Add(settingsShortTextEntry3);
		staticResourceExtension7.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label2;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = settingsConnectionInit;
		object obj6;
		xamlServiceProvider4.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionInit));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 20)));
		object obj7 = staticResourceExtension15.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
		label2.SetValue(Label.TextProperty, "OBDII");
		verticalStackLayout.Children.Add(label2);
		translateExtension17.Text = "settingsEcuInit_UseOBD2";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension18.Mode = BindingMode.OneWay;
		staticResourceExtension8.Key = "BoolToNegativeConverter";
		bindingExtension18.Converter = boolToNegativeConverter;
		bindingExtension18.Path = "UseDefaultInit";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseDefaultInit, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseDefaultInit")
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
		settingsCheckBox3.SetBinding(VisualElement.IsVisibleProperty, typedBinding18);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "UseOBD2";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseOBD2, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseOBD2 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseOBD2")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding19);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension18.Text = "settingsEcuInit_OBDonUDS";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding18);
		staticResourceExtension9.Key = "OBDonUDSModesConverter";
		settingsPicker2.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension10.Key = "OBDonUDSModesValues";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value4);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "OBDonUDS";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, OBDonUDSModes>((SharedSettings P_0) => (P_0 != null) ? (P_0.OBDonUDS, true) : default((OBDonUDSModes, bool)), (SharedSettings P_0, OBDonUDSModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.OBDonUDS = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "OBDonUDS")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding20);
		verticalStackLayout.Children.Add(settingsPicker2);
		translateExtension19.Text = "settingsEcuInit_PerformSensorsScanByTesting";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension21.Mode = BindingMode.OneWay;
		bindingExtension21.Path = "ShowExperimental";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsCheckBox4.SetBinding(VisualElement.IsVisibleProperty, typedBinding21);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "PerformSensorsScanByTesting";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.PerformSensorsScanByTesting, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PerformSensorsScanByTesting = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "PerformSensorsScanByTesting")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding22);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		translateExtension20.Text = "settingsEcuInit_RequestECUInfo";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "RequestECUInfo";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.RequestECUInfo, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.RequestECUInfo = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "RequestECUInfo")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding23);
		verticalStackLayout.Children.Add(settingsCheckBox5);
		translateExtension21.Text = "settingsEcuInit_Mode01Prefix";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding21);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "Mode01Prefix";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.Mode01Prefix, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Mode01Prefix = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Mode01Prefix")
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
		settingsShortTextEntry4.SetBinding(SettingsShortTextEntry.ValueProperty, typedBinding24);
		verticalStackLayout.Children.Add(settingsShortTextEntry4);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(103, 17)));
		object obj8 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(bool)obj8) : obj8);
		staticResourceExtension11.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = appThemeBindingExtension;
		array5[1] = boxView;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = settingsConnectionInit;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionInit));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 17)));
		object light = staticResourceExtension16.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Light = light;
		staticResourceExtension12.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension;
		array6[1] = boxView;
		array6[2] = verticalStackLayout;
		array6[3] = scrollView;
		array6[4] = settingsConnectionInit;
		object obj10;
		xamlServiceProvider7.Add(typeFromHandle8, obj10 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionInit));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 17)));
		object dark = staticResourceExtension17.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 17)));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		boxView.SetBinding(BoxView.ColorProperty, binding22);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsConnectionInit.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
