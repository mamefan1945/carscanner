using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\Selectors\\BrandSelectorPage.xaml")]
public class BrandSelectorPage : ContentPage, IQueryAttributable
{
	private PageRoute NextNavigationPage;

	private bool wasLoaded;

	private bool loadStarted;

	private bool _firstScrolled;

	private ProfileV2Model model;

	private volatile bool tapped_Lock;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid layoutRootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView collectionView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public BrandsViewModel ViewModel { get; private set; }

	public BrandSelectorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BrandSelectorPage.xaml.cs", 18);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsBrandSelector_ChooseCarBrand");
		model = new ProfileV2Model();
		ViewModel = new BrandsViewModel(model);
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		try
		{
			BrandSelectorPageNavigationArgs required = NavigationArgumentReader.GetRequired<BrandSelectorPageNavigationArgs>(query);
			NextNavigationPage = required.NextNavigationPage;
		}
		catch (Exception)
		{
		}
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BrandSelectorPage.xaml.cs", 61);
			wasLoaded = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BrandSelectorPage.xaml.cs", 63);
			InitializeComponent();
			BindingContext = ViewModel;
			if (!_firstScrolled)
			{
				_firstScrolled = true;
				int num = model.Brands.IndexOf(SharedSettings.Current.SelectedBrand);
				if (num >= 0)
				{
					collectionView.ScrollTo(num, -1, ScrollToPosition.Center, animate: false);
				}
			}
		}
		base.OnNavigatedTo(args);
	}

	private void SettingsLabel_Tapped(object sender, EventArgs e)
	{
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BrandSelectorPage.xaml.cs", 110);
		if (tapped_Lock)
		{
			return;
		}
		tapped_Lock = true;
		try
		{
			_ = 4;
			try
			{
				PlatformHelper.CommonService.HideKeyboard();
				if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }))
				{
					return;
				}
				string brand = bindingContext as string;
				if (brand == null)
				{
					return;
				}
				LifecycleLogger.Log(brand, "TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\BrandSelectorPage.xaml.cs", 119);
				activityFrame.IsVisible = true;
				List<ProfileCatalogFitmentV8> profiles = model.GetCatalogProfilesForBrandWithFilter(brand, "");
				if (profiles.Count == 1 && profiles[0].Name.Contains("OBD"))
				{
					if (await (App.GetCurrentPage()?.DisplayAlert(App.LocalizationManager["settingsBrandSelector_ApplyProfileQuestion"], brand + " " + profiles[0].Name, "OK", App.LocalizationManager["common_Cancel"])))
					{
						IsEnabled = false;
						try
						{
							await Task.Run(() =>
							{
								model.LoadTechnicalProfile(profiles[0]).Apply(brand, forceReplaceDashboard: false);
							});
						}
						finally
						{
							activityFrame.IsVisible = false;
							IsEnabled = true;
						}
						if (NextNavigationPage == null)
						{
							await AppNavigation.GoBackAsync();
						}
						else
						{
							await AppNavigation.GoToAsync(NextNavigationPage);
						}
					}
					else
					{
						activityFrame.IsVisible = false;
					}
				}
				else
				{
					await AppNavigation.GoToAsync(AppRoutes.Selectors.ProfileSelectorPage, new ProfileSelectorPageNavigationArgs(model, brand, this, NextNavigationPage));
					activityFrame.IsVisible = false;
				}
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			activityFrame.IsVisible = false;
			IsEnabled = true;
			await Task.Delay(500);
			tapped_Lock = false;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("layoutRootGrid")]
	[MemberNotNull("collectionView")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SelectedBrandToCheckmarkConverter value = new SelectedBrandToCheckmarkConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		BrandSelectorPage brandSelectorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(brandSelectorPage = this) ?? new NameScope());
		NameScope.SetNameScope(brandSelectorPage, nameScope);
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("layoutRootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "layoutRootGrid";
		}
		customEntry.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collectionView", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "collectionView";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		layoutRootGrid = grid;
		this.collectionView = collectionView;
		this.activityFrame = activityFrame;
		collectionView.Resources = resourceDictionary;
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
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		object[] array = new object[0 + 5];
		array[0] = dataTemplate;
		array[1] = resourceDictionary;
		array[2] = collectionView;
		array[3] = grid;
		array[4] = brandSelectorPage;
		object[] parentValues = array;
		BrandSelectorPage root = brandSelectorPage;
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
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			Label label2 = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope43 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope43);
			tapGestureRecognizer.transientNamescope = nameScope43;
			label.transientNamescope = nameScope43;
			label2.transientNamescope = nameScope43;
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
			staticResourceExtension5.Key = "LightNavBarBackground";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "LightNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array4 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array4, 1, length);
			array4[0] = grid2;
			object obj3;
			xamlServiceProvider3.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array4, VisualElement.BackgroundColorProperty, new NameScope[7] { nameScope43, nameScope43, nameScope32, nameScope31, nameScope20, nameScope8, nameScope2 }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 29)));
			object obj4 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
			grid2.SetValue(VisualElement.BackgroundColorProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 10.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			label.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(48, 33)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
			((IDynamicResourceHandler)label).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension3.Mode = BindingMode.OneTime;
			bindingExtension3.Path = ".";
			bindingExtension3.TypedBinding = new TypedBinding<string, string>((string P_0) => (P_0, true), null, null);
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension3.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding3);
			staticResourceExtension6.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length2;
			object[] array5 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array5, 2, length2);
			array5[0] = label;
			array5[1] = grid2;
			object obj5;
			xamlServiceProvider5.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array5, Label.TextColorProperty, new NameScope[8] { nameScope43, nameScope43, nameScope43, nameScope32, nameScope31, nameScope20, nameScope8, nameScope2 }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 33)));
			object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
			label.SetValue(Label.TextColorProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(Label.FontSizeProperty, 24.0);
			staticResourceExtension7.Key = "SelectedBrandToCheckmarkConverter";
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
			{
				Key = "SelectedBrandToCheckmarkConverter"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length3;
			object[] array6 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array6, 3, length3);
			array6[0] = bindingExtension4;
			array6[1] = label2;
			array6[2] = grid2;
			object obj7;
			xamlServiceProvider6.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array6, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope43, nameScope43, nameScope43, nameScope43, nameScope32, nameScope31, nameScope20, nameScope8, nameScope2 }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 33)));
			object converter = staticResourceExtension11.ProvideValue(xamlServiceProvider6);
			bindingExtension4.Converter = (IValueConverter)converter;
			bindingExtension4.Mode = BindingMode.OneTime;
			bindingExtension4.Path = ".";
			bindingExtension4.TypedBinding = new TypedBinding<string, string>((string P_0) => (P_0, true), null, null);
			bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
			bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
			bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
			bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
			bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
			bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
			bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
			bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
			BindingBase typedBinding4 = bindingExtension4.TypedBinding;
			label2.SetBinding(Label.TextProperty, typedBinding4);
			staticResourceExtension8.Key = "LightAccentSecondary";
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
			{
				Key = "LightAccentSecondary"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length4;
			object[] array7 = new object[(length4 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array7, 2, length4);
			array7[0] = label2;
			array7[1] = grid2;
			object obj8;
			xamlServiceProvider7.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array7, Label.TextColorProperty, new NameScope[8] { nameScope43, nameScope43, nameScope43, nameScope32, nameScope31, nameScope20, nameScope8, nameScope2 }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 33)));
			object obj9 = staticResourceExtension12.ProvideValue(xamlServiceProvider7);
			label2.SetValue(Label.TextColorProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
			grid2.Children.Add(label2);
			return grid2;
		};
		resourceDictionary.Add("LightBrandTemplate", dataTemplate);
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		NameScope _scope70 = nameScope;
		NameScope _scope71 = nameScope;
		NameScope _scope72 = nameScope;
		NameScope _scope73 = nameScope;
		NameScope _scope74 = nameScope;
		NameScope _scope75 = nameScope;
		NameScope _scope76 = nameScope;
		NameScope _scope77 = nameScope;
		NameScope _scope78 = nameScope;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		object[] array2 = new object[0 + 5];
		array2[0] = dataTemplate2;
		array2[1] = resourceDictionary;
		array2[2] = collectionView;
		array2[3] = grid;
		array2[4] = brandSelectorPage;
		object[] parentValues2 = array2;
		BrandSelectorPage root2 = brandSelectorPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope41;
			NameScope nameScope3 = _scope42;
			NameScope nameScope4 = _scope43;
			NameScope nameScope5 = _scope44;
			NameScope nameScope6 = _scope45;
			NameScope nameScope7 = _scope46;
			NameScope nameScope8 = _scope47;
			NameScope nameScope9 = _scope48;
			NameScope nameScope10 = _scope49;
			NameScope nameScope11 = _scope50;
			NameScope nameScope12 = _scope51;
			NameScope nameScope13 = _scope52;
			NameScope nameScope14 = _scope53;
			NameScope nameScope15 = _scope54;
			NameScope nameScope16 = _scope55;
			NameScope nameScope17 = _scope56;
			NameScope nameScope18 = _scope57;
			NameScope nameScope19 = _scope58;
			NameScope nameScope20 = _scope59;
			NameScope nameScope21 = _scope60;
			NameScope nameScope22 = _scope61;
			NameScope nameScope23 = _scope62;
			NameScope nameScope24 = _scope63;
			NameScope nameScope25 = _scope64;
			NameScope nameScope26 = _scope65;
			NameScope nameScope27 = _scope66;
			NameScope nameScope28 = _scope67;
			NameScope nameScope29 = _scope68;
			NameScope nameScope30 = _scope69;
			NameScope nameScope31 = _scope70;
			NameScope nameScope32 = _scope71;
			NameScope nameScope33 = _scope72;
			NameScope nameScope34 = _scope73;
			NameScope nameScope35 = _scope74;
			NameScope nameScope36 = _scope75;
			NameScope nameScope37 = _scope76;
			NameScope nameScope38 = _scope77;
			NameScope nameScope39 = _scope78;
			NameScope nameScope40 = _scope79;
			NameScope nameScope41 = _scope80;
			NameScope nameScope42 = _scope81;
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			Label label2 = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope43 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope43);
			tapGestureRecognizer.transientNamescope = nameScope43;
			label.transientNamescope = nameScope43;
			label2.transientNamescope = nameScope43;
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
			staticResourceExtension5.Key = "DarkNavBarBackground";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "DarkNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length;
			object[] array4 = new object[(length = parentValues2.Length) + 1];
			Array.Copy(parentValues2, 0, array4, 1, length);
			array4[0] = grid2;
			object obj3;
			xamlServiceProvider3.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array4, VisualElement.BackgroundColorProperty, new NameScope[7] { nameScope43, nameScope43, nameScope35, nameScope31, nameScope20, nameScope8, nameScope2 }, root2));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 29)));
			object obj4 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
			grid2.SetValue(VisualElement.BackgroundColorProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 10.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
			tapGestureRecognizer.Tapped += root2.TapGestureRecognizer_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			label.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 33)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
			((IDynamicResourceHandler)label).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension3.Mode = BindingMode.OneTime;
			bindingExtension3.Path = ".";
			bindingExtension3.TypedBinding = new TypedBinding<string, string>((string P_0) => (P_0, true), null, null);
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding3 = bindingExtension3.TypedBinding;
			label.SetBinding(Label.TextProperty, typedBinding3);
			staticResourceExtension6.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length2;
			object[] array5 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array5, 2, length2);
			array5[0] = label;
			array5[1] = grid2;
			object obj5;
			xamlServiceProvider5.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array5, Label.TextColorProperty, new NameScope[8] { nameScope43, nameScope43, nameScope43, nameScope35, nameScope31, nameScope20, nameScope8, nameScope2 }, root2));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 33)));
			object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
			label.SetValue(Label.TextColorProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label);
			label2.SetValue(Grid.ColumnProperty, 1);
			label2.SetValue(Label.FontSizeProperty, 24.0);
			staticResourceExtension7.Key = "SelectedBrandToCheckmarkConverter";
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
			{
				Key = "SelectedBrandToCheckmarkConverter"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length3;
			object[] array6 = new object[(length3 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array6, 3, length3);
			array6[0] = bindingExtension4;
			array6[1] = label2;
			array6[2] = grid2;
			object obj7;
			xamlServiceProvider6.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array6, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope43, nameScope43, nameScope43, nameScope43, nameScope35, nameScope31, nameScope20, nameScope8, nameScope2 }, root2));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(101, 33)));
			object converter = staticResourceExtension11.ProvideValue(xamlServiceProvider6);
			bindingExtension4.Converter = (IValueConverter)converter;
			bindingExtension4.Mode = BindingMode.OneTime;
			bindingExtension4.Path = ".";
			bindingExtension4.TypedBinding = new TypedBinding<string, string>((string P_0) => (P_0, true), null, null);
			bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
			bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
			bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
			bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
			bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
			bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
			bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
			bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
			BindingBase typedBinding4 = bindingExtension4.TypedBinding;
			label2.SetBinding(Label.TextProperty, typedBinding4);
			staticResourceExtension8.Key = "DarkAccentSecondary";
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
			{
				Key = "DarkAccentSecondary"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length4;
			object[] array7 = new object[(length4 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array7, 2, length4);
			array7[0] = label2;
			array7[1] = grid2;
			object obj8;
			xamlServiceProvider7.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array7, Label.TextColorProperty, new NameScope[8] { nameScope43, nameScope43, nameScope43, nameScope35, nameScope31, nameScope20, nameScope8, nameScope2 }, root2));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj8);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj8);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 33)));
			object obj9 = staticResourceExtension12.ProvideValue(xamlServiceProvider7);
			label2.SetValue(Label.TextColorProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
			grid2.Children.Add(label2);
			return grid2;
		};
		resourceDictionary.Add("DarkBrandTemplate", dataTemplate2);
		translateExtension.Text = "settingsBrandSelector_ChooseCarBrand";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		brandSelectorPage.SetBinding(Page.TitleProperty, binding);
		brandSelectorPage.Resources.Add("SelectedBrandToCheckmarkConverter", value);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(Entry.PlaceholderProperty, "\ud83d\udd0e");
		staticResourceExtension.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = customEntry;
		array3[1] = grid;
		array3[2] = brandSelectorPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, brandSelectorPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 13)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		customEntry.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "Filter";
		bindingExtension.TypedBinding = new TypedBinding<BrandsViewModel, string>((BrandsViewModel P_0) => (P_0 != null) ? (P_0.Filter, true) : default((string, bool)), (BrandsViewModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Filter = P_1;
			}
		}, new Tuple<Func<BrandsViewModel, object>, string>[1]
		{
			new Tuple<Func<BrandsViewModel, object>, string>((BrandsViewModel P_0) => P_0, "Filter")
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
		customEntry.SetBinding(Entry.TextProperty, typedBinding);
		grid.Children.Add(customEntry);
		collectionView.SetValue(Grid.RowProperty, 1);
		staticResourceExtension2.Key = "LightBrandTemplate";
		appThemeBindingExtension.Light = dataTemplate;
		staticResourceExtension3.Key = "DarkBrandTemplate";
		appThemeBindingExtension.Dark = dataTemplate2;
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		xamlServiceProvider2.Add(typeof(IProvideValueTarget), new ValueTargetProvider(collectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 13)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		collectionView.SetBinding(ItemsView.ItemTemplateProperty, binding2);
		bindingExtension2.Path = "Brands";
		bindingExtension2.TypedBinding = new TypedBinding<BrandsViewModel, ObservableCollection<string>>((BrandsViewModel P_0) => (P_0 != null) ? (P_0.Brands, true) : default((ObservableCollection<string>, bool)), (BrandsViewModel P_0, ObservableCollection<string> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Brands = P_1;
			}
		}, new Tuple<Func<BrandsViewModel, object>, string>[1]
		{
			new Tuple<Func<BrandsViewModel, object>, string>((BrandsViewModel P_0) => P_0, "Brands")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding2);
		collectionView.Resources = resourceDictionary;
		grid.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(ActivityFrame.IsButtonVisibleProperty, false);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		brandSelectorPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
