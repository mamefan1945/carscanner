using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.SpeedTest;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\SpeedTestAdderControl.xaml")]
public class SpeedTestAdderControl : ContentView
{
	private ProxySpeedTest ProxyTest = new ProxySpeedTest
	{
		TestType = SpeedTestTypes.AcclerationTest,
		StartSpeed = 0.0,
		EndSpeed = 100.0
	};

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnOK;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnCancel;

	public SpeedTestAdderControl()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestAdderControl.xaml.cs", 10);
		InitializeComponent();
		BindingContext = ProxyTest;
	}

	private void btnOK_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOK_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestAdderControl.xaml.cs", 19);
		if ((ProxyTest.TestType == SpeedTestTypes.BrakeDistanceTest || ProxyTest.TestType == SpeedTestTypes.BrakeTimeTest) && ProxyTest.StartSpeed < ProxyTest.EndSpeed)
		{
			double startSpeed = ProxyTest.StartSpeed;
			ProxyTest.StartSpeed = ProxyTest.EndSpeed;
			ProxyTest.EndSpeed = startSpeed;
		}
		ISpeedTest speedTest = ProxySpeedTest.GetSpeedTest(ProxyTest);
		SpeedTestViewModel.Instance.TestCollection.Add(speedTest);
		SpeedTestViewModel.Instance.SaveToFile();
		App.GetCurrentPage()?.ClosePopupAsync();
	}

	private void btnCancel_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCancel_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\SpeedTestAdderControl.xaml.cs", 37);
		App.GetCurrentPage()?.ClosePopupAsync();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("btnOK")]
	[MemberNotNull("btnCancel")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Type typeFromHandle = typeof(SpeedTestTypes);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		SpeedTestTypes speedTestTypes = SpeedTestTypes.AcclerationTest;
		TranslateExtension translateExtension = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		SpeedTestTypes speedTestTypes2 = SpeedTestTypes.BrakeDistanceTest;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping2 = new EnumMapping();
		SpeedTestTypes speedTestTypes3 = SpeedTestTypes.BrakeTimeTest;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping3 = new EnumMapping();
		SpeedTestTypes speedTestTypes4 = SpeedTestTypes.Acceleration402mTest;
		EnumMapping enumMapping4 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		Button button = new Button();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Button button2 = new Button();
		Grid grid = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SpeedTestAdderControl speedTestAdderControl;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(speedTestAdderControl = this) ?? new NameScope());
		NameScope.SetNameScope(speedTestAdderControl, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsLongPicker.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOK", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnOK";
		}
		button2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancel", (object)button2);
		if (button2.StyleId == null)
		{
			button2.StyleId = "btnCancel";
		}
		btnOK = button;
		btnCancel = button2;
		speedTestAdderControl.SetValue(TemplatedView.PaddingProperty, new Thickness(10.0));
		staticResourceExtension.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = appThemeBindingExtension;
		array[1] = speedTestAdderControl;
		object obj;
		xamlServiceProvider.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[3] { nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 5)));
		object light = staticResourceExtension9.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Light = light;
		staticResourceExtension2.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = appThemeBindingExtension;
		array2[1] = speedTestAdderControl;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle3, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[3] { nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 5)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(speedTestAdderControl, VisualElement.BackgroundProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 5)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		speedTestAdderControl.SetBinding(VisualElement.BackgroundProperty, binding);
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 1];
		array3[0] = speedTestAdderControl;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle4, obj3 = new SimpleValueTargetProvider(array3, null, new NameScope[3] { nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("speedTest", "clr-namespace:CarScannerMaui.SpeedTest");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider4.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver, typeof(SpeedTestAdderControl).Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 10)));
		IEnumerable value = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		speedTestAdderControl.Resources.Add("TestTypeValues", value);
		enumMapping.SetValue(EnumMapping.FromProperty, speedTestTypes);
		translateExtension.Text = "SpeedTest_AccelerationTimeItem";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, speedTestTypes2);
		translateExtension2.Text = "SpeedTest_BrakeDistanceItem";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping2.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, speedTestTypes3);
		translateExtension3.Text = "SpeedTest_BrakeTimeItem";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping3.SetBinding(EnumMapping.ToProperty, binding4);
		enumMappingConverter.Mappings.Add(enumMapping3);
		enumMapping4.SetValue(EnumMapping.FromProperty, speedTestTypes4);
		enumMapping4.SetValue(EnumMapping.ToProperty, "1/4 mile (402m)");
		enumMappingConverter.Mappings.Add(enumMapping4);
		speedTestAdderControl.Resources.Add("TestTypeValuesConverter", enumMappingConverter);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 2];
		array4[0] = verticalStackLayout;
		array4[1] = speedTestAdderControl;
		object obj4;
		xamlServiceProvider5.Add(typeFromHandle6, obj4 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 26)));
		object obj5 = staticResourceExtension11.ProvideValue(xamlServiceProvider5);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? obj5 : obj5);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		staticResourceExtension4.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = label;
		array5[1] = verticalStackLayout;
		array5[2] = speedTestAdderControl;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle7, obj6 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 13)));
		object obj7 = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
		label.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
		translateExtension4.Text = "SpeedTest_NewSpeedTest";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding5);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		verticalStackLayout.Children.Add(label);
		translateExtension5.Text = "SpeedTest_TestType";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding6);
		staticResourceExtension5.Key = "TestTypeValuesConverter";
		settingsLongPicker.SetValue(SettingsLongPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension6.Key = "TestTypeValues";
		settingsLongPicker.SetValue(SettingsLongPicker.ItemsSourceProperty, value);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "TestType";
		bindingExtension.TypedBinding = new TypedBinding<ProxySpeedTest, SpeedTestTypes>((ProxySpeedTest P_0) => (P_0 != null) ? (P_0.TestType, true) : default((SpeedTestTypes, bool)), (ProxySpeedTest P_0, SpeedTestTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TestType = P_1;
			}
		}, new Tuple<Func<ProxySpeedTest, object>, string>[1]
		{
			new Tuple<Func<ProxySpeedTest, object>, string>((ProxySpeedTest P_0) => P_0, "TestType")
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
		settingsLongPicker.SetBinding(SettingsLongPicker.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsLongPicker);
		translateExtension6.Text = "SpeedTest_SpeedFrom";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding7);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "StartSpeed";
		bindingExtension2.TypedBinding = new TypedBinding<ProxySpeedTest, double>((ProxySpeedTest P_0) => (P_0 != null) ? (P_0.StartSpeed, true) : default((double, bool)), (ProxySpeedTest P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.StartSpeed = P_1;
			}
		}, new Tuple<Func<ProxySpeedTest, object>, string>[1]
		{
			new Tuple<Func<ProxySpeedTest, object>, string>((ProxySpeedTest P_0) => P_0, "StartSpeed")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension7.Text = "SpeedTest_SpeedTo";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding8);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "EndSpeed";
		bindingExtension3.TypedBinding = new TypedBinding<ProxySpeedTest, double>((ProxySpeedTest P_0) => (P_0 != null) ? (P_0.EndSpeed, true) : default((double, bool)), (ProxySpeedTest P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EndSpeed = P_1;
			}
		}, new Tuple<Func<ProxySpeedTest, object>, string>[1]
		{
			new Tuple<Func<ProxySpeedTest, object>, string>((ProxySpeedTest P_0) => P_0, "EndSpeed")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		button.SetValue(Grid.ColumnProperty, 0);
		button.Clicked += speedTestAdderControl.btnOK_Clicked;
		staticResourceExtension7.Key = "DemoButtonStyle";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "DemoButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = button;
		array6[1] = grid;
		array6[2] = verticalStackLayout;
		array6[3] = speedTestAdderControl;
		object obj8;
		xamlServiceProvider7.Add(typeFromHandle8, obj8 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 17)));
		object obj9 = staticResourceExtension13.ProvideValue(xamlServiceProvider7);
		button.SetValue(VisualElement.StyleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		button.SetValue(Button.TextProperty, "OK");
		grid.Children.Add(button);
		button2.SetValue(Grid.ColumnProperty, 1);
		button2.Clicked += speedTestAdderControl.btnCancel_Clicked;
		staticResourceExtension8.Key = "DangerButtonStyle";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "DangerButtonStyle"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = button2;
		array7[1] = grid;
		array7[2] = verticalStackLayout;
		array7[3] = speedTestAdderControl;
		object obj10;
		xamlServiceProvider8.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, speedTestAdderControl));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 17)));
		object obj11 = staticResourceExtension14.ProvideValue(xamlServiceProvider8);
		button2.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		translateExtension8.Text = "common_Cancel";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		button2.SetBinding(Button.TextProperty, binding9);
		grid.Children.Add(button2);
		verticalStackLayout.Children.Add(grid);
		speedTestAdderControl.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
