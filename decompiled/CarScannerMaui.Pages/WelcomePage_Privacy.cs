using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_Privacy.xaml")]
public class WelcomePage_Privacy : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem panelAdsSelection1;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem panelAdsSelection2;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPrivacypolicy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btniOSTermsOfUse;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public WelcomePage_Privacy()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Privacy.xaml.cs", 12);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("welcome_Privacy");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Privacy.xaml.cs", 37);
			InitializeComponent();
			if (PlatformHelper.AppMarket != Markets.RUS && PlatformHelper.AppMarket != Markets.Rustore)
			{
				_ = PlatformHelper.AppMarket;
				_ = 2;
			}
			if (OperatingSystem.IsIOS() && PlatformHelper.IOSService.TrackingRequestHelper_ShouldRequestTracking())
			{
				panelAdsSelection1.IsVisible = false;
				panelAdsSelection2.IsVisible = false;
			}
			if (!SharedSettings.Current.AdsProductPurchased)
			{
				PlatformHelper.CommonService.DisplayUMPConsentRequest();
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void btnPrivacypolicy_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPrivacypolicy_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Privacy.xaml.cs", 68);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/privacy-policy/");
		}
		catch
		{
		}
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Privacy.xaml.cs", 78);
		btnNext.IsEnabled = false;
		await AppNavigation.SetRootPageAsync(new SimpleMainPage());
		await Task.Delay(1000);
		btnNext.IsEnabled = true;
	}

	private async void btniOSTermsOfUse_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btniOSTermsOfUse_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Privacy.xaml.cs", 90);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/ios-tos/");
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("panelAdsSelection1")]
	[MemberNotNull("panelAdsSelection2")]
	[MemberNotNull("btnPrivacypolicy")]
	[MemberNotNull("btniOSTermsOfUse")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension6 = new TranslateExtension();
		On obj = new On();
		On obj2 = new On();
		OnPlatform<bool> onPlatform = new OnPlatform<bool>();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		Grid grid = new Grid();
		WelcomePage_Privacy welcomePage_Privacy;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_Privacy = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_Privacy, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_Privacy);
		if (welcomePage_Privacy.StyleId == null)
		{
			welcomePage_Privacy.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelAdsSelection1", (object)settingsRadioItem);
		if (settingsRadioItem.StyleId == null)
		{
			settingsRadioItem.StyleId = "panelAdsSelection1";
		}
		settingsRadioItem2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelAdsSelection2", (object)settingsRadioItem2);
		if (settingsRadioItem2.StyleId == null)
		{
			settingsRadioItem2.StyleId = "panelAdsSelection2";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPrivacypolicy", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnPrivacypolicy";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btniOSTermsOfUse", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btniOSTermsOfUse";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnNext";
		}
		page = welcomePage_Privacy;
		panelAdsSelection1 = settingsRadioItem;
		panelAdsSelection2 = settingsRadioItem2;
		btnPrivacypolicy = settingsButton;
		btniOSTermsOfUse = settingsButton2;
		btnNext = settingsButton3;
		translateExtension.Text = "welcome_Privacy";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_Privacy.SetBinding(Page.TitleProperty, binding);
		welcomePage_Privacy.SetValue(BindableObject.BindingContextProperty, current);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = welcomePage_Privacy;
		object obj3;
		xamlServiceProvider.Add(typeFromHandle, obj3 = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Privacy));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 48)));
		object obj4 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.None);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = welcomePage_Privacy;
		object obj5;
		xamlServiceProvider2.Add(typeFromHandle2, obj5 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Privacy));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 21)));
		object obj6 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension2.Text = "welcome_GDPR_Consent_Text";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		translateExtension3.Text = "welcome_GDPR_PersonalizedAds";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "GDPR_ShowPersonalyzed";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.GDPR_ShowPersonalyzed, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GDPR_ShowPersonalyzed = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "GDPR_ShowPersonalyzed")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding);
		staticResourceExtension3.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = settingsRadioItem;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_Privacy;
		object obj7;
		xamlServiceProvider3.Add(typeFromHandle3, obj7 = new SimpleValueTargetProvider(array3, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Privacy));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 21)));
		object obj8 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension4.Text = "welcome_GDPR_NonPersonalizedAds";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "GDPR_ShowPersonalyzed";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.GDPR_ShowPersonalyzed, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.GDPR_ShowPersonalyzed = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "GDPR_ShowPersonalyzed")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		staticResourceExtension4.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = settingsRadioItem2;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = welcomePage_Privacy;
		object obj9;
		xamlServiceProvider4.Add(typeFromHandle4, obj9 = new SimpleValueTargetProvider(array4, SettingsRadioItem.ValueProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Privacy));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		object obj10 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension5.Text = "settingsInfo_PrivacyPolicy";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsButton.Tapped += welcomePage_Privacy.btnPrivacypolicy_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension6.Text = "settingsInfo_TermsOfUse";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton2.Tapped += welcomePage_Privacy.btniOSTermsOfUse_Tapped;
		obj.Platform = new List<string>(1) { "iOS" };
		obj.Value = "True";
		onPlatform.Platforms.Add(obj);
		obj2.Platform = new List<string>(1) { "Android" };
		obj2.Value = "False";
		onPlatform.Platforms.Add(obj2);
		settingsButton2.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform);
		verticalStackLayout.Children.Add(settingsButton2);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension7.Text = "common_Next";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton3.SetValue(Grid.RowProperty, 1);
		staticResourceExtension5.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsButton3;
		array5[1] = grid;
		array5[2] = welcomePage_Privacy;
		object obj11;
		xamlServiceProvider5.Add(typeFromHandle5, obj11 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_Privacy));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 13)));
		object obj12 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		settingsButton3.Tapped += welcomePage_Privacy.btnNext_Tapped;
		grid.Children.Add(settingsButton3);
		welcomePage_Privacy.SetValue(ContentPage.ContentProperty, grid);
	}
}
