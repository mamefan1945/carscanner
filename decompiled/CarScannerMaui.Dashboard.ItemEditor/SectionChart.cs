using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Globalization;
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

[XamlFilePath("Dashboard\\ItemEditor\\SectionChart.xaml")]
public class SectionChart : ContentView
{
	public SectionChart()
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
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider = new SettingsNumericSlider();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		TranslateExtension translateExtension11 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		TranslateExtension translateExtension15 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		ChartItemTypes chartItemTypes = ChartItemTypes.Line;
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		TranslateExtension translateExtension17 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		ChartItemTypes chartItemTypes2 = ChartItemTypes.SplineLine;
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		ChartItemTypes chartItemTypes3 = ChartItemTypes.Area;
		SettingsRadioItem settingsRadioItem9 = new SettingsRadioItem();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		ChartItemTypes chartItemTypes4 = ChartItemTypes.SplineArea;
		SettingsRadioItem settingsRadioItem10 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension20 = new TranslateExtension();
		Label label6 = new Label();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider3 = new SettingsNumericSlider();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider4 = new SettingsNumericSlider();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsColorPicker settingsColorPicker2 = new SettingsColorPicker();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider5 = new SettingsNumericSlider();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsColorPicker settingsColorPicker3 = new SettingsColorPicker();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		SectionChart sectionChart;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionChart = this) ?? new NameScope());
		NameScope.SetNameScope(sectionChart, nameScope);
		verticalStackLayout3.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsRadioItem7.transientNamescope = nameScope;
		settingsRadioItem8.transientNamescope = nameScope;
		settingsRadioItem9.transientNamescope = nameScope;
		settingsRadioItem10.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		settingsNumericSlider3.transientNamescope = nameScope;
		settingsNumericSlider4.transientNamescope = nameScope;
		settingsColorPicker2.transientNamescope = nameScope;
		settingsNumericSlider5.transientNamescope = nameScope;
		settingsColorPicker3.transientNamescope = nameScope;
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout3;
		array[1] = sectionChart;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 26)));
		object obj2 = staticResourceExtension16.ProvideValue(xamlServiceProvider);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = verticalStackLayout3;
		array2[2] = sectionChart;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 16)));
		object obj4 = staticResourceExtension17.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_ChartOptions";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout3.Children.Add(label);
		translateExtension2.Text = "settingsInterface_ChartVisibleTime";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding2);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("600", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		settingsNumericSlider.SetValue(SettingsNumericSlider.SliderStepProperty, 5.0);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "LiveDataShowTime";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LiveDataShowTime, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LiveDataShowTime = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LiveDataShowTime")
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
		settingsNumericSlider.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding);
		verticalStackLayout3.Children.Add(settingsNumericSlider);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label2;
		array3[1] = verticalStackLayout3;
		array3[2] = sectionChart;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 16)));
		object obj6 = staticResourceExtension18.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "DashboardItemEditor_ChartValuePosition";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout3.Children.Add(label2);
		translateExtension4.Text = "DashboardItemEditor_ChartValuePosition_Center";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ChartValuePositionCenter";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartValuePositionCenter, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartValuePositionCenter = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartValuePositionCenter")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		staticResourceExtension4.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = settingsRadioItem;
		array4[1] = verticalStackLayout3;
		array4[2] = sectionChart;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 13)));
		object obj8 = staticResourceExtension19.ProvideValue(xamlServiceProvider4);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		verticalStackLayout3.Children.Add(settingsRadioItem);
		translateExtension5.Text = "DashboardItemEditor_ChartValuePosition_TopRightCorner";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "ChartValuePositionCenter";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartValuePositionCenter, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartValuePositionCenter = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartValuePositionCenter")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding3);
		staticResourceExtension5.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsRadioItem2;
		array5[1] = verticalStackLayout3;
		array5[2] = sectionChart;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 13)));
		object obj10 = staticResourceExtension20.ProvideValue(xamlServiceProvider5);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		verticalStackLayout3.Children.Add(settingsRadioItem2);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = label3;
		array6[1] = verticalStackLayout3;
		array6[2] = sectionChart;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 16)));
		object obj12 = staticResourceExtension21.ProvideValue(xamlServiceProvider6);
		label3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension6.Text = "DashboardItemEditor_ChartMinAndMax";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding6);
		verticalStackLayout3.Children.Add(label3);
		translateExtension7.Text = "DashboardItemEditor_Automatic";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding7);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "UseCustomMinMax";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomMinMax")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding4);
		staticResourceExtension7.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = settingsRadioItem3;
		array7[1] = verticalStackLayout3;
		array7[2] = sectionChart;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 13)));
		object obj14 = staticResourceExtension22.ProvideValue(xamlServiceProvider7);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		verticalStackLayout3.Children.Add(settingsRadioItem3);
		translateExtension8.Text = "DashboardItemEditor_Fixed";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "UseCustomMinMax";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomMinMax, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomMinMax = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomMinMax")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding5);
		staticResourceExtension8.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = settingsRadioItem4;
		array8[1] = verticalStackLayout3;
		array8[2] = sectionChart;
		object obj15;
		xamlServiceProvider8.Add(typeFromHandle8, obj15 = new SimpleValueTargetProvider(array8, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 13)));
		object obj16 = staticResourceExtension23.ProvideValue(xamlServiceProvider8);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		verticalStackLayout3.Children.Add(settingsRadioItem4);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "UseCustomMinMax";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomMinMax, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomMinMax")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		verticalStackLayout.PropertyChanged += sectionChart.ElementVisible_PropertyChanged;
		staticResourceExtension9.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 3];
		array9[0] = verticalStackLayout;
		array9[1] = verticalStackLayout3;
		array9[2] = sectionChart;
		object obj17;
		xamlServiceProvider9.Add(typeFromHandle9, obj17 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(47, 13)));
		object obj18 = staticResourceExtension24.ProvideValue(xamlServiceProvider9);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension9.Text = "DashboardItemEditor_Minimum";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding9);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "Minimum";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Minimum, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Minimum = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Minimum")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension10.Text = "DashboardItemEditor_Maximum";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding10);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "Maximum";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.Maximum, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Maximum = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "Maximum")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		staticResourceExtension10.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = verticalStackLayout2;
		array10[1] = verticalStackLayout3;
		array10[2] = sectionChart;
		object obj19;
		xamlServiceProvider10.Add(typeFromHandle10, obj19 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 30)));
		object obj20 = staticResourceExtension25.ProvideValue(xamlServiceProvider10);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		staticResourceExtension11.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = label4;
		array11[1] = verticalStackLayout2;
		array11[2] = verticalStackLayout3;
		array11[3] = sectionChart;
		object obj21;
		xamlServiceProvider11.Add(typeFromHandle11, obj21 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 20)));
		object obj22 = staticResourceExtension26.ProvideValue(xamlServiceProvider11);
		label4.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension11.Text = "DashboardItemEditor_Interval";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding11);
		verticalStackLayout2.Children.Add(label4);
		translateExtension12.Text = "DashboardItemEditor_Automatic";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "UseCustomInterval";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomInterval = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding9);
		staticResourceExtension12.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = settingsRadioItem5;
		array12[1] = verticalStackLayout2;
		array12[2] = verticalStackLayout3;
		array12[3] = sectionChart;
		object obj23;
		xamlServiceProvider12.Add(typeFromHandle12, obj23 = new SimpleValueTargetProvider(array12, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 17)));
		object obj24 = staticResourceExtension27.ProvideValue(xamlServiceProvider12);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		verticalStackLayout2.Children.Add(settingsRadioItem5);
		translateExtension13.Text = "DashboardItemEditor_Fixed";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "UseCustomInterval";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseCustomInterval = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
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
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		staticResourceExtension13.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 4];
		array13[0] = settingsRadioItem6;
		array13[1] = verticalStackLayout2;
		array13[2] = verticalStackLayout3;
		array13[3] = sectionChart;
		object obj25;
		xamlServiceProvider13.Add(typeFromHandle13, obj25 = new SimpleValueTargetProvider(array13, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 17)));
		object obj26 = staticResourceExtension28.ProvideValue(xamlServiceProvider13);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		verticalStackLayout2.Children.Add(settingsRadioItem6);
		translateExtension14.Text = "DashboardItemEditor_FixedInterval";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding14);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "UseCustomInterval";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.UseCustomInterval, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "UseCustomInterval")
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
		settingsNumericEntry3.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		settingsNumericEntry3.PropertyChanged += sectionChart.ElementVisible_PropertyChanged;
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "CustomInterval";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CustomInterval, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CustomInterval = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CustomInterval")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding12);
		verticalStackLayout2.Children.Add(settingsNumericEntry3);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		staticResourceExtension14.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 3];
		array14[0] = label5;
		array14[1] = verticalStackLayout3;
		array14[2] = sectionChart;
		object obj27;
		xamlServiceProvider14.Add(typeFromHandle14, obj27 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 16)));
		object obj28 = staticResourceExtension29.ProvideValue(xamlServiceProvider14);
		label5.SetValue(VisualElement.StyleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? obj28 : obj28);
		translateExtension15.Text = "settingsInterface_ChartStyle";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding15);
		verticalStackLayout3.Children.Add(label5);
		translateExtension16.Text = "settingsInterface_ChartStyle_FastLine";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsRadioItem7.SetBinding(SettingsItemBase.TitleProperty, binding16);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "ChartItemType";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, ChartItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartItemType, true) : default((ChartItemTypes, bool)), (DashboardItemViewModel P_0, ChartItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartItemType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartItemType")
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
		settingsRadioItem7.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding13);
		settingsRadioItem7.SetValue(SettingsRadioItem.ValueProperty, chartItemTypes);
		verticalStackLayout3.Children.Add(settingsRadioItem7);
		translateExtension17.Text = "settingsInterface_ChartStyle_Spline";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsRadioItem8.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "ChartItemType";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, ChartItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartItemType, true) : default((ChartItemTypes, bool)), (DashboardItemViewModel P_0, ChartItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartItemType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartItemType")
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
		settingsRadioItem8.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding14);
		settingsRadioItem8.SetValue(SettingsRadioItem.ValueProperty, chartItemTypes2);
		verticalStackLayout3.Children.Add(settingsRadioItem8);
		translateExtension18.Text = "settingsInterface_ChartStyle_Area";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsRadioItem9.SetBinding(SettingsItemBase.TitleProperty, binding18);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "ChartItemType";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, ChartItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartItemType, true) : default((ChartItemTypes, bool)), (DashboardItemViewModel P_0, ChartItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartItemType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartItemType")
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
		settingsRadioItem9.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding15);
		settingsRadioItem9.SetValue(SettingsRadioItem.ValueProperty, chartItemTypes3);
		verticalStackLayout3.Children.Add(settingsRadioItem9);
		translateExtension19.Text = "settingsInterface_ChartStyle_SplineArea";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsRadioItem10.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "ChartItemType";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, ChartItemTypes>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartItemType, true) : default((ChartItemTypes, bool)), (DashboardItemViewModel P_0, ChartItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartItemType = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartItemType")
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
		settingsRadioItem10.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding16);
		settingsRadioItem10.SetValue(SettingsRadioItem.ValueProperty, chartItemTypes4);
		verticalStackLayout3.Children.Add(settingsRadioItem10);
		staticResourceExtension15.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 3];
		array15[0] = label6;
		array15[1] = verticalStackLayout3;
		array15[2] = sectionChart;
		object obj29;
		xamlServiceProvider15.Add(typeFromHandle15, obj29 = new SimpleValueTargetProvider(array15, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionChart));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 16)));
		object obj30 = staticResourceExtension30.ProvideValue(xamlServiceProvider15);
		label6.SetValue(VisualElement.StyleProperty, (obj30 == null || !typeof(BindingBase).IsAssignableFrom(obj30.GetType())) ? obj30 : obj30);
		translateExtension20.Text = "DashboardItemEditor_Appearance";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding20);
		verticalStackLayout3.Children.Add(label6);
		translateExtension21.Text = "DashboardItemEditor_ChartLineWidth";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding21);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("10", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		settingsNumericSlider2.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "ChartLineWidth";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartLineWidth, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartLineWidth = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartLineWidth")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding17);
		verticalStackLayout3.Children.Add(settingsNumericSlider2);
		translateExtension22.Text = "DashboardItemEditor_ChartLabelsColor";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "GaugeLabelColor";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeLabelColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding18);
		verticalStackLayout3.Children.Add(settingsColorPicker);
		translateExtension23.Text = "DashboardItemEditor_ScaleLabelFontSize";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsNumericSlider3.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("64", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericSlider3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericSlider3.SetValue(minimumProperty3, result6);
		settingsNumericSlider3.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "GaugeLabelFontSize";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GaugeLabelFontSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GaugeLabelFontSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GaugeLabelFontSize")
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
		settingsNumericSlider3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding19);
		verticalStackLayout3.Children.Add(settingsNumericSlider3);
		translateExtension24.Text = "DashboardItemEditor_ChartGridLinesThickness";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsNumericSlider4.SetBinding(SettingsEntryItemBase.TitleProperty, binding24);
		settingsNumericSlider4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 1);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("5", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericSlider4.SetValue(maximumProperty4, result7);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericSlider4.SetValue(minimumProperty4, result8);
		settingsNumericSlider4.SetValue(SettingsNumericSlider.SliderStepProperty, 0.5);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "ChartGridLinesThickness";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesThickness, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartGridLinesThickness = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesThickness")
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
		settingsNumericSlider4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding20);
		verticalStackLayout3.Children.Add(settingsNumericSlider4);
		translateExtension25.Text = "DashboardItemEditor_ChartGridLinesColor";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsColorPicker2.SetBinding(SettingsItemBase.TitleProperty, binding25);
		bindingExtension21.Path = "ChartGridLinesColor";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartGridLinesColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartGridLinesColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartGridLinesColor")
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
		settingsColorPicker2.SetBinding(SettingsColorPicker.ValueProperty, typedBinding21);
		verticalStackLayout3.Children.Add(settingsColorPicker2);
		translateExtension26.Text = "DashboardItemEditor_ChartAxisLineThickness";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsNumericSlider5.SetBinding(SettingsEntryItemBase.TitleProperty, binding26);
		settingsNumericSlider5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 1);
		BindableProperty maximumProperty5 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("5", NumberStyles.Number, CultureInfo.InvariantCulture, out var result9);
		settingsNumericSlider5.SetValue(maximumProperty5, result9);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result10);
		settingsNumericSlider5.SetValue(minimumProperty5, result10);
		settingsNumericSlider5.SetValue(SettingsNumericSlider.SliderStepProperty, 0.5);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "ChartAxisLineThickness";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartAxisLineThickness, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartAxisLineThickness = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartAxisLineThickness")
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
		settingsNumericSlider5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding22);
		verticalStackLayout3.Children.Add(settingsNumericSlider5);
		translateExtension27.Text = "DashboardItemEditor_ChartAxisLineColor";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsColorPicker3.SetBinding(SettingsItemBase.TitleProperty, binding27);
		bindingExtension23.Path = "ChartAxisLinesColor";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ChartAxisLinesColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartAxisLinesColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ChartAxisLinesColor")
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
		settingsColorPicker3.SetBinding(SettingsColorPicker.ValueProperty, typedBinding23);
		verticalStackLayout3.Children.Add(settingsColorPicker3);
		sectionChart.SetValue(ContentView.ContentProperty, verticalStackLayout3);
	}
}
