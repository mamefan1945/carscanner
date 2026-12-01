using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\SectionList.xaml")]
public class SectionList : ContentView
{
	public SectionList()
	{
		InitializeComponent();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		Type typeFromHandle = typeof(FontNames);
		StaticExtension staticExtension = new StaticExtension();
		StaticExtension staticExtension2 = new StaticExtension();
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		Type typeFromHandle2 = typeof(FontNames);
		StaticExtension staticExtension3 = new StaticExtension();
		StaticExtension staticExtension4 = new StaticExtension();
		StaticExtension staticExtension5 = new StaticExtension();
		EnumValuesExtension enumValuesExtension2 = new EnumValuesExtension();
		FontNames fontNames = FontNames.Default;
		TranslateExtension translateExtension = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		FontNames fontNames2 = FontNames.Monospace;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping2 = new EnumMapping();
		FontNames fontNames3 = FontNames.LCD;
		EnumMapping enumMapping3 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider = new SettingsNumericSlider();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension14 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		TranslateExtension translateExtension17 = new TranslateExtension();
		List<string> doubleFormats = StaticLists.DoubleFormats;
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsPicker settingsPicker3 = new SettingsPicker();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension18 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider3 = new SettingsNumericSlider();
		TranslateExtension translateExtension20 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsPicker settingsPicker4 = new SettingsPicker();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsCheckBox settingsCheckBox8 = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SectionList sectionList;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionList = this) ?? new NameScope());
		NameScope.SetNameScope(sectionList, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsNumericSlider3.transientNamescope = nameScope;
		settingsPicker4.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		settingsCheckBox8.transientNamescope = nameScope;
		enumValuesExtension.EnumType = typeFromHandle;
		staticExtension.Member = "dashModels:FontNames.Default";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(SectionList).Assembly));
		object item = ((IMarkupExtension)staticExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		enumValuesExtension.Values.Add(item);
		staticExtension2.Member = "dashModels:FontNames.Monospace";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver2.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver2.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SectionList).Assembly));
		object item2 = ((IMarkupExtension)staticExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		enumValuesExtension.Values.Add(item2);
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = sectionList;
		object obj;
		xamlServiceProvider3.Add(typeFromHandle5, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver3.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver3.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SectionList).Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 10)));
		IEnumerable value = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		sectionList.Resources.Add("FontNamesValues", value);
		enumValuesExtension2.EnumType = typeFromHandle2;
		staticExtension3.Member = "dashModels:FontNames.Default";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver4.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver4.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider4.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SectionList).Assembly));
		object item3 = ((IMarkupExtension)staticExtension3).ProvideValue((IServiceProvider)xamlServiceProvider4);
		enumValuesExtension2.Values.Add(item3);
		staticExtension4.Member = "dashModels:FontNames.Monospace";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver5.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver5.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver5.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider5.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver5, typeof(SectionList).Assembly));
		object item4 = ((IMarkupExtension)staticExtension4).ProvideValue((IServiceProvider)xamlServiceProvider5);
		enumValuesExtension2.Values.Add(item4);
		staticExtension5.Member = "dashModels:FontNames.LCD";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver6.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver6.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver6.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider6.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver6, typeof(SectionList).Assembly));
		object item5 = ((IMarkupExtension)staticExtension5).ProvideValue((IServiceProvider)xamlServiceProvider6);
		enumValuesExtension2.Values.Add(item5);
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = sectionList;
		object obj2;
		xamlServiceProvider7.Add(typeFromHandle10, obj2 = new SimpleValueTargetProvider(array2, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj2);
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver7.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver7.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver7.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider7.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver7, typeof(SectionList).Assembly));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 10)));
		IEnumerable value2 = ((IMarkupExtension<IEnumerable>)enumValuesExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		sectionList.Resources.Add("FontNamesValuesWithLCD", value2);
		enumMapping.SetValue(EnumMapping.FromProperty, fontNames);
		translateExtension.Text = "DashboardItemEditor_Font_Default";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, fontNames2);
		translateExtension2.Text = "DashboardItemEditor_Font_Monospace";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping2.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, fontNames3);
		enumMapping3.SetValue(EnumMapping.ToProperty, "LCD");
		enumMappingConverter.Mappings.Add(enumMapping3);
		sectionList.Resources.Add("FontNamesConverter", enumMappingConverter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = verticalStackLayout;
		array3[1] = sectionList;
		object obj3;
		xamlServiceProvider8.Add(typeFromHandle12, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 26)));
		object obj4 = staticResourceExtension12.ProvideValue(xamlServiceProvider8);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label;
		array4[1] = verticalStackLayout;
		array4[2] = sectionList;
		object obj5;
		xamlServiceProvider9.Add(typeFromHandle13, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 16)));
		object obj6 = staticResourceExtension13.ProvideValue(xamlServiceProvider9);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "DashboardItemEditor_ListOptions";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label);
		translateExtension4.Text = "DashboardItemEditor_ListDisplayTitle";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "ListDisplayTitle";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListDisplayTitle, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListDisplayTitle = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListDisplayTitle")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension5.Text = "DashboardItemEditor_ListDisplaySeparators";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ListDisplaySeparators";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListDisplaySeparators, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListDisplaySeparators = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListDisplaySeparators")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension6.Text = "DashboardItemEditor_ListSeparatorColor";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension3.Path = "ListSeparatorColor";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListSeparatorColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListSeparatorColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListSeparatorColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsColorPicker);
		staticResourceExtension3.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = label2;
		array5[1] = verticalStackLayout;
		array5[2] = sectionList;
		object obj7;
		xamlServiceProvider10.Add(typeFromHandle14, obj7 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 16)));
		object obj8 = staticResourceExtension14.ProvideValue(xamlServiceProvider10);
		label2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension7.Text = "DashboardItemEditor_ListItemTitle";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding7);
		verticalStackLayout.Children.Add(label2);
		translateExtension8.Text = "DashboardItemEditor_ListItemFontSize";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding8);
		settingsNumericSlider.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		settingsNumericSlider.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "ListItemFontSize";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListItemFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListItemFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListItemFontSize")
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
		settingsNumericSlider.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsNumericSlider);
		translateExtension9.Text = "DashboardItemEditor_TitleFont";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding9);
		staticResourceExtension4.Key = "FontNamesConverter";
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension5.Key = "FontNamesValuesWithLCD";
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "ListItemFontName";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, FontNames>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListItemFontName, true) : default((FontNames, bool)), (DashboardItemViewModel P_0, FontNames P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListItemFontName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListItemFontName")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension10.Text = "DashboardItemEditor_FontBold";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsCheckBox3.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "ListItemFontAttributesBold";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListItemFontAttributesBold, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListItemFontAttributesBold = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListItemFontAttributesBold")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension11.Text = "DashboardItemEditor_FontItalic";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsCheckBox4.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Italic);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "ListItemFontAttributesItalic";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ListItemFontAttributesItalic, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ListItemFontAttributesItalic = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ListItemFontAttributesItalic")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		staticResourceExtension6.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = label3;
		array6[1] = verticalStackLayout;
		array6[2] = sectionList;
		object obj9;
		xamlServiceProvider11.Add(typeFromHandle15, obj9 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 16)));
		object obj10 = staticResourceExtension15.ProvideValue(xamlServiceProvider11);
		label3.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension12.Text = "DashboardItemEditor_Value";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding12);
		verticalStackLayout.Children.Add(label3);
		translateExtension13.Text = "DashboardItemEditor_ValueTextSize";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding13);
		settingsNumericSlider2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		settingsNumericSlider2.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "ValueFontSize";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontSize")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsNumericSlider2);
		translateExtension14.Text = "DashboardItemEditor_ValueFont";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding14);
		staticResourceExtension7.Key = "FontNamesConverter";
		settingsPicker2.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension8.Key = "FontNamesValuesWithLCD";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "ValueFontName";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, FontNames>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontName, true) : default((FontNames, bool)), (DashboardItemViewModel P_0, FontNames P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontName")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding9);
		verticalStackLayout.Children.Add(settingsPicker2);
		translateExtension15.Text = "DashboardItemEditor_FontBold";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding15);
		settingsCheckBox5.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "ValueFontAttributesBold";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributesBold, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontAttributesBold = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributesBold")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding10);
		verticalStackLayout.Children.Add(settingsCheckBox5);
		translateExtension16.Text = "DashboardItemEditor_FontItalic";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding16);
		settingsCheckBox6.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Italic);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "ValueFontAttributesItalic";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributesItalic, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontAttributesItalic = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributesItalic")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding11);
		verticalStackLayout.Children.Add(settingsCheckBox6);
		translateExtension17.Text = "DashboardItemEditor_ValueFormat";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsPicker3.SetValue(SettingsPicker.ItemsSourceProperty, doubleFormats);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "ValueFormat";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFormat, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFormat = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFormat")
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
		settingsPicker3.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding12);
		verticalStackLayout.Children.Add(settingsPicker3);
		staticResourceExtension9.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = label4;
		array7[1] = verticalStackLayout;
		array7[2] = sectionList;
		object obj11;
		xamlServiceProvider12.Add(typeFromHandle16, obj11 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionList));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 16)));
		object obj12 = staticResourceExtension16.ProvideValue(xamlServiceProvider12);
		label4.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension18.Text = "settingsRoot_Units";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding18);
		verticalStackLayout.Children.Add(label4);
		translateExtension19.Text = "DashboardItemEditor_UnitsTextSize";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsNumericSlider3.SetBinding(SettingsEntryItemBase.TitleProperty, binding19);
		settingsNumericSlider3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericSlider3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericSlider3.SetValue(minimumProperty3, result6);
		settingsNumericSlider3.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "UnitsFontSize";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontSize")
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
		settingsNumericSlider3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding13);
		verticalStackLayout.Children.Add(settingsNumericSlider3);
		translateExtension20.Text = "DashboardItemEditor_UnitsFont";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsPicker4.SetBinding(SettingsItemBase.TitleProperty, binding20);
		staticResourceExtension10.Key = "FontNamesConverter";
		settingsPicker4.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension11.Key = "FontNamesValues";
		settingsPicker4.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "UnitsFontName";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, FontNames>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontName, true) : default((FontNames, bool)), (DashboardItemViewModel P_0, FontNames P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontName")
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
		settingsPicker4.SetBinding(SettingsPicker.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsPicker4);
		translateExtension21.Text = "DashboardItemEditor_FontBold";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsCheckBox7.SetBinding(SettingsItemBase.TitleProperty, binding21);
		settingsCheckBox7.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "UnitsFontAttributesBold";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributesBold, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontAttributesBold = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributesBold")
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
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding15);
		verticalStackLayout.Children.Add(settingsCheckBox7);
		translateExtension22.Text = "DashboardItemEditor_FontItalic";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsCheckBox8.SetBinding(SettingsItemBase.TitleProperty, binding22);
		settingsCheckBox8.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Italic);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "UnitsFontAttributesItalic";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributesItalic, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontAttributesItalic = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributesItalic")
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
		settingsCheckBox8.SetBinding(SettingsCheckBox.ValueProperty, typedBinding16);
		verticalStackLayout.Children.Add(settingsCheckBox8);
		sectionList.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
