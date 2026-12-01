using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.DTC;

[XamlFilePath("DTC\\DTCWizardStartPage.xaml")]
public class DTCWizardStartPage : AutoAdjustableContentPage
{
	private bool pageLoadStarted;

	private bool pageLoadFinished;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelSelectBrandWarning;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnSelectBrand;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid panelSelectAction;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnReadDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnClearDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	public DTCWizardStartPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 13);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnDtcErrors");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoadStarted)
		{
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 32);
			pageLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 34);
			InitializeComponent();
			ad.IsVisible = !SharedSettings.Current.AdsProductPurchased;
			pageLoadFinished = true;
			ContentPage_Loaded(this, EventArgs.Empty);
		}
		base.OnNavigatedTo(args);
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 46);
		App.OBDReader.CurrentMode = OBDDataReader.OBDModes.Universal;
		return base.OnBackButtonPressed();
	}

	private async void btnReadDTC_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnReadDTC_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 53);
		btnReadDTC.IsEnabled = false;
		btnClearDTC.IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardSetupPage, DTCWizardSetupPage.DTCMode.Read);
		btnReadDTC.IsEnabled = true;
		btnClearDTC.IsEnabled = true;
	}

	private async void btnClearDTC_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnClearDTC_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 63);
		btnReadDTC.IsEnabled = false;
		btnClearDTC.IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardSetupPage, DTCWizardSetupPage.DTCMode.Clear);
		btnReadDTC.IsEnabled = true;
		btnClearDTC.IsEnabled = true;
	}

	private async void btnSelectBrand_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSelectBrand_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 73);
		btnSelectBrand.IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.Selectors.BrandSelectorPage, new BrandSelectorPageNavigationArgs(null));
		btnSelectBrand.IsEnabled = true;
	}

	private void ContentPage_Loaded(object sender, EventArgs e)
	{
		if (pageLoadFinished)
		{
			LifecycleLogger.LogFire("ContentPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardStartPage.xaml.cs", 83);
			if (string.IsNullOrEmpty(SharedSettings.Current.SelectedBrand))
			{
				panelSelectBrandWarning.IsVisible = true;
				panelSelectAction.IsVisible = false;
			}
			else
			{
				panelSelectBrandWarning.IsVisible = false;
				panelSelectAction.IsVisible = true;
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("panelSelectBrandWarning")]
	[MemberNotNull("btnSelectBrand")]
	[MemberNotNull("panelSelectAction")]
	[MemberNotNull("btnReadDTC")]
	[MemberNotNull("btnClearDTC")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label2 = new Label();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension6 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		Grid grid = new Grid();
		Grid grid2 = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid3 = new Grid();
		DTCWizardStartPage dTCWizardStartPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dTCWizardStartPage = this) ?? new NameScope());
		NameScope.SetNameScope(dTCWizardStartPage, nameScope);
		grid3.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelSelectBrandWarning", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panelSelectBrandWarning";
		}
		label.transientNamescope = nameScope;
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSelectBrand", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnSelectBrand";
		}
		grid2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelSelectAction", (object)grid2);
		if (grid2.StyleId == null)
		{
			grid2.StyleId = "panelSelectAction";
		}
		scrollView.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnReadDTC", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnReadDTC";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnClearDTC", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnClearDTC";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		panelSelectBrandWarning = verticalStackLayout;
		btnSelectBrand = settingsAction;
		panelSelectAction = grid2;
		btnReadDTC = settingsButton;
		btnClearDTC = settingsButton2;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnDtcErrors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dTCWizardStartPage.SetBinding(Page.TitleProperty, binding);
		dTCWizardStartPage.Loaded += dTCWizardStartPage.ContentPage_Loaded;
		staticResourceExtension.Key = "PagePadding";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "PagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid3;
		array[1] = dTCWizardStartPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, dTCWizardStartPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 11)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		grid3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		verticalStackLayout.SetValue(Grid.RowProperty, 0);
		verticalStackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		translateExtension2.Text = "dtc_CarBrandNotSelectedWarning";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		translateExtension3.Text = "dtc_SelectCarBrand";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsAction.Tapped += dTCWizardStartPage.btnSelectBrand_Clicked;
		verticalStackLayout.Children.Add(settingsAction);
		grid3.Children.Add(verticalStackLayout);
		grid2.SetValue(Grid.RowProperty, 0);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		translateExtension4.Text = "dtc_OldStyle_WizardStartPage_InfoText";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding4);
		scrollView.Content = label2;
		grid2.Children.Add(scrollView);
		label3.SetValue(Grid.RowProperty, 1);
		label3.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		translateExtension5.Text = "common_SelectAction";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding5);
		label3.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid2.Children.Add(label3);
		grid.SetValue(Grid.RowProperty, 2);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		translateExtension6.Text = "dtc_btnRead";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension2.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = settingsButton;
		array2[1] = grid;
		array2[2] = grid2;
		array2[3] = grid3;
		array2[4] = dTCWizardStartPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardStartPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 21)));
		object obj4 = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		settingsButton.Tapped += dTCWizardStartPage.btnReadDTC_Clicked;
		grid.Children.Add(settingsButton);
		translateExtension7.Text = "dtc_btnClear";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton2.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension3.Key = "DisconnectSettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "DisconnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = settingsButton2;
		array3[1] = grid;
		array3[2] = grid2;
		array3[3] = grid3;
		array3[4] = dTCWizardStartPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardStartPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 21)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton2.Tapped += dTCWizardStartPage.btnClearDTC_Clicked;
		grid.Children.Add(settingsButton2);
		grid2.Children.Add(grid);
		grid3.Children.Add(grid2);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		grid3.Children.Add(complexAdViewV);
		dTCWizardStartPage.SetValue(ContentPage.ContentProperty, grid3);
	}
}
