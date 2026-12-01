using System;
using System.CodeDom.Compiler;
using System.Collections;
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

[XamlFilePath("Dashboard\\ItemEditor\\SectionTitle.xaml")]
public class SectionTitle : ContentView
{
	public SectionTitle()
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
		DashboardItemTypeWithTitlePositionsToTrueConverter dashboardItemTypeWithTitlePositionsToTrueConverter = new DashboardItemTypeWithTitlePositionsToTrueConverter();
		Type typeFromHandle = typeof(DashboardItemTitlePositions);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		DashboardItemTitlePositions dashboardItemTitlePositions = DashboardItemTitlePositions.Top;
		TranslateExtension translateExtension = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		DashboardItemTitlePositions dashboardItemTitlePositions2 = DashboardItemTitlePositions.Inside;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping2 = new EnumMapping();
		DashboardItemTitlePositions dashboardItemTitlePositions3 = DashboardItemTitlePositions.Bottom;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping3 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		Type typeFromHandle2 = typeof(FontNames);
		StaticExtension staticExtension = new StaticExtension();
		StaticExtension staticExtension2 = new StaticExtension();
		EnumValuesExtension enumValuesExtension2 = new EnumValuesExtension();
		FontNames fontNames = FontNames.Default;
		TranslateExtension translateExtension4 = new TranslateExtension();
		EnumMapping enumMapping4 = new EnumMapping();
		FontNames fontNames2 = FontNames.Monospace;
		TranslateExtension translateExtension5 = new TranslateExtension();
		EnumMapping enumMapping5 = new EnumMapping();
		FontNames fontNames3 = FontNames.LCD;
		EnumMapping enumMapping6 = new EnumMapping();
		EnumMappingConverter enumMappingConverter2 = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider = new SettingsNumericSlider();
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider3 = new SettingsNumericSlider();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension15 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		SectionTitle sectionTitle;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionTitle = this) ?? new NameScope());
		NameScope.SetNameScope(sectionTitle, nameScope);
		verticalStackLayout.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsNumericSlider3.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		sectionTitle.Resources.Add("DashboardItemTypeWithTitlePositionsToTrueConverter", dashboardItemTypeWithTitlePositionsToTrueConverter);
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = sectionTitle;
		object obj;
		xamlServiceProvider.Add(typeFromHandle3, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionTitle));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(SectionTitle).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 10)));
		IEnumerable value = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		sectionTitle.Resources.Add("DashboardItemTitlePositionsValues", value);
		enumMapping.SetValue(EnumMapping.FromProperty, dashboardItemTitlePositions);
		translateExtension.Text = "DashboardItemEditor_Top";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, dashboardItemTitlePositions2);
		translateExtension2.Text = "DashboardItemEditor_Inside";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping2.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, dashboardItemTitlePositions3);
		translateExtension3.Text = "DashboardItemEditor_Bottom";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping3.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter.Mappings.Add(enumMapping3);
		sectionTitle.Resources.Add("DashboardItemTitlePositionsConverter", enumMappingConverter);
		enumValuesExtension2.EnumType = typeFromHandle2;
		staticExtension.Member = "dashModels:FontNames.Default";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver2.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider2.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SectionTitle).Assembly));
		object item = ((IMarkupExtension)staticExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		enumValuesExtension2.Values.Add(item);
		staticExtension2.Member = "dashModels:FontNames.Monospace";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver3.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider3.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SectionTitle).Assembly));
		object item2 = ((IMarkupExtension)staticExtension2).ProvideValue((IServiceProvider)xamlServiceProvider3);
		enumValuesExtension2.Values.Add(item2);
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = sectionTitle;
		object obj2;
		xamlServiceProvider4.Add(typeFromHandle7, obj2 = new SimpleValueTargetProvider(array2, null, new NameScope[3] { nameScope, nameScope, nameScope }, sectionTitle));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj2);
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("common", "clr-namespace:CarScannerMaui.Common");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver4.Add("dashVM", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider4.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SectionTitle).Assembly));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 10)));
		IEnumerable value2 = ((IMarkupExtension<IEnumerable>)enumValuesExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		sectionTitle.Resources.Add("FontNamesValues", value2);
		enumMapping4.SetValue(EnumMapping.FromProperty, fontNames);
		translateExtension4.Text = "DashboardItemEditor_Font_Default";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		enumMapping4.SetBinding(EnumMapping.ToProperty, binding4);
		enumMappingConverter2.Mappings.Add(enumMapping4);
		enumMapping5.SetValue(EnumMapping.FromProperty, fontNames2);
		translateExtension5.Text = "DashboardItemEditor_Font_Monospace";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		enumMapping5.SetBinding(EnumMapping.ToProperty, binding5);
		enumMappingConverter2.Mappings.Add(enumMapping5);
		enumMapping6.SetValue(EnumMapping.FromProperty, fontNames3);
		enumMapping6.SetValue(EnumMapping.ToProperty, "LCD");
		enumMappingConverter2.Mappings.Add(enumMapping6);
		sectionTitle.Resources.Add("FontNamesConverter", enumMappingConverter2);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 2];
		array3[0] = verticalStackLayout;
		array3[1] = sectionTitle;
		object obj3;
		xamlServiceProvider5.Add(typeFromHandle9, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionTitle));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 26)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider5);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension6.Text = "DashboardItemEditor_OverrideName";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "OverrideName";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.OverrideName, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.OverrideName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "OverrideName")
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
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "OverrideName";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.OverrideName, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "OverrideName")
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
		settingsLongTextEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding2);
		settingsLongTextEntry.PropertyChanged += sectionTitle.ElementVisible_PropertyChanged;
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "CustomName";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CustomName, true) : default((string, bool)), (DashboardItemViewModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CustomName")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsLongTextEntry);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label;
		array4[1] = verticalStackLayout;
		array4[2] = sectionTitle;
		object obj5;
		xamlServiceProvider6.Add(typeFromHandle10, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionTitle));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 16)));
		object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider6);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension7.Text = "DashboardItemEditor_Title";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding7);
		verticalStackLayout.Children.Add(label);
		translateExtension8.Text = "DashboardItemEditor_TitleTextColor";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "TitleTextColor";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleTextColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleTextColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleTextColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsColorPicker);
		translateExtension9.Text = "DashboardItemEditor_TitleTextSize";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding9);
		settingsNumericSlider.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		settingsNumericSlider.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "TitleFontSize";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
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
		settingsNumericSlider.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsNumericSlider);
		translateExtension10.Text = "DashboardItemEditor_TitleFont";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding10);
		staticResourceExtension3.Key = "FontNamesConverter";
		settingsPicker.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter2);
		staticResourceExtension4.Key = "FontNamesValues";
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "TitleFontName";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, FontNames>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontName, true) : default((FontNames, bool)), (DashboardItemViewModel P_0, FontNames P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontName = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontName")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension11.Text = "DashboardItemEditor_TitleTextSize";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding11);
		settingsNumericSlider2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("250", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		settingsNumericSlider2.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "TitleFontSize";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontSize")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsNumericSlider2);
		translateExtension12.Text = "DashboardItemEditor_TitleMaxLines";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsNumericSlider3.SetBinding(SettingsEntryItemBase.TitleProperty, binding12);
		settingsNumericSlider3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("10", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericSlider3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericSlider3.SetValue(minimumProperty3, result6);
		settingsNumericSlider3.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "TitleMaxLines";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleMaxLines, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleMaxLines = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleMaxLines")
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
		settingsNumericSlider3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsNumericSlider3);
		translateExtension13.Text = "DashboardItemEditor_FontBold";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsCheckBox2.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "TitleFontAttributesBold";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributesBold, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontAttributesBold = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributesBold")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding9);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension14.Text = "DashboardItemEditor_FontItalic";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding14);
		settingsCheckBox3.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Italic);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "TitleFontAttributesItalic";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.TitleFontAttributesItalic, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.TitleFontAttributesItalic = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "TitleFontAttributesItalic")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding10);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension15.Text = "DashboardItemEditor_TitlePosition";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding15);
		staticResourceExtension5.Key = "DashboardItemTypeWithTitlePositionsToTrueConverter";
		bindingExtension11.Converter = dashboardItemTypeWithTitlePositionsToTrueConverter;
		bindingExtension11.Path = "ItemType";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ItemType, true) : default((DashboardItemTypes, bool)), (DashboardItemViewModel P_0, DashboardItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ItemType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ItemType")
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
		settingsPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		staticResourceExtension6.Key = "DashboardItemTitlePositionsConverter";
		settingsPicker2.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension7.Key = "DashboardItemTitlePositionsValues";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "DashboardItemTitlePosition";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, DashboardItemTitlePositions>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.DashboardItemTitlePosition, true) : default((DashboardItemTitlePositions, bool)), (DashboardItemViewModel P_0, DashboardItemTitlePositions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardItemTitlePosition = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "DashboardItemTitlePosition")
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
		verticalStackLayout.Children.Add(settingsPicker2);
		sectionTitle.SetValue(ContentView.ContentProperty, verticalStackLayout);
	}
}
