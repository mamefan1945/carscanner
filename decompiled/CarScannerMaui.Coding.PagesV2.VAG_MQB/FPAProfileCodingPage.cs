using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using CarScannerMaui.Coding.DB.MQB;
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

[XamlFilePath("Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml")]
public class FPAProfileCodingPage : ContentPagePlus, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_10
	{
		internal object[] parentValues;

		internal FPAProfileCodingPage root;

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

		internal NameScope _scope188;

		internal NameScope _scope189;

		internal NameScope _scope190;

		internal NameScope _scope191;

		internal NameScope _scope192;

		internal NameScope _scope193;

		internal NameScope _scope194;

		internal NameScope _scope195;

		internal NameScope _scope196;

		internal NameScope _scope197;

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
			NameScope nameScope189 = _scope188;
			NameScope nameScope190 = _scope189;
			NameScope nameScope191 = _scope190;
			NameScope nameScope192 = _scope191;
			NameScope nameScope193 = _scope192;
			NameScope nameScope194 = _scope193;
			NameScope nameScope195 = _scope194;
			NameScope nameScope196 = _scope195;
			NameScope nameScope197 = _scope196;
			NameScope nameScope198 = _scope197;
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsCheckBox, value);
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
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_10).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding);
			bindingExtension2.Mode = BindingMode.TwoWay;
			bindingExtension2.Path = "SaveOnRestart";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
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
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_10).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, binding2);
			return settingsCheckBox;
		}
	}

	private bool first_appearing = true;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsShortTextEntry entryPassword;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelState;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnChooseVersion;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSaveNewValue;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	internal FPACoding Coding { get; private set; }

	public FPAProfileCodingPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml.cs", 14);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml.cs", 21);
		ICodingContainer required = NavigationArgumentReader.GetRequired<ICodingContainer>(query);
		Coding = (FPACoding)required;
		BindingContext = Coding;
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml.cs", 29);
		if (first_appearing)
		{
			first_appearing = false;
			cv.IsEnabled = false;
			activityFrame.IsVisible = true;
			await Coding.UpdateCurrentState("");
			activityFrame.IsVisible = false;
			cv.IsEnabled = true;
		}
	}

	private async void btnChooseVersion_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnChooseVersion_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml.cs", 45);
		IEnumerable<ValueItemWithTranslation> enumerable = from text in (from result in PackageFileReader.GetFilesInDirectory("vag.fpa3Q0907530.")
				orderby result
				select result).ToArray()
			select new ValueItemWithTranslation
			{
				Title = text,
				Value = text
			};
		Action<ValueItemWithTranslation> selectedCallback = (ValueItemWithTranslation selected) =>
		{
			Coding.LoadModel(selected.Value);
		};
		ItemWithValueSelectorPageNavigationArgs argument = new ItemWithValueSelectorPageNavigationArgs("Dataset version", enumerable, enumerable.FirstOrDefault((ValueItemWithTranslation valueItemWithTranslation) => valueItemWithTranslation.Value == Coding.CurrentState), selectedCallback);
		await AppNavigation.GoToAsync(AppRoutes.Coding.ItemWithValueSelectorPage, argument);
	}

	private async void btnSaveNewValue_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSaveNewValue_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml.cs", 61);
		if (!Coding.IsLoaded)
		{
			await DisplayAlert(Coding.CurrentState, "", "OK");
		}
		if (Coding.RequiresPro && !SharedSettings.Current.AdsProductPurchased)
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
		cv.IsEnabled = false;
		Progress<string> progress = new Progress<string>((string text) =>
		{
			MainThreadHelper.InvokeOnMainThread(() =>
			{
				activityFrame.Text = text;
			});
		});
		CodingRequestResult codingRequestResult = await Coding.Execute(entryPassword.Value, "", "", progress);
		if (codingRequestResult != CodingRequestResult.Success)
		{
			await DisplayAlert(Translate.GetString("coding_Error"), MQBAdaptationTemplate.CodingRequestResultToString(codingRequestResult), "OK");
		}
		else
		{
			SharedSettings.Current.CodingsCounter++;
			await DisplayAlert(Coding.Name, Translate.GetString("coding_OperationFinished"), "OK");
		}
		activityFrame.IsVisible = false;
		activityFrame.Text = ActivityFrame.PLEASE_WAIT_TEXT;
		cv.IsEnabled = true;
	}

	private async void btnProfile_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnProfile_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileCodingPage.xaml.cs", 113);
		if (Coding.IsLoaded)
		{
			FPAProfile argument = (FPAProfile)((View)sender).BindingContext;
			await AppNavigation.GoToAsync(AppRoutes.Coding.FPAProfileEditor, argument);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("cv")]
	[MemberNotNull("entryPassword")]
	[MemberNotNull("labelState")]
	[MemberNotNull("btnChooseVersion")]
	[MemberNotNull("btnSaveNewValue")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		EmptyStringToFalseConverter value = new EmptyStringToFalseConverter();
		EmptyStringToTrueConverter value2 = new EmptyStringToTrueConverter();
		VagCodingPlatformToTrueConverter value3 = new VagCodingPlatformToTrueConverter();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Span span = new Span();
		Span span2 = new Span();
		BindingExtension bindingExtension5 = new BindingExtension();
		Span span3 = new Span();
		FormattedString formattedString = new FormattedString();
		Label label3 = new Label();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsShortTextEntry settingsShortTextEntry = new SettingsShortTextEntry();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		TranslateExtension translateExtension4 = new TranslateExtension();
		Span span4 = new Span();
		BindingExtension bindingExtension9 = new BindingExtension();
		Span span5 = new Span();
		FormattedString formattedString2 = new FormattedString();
		Label label4 = new Label();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension5 = new TranslateExtension();
		Label label5 = new Label();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		Span span6 = new Span();
		Span span7 = new Span();
		BindingExtension bindingExtension12 = new BindingExtension();
		Span span8 = new Span();
		FormattedString formattedString3 = new FormattedString();
		Label label6 = new Label();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		BindingExtension bindingExtension14 = new BindingExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsAction settingsAction = new SettingsAction();
		BindingExtension bindingExtension16 = new BindingExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsAction settingsAction2 = new SettingsAction();
		BindingExtension bindingExtension18 = new BindingExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsAction settingsAction3 = new SettingsAction();
		BindingExtension bindingExtension20 = new BindingExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsAction settingsAction4 = new SettingsAction();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsAction settingsAction5 = new SettingsAction();
		BindingExtension bindingExtension24 = new BindingExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsAction settingsAction6 = new SettingsAction();
		BindingExtension bindingExtension26 = new BindingExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsAction settingsAction7 = new SettingsAction();
		BindingExtension bindingExtension28 = new BindingExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		SettingsAction settingsAction8 = new SettingsAction();
		BindingExtension bindingExtension30 = new BindingExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		SettingsAction settingsAction9 = new SettingsAction();
		BindingExtension bindingExtension32 = new BindingExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		SettingsAction settingsAction10 = new SettingsAction();
		BindingExtension bindingExtension34 = new BindingExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		SettingsAction settingsAction11 = new SettingsAction();
		BindingExtension bindingExtension36 = new BindingExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		SettingsAction settingsAction12 = new SettingsAction();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		Label label7 = new Label();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		FPAProfileCodingPage fPAProfileCodingPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(fPAProfileCodingPage = this) ?? new NameScope());
		NameScope.SetNameScope(fPAProfileCodingPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)fPAProfileCodingPage);
		if (fPAProfileCodingPage.StyleId == null)
		{
			fPAProfileCodingPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		verticalStackLayout2.transientNamescope = nameScope;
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
		((INameScope)nameScope).RegisterName("labelState", (object)label6);
		if (label6.StyleId == null)
		{
			label6.StyleId = "labelState";
		}
		formattedString3.transientNamescope = nameScope;
		span6.transientNamescope = nameScope;
		span7.transientNamescope = nameScope;
		span8.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnChooseVersion", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnChooseVersion";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSaveNewValue", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnSaveNewValue";
		}
		settingsAction.transientNamescope = nameScope;
		settingsAction2.transientNamescope = nameScope;
		settingsAction3.transientNamescope = nameScope;
		settingsAction4.transientNamescope = nameScope;
		settingsAction5.transientNamescope = nameScope;
		settingsAction6.transientNamescope = nameScope;
		settingsAction7.transientNamescope = nameScope;
		settingsAction8.transientNamescope = nameScope;
		settingsAction9.transientNamescope = nameScope;
		settingsAction10.transientNamescope = nameScope;
		settingsAction11.transientNamescope = nameScope;
		settingsAction12.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = fPAProfileCodingPage;
		cv = collectionView;
		entryPassword = settingsShortTextEntry;
		labelState = label6;
		btnChooseVersion = settingsButton;
		btnSaveNewValue = settingsButton2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "coding_Coding";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		fPAProfileCodingPage.SetBinding(Page.TitleProperty, binding);
		fPAProfileCodingPage.Loaded += fPAProfileCodingPage.page_Loaded;
		fPAProfileCodingPage.Resources.Add("EmptyStringToFalseConverter", value);
		fPAProfileCodingPage.Resources.Add("EmptyStringToTrueConverter", value2);
		fPAProfileCodingPage.Resources.Add("VagCodingPlatformToTrueConverter", value3);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		collectionView.SetValue(Grid.RowProperty, 0);
		bindingExtension.Path = "Model.Controls";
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
		xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding2);
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout2;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = fPAProfileCodingPage;
		object obj;
		xamlServiceProvider2.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(30, 38)));
		object obj2 = staticResourceExtension13.ProvideValue(xamlServiceProvider2);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout2;
		array2[2] = collectionView;
		array2[3] = grid;
		array2[4] = fPAProfileCodingPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 25)));
		object obj4 = staticResourceExtension14.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension2.Path = "Name";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider4.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver2, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout2.Children.Add(label);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout2;
		array3[2] = collectionView;
		array3[3] = grid;
		array3[4] = fPAProfileCodingPage;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 28)));
		object obj6 = staticResourceExtension15.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension3.Path = "Description";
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
		xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider6);
		label2.SetBinding(Label.TextProperty, binding4);
		verticalStackLayout2.Children.Add(label2);
		staticResourceExtension4.Key = "EmptyStringToFalseConverter";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "EmptyStringToFalseConverter"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = bindingExtension4;
		array4[1] = label3;
		array4[2] = verticalStackLayout2;
		array4[3] = collectionView;
		array4[4] = grid;
		array4[5] = fPAProfileCodingPage;
		object obj7;
		xamlServiceProvider7.Add(typeFromHandle7, obj7 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(36, 28)));
		object converter = staticResourceExtension16.ProvideValue(xamlServiceProvider7);
		bindingExtension4.Converter = (IValueConverter)converter;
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
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider8);
		label3.SetBinding(VisualElement.IsVisibleProperty, binding5);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = label3;
		array5[1] = verticalStackLayout2;
		array5[2] = collectionView;
		array5[3] = grid;
		array5[4] = fPAProfileCodingPage;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle9, obj8 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(36, 123)));
		object obj9 = staticResourceExtension17.ProvideValue(xamlServiceProvider9);
		label3.SetValue(VisualElement.StyleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		translateExtension2.Text = "common_Important";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		span.SetBinding(Span.TextProperty, binding6);
		span.SetValue(Span.TextColorProperty, Colors.Red);
		formattedString.Spans.Add(span);
		span2.SetValue(Span.TextProperty, " ");
		formattedString.Spans.Add(span2);
		bindingExtension5.Path = "InnerDescription";
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider10.Add(typeFromHandle10, new XamlTypeResolver(xmlNamespaceResolver5, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider10);
		span3.SetBinding(Span.TextProperty, binding7);
		formattedString.Spans.Add(span3);
		label3.SetValue(Label.FormattedTextProperty, formattedString);
		verticalStackLayout2.Children.Add(label3);
		bindingExtension6.Path = "PasswordVisible";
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
		xamlServiceProvider11.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver6, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider11);
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, binding8);
		staticResourceExtension6.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = verticalStackLayout;
		array6[1] = verticalStackLayout2;
		array6[2] = collectionView;
		array6[3] = grid;
		array6[4] = fPAProfileCodingPage;
		object obj10;
		xamlServiceProvider12.Add(typeFromHandle12, obj10 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(46, 80)));
		object obj11 = staticResourceExtension18.ProvideValue(xamlServiceProvider12);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		translateExtension3.Text = "coding_Password";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsShortTextEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding9);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "Password";
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider13.Add(typeFromHandle13, new XamlTypeResolver(xmlNamespaceResolver7, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider13);
		settingsShortTextEntry.SetBinding(SettingsShortTextEntry.ValueProperty, binding10);
		verticalStackLayout.Children.Add(settingsShortTextEntry);
		staticResourceExtension7.Key = "EmptyStringToFalseConverter";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "EmptyStringToFalseConverter"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 7];
		array7[0] = bindingExtension8;
		array7[1] = label4;
		array7[2] = verticalStackLayout;
		array7[3] = verticalStackLayout2;
		array7[4] = collectionView;
		array7[5] = grid;
		array7[6] = fPAProfileCodingPage;
		object obj12;
		xamlServiceProvider14.Add(typeFromHandle14, obj12 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 32)));
		object converter2 = staticResourceExtension19.ProvideValue(xamlServiceProvider14);
		bindingExtension8.Converter = (IValueConverter)converter2;
		bindingExtension8.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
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
		xamlServiceProvider15.Add(typeFromHandle15, new XamlTypeResolver(xmlNamespaceResolver8, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider15);
		label4.SetBinding(VisualElement.IsVisibleProperty, binding11);
		staticResourceExtension8.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = label4;
		array8[1] = verticalStackLayout;
		array8[2] = verticalStackLayout2;
		array8[3] = collectionView;
		array8[4] = grid;
		array8[5] = fPAProfileCodingPage;
		object obj13;
		xamlServiceProvider16.Add(typeFromHandle16, obj13 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(51, 123)));
		object obj14 = staticResourceExtension20.ProvideValue(xamlServiceProvider16);
		label4.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		translateExtension4.Text = "coding_PasswordHint";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		span4.SetBinding(Span.TextProperty, binding12);
		formattedString2.Spans.Add(span4);
		bindingExtension9.Path = "PasswordHint";
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider17.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver9, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider17);
		span5.SetBinding(Span.TextProperty, binding13);
		formattedString2.Spans.Add(span5);
		label4.SetValue(Label.FormattedTextProperty, formattedString2);
		verticalStackLayout.Children.Add(label4);
		bindingExtension10.Mode = BindingMode.OneWay;
		staticResourceExtension9.Key = "EmptyStringToTrueConverter";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "EmptyStringToTrueConverter"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 7];
		array9[0] = bindingExtension10;
		array9[1] = label5;
		array9[2] = verticalStackLayout;
		array9[3] = verticalStackLayout2;
		array9[4] = collectionView;
		array9[5] = grid;
		array9[6] = fPAProfileCodingPage;
		object obj15;
		xamlServiceProvider18.Add(typeFromHandle18, obj15 = new SimpleValueTargetProvider(array9, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[8] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(60, 29)));
		object converter3 = staticResourceExtension21.ProvideValue(xamlServiceProvider18);
		bindingExtension10.Converter = (IValueConverter)converter3;
		bindingExtension10.Path = "Password";
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider19.Add(typeFromHandle19, new XamlTypeResolver(xmlNamespaceResolver10, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider19);
		label5.SetBinding(VisualElement.IsVisibleProperty, binding14);
		staticResourceExtension10.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = label5;
		array10[1] = verticalStackLayout;
		array10[2] = verticalStackLayout2;
		array10[3] = collectionView;
		array10[4] = grid;
		array10[5] = fPAProfileCodingPage;
		object obj16;
		xamlServiceProvider20.Add(typeFromHandle20, obj16 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 29)));
		object obj17 = staticResourceExtension22.ProvideValue(xamlServiceProvider20);
		label5.SetValue(VisualElement.StyleProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
		translateExtension5.Text = "coding_PasswordNotRequired";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding15);
		verticalStackLayout.Children.Add(label5);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		bindingExtension11.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider21.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver11, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider21);
		label6.SetBinding(VisualElement.IsVisibleProperty, binding16);
		staticResourceExtension11.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 5];
		array11[0] = label6;
		array11[1] = verticalStackLayout2;
		array11[2] = collectionView;
		array11[3] = grid;
		array11[4] = fPAProfileCodingPage;
		object obj18;
		xamlServiceProvider22.Add(typeFromHandle22, obj18 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 25)));
		object obj19 = staticResourceExtension23.ProvideValue(xamlServiceProvider22);
		label6.SetValue(VisualElement.StyleProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
		span6.SetValue(Span.TextProperty, "Dataset version:");
		formattedString3.Spans.Add(span6);
		span7.SetValue(Span.TextProperty, " ");
		formattedString3.Spans.Add(span7);
		span8.SetValue(Span.FontAttributesProperty, FontAttributes.Bold);
		bindingExtension12.Mode = BindingMode.OneWay;
		bindingExtension12.Path = "CurrentState";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider23.Add(typeFromHandle23, new XamlTypeResolver(xmlNamespaceResolver12, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider23);
		span8.SetBinding(Span.TextProperty, binding17);
		formattedString3.Spans.Add(span8);
		label6.SetValue(Label.FormattedTextProperty, formattedString3);
		verticalStackLayout2.Children.Add(label6);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "Choose other version");
		bindingExtension13.Mode = BindingMode.OneWay;
		bindingExtension13.Path = "HasCurrentState";
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider24.Add(typeFromHandle24, new XamlTypeResolver(xmlNamespaceResolver13, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider24);
		settingsButton.SetBinding(VisualElement.IsVisibleProperty, binding18);
		settingsButton.Tapped += fPAProfileCodingPage.btnChooseVersion_Tapped;
		verticalStackLayout2.Children.Add(settingsButton);
		translateExtension6.Text = "coding_Apply";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding19);
		settingsButton2.Tapped += fPAProfileCodingPage.btnSaveNewValue_Tapped;
		verticalStackLayout2.Children.Add(settingsButton2);
		bindingExtension14.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider25.Add(typeFromHandle25, new XamlTypeResolver(xmlNamespaceResolver14, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)bindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider25);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension15.Path = "Model.Profile1";
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider26.Add(typeFromHandle26, new XamlTypeResolver(xmlNamespaceResolver15, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)bindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider26);
		settingsAction.SetBinding(BindableObject.BindingContextProperty, binding21);
		settingsAction.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction);
		bindingExtension16.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider27.Add(typeFromHandle27, new XamlTypeResolver(xmlNamespaceResolver16, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)bindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider27);
		settingsAction2.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension17.Path = "Model.Profile2";
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider28.Add(typeFromHandle28, new XamlTypeResolver(xmlNamespaceResolver17, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)bindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider28);
		settingsAction2.SetBinding(BindableObject.BindingContextProperty, binding23);
		settingsAction2.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction2);
		bindingExtension18.Path = "IndexAndTitle";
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
		xamlServiceProvider29.Add(typeFromHandle29, new XamlTypeResolver(xmlNamespaceResolver18, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)bindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider29);
		settingsAction3.SetBinding(SettingsItemBase.TitleProperty, binding24);
		bindingExtension19.Path = "Model.Profile3";
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider30.Add(typeFromHandle30, new XamlTypeResolver(xmlNamespaceResolver19, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)bindingExtension19).ProvideValue((IServiceProvider)xamlServiceProvider30);
		settingsAction3.SetBinding(BindableObject.BindingContextProperty, binding25);
		settingsAction3.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction3);
		bindingExtension20.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider31.Add(typeFromHandle31, new XamlTypeResolver(xmlNamespaceResolver20, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)bindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider31);
		settingsAction4.SetBinding(SettingsItemBase.TitleProperty, binding26);
		bindingExtension21.Path = "Model.Profile4";
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider32.Add(typeFromHandle32, new XamlTypeResolver(xmlNamespaceResolver21, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)bindingExtension21).ProvideValue((IServiceProvider)xamlServiceProvider32);
		settingsAction4.SetBinding(BindableObject.BindingContextProperty, binding27);
		settingsAction4.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction4);
		bindingExtension22.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider33.Add(typeFromHandle33, new XamlTypeResolver(xmlNamespaceResolver22, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)bindingExtension22).ProvideValue((IServiceProvider)xamlServiceProvider33);
		settingsAction5.SetBinding(SettingsItemBase.TitleProperty, binding28);
		bindingExtension23.Path = "Model.Profile5";
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider34.Add(typeFromHandle34, new XamlTypeResolver(xmlNamespaceResolver23, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)bindingExtension23).ProvideValue((IServiceProvider)xamlServiceProvider34);
		settingsAction5.SetBinding(BindableObject.BindingContextProperty, binding29);
		settingsAction5.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction5);
		bindingExtension24.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider35.Add(typeFromHandle35, new XamlTypeResolver(xmlNamespaceResolver24, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)bindingExtension24).ProvideValue((IServiceProvider)xamlServiceProvider35);
		settingsAction6.SetBinding(SettingsItemBase.TitleProperty, binding30);
		bindingExtension25.Path = "Model.Profile6";
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider36.Add(typeFromHandle36, new XamlTypeResolver(xmlNamespaceResolver25, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)bindingExtension25).ProvideValue((IServiceProvider)xamlServiceProvider36);
		settingsAction6.SetBinding(BindableObject.BindingContextProperty, binding31);
		settingsAction6.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction6);
		bindingExtension26.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider37.Add(typeFromHandle37, new XamlTypeResolver(xmlNamespaceResolver26, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)bindingExtension26).ProvideValue((IServiceProvider)xamlServiceProvider37);
		settingsAction7.SetBinding(SettingsItemBase.TitleProperty, binding32);
		bindingExtension27.Path = "Model.Profile7";
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider38.Add(typeFromHandle38, new XamlTypeResolver(xmlNamespaceResolver27, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)bindingExtension27).ProvideValue((IServiceProvider)xamlServiceProvider38);
		settingsAction7.SetBinding(BindableObject.BindingContextProperty, binding33);
		settingsAction7.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction7);
		bindingExtension28.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider39.Add(typeFromHandle39, new XamlTypeResolver(xmlNamespaceResolver28, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)bindingExtension28).ProvideValue((IServiceProvider)xamlServiceProvider39);
		settingsAction8.SetBinding(SettingsItemBase.TitleProperty, binding34);
		bindingExtension29.Path = "Model.Profile8";
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider40.Add(typeFromHandle40, new XamlTypeResolver(xmlNamespaceResolver29, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)bindingExtension29).ProvideValue((IServiceProvider)xamlServiceProvider40);
		settingsAction8.SetBinding(BindableObject.BindingContextProperty, binding35);
		settingsAction8.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction8);
		bindingExtension30.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider41.Add(typeFromHandle41, new XamlTypeResolver(xmlNamespaceResolver30, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)bindingExtension30).ProvideValue((IServiceProvider)xamlServiceProvider41);
		settingsAction9.SetBinding(SettingsItemBase.TitleProperty, binding36);
		bindingExtension31.Path = "Model.Profile9";
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider42.Add(typeFromHandle42, new XamlTypeResolver(xmlNamespaceResolver31, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)bindingExtension31).ProvideValue((IServiceProvider)xamlServiceProvider42);
		settingsAction9.SetBinding(BindableObject.BindingContextProperty, binding37);
		settingsAction9.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction9);
		bindingExtension32.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IXamlTypeResolver);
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
		xamlServiceProvider43.Add(typeFromHandle43, new XamlTypeResolver(xmlNamespaceResolver32, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)bindingExtension32).ProvideValue((IServiceProvider)xamlServiceProvider43);
		settingsAction10.SetBinding(SettingsItemBase.TitleProperty, binding38);
		bindingExtension33.Path = "Model.Profile10";
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver33 = new XmlNamespaceResolver();
		xmlNamespaceResolver33.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver33.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver33.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver33.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver33.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver33.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver33.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver33.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver33.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver33.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver33.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider44.Add(typeFromHandle44, new XamlTypeResolver(xmlNamespaceResolver33, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)bindingExtension33).ProvideValue((IServiceProvider)xamlServiceProvider44);
		settingsAction10.SetBinding(BindableObject.BindingContextProperty, binding39);
		settingsAction10.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction10);
		bindingExtension34.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle45 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver34 = new XmlNamespaceResolver();
		xmlNamespaceResolver34.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver34.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver34.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver34.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver34.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver34.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver34.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver34.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver34.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver34.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver34.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider45.Add(typeFromHandle45, new XamlTypeResolver(xmlNamespaceResolver34, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)bindingExtension34).ProvideValue((IServiceProvider)xamlServiceProvider45);
		settingsAction11.SetBinding(SettingsItemBase.TitleProperty, binding40);
		bindingExtension35.Path = "Model.Profile11";
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle46 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver35 = new XmlNamespaceResolver();
		xmlNamespaceResolver35.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver35.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver35.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver35.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver35.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver35.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver35.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver35.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver35.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver35.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver35.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider46.Add(typeFromHandle46, new XamlTypeResolver(xmlNamespaceResolver35, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)bindingExtension35).ProvideValue((IServiceProvider)xamlServiceProvider46);
		settingsAction11.SetBinding(BindableObject.BindingContextProperty, binding41);
		settingsAction11.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction11);
		bindingExtension36.Path = "IndexAndTitle";
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		Type? typeFromHandle47 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver36 = new XmlNamespaceResolver();
		xmlNamespaceResolver36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver36.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver36.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver36.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver36.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver36.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver36.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver36.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver36.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider47.Add(typeFromHandle47, new XamlTypeResolver(xmlNamespaceResolver36, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)bindingExtension36).ProvideValue((IServiceProvider)xamlServiceProvider47);
		settingsAction12.SetBinding(SettingsItemBase.TitleProperty, binding42);
		bindingExtension37.Path = "Model.Profile12";
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		Type? typeFromHandle48 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver37 = new XmlNamespaceResolver();
		xmlNamespaceResolver37.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver37.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver37.Add("coding", "clr-namespace:CarScannerMaui.Coding");
		xmlNamespaceResolver37.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver37.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver37.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver37.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver37.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver37.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver37.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver37.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider48.Add(typeFromHandle48, new XamlTypeResolver(xmlNamespaceResolver37, typeof(FPAProfileCodingPage).Assembly));
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)bindingExtension37).ProvideValue((IServiceProvider)xamlServiceProvider48);
		settingsAction12.SetBinding(BindableObject.BindingContextProperty, binding43);
		settingsAction12.Tapped += fPAProfileCodingPage.btnProfile_Clicked;
		verticalStackLayout2.Children.Add(settingsAction12);
		label7.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension12.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		Type? typeFromHandle49 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 5];
		array12[0] = label7;
		array12[1] = verticalStackLayout2;
		array12[2] = collectionView;
		array12[3] = grid;
		array12[4] = fPAProfileCodingPage;
		object obj20;
		xamlServiceProvider49.Add(typeFromHandle49, obj20 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileCodingPage));
		xamlServiceProvider49.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 25)));
		object obj21 = staticResourceExtension24.ProvideValue(xamlServiceProvider49);
		label7.SetValue(VisualElement.StyleProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? obj21 : obj21);
		label7.SetValue(Label.TextProperty, "Controls:");
		verticalStackLayout2.Children.Add(label7);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout2);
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
		NameScope _scope188 = nameScope;
		NameScope _scope189 = nameScope;
		NameScope _scope190 = nameScope;
		NameScope _scope191 = nameScope;
		NameScope _scope192 = nameScope;
		NameScope _scope193 = nameScope;
		NameScope _scope194 = nameScope;
		NameScope _scope195 = nameScope;
		NameScope _scope196 = nameScope;
		NameScope _scope197 = nameScope;
		object[] array13 = new object[0 + 4];
		array13[0] = dataTemplate;
		array13[1] = collectionView;
		array13[2] = grid;
		array13[3] = fPAProfileCodingPage;
		object[] parentValues = array13;
		FPAProfileCodingPage root = fPAProfileCodingPage;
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
			NameScope nameScope190 = _scope188;
			NameScope nameScope191 = _scope189;
			NameScope nameScope192 = _scope190;
			NameScope nameScope193 = _scope191;
			NameScope nameScope194 = _scope192;
			NameScope nameScope195 = _scope193;
			NameScope nameScope196 = _scope194;
			NameScope nameScope197 = _scope195;
			NameScope nameScope198 = _scope196;
			NameScope nameScope199 = _scope197;
			BindingExtension bindingExtension38 = new BindingExtension();
			BindingExtension bindingExtension39 = new BindingExtension();
			SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
			NameScope value4 = new NameScope();
			NameScope.SetNameScope(settingsCheckBox, value4);
			bindingExtension38.Path = "Title";
			XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
			Type? typeFromHandle50 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver38 = new XmlNamespaceResolver();
			xmlNamespaceResolver38.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver38.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver38.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver38.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver38.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver38.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver38.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver38.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver38.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver38.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver38.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider50.Add(typeFromHandle50, new XamlTypeResolver(xmlNamespaceResolver38, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_10).Assembly));
			BindingBase binding44 = ((IMarkupExtension<BindingBase>)bindingExtension38).ProvideValue((IServiceProvider)xamlServiceProvider50);
			settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding44);
			bindingExtension39.Mode = BindingMode.TwoWay;
			bindingExtension39.Path = "SaveOnRestart";
			XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
			Type? typeFromHandle51 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver39 = new XmlNamespaceResolver();
			xmlNamespaceResolver39.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver39.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver39.Add("coding", "clr-namespace:CarScannerMaui.Coding");
			xmlNamespaceResolver39.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver39.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
			xmlNamespaceResolver39.Add("local", "clr-namespace:CarScannerMaui");
			xmlNamespaceResolver39.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
			xmlNamespaceResolver39.Add("settings", "clr-namespace:CarScannerMaui.Settings");
			xmlNamespaceResolver39.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
			xmlNamespaceResolver39.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
			xmlNamespaceResolver39.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider51.Add(typeFromHandle51, new XamlTypeResolver(xmlNamespaceResolver39, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_10).Assembly));
			BindingBase binding45 = ((IMarkupExtension<BindingBase>)bindingExtension39).ProvideValue((IServiceProvider)xamlServiceProvider51);
			settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, binding45);
			return settingsCheckBox;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		fPAProfileCodingPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
