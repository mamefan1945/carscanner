using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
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

[XamlFilePath("Dashboard\\ItemEditor\\SectionCircularGauge.xaml")]
public class SectionCircularGauge : ContentView
{
	public SectionCircularGauge()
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
	private void InitializeComponent()
	{
		Type typeFromHandle = typeof(ShadersCollection);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		ShadersCollection shadersCollection = ShadersCollection.None;
		TranslateExtension translateExtension = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		ShadersCollection shadersCollection2 = ShadersCollection.Aluminum;
		EnumMapping enumMapping2 = new EnumMapping();
		ShadersCollection shadersCollection3 = ShadersCollection.BrushedMetal;
		EnumMapping enumMapping3 = new EnumMapping();
		ShadersCollection shadersCollection4 = ShadersCollection.Chrome;
		EnumMapping enumMapping4 = new EnumMapping();
		ShadersCollection shadersCollection5 = ShadersCollection.CarbonFiber;
		EnumMapping enumMapping5 = new EnumMapping();
		ShadersCollection shadersCollection6 = ShadersCollection.Checkerboard;
		EnumMapping enumMapping6 = new EnumMapping();
		ShadersCollection shadersCollection7 = ShadersCollection.WoodGrain;
		EnumMapping enumMapping7 = new EnumMapping();
		ShadersCollection shadersCollection8 = ShadersCollection.Honeycomb;
		EnumMapping enumMapping8 = new EnumMapping();
		ShadersCollection shadersCollection9 = ShadersCollection.PerlinNoise;
		EnumMapping enumMapping9 = new EnumMapping();
		ShadersCollection shadersCollection10 = ShadersCollection.FineGrid;
		EnumMapping enumMapping10 = new EnumMapping();
		ShadersCollection shadersCollection11 = ShadersCollection.DiagonalGrid;
		EnumMapping enumMapping11 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		Type typeFromHandle2 = typeof(GaugeShapeType);
		EnumValuesExtension enumValuesExtension2 = new EnumValuesExtension();
		GaugeShapeType gaugeShapeType = GaugeShapeType.DefaultCircle;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping12 = new EnumMapping();
		GaugeShapeType gaugeShapeType2 = GaugeShapeType.DefaultCircleLeft;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping13 = new EnumMapping();
		GaugeShapeType gaugeShapeType3 = GaugeShapeType.DefaultCircleRight;
		TranslateExtension translateExtension4 = new TranslateExtension();
		EnumMapping enumMapping14 = new EnumMapping();
		GaugeShapeType gaugeShapeType4 = GaugeShapeType.HalfBottom;
		TranslateExtension translateExtension5 = new TranslateExtension();
		EnumMapping enumMapping15 = new EnumMapping();
		GaugeShapeType gaugeShapeType5 = GaugeShapeType.HalfTop;
		TranslateExtension translateExtension6 = new TranslateExtension();
		EnumMapping enumMapping16 = new EnumMapping();
		GaugeShapeType gaugeShapeType6 = GaugeShapeType.HalfLeft;
		TranslateExtension translateExtension7 = new TranslateExtension();
		EnumMapping enumMapping17 = new EnumMapping();
		GaugeShapeType gaugeShapeType7 = GaugeShapeType.HalfRight;
		TranslateExtension translateExtension8 = new TranslateExtension();
		EnumMapping enumMapping18 = new EnumMapping();
		GaugeShapeType gaugeShapeType8 = GaugeShapeType.ThreeFourth;
		TranslateExtension translateExtension9 = new TranslateExtension();
		EnumMapping enumMapping19 = new EnumMapping();
		EnumMappingConverter enumMappingConverter2 = new EnumMappingConverter();
		Type typeFromHandle3 = typeof(GaugeNeedleStyle);
		StaticExtension staticExtension = new StaticExtension();
		StaticExtension staticExtension2 = new StaticExtension();
		StaticExtension staticExtension3 = new StaticExtension();
		StaticExtension staticExtension4 = new StaticExtension();
		StaticExtension staticExtension5 = new StaticExtension();
		StaticExtension staticExtension6 = new StaticExtension();
		StaticExtension staticExtension7 = new StaticExtension();
		StaticExtension staticExtension8 = new StaticExtension();
		StaticExtension staticExtension9 = new StaticExtension();
		EnumValuesExtension enumValuesExtension3 = new EnumValuesExtension();
		GaugeNeedleStyle gaugeNeedleStyle = GaugeNeedleStyle.SwallowTail;
		TranslateExtension translateExtension10 = new TranslateExtension();
		EnumMapping enumMapping20 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle2 = GaugeNeedleStyle.Triangle;
		TranslateExtension translateExtension11 = new TranslateExtension();
		EnumMapping enumMapping21 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle3 = GaugeNeedleStyle.RectNoTail;
		TranslateExtension translateExtension12 = new TranslateExtension();
		EnumMapping enumMapping22 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle4 = GaugeNeedleStyle.RectWithTail;
		TranslateExtension translateExtension13 = new TranslateExtension();
		EnumMapping enumMapping23 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle5 = GaugeNeedleStyle.WithCounterweight;
		TranslateExtension translateExtension14 = new TranslateExtension();
		EnumMapping enumMapping24 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle6 = GaugeNeedleStyle.WithCounterweightV2;
		TranslateExtension translateExtension15 = new TranslateExtension();
		EnumMapping enumMapping25 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle7 = GaugeNeedleStyle.DropCounterweight;
		TranslateExtension translateExtension16 = new TranslateExtension();
		EnumMapping enumMapping26 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle8 = GaugeNeedleStyle.ProgressFill;
		TranslateExtension translateExtension17 = new TranslateExtension();
		EnumMapping enumMapping27 = new EnumMapping();
		GaugeNeedleStyle gaugeNeedleStyle9 = GaugeNeedleStyle.ProgressFillWithPointer;
		TranslateExtension translateExtension18 = new TranslateExtension();
		EnumMapping enumMapping28 = new EnumMapping();
		EnumMappingConverter enumMappingConverter3 = new EnumMappingConverter();
		GaugeNeedleStyleFillToTrueConverter gaugeNeedleStyleFillToTrueConverter = new GaugeNeedleStyleFillToTrueConverter();
		GaugeNeedleStyleFillWithPointerToTrueConverter gaugeNeedleStyleFillWithPointerToTrueConverter = new GaugeNeedleStyleFillWithPointerToTrueConverter();
		Double0_1To0_100Converter double0_1To0_100Converter = new Double0_1To0_100Converter();
		Type typeFromHandle4 = typeof(DashboardItemTitlePositions);
		EnumValuesExtension enumValuesExtension4 = new EnumValuesExtension();
		DashboardItemTitlePositions dashboardItemTitlePositions = DashboardItemTitlePositions.Top;
		TranslateExtension translateExtension19 = new TranslateExtension();
		EnumMapping enumMapping29 = new EnumMapping();
		DashboardItemTitlePositions dashboardItemTitlePositions2 = DashboardItemTitlePositions.Inside;
		TranslateExtension translateExtension20 = new TranslateExtension();
		EnumMapping enumMapping30 = new EnumMapping();
		DashboardItemTitlePositions dashboardItemTitlePositions3 = DashboardItemTitlePositions.Bottom;
		TranslateExtension translateExtension21 = new TranslateExtension();
		EnumMapping enumMapping31 = new EnumMapping();
		EnumMappingConverter enumMappingConverter4 = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension22 = new TranslateExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension23 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension26 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension28 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension29 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		TranslateExtension translateExtension30 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension31 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension32 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider = new SettingsNumericSlider();
		TranslateExtension translateExtension33 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension34 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension35 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider3 = new SettingsNumericSlider();
		TranslateExtension translateExtension36 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		TranslateExtension translateExtension37 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsPicker settingsPicker3 = new SettingsPicker();
		TranslateExtension translateExtension38 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsColorPicker settingsColorPicker2 = new SettingsColorPicker();
		TranslateExtension translateExtension39 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider4 = new SettingsNumericSlider();
		TranslateExtension translateExtension40 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsColorPicker settingsColorPicker3 = new SettingsColorPicker();
		TranslateExtension translateExtension41 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider5 = new SettingsNumericSlider();
		TranslateExtension translateExtension42 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider6 = new SettingsNumericSlider();
		TranslateExtension translateExtension43 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider7 = new SettingsNumericSlider();
		TranslateExtension translateExtension44 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider8 = new SettingsNumericSlider();
		TranslateExtension translateExtension45 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsColorPicker settingsColorPicker4 = new SettingsColorPicker();
		TranslateExtension translateExtension46 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsPicker settingsPicker4 = new SettingsPicker();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		TranslateExtension translateExtension47 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension48 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
		TranslateExtension translateExtension49 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsPicker settingsPicker5 = new SettingsPicker();
		TranslateExtension translateExtension50 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider9 = new SettingsNumericSlider();
		TranslateExtension translateExtension51 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider10 = new SettingsNumericSlider();
		TranslateExtension translateExtension52 = new TranslateExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider11 = new SettingsNumericSlider();
		TranslateExtension translateExtension53 = new TranslateExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		SettingsColorPicker settingsColorPicker5 = new SettingsColorPicker();
		TranslateExtension translateExtension54 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsPicker settingsPicker6 = new SettingsPicker();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		TranslateExtension translateExtension55 = new TranslateExtension();
		Label label6 = new Label();
		TranslateExtension translateExtension56 = new TranslateExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		BindingExtension bindingExtension33 = new BindingExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		TranslateExtension translateExtension57 = new TranslateExtension();
		BindingExtension bindingExtension34 = new BindingExtension();
		SettingsColorPicker settingsColorPicker6 = new SettingsColorPicker();
		TranslateExtension translateExtension58 = new TranslateExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension59 = new TranslateExtension();
		BindingExtension bindingExtension36 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		TranslateExtension translateExtension60 = new TranslateExtension();
		Label label7 = new Label();
		TranslateExtension translateExtension61 = new TranslateExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		BindingExtension bindingExtension38 = new BindingExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		TranslateExtension translateExtension62 = new TranslateExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		SettingsColorPicker settingsColorPicker7 = new SettingsColorPicker();
		TranslateExtension translateExtension63 = new TranslateExtension();
		BindingExtension bindingExtension40 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry6 = new SettingsNumericEntry();
		TranslateExtension translateExtension64 = new TranslateExtension();
		BindingExtension bindingExtension41 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry7 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		TranslateExtension translateExtension65 = new TranslateExtension();
		Label label8 = new Label();
		TranslateExtension translateExtension66 = new TranslateExtension();
		BindingExtension bindingExtension42 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		BindingExtension bindingExtension43 = new BindingExtension();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		TranslateExtension translateExtension67 = new TranslateExtension();
		BindingExtension bindingExtension44 = new BindingExtension();
		SettingsColorPicker settingsColorPicker8 = new SettingsColorPicker();
		TranslateExtension translateExtension68 = new TranslateExtension();
		BindingExtension bindingExtension45 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry8 = new SettingsNumericEntry();
		TranslateExtension translateExtension69 = new TranslateExtension();
		BindingExtension bindingExtension46 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry9 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		TranslateExtension translateExtension70 = new TranslateExtension();
		BindingExtension bindingExtension47 = new BindingExtension();
		BindingExtension bindingExtension48 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider12 = new SettingsNumericSlider();
		TranslateExtension translateExtension71 = new TranslateExtension();
		BindingExtension bindingExtension49 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension72 = new TranslateExtension();
		BindingExtension bindingExtension50 = new BindingExtension();
		SettingsColorPicker settingsColorPicker9 = new SettingsColorPicker();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		SectionCircularGauge sectionCircularGauge;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionCircularGauge = this) ?? new NameScope());
		NameScope.SetNameScope(sectionCircularGauge, nameScope);
		verticalStackLayout4.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsNumericSlider3.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		settingsColorPicker2.transientNamescope = nameScope;
		settingsNumericSlider4.transientNamescope = nameScope;
		settingsColorPicker3.transientNamescope = nameScope;
		settingsNumericSlider5.transientNamescope = nameScope;
		settingsNumericSlider6.transientNamescope = nameScope;
		settingsNumericSlider7.transientNamescope = nameScope;
		settingsNumericSlider8.transientNamescope = nameScope;
		settingsColorPicker4.transientNamescope = nameScope;
		settingsPicker4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsLongPicker.transientNamescope = nameScope;
		settingsPicker5.transientNamescope = nameScope;
		settingsNumericSlider9.transientNamescope = nameScope;
		settingsNumericSlider10.transientNamescope = nameScope;
		settingsNumericSlider11.transientNamescope = nameScope;
		settingsColorPicker5.transientNamescope = nameScope;
		settingsPicker6.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsColorPicker6.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		settingsColorPicker7.transientNamescope = nameScope;
		settingsNumericEntry6.transientNamescope = nameScope;
		settingsNumericEntry7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		settingsColorPicker8.transientNamescope = nameScope;
		settingsNumericEntry8.transientNamescope = nameScope;
		settingsNumericEntry9.transientNamescope = nameScope;
		settingsNumericSlider12.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsColorPicker9.transientNamescope = nameScope;
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = sectionCircularGauge;
		object obj;
		xamlServiceProvider.Add(typeFromHandle5, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver, typeof(SectionCircularGauge).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 10)));
		IEnumerable value = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		sectionCircularGauge.Resources.Add("ShadersValues", value);
		enumMapping.SetValue(EnumMapping.FromProperty, shadersCollection);
		translateExtension.Text = "DashboardItemEditor_ShaderNone";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, shadersCollection2);
		enumMapping2.SetValue(EnumMapping.ToProperty, "Aluminium");
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, shadersCollection3);
		enumMapping3.SetValue(EnumMapping.ToProperty, "Brushed Metal");
		enumMappingConverter.Mappings.Add(enumMapping3);
		enumMapping4.SetValue(EnumMapping.FromProperty, shadersCollection4);
		enumMapping4.SetValue(EnumMapping.ToProperty, "Chrome");
		enumMappingConverter.Mappings.Add(enumMapping4);
		enumMapping5.SetValue(EnumMapping.FromProperty, shadersCollection5);
		enumMapping5.SetValue(EnumMapping.ToProperty, "Carbon Fiber");
		enumMappingConverter.Mappings.Add(enumMapping5);
		enumMapping6.SetValue(EnumMapping.FromProperty, shadersCollection6);
		enumMapping6.SetValue(EnumMapping.ToProperty, "Checkerboard");
		enumMappingConverter.Mappings.Add(enumMapping6);
		enumMapping7.SetValue(EnumMapping.FromProperty, shadersCollection7);
		enumMapping7.SetValue(EnumMapping.ToProperty, "Wood Grain");
		enumMappingConverter.Mappings.Add(enumMapping7);
		enumMapping8.SetValue(EnumMapping.FromProperty, shadersCollection8);
		enumMapping8.SetValue(EnumMapping.ToProperty, "Honeycomb");
		enumMappingConverter.Mappings.Add(enumMapping8);
		enumMapping9.SetValue(EnumMapping.FromProperty, shadersCollection9);
		enumMapping9.SetValue(EnumMapping.ToProperty, "Perlin Noise");
		enumMappingConverter.Mappings.Add(enumMapping9);
		enumMapping10.SetValue(EnumMapping.FromProperty, shadersCollection10);
		enumMapping10.SetValue(EnumMapping.ToProperty, "Grid");
		enumMappingConverter.Mappings.Add(enumMapping10);
		enumMapping11.SetValue(EnumMapping.FromProperty, shadersCollection11);
		enumMapping11.SetValue(EnumMapping.ToProperty, "Diagonal Grid");
		enumMappingConverter.Mappings.Add(enumMapping11);
		sectionCircularGauge.Resources.Add("ShadersConverter", enumMappingConverter);
		enumValuesExtension2.EnumType = typeFromHandle2;
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = sectionCircularGauge;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle7, obj2 = new SimpleValueTargetProvider(array2, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider2.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SectionCircularGauge).Assembly));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 10)));
		IEnumerable value2 = ((IMarkupExtension<IEnumerable>)enumValuesExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		sectionCircularGauge.Resources.Add("GaugeShapeTypeValues", value2);
		enumMapping12.SetValue(EnumMapping.FromProperty, gaugeShapeType);
		translateExtension2.Text = "DashboardItemEditor_GaugeShapeType_DefaultCircle";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping12.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter2.Mappings.Add(enumMapping12);
		enumMapping13.SetValue(EnumMapping.FromProperty, gaugeShapeType2);
		translateExtension3.Text = "DashboardItemEditor_GaugeShapeType_DefaultCircleLeft";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping13.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter2.Mappings.Add(enumMapping13);
		enumMapping14.SetValue(EnumMapping.FromProperty, gaugeShapeType3);
		translateExtension4.Text = "DashboardItemEditor_GaugeShapeType_DefaultCircleRight";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		enumMapping14.SetBinding(EnumMapping.ToProperty, binding4);
		enumMappingConverter2.Mappings.Add(enumMapping14);
		enumMapping15.SetValue(EnumMapping.FromProperty, gaugeShapeType4);
		translateExtension5.Text = "DashboardItemEditor_GaugeShapeType_HalfBottom";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		enumMapping15.SetBinding(EnumMapping.ToProperty, binding5);
		enumMappingConverter2.Mappings.Add(enumMapping15);
		enumMapping16.SetValue(EnumMapping.FromProperty, gaugeShapeType5);
		translateExtension6.Text = "DashboardItemEditor_GaugeShapeType_HalfTop";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		enumMapping16.SetBinding(EnumMapping.ToProperty, binding6);
		enumMappingConverter2.Mappings.Add(enumMapping16);
		enumMapping17.SetValue(EnumMapping.FromProperty, gaugeShapeType6);
		translateExtension7.Text = "DashboardItemEditor_GaugeShapeType_HalfLeft";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		enumMapping17.SetBinding(EnumMapping.ToProperty, binding7);
		enumMappingConverter2.Mappings.Add(enumMapping17);
		enumMapping18.SetValue(EnumMapping.FromProperty, gaugeShapeType7);
		translateExtension8.Text = "DashboardItemEditor_GaugeShapeType_HalfRight";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		enumMapping18.SetBinding(EnumMapping.ToProperty, binding8);
		enumMappingConverter2.Mappings.Add(enumMapping18);
		enumMapping19.SetValue(EnumMapping.FromProperty, gaugeShapeType8);
		translateExtension9.Text = "DashboardItemEditor_GaugeShapeType_ThreeFourth";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		enumMapping19.SetBinding(EnumMapping.ToProperty, binding9);
		enumMappingConverter2.Mappings.Add(enumMapping19);
		sectionCircularGauge.Resources.Add("GaugeShapeTypeConverter", enumMappingConverter2);
		enumValuesExtension3.EnumType = typeFromHandle3;
		staticExtension.Member = "controls:GaugeNeedleStyle.SwallowTail";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver3.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider3.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SectionCircularGauge).Assembly));
		object item = ((IMarkupExtension)staticExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		enumValuesExtension3.Values.Add(item);
		staticExtension2.Member = "controls:GaugeNeedleStyle.Triangle";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver4.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider4.Add(typeFromHandle10, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SectionCircularGauge).Assembly));
		object item2 = ((IMarkupExtension)staticExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		enumValuesExtension3.Values.Add(item2);
		staticExtension3.Member = "controls:GaugeNeedleStyle.RectNoTail";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver5.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider5.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver5, typeof(SectionCircularGauge).Assembly));
		object item3 = ((IMarkupExtension)staticExtension3).ProvideValue((IServiceProvider)xamlServiceProvider5);
		enumValuesExtension3.Values.Add(item3);
		staticExtension4.Member = "controls:GaugeNeedleStyle.RectWithTail";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver6.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider6.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver6, typeof(SectionCircularGauge).Assembly));
		object item4 = ((IMarkupExtension)staticExtension4).ProvideValue((IServiceProvider)xamlServiceProvider6);
		enumValuesExtension3.Values.Add(item4);
		staticExtension5.Member = "controls:GaugeNeedleStyle.WithCounterweight";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver7.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider7.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver7, typeof(SectionCircularGauge).Assembly));
		object item5 = ((IMarkupExtension)staticExtension5).ProvideValue((IServiceProvider)xamlServiceProvider7);
		enumValuesExtension3.Values.Add(item5);
		staticExtension6.Member = "controls:GaugeNeedleStyle.WithCounterweightV2";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver8.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider8.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver8, typeof(SectionCircularGauge).Assembly));
		object item6 = ((IMarkupExtension)staticExtension6).ProvideValue((IServiceProvider)xamlServiceProvider8);
		enumValuesExtension3.Values.Add(item6);
		staticExtension7.Member = "controls:GaugeNeedleStyle.DropCounterweight";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
		xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver9.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver9.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider9.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver9, typeof(SectionCircularGauge).Assembly));
		object item7 = ((IMarkupExtension)staticExtension7).ProvideValue((IServiceProvider)xamlServiceProvider9);
		enumValuesExtension3.Values.Add(item7);
		staticExtension8.Member = "controls:GaugeNeedleStyle.ProgressFill";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
		xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver10.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver10.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider10.Add(typeFromHandle16, new XamlTypeResolver(xmlNamespaceResolver10, typeof(SectionCircularGauge).Assembly));
		object item8 = ((IMarkupExtension)staticExtension8).ProvideValue((IServiceProvider)xamlServiceProvider10);
		enumValuesExtension3.Values.Add(item8);
		staticExtension9.Member = "controls:GaugeNeedleStyle.ProgressFillWithPointer";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver11 = new XmlNamespaceResolver();
		xmlNamespaceResolver11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver11.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver11.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver11.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver11.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver11.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider11.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver11, typeof(SectionCircularGauge).Assembly));
		object item9 = ((IMarkupExtension)staticExtension9).ProvideValue((IServiceProvider)xamlServiceProvider11);
		enumValuesExtension3.Values.Add(item9);
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 1];
		array3[0] = sectionCircularGauge;
		object obj3;
		xamlServiceProvider12.Add(typeFromHandle18, obj3 = new SimpleValueTargetProvider(array3, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj3);
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver12 = new XmlNamespaceResolver();
		xmlNamespaceResolver12.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver12.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver12.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver12.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver12.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver12.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver12.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider12.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver12, typeof(SectionCircularGauge).Assembly));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 10)));
		IEnumerable value3 = ((IMarkupExtension<IEnumerable>)enumValuesExtension3).ProvideValue((IServiceProvider)xamlServiceProvider12);
		sectionCircularGauge.Resources.Add("GaugeNeedleStyleValues", value3);
		enumMapping20.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle);
		translateExtension10.Text = "DashboardItemEditor_GaugeNeedleStyle_SwallowTail";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		enumMapping20.SetBinding(EnumMapping.ToProperty, binding10);
		enumMappingConverter3.Mappings.Add(enumMapping20);
		enumMapping21.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle2);
		translateExtension11.Text = "DashboardItemEditor_GaugeNeedleStyle_Triangle";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		enumMapping21.SetBinding(EnumMapping.ToProperty, binding11);
		enumMappingConverter3.Mappings.Add(enumMapping21);
		enumMapping22.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle3);
		translateExtension12.Text = "DashboardItemEditor_GaugeNeedleStyle_RectNoTail";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		enumMapping22.SetBinding(EnumMapping.ToProperty, binding12);
		enumMappingConverter3.Mappings.Add(enumMapping22);
		enumMapping23.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle4);
		translateExtension13.Text = "DashboardItemEditor_GaugeNeedleStyle_RectWithTail";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		enumMapping23.SetBinding(EnumMapping.ToProperty, binding13);
		enumMappingConverter3.Mappings.Add(enumMapping23);
		enumMapping24.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle5);
		translateExtension14.Text = "DashboardItemEditor_GaugeNeedleStyle_WithCounterweight";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		enumMapping24.SetBinding(EnumMapping.ToProperty, binding14);
		enumMappingConverter3.Mappings.Add(enumMapping24);
		enumMapping25.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle6);
		translateExtension15.Text = "DashboardItemEditor_GaugeNeedleStyle_WithCounterweightV2";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		enumMapping25.SetBinding(EnumMapping.ToProperty, binding15);
		enumMappingConverter3.Mappings.Add(enumMapping25);
		enumMapping26.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle7);
		translateExtension16.Text = "DashboardItemEditor_GaugeNeedleStyle_DropCounterweight";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		enumMapping26.SetBinding(EnumMapping.ToProperty, binding16);
		enumMappingConverter3.Mappings.Add(enumMapping26);
		enumMapping27.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle8);
		translateExtension17.Text = "DashboardItemEditor_GaugeNeedleStyle_ProgressFill";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		enumMapping27.SetBinding(EnumMapping.ToProperty, binding17);
		enumMappingConverter3.Mappings.Add(enumMapping27);
		enumMapping28.SetValue(EnumMapping.FromProperty, gaugeNeedleStyle9);
		translateExtension18.Text = "DashboardItemEditor_GaugeNeedleStyle_ProgressFillWithPointer";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		enumMapping28.SetBinding(EnumMapping.ToProperty, binding18);
		enumMappingConverter3.Mappings.Add(enumMapping28);
		sectionCircularGauge.Resources.Add("GaugeNeedleStyleConverter", enumMappingConverter3);
		sectionCircularGauge.Resources.Add("GaugeNeedleStyleFillToTrueConverter", gaugeNeedleStyleFillToTrueConverter);
		sectionCircularGauge.Resources.Add("GaugeNeedleStyleFillWithPointerToTrueConverter", gaugeNeedleStyleFillWithPointerToTrueConverter);
		sectionCircularGauge.Resources.Add("Double0_1To0_100Converter", double0_1To0_100Converter);
		enumValuesExtension4.EnumType = typeFromHandle4;
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 1];
		array4[0] = sectionCircularGauge;
		object obj4;
		xamlServiceProvider13.Add(typeFromHandle20, obj4 = new SimpleValueTargetProvider(array4, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj4);
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver13 = new XmlNamespaceResolver();
		xmlNamespaceResolver13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver13.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver13.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver13.Add("dashVm", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver13.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver13.Add("vm", "clr-namespace:CarScannerMaui.ViewModels");
		xamlServiceProvider13.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver13, typeof(SectionCircularGauge).Assembly));
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 10)));
		IEnumerable value4 = ((IMarkupExtension<IEnumerable>)enumValuesExtension4).ProvideValue((IServiceProvider)xamlServiceProvider13);
		sectionCircularGauge.Resources.Add("DashboardItemTitlePositionsValues", value4);
		enumMapping29.SetValue(EnumMapping.FromProperty, dashboardItemTitlePositions);
		translateExtension19.Text = "DashboardItemEditor_Top";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		enumMapping29.SetBinding(EnumMapping.ToProperty, binding19);
		enumMappingConverter4.Mappings.Add(enumMapping29);
		enumMapping30.SetValue(EnumMapping.FromProperty, dashboardItemTitlePositions2);
		translateExtension20.Text = "DashboardItemEditor_Inside";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		enumMapping30.SetBinding(EnumMapping.ToProperty, binding20);
		enumMappingConverter4.Mappings.Add(enumMapping30);
		enumMapping31.SetValue(EnumMapping.FromProperty, dashboardItemTitlePositions3);
		translateExtension21.Text = "DashboardItemEditor_Bottom";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		enumMapping31.SetBinding(EnumMapping.ToProperty, binding21);
		enumMappingConverter4.Mappings.Add(enumMapping31);
		sectionCircularGauge.Resources.Add("DashboardItemTitlePositionsConverter", enumMappingConverter4);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 2];
		array5[0] = verticalStackLayout4;
		array5[1] = sectionCircularGauge;
		object obj5;
		xamlServiceProvider14.Add(typeFromHandle22, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 26)));
		object obj6 = staticResourceExtension32.ProvideValue(xamlServiceProvider14);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = label;
		array6[1] = verticalStackLayout4;
		array6[2] = sectionCircularGauge;
		object obj7;
		xamlServiceProvider15.Add(typeFromHandle23, obj7 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 16)));
		object obj8 = staticResourceExtension33.ProvideValue(xamlServiceProvider15);
		label.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension22.Text = "DashboardItemEditor_GaugeOptions";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding22);
		verticalStackLayout4.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = label2;
		array7[1] = verticalStackLayout4;
		array7[2] = sectionCircularGauge;
		object obj9;
		xamlServiceProvider16.Add(typeFromHandle24, obj9 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 16)));
		object obj10 = staticResourceExtension34.ProvideValue(xamlServiceProvider16);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension23.Text = "DashboardItemEditor_ChartMinAndMax";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding23);
		verticalStackLayout4.Children.Add(label2);
		translateExtension24.Text = "DashboardItemEditor_Minimum";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding24);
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
		translateExtension25.Text = "DashboardItemEditor_Maximum";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding25);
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
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = label3;
		array8[1] = verticalStackLayout4;
		array8[2] = sectionCircularGauge;
		object obj11;
		xamlServiceProvider17.Add(typeFromHandle25, obj11 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 16)));
		object obj12 = staticResourceExtension35.ProvideValue(xamlServiceProvider17);
		label3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension26.Text = "DashboardItemEditor_Interval";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding26);
		verticalStackLayout4.Children.Add(label3);
		translateExtension27.Text = "DashboardItemEditor_Automatic";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding27);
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
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 3];
		array9[0] = settingsRadioItem;
		array9[1] = verticalStackLayout4;
		array9[2] = sectionCircularGauge;
		object obj13;
		xamlServiceProvider18.Add(typeFromHandle26, obj13 = new SimpleValueTargetProvider(array9, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 13)));
		object obj14 = staticResourceExtension36.ProvideValue(xamlServiceProvider18);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		verticalStackLayout4.Children.Add(settingsRadioItem);
		translateExtension28.Text = "DashboardItemEditor_Fixed";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding28);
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
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = settingsRadioItem2;
		array10[1] = verticalStackLayout4;
		array10[2] = sectionCircularGauge;
		object obj15;
		xamlServiceProvider19.Add(typeFromHandle27, obj15 = new SimpleValueTargetProvider(array10, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(101, 13)));
		object obj16 = staticResourceExtension37.ProvideValue(xamlServiceProvider19);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		verticalStackLayout4.Children.Add(settingsRadioItem2);
		translateExtension29.Text = "DashboardItemEditor_FixedInterval";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding29);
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
		settingsNumericEntry3.PropertyChanged += sectionCircularGauge.ElementVisible_PropertyChanged;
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
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 3];
		array11[0] = label4;
		array11[1] = verticalStackLayout4;
		array11[2] = sectionCircularGauge;
		object obj17;
		xamlServiceProvider20.Add(typeFromHandle28, obj17 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(112, 16)));
		object obj18 = staticResourceExtension38.ProvideValue(xamlServiceProvider20);
		label4.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension30.Text = "DashboardItemEditor_Scale";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding30);
		verticalStackLayout4.Children.Add(label4);
		translateExtension31.Text = "DashboardItemEditor_ScaleShape";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding31);
		staticResourceExtension8.Key = "GaugeShapeTypeConverter";
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter2);
		staticResourceExtension9.Key = "GaugeShapeTypeValues";
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "GaugeShapeType";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, GaugeShapeType>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeShapeType, true) : default((GaugeShapeType, bool)), (DashboardItemViewModel P_0, GaugeShapeType P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeShapeType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeShapeType")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding7);
		verticalStackLayout4.Children.Add(settingsPicker);
		translateExtension32.Text = "DashboardItemEditor_GaugeTextXOffset";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding32);
		settingsNumericSlider.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("-100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		bindingExtension8.Path = "GaugeTextXOffset";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeTextXOffset, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeTextXOffset = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeTextXOffset")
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
		settingsNumericSlider.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding8);
		verticalStackLayout4.Children.Add(settingsNumericSlider);
		translateExtension33.Text = "DashboardItemEditor_GaugeTextYOffset";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding33);
		settingsNumericSlider2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("-100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		bindingExtension9.Path = "GaugeTextYOffset";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeTextYOffset, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeTextYOffset = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeTextYOffset")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding9);
		verticalStackLayout4.Children.Add(settingsNumericSlider2);
		translateExtension34.Text = "DashboardItemEditor_TitlePosition";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding34);
		staticResourceExtension10.Key = "DashboardItemTitlePositionsConverter";
		settingsPicker2.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter4);
		staticResourceExtension11.Key = "DashboardItemTitlePositionsValues";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value4);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "DashboardItemTitlePosition";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTitlePositions>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DashboardItemTitlePosition, true) : default((DashboardItemTitlePositions, bool)), (DashboardItemViewModel P_0, DashboardItemTitlePositions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardItemTitlePosition = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DashboardItemTitlePosition")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding10);
		verticalStackLayout4.Children.Add(settingsPicker2);
		translateExtension35.Text = "DashboardItemEditor_ScaleThickness";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension35).ProvideValue((IServiceProvider)null);
		settingsNumericSlider3.SetBinding(SettingsEntryItemBase.TitleProperty, binding35);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericSlider3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericSlider3.SetValue(minimumProperty3, result6);
		settingsNumericSlider3.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "CiruclarGaugeRimWidth";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CiruclarGaugeRimWidth, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CiruclarGaugeRimWidth = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CiruclarGaugeRimWidth")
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
		settingsNumericSlider3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding11);
		verticalStackLayout4.Children.Add(settingsNumericSlider3);
		translateExtension36.Text = "DashboardItemEditor_GaugeRimColor";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension36).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding36);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "GaugeRimColor";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRimColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRimColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRimColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding12);
		verticalStackLayout4.Children.Add(settingsColorPicker);
		translateExtension37.Text = "DashboardItemEditor_ScaleShaderStyle";
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)translateExtension37).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding37);
		staticResourceExtension12.Key = "ShadersConverter";
		settingsPicker3.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension13.Key = "ShadersValues";
		settingsPicker3.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "GaugeRimShader";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, ShadersCollection>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRimShader, true) : default((ShadersCollection, bool)), (DashboardItemViewModel P_0, ShadersCollection P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRimShader = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRimShader")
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
		settingsPicker3.SetBinding(SettingsPicker.ValueProperty, typedBinding13);
		verticalStackLayout4.Children.Add(settingsPicker3);
		translateExtension38.Text = "DashboardItemEditor_GaugeLabelsColor";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension38).ProvideValue((IServiceProvider)null);
		settingsColorPicker2.SetBinding(SettingsItemBase.TitleProperty, binding38);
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
		translateExtension39.Text = "DashboardItemEditor_ScaleLabelFontSize";
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)translateExtension39).ProvideValue((IServiceProvider)null);
		settingsNumericSlider4.SetBinding(SettingsEntryItemBase.TitleProperty, binding39);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("64", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericSlider4.SetValue(maximumProperty4, result7);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericSlider4.SetValue(minimumProperty4, result8);
		settingsNumericSlider4.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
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
		settingsNumericSlider4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding15);
		verticalStackLayout4.Children.Add(settingsNumericSlider4);
		translateExtension40.Text = "DashboardItemEditor_GaugeTicksColor";
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)translateExtension40).ProvideValue((IServiceProvider)null);
		settingsColorPicker3.SetBinding(SettingsItemBase.TitleProperty, binding40);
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
		translateExtension41.Text = "DashboardItemEditor_GaugeTickLength";
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)translateExtension41).ProvideValue((IServiceProvider)null);
		settingsNumericSlider5.SetBinding(SettingsEntryItemBase.TitleProperty, binding41);
		settingsNumericSlider5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty5 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("500", NumberStyles.Number, CultureInfo.InvariantCulture, out var result9);
		settingsNumericSlider5.SetValue(maximumProperty5, result9);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result10);
		settingsNumericSlider5.SetValue(minimumProperty5, result10);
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
		settingsNumericSlider5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding17);
		verticalStackLayout4.Children.Add(settingsNumericSlider5);
		translateExtension42.Text = "DashboardItemEditor_GaugeTickThickness";
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)translateExtension42).ProvideValue((IServiceProvider)null);
		settingsNumericSlider6.SetBinding(SettingsEntryItemBase.TitleProperty, binding42);
		settingsNumericSlider6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 2);
		BindableProperty maximumProperty6 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result11);
		settingsNumericSlider6.SetValue(maximumProperty6, result11);
		BindableProperty minimumProperty6 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result12);
		settingsNumericSlider6.SetValue(minimumProperty6, result12);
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
		settingsNumericSlider6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding18);
		verticalStackLayout4.Children.Add(settingsNumericSlider6);
		translateExtension43.Text = "DashboardItemEditor_GaugeMinorTicksCount";
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)translateExtension43).ProvideValue((IServiceProvider)null);
		settingsNumericSlider7.SetBinding(SettingsEntryItemBase.TitleProperty, binding43);
		settingsNumericSlider7.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty7 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("10", NumberStyles.Number, CultureInfo.InvariantCulture, out var result13);
		settingsNumericSlider7.SetValue(maximumProperty7, result13);
		BindableProperty minimumProperty7 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result14);
		settingsNumericSlider7.SetValue(minimumProperty7, result14);
		bindingExtension19.Path = "GaugeMinorTicksCount";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeMinorTicksCount, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeMinorTicksCount = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeMinorTicksCount")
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
		settingsNumericSlider7.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding19);
		verticalStackLayout4.Children.Add(settingsNumericSlider7);
		translateExtension44.Text = "DashboardItemEditor_GaugeLabelGapFactor";
		BindingBase binding44 = ((IMarkupExtension<BindingBase>)translateExtension44).ProvideValue((IServiceProvider)null);
		settingsNumericSlider8.SetBinding(SettingsEntryItemBase.TitleProperty, binding44);
		settingsNumericSlider8.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 2);
		BindableProperty maximumProperty8 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("4", NumberStyles.Number, CultureInfo.InvariantCulture, out var result15);
		settingsNumericSlider8.SetValue(maximumProperty8, result15);
		BindableProperty minimumProperty8 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result16);
		settingsNumericSlider8.SetValue(minimumProperty8, result16);
		bindingExtension20.Path = "GaugeLabelGapFactor";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelGapFactor, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeLabelGapFactor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelGapFactor")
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
		settingsNumericSlider8.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding20);
		verticalStackLayout4.Children.Add(settingsNumericSlider8);
		translateExtension45.Text = "DashboardItemEditor_GaugeInnerBackground";
		BindingBase binding45 = ((IMarkupExtension<BindingBase>)translateExtension45).ProvideValue((IServiceProvider)null);
		settingsColorPicker4.SetBinding(SettingsItemBase.TitleProperty, binding45);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "GaugeInnerBackgroundColor";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeInnerBackgroundColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeInnerBackgroundColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeInnerBackgroundColor")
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
		settingsColorPicker4.SetBinding(SettingsColorPicker.ValueProperty, typedBinding21);
		verticalStackLayout4.Children.Add(settingsColorPicker4);
		translateExtension46.Text = "DashboardItemEditor_GaugeInnerBackgroundShaderStyle";
		BindingBase binding46 = ((IMarkupExtension<BindingBase>)translateExtension46).ProvideValue((IServiceProvider)null);
		settingsPicker4.SetBinding(SettingsItemBase.TitleProperty, binding46);
		staticResourceExtension14.Key = "ShadersConverter";
		settingsPicker4.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension15.Key = "ShadersValues";
		settingsPicker4.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "GaugeInnerBackgroundShader";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, ShadersCollection>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeInnerBackgroundShader, true) : default((ShadersCollection, bool)), (DashboardItemViewModel P_0, ShadersCollection P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeInnerBackgroundShader = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeInnerBackgroundShader")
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
		settingsPicker4.SetBinding(SettingsPicker.ValueProperty, typedBinding22);
		verticalStackLayout4.Children.Add(settingsPicker4);
		staticResourceExtension16.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 3];
		array12[0] = label5;
		array12[1] = verticalStackLayout4;
		array12[2] = sectionCircularGauge;
		object obj19;
		xamlServiceProvider21.Add(typeFromHandle29, obj19 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider21.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider21.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(205, 16)));
		object obj20 = staticResourceExtension39.ProvideValue(xamlServiceProvider21);
		label5.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		translateExtension47.Text = "DashboardItemEditor_GaugePointerShape";
		BindingBase binding47 = ((IMarkupExtension<BindingBase>)translateExtension47).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding47);
		verticalStackLayout4.Children.Add(label5);
		translateExtension48.Text = "DashboardItemEditor_GaugePointerShape";
		BindingBase binding48 = ((IMarkupExtension<BindingBase>)translateExtension48).ProvideValue((IServiceProvider)null);
		settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding48);
		staticResourceExtension17.Key = "GaugeNeedleStyleConverter";
		settingsLongPicker.SetValue(SettingsLongPicker.ItemDisplayConverterProperty, enumMappingConverter3);
		staticResourceExtension18.Key = "GaugeNeedleStyleValues";
		settingsLongPicker.SetValue(SettingsLongPicker.ItemsSourceProperty, value3);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "GaugeNeedleStyle";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, GaugeNeedleStyle>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeNeedleStyle, true) : default((GaugeNeedleStyle, bool)), (DashboardItemViewModel P_0, GaugeNeedleStyle P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeNeedleStyle = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeNeedleStyle")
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
		settingsLongPicker.SetBinding(SettingsLongPicker.ValueProperty, typedBinding23);
		verticalStackLayout4.Children.Add(settingsLongPicker);
		translateExtension49.Text = "DashboardItemEditor_GaugePointerShaderStyle";
		BindingBase binding49 = ((IMarkupExtension<BindingBase>)translateExtension49).ProvideValue((IServiceProvider)null);
		settingsPicker5.SetBinding(SettingsItemBase.TitleProperty, binding49);
		staticResourceExtension19.Key = "ShadersConverter";
		settingsPicker5.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension20.Key = "ShadersValues";
		settingsPicker5.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "GaugeNeedleShader";
		bindingExtension24.TypedBinding = new TypedBinding<DashboardItemViewModel, ShadersCollection>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeNeedleShader, true) : default((ShadersCollection, bool)), (DashboardItemViewModel P_0, ShadersCollection P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeNeedleShader = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeNeedleShader")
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
		settingsPicker5.SetBinding(SettingsPicker.ValueProperty, typedBinding24);
		verticalStackLayout4.Children.Add(settingsPicker5);
		translateExtension50.Text = "DashboardItemEditor_GaugeFillPointerThickness";
		BindingBase binding50 = ((IMarkupExtension<BindingBase>)translateExtension50).ProvideValue((IServiceProvider)null);
		settingsNumericSlider9.SetBinding(SettingsEntryItemBase.TitleProperty, binding50);
		bindingExtension25.Mode = BindingMode.OneWay;
		staticResourceExtension21.Key = "GaugeNeedleStyleFillToTrueConverter";
		bindingExtension25.Converter = gaugeNeedleStyleFillToTrueConverter;
		bindingExtension25.Path = "GaugeNeedleStyle";
		bindingExtension25.TypedBinding = new TypedBinding<DashboardItemViewModel, GaugeNeedleStyle>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeNeedleStyle, true) : default((GaugeNeedleStyle, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeNeedleStyle")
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
		settingsNumericSlider9.SetBinding(VisualElement.IsVisibleProperty, typedBinding25);
		BindableProperty maximumProperty9 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result17);
		settingsNumericSlider9.SetValue(maximumProperty9, result17);
		BindableProperty minimumProperty9 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result18);
		settingsNumericSlider9.SetValue(minimumProperty9, result18);
		settingsNumericSlider9.PropertyChanged += sectionCircularGauge.ElementVisible_PropertyChanged;
		settingsNumericSlider9.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "CiruclarGaugePointerWidth";
		bindingExtension26.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CiruclarGaugePointerWidth, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CiruclarGaugePointerWidth = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CiruclarGaugePointerWidth")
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
		settingsNumericSlider9.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding26);
		verticalStackLayout4.Children.Add(settingsNumericSlider9);
		translateExtension51.Text = "DashboardItemEditor_GaugeProgressFillWithPointerLength";
		BindingBase binding51 = ((IMarkupExtension<BindingBase>)translateExtension51).ProvideValue((IServiceProvider)null);
		settingsNumericSlider10.SetBinding(SettingsEntryItemBase.TitleProperty, binding51);
		bindingExtension27.Mode = BindingMode.OneWay;
		staticResourceExtension22.Key = "GaugeNeedleStyleFillWithPointerToTrueConverter";
		bindingExtension27.Converter = gaugeNeedleStyleFillWithPointerToTrueConverter;
		bindingExtension27.Path = "GaugeNeedleStyle";
		bindingExtension27.TypedBinding = new TypedBinding<DashboardItemViewModel, GaugeNeedleStyle>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeNeedleStyle, true) : default((GaugeNeedleStyle, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeNeedleStyle")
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
		settingsNumericSlider10.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		BindableProperty maximumProperty10 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result19);
		settingsNumericSlider10.SetValue(maximumProperty10, result19);
		BindableProperty minimumProperty10 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result20);
		settingsNumericSlider10.SetValue(minimumProperty10, result20);
		settingsNumericSlider10.PropertyChanged += sectionCircularGauge.ElementVisible_PropertyChanged;
		settingsNumericSlider10.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension28.Mode = BindingMode.TwoWay;
		staticResourceExtension23.Key = "Double0_1To0_100Converter";
		bindingExtension28.Converter = double0_1To0_100Converter;
		bindingExtension28.Path = "ProgressFillWithPointerLength";
		bindingExtension28.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ProgressFillWithPointerLength, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ProgressFillWithPointerLength = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ProgressFillWithPointerLength")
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
		settingsNumericSlider10.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding28);
		verticalStackLayout4.Children.Add(settingsNumericSlider10);
		translateExtension52.Text = "DashboardItemEditor_GaugeKnobWidth";
		BindingBase binding52 = ((IMarkupExtension<BindingBase>)translateExtension52).ProvideValue((IServiceProvider)null);
		settingsNumericSlider11.SetBinding(SettingsEntryItemBase.TitleProperty, binding52);
		BindableProperty maximumProperty11 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("200", NumberStyles.Number, CultureInfo.InvariantCulture, out var result21);
		settingsNumericSlider11.SetValue(maximumProperty11, result21);
		BindableProperty minimumProperty11 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result22);
		settingsNumericSlider11.SetValue(minimumProperty11, result22);
		settingsNumericSlider11.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension29.Mode = BindingMode.TwoWay;
		bindingExtension29.Path = "GaugeNeedleKnobWidthRatio";
		bindingExtension29.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeNeedleKnobWidthRatio, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeNeedleKnobWidthRatio = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeNeedleKnobWidthRatio")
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
		settingsNumericSlider11.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding29);
		verticalStackLayout4.Children.Add(settingsNumericSlider11);
		translateExtension53.Text = "DashboardItemEditor_GaugeKnobColor";
		BindingBase binding53 = ((IMarkupExtension<BindingBase>)translateExtension53).ProvideValue((IServiceProvider)null);
		settingsColorPicker5.SetBinding(SettingsItemBase.TitleProperty, binding53);
		bindingExtension30.Mode = BindingMode.TwoWay;
		bindingExtension30.Path = "GaugeKnobColor";
		bindingExtension30.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeKnobColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeKnobColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeKnobColor")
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
		settingsColorPicker5.SetBinding(SettingsColorPicker.ValueProperty, typedBinding30);
		verticalStackLayout4.Children.Add(settingsColorPicker5);
		translateExtension54.Text = "DashboardItemEditor_GaugeKnobShaderStyle";
		BindingBase binding54 = ((IMarkupExtension<BindingBase>)translateExtension54).ProvideValue((IServiceProvider)null);
		settingsPicker6.SetBinding(SettingsItemBase.TitleProperty, binding54);
		staticResourceExtension24.Key = "ShadersConverter";
		settingsPicker6.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension25.Key = "ShadersValues";
		settingsPicker6.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension31.Mode = BindingMode.TwoWay;
		bindingExtension31.Path = "GaugeKnobShader";
		bindingExtension31.TypedBinding = new TypedBinding<DashboardItemViewModel, ShadersCollection>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeKnobShader, true) : default((ShadersCollection, bool)), (DashboardItemViewModel P_0, ShadersCollection P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeKnobShader = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeKnobShader")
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
		settingsPicker6.SetBinding(SettingsPicker.ValueProperty, typedBinding31);
		verticalStackLayout4.Children.Add(settingsPicker6);
		staticResourceExtension26.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 3];
		array13[0] = label6;
		array13[1] = verticalStackLayout4;
		array13[2] = sectionCircularGauge;
		object obj21;
		xamlServiceProvider22.Add(typeFromHandle30, obj21 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 16)));
		object obj22 = staticResourceExtension40.ProvideValue(xamlServiceProvider22);
		label6.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension55.Text = "DashboardItemEditor_BlueLine";
		BindingBase binding55 = ((IMarkupExtension<BindingBase>)translateExtension55).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding55);
		verticalStackLayout4.Children.Add(label6);
		translateExtension56.Text = "DashboardItemEditor_GaugeShowBlueLine";
		BindingBase binding56 = ((IMarkupExtension<BindingBase>)translateExtension56).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding56);
		bindingExtension32.Mode = BindingMode.TwoWay;
		bindingExtension32.Path = "GaugeBlueRangeVisible";
		bindingExtension32.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeVisible, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeVisible = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeVisible")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding32);
		verticalStackLayout4.Children.Add(settingsCheckBox);
		bindingExtension33.Mode = BindingMode.OneWay;
		bindingExtension33.Path = "GaugeBlueRangeVisible";
		bindingExtension33.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeVisible")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding33);
		verticalStackLayout.PropertyChanged += sectionCircularGauge.ElementVisible_PropertyChanged;
		staticResourceExtension27.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 3];
		array14[0] = verticalStackLayout;
		array14[1] = verticalStackLayout4;
		array14[2] = sectionCircularGauge;
		object obj23;
		xamlServiceProvider23.Add(typeFromHandle31, obj23 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(256, 13)));
		object obj24 = staticResourceExtension41.ProvideValue(xamlServiceProvider23);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		translateExtension57.Text = "DashboardItemEditor_GaugeBlueLineColor";
		BindingBase binding57 = ((IMarkupExtension<BindingBase>)translateExtension57).ProvideValue((IServiceProvider)null);
		settingsColorPicker6.SetBinding(SettingsItemBase.TitleProperty, binding57);
		bindingExtension34.Mode = BindingMode.TwoWay;
		bindingExtension34.Path = "GaugeBlueRangeColor";
		bindingExtension34.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeColor")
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
		settingsColorPicker6.SetBinding(SettingsColorPicker.ValueProperty, typedBinding34);
		verticalStackLayout.Children.Add(settingsColorPicker6);
		translateExtension58.Text = "DashboardItemEditor_GaugeBlueLineStart";
		BindingBase binding58 = ((IMarkupExtension<BindingBase>)translateExtension58).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding58);
		bindingExtension35.Path = "GaugeBlueRangeStartValue";
		bindingExtension35.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeStartValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeStartValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeStartValue")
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding35);
		verticalStackLayout.Children.Add(settingsNumericEntry4);
		translateExtension59.Text = "DashboardItemEditor_GaugeBlueLineFinish";
		BindingBase binding59 = ((IMarkupExtension<BindingBase>)translateExtension59).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding59);
		bindingExtension36.Path = "GaugeBlueRangeEndValue";
		bindingExtension36.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeBlueRangeEndValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeBlueRangeEndValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeBlueRangeEndValue")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding36);
		verticalStackLayout.Children.Add(settingsNumericEntry5);
		verticalStackLayout4.Children.Add(verticalStackLayout);
		staticResourceExtension28.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 3];
		array15[0] = label7;
		array15[1] = verticalStackLayout4;
		array15[2] = sectionCircularGauge;
		object obj25;
		xamlServiceProvider24.Add(typeFromHandle32, obj25 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(262, 16)));
		object obj26 = staticResourceExtension42.ProvideValue(xamlServiceProvider24);
		label7.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		translateExtension60.Text = "DashboardItemEditor_GreenLine";
		BindingBase binding60 = ((IMarkupExtension<BindingBase>)translateExtension60).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding60);
		verticalStackLayout4.Children.Add(label7);
		translateExtension61.Text = "DashboardItemEditor_GaugeShowGreenLine";
		BindingBase binding61 = ((IMarkupExtension<BindingBase>)translateExtension61).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding61);
		bindingExtension37.Mode = BindingMode.TwoWay;
		bindingExtension37.Path = "GaugeGreenRangeVisible";
		bindingExtension37.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeVisible, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeVisible = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeVisible")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding37);
		verticalStackLayout4.Children.Add(settingsCheckBox2);
		bindingExtension38.Mode = BindingMode.OneWay;
		bindingExtension38.Path = "GaugeGreenRangeVisible";
		bindingExtension38.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeVisible")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding38);
		verticalStackLayout2.PropertyChanged += sectionCircularGauge.ElementVisible_PropertyChanged;
		staticResourceExtension29.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 3];
		array16[0] = verticalStackLayout2;
		array16[1] = verticalStackLayout4;
		array16[2] = sectionCircularGauge;
		object obj27;
		xamlServiceProvider25.Add(typeFromHandle33, obj27 = new SimpleValueTargetProvider(array16, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(267, 13)));
		object obj28 = staticResourceExtension43.ProvideValue(xamlServiceProvider25);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		translateExtension62.Text = "DashboardItemEditor_GaugeGreenLineColor";
		BindingBase binding62 = ((IMarkupExtension<BindingBase>)translateExtension62).ProvideValue((IServiceProvider)null);
		settingsColorPicker7.SetBinding(SettingsItemBase.TitleProperty, binding62);
		bindingExtension39.Mode = BindingMode.TwoWay;
		bindingExtension39.Path = "GaugeGreenRangeColor";
		bindingExtension39.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeColor")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding39 = bindingExtension39.TypedBinding;
		settingsColorPicker7.SetBinding(SettingsColorPicker.ValueProperty, typedBinding39);
		verticalStackLayout2.Children.Add(settingsColorPicker7);
		translateExtension63.Text = "DashboardItemEditor_GaugeGreenLineStart";
		BindingBase binding63 = ((IMarkupExtension<BindingBase>)translateExtension63).ProvideValue((IServiceProvider)null);
		settingsNumericEntry6.SetBinding(SettingsEntryItemBase.TitleProperty, binding63);
		bindingExtension40.Path = "GaugeGreenRangeStartValue";
		bindingExtension40.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeStartValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeStartValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeStartValue")
		});
		bindingExtension40.TypedBinding.Mode = bindingExtension40.Mode;
		bindingExtension40.TypedBinding.Converter = bindingExtension40.Converter;
		bindingExtension40.TypedBinding.ConverterParameter = bindingExtension40.ConverterParameter;
		bindingExtension40.TypedBinding.StringFormat = bindingExtension40.StringFormat;
		bindingExtension40.TypedBinding.Source = bindingExtension40.Source;
		bindingExtension40.TypedBinding.UpdateSourceEventName = bindingExtension40.UpdateSourceEventName;
		bindingExtension40.TypedBinding.FallbackValue = bindingExtension40.FallbackValue;
		bindingExtension40.TypedBinding.TargetNullValue = bindingExtension40.TargetNullValue;
		BindingBase typedBinding40 = bindingExtension40.TypedBinding;
		settingsNumericEntry6.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding40);
		verticalStackLayout2.Children.Add(settingsNumericEntry6);
		translateExtension64.Text = "DashboardItemEditor_GaugeGreenLineFinish";
		BindingBase binding64 = ((IMarkupExtension<BindingBase>)translateExtension64).ProvideValue((IServiceProvider)null);
		settingsNumericEntry7.SetBinding(SettingsEntryItemBase.TitleProperty, binding64);
		bindingExtension41.Path = "GaugeGreenRangeEndValue";
		bindingExtension41.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeGreenRangeEndValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeGreenRangeEndValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeGreenRangeEndValue")
		});
		bindingExtension41.TypedBinding.Mode = bindingExtension41.Mode;
		bindingExtension41.TypedBinding.Converter = bindingExtension41.Converter;
		bindingExtension41.TypedBinding.ConverterParameter = bindingExtension41.ConverterParameter;
		bindingExtension41.TypedBinding.StringFormat = bindingExtension41.StringFormat;
		bindingExtension41.TypedBinding.Source = bindingExtension41.Source;
		bindingExtension41.TypedBinding.UpdateSourceEventName = bindingExtension41.UpdateSourceEventName;
		bindingExtension41.TypedBinding.FallbackValue = bindingExtension41.FallbackValue;
		bindingExtension41.TypedBinding.TargetNullValue = bindingExtension41.TargetNullValue;
		BindingBase typedBinding41 = bindingExtension41.TypedBinding;
		settingsNumericEntry7.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding41);
		verticalStackLayout2.Children.Add(settingsNumericEntry7);
		verticalStackLayout4.Children.Add(verticalStackLayout2);
		staticResourceExtension30.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 3];
		array17[0] = label8;
		array17[1] = verticalStackLayout4;
		array17[2] = sectionCircularGauge;
		object obj29;
		xamlServiceProvider26.Add(typeFromHandle34, obj29 = new SimpleValueTargetProvider(array17, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(273, 16)));
		object obj30 = staticResourceExtension44.ProvideValue(xamlServiceProvider26);
		label8.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		translateExtension65.Text = "DashboardItemEditor_RedLine";
		BindingBase binding65 = ((IMarkupExtension<BindingBase>)translateExtension65).ProvideValue((IServiceProvider)null);
		label8.SetBinding(Label.TextProperty, binding65);
		verticalStackLayout4.Children.Add(label8);
		translateExtension66.Text = "DashboardItemEditor_GaugeShowRedLine";
		BindingBase binding66 = ((IMarkupExtension<BindingBase>)translateExtension66).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding66);
		bindingExtension42.Mode = BindingMode.TwoWay;
		bindingExtension42.Path = "GaugeRedRangeVisible";
		bindingExtension42.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeVisible, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeVisible = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeVisible")
		});
		bindingExtension42.TypedBinding.Mode = bindingExtension42.Mode;
		bindingExtension42.TypedBinding.Converter = bindingExtension42.Converter;
		bindingExtension42.TypedBinding.ConverterParameter = bindingExtension42.ConverterParameter;
		bindingExtension42.TypedBinding.StringFormat = bindingExtension42.StringFormat;
		bindingExtension42.TypedBinding.Source = bindingExtension42.Source;
		bindingExtension42.TypedBinding.UpdateSourceEventName = bindingExtension42.UpdateSourceEventName;
		bindingExtension42.TypedBinding.FallbackValue = bindingExtension42.FallbackValue;
		bindingExtension42.TypedBinding.TargetNullValue = bindingExtension42.TargetNullValue;
		BindingBase typedBinding42 = bindingExtension42.TypedBinding;
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding42);
		verticalStackLayout4.Children.Add(settingsCheckBox3);
		bindingExtension43.Mode = BindingMode.OneWay;
		bindingExtension43.Path = "GaugeRedRangeVisible";
		bindingExtension43.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeVisible, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeVisible")
		});
		bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
		bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
		bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
		bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
		bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
		bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
		bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
		bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
		BindingBase typedBinding43 = bindingExtension43.TypedBinding;
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding43);
		verticalStackLayout3.PropertyChanged += sectionCircularGauge.ElementVisible_PropertyChanged;
		staticResourceExtension31.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 3];
		array18[0] = verticalStackLayout3;
		array18[1] = verticalStackLayout4;
		array18[2] = sectionCircularGauge;
		object obj31;
		xamlServiceProvider27.Add(typeFromHandle35, obj31 = new SimpleValueTargetProvider(array18, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionCircularGauge));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj31);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj31);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(278, 13)));
		object obj32 = staticResourceExtension45.ProvideValue(xamlServiceProvider27);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj32 == null || !typeof(BindingBase).IsAssignableFrom(obj32.GetType())) ? obj32 : obj32);
		translateExtension67.Text = "DashboardItemEditor_GaugeRedLineColor";
		BindingBase binding67 = ((IMarkupExtension<BindingBase>)translateExtension67).ProvideValue((IServiceProvider)null);
		settingsColorPicker8.SetBinding(SettingsItemBase.TitleProperty, binding67);
		bindingExtension44.Mode = BindingMode.TwoWay;
		bindingExtension44.Path = "GaugeRedRangeColor";
		bindingExtension44.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeColor")
		});
		bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
		bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
		bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
		bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
		bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
		bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
		bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
		bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
		BindingBase typedBinding44 = bindingExtension44.TypedBinding;
		settingsColorPicker8.SetBinding(SettingsColorPicker.ValueProperty, typedBinding44);
		verticalStackLayout3.Children.Add(settingsColorPicker8);
		translateExtension68.Text = "DashboardItemEditor_GaugeRedLineStart";
		BindingBase binding68 = ((IMarkupExtension<BindingBase>)translateExtension68).ProvideValue((IServiceProvider)null);
		settingsNumericEntry8.SetBinding(SettingsEntryItemBase.TitleProperty, binding68);
		bindingExtension45.Path = "GaugeRedRangeStartValue";
		bindingExtension45.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeStartValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeStartValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeStartValue")
		});
		bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
		bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
		bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
		bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
		bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
		bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
		bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
		bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
		BindingBase typedBinding45 = bindingExtension45.TypedBinding;
		settingsNumericEntry8.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding45);
		verticalStackLayout3.Children.Add(settingsNumericEntry8);
		translateExtension69.Text = "DashboardItemEditor_GaugeRedLineFinish";
		BindingBase binding69 = ((IMarkupExtension<BindingBase>)translateExtension69).ProvideValue((IServiceProvider)null);
		settingsNumericEntry9.SetBinding(SettingsEntryItemBase.TitleProperty, binding69);
		bindingExtension46.Path = "GaugeRedRangeEndValue";
		bindingExtension46.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRedRangeEndValue, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRedRangeEndValue = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRedRangeEndValue")
		});
		bindingExtension46.TypedBinding.Mode = bindingExtension46.Mode;
		bindingExtension46.TypedBinding.Converter = bindingExtension46.Converter;
		bindingExtension46.TypedBinding.ConverterParameter = bindingExtension46.ConverterParameter;
		bindingExtension46.TypedBinding.StringFormat = bindingExtension46.StringFormat;
		bindingExtension46.TypedBinding.Source = bindingExtension46.Source;
		bindingExtension46.TypedBinding.UpdateSourceEventName = bindingExtension46.UpdateSourceEventName;
		bindingExtension46.TypedBinding.FallbackValue = bindingExtension46.FallbackValue;
		bindingExtension46.TypedBinding.TargetNullValue = bindingExtension46.TargetNullValue;
		BindingBase typedBinding46 = bindingExtension46.TypedBinding;
		settingsNumericEntry9.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding46);
		verticalStackLayout3.Children.Add(settingsNumericEntry9);
		verticalStackLayout4.Children.Add(verticalStackLayout3);
		translateExtension70.Text = "DashboardItemEditor_GaugeRangesThickness";
		BindingBase binding70 = ((IMarkupExtension<BindingBase>)translateExtension70).ProvideValue((IServiceProvider)null);
		settingsNumericSlider12.SetBinding(SettingsEntryItemBase.TitleProperty, binding70);
		settingsNumericSlider12.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension47.Mode = BindingMode.OneWay;
		bindingExtension47.Path = "GaugeAnyRangeEnabled";
		bindingExtension47.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeAnyRangeEnabled, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeAnyRangeEnabled")
		});
		bindingExtension47.TypedBinding.Mode = bindingExtension47.Mode;
		bindingExtension47.TypedBinding.Converter = bindingExtension47.Converter;
		bindingExtension47.TypedBinding.ConverterParameter = bindingExtension47.ConverterParameter;
		bindingExtension47.TypedBinding.StringFormat = bindingExtension47.StringFormat;
		bindingExtension47.TypedBinding.Source = bindingExtension47.Source;
		bindingExtension47.TypedBinding.UpdateSourceEventName = bindingExtension47.UpdateSourceEventName;
		bindingExtension47.TypedBinding.FallbackValue = bindingExtension47.FallbackValue;
		bindingExtension47.TypedBinding.TargetNullValue = bindingExtension47.TargetNullValue;
		BindingBase typedBinding47 = bindingExtension47.TypedBinding;
		settingsNumericSlider12.SetBinding(VisualElement.IsVisibleProperty, typedBinding47);
		BindableProperty maximumProperty12 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("500", NumberStyles.Number, CultureInfo.InvariantCulture, out var result23);
		settingsNumericSlider12.SetValue(maximumProperty12, result23);
		BindableProperty minimumProperty12 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result24);
		settingsNumericSlider12.SetValue(minimumProperty12, result24);
		bindingExtension48.Path = "GaugeRangesThickness";
		bindingExtension48.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeRangesThickness, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeRangesThickness = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeRangesThickness")
		});
		bindingExtension48.TypedBinding.Mode = bindingExtension48.Mode;
		bindingExtension48.TypedBinding.Converter = bindingExtension48.Converter;
		bindingExtension48.TypedBinding.ConverterParameter = bindingExtension48.ConverterParameter;
		bindingExtension48.TypedBinding.StringFormat = bindingExtension48.StringFormat;
		bindingExtension48.TypedBinding.Source = bindingExtension48.Source;
		bindingExtension48.TypedBinding.UpdateSourceEventName = bindingExtension48.UpdateSourceEventName;
		bindingExtension48.TypedBinding.FallbackValue = bindingExtension48.FallbackValue;
		bindingExtension48.TypedBinding.TargetNullValue = bindingExtension48.TargetNullValue;
		BindingBase typedBinding48 = bindingExtension48.TypedBinding;
		settingsNumericSlider12.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding48);
		verticalStackLayout4.Children.Add(settingsNumericSlider12);
		translateExtension71.Text = "DashboardItemEditor_MinMaxPointers";
		BindingBase binding71 = ((IMarkupExtension<BindingBase>)translateExtension71).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding71);
		bindingExtension49.Path = "ShowMinMaxPointers";
		bindingExtension49.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowMinMaxPointers, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMaxPointers = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowMinMaxPointers")
		});
		bindingExtension49.TypedBinding.Mode = bindingExtension49.Mode;
		bindingExtension49.TypedBinding.Converter = bindingExtension49.Converter;
		bindingExtension49.TypedBinding.ConverterParameter = bindingExtension49.ConverterParameter;
		bindingExtension49.TypedBinding.StringFormat = bindingExtension49.StringFormat;
		bindingExtension49.TypedBinding.Source = bindingExtension49.Source;
		bindingExtension49.TypedBinding.UpdateSourceEventName = bindingExtension49.UpdateSourceEventName;
		bindingExtension49.TypedBinding.FallbackValue = bindingExtension49.FallbackValue;
		bindingExtension49.TypedBinding.TargetNullValue = bindingExtension49.TargetNullValue;
		BindingBase typedBinding49 = bindingExtension49.TypedBinding;
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding49);
		verticalStackLayout4.Children.Add(settingsCheckBox4);
		translateExtension72.Text = "DashboardItemEditor_MinMaxPointersColor";
		BindingBase binding72 = ((IMarkupExtension<BindingBase>)translateExtension72).ProvideValue((IServiceProvider)null);
		settingsColorPicker9.SetBinding(SettingsItemBase.TitleProperty, binding72);
		bindingExtension50.Mode = BindingMode.TwoWay;
		bindingExtension50.Path = "MinMaxPointersColor";
		bindingExtension50.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.MinMaxPointersColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MinMaxPointersColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "MinMaxPointersColor")
		});
		bindingExtension50.TypedBinding.Mode = bindingExtension50.Mode;
		bindingExtension50.TypedBinding.Converter = bindingExtension50.Converter;
		bindingExtension50.TypedBinding.ConverterParameter = bindingExtension50.ConverterParameter;
		bindingExtension50.TypedBinding.StringFormat = bindingExtension50.StringFormat;
		bindingExtension50.TypedBinding.Source = bindingExtension50.Source;
		bindingExtension50.TypedBinding.UpdateSourceEventName = bindingExtension50.UpdateSourceEventName;
		bindingExtension50.TypedBinding.FallbackValue = bindingExtension50.FallbackValue;
		bindingExtension50.TypedBinding.TargetNullValue = bindingExtension50.TargetNullValue;
		BindingBase typedBinding50 = bindingExtension50.TypedBinding;
		settingsColorPicker9.SetBinding(SettingsColorPicker.ValueProperty, typedBinding50);
		verticalStackLayout4.Children.Add(settingsColorPicker9);
		sectionCircularGauge.SetValue(ContentView.ContentProperty, verticalStackLayout4);
	}
}
