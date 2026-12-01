using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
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

[XamlFilePath("Dashboard\\ItemEditor\\SectionValueAndUnits.xaml")]
public class SectionValueAndUnits : ContentView
{
	public SectionValueAndUnits()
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
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider = new SettingsNumericSlider();
		TranslateExtension translateExtension6 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension9 = new TranslateExtension();
		List<string> doubleFormats = StaticLists.DoubleFormats;
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsColorPicker settingsColorPicker2 = new SettingsColorPicker();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsColorPicker settingsColorPicker3 = new SettingsColorPicker();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension16 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension17 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsColorPicker settingsColorPicker4 = new SettingsColorPicker();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension19 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsPicker settingsPicker3 = new SettingsPicker();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SectionValueAndUnits sectionValueAndUnits;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionValueAndUnits = this) ?? new NameScope());
		NameScope.SetNameScope(sectionValueAndUnits, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsColorPicker2.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsColorPicker3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsColorPicker4.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		enumValuesExtension.EnumType = typeFromHandle;
		staticExtension.Member = "dashModels:FontNames.Default";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(SectionValueAndUnits).Assembly));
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
		xmlNamespaceResolver2.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver2.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider2.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SectionValueAndUnits).Assembly));
		object item2 = ((IMarkupExtension)staticExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		enumValuesExtension.Values.Add(item2);
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = sectionValueAndUnits;
		object obj;
		xamlServiceProvider3.Add(typeFromHandle5, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionValueAndUnits));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver3.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SectionValueAndUnits).Assembly));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 10)));
		IEnumerable value = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		sectionValueAndUnits.Resources.Add("FontNamesValues", value);
		enumValuesExtension2.EnumType = typeFromHandle2;
		staticExtension3.Member = "dashModels:FontNames.Default";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver4.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider4.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SectionValueAndUnits).Assembly));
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
		xmlNamespaceResolver5.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver5.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver5, typeof(SectionValueAndUnits).Assembly));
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
		xmlNamespaceResolver6.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver6.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver6, typeof(SectionValueAndUnits).Assembly));
		object item5 = ((IMarkupExtension)staticExtension5).ProvideValue((IServiceProvider)xamlServiceProvider6);
		enumValuesExtension2.Values.Add(item5);
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = sectionValueAndUnits;
		object obj2;
		xamlServiceProvider7.Add(typeFromHandle10, obj2 = new SimpleValueTargetProvider(array2, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionValueAndUnits));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj2);
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver7.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("lvmodel", "clr-namespace:CarScannerMaui.ViewModels");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider7.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver7, typeof(SectionValueAndUnits).Assembly));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 10)));
		IEnumerable value2 = ((IMarkupExtension<IEnumerable>)enumValuesExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		sectionValueAndUnits.Resources.Add("FontNamesValuesWithLCD", value2);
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
		sectionValueAndUnits.Resources.Add("FontNamesConverter", enumMappingConverter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = verticalStackLayout;
		array3[1] = sectionValueAndUnits;
		object obj3;
		xamlServiceProvider8.Add(typeFromHandle12, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionValueAndUnits));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 26)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider8);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label;
		array4[1] = verticalStackLayout;
		array4[2] = sectionValueAndUnits;
		object obj5;
		xamlServiceProvider9.Add(typeFromHandle13, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionValueAndUnits));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 16)));
		object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider9);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "DashboardItemEditor_Value";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label);
		translateExtension4.Text = "DashboardItemEditor_ValueTextColor";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "ValueNormalTextColor";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueNormalTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueNormalTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueNormalTextColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsColorPicker);
		translateExtension5.Text = "DashboardItemEditor_ValueTextSize";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding5);
		settingsNumericSlider.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		settingsNumericSlider.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ValueFontSize";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontSize")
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
		settingsNumericSlider.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsNumericSlider);
		translateExtension6.Text = "DashboardItemEditor_ValueFont";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding6);
		staticResourceExtension3.Key = "FontNamesConverter";
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension4.Key = "FontNamesValuesWithLCD";
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "ValueFontName";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, FontNames>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontName, true) : default((FontNames, bool)), (DashboardItemViewModel P_0, FontNames P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontName")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension7.Text = "DashboardItemEditor_FontBold";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsCheckBox.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "ValueFontAttributesBold";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributesBold, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontAttributesBold = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributesBold")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension8.Text = "DashboardItemEditor_FontItalic";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsCheckBox2.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Italic);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "ValueFontAttributesItalic";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFontAttributesItalic, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFontAttributesItalic = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFontAttributesItalic")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension9.Text = "DashboardItemEditor_ValueFormat";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, doubleFormats);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "ValueFormat";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ValueFormat, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ValueFormat = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ValueFormat")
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
		settingsPicker2.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsPicker2);
		translateExtension10.Text = "DashboardItemEditor_ChangeValueTextColor";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "HighWarningValueChangeColor";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningValueChangeColor, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HighWarningValueChangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningValueChangeColor")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension11.Text = "DashboardItemEditor_Threshold";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding11);
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "HighWarningValueChangeColor";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningValueChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningValueChangeColor")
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
		settingsNumericEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "HighWarningValueStart";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningValueStart, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HighWarningValueStart = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningValueStart")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding9);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension12.Text = "DashboardItemEditor_ValueExceedThresholdColor";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsColorPicker2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension10.Mode = BindingMode.OneWay;
		bindingExtension10.Path = "HighWarningValueChangeColor";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningValueChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningValueChangeColor")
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
		settingsColorPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "HighWarningValueColor";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningValueColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HighWarningValueColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningValueColor")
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
		settingsColorPicker2.SetBinding(SettingsColorPicker.ValueProperty, typedBinding11);
		verticalStackLayout.Children.Add(settingsColorPicker2);
		translateExtension13.Text = "DashboardItemEditor_ChangeValueLowTextColor";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "LowWarningValueChangeColor";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningValueChangeColor, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LowWarningValueChangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningValueChangeColor")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding12);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		translateExtension14.Text = "DashboardItemEditor_Threshold";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding14);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "LowWarningValueChangeColor";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningValueChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningValueChangeColor")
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
		settingsNumericEntry2.SetBinding(VisualElement.IsVisibleProperty, typedBinding13);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "LowWarningValueStart";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningValueStart, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LowWarningValueStart = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningValueStart")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension15.Text = "DashboardItemEditor_ValueBelowThresholdColor";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsColorPicker3.SetBinding(SettingsItemBase.TitleProperty, binding15);
		bindingExtension15.Mode = BindingMode.OneWay;
		bindingExtension15.Path = "LowWarningValueChangeColor";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningValueChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningValueChangeColor")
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
		settingsColorPicker3.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "LowWarningValueColor";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningValueColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LowWarningValueColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningValueColor")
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
		verticalStackLayout.Children.Add(settingsColorPicker3);
		staticResourceExtension5.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = label2;
		array5[1] = verticalStackLayout;
		array5[2] = sectionValueAndUnits;
		object obj7;
		xamlServiceProvider10.Add(typeFromHandle14, obj7 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionValueAndUnits));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 16)));
		object obj8 = staticResourceExtension10.ProvideValue(xamlServiceProvider10);
		label2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension16.Text = "settingsRoot_Units";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding16);
		verticalStackLayout.Children.Add(label2);
		translateExtension17.Text = "DashboardItemEditor_UnitsTextColor";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsColorPicker4.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "UnitsTextColor";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsTextColor")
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
		settingsColorPicker4.SetBinding(SettingsColorPicker.ValueProperty, typedBinding17);
		verticalStackLayout.Children.Add(settingsColorPicker4);
		translateExtension18.Text = "DashboardItemEditor_UnitsTextSize";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding18);
		settingsNumericSlider2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		settingsNumericSlider2.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "UnitsFontSize";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontSize")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding18);
		verticalStackLayout.Children.Add(settingsNumericSlider2);
		translateExtension19.Text = "DashboardItemEditor_UnitsFont";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding19);
		staticResourceExtension6.Key = "FontNamesConverter";
		settingsPicker3.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension7.Key = "FontNamesValues";
		settingsPicker3.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "UnitsFontName";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, FontNames>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontName, true) : default((FontNames, bool)), (DashboardItemViewModel P_0, FontNames P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontName")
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
		settingsPicker3.SetBinding(SettingsPicker.ValueProperty, typedBinding19);
		verticalStackLayout.Children.Add(settingsPicker3);
		translateExtension20.Text = "DashboardItemEditor_FontBold";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding20);
		settingsCheckBox5.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "UnitsFontAttributesBold";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributesBold, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontAttributesBold = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributesBold")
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
		translateExtension21.Text = "DashboardItemEditor_FontItalic";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding21);
		settingsCheckBox6.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Italic);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "UnitsFontAttributesItalic";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UnitsFontAttributesItalic, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UnitsFontAttributesItalic = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UnitsFontAttributesItalic")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding21);
		verticalStackLayout.Children.Add(settingsCheckBox6);
		sectionValueAndUnits.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
