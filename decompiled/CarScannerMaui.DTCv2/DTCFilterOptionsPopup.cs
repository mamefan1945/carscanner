using System;
using System.CodeDom.Compiler;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.Settings;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.DTCv2;

[XamlFilePath("DTCv2\\DTCFilterOptionsPopup.xaml")]
public class DTCFilterOptionsPopup : ContentView
{
	public DTCFilterOptionsPopup()
	{
		InitializeComponent();
	}

	private async void SettingsButton_Tapped(object sender, EventArgs e)
	{
		try
		{
			Page currentPage = App.GetCurrentPage();
			if (currentPage != null)
			{
				await currentPage.ClosePopupAsync();
			}
		}
		catch (Exception)
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Grid grid = new Grid();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SharedSettings current2 = SharedSettings.Current;
		TranslateExtension translateExtension4 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		DTCFilterOptionsPopup dTCFilterOptionsPopup;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dTCFilterOptionsPopup = this) ?? new NameScope());
		NameScope.SetNameScope(dTCFilterOptionsPopup, nameScope);
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		dTCFilterOptionsPopup.SetValue(TemplatedView.PaddingProperty, new Thickness(0.0));
		staticResourceExtension.Key = "LightNavBarBackground";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = appThemeBindingExtension;
		array[1] = dTCFilterOptionsPopup;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[3] { nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		object light = staticResourceExtension11.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Light = light;
		staticResourceExtension2.Key = "DarkNavBarBackground";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "DarkNavBarBackground"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = appThemeBindingExtension;
		array2[1] = dTCFilterOptionsPopup;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[3] { nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		object dark = staticResourceExtension12.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(dTCFilterOptionsPopup, VisualElement.BackgroundProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		dTCFilterOptionsPopup.SetBinding(VisualElement.BackgroundProperty, binding);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = verticalStackLayout;
		array3[1] = scrollView;
		array3[2] = dTCFilterOptionsPopup;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 30)));
		object obj4 = staticResourceExtension13.ProvideValue(xamlServiceProvider4);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		translateExtension.Text = "dtc_FilteringOptions";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		translateExtension2.Text = "dtc_ShowArchiveDTC";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsCheckBox.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0));
		settingsCheckBox.SetValue(BindableObject.BindingContextProperty, current);
		bindingExtension.Mode = BindingMode.TwoWay;
		staticResourceExtension4.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = bindingExtension;
		array4[1] = settingsCheckBox;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = dTCFilterOptionsPopup;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(20, 17)));
		object converter = staticResourceExtension14.ProvideValue(xamlServiceProvider5);
		bindingExtension.Converter = (IValueConverter)converter;
		bindingExtension.Path = "HideArchiveDTC";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideArchiveDTC, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideArchiveDTC = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideArchiveDTC")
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
		staticResourceExtension5.Key = "DarkDivider";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "DarkDivider"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = appThemeBindingExtension2;
		array5[1] = grid;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = dTCFilterOptionsPopup;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 19)));
		object dark2 = staticResourceExtension15.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension6.Key = "LightDivider";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "LightDivider"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = appThemeBindingExtension2;
		array6[1] = grid;
		array6[2] = verticalStackLayout;
		array6[3] = scrollView;
		array6[4] = dTCFilterOptionsPopup;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 19)));
		object light2 = staticResourceExtension16.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 19)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
		grid.SetBinding(VisualElement.BackgroundColorProperty, binding4);
		grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
		verticalStackLayout.Children.Add(grid);
		translateExtension3.Text = "dtc_ShowDTCWithUncomplitedTests";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsCheckBox2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0));
		settingsCheckBox2.SetValue(BindableObject.BindingContextProperty, current2);
		translateExtension4.Text = "dtc_ShowDTCWithUncomplitedTestsDescription";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.DescriptionProperty, binding6);
		staticResourceExtension7.Key = "DarkError";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension3;
		array7[1] = settingsCheckBox2;
		array7[2] = verticalStackLayout;
		array7[3] = scrollView;
		array7[4] = dTCFilterOptionsPopup;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 17)));
		object dark3 = staticResourceExtension17.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension8.Key = "LightError";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension3;
		array8[1] = settingsCheckBox2;
		array8[2] = verticalStackLayout;
		array8[3] = scrollView;
		array8[4] = dTCFilterOptionsPopup;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle8, obj9 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 17)));
		object light3 = staticResourceExtension18.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsCheckBox2, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 17)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider11);
		settingsCheckBox2.SetBinding(SettingsItemBase.DescriptionColorProperty, binding7);
		settingsCheckBox2.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension2.Mode = BindingMode.TwoWay;
		staticResourceExtension9.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = bindingExtension2;
		array9[1] = settingsCheckBox2;
		array9[2] = verticalStackLayout;
		array9[3] = scrollView;
		array9[4] = dTCFilterOptionsPopup;
		object obj10;
		xamlServiceProvider12.Add(typeFromHandle9, obj10 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 17)));
		object converter2 = staticResourceExtension19.ProvideValue(xamlServiceProvider12);
		bindingExtension2.Converter = (IValueConverter)converter2;
		bindingExtension2.Path = "HideDTCWithUncomplitedTests";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideDTCWithUncomplitedTests, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideDTCWithUncomplitedTests = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideDTCWithUncomplitedTests")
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
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "OK");
		staticResourceExtension10.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 4];
		array10[0] = settingsButton;
		array10[1] = verticalStackLayout;
		array10[2] = scrollView;
		array10[3] = dTCFilterOptionsPopup;
		object obj11;
		xamlServiceProvider13.Add(typeFromHandle10, obj11 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dTCFilterOptionsPopup));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object obj12 = staticResourceExtension20.ProvideValue(xamlServiceProvider13);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		settingsButton.Tapped += dTCFilterOptionsPopup.SettingsButton_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		scrollView.Content = verticalStackLayout;
		dTCFilterOptionsPopup.SetValue(ContentView.ContentProperty, scrollView);
	}
}
