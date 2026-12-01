using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_AdapterInfo.xaml")]
public class WelcomePage_AdapterInfo : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label iosAdapterLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label droidAdapterLabel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnOpenInfo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public WelcomePage_AdapterInfo()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_AdapterInfo.xaml.cs", 11);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Adapter");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_AdapterInfo.xaml.cs", 33);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_AdapterInfo.xaml.cs", 50);
		try
		{
			btnNext.IsEnabled = false;
			await AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_Interface);
			await Task.Delay(1000);
		}
		catch
		{
		}
		finally
		{
			btnNext.IsEnabled = true;
		}
	}

	private async void btnOpenInfo_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOpenInfo_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_AdapterInfo.xaml.cs", 69);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/choosing-obdii-adapter/");
		}
		catch
		{
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("iosAdapterLabel")]
	[MemberNotNull("droidAdapterLabel")]
	[MemberNotNull("btnOpenInfo")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		Image image = new Image();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		On obj = new On();
		On obj2 = new On();
		OnPlatform<bool> onPlatform = new OnPlatform<bool>();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		On obj3 = new On();
		On obj4 = new On();
		OnPlatform<bool> onPlatform2 = new OnPlatform<bool>();
		Label label2 = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		WelcomePage_AdapterInfo welcomePage_AdapterInfo;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_AdapterInfo = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_AdapterInfo, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_AdapterInfo);
		if (welcomePage_AdapterInfo.StyleId == null)
		{
			welcomePage_AdapterInfo.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		image.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("iosAdapterLabel", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "iosAdapterLabel";
		}
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("droidAdapterLabel", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "droidAdapterLabel";
		}
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOpenInfo", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnOpenInfo";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		page = welcomePage_AdapterInfo;
		iosAdapterLabel = label;
		droidAdapterLabel = label2;
		btnOpenInfo = settingsAction;
		btnNext = settingsButton;
		translateExtension.Text = "settingsRoot_Adapter";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_AdapterInfo.SetBinding(Page.TitleProperty, binding);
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
		array[3] = welcomePage_AdapterInfo;
		object obj5;
		xamlServiceProvider.Add(typeFromHandle, obj5 = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_AdapterInfo));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 48)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		staticResourceExtension2.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = image;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = welcomePage_AdapterInfo;
		object obj7;
		xamlServiceProvider2.Add(typeFromHandle2, obj7 = new SimpleValueTargetProvider(array2, View.MarginProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_AdapterInfo));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 21)));
		object obj8 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		image.SetValue(View.MarginProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(Thickness)obj8) : obj8);
		image.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		image.SetValue(Image.SourceProperty, ImageSource.FromFile("elm327.png"));
		verticalStackLayout.Children.Add(image);
		staticResourceExtension3.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_AdapterInfo;
		object obj9;
		xamlServiceProvider3.Add(typeFromHandle3, obj9 = new SimpleValueTargetProvider(array3, View.MarginProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_AdapterInfo));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 21)));
		object obj10 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		label.SetValue(View.MarginProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(Thickness)obj10) : obj10);
		translateExtension2.Text = "welcome_ios_OBDADAPTER";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		obj.Platform = new List<string>(1) { "iOS" };
		obj.Value = "True";
		onPlatform.Platforms.Add(obj);
		obj2.Platform = new List<string>(1) { "Android" };
		obj2.Value = "False";
		onPlatform.Platforms.Add(obj2);
		label.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform);
		verticalStackLayout.Children.Add(label);
		staticResourceExtension4.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label2;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = welcomePage_AdapterInfo;
		object obj11;
		xamlServiceProvider4.Add(typeFromHandle4, obj11 = new SimpleValueTargetProvider(array4, View.MarginProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_AdapterInfo));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 21)));
		object obj12 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		label2.SetValue(View.MarginProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(Thickness)obj12) : obj12);
		translateExtension3.Text = "welcome_droid_OBDADAPTER";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding3);
		obj3.Platform = new List<string>(1) { "iOS" };
		obj3.Value = "False";
		onPlatform2.Platforms.Add(obj3);
		obj4.Platform = new List<string>(1) { "Android" };
		obj4.Value = "True";
		onPlatform2.Platforms.Add(obj4);
		label2.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform2);
		verticalStackLayout.Children.Add(label2);
		translateExtension4.Text = "welcome_ReadMoreAtCarscannerInfo";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsAction.Tapped += welcomePage_AdapterInfo.btnOpenInfo_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension5.Text = "common_Next";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension5.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsButton;
		array5[1] = grid;
		array5[2] = welcomePage_AdapterInfo;
		object obj13;
		xamlServiceProvider5.Add(typeFromHandle5, obj13 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_AdapterInfo));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 13)));
		object obj14 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		settingsButton.Tapped += welcomePage_AdapterInfo.btnNext_Tapped;
		grid.Children.Add(settingsButton);
		welcomePage_AdapterInfo.SetValue(ContentPage.ContentProperty, grid);
	}
}
