using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.PagesV2.VAG_MQB;

[XamlFilePath("Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml")]
public class CodingLightConfigurationPage : ContentPage, IQueryAttributable
{
	private MQB_LightConfigurationCoding coding;

	private bool first_appearing = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelNotSupported;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout stackConfiguration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnUpdateState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public CodingLightConfigurationPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 13);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		coding = (MQB_LightConfigurationCoding)required;
		BindingContext = coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 30);
		if (first_appearing)
		{
			first_appearing = false;
			await UpdateState();
		}
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 40);
		activityFrame.IsVisible = true;
		if (await coding.UpdateCurrentState("") != CodingRequestResult.Success)
		{
			labelNotSupported.IsVisible = true;
			stackConfiguration.IsEnabled = false;
		}
		else
		{
			labelNotSupported.IsVisible = false;
			stackConfiguration.IsEnabled = true;
		}
		activityFrame.IsVisible = false;
	}

	private async void BtnUpdateState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("BtnUpdateState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 59);
		UpdateState();
	}

	private async void btnSaveState_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveState_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 65);
		if (coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		if (SharedSettings.Current.CodingsCounter >= 3 && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", string.Format(Translate.GetString("coding_FreeCodingsFinished"), SharedSettings.Current.CodingsCounter, 3), "OK", Translate.GetString("common_Cancel")))
			{
				await AppNavigation.GoToAsync(InAppManager.GetInAppPage());
			}
			return;
		}
		activityFrame.IsVisible = true;
		stackConfiguration.IsEnabled = false;
		btnSaveNewValue.IsEnabled = false;
		btnUpdateState.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text;
			});
		});
		string value = BitHelpers.ByteArrayToHexString(coding.LightConfiguration.ApplyToData());
		CodingRequestResult codingRequestResult = await coding.Execute(entryPassword.Value, value, Translate.GetString("coding_ManualLightCustomization"), progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
		}
		await coding.UpdateCurrentState("");
		activityFrame.IsVisible = false;
		btnSaveNewValue.IsEnabled = true;
		btnUpdateState.IsEnabled = true;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
	}

	private async void lbLampType_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("lbLampType_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 117);
		ItemWithValueSelectorPageNavigationArgs argument = new ItemWithValueSelectorPageNavigationArgs(Translate.GetString("coding_LampType"), ((IEnumerable<MQB_LampType>)MQB_LampType.LampTypesList).Select((Func<MQB_LampType, ValueItemWithTranslation>)((MQB_LampType result) => result)), coding.LightConfiguration.LampType, (ValueItemWithTranslation val) =>
		{
			coding.LightConfiguration.LampType = (MQB_LampType)val;
		});
		await AppNavigation.GoToAsync(AppRoutes.Coding.ItemWithValueSelectorPage, argument);
	}

	private async void lbFunctionSelector_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("lbFunctionSelector_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\CodingLightConfigurationPage.xaml.cs", 128);
		LabelWithBorder labelWithBorder = (LabelWithBorder)sender;
		string tag = labelWithBorder.Tag.ToUpperInvariant();
		Action<ValueItemWithTranslation> selectedCallback = (ValueItemWithTranslation selected) =>
		{
			MQB_LightFunction mQB_LightFunction = (MQB_LightFunction)selected;
			string text = tag;
			if (text != null)
			{
				int length = text.Length;
				if (length == 1)
				{
					switch (text[0])
					{
					case 'A':
						coding.LightConfiguration.FunctionA = mQB_LightFunction;
						break;
					case 'B':
						coding.LightConfiguration.FunctionB = mQB_LightFunction;
						break;
					case 'C':
						coding.LightConfiguration.FunctionC = mQB_LightFunction;
						break;
					case 'D':
						coding.LightConfiguration.FunctionD = mQB_LightFunction;
						break;
					case 'E':
						coding.LightConfiguration.FunctionE = mQB_LightFunction;
						break;
					case 'F':
						coding.LightConfiguration.FunctionF = mQB_LightFunction;
						break;
					case 'G':
						coding.LightConfiguration.FunctionG = mQB_LightFunction;
						break;
					case 'H':
						coding.LightConfiguration.FunctionH = mQB_LightFunction;
						break;
					}
				}
			}
		};
		MQB_LightFunction selectedItem = null;
		switch (tag)
		{
		case "A":
			selectedItem = coding.LightConfiguration.FunctionA;
			break;
		case "B":
			selectedItem = coding.LightConfiguration.FunctionB;
			break;
		case "C":
			selectedItem = coding.LightConfiguration.FunctionC;
			break;
		case "D":
			selectedItem = coding.LightConfiguration.FunctionD;
			break;
		case "E":
			selectedItem = coding.LightConfiguration.FunctionE;
			break;
		case "F":
			selectedItem = coding.LightConfiguration.FunctionF;
			break;
		case "G":
			selectedItem = coding.LightConfiguration.FunctionG;
			break;
		case "H":
			selectedItem = coding.LightConfiguration.FunctionH;
			break;
		}
		ItemWithValueSelectorPageNavigationArgs argument = new ItemWithValueSelectorPageNavigationArgs(Translate.GetString("coding_Function") + " " + tag, ((IEnumerable<MQB_LightFunction>)MQB_LightFunction.LightFunctionsList).Select((Func<MQB_LightFunction, ValueItemWithTranslation>)((MQB_LightFunction result) => result)), selectedItem, selectedCallback);
		await AppNavigation.GoToAsync(AppRoutes.Coding.ItemWithValueSelectorPage, argument);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("labelNotSupported")]
	[MemberNotNull("stackConfiguration")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter emptyStringToTrueConverter = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter vagCodingPlatformToTrueConverter = new VagCodingPlatformToTrueConverter();
		LightControlToIntConverter lightControlToIntConverter = new LightControlToIntConverter();
		DimmingDirectionToIntConverter dimmingDirectionToIntConverter = new DimmingDirectionToIntConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		BindingExtension bindingExtension4 = new BindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label3 = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Label label4 = new Label();
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Label label5 = new Label();
		BindingExtension bindingExtension6 = new BindingExtension();
		LabelWithBorder labelWithBorder = new LabelWithBorder();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Span span4 = new Span();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label6 = new Label();
		BindingExtension bindingExtension7 = new BindingExtension();
		LabelWithBorder labelWithBorder2 = new LabelWithBorder();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Span span6 = new Span();
		Span span7 = new Span();
		FormattedString formattedString3 = new FormattedString();
		Label label7 = new Label();
		BindingExtension bindingExtension8 = new BindingExtension();
		LabelWithBorder labelWithBorder3 = new LabelWithBorder();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Span span8 = new Span();
		Span span9 = new Span();
		FormattedString formattedString4 = new FormattedString();
		Label label8 = new Label();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension8 = new TranslateExtension();
		string[] lightControlList = MQB_LightConfiguration.LightControlList;
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
		TranslateExtension translateExtension9 = new TranslateExtension();
		Span span10 = new Span();
		Span span11 = new Span();
		FormattedString formattedString5 = new FormattedString();
		Label label9 = new Label();
		BindingExtension bindingExtension12 = new BindingExtension();
		LabelWithBorder labelWithBorder4 = new LabelWithBorder();
		TranslateExtension translateExtension10 = new TranslateExtension();
		Span span12 = new Span();
		Span span13 = new Span();
		FormattedString formattedString6 = new FormattedString();
		Label label10 = new Label();
		BindingExtension bindingExtension13 = new BindingExtension();
		LabelWithBorder labelWithBorder5 = new LabelWithBorder();
		TranslateExtension translateExtension11 = new TranslateExtension();
		Span span14 = new Span();
		Span span15 = new Span();
		FormattedString formattedString7 = new FormattedString();
		Label label11 = new Label();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension12 = new TranslateExtension();
		string[] dimmingDirectionList = MQB_LightConfiguration.DimmingDirectionList;
		BindingExtension bindingExtension15 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsLongPicker settingsLongPicker2 = new SettingsLongPicker();
		TranslateExtension translateExtension13 = new TranslateExtension();
		Span span16 = new Span();
		Span span17 = new Span();
		FormattedString formattedString8 = new FormattedString();
		Label label12 = new Label();
		BindingExtension bindingExtension17 = new BindingExtension();
		LabelWithBorder labelWithBorder6 = new LabelWithBorder();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Span span18 = new Span();
		Span span19 = new Span();
		FormattedString formattedString9 = new FormattedString();
		Label label13 = new Label();
		BindingExtension bindingExtension18 = new BindingExtension();
		LabelWithBorder labelWithBorder7 = new LabelWithBorder();
		TranslateExtension translateExtension15 = new TranslateExtension();
		Span span20 = new Span();
		Span span21 = new Span();
		FormattedString formattedString10 = new FormattedString();
		Label label14 = new Label();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension16 = new TranslateExtension();
		string[] dimmingDirectionList2 = MQB_LightConfiguration.DimmingDirectionList;
		BindingExtension bindingExtension20 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsLongPicker settingsLongPicker3 = new SettingsLongPicker();
		TranslateExtension translateExtension17 = new TranslateExtension();
		Span span22 = new Span();
		Span span23 = new Span();
		FormattedString formattedString11 = new FormattedString();
		Label label15 = new Label();
		BindingExtension bindingExtension22 = new BindingExtension();
		LabelWithBorder labelWithBorder8 = new LabelWithBorder();
		TranslateExtension translateExtension18 = new TranslateExtension();
		Span span24 = new Span();
		Span span25 = new Span();
		FormattedString formattedString12 = new FormattedString();
		Label label16 = new Label();
		BindingExtension bindingExtension23 = new BindingExtension();
		LabelWithBorder labelWithBorder9 = new LabelWithBorder();
		TranslateExtension translateExtension19 = new TranslateExtension();
		Span span26 = new Span();
		Span span27 = new Span();
		FormattedString formattedString13 = new FormattedString();
		Label label17 = new Label();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension20 = new TranslateExtension();
		string[] dimmingDirectionList3 = MQB_LightConfiguration.DimmingDirectionList;
		BindingExtension bindingExtension25 = new BindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsLongPicker settingsLongPicker4 = new SettingsLongPicker();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		BindingExtension bindingExtension27 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		TranslateExtension translateExtension22 = new TranslateExtension();
		Span span28 = new Span();
		BindingExtension bindingExtension30 = new BindingExtension();
		Span span29 = new Span();
		FormattedString formattedString14 = new FormattedString();
		Label label18 = new Label();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		TranslateExtension translateExtension23 = new TranslateExtension();
		Label label19 = new Label();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		TranslateExtension translateExtension24 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension25 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		TranslateExtension translateExtension26 = new TranslateExtension();
		Label label20 = new Label();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		TranslateExtension translateExtension27 = new TranslateExtension();
		Label label21 = new Label();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		CodingLightConfigurationPage codingLightConfigurationPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(codingLightConfigurationPage = this) ?? new NameScope());
		NameScope.SetNameScope(codingLightConfigurationPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)codingLightConfigurationPage);
		if (codingLightConfigurationPage.StyleId == null)
		{
			codingLightConfigurationPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelNotSupported", (object)label4);
		if (label4.StyleId == null)
		{
			label4.StyleId = "labelNotSupported";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("stackConfiguration", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "stackConfiguration";
		}
		label5.transientNamescope = nameScope;
		labelWithBorder.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		formattedString2.transientNamescope = nameScope;
		span4.transientNamescope = nameScope;
		span5.transientNamescope = nameScope;
		labelWithBorder2.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		formattedString3.transientNamescope = nameScope;
		span6.transientNamescope = nameScope;
		span7.transientNamescope = nameScope;
		labelWithBorder3.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		formattedString4.transientNamescope = nameScope;
		span8.transientNamescope = nameScope;
		span9.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsLongPicker.transientNamescope = nameScope;
		label9.transientNamescope = nameScope;
		formattedString5.transientNamescope = nameScope;
		span10.transientNamescope = nameScope;
		span11.transientNamescope = nameScope;
		labelWithBorder4.transientNamescope = nameScope;
		label10.transientNamescope = nameScope;
		formattedString6.transientNamescope = nameScope;
		span12.transientNamescope = nameScope;
		span13.transientNamescope = nameScope;
		labelWithBorder5.transientNamescope = nameScope;
		label11.transientNamescope = nameScope;
		formattedString7.transientNamescope = nameScope;
		span14.transientNamescope = nameScope;
		span15.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsLongPicker2.transientNamescope = nameScope;
		label12.transientNamescope = nameScope;
		formattedString8.transientNamescope = nameScope;
		span16.transientNamescope = nameScope;
		span17.transientNamescope = nameScope;
		labelWithBorder6.transientNamescope = nameScope;
		label13.transientNamescope = nameScope;
		formattedString9.transientNamescope = nameScope;
		span18.transientNamescope = nameScope;
		span19.transientNamescope = nameScope;
		labelWithBorder7.transientNamescope = nameScope;
		label14.transientNamescope = nameScope;
		formattedString10.transientNamescope = nameScope;
		span20.transientNamescope = nameScope;
		span21.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsLongPicker3.transientNamescope = nameScope;
		label15.transientNamescope = nameScope;
		formattedString11.transientNamescope = nameScope;
		span22.transientNamescope = nameScope;
		span23.transientNamescope = nameScope;
		labelWithBorder8.transientNamescope = nameScope;
		label16.transientNamescope = nameScope;
		formattedString12.transientNamescope = nameScope;
		span24.transientNamescope = nameScope;
		span25.transientNamescope = nameScope;
		labelWithBorder9.transientNamescope = nameScope;
		label17.transientNamescope = nameScope;
		formattedString13.transientNamescope = nameScope;
		span26.transientNamescope = nameScope;
		span27.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsLongPicker4.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryPassword", (object)settingsShortTextEntry);
		if (settingsShortTextEntry.StyleId == null)
		{
			settingsShortTextEntry.StyleId = "entryPassword";
		}
		label18.transientNamescope = nameScope;
		formattedString14.transientNamescope = nameScope;
		span28.transientNamescope = nameScope;
		span29.transientNamescope = nameScope;
		label19.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnSaveNewValue";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpdateState", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnUpdateState";
		}
		label20.transientNamescope = nameScope;
		label21.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = codingLightConfigurationPage;
		labelNotSupported = label4;
		stackConfiguration = verticalStackLayout;
		entryPassword = settingsShortTextEntry;
		btnSaveNewValue = settingsButton;
		btnUpdateState = settingsButton2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		codingLightConfigurationPage.SetBinding(Page.TitleProperty, binding);
		codingLightConfigurationPage.Loaded += codingLightConfigurationPage.page_Loaded;
		codingLightConfigurationPage.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		codingLightConfigurationPage.Resources.Add("EmptyStringToTrueConverter", emptyStringToTrueConverter);
		codingLightConfigurationPage.Resources.Add("VagCodingPlatformToTrueConverter", vagCodingPlatformToTrueConverter);
		codingLightConfigurationPage.Resources.Add("LightControlToIntConverter", lightControlToIntConverter);
		codingLightConfigurationPage.Resources.Add("DimmingDirectionToIntConverter", dimmingDirectionToIntConverter);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout3;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = codingLightConfigurationPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 34)));
		object obj2 = staticResourceExtension21.ProvideValue(xamlServiceProvider);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout3;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = codingLightConfigurationPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 21)));
		object obj4 = staticResourceExtension22.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Path = "Name";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout3.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout3;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = codingLightConfigurationPage;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(32, 24)));
		object obj6 = staticResourceExtension23.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension2.Path = "Description";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider5);
		label2.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout3.Children.Add(label2);
		staticResourceExtension4.Key = "EmptyStringToFalseConverter";
		bindingExtension3.Converter = emptyStringToFalseConverter;
		bindingExtension3.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver3.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label3.SetBinding(VisualElement.IsVisibleProperty, binding4);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = label3;
		array4[1] = verticalStackLayout3;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = codingLightConfigurationPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 119)));
		object obj8 = staticResourceExtension24.ProvideValue(xamlServiceProvider7);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension2.Text = "common_Important";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding5);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension4.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver4.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider8);
		span3.SetBinding(Span.TextProperty, binding6);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout3.Children.Add(label3);
		label4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		translateExtension3.Text = "coding_NotSupported";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding7);
		staticResourceExtension6.Key = "DarkError";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension;
		array5[1] = label4;
		array5[2] = verticalStackLayout3;
		array5[3] = scrollView;
		array5[4] = grid;
		array5[5] = codingLightConfigurationPage;
		object obj9;
		xamlServiceProvider9.Add(typeFromHandle9, obj9 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 21)));
		object dark = staticResourceExtension25.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension7.Key = "LightError";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = appThemeBindingExtension;
		array6[1] = label4;
		array6[2] = verticalStackLayout3;
		array6[3] = scrollView;
		array6[4] = grid;
		array6[5] = codingLightConfigurationPage;
		object obj10;
		xamlServiceProvider10.Add(typeFromHandle10, obj10 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 21)));
		object light = staticResourceExtension26.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label4, Label.TextColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 21)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
		label4.SetBinding(Label.TextColorProperty, binding8);
		verticalStackLayout3.Children.Add(label4);
		bindingExtension5.Path = "LightConfiguration";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver5.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider12.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver5, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider12);
		verticalStackLayout.SetBinding(BindableObject.BindingContextProperty, binding9);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = verticalStackLayout;
		array7[1] = verticalStackLayout3;
		array7[2] = scrollView;
		array7[3] = grid;
		array7[4] = codingLightConfigurationPage;
		object obj11;
		xamlServiceProvider13.Add(typeFromHandle12, obj11 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(52, 21)));
		object obj12 = staticResourceExtension27.ProvideValue(xamlServiceProvider13);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension4.Text = "coding_LampType";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding10);
		verticalStackLayout.Children.Add(label5);
		labelWithBorder.Tapped += codingLightConfigurationPage.lbLampType_Tapped;
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "LampType.Title";
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver6.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider14.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver6, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider14);
		labelWithBorder.SetBinding(LabelWithBorder.TextProperty, binding11);
		verticalStackLayout.Children.Add(labelWithBorder);
		translateExtension5.Text = "coding_Function";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding12);
		formattedString2.Spans.Add(span4);
		span5.SetValue(Span.TextProperty, " A:");
		formattedString2.Spans.Add(span5);
		label6.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label6);
		labelWithBorder2.Tag = "A";
		labelWithBorder2.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Path = "FunctionA.Title";
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver7.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver7.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider15.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver7, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider15);
		labelWithBorder2.SetBinding(LabelWithBorder.TextProperty, binding13);
		verticalStackLayout.Children.Add(labelWithBorder2);
		translateExtension6.Text = "coding_Function";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		span6.SetBinding(Span.TextProperty, binding14);
		formattedString3.Spans.Add(span6);
		span7.SetValue(Span.TextProperty, " B:");
		formattedString3.Spans.Add(span7);
		label7.SetValue(Label.FormattedTextProperty, formattedString3);
		verticalStackLayout.Children.Add(label7);
		labelWithBorder3.Tag = "B";
		labelWithBorder3.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "FunctionB.Title";
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver8.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver8.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider16.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver8, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider16);
		labelWithBorder3.SetBinding(LabelWithBorder.TextProperty, binding15);
		verticalStackLayout.Children.Add(labelWithBorder3);
		translateExtension7.Text = "coding_Dimmwert";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		span8.SetBinding(Span.TextProperty, binding16);
		formattedString4.Spans.Add(span8);
		span9.SetValue(Span.TextProperty, " A, B:");
		formattedString4.Spans.Add(span9);
		label8.SetValue(Label.FormattedTextProperty, formattedString4);
		verticalStackLayout.Children.Add(label8);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("127", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry.SetValue(minimumProperty, result2);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "DimmwertAB";
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
		xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver9.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver9.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver9.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider17.Add(typeFromHandle16, new XamlTypeResolver(xmlNamespaceResolver9, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider17);
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, binding17);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension8.Text = "coding_LightControlAB";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding18);
		bindingExtension10.Source = lightControlList;
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
		xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver10.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver10.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver10.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider18.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver10, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider18);
		settingsLongPicker.SetBinding(SettingsLongPicker.ItemsSourceProperty, binding19);
		bindingExtension11.Mode = BindingMode.TwoWay;
		staticResourceExtension9.Key = "LightControlToIntConverter";
		bindingExtension11.Converter = lightControlToIntConverter;
		bindingExtension11.Path = "LightControlAB";
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver11 = new XmlNamespaceResolver();
		xmlNamespaceResolver11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver11.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver11.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver11.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver11.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver11.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver11.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver11.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver11.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver11.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider19.Add(typeFromHandle18, new XamlTypeResolver(xmlNamespaceResolver11, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider19);
		settingsLongPicker.SetBinding(SettingsLongPicker.SelectedIndexProperty, binding20);
		verticalStackLayout.Children.Add(settingsLongPicker);
		translateExtension9.Text = "coding_Function";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		span10.SetBinding(Span.TextProperty, binding21);
		formattedString5.Spans.Add(span10);
		span11.SetValue(Span.TextProperty, " C:");
		formattedString5.Spans.Add(span11);
		label9.SetValue(Label.FormattedTextProperty, formattedString5);
		verticalStackLayout.Children.Add(label9);
		labelWithBorder4.Tag = "C";
		labelWithBorder4.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "FunctionC.Title";
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver12 = new XmlNamespaceResolver();
		xmlNamespaceResolver12.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver12.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver12.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver12.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver12.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver12.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver12.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver12.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver12.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver12.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver12.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider20.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver12, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider20);
		labelWithBorder4.SetBinding(LabelWithBorder.TextProperty, binding22);
		verticalStackLayout.Children.Add(labelWithBorder4);
		translateExtension10.Text = "coding_Function";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		span12.SetBinding(Span.TextProperty, binding23);
		formattedString6.Spans.Add(span12);
		span13.SetValue(Span.TextProperty, " D:");
		formattedString6.Spans.Add(span13);
		label10.SetValue(Label.FormattedTextProperty, formattedString6);
		verticalStackLayout.Children.Add(label10);
		labelWithBorder5.Tag = "D";
		labelWithBorder5.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "FunctionD.Title";
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver13 = new XmlNamespaceResolver();
		xmlNamespaceResolver13.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver13.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver13.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver13.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver13.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver13.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver13.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver13.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver13.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver13.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver13.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider21.Add(typeFromHandle20, new XamlTypeResolver(xmlNamespaceResolver13, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)bindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider21);
		labelWithBorder5.SetBinding(LabelWithBorder.TextProperty, binding24);
		verticalStackLayout.Children.Add(labelWithBorder5);
		translateExtension11.Text = "coding_Dimmwert";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		span14.SetBinding(Span.TextProperty, binding25);
		formattedString7.Spans.Add(span14);
		span15.SetValue(Span.TextProperty, " C, D:");
		formattedString7.Spans.Add(span15);
		label11.SetValue(Label.FormattedTextProperty, formattedString7);
		verticalStackLayout.Children.Add(label11);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty2 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("127", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry2.SetValue(maximumProperty2, result3);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry2.SetValue(minimumProperty2, result4);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "DimmwertCD";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver14 = new XmlNamespaceResolver();
		xmlNamespaceResolver14.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver14.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver14.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver14.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver14.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver14.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver14.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver14.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver14.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver14.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver14.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider22.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver14, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)bindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider22);
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, binding26);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension12.Text = "coding_DimmingDirection";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsLongPicker2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding27);
		bindingExtension15.Source = dimmingDirectionList;
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver15 = new XmlNamespaceResolver();
		xmlNamespaceResolver15.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver15.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver15.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver15.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver15.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver15.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver15.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver15.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver15.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver15.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver15.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider23.Add(typeFromHandle22, new XamlTypeResolver(xmlNamespaceResolver15, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)bindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider23);
		settingsLongPicker2.SetBinding(SettingsLongPicker.ItemsSourceProperty, binding28);
		bindingExtension16.Mode = BindingMode.TwoWay;
		staticResourceExtension10.Key = "DimmingDirectionToIntConverter";
		bindingExtension16.Converter = dimmingDirectionToIntConverter;
		bindingExtension16.Path = "DimmingDirectionCD";
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver16 = new XmlNamespaceResolver();
		xmlNamespaceResolver16.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver16.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver16.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver16.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver16.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver16.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver16.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver16.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver16.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver16.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver16.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider24.Add(typeFromHandle23, new XamlTypeResolver(xmlNamespaceResolver16, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider24);
		settingsLongPicker2.SetBinding(SettingsLongPicker.SelectedIndexProperty, binding29);
		verticalStackLayout.Children.Add(settingsLongPicker2);
		translateExtension13.Text = "coding_Function";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		span16.SetBinding(Span.TextProperty, binding30);
		formattedString8.Spans.Add(span16);
		span17.SetValue(Span.TextProperty, " E:");
		formattedString8.Spans.Add(span17);
		label12.SetValue(Label.FormattedTextProperty, formattedString8);
		verticalStackLayout.Children.Add(label12);
		labelWithBorder6.Tag = "E";
		labelWithBorder6.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension17.Mode = BindingMode.OneWay;
		bindingExtension17.Path = "FunctionE.Title";
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver17 = new XmlNamespaceResolver();
		xmlNamespaceResolver17.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver17.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver17.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver17.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver17.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver17.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver17.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver17.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver17.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver17.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver17.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider25.Add(typeFromHandle24, new XamlTypeResolver(xmlNamespaceResolver17, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider25);
		labelWithBorder6.SetBinding(LabelWithBorder.TextProperty, binding31);
		verticalStackLayout.Children.Add(labelWithBorder6);
		translateExtension14.Text = "coding_Function";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		span18.SetBinding(Span.TextProperty, binding32);
		formattedString9.Spans.Add(span18);
		span19.SetValue(Span.TextProperty, " F:");
		formattedString9.Spans.Add(span19);
		label13.SetValue(Label.FormattedTextProperty, formattedString9);
		verticalStackLayout.Children.Add(label13);
		labelWithBorder7.Tag = "F";
		labelWithBorder7.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension18.Mode = BindingMode.OneWay;
		bindingExtension18.Path = "FunctionF.Title";
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver18 = new XmlNamespaceResolver();
		xmlNamespaceResolver18.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver18.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver18.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver18.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver18.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver18.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver18.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver18.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver18.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver18.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver18.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider26.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver18, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)bindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider26);
		labelWithBorder7.SetBinding(LabelWithBorder.TextProperty, binding33);
		verticalStackLayout.Children.Add(labelWithBorder7);
		translateExtension15.Text = "coding_Dimmwert";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		span20.SetBinding(Span.TextProperty, binding34);
		formattedString10.Spans.Add(span20);
		span21.SetValue(Span.TextProperty, " E, F:");
		formattedString10.Spans.Add(span21);
		label14.SetValue(Label.FormattedTextProperty, formattedString10);
		verticalStackLayout.Children.Add(label14);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty3 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("127", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry3.SetValue(maximumProperty3, result5);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericEntry3.SetValue(minimumProperty3, result6);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "DimmwertEF";
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver19 = new XmlNamespaceResolver();
		xmlNamespaceResolver19.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver19.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver19.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver19.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver19.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver19.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver19.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver19.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver19.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver19.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver19.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider27.Add(typeFromHandle26, new XamlTypeResolver(xmlNamespaceResolver19, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)bindingExtension19).ProvideValue((IServiceProvider)xamlServiceProvider27);
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, binding35);
		verticalStackLayout.Children.Add(settingsNumericEntry3);
		translateExtension16.Text = "coding_DimmingDirection";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsLongPicker3.SetBinding(SettingsVerticalItemBase.TitleProperty, binding36);
		bindingExtension20.Source = dimmingDirectionList2;
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver20 = new XmlNamespaceResolver();
		xmlNamespaceResolver20.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver20.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver20.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver20.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver20.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver20.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver20.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver20.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver20.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver20.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver20.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider28.Add(typeFromHandle27, new XamlTypeResolver(xmlNamespaceResolver20, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)bindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider28);
		settingsLongPicker3.SetBinding(SettingsLongPicker.ItemsSourceProperty, binding37);
		bindingExtension21.Mode = BindingMode.TwoWay;
		staticResourceExtension11.Key = "DimmingDirectionToIntConverter";
		bindingExtension21.Converter = dimmingDirectionToIntConverter;
		bindingExtension21.Path = "DimmingDirectionEF";
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver21 = new XmlNamespaceResolver();
		xmlNamespaceResolver21.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver21.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver21.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver21.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver21.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver21.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver21.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver21.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver21.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver21.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver21.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider29.Add(typeFromHandle28, new XamlTypeResolver(xmlNamespaceResolver21, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)bindingExtension21).ProvideValue((IServiceProvider)xamlServiceProvider29);
		settingsLongPicker3.SetBinding(SettingsLongPicker.SelectedIndexProperty, binding38);
		verticalStackLayout.Children.Add(settingsLongPicker3);
		translateExtension17.Text = "coding_Function";
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		span22.SetBinding(Span.TextProperty, binding39);
		formattedString11.Spans.Add(span22);
		span23.SetValue(Span.TextProperty, " G:");
		formattedString11.Spans.Add(span23);
		label15.SetValue(Label.FormattedTextProperty, formattedString11);
		verticalStackLayout.Children.Add(label15);
		labelWithBorder8.Tag = "G";
		labelWithBorder8.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension22.Mode = BindingMode.OneWay;
		bindingExtension22.Path = "FunctionG.Title";
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver22 = new XmlNamespaceResolver();
		xmlNamespaceResolver22.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver22.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver22.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver22.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver22.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver22.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver22.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver22.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver22.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver22.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver22.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider30.Add(typeFromHandle29, new XamlTypeResolver(xmlNamespaceResolver22, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)bindingExtension22).ProvideValue((IServiceProvider)xamlServiceProvider30);
		labelWithBorder8.SetBinding(LabelWithBorder.TextProperty, binding40);
		verticalStackLayout.Children.Add(labelWithBorder8);
		translateExtension18.Text = "coding_Function";
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		span24.SetBinding(Span.TextProperty, binding41);
		formattedString12.Spans.Add(span24);
		span25.SetValue(Span.TextProperty, " H:");
		formattedString12.Spans.Add(span25);
		label16.SetValue(Label.FormattedTextProperty, formattedString12);
		verticalStackLayout.Children.Add(label16);
		labelWithBorder9.Tag = "H";
		labelWithBorder9.Tapped += codingLightConfigurationPage.lbFunctionSelector_Tapped;
		bindingExtension23.Mode = BindingMode.OneWay;
		bindingExtension23.Path = "FunctionH.Title";
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver23 = new XmlNamespaceResolver();
		xmlNamespaceResolver23.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver23.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver23.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver23.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver23.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver23.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver23.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver23.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver23.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver23.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver23.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider31.Add(typeFromHandle30, new XamlTypeResolver(xmlNamespaceResolver23, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)bindingExtension23).ProvideValue((IServiceProvider)xamlServiceProvider31);
		labelWithBorder9.SetBinding(LabelWithBorder.TextProperty, binding42);
		verticalStackLayout.Children.Add(labelWithBorder9);
		translateExtension19.Text = "coding_Dimmwert";
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		span26.SetBinding(Span.TextProperty, binding43);
		formattedString13.Spans.Add(span26);
		span27.SetValue(Span.TextProperty, " G, H:");
		formattedString13.Spans.Add(span27);
		label17.SetValue(Label.FormattedTextProperty, formattedString13);
		verticalStackLayout.Children.Add(label17);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty4 = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("127", NumberStyles.Number, CultureInfo.InvariantCulture, out var result7);
		settingsNumericEntry4.SetValue(maximumProperty4, result7);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result8);
		settingsNumericEntry4.SetValue(minimumProperty4, result8);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "DimmwertGH";
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver24 = new XmlNamespaceResolver();
		xmlNamespaceResolver24.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver24.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver24.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver24.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver24.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver24.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver24.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver24.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver24.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver24.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver24.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider32.Add(typeFromHandle31, new XamlTypeResolver(xmlNamespaceResolver24, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding44 = ((IMarkupExtension<BindingBase>)bindingExtension24).ProvideValue((IServiceProvider)xamlServiceProvider32);
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, binding44);
		verticalStackLayout.Children.Add(settingsNumericEntry4);
		translateExtension20.Text = "coding_DimmingDirection";
		BindingBase binding45 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsLongPicker4.SetBinding(SettingsVerticalItemBase.TitleProperty, binding45);
		bindingExtension25.Source = dimmingDirectionList3;
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver25 = new XmlNamespaceResolver();
		xmlNamespaceResolver25.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver25.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver25.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver25.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver25.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver25.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver25.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver25.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver25.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver25.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver25.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider33.Add(typeFromHandle32, new XamlTypeResolver(xmlNamespaceResolver25, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding46 = ((IMarkupExtension<BindingBase>)bindingExtension25).ProvideValue((IServiceProvider)xamlServiceProvider33);
		settingsLongPicker4.SetBinding(SettingsLongPicker.ItemsSourceProperty, binding46);
		bindingExtension26.Mode = BindingMode.TwoWay;
		staticResourceExtension12.Key = "DimmingDirectionToIntConverter";
		bindingExtension26.Converter = dimmingDirectionToIntConverter;
		bindingExtension26.Path = "DimmingDirectionGH";
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver26 = new XmlNamespaceResolver();
		xmlNamespaceResolver26.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver26.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver26.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver26.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver26.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver26.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver26.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver26.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver26.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver26.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver26.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider34.Add(typeFromHandle33, new XamlTypeResolver(xmlNamespaceResolver26, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding47 = ((IMarkupExtension<BindingBase>)bindingExtension26).ProvideValue((IServiceProvider)xamlServiceProvider34);
		settingsLongPicker4.SetBinding(SettingsLongPicker.SelectedIndexProperty, binding47);
		verticalStackLayout.Children.Add(settingsLongPicker4);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		bindingExtension27.Path = "PasswordVisible";
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver27 = new XmlNamespaceResolver();
		xmlNamespaceResolver27.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver27.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver27.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver27.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver27.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver27.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver27.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver27.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver27.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver27.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver27.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider35.Add(typeFromHandle34, new XamlTypeResolver(xmlNamespaceResolver27, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding48 = ((IMarkupExtension<BindingBase>)bindingExtension27).ProvideValue((IServiceProvider)xamlServiceProvider35);
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, binding48);
		staticResourceExtension13.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = verticalStackLayout2;
		array8[1] = verticalStackLayout3;
		array8[2] = scrollView;
		array8[3] = grid;
		array8[4] = codingLightConfigurationPage;
		object obj13;
		xamlServiceProvider36.Add(typeFromHandle35, obj13 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(236, 76)));
		object obj14 = staticResourceExtension28.ProvideValue(xamlServiceProvider36);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension21.Text = "coding_Password";
		BindingBase binding49 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding49);
		bindingExtension28.Mode = BindingMode.TwoWay;
		bindingExtension28.Path = "Password";
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver28 = new XmlNamespaceResolver();
		xmlNamespaceResolver28.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver28.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver28.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver28.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver28.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver28.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver28.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver28.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver28.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver28.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver28.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider37.Add(typeFromHandle36, new XamlTypeResolver(xmlNamespaceResolver28, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding50 = ((IMarkupExtension<BindingBase>)bindingExtension28).ProvideValue((IServiceProvider)xamlServiceProvider37);
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, binding50);
		verticalStackLayout2.Children.Add(settingsShortTextEntry);
		staticResourceExtension14.Key = "EmptyStringToFalseConverter";
		bindingExtension29.Converter = emptyStringToFalseConverter;
		bindingExtension29.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver29 = new XmlNamespaceResolver();
		xmlNamespaceResolver29.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver29.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver29.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver29.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver29.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver29.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver29.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver29.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver29.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver29.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver29.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider38.Add(typeFromHandle37, new XamlTypeResolver(xmlNamespaceResolver29, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding51 = ((IMarkupExtension<BindingBase>)bindingExtension29).ProvideValue((IServiceProvider)xamlServiceProvider38);
		label18.SetBinding(VisualElement.IsVisibleProperty, binding51);
		staticResourceExtension15.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = label18;
		array9[1] = verticalStackLayout2;
		array9[2] = verticalStackLayout3;
		array9[3] = scrollView;
		array9[4] = grid;
		array9[5] = codingLightConfigurationPage;
		object obj15;
		xamlServiceProvider39.Add(typeFromHandle38, obj15 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(241, 119)));
		object obj16 = staticResourceExtension29.ProvideValue(xamlServiceProvider39);
		label18.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension22.Text = "coding_PasswordHint";
		BindingBase binding52 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		span28.SetBinding(Span.TextProperty, binding52);
		formattedString14.Spans.Add(span28);
		bindingExtension30.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver30 = new XmlNamespaceResolver();
		xmlNamespaceResolver30.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver30.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver30.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver30.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver30.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver30.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver30.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver30.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver30.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver30.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver30.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider40.Add(typeFromHandle39, new XamlTypeResolver(xmlNamespaceResolver30, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding53 = ((IMarkupExtension<BindingBase>)bindingExtension30).ProvideValue((IServiceProvider)xamlServiceProvider40);
		span29.SetBinding(Span.TextProperty, binding53);
		formattedString14.Spans.Add(span29);
		label18.SetValue(Label.FormattedTextProperty, formattedString14);
		verticalStackLayout2.Children.Add(label18);
		bindingExtension31.Mode = BindingMode.OneWay;
		staticResourceExtension16.Key = "EmptyStringToTrueConverter";
		bindingExtension31.Converter = emptyStringToTrueConverter;
		bindingExtension31.Path = "Password";
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver31 = new XmlNamespaceResolver();
		xmlNamespaceResolver31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver31.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver31.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver31.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver31.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver31.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver31.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver31.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver31.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver31.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider41.Add(typeFromHandle40, new XamlTypeResolver(xmlNamespaceResolver31, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding54 = ((IMarkupExtension<BindingBase>)bindingExtension31).ProvideValue((IServiceProvider)xamlServiceProvider41);
		label19.SetBinding(VisualElement.IsVisibleProperty, binding54);
		staticResourceExtension17.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = label19;
		array10[1] = verticalStackLayout2;
		array10[2] = verticalStackLayout3;
		array10[3] = scrollView;
		array10[4] = grid;
		array10[5] = codingLightConfigurationPage;
		object obj17;
		xamlServiceProvider42.Add(typeFromHandle41, obj17 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(251, 25)));
		object obj18 = staticResourceExtension30.ProvideValue(xamlServiceProvider42);
		label19.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension23.Text = "coding_PasswordNotRequired";
		BindingBase binding55 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		label19.SetBinding(Label.TextProperty, binding55);
		verticalStackLayout2.Children.Add(label19);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		translateExtension24.Text = "coding_Apply";
		BindingBase binding56 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding56);
		settingsButton.Tapped += codingLightConfigurationPage.btnSaveState_Clicked;
		verticalStackLayout3.Children.Add(settingsButton);
		translateExtension25.Text = "common_Refresh";
		BindingBase binding57 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding57);
		settingsButton2.Tapped += codingLightConfigurationPage.BtnUpdateState_Clicked;
		verticalStackLayout3.Children.Add(settingsButton2);
		label20.SetValue(BindableObject.BindingContextProperty, current);
		staticResourceExtension18.Key = "VagCodingPlatformToTrueConverter";
		bindingExtension32.Converter = vagCodingPlatformToTrueConverter;
		bindingExtension32.Path = "CodingLastPlatformSelected";
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver32 = new XmlNamespaceResolver();
		xmlNamespaceResolver32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver32.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver32.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver32.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver32.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver32.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver32.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver32.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver32.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver32.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider43.Add(typeFromHandle42, new XamlTypeResolver(xmlNamespaceResolver32, typeof(CodingLightConfigurationPage).Assembly));
		BindingBase binding58 = ((IMarkupExtension<BindingBase>)bindingExtension32).ProvideValue((IServiceProvider)xamlServiceProvider43);
		label20.SetBinding(VisualElement.IsVisibleProperty, binding58);
		staticResourceExtension19.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = label20;
		array11[1] = verticalStackLayout3;
		array11[2] = scrollView;
		array11[3] = grid;
		array11[4] = codingLightConfigurationPage;
		object obj19;
		xamlServiceProvider44.Add(typeFromHandle43, obj19 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(265, 21)));
		object obj20 = staticResourceExtension31.ProvideValue(xamlServiceProvider44);
		label20.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
		translateExtension26.Text = "coding_VagOpenHoodWarning";
		BindingBase binding59 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		label20.SetBinding(Label.TextProperty, binding59);
		verticalStackLayout3.Children.Add(label20);
		staticResourceExtension20.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = label21;
		array12[1] = verticalStackLayout3;
		array12[2] = scrollView;
		array12[3] = grid;
		array12[4] = codingLightConfigurationPage;
		object obj21;
		xamlServiceProvider45.Add(typeFromHandle44, obj21 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, codingLightConfigurationPage));
		xamlServiceProvider45.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider45.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(267, 24)));
		object obj22 = staticResourceExtension32.ProvideValue(xamlServiceProvider45);
		label21.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension27.Text = "coding_UseHistory";
		BindingBase binding60 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		label21.SetBinding(Label.TextProperty, binding60);
		verticalStackLayout3.Children.Add(label21);
		scrollView.Content = verticalStackLayout3;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		codingLightConfigurationPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
