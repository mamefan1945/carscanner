using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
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

[XamlFilePath("Dashboard\\ItemEditor\\SectionBackground.xaml")]
public class SectionBackground : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnRotateGradient;

	public SectionBackground()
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

	private void btnRotateGradient_Tapped(object sender, EventArgs e)
	{
		if (BindingContext != null && BindingContext is DashboardItemViewModel { GradientStartPoint: var gradientStartPoint } dashboardItemViewModel)
		{
			int num = (int)gradientStartPoint.X;
			int num2 = (int)dashboardItemViewModel.GradientStartPoint.Y;
			if (num == 0 && num2 == 0)
			{
				Point gradientStartPoint2 = new Point(1.0, 0.0);
				Point gradientEndPoint = new Point(0.0, 1.0);
				dashboardItemViewModel.GradientStartPoint = gradientStartPoint2;
				dashboardItemViewModel.GradientEndPoint = gradientEndPoint;
			}
			else if (num == 1 && num2 == 0)
			{
				Point gradientStartPoint3 = new Point(1.0, 1.0);
				Point gradientEndPoint2 = new Point(0.0, 0.0);
				dashboardItemViewModel.GradientStartPoint = gradientStartPoint3;
				dashboardItemViewModel.GradientEndPoint = gradientEndPoint2;
			}
			else if (num == 1 && num2 == 1)
			{
				Point gradientStartPoint4 = new Point(0.0, 1.0);
				Point gradientEndPoint3 = new Point(1.0, 0.0);
				dashboardItemViewModel.GradientStartPoint = gradientStartPoint4;
				dashboardItemViewModel.GradientEndPoint = gradientEndPoint3;
			}
			else if (num == 0 && num2 == 1)
			{
				Point gradientStartPoint5 = new Point(0.0, 0.0);
				Point gradientEndPoint4 = new Point(1.0, 1.0);
				dashboardItemViewModel.GradientStartPoint = gradientStartPoint5;
				dashboardItemViewModel.GradientEndPoint = gradientEndPoint4;
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("btnRotateGradient")]
	private void InitializeComponent()
	{
		Double0_1To0_100Converter double0_1To0_100Converter = new Double0_1To0_100Converter();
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
		SettingsColorPicker settingsColorPicker = new SettingsColorPicker();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider2 = new SettingsNumericSlider();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider3 = new SettingsNumericSlider();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsColorPicker settingsColorPicker2 = new SettingsColorPicker();
		BindingExtension bindingExtension9 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		TranslateExtension translateExtension11 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Label label5 = new Label();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsColorPicker settingsColorPicker3 = new SettingsColorPicker();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsColorPicker settingsColorPicker4 = new SettingsColorPicker();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension15 = new TranslateExtension();
		Label label6 = new Label();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider4 = new SettingsNumericSlider();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider5 = new SettingsNumericSlider();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsNumericSlider settingsNumericSlider6 = new SettingsNumericSlider();
		TranslateExtension translateExtension17 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsColorPicker settingsColorPicker5 = new SettingsColorPicker();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		SettingsColorPicker settingsColorPicker6 = new SettingsColorPicker();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		SectionBackground sectionBackground;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionBackground = this) ?? new NameScope());
		NameScope.SetNameScope(sectionBackground, nameScope);
		verticalStackLayout2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsNumericSlider.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsColorPicker.transientNamescope = nameScope;
		settingsNumericSlider2.transientNamescope = nameScope;
		settingsNumericSlider3.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsColorPicker2.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsColorPicker3.transientNamescope = nameScope;
		settingsColorPicker4.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsNumericSlider4.transientNamescope = nameScope;
		settingsNumericSlider5.transientNamescope = nameScope;
		settingsNumericSlider6.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRotateGradient", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnRotateGradient";
		}
		settingsCheckBox.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsColorPicker5.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsColorPicker6.transientNamescope = nameScope;
		btnRotateGradient = settingsButton;
		sectionBackground.Resources.Add("Double0_1To0_100Converter", double0_1To0_100Converter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout2;
		array[1] = sectionBackground;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 26)));
		object obj2 = staticResourceExtension19.ProvideValue(xamlServiceProvider);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = verticalStackLayout2;
		array2[2] = sectionBackground;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 16)));
		object obj4 = staticResourceExtension20.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_BackgroundAndBorder";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout2.Children.Add(label);
		translateExtension2.Text = "DashboardItemEditor_ContentPadding";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsNumericSlider.SetBinding(SettingsEntryItemBase.TitleProperty, binding2);
		settingsNumericSlider.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("50", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericSlider.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericSlider.SetValue(minimumProperty, result2);
		settingsNumericSlider.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "ContentPadding";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, int>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ContentPadding, true) : default((int, bool)), (DashboardItemViewModel P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ContentPadding = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ContentPadding")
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
		verticalStackLayout2.Children.Add(settingsNumericSlider);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label2;
		array3[1] = verticalStackLayout2;
		array3[2] = sectionBackground;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 16)));
		object obj6 = staticResourceExtension21.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "DashboardItemEditor_Frame";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout2.Children.Add(label2);
		translateExtension4.Text = "DashboardItemEditor_BorderColor";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsColorPicker.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "FrameColor";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FrameColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FrameColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FrameColor")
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
		settingsColorPicker.SetBinding(SettingsColorPicker.ValueProperty, typedBinding2);
		verticalStackLayout2.Children.Add(settingsColorPicker);
		translateExtension5.Text = "DashboardItemEditor_BorderSize";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsNumericSlider2.SetBinding(SettingsEntryItemBase.TitleProperty, binding5);
		settingsNumericSlider2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("50", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericSlider2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericSlider2.SetValue(minimumProperty2, result4);
		settingsNumericSlider2.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "FrameSize";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.FrameSize, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FrameSize = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "FrameSize")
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
		settingsNumericSlider2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding3);
		verticalStackLayout2.Children.Add(settingsNumericSlider2);
		translateExtension6.Text = "DashboardItemEditor_CornerRadius";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsNumericSlider3.SetBinding(SettingsEntryItemBase.TitleProperty, binding6);
		settingsNumericSlider3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("360", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericSlider3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericSlider3.SetValue(minimumProperty3, result6);
		settingsNumericSlider3.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "CornerRadius";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.CornerRadius, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CornerRadius = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "CornerRadius")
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
		settingsNumericSlider3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding4);
		verticalStackLayout2.Children.Add(settingsNumericSlider3);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label3;
		array4[1] = verticalStackLayout2;
		array4[2] = sectionBackground;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 16)));
		object obj8 = staticResourceExtension22.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension7.Text = "DashboardItemEditor_Background";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding7);
		verticalStackLayout2.Children.Add(label3);
		translateExtension8.Text = "DashboardItemEditor_Solid";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "ShowGradientBackground";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowGradientBackground, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowGradientBackground = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowGradientBackground")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding5);
		staticResourceExtension5.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsRadioItem;
		array5[1] = verticalStackLayout2;
		array5[2] = sectionBackground;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(49, 13)));
		object obj10 = staticResourceExtension23.ProvideValue(xamlServiceProvider5);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		verticalStackLayout2.Children.Add(settingsRadioItem);
		translateExtension9.Text = "DashboardItemEditor_Gradient";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "ShowGradientBackground";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowGradientBackground, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowGradientBackground = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowGradientBackground")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		staticResourceExtension6.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = settingsRadioItem2;
		array6[1] = verticalStackLayout2;
		array6[2] = sectionBackground;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, SettingsRadioItem.ValueProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 13)));
		object obj12 = staticResourceExtension24.ProvideValue(xamlServiceProvider6);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		verticalStackLayout2.Children.Add(settingsRadioItem2);
		translateExtension10.Text = "DashboardItemEditor_BackgroundColor";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsColorPicker2.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension7.Mode = BindingMode.OneWay;
		staticResourceExtension7.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = bindingExtension7;
		array7[1] = settingsColorPicker2;
		array7[2] = verticalStackLayout2;
		array7[3] = sectionBackground;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 13)));
		object converter = staticResourceExtension25.ProvideValue(xamlServiceProvider7);
		bindingExtension7.Converter = (IValueConverter)converter;
		bindingExtension7.Path = "ShowGradientBackground";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowGradientBackground, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowGradientBackground")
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
		settingsColorPicker2.SetBinding(VisualElement.IsVisibleProperty, typedBinding7);
		settingsColorPicker2.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "BackgroundColor";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.BackgroundColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BackgroundColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "BackgroundColor")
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
		settingsColorPicker2.SetBinding(SettingsColorPicker.ValueProperty, typedBinding8);
		verticalStackLayout2.Children.Add(settingsColorPicker2);
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "ShowGradientBackground";
		bindingExtension9.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.ShowGradientBackground, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "ShowGradientBackground")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		verticalStackLayout.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 3];
		array8[0] = verticalStackLayout;
		array8[1] = verticalStackLayout2;
		array8[2] = sectionBackground;
		object obj14;
		xamlServiceProvider8.Add(typeFromHandle8, obj14 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 13)));
		object obj15 = staticResourceExtension26.ProvideValue(xamlServiceProvider8);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? obj15 : obj15);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 4];
		array9[0] = label4;
		array9[1] = verticalStackLayout;
		array9[2] = verticalStackLayout2;
		array9[3] = sectionBackground;
		object obj16;
		xamlServiceProvider9.Add(typeFromHandle9, obj16 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 20)));
		object obj17 = staticResourceExtension27.ProvideValue(xamlServiceProvider9);
		label4.SetValue(VisualElement.StyleProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
		translateExtension11.Text = "DashboardItemEditor_GradientType";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding11);
		verticalStackLayout.Children.Add(label4);
		translateExtension12.Text = "DashboardItemEditor_GradientType_Linear";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "IsGradientRadial";
		bindingExtension10.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsGradientRadial, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsGradientRadial = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsGradientRadial")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		staticResourceExtension10.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 4];
		array10[0] = settingsRadioItem3;
		array10[1] = verticalStackLayout;
		array10[2] = verticalStackLayout2;
		array10[3] = sectionBackground;
		object obj18;
		xamlServiceProvider10.Add(typeFromHandle10, obj18 = new SimpleValueTargetProvider(array10, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 17)));
		object obj19 = staticResourceExtension28.ProvideValue(xamlServiceProvider10);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		translateExtension13.Text = "DashboardItemEditor_GradientType_Radial";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "IsGradientRadial";
		bindingExtension11.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsGradientRadial, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IsGradientRadial = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsGradientRadial")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding11);
		staticResourceExtension11.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = settingsRadioItem4;
		array11[1] = verticalStackLayout;
		array11[2] = verticalStackLayout2;
		array11[3] = sectionBackground;
		object obj20;
		xamlServiceProvider11.Add(typeFromHandle11, obj20 = new SimpleValueTargetProvider(array11, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 17)));
		object obj21 = staticResourceExtension29.ProvideValue(xamlServiceProvider11);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? obj21 : obj21);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		staticResourceExtension12.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = label5;
		array12[1] = verticalStackLayout;
		array12[2] = verticalStackLayout2;
		array12[3] = sectionBackground;
		object obj22;
		xamlServiceProvider12.Add(typeFromHandle12, obj22 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 20)));
		object obj23 = staticResourceExtension30.ProvideValue(xamlServiceProvider12);
		label5.SetValue(VisualElement.StyleProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? obj23 : obj23);
		translateExtension14.Text = "DashboardItemEditor_GradientColors";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding14);
		verticalStackLayout.Children.Add(label5);
		settingsColorPicker3.SetValue(SettingsItemBase.TitleProperty, "#1");
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "GradientColor1";
		bindingExtension12.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GradientColor1, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GradientColor1 = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GradientColor1")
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
		settingsColorPicker3.SetBinding(SettingsColorPicker.ValueProperty, typedBinding12);
		verticalStackLayout.Children.Add(settingsColorPicker3);
		settingsColorPicker4.SetValue(SettingsItemBase.TitleProperty, "#2");
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "GradientColor2";
		bindingExtension13.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GradientColor2, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GradientColor2 = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GradientColor2")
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
		settingsColorPicker4.SetBinding(SettingsColorPicker.ValueProperty, typedBinding13);
		verticalStackLayout.Children.Add(settingsColorPicker4);
		staticResourceExtension13.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 4];
		array13[0] = label6;
		array13[1] = verticalStackLayout;
		array13[2] = verticalStackLayout2;
		array13[3] = sectionBackground;
		object obj24;
		xamlServiceProvider13.Add(typeFromHandle13, obj24 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(78, 20)));
		object obj25 = staticResourceExtension31.ProvideValue(xamlServiceProvider13);
		label6.SetValue(VisualElement.StyleProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		translateExtension15.Text = "DashboardItemEditor_GradientPoints";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding15);
		verticalStackLayout.Children.Add(label6);
		settingsNumericSlider4.SetValue(SettingsEntryItemBase.TitleProperty, "#1 (%)");
		settingsNumericSlider4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericSlider4.SetValue(maximumProperty4, result7);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericSlider4.SetValue(minimumProperty4, result8);
		settingsNumericSlider4.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension14.Mode = BindingMode.TwoWay;
		staticResourceExtension14.Key = "Double0_1To0_100Converter";
		bindingExtension14.Converter = double0_1To0_100Converter;
		bindingExtension14.Path = "GradientOffsetPoint1";
		bindingExtension14.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GradientOffsetPoint1, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GradientOffsetPoint1 = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GradientOffsetPoint1")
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
		settingsNumericSlider4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsNumericSlider4);
		settingsNumericSlider5.SetValue(SettingsEntryItemBase.TitleProperty, "#2 (%)");
		settingsNumericSlider5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension15.Mode = BindingMode.OneWay;
		staticResourceExtension15.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = bindingExtension15;
		array14[1] = settingsNumericSlider5;
		array14[2] = verticalStackLayout;
		array14[3] = verticalStackLayout2;
		array14[4] = sectionBackground;
		object obj26;
		xamlServiceProvider14.Add(typeFromHandle14, obj26 = new SimpleValueTargetProvider(array14, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 17)));
		object converter2 = staticResourceExtension32.ProvideValue(xamlServiceProvider14);
		bindingExtension15.Converter = (IValueConverter)converter2;
		bindingExtension15.Path = "IsGradientRadial";
		bindingExtension15.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsGradientRadial, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsGradientRadial")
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
		settingsNumericSlider5.SetBinding(VisualElement.IsVisibleProperty, typedBinding15);
		BindableProperty maximumProperty5 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result9);
		settingsNumericSlider5.SetValue(maximumProperty5, result9);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result10);
		settingsNumericSlider5.SetValue(minimumProperty5, result10);
		settingsNumericSlider5.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		settingsNumericSlider5.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension16.Mode = BindingMode.TwoWay;
		staticResourceExtension16.Key = "Double0_1To0_100Converter";
		bindingExtension16.Converter = double0_1To0_100Converter;
		bindingExtension16.Path = "GradientOffsetPoint2";
		bindingExtension16.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GradientOffsetPoint2, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GradientOffsetPoint2 = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GradientOffsetPoint2")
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
		settingsNumericSlider5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding16);
		verticalStackLayout.Children.Add(settingsNumericSlider5);
		translateExtension16.Text = "DashboardItemEditor_RadialGradientRadius";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsNumericSlider6.SetBinding(SettingsEntryItemBase.TitleProperty, binding16);
		settingsNumericSlider6.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension17.Mode = BindingMode.OneWay;
		bindingExtension17.Path = "IsGradientRadial";
		bindingExtension17.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsGradientRadial, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsGradientRadial")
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
		settingsNumericSlider6.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		BindableProperty maximumProperty6 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("100", NumberStyles.Number, CultureInfo.InvariantCulture, out var result11);
		settingsNumericSlider6.SetValue(maximumProperty6, result11);
		BindableProperty minimumProperty6 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result12);
		settingsNumericSlider6.SetValue(minimumProperty6, result12);
		settingsNumericSlider6.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		settingsNumericSlider6.SetValue(SettingsNumericSlider.SliderStepProperty, 1.0);
		bindingExtension18.Mode = BindingMode.TwoWay;
		staticResourceExtension17.Key = "Double0_1To0_100Converter";
		bindingExtension18.Converter = double0_1To0_100Converter;
		bindingExtension18.Path = "GradientRadialRadius";
		bindingExtension18.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.GradientRadialRadius, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GradientRadialRadius = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "GradientRadialRadius")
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
		verticalStackLayout.Children.Add(settingsNumericSlider6);
		translateExtension17.Text = "DashboardItemEditor_GradientRotate";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension19.Mode = BindingMode.OneWay;
		staticResourceExtension18.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 5];
		array15[0] = bindingExtension19;
		array15[1] = settingsButton;
		array15[2] = verticalStackLayout;
		array15[3] = verticalStackLayout2;
		array15[4] = sectionBackground;
		object obj27;
		xamlServiceProvider15.Add(typeFromHandle15, obj27 = new SimpleValueTargetProvider(array15, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, sectionBackground));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 17)));
		object converter3 = staticResourceExtension33.ProvideValue(xamlServiceProvider15);
		bindingExtension19.Converter = (IValueConverter)converter3;
		bindingExtension19.Path = "IsGradientRadial";
		bindingExtension19.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.IsGradientRadial, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "IsGradientRadial")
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
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, typedBinding19);
		settingsButton.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		settingsButton.Tapped += sectionBackground.btnRotateGradient_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		translateExtension18.Text = "DashboardItemEditor_ChangeBackgroundColor";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding18);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "HighWarningBackgroundChangeColor";
		bindingExtension20.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningBackgroundChangeColor, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HighWarningBackgroundChangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningBackgroundChangeColor")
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
		verticalStackLayout2.Children.Add(settingsCheckBox);
		translateExtension19.Text = "DashboardItemEditor_Threshold";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding19);
		bindingExtension21.Mode = BindingMode.OneWay;
		bindingExtension21.Path = "HighWarningBackgroundChangeColor";
		bindingExtension21.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningBackgroundChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningBackgroundChangeColor")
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
		settingsNumericEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding21);
		settingsNumericEntry.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "HighWarningBackgroundStart";
		bindingExtension22.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningBackgroundStart, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HighWarningBackgroundStart = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningBackgroundStart")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding22);
		verticalStackLayout2.Children.Add(settingsNumericEntry);
		translateExtension20.Text = "DashboardItemEditor_BackgroundExceedThresholdColor";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsColorPicker5.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension23.Mode = BindingMode.OneWay;
		bindingExtension23.Path = "HighWarningBackgroundChangeColor";
		bindingExtension23.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningBackgroundChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningBackgroundChangeColor")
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
		settingsColorPicker5.SetBinding(VisualElement.IsVisibleProperty, typedBinding23);
		settingsColorPicker5.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "HighWarningBackgroundColor";
		bindingExtension24.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.HighWarningBackgroundColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HighWarningBackgroundColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "HighWarningBackgroundColor")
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
		settingsColorPicker5.SetBinding(SettingsColorPicker.ValueProperty, typedBinding24);
		verticalStackLayout2.Children.Add(settingsColorPicker5);
		translateExtension21.Text = "DashboardItemEditor_ChangeBackgroundLowTextColor";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding21);
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "LowWarningBackgroundChangeColor";
		bindingExtension25.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningBackgroundChangeColor, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LowWarningBackgroundChangeColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningBackgroundChangeColor")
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
		verticalStackLayout2.Children.Add(settingsCheckBox2);
		translateExtension22.Text = "DashboardItemEditor_Threshold";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding22);
		bindingExtension26.Mode = BindingMode.OneWay;
		bindingExtension26.Path = "LowWarningBackgroundChangeColor";
		bindingExtension26.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningBackgroundChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningBackgroundChangeColor")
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
		settingsNumericEntry2.SetBinding(VisualElement.IsVisibleProperty, typedBinding26);
		settingsNumericEntry2.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		bindingExtension27.Mode = BindingMode.TwoWay;
		bindingExtension27.Path = "LowWarningBackgroundStart";
		bindingExtension27.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningBackgroundStart, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LowWarningBackgroundStart = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningBackgroundStart")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding27);
		verticalStackLayout2.Children.Add(settingsNumericEntry2);
		translateExtension23.Text = "DashboardItemEditor_BackgroundBelowThresholdColor";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsColorPicker6.SetBinding(SettingsItemBase.TitleProperty, binding23);
		bindingExtension28.Mode = BindingMode.OneWay;
		bindingExtension28.Path = "LowWarningBackgroundChangeColor";
		bindingExtension28.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningBackgroundChangeColor, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningBackgroundChangeColor")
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
		settingsColorPicker6.SetBinding(VisualElement.IsVisibleProperty, typedBinding28);
		settingsColorPicker6.PropertyChanged += sectionBackground.ElementVisible_PropertyChanged;
		bindingExtension29.Mode = BindingMode.TwoWay;
		bindingExtension29.Path = "LowWarningBackgroundColor";
		bindingExtension29.TypedBinding = new TypedBinding<DashboardItemViewModel, Color>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.LowWarningBackgroundColor, true) : default((Color, bool)), (DashboardItemViewModel P_0, Color P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LowWarningBackgroundColor = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "LowWarningBackgroundColor")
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
		settingsColorPicker6.SetBinding(SettingsColorPicker.ValueProperty, typedBinding29);
		verticalStackLayout2.Children.Add(settingsColorPicker6);
		sectionBackground.SetValue(ContentView.ContentProperty, verticalStackLayout2);
	}
}
