using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.OBD2;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsELMFailPage.xaml")]
public class SettingsELMFailPage : ContentPage
{
	private volatile bool wasLoaded;

	private volatile bool loadStarted;

	public SettingsELMFailPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsELMFailPage.xaml.cs", 7);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsAdapter_ELM_Errors");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsELMFailPage.xaml.cs", 29);
			InitializeComponent();
			BindingContext = App.OBDReader.ELMStatus;
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StringIENumerableToStringConverter stringIENumerableToStringConverter = new StringIENumerableToStringConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsLabel settingsLabel2 = new SettingsLabel();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsLabel settingsLabel3 = new SettingsLabel();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsLongTextEditor settingsLongTextEditor = new SettingsLongTextEditor();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsELMFailPage settingsELMFailPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsELMFailPage = this) ?? new NameScope());
		NameScope.SetNameScope(settingsELMFailPage, nameScope);
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		settingsLabel2.transientNamescope = nameScope;
		settingsLabel3.transientNamescope = nameScope;
		settingsLongTextEditor.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		translateExtension.Text = "settingsAdapter_ELM_Errors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsELMFailPage.SetBinding(Page.TitleProperty, binding);
		settingsELMFailPage.Resources.Add("StringIENumerableToStringConverter", stringIENumerableToStringConverter);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = settingsELMFailPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsELMFailPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 57)));
		object obj2 = staticResourceExtension5.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "settings_ELM_Errors_NoResponseReceived";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding2);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "NoFinishCharacterErrors";
		bindingExtension.TypedBinding = new TypedBinding<ELMState, int>((ELMState P_0) => (P_0 != null) ? (P_0.NoFinishCharacterErrors, true) : default((int, bool)), null, new Tuple<Func<ELMState, object>, string>[1]
		{
			new Tuple<Func<ELMState, object>, string>((ELMState P_0) => P_0, "NoFinishCharacterErrors")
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
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension3.Text = "settings_ELM_Errors_LineSymbolFail";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "WrongNewLineCharactersCounter";
		bindingExtension2.TypedBinding = new TypedBinding<ELMState, int>((ELMState P_0) => (P_0 != null) ? (P_0.WrongNewLineCharactersCounter, true) : default((int, bool)), null, new Tuple<Func<ELMState, object>, string>[1]
		{
			new Tuple<Func<ELMState, object>, string>((ELMState P_0) => P_0, "WrongNewLineCharactersCounter")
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
		settingsLabel2.SetBinding(SettingsLabel.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsLabel2);
		translateExtension4.Text = "settings_ELM_Errors_UnexpectedELMResetDetected";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "ELMUnexpectedResetDetected";
		bindingExtension3.TypedBinding = new TypedBinding<ELMState, bool>((ELMState P_0) => (P_0 != null) ? (P_0.ELMUnexpectedResetDetected, true) : default((bool, bool)), null, new Tuple<Func<ELMState, object>, string>[1]
		{
			new Tuple<Func<ELMState, object>, string>((ELMState P_0) => P_0, "ELMUnexpectedResetDetected")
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
		settingsLabel3.SetBinding(SettingsLabel.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsLabel3);
		translateExtension5.Text = "settings_ELM_Errors_ATCommandNotSupported";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsLongTextEditor.SetBinding(SettingsVerticalItemBase.TitleProperty, binding5);
		settingsLongTextEditor.SetValue(VisualElement.IsEnabledProperty, false);
		staticResourceExtension2.Key = "StringIENumerableToStringConverter";
		bindingExtension4.Converter = stringIENumerableToStringConverter;
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "ATCommandsNotSupported";
		bindingExtension4.TypedBinding = new TypedBinding<ELMState, HashSet<string>>((ELMState P_0) => (P_0 != null) ? (P_0.ATCommandsNotSupported, true) : default((HashSet<string>, bool)), null, new Tuple<Func<ELMState, object>, string>[1]
		{
			new Tuple<Func<ELMState, object>, string>((ELMState P_0) => P_0, "ATCommandsNotSupported")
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
		settingsLongTextEditor.SetBinding(SettingsLongTextEditor.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsLongTextEditor);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		xamlServiceProvider2.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 17)));
		object obj3 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? ((object)(bool)obj3) : obj3);
		staticResourceExtension3.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = appThemeBindingExtension;
		array2[1] = boxView;
		array2[2] = verticalStackLayout;
		array2[3] = scrollView;
		array2[4] = settingsELMFailPage;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle2, obj4 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsELMFailPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 17)));
		object light = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		staticResourceExtension4.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = appThemeBindingExtension;
		array3[1] = boxView;
		array3[2] = verticalStackLayout;
		array3[3] = scrollView;
		array3[4] = settingsELMFailPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsELMFailPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 17)));
		object dark = staticResourceExtension7.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 17)));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		boxView.SetBinding(BoxView.ColorProperty, binding6);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsELMFailPage.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
