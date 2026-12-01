using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.InApp;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using CommunityToolkit.Maui.Converters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\UniversalCodingPageV2.xaml")]
public class UniversalCodingPageV2 : ContentPage, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_7
	{
		internal object[] parentValues;

		internal UniversalCodingPageV2 root;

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

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

		internal NameScope _scope70;

		internal NameScope _scope71;

		internal NameScope _scope72;

		internal NameScope _scope73;

		internal NameScope _scope74;

		internal NameScope _scope75;

		internal NameScope _scope76;

		internal NameScope _scope77;

		internal NameScope _scope78;

		internal NameScope _scope79;

		internal NameScope _scope80;

		internal NameScope _scope81;

		internal NameScope _scope82;

		internal NameScope _scope83;

		internal NameScope _scope84;

		internal NameScope _scope85;

		internal NameScope _scope86;

		internal NameScope _scope87;

		internal NameScope _scope88;

		internal NameScope _scope89;

		internal NameScope _scope90;

		internal NameScope _scope91;

		internal NameScope _scope92;

		internal NameScope _scope93;

		internal NameScope _scope94;

		internal NameScope _scope95;

		internal NameScope _scope96;

		internal NameScope _scope97;

		internal NameScope _scope98;

		internal NameScope _scope99;

		internal NameScope _scope100;

		internal NameScope _scope101;

		internal NameScope _scope102;

		internal NameScope _scope103;

		internal NameScope _scope104;

		internal NameScope _scope105;

		internal NameScope _scope106;

		internal NameScope _scope107;

		internal NameScope _scope108;

		internal NameScope _scope109;

		internal NameScope _scope110;

		internal NameScope _scope111;

		internal NameScope _scope112;

		internal NameScope _scope113;

		internal NameScope _scope114;

		internal NameScope _scope115;

		internal NameScope _scope116;

		internal NameScope _scope117;

		internal NameScope _scope118;

		internal NameScope _scope119;

		internal NameScope _scope120;

		internal NameScope _scope121;

		internal NameScope _scope122;

		internal NameScope _scope123;

		internal NameScope _scope124;

		internal NameScope _scope125;

		internal NameScope _scope126;

		internal NameScope _scope127;

		internal NameScope _scope128;

		internal NameScope _scope129;

		internal NameScope _scope130;

		internal NameScope _scope131;

		internal NameScope _scope132;

		internal NameScope _scope133;

		internal NameScope _scope134;

		internal NameScope _scope135;

		internal NameScope _scope136;

		internal NameScope _scope137;

		internal NameScope _scope138;

		internal NameScope _scope139;

		internal NameScope _scope140;

		internal NameScope _scope141;

		internal NameScope _scope142;

		internal NameScope _scope143;

		internal NameScope _scope144;

		internal NameScope _scope145;

		internal NameScope _scope146;

		internal NameScope _scope147;

		internal NameScope _scope148;

		internal NameScope _scope149;

		internal NameScope _scope150;

		internal NameScope _scope151;

		internal NameScope _scope152;

		internal NameScope _scope153;

		internal NameScope _scope154;

		internal NameScope _scope155;

		internal NameScope _scope156;

		internal NameScope _scope157;

		internal NameScope _scope158;

		internal NameScope _scope159;

		internal NameScope _scope160;

		internal NameScope _scope161;

		internal NameScope _scope162;

		internal NameScope _scope163;

		internal NameScope _scope164;

		internal NameScope _scope165;

		internal NameScope _scope166;

		internal NameScope _scope167;

		internal NameScope _scope168;

		internal NameScope _scope169;

		internal NameScope _scope170;

		internal NameScope _scope171;

		internal NameScope _scope172;

		internal NameScope _scope173;

		internal NameScope _scope174;

		internal NameScope _scope175;

		internal NameScope _scope176;

		internal NameScope _scope177;

		internal NameScope _scope178;

		internal NameScope _scope179;

		internal NameScope _scope180;

		internal NameScope _scope181;

		internal NameScope _scope182;

		internal NameScope _scope183;

		internal NameScope _scope184;

		internal NameScope _scope185;

		internal NameScope _scope186;

		internal NameScope _scope187;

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
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			NameScope nameScope71 = _scope70;
			NameScope nameScope72 = _scope71;
			NameScope nameScope73 = _scope72;
			NameScope nameScope74 = _scope73;
			NameScope nameScope75 = _scope74;
			NameScope nameScope76 = _scope75;
			NameScope nameScope77 = _scope76;
			NameScope nameScope78 = _scope77;
			NameScope nameScope79 = _scope78;
			NameScope nameScope80 = _scope79;
			NameScope nameScope81 = _scope80;
			NameScope nameScope82 = _scope81;
			NameScope nameScope83 = _scope82;
			NameScope nameScope84 = _scope83;
			NameScope nameScope85 = _scope84;
			NameScope nameScope86 = _scope85;
			NameScope nameScope87 = _scope86;
			NameScope nameScope88 = _scope87;
			NameScope nameScope89 = _scope88;
			NameScope nameScope90 = _scope89;
			NameScope nameScope91 = _scope90;
			NameScope nameScope92 = _scope91;
			NameScope nameScope93 = _scope92;
			NameScope nameScope94 = _scope93;
			NameScope nameScope95 = _scope94;
			NameScope nameScope96 = _scope95;
			NameScope nameScope97 = _scope96;
			NameScope nameScope98 = _scope97;
			NameScope nameScope99 = _scope98;
			NameScope nameScope100 = _scope99;
			NameScope nameScope101 = _scope100;
			NameScope nameScope102 = _scope101;
			NameScope nameScope103 = _scope102;
			NameScope nameScope104 = _scope103;
			NameScope nameScope105 = _scope104;
			NameScope nameScope106 = _scope105;
			NameScope nameScope107 = _scope106;
			NameScope nameScope108 = _scope107;
			NameScope nameScope109 = _scope108;
			NameScope nameScope110 = _scope109;
			NameScope nameScope111 = _scope110;
			NameScope nameScope112 = _scope111;
			NameScope nameScope113 = _scope112;
			NameScope nameScope114 = _scope113;
			NameScope nameScope115 = _scope114;
			NameScope nameScope116 = _scope115;
			NameScope nameScope117 = _scope116;
			NameScope nameScope118 = _scope117;
			NameScope nameScope119 = _scope118;
			NameScope nameScope120 = _scope119;
			NameScope nameScope121 = _scope120;
			NameScope nameScope122 = _scope121;
			NameScope nameScope123 = _scope122;
			NameScope nameScope124 = _scope123;
			NameScope nameScope125 = _scope124;
			NameScope nameScope126 = _scope125;
			NameScope nameScope127 = _scope126;
			NameScope nameScope128 = _scope127;
			NameScope nameScope129 = _scope128;
			NameScope nameScope130 = _scope129;
			NameScope nameScope131 = _scope130;
			NameScope nameScope132 = _scope131;
			NameScope nameScope133 = _scope132;
			NameScope nameScope134 = _scope133;
			NameScope nameScope135 = _scope134;
			NameScope nameScope136 = _scope135;
			NameScope nameScope137 = _scope136;
			NameScope nameScope138 = _scope137;
			NameScope nameScope139 = _scope138;
			NameScope nameScope140 = _scope139;
			NameScope nameScope141 = _scope140;
			NameScope nameScope142 = _scope141;
			NameScope nameScope143 = _scope142;
			NameScope nameScope144 = _scope143;
			NameScope nameScope145 = _scope144;
			NameScope nameScope146 = _scope145;
			NameScope nameScope147 = _scope146;
			NameScope nameScope148 = _scope147;
			NameScope nameScope149 = _scope148;
			NameScope nameScope150 = _scope149;
			NameScope nameScope151 = _scope150;
			NameScope nameScope152 = _scope151;
			NameScope nameScope153 = _scope152;
			NameScope nameScope154 = _scope153;
			NameScope nameScope155 = _scope154;
			NameScope nameScope156 = _scope155;
			NameScope nameScope157 = _scope156;
			NameScope nameScope158 = _scope157;
			NameScope nameScope159 = _scope158;
			NameScope nameScope160 = _scope159;
			NameScope nameScope161 = _scope160;
			NameScope nameScope162 = _scope161;
			NameScope nameScope163 = _scope162;
			NameScope nameScope164 = _scope163;
			NameScope nameScope165 = _scope164;
			NameScope nameScope166 = _scope165;
			NameScope nameScope167 = _scope166;
			NameScope nameScope168 = _scope167;
			NameScope nameScope169 = _scope168;
			NameScope nameScope170 = _scope169;
			NameScope nameScope171 = _scope170;
			NameScope nameScope172 = _scope171;
			NameScope nameScope173 = _scope172;
			NameScope nameScope174 = _scope173;
			NameScope nameScope175 = _scope174;
			NameScope nameScope176 = _scope175;
			NameScope nameScope177 = _scope176;
			NameScope nameScope178 = _scope177;
			NameScope nameScope179 = _scope178;
			NameScope nameScope180 = _scope179;
			NameScope nameScope181 = _scope180;
			NameScope nameScope182 = _scope181;
			NameScope nameScope183 = _scope182;
			NameScope nameScope184 = _scope183;
			NameScope nameScope185 = _scope184;
			NameScope nameScope186 = _scope185;
			NameScope nameScope187 = _scope186;
			NameScope nameScope188 = _scope187;
			BindingExtension bindingExtension = new BindingExtension();
			SettingsButton settingsButton = new SettingsButton();
			NameScope nameScope189 = new NameScope();
			NameScope.SetNameScope(settingsButton, nameScope189);
			((INameScope)nameScope189).RegisterName("optionBtn", (object)settingsButton);
			if (settingsButton.StyleId == null)
			{
				settingsButton.StyleId = "optionBtn";
			}
			bindingExtension.Path = "Title";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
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
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_7).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding);
			settingsButton.Tapped += root.optionBtn_Tapped;
			return settingsButton;
		}
	}

	private bool first_appearing = true;

	private ICodingContainer coding;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootStackLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel labelCurrentState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnUpdateState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout optionsPanel;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry entryValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public UniversalCodingPageV2()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 12);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		coding = required;
		BindingContext = coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 29);
		if (!first_appearing)
		{
			return;
		}
		first_appearing = false;
		optionsPanel.IsEnabled = false;
		activityFrame.IsVisible = true;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + text;
			});
		});
		if (!App.OBDSimulator.IsActive)
		{
			if (!(coding is MQBAdaptationTemplate))
			{
				await coding.UpdateCurrentState(entryPassword.Value, progress);
			}
			else
			{
				await coding.UpdateCurrentState("", progress);
			}
		}
		activityFrame.IsVisible = false;
		optionsPanel.IsEnabled = true;
	}

	private void btnUpdateState_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnUpdateState_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 57);
		UpdateState();
	}

	public async Task UpdateState()
	{
		LifecycleLogger.LogFire("UpdateState", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 63);
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		activityFrame.IsVisible = true;
		rootStackLayout.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThread.BeginInvokeOnMainThread(() =>
			{
				activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT + "\n" + text;
			});
		});
		if (!App.OBDSimulator.IsActive)
		{
			if (!(coding is MQBAdaptationTemplate))
			{
				await coding.UpdateCurrentState(entryPassword.Value, progress);
			}
			else
			{
				await coding.UpdateCurrentState("", progress);
			}
		}
		activityFrame.IsVisible = false;
		rootStackLayout.IsEnabled = true;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
	}

	private async void optionBtn_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("optionBtn_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 90);
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: MQBAdaptationOption bindingContext }))
		{
			return;
		}
		if (coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
		{
			if (await DisplayAlert("Car Scanner Pro", Translate.GetString("common_FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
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
		rootStackLayout.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text;
			});
		});
		CodingRequestResult codingRequestResult = await coding.Execute(entryPassword.Value, bindingContext.Value, bindingContext.Title, progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
			if (coding is IServiceProcedure)
			{
				await DisplayAlert(coding.Name, Translate.GetString("coding_OperationFinished"), "OK");
			}
		}
		await coding.UpdateCurrentState("", progress);
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		rootStackLayout.IsEnabled = true;
	}

	private async void btnSaveNewValue_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveNewValue_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 142);
		if (double.TryParse(entryValue.Value, out var _) || coding is MQBMode22ParametrizeSilentDump || coding.ValueType == AdaptationValueTypes.InputTextType)
		{
			if (coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
			{
				if (await DisplayAlert("Car Scanner Pro", Translate.GetString("common_FeatureLocked"), "OK", Translate.GetString("common_Cancel")))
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
			entryValue.IsEnabled = false;
			Progress<string> progress = new Progress<string>((string text) =>
			{
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					activityFrame.Text = text;
				});
			});
			CodingRequestResult codingRequestResult = await coding.Execute(entryPassword.Value, entryValue.Value, entryValue.Value, progress);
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
			activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
			entryValue.IsEnabled = true;
		}
		else
		{
			await DisplayAlert(Translate.GetString("coding_WrongInputFormatTitle"), Translate.GetString("coding_WrongInputFormatText") + "\n" + 123.45, "OK");
		}
	}

	private async void labelCurrentState_LongPressed(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("labelCurrentState_LongPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\UniversalCodingPageV2.xaml.cs", 197);
		string copy = Translate.GetString("common_Copy");
		if (await this.DisplayActionSheetCustom(copy) == copy)
		{
			try
			{
				await Clipboard.SetTextAsync(coding.CurrentState);
			}
			catch (Exception)
			{
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootStackLayout")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("labelCurrentState")]
	[MemberNotNull("btnUpdateState")]
	[MemberNotNull("optionsPanel")]
	[MemberNotNull("entryValue")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter emptyStringToFalseConverter = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter emptyStringToTrueConverter = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter vagCodingPlatformToTrueConverter = new VagCodingPlatformToTrueConverter();
		AdaptationValueTypes adaptationValueTypes = AdaptationValueTypes.InputValueType;
		AdaptationValueTypes adaptationValueTypes2 = AdaptationValueTypes.InputTextType;
		AdaptationValueTypes adaptationValueTypes3 = AdaptationValueTypes.InputFloatIEEE754;
		EnumToBoolConverter enumToBoolConverter = new EnumToBoolConverter();
		AdaptationValueTypes adaptationValueTypes4 = AdaptationValueTypes.OptionType;
		AdaptationValueTypes adaptationValueTypes5 = AdaptationValueTypes.OptionType;
		EnumToBoolConverter enumToBoolConverter2 = new EnumToBoolConverter();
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
		BindingExtension bindingExtension5 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Span span4 = new Span();
		BindingExtension bindingExtension8 = new BindingExtension();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label5 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		Label label6 = new Label();
		BindingExtension bindingExtension11 = new BindingExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label7 = new Label();
		BindingExtension bindingExtension15 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		DataTemplate dataTemplate = new DataTemplate();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		TranslateExtension translateExtension11 = new TranslateExtension();
		Label label8 = new Label();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		Label label9 = new Label();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		UniversalCodingPageV2 universalCodingPageV;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(universalCodingPageV = this) ?? new NameScope());
		NameScope.SetNameScope(universalCodingPageV, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)universalCodingPageV);
		if (universalCodingPageV.StyleId == null)
		{
			universalCodingPageV.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootStackLayout", (object)verticalStackLayout4);
		if (verticalStackLayout4.StyleId == null)
		{
			verticalStackLayout4.StyleId = "rootStackLayout";
		}
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		formattedString.transientNamescope = nameScope;
		span.transientNamescope = nameScope;
		span2.transientNamescope = nameScope;
		span3.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsShortTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryPassword", (object)settingsShortTextEntry);
		if (settingsShortTextEntry.StyleId == null)
		{
			settingsShortTextEntry.StyleId = "entryPassword";
		}
		label4.transientNamescope = nameScope;
		formattedString2.transientNamescope = nameScope;
		span4.transientNamescope = nameScope;
		span5.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelCurrentState", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "labelCurrentState";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnUpdateState", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnUpdateState";
		}
		label7.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("optionsPanel", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "optionsPanel";
		}
		verticalStackLayout3.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryValue", (object)settingsLongTextEntry);
		if (settingsLongTextEntry.StyleId == null)
		{
			settingsLongTextEntry.StyleId = "entryValue";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnSaveNewValue";
		}
		label8.transientNamescope = nameScope;
		label9.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = universalCodingPageV;
		rootStackLayout = verticalStackLayout4;
		entryPassword = settingsShortTextEntry;
		labelCurrentState = settingsLabel;
		btnUpdateState = settingsButton;
		optionsPanel = verticalStackLayout2;
		entryValue = settingsLongTextEntry;
		btnSaveNewValue = settingsButton2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		universalCodingPageV.SetBinding(Page.TitleProperty, binding);
		universalCodingPageV.Loaded += universalCodingPageV.page_Loaded;
		universalCodingPageV.Resources.Add("EmptyStringToFalseConverter", emptyStringToFalseConverter);
		universalCodingPageV.Resources.Add("EmptyStringToTrueConverter", emptyStringToTrueConverter);
		universalCodingPageV.Resources.Add("VagCodingPlatformToTrueConverter", vagCodingPlatformToTrueConverter);
		enumToBoolConverter.TrueValues.Add(adaptationValueTypes);
		enumToBoolConverter.TrueValues.Add(adaptationValueTypes2);
		enumToBoolConverter.TrueValues.Add(adaptationValueTypes3);
		ICommunityToolkitValueConverter communityToolkitValueConverter = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter).ProvideValue((IServiceProvider)null);
		universalCodingPageV.Resources.Add("InputValueTypeToTrue", communityToolkitValueConverter);
		enumToBoolConverter2.TrueValues.Add(adaptationValueTypes4);
		enumToBoolConverter2.TrueValues.Add(adaptationValueTypes5);
		ICommunityToolkitValueConverter communityToolkitValueConverter2 = ((IMarkupExtension<ICommunityToolkitValueConverter>)enumToBoolConverter2).ProvideValue((IServiceProvider)null);
		universalCodingPageV.Resources.Add("InputOptionTypeToTrue", communityToolkitValueConverter2);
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
		array[0] = verticalStackLayout4;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = universalCodingPageV;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(40, 59)));
		object obj2 = staticResourceExtension21.ProvideValue(xamlServiceProvider);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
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
		array2[1] = verticalStackLayout4;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = universalCodingPageV;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 21)));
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
		xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout4.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout4;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = universalCodingPageV;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 24)));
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
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider5);
		label2.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout4.Children.Add(label2);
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
		xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(UniversalCodingPageV2).Assembly));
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
		array4[1] = verticalStackLayout4;
		array4[2] = scrollView;
		array4[3] = grid;
		array4[4] = universalCodingPageV;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 119)));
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
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider8);
		span3.SetBinding(Span.TextProperty, binding6);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout4.Children.Add(label3);
		bindingExtension5.Path = "PasswordVisible";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider9.Add(typeFromHandle9, new XamlTypeResolver(xmlNamespaceResolver5, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider9);
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, binding7);
		staticResourceExtension6.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = verticalStackLayout;
		array5[1] = verticalStackLayout4;
		array5[2] = scrollView;
		array5[3] = grid;
		array5[4] = universalCodingPageV;
		object obj9;
		xamlServiceProvider10.Add(typeFromHandle10, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 76)));
		object obj10 = staticResourceExtension25.ProvideValue(xamlServiceProvider10);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension3.Text = "coding_Password";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding8);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "Password";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider11.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver6, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider11);
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, binding9);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		staticResourceExtension7.Key = "EmptyStringToFalseConverter";
		bindingExtension7.Converter = emptyStringToFalseConverter;
		bindingExtension7.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider12.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver7, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider12);
		label4.SetBinding(VisualElement.IsVisibleProperty, binding10);
		staticResourceExtension8.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = label4;
		array6[1] = verticalStackLayout;
		array6[2] = verticalStackLayout4;
		array6[3] = scrollView;
		array6[4] = grid;
		array6[5] = universalCodingPageV;
		object obj11;
		xamlServiceProvider13.Add(typeFromHandle13, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 119)));
		object obj12 = staticResourceExtension26.ProvideValue(xamlServiceProvider13);
		label4.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension4.Text = "coding_PasswordHint";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding11);
		formattedString2.Spans.Add(span4);
		bindingExtension8.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider14.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver8, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider14);
		span5.SetBinding(Span.TextProperty, binding12);
		formattedString2.Spans.Add(span5);
		label4.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label4);
		bindingExtension9.Mode = BindingMode.OneWay;
		staticResourceExtension9.Key = "EmptyStringToTrueConverter";
		bindingExtension9.Converter = emptyStringToTrueConverter;
		bindingExtension9.Path = "Password";
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider15.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver9, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label5.SetBinding(VisualElement.IsVisibleProperty, binding13);
		staticResourceExtension10.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = label5;
		array7[1] = verticalStackLayout;
		array7[2] = verticalStackLayout4;
		array7[3] = scrollView;
		array7[4] = grid;
		array7[5] = universalCodingPageV;
		object obj13;
		xamlServiceProvider16.Add(typeFromHandle16, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(71, 25)));
		object obj14 = staticResourceExtension27.ProvideValue(xamlServiceProvider16);
		label5.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension5.Text = "coding_PasswordNotRequired";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding14);
		verticalStackLayout.Children.Add(label5);
		verticalStackLayout4.Children.Add(verticalStackLayout);
		bindingExtension10.Mode = BindingMode.OneWay;
		bindingExtension10.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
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
		xamlServiceProvider17.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver10, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider17);
		label6.SetBinding(VisualElement.IsVisibleProperty, binding15);
		staticResourceExtension11.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = label6;
		array8[1] = verticalStackLayout4;
		array8[2] = scrollView;
		array8[3] = grid;
		array8[4] = universalCodingPageV;
		object obj15;
		xamlServiceProvider18.Add(typeFromHandle18, obj15 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 21)));
		object obj16 = staticResourceExtension28.ProvideValue(xamlServiceProvider18);
		label6.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		translateExtension6.Text = "coding_CurrentState";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding16);
		verticalStackLayout4.Children.Add(label6);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "CurrentState";
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider19.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver11, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider19);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding17);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider20.Add(typeFromHandle20, new XamlTypeResolver(xmlNamespaceResolver12, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider20);
		settingsLabel.SetBinding(VisualElement.IsVisibleProperty, binding18);
		settingsLabel.LongPressed += universalCodingPageV.labelCurrentState_LongPressed;
		settingsLabel.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		verticalStackLayout4.Children.Add(settingsLabel);
		translateExtension7.Text = "common_Refresh";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider21.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver13, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)bindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider21);
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, binding20);
		settingsButton.Tapped += universalCodingPageV.btnUpdateState_Tapped;
		verticalStackLayout4.Children.Add(settingsButton);
		staticResourceExtension12.Key = "InputOptionTypeToTrue";
		bindingExtension14.Converter = communityToolkitValueConverter2;
		bindingExtension14.Path = "ValueType";
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider22.Add(typeFromHandle22, new XamlTypeResolver(xmlNamespaceResolver14, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)bindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider22);
		label7.SetBinding(VisualElement.IsVisibleProperty, binding21);
		staticResourceExtension13.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = label7;
		array9[1] = verticalStackLayout4;
		array9[2] = scrollView;
		array9[3] = grid;
		array9[4] = universalCodingPageV;
		object obj17;
		xamlServiceProvider23.Add(typeFromHandle23, obj17 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(92, 21)));
		object obj18 = staticResourceExtension29.ProvideValue(xamlServiceProvider23);
		label7.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		translateExtension8.Text = "coding_ChooseOption";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label7.SetBinding(Label.TextProperty, binding22);
		verticalStackLayout4.Children.Add(label7);
		bindingExtension15.Path = "Options";
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider24.Add(typeFromHandle24, new XamlTypeResolver(xmlNamespaceResolver15, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)bindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider24);
		verticalStackLayout2.SetBinding(BindableLayout.ItemsSourceProperty, binding23);
		staticResourceExtension14.Key = "InputOptionTypeToTrue";
		bindingExtension16.Converter = communityToolkitValueConverter2;
		bindingExtension16.Path = "ValueType";
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider25.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver16, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider25);
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, binding24);
		staticResourceExtension15.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = verticalStackLayout2;
		array10[1] = verticalStackLayout4;
		array10[2] = scrollView;
		array10[3] = grid;
		array10[4] = universalCodingPageV;
		object obj19;
		xamlServiceProvider26.Add(typeFromHandle26, obj19 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(98, 21)));
		object obj20 = staticResourceExtension30.ProvideValue(xamlServiceProvider26);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj20 == null || !typeof(BindingBase).IsAssignableFrom(obj20.GetType())) ? obj20 : obj20);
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
		NameScope _scope136 = nameScope;
		NameScope _scope137 = nameScope;
		NameScope _scope138 = nameScope;
		NameScope _scope139 = nameScope;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		NameScope _scope143 = nameScope;
		NameScope _scope144 = nameScope;
		NameScope _scope145 = nameScope;
		NameScope _scope146 = nameScope;
		NameScope _scope147 = nameScope;
		NameScope _scope148 = nameScope;
		NameScope _scope149 = nameScope;
		NameScope _scope150 = nameScope;
		NameScope _scope151 = nameScope;
		NameScope _scope152 = nameScope;
		NameScope _scope153 = nameScope;
		NameScope _scope154 = nameScope;
		NameScope _scope155 = nameScope;
		NameScope _scope156 = nameScope;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope;
		NameScope _scope161 = nameScope;
		NameScope _scope162 = nameScope;
		NameScope _scope163 = nameScope;
		NameScope _scope164 = nameScope;
		NameScope _scope165 = nameScope;
		NameScope _scope166 = nameScope;
		NameScope _scope167 = nameScope;
		NameScope _scope168 = nameScope;
		NameScope _scope169 = nameScope;
		NameScope _scope170 = nameScope;
		NameScope _scope171 = nameScope;
		NameScope _scope172 = nameScope;
		NameScope _scope173 = nameScope;
		NameScope _scope174 = nameScope;
		NameScope _scope175 = nameScope;
		NameScope _scope176 = nameScope;
		NameScope _scope177 = nameScope;
		NameScope _scope178 = nameScope;
		NameScope _scope179 = nameScope;
		NameScope _scope180 = nameScope;
		NameScope _scope181 = nameScope;
		NameScope _scope182 = nameScope;
		NameScope _scope183 = nameScope;
		NameScope _scope184 = nameScope;
		NameScope _scope185 = nameScope;
		NameScope _scope186 = nameScope;
		NameScope _scope187 = nameScope;
		object[] array11 = new object[0 + 6];
		array11[0] = dataTemplate;
		array11[1] = verticalStackLayout2;
		array11[2] = verticalStackLayout4;
		array11[3] = scrollView;
		array11[4] = grid;
		array11[5] = universalCodingPageV;
		object[] parentValues = array11;
		UniversalCodingPageV2 root = universalCodingPageV;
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
			NameScope nameScope70 = _scope68;
			NameScope nameScope71 = _scope69;
			NameScope nameScope72 = _scope70;
			NameScope nameScope73 = _scope71;
			NameScope nameScope74 = _scope72;
			NameScope nameScope75 = _scope73;
			NameScope nameScope76 = _scope74;
			NameScope nameScope77 = _scope75;
			NameScope nameScope78 = _scope76;
			NameScope nameScope79 = _scope77;
			NameScope nameScope80 = _scope78;
			NameScope nameScope81 = _scope79;
			NameScope nameScope82 = _scope80;
			NameScope nameScope83 = _scope81;
			NameScope nameScope84 = _scope82;
			NameScope nameScope85 = _scope83;
			NameScope nameScope86 = _scope84;
			NameScope nameScope87 = _scope85;
			NameScope nameScope88 = _scope86;
			NameScope nameScope89 = _scope87;
			NameScope nameScope90 = _scope88;
			NameScope nameScope91 = _scope89;
			NameScope nameScope92 = _scope90;
			NameScope nameScope93 = _scope91;
			NameScope nameScope94 = _scope92;
			NameScope nameScope95 = _scope93;
			NameScope nameScope96 = _scope94;
			NameScope nameScope97 = _scope95;
			NameScope nameScope98 = _scope96;
			NameScope nameScope99 = _scope97;
			NameScope nameScope100 = _scope98;
			NameScope nameScope101 = _scope99;
			NameScope nameScope102 = _scope100;
			NameScope nameScope103 = _scope101;
			NameScope nameScope104 = _scope102;
			NameScope nameScope105 = _scope103;
			NameScope nameScope106 = _scope104;
			NameScope nameScope107 = _scope105;
			NameScope nameScope108 = _scope106;
			NameScope nameScope109 = _scope107;
			NameScope nameScope110 = _scope108;
			NameScope nameScope111 = _scope109;
			NameScope nameScope112 = _scope110;
			NameScope nameScope113 = _scope111;
			NameScope nameScope114 = _scope112;
			NameScope nameScope115 = _scope113;
			NameScope nameScope116 = _scope114;
			NameScope nameScope117 = _scope115;
			NameScope nameScope118 = _scope116;
			NameScope nameScope119 = _scope117;
			NameScope nameScope120 = _scope118;
			NameScope nameScope121 = _scope119;
			NameScope nameScope122 = _scope120;
			NameScope nameScope123 = _scope121;
			NameScope nameScope124 = _scope122;
			NameScope nameScope125 = _scope123;
			NameScope nameScope126 = _scope124;
			NameScope nameScope127 = _scope125;
			NameScope nameScope128 = _scope126;
			NameScope nameScope129 = _scope127;
			NameScope nameScope130 = _scope128;
			NameScope nameScope131 = _scope129;
			NameScope nameScope132 = _scope130;
			NameScope nameScope133 = _scope131;
			NameScope nameScope134 = _scope132;
			NameScope nameScope135 = _scope133;
			NameScope nameScope136 = _scope134;
			NameScope nameScope137 = _scope135;
			NameScope nameScope138 = _scope136;
			NameScope nameScope139 = _scope137;
			NameScope nameScope140 = _scope138;
			NameScope nameScope141 = _scope139;
			NameScope nameScope142 = _scope140;
			NameScope nameScope143 = _scope141;
			NameScope nameScope144 = _scope142;
			NameScope nameScope145 = _scope143;
			NameScope nameScope146 = _scope144;
			NameScope nameScope147 = _scope145;
			NameScope nameScope148 = _scope146;
			NameScope nameScope149 = _scope147;
			NameScope nameScope150 = _scope148;
			NameScope nameScope151 = _scope149;
			NameScope nameScope152 = _scope150;
			NameScope nameScope153 = _scope151;
			NameScope nameScope154 = _scope152;
			NameScope nameScope155 = _scope153;
			NameScope nameScope156 = _scope154;
			NameScope nameScope157 = _scope155;
			NameScope nameScope158 = _scope156;
			NameScope nameScope159 = _scope157;
			NameScope nameScope160 = _scope158;
			NameScope nameScope161 = _scope159;
			NameScope nameScope162 = _scope160;
			NameScope nameScope163 = _scope161;
			NameScope nameScope164 = _scope162;
			NameScope nameScope165 = _scope163;
			NameScope nameScope166 = _scope164;
			NameScope nameScope167 = _scope165;
			NameScope nameScope168 = _scope166;
			NameScope nameScope169 = _scope167;
			NameScope nameScope170 = _scope168;
			NameScope nameScope171 = _scope169;
			NameScope nameScope172 = _scope170;
			NameScope nameScope173 = _scope171;
			NameScope nameScope174 = _scope172;
			NameScope nameScope175 = _scope173;
			NameScope nameScope176 = _scope174;
			NameScope nameScope177 = _scope175;
			NameScope nameScope178 = _scope176;
			NameScope nameScope179 = _scope177;
			NameScope nameScope180 = _scope178;
			NameScope nameScope181 = _scope179;
			NameScope nameScope182 = _scope180;
			NameScope nameScope183 = _scope181;
			NameScope nameScope184 = _scope182;
			NameScope nameScope185 = _scope183;
			NameScope nameScope186 = _scope184;
			NameScope nameScope187 = _scope185;
			NameScope nameScope188 = _scope186;
			NameScope nameScope189 = _scope187;
			BindingExtension bindingExtension20 = new BindingExtension();
			SettingsButton settingsButton3 = new SettingsButton();
			NameScope nameScope190 = new NameScope();
			NameScope.SetNameScope(settingsButton3, nameScope190);
			((INameScope)nameScope190).RegisterName("optionBtn", (object)settingsButton3);
			if (settingsButton3.StyleId == null)
			{
				settingsButton3.StyleId = "optionBtn";
			}
			bindingExtension20.Path = "Title";
			XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
			Type? typeFromHandle32 = typeof(IXamlTypeResolver);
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
			xamlServiceProvider32.Add(typeFromHandle32, new XamlTypeResolver(xmlNamespaceResolver19, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_7).Assembly));
			BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider32);
			settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding31);
			settingsButton3.Tapped += root.optionBtn_Tapped;
			return settingsButton3;
		};
		verticalStackLayout2.SetValue(BindableLayout.ItemTemplateProperty, dataTemplate);
		verticalStackLayout4.Children.Add(verticalStackLayout2);
		staticResourceExtension16.Key = "InputValueTypeToTrue";
		bindingExtension17.Converter = communityToolkitValueConverter;
		bindingExtension17.Path = "ValueType";
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider27.Add(typeFromHandle27, new XamlTypeResolver(xmlNamespaceResolver17, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)bindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider27);
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, binding25);
		staticResourceExtension17.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = verticalStackLayout3;
		array12[1] = verticalStackLayout4;
		array12[2] = scrollView;
		array12[3] = grid;
		array12[4] = universalCodingPageV;
		object obj21;
		xamlServiceProvider28.Add(typeFromHandle28, obj21 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(110, 119)));
		object obj22 = staticResourceExtension31.ProvideValue(xamlServiceProvider28);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		translateExtension9.Text = "coding_TypeNewValue";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding26);
		bindingExtension18.Mode = BindingMode.OneWay;
		bindingExtension18.Path = "CurrentState";
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider29.Add(typeFromHandle29, new XamlTypeResolver(xmlNamespaceResolver18, typeof(UniversalCodingPageV2).Assembly));
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)bindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider29);
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, binding27);
		verticalStackLayout3.Children.Add(settingsLongTextEntry);
		translateExtension10.Text = "coding_Apply";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding28);
		settingsButton2.Tapped += universalCodingPageV.btnSaveNewValue_Tapped;
		verticalStackLayout3.Children.Add(settingsButton2);
		verticalStackLayout4.Children.Add(verticalStackLayout3);
		label8.SetValue(BindableObject.BindingContextProperty, current);
		label8.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension18.Key = "VagCodingPlatformToTrueConverter";
		bindingExtension19.Converter = vagCodingPlatformToTrueConverter;
		bindingExtension19.Path = "CodingLastPlatformSelected";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.CodingLastPlatformSelected, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CodingLastPlatformSelected = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CodingLastPlatformSelected")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding = bindingExtension19.TypedBinding;
		label8.SetBinding(VisualElement.IsVisibleProperty, typedBinding);
		staticResourceExtension19.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 5];
		array13[0] = label8;
		array13[1] = verticalStackLayout4;
		array13[2] = scrollView;
		array13[3] = grid;
		array13[4] = universalCodingPageV;
		object obj23;
		xamlServiceProvider30.Add(typeFromHandle30, obj23 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(126, 21)));
		object obj24 = staticResourceExtension32.ProvideValue(xamlServiceProvider30);
		label8.SetValue(VisualElement.StyleProperty, (obj24 == null || !typeof(BindingBase).IsAssignableFrom(obj24.GetType())) ? obj24 : obj24);
		translateExtension11.Text = "coding_VagOpenHoodWarning";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		label8.SetBinding(Label.TextProperty, binding29);
		verticalStackLayout4.Children.Add(label8);
		staticResourceExtension20.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 5];
		array14[0] = label9;
		array14[1] = verticalStackLayout4;
		array14[2] = scrollView;
		array14[3] = grid;
		array14[4] = universalCodingPageV;
		object obj25;
		xamlServiceProvider31.Add(typeFromHandle31, obj25 = new SimpleValueTargetProvider(array14, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, universalCodingPageV));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(128, 24)));
		object obj26 = staticResourceExtension33.ProvideValue(xamlServiceProvider31);
		label9.SetValue(VisualElement.StyleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? obj26 : obj26);
		translateExtension12.Text = "coding_UseHistory";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label9.SetBinding(Label.TextProperty, binding30);
		verticalStackLayout4.Children.Add(label9);
		scrollView.Content = verticalStackLayout4;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		universalCodingPageV.SetValue(ContentPage.ContentProperty, grid);
	}
}
