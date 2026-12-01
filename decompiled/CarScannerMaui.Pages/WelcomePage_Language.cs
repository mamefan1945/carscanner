using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Localization;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_Language.xaml")]
public class WelcomePage_Language : AutoAdjustableContentPage
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_49
	{
		internal object[] parentValues;

		internal WelcomePage_Language root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			BindingExtension bindingExtension = new BindingExtension();
			SharedSettings current = SharedSettings.Current;
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsRadioItem, value);
			bindingExtension.Path = "DisplayName";
			bindingExtension.TypedBinding = new TypedBinding<LanguageDefinition, string>((LanguageDefinition P_0) => ((object)P_0 != null) ? (P_0.DisplayName, true) : default((string, bool)), null, new Tuple<Func<LanguageDefinition, object>, string>[1]
			{
				new Tuple<Func<LanguageDefinition, object>, string>((LanguageDefinition P_0) => P_0, "DisplayName")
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
			settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
			bindingExtension2.Source = current;
			bindingExtension2.Path = "Language";
			bindingExtension2.Mode = BindingMode.TwoWay;
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("localization", "clr-namespace:CarScannerMaui.Localization");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_49).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider);
			settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, binding);
			bindingExtension3.Path = "Id";
			bindingExtension3.TypedBinding = new TypedBinding<LanguageDefinition, int>((LanguageDefinition P_0) => ((object)P_0 != null) ? (P_0.Id, true) : default((int, bool)), (LanguageDefinition P_0, int P_1) =>
			{
				if ((object)P_0 != null)
				{
					P_0.Id = P_1;
				}
			}, new Tuple<Func<LanguageDefinition, object>, string>[1]
			{
				new Tuple<Func<LanguageDefinition, object>, string>((LanguageDefinition P_0) => P_0, "Id")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension3.TypedBinding;
			settingsRadioItem.SetBinding(SettingsRadioItem.ValueProperty, typedBinding2);
			return settingsRadioItem;
		}
	}

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout stackLanguages;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOK;

	public WelcomePage_Language()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Language.xaml.cs", 11);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("welcome_CarScanner");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Language.xaml.cs", 33);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void btnOK_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOK_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Language.xaml.cs", 50);
		btnOK.IsEnabled = false;
		await AppNavigation.SetRootPageAsync(new WelcomePage_EULA());
		await Task.Delay(1000);
		btnOK.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("stackLanguages")]
	[MemberNotNull("btnOK")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		SharedSettings current = SharedSettings.Current;
		IReadOnlyList<LanguageDefinition> displayItems = LanguageCatalog.DisplayItems;
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		WelcomePage_Language welcomePage_Language;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_Language = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_Language, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_Language);
		if (welcomePage_Language.StyleId == null)
		{
			welcomePage_Language.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("stackLanguages", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "stackLanguages";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOK", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnOK";
		}
		page = welcomePage_Language;
		stackLanguages = verticalStackLayout;
		btnOK = settingsButton;
		translateExtension.Text = "welcome_CarScanner";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_Language.SetBinding(Page.TitleProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 4.0);
		label.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = label;
		array[1] = grid;
		array[2] = welcomePage_Language;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_Language));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 13)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "welcome_ChooseLanguage";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		grid.Children.Add(label);
		scrollView.SetValue(Grid.RowProperty, 1);
		scrollView.SetValue(BindableObject.BindingContextProperty, current);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout.SetValue(BindableLayout.ItemsSourceProperty, displayItems);
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = verticalStackLayout;
		array2[1] = scrollView;
		array2[2] = grid;
		array2[3] = welcomePage_Language;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Language));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 17)));
		object obj4 = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		object[] array3 = new object[0 + 5];
		array3[0] = dataTemplate;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_Language;
		object[] parentValues = array3;
		WelcomePage_Language root = welcomePage_Language;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			BindingExtension bindingExtension = new BindingExtension();
			SharedSettings current2 = SharedSettings.Current;
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsRadioItem, value);
			bindingExtension.Path = "DisplayName";
			bindingExtension.TypedBinding = new TypedBinding<LanguageDefinition, string>((LanguageDefinition P_0) => ((object)P_0 != null) ? (P_0.DisplayName, true) : default((string, bool)), null, new Tuple<Func<LanguageDefinition, object>, string>[1]
			{
				new Tuple<Func<LanguageDefinition, object>, string>((LanguageDefinition P_0) => P_0, "DisplayName")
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
			settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
			bindingExtension2.Source = current2;
			bindingExtension2.Path = "Language";
			bindingExtension2.Mode = BindingMode.TwoWay;
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver.Add("localization", "clr-namespace:CarScannerMaui.Localization");
			xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_49).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
			settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, binding3);
			bindingExtension3.Path = "Id";
			bindingExtension3.TypedBinding = new TypedBinding<LanguageDefinition, int>((LanguageDefinition P_0) => ((object)P_0 != null) ? (P_0.Id, true) : default((int, bool)), (LanguageDefinition P_0, int P_1) =>
			{
				if ((object)P_0 != null)
				{
					P_0.Id = P_1;
				}
			}, new Tuple<Func<LanguageDefinition, object>, string>[1]
			{
				new Tuple<Func<LanguageDefinition, object>, string>((LanguageDefinition P_0) => P_0, "Id")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension3.TypedBinding;
			settingsRadioItem.SetBinding(SettingsRadioItem.ValueProperty, typedBinding2);
			return settingsRadioItem;
		};
		verticalStackLayout.SetValue(BindableLayout.ItemTemplateProperty, dataTemplate);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension3.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = settingsButton;
		array4[1] = grid;
		array4[2] = welcomePage_Language;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_Language));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 13)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += welcomePage_Language.btnOK_Tapped;
		grid.Children.Add(settingsButton);
		welcomePage_Language.SetValue(ContentPage.ContentProperty, grid);
	}
}
