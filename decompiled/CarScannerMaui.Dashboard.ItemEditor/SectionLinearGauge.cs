using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\SectionLinearGauge.xaml")]
public class SectionLinearGauge : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryInterval;

	public SectionLinearGauge()
	{
		InitializeComponent();
	}

	private void ElementVisible_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible" && Content is VerticalStackLayout view)
		{
			view.InvalidateMeasure();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("entryInterval")]
	private void InitializeComponent()
	{
		Type typeFromHandle = typeof(ShadersCollection);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		ShadersCollection shadersCollection = ShadersCollection.Aluminum;
		EnumMapping enumMapping = new EnumMapping();
		ShadersCollection shadersCollection2 = ShadersCollection.BrushedMetal;
		EnumMapping enumMapping2 = new EnumMapping();
		ShadersCollection shadersCollection3 = ShadersCollection.Chrome;
		EnumMapping enumMapping3 = new EnumMapping();
		ShadersCollection shadersCollection4 = ShadersCollection.CarbonFiber;
		EnumMapping enumMapping4 = new EnumMapping();
		ShadersCollection shadersCollection5 = ShadersCollection.Checkerboard;
		EnumMapping enumMapping5 = new EnumMapping();
		ShadersCollection shadersCollection6 = ShadersCollection.WoodGrain;
		EnumMapping enumMapping6 = new EnumMapping();
		ShadersCollection shadersCollection7 = ShadersCollection.Honeycomb;
		EnumMapping enumMapping7 = new EnumMapping();
		ShadersCollection shadersCollection8 = ShadersCollection.PerlinNoise;
		EnumMapping enumMapping8 = new EnumMapping();
		ShadersCollection shadersCollection9 = ShadersCollection.FineGrid;
		EnumMapping enumMapping9 = new EnumMapping();
		ShadersCollection shadersCollection10 = ShadersCollection.DiagonalGrid;
		EnumMapping enumMapping10 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		Type typeFromHandle2 = typeof(LinearGaugeIndicatorStyle);
		EnumValuesExtension enumValuesExtension2 = new EnumValuesExtension();
		LinearGaugeIndicatorStyle linearGaugeIndicatorStyle = LinearGaugeIndicatorStyle.Fill;
		TranslateExtension translateExtension = new TranslateExtension();
		EnumMapping enumMapping11 = new EnumMapping();
		LinearGaugeIndicatorStyle linearGaugeIndicatorStyle2 = LinearGaugeIndicatorStyle.Line;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping12 = new EnumMapping();
		LinearGaugeIndicatorStyle linearGaugeIndicatorStyle3 = LinearGaugeIndicatorStyle.FillAndLine;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping13 = new EnumMapping();
		EnumMappingConverter enumMappingConverter2 = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension15 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider = new SettingsNumericSlider();
		TranslateExtension translateExtension17 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		TranslateExtension translateExtension18 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsColorPicker settingsColorPicker2 = new SettingsColorPicker();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider3 = new SettingsNumericSlider();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsColorPicker settingsColorPicker3 = new SettingsColorPicker();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider4 = new SettingsNumericSlider();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider5 = new SettingsNumericSlider();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider6 = new SettingsNumericSlider();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		TranslateExtension translateExtension26 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		BindingExtension bindingExtension21 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension28 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsColorPicker settingsColorPicker4 = new SettingsColorPicker();
		TranslateExtension translateExtension29 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension30 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		TranslateExtension translateExtension31 = new TranslateExtension();
		Label label6 = new Label();
		TranslateExtension translateExtension32 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		BindingExtension bindingExtension26 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		TranslateExtension translateExtension33 = new TranslateExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsColorPicker settingsColorPicker5 = new SettingsColorPicker();
		TranslateExtension translateExtension34 = new TranslateExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry6 = new SettingsNumericEntry();
		TranslateExtension translateExtension35 = new TranslateExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry7 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		TranslateExtension translateExtension36 = new TranslateExtension();
		Label label7 = new Label();
		TranslateExtension translateExtension37 = new TranslateExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		BindingExtension bindingExtension31 = new BindingExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		TranslateExtension translateExtension38 = new TranslateExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		SettingsColorPicker settingsColorPicker6 = new SettingsColorPicker();
		TranslateExtension translateExtension39 = new TranslateExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry8 = new SettingsNumericEntry();
		TranslateExtension translateExtension40 = new TranslateExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry9 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		TranslateExtension translateExtension41 = new TranslateExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider7 = new SettingsNumericSlider();
		TranslateExtension translateExtension42 = new TranslateExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension43 = new TranslateExtension();
		BindingExtension bindingExtension38 = new BindingExtension();
		SettingsColorPicker settingsColorPicker7 = new SettingsColorPicker();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		SectionLinearGauge sectionLinearGauge;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionLinearGauge = this) ?? new NameScope());
		NameScope.SetNameScope(sectionLinearGauge, nameScope);
		verticalStackLayout4.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryInterval", (object)settingsNumericEntry3);
		if (settingsNumericEntry3.StyleId == null)
		{
			settingsNumericEntry3.StyleId = "entryInterval";
		}
		label4.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsColorPicker2.transientNamescope = nameScope;
		settingsNumericSlider3.transientNamescope = nameScope;
		settingsColorPicker3.transientNamescope = nameScope;
		settingsNumericSlider4.transientNamescope = nameScope;
		settingsNumericSlider5.transientNamescope = nameScope;
		settingsNumericSlider6.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsColorPicker4.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		settingsColorPicker5.transientNamescope = nameScope;
		settingsNumericEntry6.transientNamescope = nameScope;
		settingsNumericEntry7.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		settingsColorPicker6.transientNamescope = nameScope;
		settingsNumericEntry8.transientNamescope = nameScope;
		settingsNumericEntry9.transientNamescope = nameScope;
		settingsNumericSlider7.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsColorPicker7.transientNamescope = nameScope;
		entryInterval = settingsNumericEntry3;
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = sectionLinearGauge;
		object obj;
		xamlServiceProvider.Add(typeFromHandle3, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(SectionLinearGauge).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 10)));
		IEnumerable value = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		sectionLinearGauge.Resources.Add("ShadersValues", value);
		enumMapping.SetValue(EnumMapping.FromProperty, shadersCollection);
		enumMapping.SetValue(EnumMapping.ToProperty, "Aluminium");
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, shadersCollection2);
		enumMapping2.SetValue(EnumMapping.ToProperty, "Brushed Metal");
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, shadersCollection3);
		enumMapping3.SetValue(EnumMapping.ToProperty, "Chrome");
		enumMappingConverter.Mappings.Add(enumMapping3);
		enumMapping4.SetValue(EnumMapping.FromProperty, shadersCollection4);
		enumMapping4.SetValue(EnumMapping.ToProperty, "Carbon Fiber");
		enumMappingConverter.Mappings.Add(enumMapping4);
		enumMapping5.SetValue(EnumMapping.FromProperty, shadersCollection5);
		enumMapping5.SetValue(EnumMapping.ToProperty, "Checkerboard");
		enumMappingConverter.Mappings.Add(enumMapping5);
		enumMapping6.SetValue(EnumMapping.FromProperty, shadersCollection6);
		enumMapping6.SetValue(EnumMapping.ToProperty, "Wood Grain");
		enumMappingConverter.Mappings.Add(enumMapping6);
		enumMapping7.SetValue(EnumMapping.FromProperty, shadersCollection7);
		enumMapping7.SetValue(EnumMapping.ToProperty, "Honeycomb");
		enumMappingConverter.Mappings.Add(enumMapping7);
		enumMapping8.SetValue(EnumMapping.FromProperty, shadersCollection8);
		enumMapping8.SetValue(EnumMapping.ToProperty, "Perlin Noise");
		enumMappingConverter.Mappings.Add(enumMapping8);
		enumMapping9.SetValue(EnumMapping.FromProperty, shadersCollection9);
		enumMapping9.SetValue(EnumMapping.ToProperty, "Grid");
		enumMappingConverter.Mappings.Add(enumMapping9);
		enumMapping10.SetValue(EnumMapping.FromProperty, shadersCollection10);
		enumMapping10.SetValue(EnumMapping.ToProperty, "Diagonal Grid");
		enumMappingConverter.Mappings.Add(enumMapping10);
		sectionLinearGauge.Resources.Add("ShadersConverter", enumMappingConverter);
		enumValuesExtension2.EnumType = typeFromHandle2;
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = sectionLinearGauge;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle5, obj2 = new SimpleValueTargetProvider(array2, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider2.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SectionLinearGauge).Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 10)));
		IEnumerable value2 = ((IMarkupExtension<IEnumerable>)enumValuesExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		sectionLinearGauge.Resources.Add("LinearPointersValues", value2);
		enumMapping11.SetValue(EnumMapping.FromProperty, linearGaugeIndicatorStyle);
		translateExtension.Text = "DashboardItemEditor_LinearGaugeIndicatorStyle_Fill";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		enumMapping11.SetBinding(EnumMapping.ToProperty, binding);
		enumMappingConverter2.Mappings.Add(enumMapping11);
		enumMapping12.SetValue(EnumMapping.FromProperty, linearGaugeIndicatorStyle2);
		translateExtension2.Text = "DashboardItemEditor_LinearGaugeIndicatorStyle_Line";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping12.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter2.Mappings.Add(enumMapping12);
		enumMapping13.SetValue(EnumMapping.FromProperty, linearGaugeIndicatorStyle3);
		translateExtension3.Text = "DashboardItemEditor_LinearGaugeIndicatorStyle_FillAndLine";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping13.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter2.Mappings.Add(enumMapping13);
		sectionLinearGauge.Resources.Add("LinearPointersConverter", enumMappingConverter2);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = verticalStackLayout4;
		array3[1] = sectionLinearGauge;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle7, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 26)));
		object obj4 = staticResourceExtension20.ProvideValue(xamlServiceProvider3);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label;
		array4[1] = verticalStackLayout4;
		array4[2] = sectionLinearGauge;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle8, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 16)));
		object obj6 = staticResourceExtension21.ProvideValue(xamlServiceProvider4);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension4.Text = "DashboardItemEditor_LinearOptions";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout4.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = label2;
		array5[1] = verticalStackLayout4;
		array5[2] = sectionLinearGauge;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle9, obj7 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 16)));
		object obj8 = staticResourceExtension22.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension5.Text = "DashboardItemEditor_ChartMinAndMax";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding5);
		verticalStackLayout4.Children.Add(label2);
		translateExtension6.Text = "DashboardItemEditor_Minimum";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding6);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Minimum";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Minimum, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Minimum = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Minimum")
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
		verticalStackLayout4.Children.Add(settingsNumericEntry);
		translateExtension7.Text = "DashboardItemEditor_Maximum";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding7);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "Maximum";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Maximum, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Maximum = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Maximum")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding2);
		verticalStackLayout4.Children.Add(settingsNumericEntry2);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = label3;
		array6[1] = verticalStackLayout4;
		array6[2] = sectionLinearGauge;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle10, obj9 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 16)));
		object obj10 = staticResourceExtension23.ProvideValue(xamlServiceProvider6);
		label3.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension8.Text = "DashboardItemEditor_Interval";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout4.Children.Add(label3);
		translateExtension9.Text = "DashboardItemEditor_Automatic";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "UseCustomInterval";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomInterval = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding3);
		staticResourceExtension5.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = settingsRadioItem;
		array7[1] = verticalStackLayout4;
		array7[2] = sectionLinearGauge;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle11, obj11 = new SimpleValueTargetProvider(array7, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 13)));
		object obj12 = staticResourceExtension24.ProvideValue(xamlServiceProvider7);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		verticalStackLayout4.Children.Add(settingsRadioItem);
		translateExtension10.Text = "DashboardItemEditor_Fixed";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "UseCustomInterval";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomInterval = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding4);
		staticResourceExtension6.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = settingsRadioItem2;
		array8[1] = verticalStackLayout4;
		array8[2] = sectionLinearGauge;
		object obj13;
		xamlServiceProvider8.Add(typeFromHandle12, obj13 = new SimpleValueTargetProvider(array8, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 13)));
		object obj14 = staticResourceExtension25.ProvideValue(xamlServiceProvider8);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		verticalStackLayout4.Children.Add(settingsRadioItem2);
		translateExtension11.Text = "DashboardItemEditor_FixedInterval";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding11);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "UseCustomInterval";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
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
		settingsNumericEntry3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
		settingsNumericEntry3.PropertyChanged += sectionLinearGauge.ElementVisible_PropertyChanged;
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "CustomInterval";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CustomInterval, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomInterval = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CustomInterval")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding6);
		verticalStackLayout4.Children.Add(settingsNumericEntry3);
		staticResourceExtension7.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 3];
		array9[0] = label4;
		array9[1] = verticalStackLayout4;
		array9[2] = sectionLinearGauge;
		object obj15;
		xamlServiceProvider9.Add(typeFromHandle13, obj15 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 16)));
		object obj16 = staticResourceExtension26.ProvideValue(xamlServiceProvider9);
		label4.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension12.Text = "DashboardItemEditor_ScaleOrientation";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding12);
		verticalStackLayout4.Children.Add(label4);
		translateExtension13.Text = "DashboardItemEditor_LinearOrientation_Horizontal";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "LinearOrientationHorizontal";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LinearOrientationHorizontal, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LinearOrientationHorizontal = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LinearOrientationHorizontal")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		staticResourceExtension8.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = settingsRadioItem3;
		array10[1] = verticalStackLayout4;
		array10[2] = sectionLinearGauge;
		object obj17;
		xamlServiceProvider10.Add(typeFromHandle14, obj17 = new SimpleValueTargetProvider(array10, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(70, 13)));
		object obj18 = staticResourceExtension27.ProvideValue(xamlServiceProvider10);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		verticalStackLayout4.Children.Add(settingsRadioItem3);
		translateExtension14.Text = "DashboardItemEditor_LinearOrientation_Vertical";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding14);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "LinearOrientationHorizontal";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LinearOrientationHorizontal, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LinearOrientationHorizontal = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LinearOrientationHorizontal")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding8);
		staticResourceExtension9.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 3];
		array11[0] = settingsRadioItem4;
		array11[1] = verticalStackLayout4;
		array11[2] = sectionLinearGauge;
		object obj19;
		xamlServiceProvider11.Add(typeFromHandle15, obj19 = new SimpleValueTargetProvider(array11, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 13)));
		object obj20 = staticResourceExtension28.ProvideValue(xamlServiceProvider11);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		verticalStackLayout4.Children.Add(settingsRadioItem4);
		translateExtension15.Text = "DashboardItemEditor_GaugePointerShape";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding15);
		staticResourceExtension10.Key = "LinearPointersConverter";
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter2);
		staticResourceExtension11.Key = "LinearPointersValues";
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "LinearGaugeIndicatorStyle";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, LinearGaugeIndicatorStyle>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LinearGaugeIndicatorStyle, true) : default((LinearGaugeIndicatorStyle, bool)), (DashboardItemViewModel P_0, LinearGaugeIndicatorStyle P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LinearGaugeIndicatorStyle = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LinearGaugeIndicatorStyle")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding9);
		verticalStackLayout4.Children.Add(settingsPicker);
		translateExtension16.Text = "DashboardItemEditor_LinearLineIndicatorThickness";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding16);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("20", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		settingsNumericSlider.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "LinearLineIndicatorThickness";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LinearLineIndicatorThickness, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LinearLineIndicatorThickness = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LinearLineIndicatorThickness")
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
		settingsNumericSlider.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding10);
		verticalStackLayout4.Children.Add(settingsNumericSlider);
		translateExtension17.Text = "DashboardItemEditor_LinearGaugeScaleColor";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "GaugeRimColor";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRimColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRimColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRimColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding11);
		verticalStackLayout4.Children.Add(settingsColorPicker);
		translateExtension18.Text = "DashboardItemEditor_ScaleShaderStyle";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding18);
		staticResourceExtension12.Key = "ShadersConverter";
		settingsPicker2.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension13.Key = "ShadersValues";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "GaugeRimShader";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, ShadersCollection>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRimShader, true) : default((ShadersCollection, bool)), (DashboardItemViewModel P_0, ShadersCollection P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRimShader = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRimShader")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding12);
		verticalStackLayout4.Children.Add(settingsPicker2);
		translateExtension19.Text = "DashboardItemEditor_LinearGaugeScaleSize";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding19);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("300", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		settingsNumericSlider2.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "LinearScaleSize";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LinearScaleSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LinearScaleSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LinearScaleSize")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding13);
		verticalStackLayout4.Children.Add(settingsNumericSlider2);
		translateExtension20.Text = "DashboardItemEditor_LinearGaugeLabelsColor";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsColorPicker2.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "GaugeLabelColor";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeLabelColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelColor")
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
		settingsColorPicker2.SetBinding(SettingsColorPicker.ValueProperty, typedBinding14);
		verticalStackLayout4.Children.Add(settingsColorPicker2);
		translateExtension21.Text = "DashboardItemEditor_ScaleLabelFontSize";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsNumericSlider3.SetBinding(SettingsEntryItemBase.TitleProperty, binding21);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("64", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericSlider3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericSlider3.SetValue(minimumProperty3, result6);
		settingsNumericSlider3.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "GaugeLabelFontSize";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeLabelFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelFontSize")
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
		settingsNumericSlider3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding15);
		verticalStackLayout4.Children.Add(settingsNumericSlider3);
		translateExtension22.Text = "DashboardItemEditor_GaugeTicksColor";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsColorPicker3.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "GaugeTickColor";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeTickColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeTickColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeTickColor")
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
		settingsColorPicker3.SetBinding(SettingsColorPicker.ValueProperty, typedBinding16);
		verticalStackLayout4.Children.Add(settingsColorPicker3);
		translateExtension23.Text = "DashboardItemEditor_GaugeTickLength";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsNumericSlider4.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		settingsNumericSlider4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("500", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericSlider4.SetValue(maximumProperty4, result7);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericSlider4.SetValue(minimumProperty4, result8);
		bindingExtension17.Path = "GaugeTickLength";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeTickLength, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeTickLength = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeTickLength")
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
		settingsNumericSlider4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding17);
		verticalStackLayout4.Children.Add(settingsNumericSlider4);
		translateExtension24.Text = "DashboardItemEditor_GaugeTickThickness";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsNumericSlider5.SetBinding(SettingsEntryItemBase.TitleProperty, binding24);
		settingsNumericSlider5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 2);
		BindableProperty maximumProperty5 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result9);
		settingsNumericSlider5.SetValue(maximumProperty5, result9);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result10);
		settingsNumericSlider5.SetValue(minimumProperty5, result10);
		bindingExtension18.Path = "GaugeTickThickness";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeTickThickness, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeTickThickness = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeTickThickness")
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
		settingsNumericSlider5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding18);
		verticalStackLayout4.Children.Add(settingsNumericSlider5);
		translateExtension25.Text = "DashboardItemEditor_GaugeLabelGapFactor";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsNumericSlider6.SetBinding(SettingsEntryItemBase.TitleProperty, binding25);
		settingsNumericSlider6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 2);
		BindableProperty maximumProperty6 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("4", NumberStyles.Number, CultureInfo.InvariantCulture, out var result11);
		settingsNumericSlider6.SetValue(maximumProperty6, result11);
		BindableProperty minimumProperty6 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result12);
		settingsNumericSlider6.SetValue(minimumProperty6, result12);
		bindingExtension19.Path = "GaugeLabelGapFactor";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelGapFactor, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeLabelGapFactor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelGapFactor")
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
		settingsNumericSlider6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding19);
		verticalStackLayout4.Children.Add(settingsNumericSlider6);
		staticResourceExtension14.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 3];
		array12[0] = label5;
		array12[1] = verticalStackLayout4;
		array12[2] = sectionLinearGauge;
		object obj21;
		xamlServiceProvider12.Add(typeFromHandle16, obj21 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 16)));
		object obj22 = staticResourceExtension29.ProvideValue(xamlServiceProvider12);
		label5.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension26.Text = "DashboardItemEditor_BlueLine";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding26);
		verticalStackLayout4.Children.Add(label5);
		translateExtension27.Text = "DashboardItemEditor_GaugeShowBlueLine";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding27);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "GaugeBlueRangeVisible";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeVisible, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeVisible = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeVisible")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding20);
		verticalStackLayout4.Children.Add(settingsCheckBox);
		bindingExtension21.Mode = BindingMode.OneWay;
		bindingExtension21.Path = "GaugeBlueRangeVisible";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeVisible")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding21);
		verticalStackLayout.PropertyChanged += sectionLinearGauge.ElementVisible_PropertyChanged;
		staticResourceExtension15.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 3];
		array13[0] = verticalStackLayout;
		array13[1] = verticalStackLayout4;
		array13[2] = sectionLinearGauge;
		object obj23;
		xamlServiceProvider13.Add(typeFromHandle17, obj23 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(142, 13)));
		object obj24 = staticResourceExtension30.ProvideValue(xamlServiceProvider13);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		translateExtension28.Text = "DashboardItemEditor_GaugeBlueLineColor";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsColorPicker4.SetBinding(SettingsItemBase.TitleProperty, binding28);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "GaugeBlueRangeColor";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeColor")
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
		settingsColorPicker4.SetBinding(SettingsColorPicker.ValueProperty, typedBinding22);
		verticalStackLayout.Children.Add(settingsColorPicker4);
		translateExtension29.Text = "DashboardItemEditor_GaugeBlueLineStart";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding29);
		bindingExtension23.Path = "GaugeBlueRangeStartValue";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeStartValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeStartValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeStartValue")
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding23);
		verticalStackLayout.Children.Add(settingsNumericEntry4);
		translateExtension30.Text = "DashboardItemEditor_GaugeBlueLineFinish";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding30);
		bindingExtension24.Path = "GaugeBlueRangeEndValue";
		bindingExtension24.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeEndValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeEndValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeEndValue")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding24);
		verticalStackLayout.Children.Add(settingsNumericEntry5);
		verticalStackLayout4.Children.Add(verticalStackLayout);
		staticResourceExtension16.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 3];
		array14[0] = label6;
		array14[1] = verticalStackLayout4;
		array14[2] = sectionLinearGauge;
		object obj25;
		xamlServiceProvider14.Add(typeFromHandle18, obj25 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(148, 16)));
		object obj26 = staticResourceExtension31.ProvideValue(xamlServiceProvider14);
		label6.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		translateExtension31.Text = "DashboardItemEditor_GreenLine";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding31);
		verticalStackLayout4.Children.Add(label6);
		translateExtension32.Text = "DashboardItemEditor_GaugeShowGreenLine";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding32);
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "GaugeGreenRangeVisible";
		bindingExtension25.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeVisible, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeVisible = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeVisible")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding25);
		verticalStackLayout4.Children.Add(settingsCheckBox2);
		bindingExtension26.Mode = BindingMode.OneWay;
		bindingExtension26.Path = "GaugeGreenRangeVisible";
		bindingExtension26.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeVisible")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
		verticalStackLayout2.PropertyChanged += sectionLinearGauge.ElementVisible_PropertyChanged;
		staticResourceExtension17.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 3];
		array15[0] = verticalStackLayout2;
		array15[1] = verticalStackLayout4;
		array15[2] = sectionLinearGauge;
		object obj27;
		xamlServiceProvider15.Add(typeFromHandle19, obj27 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(153, 13)));
		object obj28 = staticResourceExtension32.ProvideValue(xamlServiceProvider15);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		translateExtension33.Text = "DashboardItemEditor_GaugeGreenLineColor";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		settingsColorPicker5.SetBinding(SettingsItemBase.TitleProperty, binding33);
		bindingExtension27.Mode = BindingMode.TwoWay;
		bindingExtension27.Path = "GaugeGreenRangeColor";
		bindingExtension27.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeColor")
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
		settingsColorPicker5.SetBinding(SettingsColorPicker.ValueProperty, typedBinding27);
		verticalStackLayout2.Children.Add(settingsColorPicker5);
		translateExtension34.Text = "DashboardItemEditor_GaugeGreenLineStart";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
		settingsNumericEntry6.SetBinding(SettingsEntryItemBase.TitleProperty, binding34);
		bindingExtension28.Path = "GaugeGreenRangeStartValue";
		bindingExtension28.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeStartValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeStartValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeStartValue")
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
		settingsNumericEntry6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding28);
		verticalStackLayout2.Children.Add(settingsNumericEntry6);
		translateExtension35.Text = "DashboardItemEditor_GaugeGreenLineFinish";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension35).ProvideValue((IServiceProvider)null);
		settingsNumericEntry7.SetBinding(SettingsEntryItemBase.TitleProperty, binding35);
		bindingExtension29.Path = "GaugeGreenRangeEndValue";
		bindingExtension29.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeEndValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeEndValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeEndValue")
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
		settingsNumericEntry7.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding29);
		verticalStackLayout2.Children.Add(settingsNumericEntry7);
		verticalStackLayout4.Children.Add(verticalStackLayout2);
		staticResourceExtension18.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 3];
		array16[0] = label7;
		array16[1] = verticalStackLayout4;
		array16[2] = sectionLinearGauge;
		object obj29;
		xamlServiceProvider16.Add(typeFromHandle20, obj29 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(159, 16)));
		object obj30 = staticResourceExtension33.ProvideValue(xamlServiceProvider16);
		label7.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		translateExtension36.Text = "DashboardItemEditor_RedLine";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension36).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding36);
		verticalStackLayout4.Children.Add(label7);
		translateExtension37.Text = "DashboardItemEditor_GaugeShowRedLine";
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)translateExtension37).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding37);
		bindingExtension30.Mode = BindingMode.TwoWay;
		bindingExtension30.Path = "GaugeRedRangeVisible";
		bindingExtension30.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeVisible, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeVisible = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeVisible")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding30);
		verticalStackLayout4.Children.Add(settingsCheckBox3);
		bindingExtension31.Mode = BindingMode.OneWay;
		bindingExtension31.Path = "GaugeRedRangeVisible";
		bindingExtension31.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeVisible")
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
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding31);
		verticalStackLayout3.PropertyChanged += sectionLinearGauge.ElementVisible_PropertyChanged;
		staticResourceExtension19.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 3];
		array17[0] = verticalStackLayout3;
		array17[1] = verticalStackLayout4;
		array17[2] = sectionLinearGauge;
		object obj31;
		xamlServiceProvider17.Add(typeFromHandle21, obj31 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionLinearGauge));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(164, 13)));
		object obj32 = staticResourceExtension34.ProvideValue(xamlServiceProvider17);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? obj32 : obj32);
		translateExtension38.Text = "DashboardItemEditor_GaugeRedLineColor";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension38).ProvideValue((IServiceProvider)null);
		settingsColorPicker6.SetBinding(SettingsItemBase.TitleProperty, binding38);
		bindingExtension32.Mode = BindingMode.TwoWay;
		bindingExtension32.Path = "GaugeRedRangeColor";
		bindingExtension32.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeColor")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding32 = bindingExtension32.TypedBinding;
		settingsColorPicker6.SetBinding(SettingsColorPicker.ValueProperty, typedBinding32);
		verticalStackLayout3.Children.Add(settingsColorPicker6);
		translateExtension39.Text = "DashboardItemEditor_GaugeRedLineStart";
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)translateExtension39).ProvideValue((IServiceProvider)null);
		settingsNumericEntry8.SetBinding(SettingsEntryItemBase.TitleProperty, binding39);
		bindingExtension33.Path = "GaugeRedRangeStartValue";
		bindingExtension33.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeStartValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeStartValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeStartValue")
		});
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding33 = bindingExtension33.TypedBinding;
		settingsNumericEntry8.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding33);
		verticalStackLayout3.Children.Add(settingsNumericEntry8);
		translateExtension40.Text = "DashboardItemEditor_GaugeRedLineFinish";
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)translateExtension40).ProvideValue((IServiceProvider)null);
		settingsNumericEntry9.SetBinding(SettingsEntryItemBase.TitleProperty, binding40);
		bindingExtension34.Path = "GaugeRedRangeEndValue";
		bindingExtension34.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeEndValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeEndValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeEndValue")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding34 = bindingExtension34.TypedBinding;
		settingsNumericEntry9.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding34);
		verticalStackLayout3.Children.Add(settingsNumericEntry9);
		verticalStackLayout4.Children.Add(verticalStackLayout3);
		translateExtension41.Text = "DashboardItemEditor_GaugeRangesThickness";
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)translateExtension41).ProvideValue((IServiceProvider)null);
		settingsNumericSlider7.SetBinding(SettingsEntryItemBase.TitleProperty, binding41);
		settingsNumericSlider7.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension35.Mode = BindingMode.OneWay;
		bindingExtension35.Path = "GaugeAnyRangeEnabled";
		bindingExtension35.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeAnyRangeEnabled, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeAnyRangeEnabled")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding35 = bindingExtension35.TypedBinding;
		settingsNumericSlider7.SetBinding(VisualElement.IsVisibleProperty, typedBinding35);
		BindableProperty maximumProperty7 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("500", NumberStyles.Number, CultureInfo.InvariantCulture, out var result13);
		settingsNumericSlider7.SetValue(maximumProperty7, result13);
		BindableProperty minimumProperty7 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result14);
		settingsNumericSlider7.SetValue(minimumProperty7, result14);
		bindingExtension36.Path = "GaugeRangesThickness";
		bindingExtension36.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRangesThickness, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRangesThickness = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRangesThickness")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding36 = bindingExtension36.TypedBinding;
		settingsNumericSlider7.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding36);
		verticalStackLayout4.Children.Add(settingsNumericSlider7);
		translateExtension42.Text = "DashboardItemEditor_MinMaxPointers";
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)translateExtension42).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding42);
		bindingExtension37.Path = "ShowMinMaxPointers";
		bindingExtension37.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMaxPointers, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMaxPointers = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMaxPointers")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding37);
		verticalStackLayout4.Children.Add(settingsCheckBox4);
		translateExtension43.Text = "DashboardItemEditor_MinMaxPointersColor";
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)translateExtension43).ProvideValue((IServiceProvider)null);
		settingsColorPicker7.SetBinding(SettingsItemBase.TitleProperty, binding43);
		bindingExtension38.Mode = BindingMode.TwoWay;
		bindingExtension38.Path = "MinMaxPointersColor";
		bindingExtension38.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxPointersColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxPointersColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxPointersColor")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding38 = bindingExtension38.TypedBinding;
		settingsColorPicker7.SetBinding(SettingsColorPicker.ValueProperty, typedBinding38);
		verticalStackLayout4.Children.Add(settingsColorPicker7);
		sectionLinearGauge.SetValue(ContentView.ContentProperty, verticalStackLayout4);
	}
}
