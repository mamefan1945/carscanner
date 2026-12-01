using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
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

[XamlFilePath("Settings\\Selectors\\ProfileSelectorPage.xaml")]
public class ProfileSelectorPage : ContentPage, IQueryAttributable
{
	private bool wasLoaded;

	private bool loadStarted;

	private ProfileV2Model model;

	private string brand;

	private PageRoute nextNavigationPage;

	private BrandSelectorPage brandSelector;

	private bool isNavigating;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView collectionView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label lbHintTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Span hintTextSpan;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	private ProfileSelectorPageModel Model { get; set; }

	public ProfileSelectorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\ProfileSelectorPage.xaml.cs", 14);
		InitializeComponent();
		Loaded += ProfileSelectorPage_Loaded;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		ProfileSelectorPageNavigationArgs required = NavigationArgumentReader.GetRequired<ProfileSelectorPageNavigationArgs>(query);
		model = required.Model;
		brand = required.Brand;
		brandSelector = required.BrandSelector;
		nextNavigationPage = required.NextNavigationPage;
		Model = new ProfileSelectorPageModel(model, brand);
		BindingContext = Model;
		LoadHint(brand);
	}

	private void LoadHint(string brand)
	{
		if (brand == null)
		{
			return;
		}
		switch (brand.Length)
		{
		default:
			return;
		case 4:
		{
			char c2 = brand[1];
			if ((uint)c2 <= 105u)
			{
				if (c2 != 'a')
				{
					switch (c2)
					{
					default:
						return;
					case 'e':
						break;
					case 'i':
						if (brand == "Fiat")
						{
							lbHintTitle.IsVisible = true;
							hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Fiat");
						}
						return;
					}
					if (!(brand == "Seat"))
					{
						return;
					}
					goto IL_0454;
				}
				if (!(brand == "Saab"))
				{
					return;
				}
			}
			else
			{
				if (c2 == 'o')
				{
					if (!(brand == "Ford"))
					{
						return;
					}
					goto IL_0498;
				}
				if (c2 != 'p')
				{
					if (c2 != 'u' || !(brand == "Audi"))
					{
						return;
					}
					goto IL_0454;
				}
				if (!(brand == "Opel"))
				{
					return;
				}
			}
			goto IL_04ba;
		}
		case 5:
			switch (brand[2])
			{
			default:
				return;
			case 'o':
				break;
			case 't':
				goto IL_0239;
			case 'p':
				goto IL_024a;
			case 'i':
				goto IL_025b;
			case 'v':
				goto IL_026c;
			case 'e':
				goto IL_027d;
			case 'x':
				goto IL_028e;
			case 'c':
				goto IL_029f;
			}
			if (!(brand == "Skoda"))
			{
				return;
			}
			goto IL_0454;
		case 7:
			switch (brand[4])
			{
			case 'l':
				break;
			case 't':
				goto IL_02c1;
			case 'c':
				goto IL_02d2;
			case 'd':
				goto IL_02e3;
			case 's':
				goto IL_02f4;
			case 'o':
				goto IL_0305;
			case 'u':
				goto IL_0326;
			case 'i':
				goto IL_0347;
			case 'e':
				goto IL_0358;
			default:
				return;
			}
			if (!(brand == "Bentley"))
			{
				return;
			}
			goto IL_0454;
		case 3:
		{
			char c2 = brand[0];
			if (c2 != 'G')
			{
				if (c2 != 'K' || !(brand == "Kia"))
				{
					return;
				}
				goto IL_0476;
			}
			if (!(brand == "GMC"))
			{
				return;
			}
			goto IL_04ba;
		}
		case 8:
		{
			char c2 = brand[0];
			if (c2 != 'C')
			{
				if (c2 == 'I')
				{
					if (!(brand == "Infiniti"))
					{
						return;
					}
					goto IL_0520;
				}
				if (c2 != 'V' || !(brand == "Vauxhall"))
				{
					return;
				}
			}
			else if (!(brand == "Cadillac"))
			{
				return;
			}
			goto IL_04ba;
		}
		case 6:
		{
			char c2 = brand[2];
			if ((uint)c2 <= 109u)
			{
				switch (c2)
				{
				default:
					return;
				case 'e':
					if (!(brand == "Daewoo"))
					{
						return;
					}
					break;
				case 'l':
					if (!(brand == "Holden"))
					{
						return;
					}
					break;
				case 'm':
					if (!(brand == "Hummer"))
					{
						return;
					}
					break;
				}
			}
			else
			{
				if (c2 == 's')
				{
					if (!(brand == "Nissan"))
					{
						return;
					}
					goto IL_0520;
				}
				if (c2 != 't')
				{
					if (c2 != 'y' || !(brand == "Toyota"))
					{
						return;
					}
					goto IL_04dc;
				}
				if (!(brand == "Saturn"))
				{
					return;
				}
			}
			goto IL_04ba;
		}
		case 10:
			if (!(brand == "Volkswagen"))
			{
				return;
			}
			goto IL_0454;
		case 9:
			if (!(brand == "Chevrolet"))
			{
				return;
			}
			goto IL_04ba;
		case 14:
			if (!(brand == "General Motors"))
			{
				return;
			}
			goto IL_04ba;
		case 2:
			if (!(brand == "DS"))
			{
				return;
			}
			goto IL_04fe;
		case 11:
		case 12:
		case 13:
			return;
			IL_02e3:
			if (!(brand == "Hyundai"))
			{
				return;
			}
			goto IL_0476;
			IL_0476:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Hyundai");
			return;
			IL_02d2:
			if (!(brand == "Porsche"))
			{
				return;
			}
			goto IL_0454;
			IL_029f:
			if (!(brand == "Dacia"))
			{
				return;
			}
			break;
			IL_02c1:
			if (!(brand == "Bugatti"))
			{
				return;
			}
			goto IL_0454;
			IL_028e:
			if (!(brand == "Lexus"))
			{
				return;
			}
			goto IL_04dc;
			IL_027d:
			if (!(brand == "Chevy"))
			{
				return;
			}
			goto IL_04ba;
			IL_025b:
			if (!(brand == "Buick"))
			{
				return;
			}
			goto IL_04ba;
			IL_026c:
			if (!(brand == "Ravon"))
			{
				return;
			}
			goto IL_04ba;
			IL_0520:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Nissan");
			return;
			IL_04dc:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Toyota");
			return;
			IL_024a:
			if (!(brand == "Cupra"))
			{
				return;
			}
			goto IL_0454;
			IL_0498:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Ford");
			return;
			IL_0239:
			if (!(brand == "Jetta"))
			{
				return;
			}
			goto IL_0454;
			IL_0358:
			if (!(brand == "Peugeot"))
			{
				return;
			}
			goto IL_04fe;
			IL_0347:
			if (!(brand == "Pontiac"))
			{
				return;
			}
			goto IL_04ba;
			IL_0326:
			if (!(brand == "Mercury"))
			{
				if (!(brand == "Renault"))
				{
					return;
				}
				break;
			}
			goto IL_0498;
			IL_04ba:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_GM");
			return;
			IL_0305:
			if (brand == "Lincoln")
			{
				goto IL_0498;
			}
			if (!(brand == "Citroen"))
			{
				return;
			}
			goto IL_04fe;
			IL_0454:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_VAG");
			return;
			IL_04fe:
			lbHintTitle.IsVisible = true;
			hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Peugeot");
			return;
			IL_02f4:
			if (!(brand == "Genesis"))
			{
				return;
			}
			goto IL_0476;
		}
		lbHintTitle.IsVisible = true;
		hintTextSpan.Text = Translate.GetString("settingsProfileSelector_Hint_Renault");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			ProfileCatalogFitmentV8 profileCatalogFitmentV = Model.Profiles.FirstOrDefault((ProfileCatalogFitmentV8 profileCatalogFitmentV2) => profileCatalogFitmentV2.HasAlias(SharedSettings.Current.ProfileUpdateAlias) && profileCatalogFitmentV2.Brand == SharedSettings.Current.SelectedBrand && profileCatalogFitmentV2.Name == SharedSettings.Current.SelectedProfileV2Name);
			if (profileCatalogFitmentV != null)
			{
				int num = Model.Profiles.IndexOf(profileCatalogFitmentV);
				if (num >= 0)
				{
					collectionView.ScrollTo(num, -1, ScrollToPosition.Center, animate: false);
				}
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private void ProfileSelectorPage_Loaded(object? sender, EventArgs e)
	{
		LifecycleLogger.LogFire("ProfileSelectorPage_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\ProfileSelectorPage.xaml.cs", 148);
		if (!wasLoaded)
		{
			return;
		}
		collectionView.InvalidateMeasure();
		foreach (Grid item in collectionView.GetVisualTreeDescendants().OfType<Grid>())
		{
			item.InvalidateMeasure();
		}
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (isNavigating)
		{
			return;
		}
		LifecycleLogger.LogFire("TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\ProfileSelectorPage.xaml.cs", 175);
		PlatformHelper.CommonService.HideKeyboard();
		isNavigating = true;
		try
		{
			_ = 5;
			try
			{
				if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext }))
				{
					return;
				}
				ProfileCatalogFitmentV8 profile = bindingContext as ProfileCatalogFitmentV8;
				if (profile == null)
				{
					return;
				}
				LifecycleLogger.Log(brand + ":" + profile?.Name, "TapGestureRecognizer_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\Selectors\\ProfileSelectorPage.xaml.cs", 183);
				bool forceReplaceDashboard = false;
				if (!(await (App.GetCurrentPage()?.DisplayAlert(App.LocalizationManager["settingsBrandSelector_ApplyProfileQuestion"], brand + " " + profile.Name, "OK", App.LocalizationManager["common_Cancel"]))))
				{
					return;
				}
				IsEnabled = false;
				activityFrame.IsVisible = true;
				OBDReaderProfileV2 technical;
				try
				{
					technical = await Task.Run(() => model.LoadTechnicalProfile(profile));
				}
				finally
				{
					activityFrame.IsVisible = false;
					IsEnabled = true;
				}
				if (!string.IsNullOrEmpty(technical.Tweaks) && (technical.Tweaks.Contains("Dashboard=") || technical.Tweaks.Contains("DashboardV2=")) && !string.IsNullOrEmpty(SharedSettings.Current.DashboardV2) && await DisplayAlert(Translate.GetString("settingsProfileSelector_ReplaceDashboardQuestionTitle"), Translate.GetString("settingsProfileSelector_ReplaceDashboardQuestionText"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
				{
					forceReplaceDashboard = true;
				}
				IsEnabled = false;
				activityFrame.IsVisible = true;
				try
				{
					await Task.Run(() =>
					{
						technical.Apply(brand, forceReplaceDashboard);
					});
				}
				finally
				{
					activityFrame.IsVisible = false;
					IsEnabled = true;
				}
				if (nextNavigationPage != null)
				{
					await AppNavigation.GoToAsync(nextNavigationPage);
					return;
				}
				Page page = Shell.Current?.Navigation?.NavigationStack?.LastOrDefault((Page page2) => page2 != null && page2 is BrandSelectorPage);
				if (page != null)
				{
					Shell.Current?.Navigation?.RemovePage(page);
					await AppNavigation.GoBackAsync();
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
			isNavigating = false;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("collectionView")]
	[MemberNotNull("lbHintTitle")]
	[MemberNotNull("hintTextSpan")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		BindingExtension bindingExtension = new BindingExtension();
		SelectedProfileToBoolConverter value = new SelectedProfileToBoolConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Span span = new Span();
		Span span2 = new Span();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label = new Label();
		DataTemplate dataTemplate = new DataTemplate();
		DataTemplate dataTemplate2 = new DataTemplate();
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		ProfileSelectorPage profileSelectorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(profileSelectorPage = this) ?? new NameScope());
		NameScope.SetNameScope(profileSelectorPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)profileSelectorPage);
		if (profileSelectorPage.StyleId == null)
		{
			profileSelectorPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collectionView", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "collectionView";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("lbHintTitle", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "lbHintTitle";
		}
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("hintTextSpan", (object)span3);
		if (span3.StyleId == null)
		{
			span3.StyleId = "hintTextSpan";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = profileSelectorPage;
		this.collectionView = collectionView;
		lbHintTitle = label;
		hintTextSpan = span3;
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
		object[] array = new object[0 + 5];
		array[0] = dataTemplate;
		array[1] = resourceDictionary;
		array[2] = collectionView;
		array[3] = grid;
		array[4] = profileSelectorPage;
		object[] parentValues = array;
		ProfileSelectorPage root = profileSelectorPage;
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
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			NameScope nameScope53 = _scope51;
			NameScope nameScope54 = _scope52;
			NameScope nameScope55 = _scope53;
			NameScope nameScope56 = _scope54;
			NameScope nameScope57 = _scope55;
			NameScope nameScope58 = _scope56;
			NameScope nameScope59 = _scope57;
			NameScope nameScope60 = _scope58;
			NameScope nameScope61 = _scope59;
			NameScope nameScope62 = _scope60;
			NameScope nameScope63 = _scope61;
			NameScope nameScope64 = _scope62;
			NameScope nameScope65 = _scope63;
			NameScope nameScope66 = _scope64;
			NameScope nameScope67 = _scope65;
			NameScope nameScope68 = _scope66;
			NameScope nameScope69 = _scope67;
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			Label label3 = new Label();
			DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
			Label label4 = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope70 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope70);
			tapGestureRecognizer.transientNamescope = nameScope70;
			label2.transientNamescope = nameScope70;
			label3.transientNamescope = nameScope70;
			label4.transientNamescope = nameScope70;
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
			staticResourceExtension17.Key = "LightNavBarBackground";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "LightNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array10 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array10, 1, length);
			array10[0] = grid2;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array10, VisualElement.BackgroundColorProperty, new NameScope[7] { nameScope70, nameScope70, nameScope59, nameScope58, nameScope20, nameScope10, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 29)));
			object obj12 = staticResourceExtension22.ProvideValue(xamlServiceProvider11);
			grid2.SetValue(VisualElement.BackgroundColorProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 10.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 33)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
			((IDynamicResourceHandler)label2).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension4.Mode = BindingMode.OneTime;
			bindingExtension4.Path = "Name";
			bindingExtension4.TypedBinding = new TypedBinding<ProfileCatalogFitmentV8, string>((ProfileCatalogFitmentV8 P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, null);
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
			staticResourceExtension18.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array11 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array11, 2, length2);
			array11[0] = label2;
			array11[1] = grid2;
			object obj13;
			xamlServiceProvider13.Add(typeFromHandle9, obj13 = new SimpleValueTargetProvider(array11, Label.TextColorProperty, new NameScope[8] { nameScope70, nameScope70, nameScope70, nameScope59, nameScope58, nameScope20, nameScope10, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(79, 33)));
			object obj14 = staticResourceExtension23.ProvideValue(xamlServiceProvider13);
			label2.SetValue(Label.TextColorProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
			label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(Grid.ColumnProperty, 1);
			label3.SetValue(Label.FontSizeProperty, 24.0);
			staticResourceExtension19.Key = "SelectedProfileToBoolConverter";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "SelectedProfileToBoolConverter"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array12 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length3);
			array12[0] = bindingExtension5;
			array12[1] = label3;
			array12[2] = grid2;
			object obj15;
			xamlServiceProvider14.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope70, nameScope70, nameScope70, nameScope70, nameScope59, nameScope58, nameScope20, nameScope10, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 33)));
			object converter = staticResourceExtension24.ProvideValue(xamlServiceProvider14);
			bindingExtension5.Converter = (IValueConverter)converter;
			bindingExtension5.Mode = BindingMode.OneTime;
			bindingExtension5.Path = ".";
			bindingExtension5.TypedBinding = new TypedBinding<ProfileCatalogFitmentV8, ProfileCatalogFitmentV8>((ProfileCatalogFitmentV8 P_0) => (P_0, true), null, null);
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension5.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			label3.SetValue(Label.TextProperty, "✓");
			staticResourceExtension20.Key = "LightAccentSecondary";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "LightAccentSecondary"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array13 = new object[(length4 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array13, 2, length4);
			array13[0] = label3;
			array13[1] = grid2;
			object obj16;
			xamlServiceProvider15.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array13, Label.TextColorProperty, new NameScope[8] { nameScope70, nameScope70, nameScope70, nameScope59, nameScope58, nameScope20, nameScope10, nameScope2 }, root));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 33)));
			object obj17 = staticResourceExtension25.ProvideValue(xamlServiceProvider15);
			label3.SetValue(Label.TextColorProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
			grid2.Children.Add(label3);
			label4.SetValue(Grid.RowProperty, 1);
			label4.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension2.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 33)));
			DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider16);
			((IDynamicResourceHandler)label4).SetDynamicResource(Label.FontSizeProperty, dynamicResource2.Key);
			bindingExtension6.Mode = BindingMode.OneTime;
			bindingExtension6.Path = "Description";
			bindingExtension6.TypedBinding = new TypedBinding<ProfileCatalogFitmentV8, string>((ProfileCatalogFitmentV8 P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), null, null);
			bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
			bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
			bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
			bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
			bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
			bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
			bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
			bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
			BindingBase typedBinding6 = bindingExtension6.TypedBinding;
			label4.SetBinding(Label.TextProperty, typedBinding6);
			staticResourceExtension21.Key = "LightTextSecondary";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "LightTextSecondary"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array14 = new object[(length5 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array14, 2, length5);
			array14[0] = label4;
			array14[1] = grid2;
			object obj18;
			xamlServiceProvider17.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array14, Label.TextColorProperty, new NameScope[8] { nameScope70, nameScope70, nameScope70, nameScope59, nameScope58, nameScope20, nameScope10, nameScope2 }, root));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 33)));
			object obj19 = staticResourceExtension26.ProvideValue(xamlServiceProvider17);
			label4.SetValue(Label.TextColorProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
			grid2.Children.Add(label4);
			return grid2;
		};
		resourceDictionary.Add("LightProfileTemplate", dataTemplate);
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
		NameScope _scope82 = nameScope;
		NameScope _scope83 = nameScope;
		NameScope _scope84 = nameScope;
		NameScope _scope85 = nameScope;
		NameScope _scope86 = nameScope;
		NameScope _scope87 = nameScope;
		NameScope _scope88 = nameScope;
		NameScope _scope89 = nameScope;
		NameScope _scope90 = nameScope;
		NameScope _scope91 = nameScope;
		NameScope _scope92 = nameScope;
		NameScope _scope93 = nameScope;
		NameScope _scope94 = nameScope;
		NameScope _scope95 = nameScope;
		NameScope _scope96 = nameScope;
		NameScope _scope97 = nameScope;
		NameScope _scope98 = nameScope;
		NameScope _scope99 = nameScope;
		NameScope _scope100 = nameScope;
		NameScope _scope101 = nameScope;
		NameScope _scope102 = nameScope;
		NameScope _scope103 = nameScope;
		NameScope _scope104 = nameScope;
		NameScope _scope105 = nameScope;
		NameScope _scope106 = nameScope;
		NameScope _scope107 = nameScope;
		NameScope _scope108 = nameScope;
		NameScope _scope109 = nameScope;
		NameScope _scope110 = nameScope;
		NameScope _scope111 = nameScope;
		NameScope _scope112 = nameScope;
		NameScope _scope113 = nameScope;
		NameScope _scope114 = nameScope;
		NameScope _scope115 = nameScope;
		NameScope _scope116 = nameScope;
		NameScope _scope117 = nameScope;
		NameScope _scope118 = nameScope;
		NameScope _scope119 = nameScope;
		NameScope _scope120 = nameScope;
		NameScope _scope121 = nameScope;
		NameScope _scope122 = nameScope;
		NameScope _scope123 = nameScope;
		NameScope _scope124 = nameScope;
		NameScope _scope125 = nameScope;
		NameScope _scope126 = nameScope;
		NameScope _scope127 = nameScope;
		NameScope _scope128 = nameScope;
		NameScope _scope129 = nameScope;
		NameScope _scope130 = nameScope;
		NameScope _scope131 = nameScope;
		NameScope _scope132 = nameScope;
		NameScope _scope133 = nameScope;
		NameScope _scope134 = nameScope;
		NameScope _scope135 = nameScope;
		object[] array2 = new object[0 + 5];
		array2[0] = dataTemplate2;
		array2[1] = resourceDictionary;
		array2[2] = collectionView;
		array2[3] = grid;
		array2[4] = profileSelectorPage;
		object[] parentValues2 = array2;
		ProfileSelectorPage root2 = profileSelectorPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope68;
			NameScope nameScope3 = _scope69;
			NameScope nameScope4 = _scope70;
			NameScope nameScope5 = _scope71;
			NameScope nameScope6 = _scope72;
			NameScope nameScope7 = _scope73;
			NameScope nameScope8 = _scope74;
			NameScope nameScope9 = _scope75;
			NameScope nameScope10 = _scope76;
			NameScope nameScope11 = _scope77;
			NameScope nameScope12 = _scope78;
			NameScope nameScope13 = _scope79;
			NameScope nameScope14 = _scope80;
			NameScope nameScope15 = _scope81;
			NameScope nameScope16 = _scope82;
			NameScope nameScope17 = _scope83;
			NameScope nameScope18 = _scope84;
			NameScope nameScope19 = _scope85;
			NameScope nameScope20 = _scope86;
			NameScope nameScope21 = _scope87;
			NameScope nameScope22 = _scope88;
			NameScope nameScope23 = _scope89;
			NameScope nameScope24 = _scope90;
			NameScope nameScope25 = _scope91;
			NameScope nameScope26 = _scope92;
			NameScope nameScope27 = _scope93;
			NameScope nameScope28 = _scope94;
			NameScope nameScope29 = _scope95;
			NameScope nameScope30 = _scope96;
			NameScope nameScope31 = _scope97;
			NameScope nameScope32 = _scope98;
			NameScope nameScope33 = _scope99;
			NameScope nameScope34 = _scope100;
			NameScope nameScope35 = _scope101;
			NameScope nameScope36 = _scope102;
			NameScope nameScope37 = _scope103;
			NameScope nameScope38 = _scope104;
			NameScope nameScope39 = _scope105;
			NameScope nameScope40 = _scope106;
			NameScope nameScope41 = _scope107;
			NameScope nameScope42 = _scope108;
			NameScope nameScope43 = _scope109;
			NameScope nameScope44 = _scope110;
			NameScope nameScope45 = _scope111;
			NameScope nameScope46 = _scope112;
			NameScope nameScope47 = _scope113;
			NameScope nameScope48 = _scope114;
			NameScope nameScope49 = _scope115;
			NameScope nameScope50 = _scope116;
			NameScope nameScope51 = _scope117;
			NameScope nameScope52 = _scope118;
			NameScope nameScope53 = _scope119;
			NameScope nameScope54 = _scope120;
			NameScope nameScope55 = _scope121;
			NameScope nameScope56 = _scope122;
			NameScope nameScope57 = _scope123;
			NameScope nameScope58 = _scope124;
			NameScope nameScope59 = _scope125;
			NameScope nameScope60 = _scope126;
			NameScope nameScope61 = _scope127;
			NameScope nameScope62 = _scope128;
			NameScope nameScope63 = _scope129;
			NameScope nameScope64 = _scope130;
			NameScope nameScope65 = _scope131;
			NameScope nameScope66 = _scope132;
			NameScope nameScope67 = _scope133;
			NameScope nameScope68 = _scope134;
			NameScope nameScope69 = _scope135;
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			DynamicResourceExtension dynamicResourceExtension = new DynamicResourceExtension();
			BindingExtension bindingExtension4 = new BindingExtension();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
			Label label3 = new Label();
			DynamicResourceExtension dynamicResourceExtension2 = new DynamicResourceExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
			Label label4 = new Label();
			Grid grid2 = new Grid();
			NameScope nameScope70 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope70);
			tapGestureRecognizer.transientNamescope = nameScope70;
			label2.transientNamescope = nameScope70;
			label3.transientNamescope = nameScope70;
			label4.transientNamescope = nameScope70;
			grid2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(10.0));
			staticResourceExtension17.Key = "DarkNavBarBackground";
			StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
			{
				Key = "DarkNavBarBackground"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length;
			object[] array10 = new object[(length = parentValues2.Length) + 1];
			Array.Copy(parentValues2, 0, array10, 1, length);
			array10[0] = grid2;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array10, VisualElement.BackgroundColorProperty, new NameScope[7] { nameScope70, nameScope70, nameScope62, nameScope58, nameScope20, nameScope10, nameScope2 }, root2));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 29)));
			object obj12 = staticResourceExtension22.ProvideValue(xamlServiceProvider11);
			grid2.SetValue(VisualElement.BackgroundColorProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 10.0);
			grid2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
			tapGestureRecognizer.Tapped += root2.TapGestureRecognizer_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			label2.SetValue(Grid.RowProperty, 0);
			label2.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension.Key = "NormalFontSize";
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(133, 33)));
			DynamicResource dynamicResource = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
			((IDynamicResourceHandler)label2).SetDynamicResource(Label.FontSizeProperty, dynamicResource.Key);
			bindingExtension4.Mode = BindingMode.OneTime;
			bindingExtension4.Path = "Name";
			bindingExtension4.TypedBinding = new TypedBinding<ProfileCatalogFitmentV8, string>((ProfileCatalogFitmentV8 P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), null, null);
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
			staticResourceExtension18.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length2;
			object[] array11 = new object[(length2 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array11, 2, length2);
			array11[0] = label2;
			array11[1] = grid2;
			object obj13;
			xamlServiceProvider13.Add(typeFromHandle9, obj13 = new SimpleValueTargetProvider(array11, Label.TextColorProperty, new NameScope[8] { nameScope70, nameScope70, nameScope70, nameScope62, nameScope58, nameScope20, nameScope10, nameScope2 }, root2));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj13);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj13);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(135, 33)));
			object obj14 = staticResourceExtension23.ProvideValue(xamlServiceProvider13);
			label2.SetValue(Label.TextColorProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
			label2.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label2);
			label3.SetValue(Grid.RowProperty, 0);
			label3.SetValue(Grid.ColumnProperty, 1);
			label3.SetValue(Label.FontSizeProperty, 24.0);
			staticResourceExtension19.Key = "SelectedProfileToBoolConverter";
			StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
			{
				Key = "SelectedProfileToBoolConverter"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length3;
			object[] array12 = new object[(length3 = parentValues2.Length) + 3];
			Array.Copy(parentValues2, 0, array12, 3, length3);
			array12[0] = bindingExtension5;
			array12[1] = label3;
			array12[2] = grid2;
			object obj15;
			xamlServiceProvider14.Add(typeFromHandle10, obj15 = new SimpleValueTargetProvider(array12, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope70, nameScope70, nameScope70, nameScope70, nameScope62, nameScope58, nameScope20, nameScope10, nameScope2 }, root2));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj15);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj15);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(142, 33)));
			object converter = staticResourceExtension24.ProvideValue(xamlServiceProvider14);
			bindingExtension5.Converter = (IValueConverter)converter;
			bindingExtension5.Mode = BindingMode.OneTime;
			bindingExtension5.Path = ".";
			bindingExtension5.TypedBinding = new TypedBinding<ProfileCatalogFitmentV8, ProfileCatalogFitmentV8>((ProfileCatalogFitmentV8 P_0) => (P_0, true), null, null);
			bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
			bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
			bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
			bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
			bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
			bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
			bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
			bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
			BindingBase typedBinding5 = bindingExtension5.TypedBinding;
			label3.SetBinding(VisualElement.IsVisibleProperty, typedBinding5);
			label3.SetValue(Label.TextProperty, "✓");
			staticResourceExtension20.Key = "DarkAccentSecondary";
			StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
			{
				Key = "DarkAccentSecondary"
			};
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IProvideValueTarget);
			int length4;
			object[] array13 = new object[(length4 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array13, 2, length4);
			array13[0] = label3;
			array13[1] = grid2;
			object obj16;
			xamlServiceProvider15.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array13, Label.TextColorProperty, new NameScope[8] { nameScope70, nameScope70, nameScope70, nameScope62, nameScope58, nameScope20, nameScope10, nameScope2 }, root2));
			xamlServiceProvider15.Add(typeof(IReferenceProvider), obj16);
			xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj16);
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(144, 33)));
			object obj17 = staticResourceExtension25.ProvideValue(xamlServiceProvider15);
			label3.SetValue(Label.TextColorProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
			grid2.Children.Add(label3);
			label4.SetValue(Grid.RowProperty, 1);
			label4.SetValue(Grid.ColumnProperty, 0);
			dynamicResourceExtension2.Key = "SmallFontSize";
			XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
			xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(149, 33)));
			DynamicResource dynamicResource2 = ((IMarkupExtension<DynamicResource>)dynamicResourceExtension2).ProvideValue((IServiceProvider)xamlServiceProvider16);
			((IDynamicResourceHandler)label4).SetDynamicResource(Label.FontSizeProperty, dynamicResource2.Key);
			bindingExtension6.Mode = BindingMode.OneTime;
			bindingExtension6.Path = "Description";
			bindingExtension6.TypedBinding = new TypedBinding<ProfileCatalogFitmentV8, string>((ProfileCatalogFitmentV8 P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), null, null);
			bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
			bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
			bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
			bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
			bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
			bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
			bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
			bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
			BindingBase typedBinding6 = bindingExtension6.TypedBinding;
			label4.SetBinding(Label.TextProperty, typedBinding6);
			staticResourceExtension21.Key = "DarkTextSecondary";
			StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
			{
				Key = "DarkTextSecondary"
			};
			XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IProvideValueTarget);
			int length5;
			object[] array14 = new object[(length5 = parentValues2.Length) + 2];
			Array.Copy(parentValues2, 0, array14, 2, length5);
			array14[0] = label4;
			array14[1] = grid2;
			object obj18;
			xamlServiceProvider17.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array14, Label.TextColorProperty, new NameScope[8] { nameScope70, nameScope70, nameScope70, nameScope62, nameScope58, nameScope20, nameScope10, nameScope2 }, root2));
			xamlServiceProvider17.Add(typeof(IReferenceProvider), obj18);
			xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj18);
			xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(151, 33)));
			object obj19 = staticResourceExtension26.ProvideValue(xamlServiceProvider17);
			label4.SetValue(Label.TextColorProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
			grid2.Children.Add(label4);
			return grid2;
		};
		resourceDictionary.Add("DarkProfileTemplate", dataTemplate2);
		bindingExtension.Path = "Brand";
		bindingExtension.TypedBinding = new TypedBinding<ProfileSelectorPageModel, string>((ProfileSelectorPageModel P_0) => (P_0 != null) ? (P_0.Brand, true) : default((string, bool)), (ProfileSelectorPageModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Brand = P_1;
			}
		}, new Tuple<Func<ProfileSelectorPageModel, object>, string>[1]
		{
			new Tuple<Func<ProfileSelectorPageModel, object>, string>((ProfileSelectorPageModel P_0) => P_0, "Brand")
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
		profileSelectorPage.SetBinding(Page.TitleProperty, typedBinding);
		profileSelectorPage.Resources.Add("SelectedProfileToBoolConverter", value);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(Entry.PlaceholderProperty, "\ud83d\udd0e");
		staticResourceExtension.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = customEntry;
		array3[1] = grid;
		array3[2] = profileSelectorPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 13)));
		object obj2 = staticResourceExtension10.ProvideValue(xamlServiceProvider);
		customEntry.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "Filter";
		bindingExtension2.TypedBinding = new TypedBinding<ProfileSelectorPageModel, string>((ProfileSelectorPageModel P_0) => (P_0 != null) ? (P_0.Filter, true) : default((string, bool)), (ProfileSelectorPageModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Filter = P_1;
			}
		}, new Tuple<Func<ProfileSelectorPageModel, object>, string>[1]
		{
			new Tuple<Func<ProfileSelectorPageModel, object>, string>((ProfileSelectorPageModel P_0) => P_0, "Filter")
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
		customEntry.SetBinding(Entry.TextProperty, typedBinding2);
		grid.Children.Add(customEntry);
		collectionView.SetValue(Grid.RowProperty, 1);
		staticResourceExtension2.Key = "LightProfileTemplate";
		appThemeBindingExtension.Light = dataTemplate;
		staticResourceExtension3.Key = "DarkProfileTemplate";
		appThemeBindingExtension.Dark = dataTemplate2;
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		xamlServiceProvider2.Add(typeof(IProvideValueTarget), new ValueTargetProvider(collectionView, ItemsView.ItemTemplateProperty));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 13)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		collectionView.SetBinding(ItemsView.ItemTemplateProperty, binding);
		bindingExtension3.Path = "Profiles";
		bindingExtension3.TypedBinding = new TypedBinding<ProfileSelectorPageModel, ObservableCollection<ProfileCatalogFitmentV8>>((ProfileSelectorPageModel P_0) => (P_0 != null) ? (P_0.Profiles, true) : default((ObservableCollection<ProfileCatalogFitmentV8>, bool)), (ProfileSelectorPageModel P_0, ObservableCollection<ProfileCatalogFitmentV8> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Profiles = P_1;
			}
		}, new Tuple<Func<ProfileSelectorPageModel, object>, string>[1]
		{
			new Tuple<Func<ProfileSelectorPageModel, object>, string>((ProfileSelectorPageModel P_0) => P_0, "Profiles")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding3);
		label.SetValue(View.MarginProperty, new Thickness(0.0, 2.0, 0.0, 5.0));
		staticResourceExtension4.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label;
		array4[1] = collectionView;
		array4[2] = grid;
		array4[3] = profileSelectorPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array4, Label.PaddingProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 21)));
		object obj4 = staticResourceExtension11.ProvideValue(xamlServiceProvider3);
		label.SetValue(Label.PaddingProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
		staticResourceExtension5.Key = "SmallFontSize";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SmallFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = label;
		array5[1] = collectionView;
		array5[2] = grid;
		array5[3] = profileSelectorPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array5, Label.FontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 21)));
		object obj6 = staticResourceExtension12.ProvideValue(xamlServiceProvider4);
		label.SetValue(Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
		label.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		span.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		translateExtension.Text = "settingsProfileSelector_HintTitle";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding2);
		staticResourceExtension6.Key = "DarkButtonPrimaryBackground";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "DarkButtonPrimaryBackground"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 7];
		array6[0] = appThemeBindingExtension2;
		array6[1] = span;
		array6[2] = formattedString;
		array6[3] = label;
		array6[4] = collectionView;
		array6[5] = grid;
		array6[6] = profileSelectorPage;
		object obj7;
		xamlServiceProvider5.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 33)));
		object dark = staticResourceExtension13.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Dark = dark;
		staticResourceExtension7.Key = "LightButtonPrimaryBackground";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "LightButtonPrimaryBackground"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 7];
		array7[0] = appThemeBindingExtension2;
		array7[1] = span;
		array7[2] = formattedString;
		array7[3] = label;
		array7[4] = collectionView;
		array7[5] = grid;
		array7[6] = profileSelectorPage;
		object obj8;
		xamlServiceProvider6.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 33)));
		object light = staticResourceExtension14.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Light = light;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(span, Span.TextColorProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 33)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		span.SetBinding(Span.TextColorProperty, binding3);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		span3.SetValue(Span.FontAttributesProperty, FontAttributes.Italic);
		staticResourceExtension8.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 7];
		array8[0] = appThemeBindingExtension3;
		array8[1] = span3;
		array8[2] = formattedString;
		array8[3] = label;
		array8[4] = collectionView;
		array8[5] = grid;
		array8[6] = profileSelectorPage;
		object obj9;
		xamlServiceProvider8.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 33)));
		object dark2 = staticResourceExtension15.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension3.Dark = dark2;
		staticResourceExtension9.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 7];
		array9[0] = appThemeBindingExtension3;
		array9[1] = span3;
		array9[2] = formattedString;
		array9[3] = label;
		array9[4] = collectionView;
		array9[5] = grid;
		array9[6] = profileSelectorPage;
		object obj10;
		xamlServiceProvider9.Add(typeFromHandle7, obj10 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, profileSelectorPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 33)));
		object light2 = staticResourceExtension16.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension3.Light = light2;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(span3, Span.TextColorProperty));
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 33)));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider10);
		span3.SetBinding(Span.TextColorProperty, binding4);
		formattedString.Spans.Add(span3);
		label.SetValue(Label.FormattedTextProperty, formattedString);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, label);
		collectionView.Resources = resourceDictionary;
		grid.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(ActivityFrame.IsButtonVisibleProperty, false);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		profileSelectorPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
