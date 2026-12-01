using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\ContactDeveloperChooseQuestionPage.xaml")]
public class ContactDeveloperChooseQuestionPage : ContentPage
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout stack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbPurchase;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbConnect;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbProVersionSensorMissingIssue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbCoding;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbConsumption;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbValuesExplanation;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbDataRecords;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbHowToUpdateIssue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbAndroidAutoMissing;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbOther;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public ContactDeveloperChooseQuestionPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperChooseQuestionPage.xaml.cs", 14);
		InitializeComponent();
		if (PlatformHelper.AppMarket == Markets.RUS)
		{
			rbProVersionSensorMissingIssue.IsVisible = true;
		}
		Markets appMarket = PlatformHelper.AppMarket;
		if ((uint)(appMarket - 2) <= 2u)
		{
			rbAndroidAutoMissing.IsVisible = true;
		}
	}

	private void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\ContactDeveloperChooseQuestionPage.xaml.cs", 28);
		PrepareForNextPage();
	}

	private void rbPurchase_Tapped(object sender, EventArgs e)
	{
		if (sender is SettingsRadioItem settingsRadioItem)
		{
			settingsRadioItem.IsSelected = true;
			foreach (IView child in stack.Children)
			{
				if (child is SettingsRadioItem settingsRadioItem2 && settingsRadioItem2 != settingsRadioItem)
				{
					settingsRadioItem2.IsSelected = false;
				}
			}
		}
		btnNext.IsVisible = true;
	}

	private async void PrepareForNextPage()
	{
		if (rbPurchase.IsSelected)
		{
			var (response, showContactDeveloperButton) = await PreparePurchaseResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbPurchase.Title, response, showContactDeveloperButton));
			return;
		}
		if (rbConnect.IsSelected)
		{
			var (response2, showContactDeveloperButton2) = PrepareConnectResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbConnect.Title, response2, showContactDeveloperButton2));
			return;
		}
		if (rbCoding.IsSelected)
		{
			var (response3, showContactDeveloperButton3) = PrepareCodingResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbCoding.Title, response3, showContactDeveloperButton3));
			return;
		}
		if (rbConsumption.IsSelected)
		{
			var (response4, showContactDeveloperButton4) = PrepareConsumptionResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbConsumption.Title, response4, showContactDeveloperButton4));
			return;
		}
		if (rbValuesExplanation.IsSelected)
		{
			var (response5, showContactDeveloperButton5) = PrepareValuesExplanationResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbValuesExplanation.Title, response5, showContactDeveloperButton5));
			return;
		}
		if (rbDataRecords.IsSelected)
		{
			try
			{
				await Launcher.OpenAsync("https://www.carscanner.info/records/");
				return;
			}
			catch
			{
				return;
			}
		}
		if (rbOther.IsSelected)
		{
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperFormPage, new ContactDeveloperFormNavigationArgs(rbOther.Title));
		}
		else if (rbProVersionSensorMissingIssue.IsSelected)
		{
			var (response6, showContactDeveloperButton6) = PrepareProVersionSensorMissingIssueResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbProVersionSensorMissingIssue.Title, response6, showContactDeveloperButton6));
		}
		else if (rbHowToUpdateIssue.IsSelected)
		{
			var (response7, showContactDeveloperButton7) = PrepareHowToUpdateResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbHowToUpdateIssue.Title, response7, showContactDeveloperButton7));
		}
		else if (rbAndroidAutoMissing.IsSelected)
		{
			var (response8, showContactDeveloperButton8) = PrepareAndroidAutoMissingResponse();
			await AppNavigation.GoToAsync(AppRoutes.Settings.ContactDeveloperAnswerPage, new ContactDeveloperAnswerNavigationArgs(rbHowToUpdateIssue.Title, response8, showContactDeveloperButton8));
		}
	}

	private (FormattedString response, bool showSendEmail) PrepareAndroidAutoMissingResponse()
	{
		return (response: new FormattedString
		{
			Spans = 
			{
				TextSpan(Translate.GetString("cdp_AndroidAutoMissingAnswer")),
				new Span
				{
					Text = "\n\n"
				}
			}
		}, showSendEmail: false);
	}

	private Span HeaderSpan(string text)
	{
		return new Span
		{
			Text = text,
			FontAttributes = FontAttributes.Bold,
			FontSize = (double)Application.Current.Resources["HeaderFontSize"]
		};
	}

	private Span TextSpan(string text)
	{
		return new Span
		{
			Text = text
		};
	}

	private Span LinkSpan(string text, string url)
	{
		Span span = TextSpan(text);
		span.SetAppThemeColor(Span.TextColorProperty, (Color)Application.Current.Resources["LightAccentPrimary"], (Color)Application.Current.Resources["DarkAccentPrimary"]);
		span.GestureRecognizers.Add(new TapGestureRecognizer
		{
			Command = new Command(async () =>
			{
				try
				{
					await Launcher.OpenAsync(url);
				}
				catch
				{
				}
			})
		});
		return span;
	}

	private async ValueTask<(FormattedString, bool)> PreparePurchaseResponse()
	{
		if (SharedSettings.Current.AdsProductPurchased)
		{
			FormattedString formattedString = new FormattedString();
			formattedString.Spans.Add(HeaderSpan(Translate.GetString("cdp_AnswerAlreadyPurchased")));
			formattedString.Spans.Add(new Span
			{
				Text = "\n\n"
			});
			string format = Translate.GetString("cdp_AnswerAlreadyPurchasedMarket");
			format = string.Format(format, PlatformHelper.AppMarketTitle);
			formattedString.Spans.Add(HeaderSpan(format));
			formattedString.Spans.Add(new Span
			{
				Text = "\n\n"
			});
			switch (PlatformHelper.AppMarket)
			{
			case Markets.AppStore:
				formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerAlreadyPurchased_AppStore")));
				break;
			case Markets.GooglePlay:
				formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerAlreadyPurchased_Google")));
				break;
			case Markets.HMS:
				formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerAlreadyPurchased_HMS")));
				break;
			case Markets.Rustore:
				formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerAlreadyPurchased_Rustore")));
				break;
			case Markets.RUS:
				formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerAlreadyPurchased_RUS")));
				break;
			}
			return (formattedString, false);
		}
		FormattedString fs = new FormattedString();
		switch (PlatformHelper.AppMarket)
		{
		case Markets.AppStore:
		case Markets.GooglePlay:
		case Markets.HMS:
		case Markets.Rustore:
		{
			string format2 = Translate.GetString("cdp_AnswerNotPurchasedMarket_Purchase");
			format2 = string.Format(format2, PlatformHelper.AppMarketTitle);
			fs.Spans.Add(TextSpan(format2));
			break;
		}
		case Markets.RUS:
		{
			string text = Translate.GetString("cdp_AnswerNotPurchasedRUS_Purchase");
			fs.Spans.Add(TextSpan(text));
			break;
		}
		}
		if (PlatformHelper.AppMarket == Markets.GooglePlay)
		{
			if (z.g() && z.i() && await InAppPurchasePageV2.a())
			{
				fs.Spans.Add(new Span
				{
					Text = "\n\n"
				});
				Span item = LinkSpan(Translate.GetString("cdp_AnswerNotPurchasedGP_Rus"), "https://ru.carscanner.info/buy");
				fs.Spans.Add(item);
			}
		}
		else if (PlatformHelper.AppMarket == Markets.AppStore && z.g() && z.i())
		{
			fs.Spans.Add(new Span
			{
				Text = "\n\n"
			});
			Span item2 = TextSpan(Translate.GetString("cdp_AnswerNotPurchasedApple_RUS"));
			fs.Spans.Add(item2);
		}
		fs.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		switch (PlatformHelper.AppMarket)
		{
		case Markets.GooglePlay:
			fs.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerNotPurchasedGP_Restore")));
			break;
		case Markets.AppStore:
			fs.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerNotPurchasedApple_Restore")));
			break;
		case Markets.HMS:
		case Markets.Rustore:
		{
			string format3 = Translate.GetString("cdp_AnswerNotPurchasedHMS_Rustore_Restore");
			format3 = string.Format(format3, PlatformHelper.AppMarketTitle);
			fs.Spans.Add(TextSpan(format3));
			break;
		}
		case Markets.RUS:
			fs.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerNotPurchasedRUS_Restore")));
			break;
		}
		return (fs, true);
	}

	private (FormattedString, bool) PrepareConnectResponse()
	{
		FormattedString formattedString = new FormattedString();
		formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerConnectionIssueStartText")));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		formattedString.Spans.Add(HeaderSpan(Translate.GetString("cdp_AnswerConnectionIssueELMTitle")));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		if (OperatingSystem.IsIOS())
		{
			formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerConnectionAdapterIssueiOS")));
			formattedString.Spans.Add(new Span
			{
				Text = "\n\n"
			});
		}
		else if (OperatingSystem.IsAndroid())
		{
			formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerConnectionAdapterIssueAndroid")));
			formattedString.Spans.Add(new Span
			{
				Text = "\n\n"
			});
		}
		formattedString.Spans.Add(HeaderSpan(Translate.GetString("cdp_AnswerConnectionAdapterIssueConnectedBefore")));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		formattedString.Spans.Add(LinkSpan(Translate.GetString("cdp_AnswerLinkBTFAQ"), "https://www.carscanner.info/bluetooth-troubleshooting/"));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		formattedString.Spans.Add(LinkSpan(Translate.GetString("cdp_AnsweriOSWiFiFAQ"), "https://www.carscanner.info/ios-wifi-troubleshooting/"));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		formattedString.Spans.Add(HeaderSpan(Translate.GetString("cdp_AnswerConnectionECUIssueTitle")));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerConnectionECUText")));
		return (formattedString, true);
	}

	private (FormattedString, bool) PrepareCodingResponse()
	{
		return (new FormattedString
		{
			Spans = 
			{
				TextSpan(Translate.GetString("cdp_AnswerCodingSupport")),
				new Span
				{
					Text = "\n\n"
				},
				LinkSpan(Translate.GetString("cdp_AnswerCodingSupportLink"), "https://www.carscanner.info/coding/"),
				new Span
				{
					Text = "\n\n"
				},
				TextSpan(Translate.GetString("cdp_AnswerCodingIssues"))
			}
		}, false);
	}

	private (FormattedString, bool) PrepareConsumptionResponse()
	{
		FormattedString formattedString = new FormattedString();
		formattedString.Spans.Add(TextSpan(Translate.GetString("cdp_AnswerConsumptionIssue")));
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		if (SharedSettings.Current.FuelFlowCalculationScheme != FuelFlowCalculationSchemes.Auto)
		{
			EnumOption<FuelFlowCalculationSchemes> arg = StaticLists.FuelFlowCalculationSchemesList[SharedSettings.Current.FuelFlowCalculationSchemeIdx];
			formattedString.Spans.Add(TextSpan(string.Format(Translate.GetString("cdp_AnswerConsumptionIssueWrongMethod"), arg)));
		}
		return (formattedString, false);
	}

	private (FormattedString, bool) PrepareValuesExplanationResponse()
	{
		return (new FormattedString
		{
			Spans = 
			{
				TextSpan(Translate.GetString("cdp_AnswerValuesExplanationIssue")),
				new Span
				{
					Text = "\n\n"
				}
			}
		}, false);
	}

	private (FormattedString, bool) PrepareProVersionSensorMissingIssueResponse()
	{
		return (new FormattedString
		{
			Spans = 
			{
				TextSpan(Translate.GetString("rus_cdp_ProVersionSensorMissingAnswer")),
				new Span
				{
					Text = "\n\n"
				}
			}
		}, false);
	}

	private (FormattedString, bool) PrepareHowToUpdateResponse()
	{
		FormattedString formattedString = new FormattedString();
		if (PlatformHelper.AppMarket == Markets.RUS)
		{
			formattedString.Spans.Add(TextSpan(Translate.GetString("rus_cdp_HowToUpdateAnswerRUS")));
		}
		else
		{
			formattedString.Spans.Add(TextSpan(string.Format(Translate.GetString("cdp_HowToUpdateAnswerMarket"), PlatformHelper.AppMarketTitle)));
		}
		formattedString.Spans.Add(new Span
		{
			Text = "\n\n"
		});
		return (formattedString, false);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("stack")]
	[MemberNotNull("rbPurchase")]
	[MemberNotNull("rbConnect")]
	[MemberNotNull("rbProVersionSensorMissingIssue")]
	[MemberNotNull("rbCoding")]
	[MemberNotNull("rbConsumption")]
	[MemberNotNull("rbValuesExplanation")]
	[MemberNotNull("rbDataRecords")]
	[MemberNotNull("rbHowToUpdateIssue")]
	[MemberNotNull("rbAndroidAutoMissing")]
	[MemberNotNull("rbOther")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem9 = new SettingsRadioItem();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsRadioItem settingsRadioItem10 = new SettingsRadioItem();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension13 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		ContactDeveloperChooseQuestionPage contactDeveloperChooseQuestionPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(contactDeveloperChooseQuestionPage = this) ?? new NameScope());
		NameScope.SetNameScope(contactDeveloperChooseQuestionPage, nameScope);
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("stack", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "stack";
		}
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbPurchase", (object)settingsRadioItem);
		if (settingsRadioItem.StyleId == null)
		{
			settingsRadioItem.StyleId = "rbPurchase";
		}
		settingsRadioItem2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbConnect", (object)settingsRadioItem2);
		if (settingsRadioItem2.StyleId == null)
		{
			settingsRadioItem2.StyleId = "rbConnect";
		}
		settingsRadioItem3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbProVersionSensorMissingIssue", (object)settingsRadioItem3);
		if (settingsRadioItem3.StyleId == null)
		{
			settingsRadioItem3.StyleId = "rbProVersionSensorMissingIssue";
		}
		settingsRadioItem4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbCoding", (object)settingsRadioItem4);
		if (settingsRadioItem4.StyleId == null)
		{
			settingsRadioItem4.StyleId = "rbCoding";
		}
		settingsRadioItem5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbConsumption", (object)settingsRadioItem5);
		if (settingsRadioItem5.StyleId == null)
		{
			settingsRadioItem5.StyleId = "rbConsumption";
		}
		settingsRadioItem6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbValuesExplanation", (object)settingsRadioItem6);
		if (settingsRadioItem6.StyleId == null)
		{
			settingsRadioItem6.StyleId = "rbValuesExplanation";
		}
		settingsRadioItem7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbDataRecords", (object)settingsRadioItem7);
		if (settingsRadioItem7.StyleId == null)
		{
			settingsRadioItem7.StyleId = "rbDataRecords";
		}
		settingsRadioItem8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbHowToUpdateIssue", (object)settingsRadioItem8);
		if (settingsRadioItem8.StyleId == null)
		{
			settingsRadioItem8.StyleId = "rbHowToUpdateIssue";
		}
		settingsRadioItem9.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbAndroidAutoMissing", (object)settingsRadioItem9);
		if (settingsRadioItem9.StyleId == null)
		{
			settingsRadioItem9.StyleId = "rbAndroidAutoMissing";
		}
		settingsRadioItem10.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbOther", (object)settingsRadioItem10);
		if (settingsRadioItem10.StyleId == null)
		{
			settingsRadioItem10.StyleId = "rbOther";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		stack = verticalStackLayout;
		rbPurchase = settingsRadioItem;
		rbConnect = settingsRadioItem2;
		rbProVersionSensorMissingIssue = settingsRadioItem3;
		rbCoding = settingsRadioItem4;
		rbConsumption = settingsRadioItem5;
		rbValuesExplanation = settingsRadioItem6;
		rbDataRecords = settingsRadioItem7;
		rbHowToUpdateIssue = settingsRadioItem8;
		rbAndroidAutoMissing = settingsRadioItem9;
		rbOther = settingsRadioItem10;
		btnNext = settingsButton;
		translateExtension.Text = "settingsRoot_ContactDeveloper";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		contactDeveloperChooseQuestionPage.SetBinding(Page.TitleProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = contactDeveloperChooseQuestionPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, contactDeveloperChooseQuestionPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(13, 49)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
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
		array2[4] = contactDeveloperChooseQuestionPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, contactDeveloperChooseQuestionPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 24)));
		object obj4 = staticResourceExtension5.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension2.Text = "cdp_ChooseIssueType";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout.Children.Add(label);
		translateExtension3.Text = "cdp_PurchaseIssue";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsRadioItem.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension4.Text = "cdp_ConnectionIssue";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsRadioItem2.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension5.Text = "rus_cdp_ProVersionSensorMissingIssue";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsRadioItem3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsRadioItem3.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem3);
		translateExtension6.Text = "cdp_CodingIssue";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsRadioItem4.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension7.Text = "cdp_ConsumptionIssue";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsRadioItem5.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem5);
		translateExtension8.Text = "cdp_ValuesExplanationIssue";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsRadioItem6.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem6);
		translateExtension9.Text = "cdp_RecordsIssue";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem7.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsRadioItem7.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem7);
		translateExtension10.Text = "cdp_HowToUpdateIssue";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem8.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsRadioItem8.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem8);
		translateExtension11.Text = "cdp_AndroidAutoMissingIssue";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem9.SetBinding(SettingsItemBase.TitleProperty, binding11);
		settingsRadioItem9.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsRadioItem9.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem9);
		translateExtension12.Text = "cdp_OtherIssue";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsRadioItem10.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsRadioItem10.Tapped += contactDeveloperChooseQuestionPage.rbPurchase_Tapped;
		verticalStackLayout.Children.Add(settingsRadioItem10);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		translateExtension13.Text = "common_Next";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsButton.SetValue(Grid.RowProperty, 1);
		settingsButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension3.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = settingsButton;
		array3[1] = grid;
		array3[2] = contactDeveloperChooseQuestionPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, contactDeveloperChooseQuestionPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 13)));
		object obj6 = staticResourceExtension6.ProvideValue(xamlServiceProvider3);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += contactDeveloperChooseQuestionPage.btnNext_Tapped;
		grid.Children.Add(settingsButton);
		contactDeveloperChooseQuestionPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
