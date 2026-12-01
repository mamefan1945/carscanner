using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Storage;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_EULA.xaml")]
public class WelcomePage_EULA : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private bool eulaUpdated;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame eulaActivityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbEULA;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnAgree;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDisagree;

	public WelcomePage_EULA()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_EULA.xaml.cs", 15);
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_EULA.xaml.cs", 37);
			InitializeComponent();
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				if (!eulaUpdated)
				{
					SetEULARus();
				}
			}
			else if (PlatformHelper.AppMarket == Markets.Rustore)
			{
				if (!eulaUpdated)
				{
					SetEULARustore();
				}
			}
			else
			{
				lbEULA.Text = string.Format(Translate.GetString("welcome_EULA"), PlatformHelper.AppMarketTitle);
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void btnAgree_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAgree_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_EULA.xaml.cs", 71);
		btnAgree.IsEnabled = false;
		SharedSettings.Current.FirstTimeLaunch = false;
		if (PlatformHelper.AppMarket != Markets.RUS)
		{
			await AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_AdapterInfo);
		}
		else
		{
			await AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_RusActivation);
		}
		await Task.Delay(1000);
		btnAgree.IsEnabled = true;
		x.a();
	}

	private void btnDisagree_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDisagree_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_EULA.xaml.cs", 89);
		SharedSettings.Current.FirstTimeLaunch = true;
		PlatformHelper.CommonService.QuitApp();
	}

	private async void SetEULARustore()
	{
		LifecycleLogger.LogFire("SetEULARustore", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_EULA.xaml.cs", 97);
		eulaActivityFrame.IsVisible = true;
		lbEULA.Text = "";
		string text = await HttpDownloader.Get("https://www.carscanner.info/eula_rustore.txt");
		if (!string.IsNullOrEmpty(text))
		{
			lbEULA.Text = text;
			eulaUpdated = true;
		}
		else
		{
			using StreamReader streamReader = new StreamReader(await FileSystem.Current.OpenAppPackageFileAsync("rustore_eula.txt"));
			byte[] bytes = Convert.FromBase64String(streamReader.ReadToEnd().Trim());
			string text2 = Encoding.UTF8.GetString(bytes);
			lbEULA.Text = text2;
		}
		eulaActivityFrame.IsVisible = false;
	}

	private async void SetEULARus()
	{
		LifecycleLogger.LogFire("SetEULARus", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_EULA.xaml.cs", 123);
		eulaActivityFrame.IsVisible = true;
		lbEULA.Text = "";
		string text = await HttpDownloader.Get("https://ru.carscanner.info/eula_ru.txt");
		if (!string.IsNullOrEmpty(text))
		{
			lbEULA.Text = text;
			eulaUpdated = true;
		}
		else
		{
			using StreamReader streamReader = new StreamReader(await FileSystem.Current.OpenAppPackageFileAsync("rus_eula.txt"));
			byte[] bytes = Convert.FromBase64String(streamReader.ReadToEnd().Trim());
			string text2 = Encoding.UTF8.GetString(bytes);
			lbEULA.Text = text2;
		}
		eulaActivityFrame.IsVisible = false;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("eulaActivityFrame")]
	[MemberNotNull("lbEULA")]
	[MemberNotNull("btnAgree")]
	[MemberNotNull("btnDisagree")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Image image = new Image();
		ActivityFrame activityFrame = new ActivityFrame();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		Label label = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid = new Grid();
		WelcomePage_EULA welcomePage_EULA;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_EULA = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_EULA, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_EULA);
		if (welcomePage_EULA.StyleId == null)
		{
			welcomePage_EULA.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		image.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("eulaActivityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "eulaActivityFrame";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbEULA", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbEULA";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAgree", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnAgree";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDisagree", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnDisagree";
		}
		page = welcomePage_EULA;
		eulaActivityFrame = activityFrame;
		lbEULA = label;
		btnAgree = settingsButton;
		btnDisagree = settingsButton2;
		translateExtension.Text = "welcome_EULA_Title";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_EULA.SetBinding(Page.TitleProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 4.0);
		scrollView.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = scrollView;
		array[1] = grid;
		array[2] = welcomePage_EULA;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, ScrollView.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_EULA));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 13)));
		object obj2 = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		scrollView.SetValue(ScrollView.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = verticalStackLayout;
		array2[1] = scrollView;
		array2[2] = grid;
		array2[3] = welcomePage_EULA;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_EULA));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 48)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		staticResourceExtension3.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = image;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = welcomePage_EULA;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, View.MarginProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_EULA));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 21)));
		object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
		image.SetValue(View.MarginProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(Thickness)obj6) : obj6);
		image.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		appThemeBindingExtension.Light = "logo200.png";
		appThemeBindingExtension.Dark = "logo200_white.png";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(image, Image.SourceProperty));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 21)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		image.SetBinding(Image.SourceProperty, binding2);
		verticalStackLayout.Children.Add(image);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		verticalStackLayout.Children.Add(activityFrame);
		staticResourceExtension4.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = welcomePage_EULA;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, Label.FontSizeProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_EULA));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 40)));
		object obj8 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		label.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
		verticalStackLayout.Children.Add(label);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension2.Text = "welcome_AGREE";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension5.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsButton;
		array5[1] = grid;
		array5[2] = welcomePage_EULA;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_EULA));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 13)));
		object obj10 = staticResourceExtension11.ProvideValue(xamlServiceProvider6);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		settingsButton.Tapped += welcomePage_EULA.btnAgree_Tapped;
		grid.Children.Add(settingsButton);
		translateExtension3.Text = "welcome_DISAGREE";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsButton2.SetValue(Grid.RowProperty, 2);
		staticResourceExtension6.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 3];
		array6[0] = settingsButton2;
		array6[1] = grid;
		array6[2] = welcomePage_EULA;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_EULA));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 13)));
		object obj12 = staticResourceExtension12.ProvideValue(xamlServiceProvider7);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		settingsButton2.Tapped += welcomePage_EULA.btnDisagree_Tapped;
		grid.Children.Add(settingsButton2);
		welcomePage_EULA.SetValue(ContentPage.ContentProperty, grid);
	}
}
