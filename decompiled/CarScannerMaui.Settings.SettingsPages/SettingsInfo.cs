using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.Garage;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using CarScannerMaui.ProfilesV2;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsInfo.xaml")]
public class SettingsInfo : ContentPage
{
	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel labelBuild;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel profilesDBVersion;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCarScannerInfo;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton adsSettingsButton;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btniOSTermsOfUse;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDataDeletion;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPrivacyPolicy;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOldGarageMigration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDriveCycleStatisticsMigration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelCopyright;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelPublisher;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public SettingsInfo()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 14);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Info");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			wasLoaded = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 33);
			InitializeComponent();
			int num = 2026;
			try
			{
				num = DateTime.Now.Year;
			}
			catch (Exception)
			{
			}
			if (num < 2026)
			{
				num = 2026;
			}
			labelCopyright.Text = "Copyright (c) 0vZ 2016-" + num.ToString("0000");
			if (PlatformHelper.AppMarket == Markets.GooglePlay)
			{
				labelPublisher.IsVisible = true;
			}
			if (PlatformHelper.AppMarket == Markets.GooglePlay || PlatformHelper.AppMarket == Markets.AppStore)
			{
				if (SharedSettings.Current.AdsProductPurchased)
				{
					adsSettingsButton.IsVisible = false;
				}
				else
				{
					adsSettingsButton.IsVisible = true;
				}
			}
			if (PlatformHelper.AppMarket == Markets.GooglePlay)
			{
				btnDataDeletion.IsVisible = true;
			}
			Title = App.AppTitle;
			profilesDBVersion.Value = ProfileV2Model.GetCurrentVersion();
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				btnCarScannerInfo.Title = "Ru.CarScanner.Info";
			}
			switch (PlatformHelper.AppMarket)
			{
			case Markets.HMS:
				labelBuild.Description = "/HMS";
				break;
			case Markets.RUS:
				labelBuild.Description = "/RUS";
				break;
			case Markets.GooglePlay:
				labelBuild.Description = "/GP";
				break;
			case Markets.Rustore:
				labelBuild.Description = "/RuStore";
				break;
			case Markets.AppStore:
				labelBuild.Description = "/iOS";
				break;
			}
			try
			{
				string[] array = FileSystemHelper.FindLocalFiles("*.v1bak");
				if (array != null && array.Length != 0)
				{
					btnDriveCycleStatisticsMigration.IsVisible = true;
				}
			}
			catch (Exception)
			{
			}
			try
			{
				string[] array2 = FileSystemHelper.FindLocalFiles("garage.json.v1bak");
				if (array2 != null && array2.Length != 0)
				{
					btnOldGarageMigration.IsVisible = true;
				}
			}
			catch (Exception)
			{
			}
		}
		base.OnNavigatedTo(args);
	}

	private async void btnCarScannerInfo_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCarScannerInfo_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 115);
		try
		{
			if (PlatformHelper.AppMarket == Markets.RUS || PlatformHelper.AppMarket == Markets.Rustore)
			{
				await Launcher.OpenAsync("https://www.carscanner.info/ru/");
			}
			else
			{
				await Launcher.OpenAsync("https://www.carscanner.info/");
			}
		}
		catch
		{
		}
	}

	private void adsSettingsButton_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("adsSettingsButton_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 132);
		if (OperatingSystem.IsAndroid())
		{
			PlatformHelper.CommonService?.DisplayUMPConsentRequest();
		}
		if (OperatingSystem.IsIOS())
		{
			if (OperatingSystem.IsIOSVersionAtLeast(14))
			{
				PlatformHelper.CommonService.OpenPermissionsSettings();
			}
			PlatformHelper.CommonService?.DisplayUMPConsentRequest();
		}
	}

	private async void btniOSTermsOfUse_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btniOSTermsOfUse_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 149);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/ios-tos/");
		}
		catch
		{
		}
	}

	private async void btnDataDeletion_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDataDeletion_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 159);
		if (await DisplayAlert(Translate.GetString("settingsInfo_dataDeletionTitle"), (PlatformHelper.AppMarket == Markets.GooglePlay) ? Translate.GetString("settingsInfo_dataDeletionText") : Translate.GetString("settingsInfo_gplay_dataDeletionText"), "OK", Translate.GetString("common_Cancel")))
		{
			RecursiveDelete(FileSystemHelper.LocalStoragePath);
			RecursiveDelete(FileSystemHelper.LocalCachePath);
			if (OperatingSystem.IsAndroid())
			{
				PlatformHelper.CommonService.QuitApp();
			}
			if (OperatingSystem.IsIOS())
			{
				throw new UserRefusedEULAException("app restart");
			}
		}
	}

	private static void RecursiveDelete(string baseDir)
	{
		if (!Directory.Exists(baseDir))
		{
			return;
		}
		string[] directories = Directory.GetDirectories(baseDir);
		for (int num = 0; num < directories.Length; num++)
		{
			RecursiveDelete(directories[num]);
		}
		try
		{
			Directory.Delete(baseDir, recursive: true);
		}
		catch (Exception)
		{
		}
	}

	private async void btnPrivacyPolicy_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPrivacyPolicy_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInfo.xaml.cs", 202);
		try
		{
			await Launcher.OpenAsync("https://www.carscanner.info/privacy-policy/");
		}
		catch
		{
		}
	}

	private async void btnDriveCycleStatisticsMigration_Tapped(object sender, EventArgs e)
	{
		await DriveCycleV1ToV2Converter.ForceConvertFromV1Backup();
		await DisplayAlert(Translate.GetString("coding_OperationFinished"), "", "OK");
	}

	private void ImageTapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (SharedSettings.Current.ShowExperimental)
		{
			SharedSettings.LogoTaps++;
		}
	}

	private async void btnOldGarageMigration_Tapped(object sender, EventArgs e)
	{
		if (await DisplayAlert(Translate.GetString("settingsInfo_OldGarageMigrationQuestionTitle"), Translate.GetString("settingsInfo_OldGarageMigrationQuestionText"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
		{
			btnOldGarageMigration.IsEnabled = false;
			activityFrame.IsVisible = true;
			await GarageModel.ConvertFromJsonBackupToDB();
			await DriveCycleV1ToV2Converter.ForceConvertFromV1Backup();
			await DisplayAlert(Translate.GetString("coding_OperationFinished"), "", "OK");
			btnOldGarageMigration.IsEnabled = true;
			activityFrame.IsVisible = false;
			try
			{
				await AppNavigation.GoToRootAsync();
			}
			catch (Exception)
			{
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("labelBuild")]
	[MemberNotNull("profilesDBVersion")]
	[MemberNotNull("btnCarScannerInfo")]
	[MemberNotNull("adsSettingsButton")]
	[MemberNotNull("btniOSTermsOfUse")]
	[MemberNotNull("btnDataDeletion")]
	[MemberNotNull("btnPrivacyPolicy")]
	[MemberNotNull("btnOldGarageMigration")]
	[MemberNotNull("btnDriveCycleStatisticsMigration")]
	[MemberNotNull("labelCopyright")]
	[MemberNotNull("labelPublisher")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
		Image image = new Image();
		TranslateExtension translateExtension2 = new TranslateExtension();
		string version = App.Version;
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension3 = new TranslateExtension();
		string build = App.Build;
		SettingsLabel settingsLabel2 = new SettingsLabel();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsLabel settingsLabel3 = new SettingsLabel();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		TranslateExtension translateExtension6 = new TranslateExtension();
		On obj = new On();
		On obj2 = new On();
		OnPlatform<bool> onPlatform = new OnPlatform<bool>();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsButton settingsButton6 = new SettingsButton();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsButton settingsButton7 = new SettingsButton();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		Label label2 = new Label();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		SettingsInfo settingsInfo;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsInfo = this) ?? new NameScope());
		NameScope.SetNameScope(settingsInfo, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsInfo);
		if (settingsInfo.StyleId == null)
		{
			settingsInfo.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		image.transientNamescope = nameScope;
		tapGestureRecognizer.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		settingsLabel2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelBuild", (object)settingsLabel2);
		if (settingsLabel2.StyleId == null)
		{
			settingsLabel2.StyleId = "labelBuild";
		}
		settingsLabel3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("profilesDBVersion", (object)settingsLabel3);
		if (settingsLabel3.StyleId == null)
		{
			settingsLabel3.StyleId = "profilesDBVersion";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCarScannerInfo", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnCarScannerInfo";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("adsSettingsButton", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "adsSettingsButton";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btniOSTermsOfUse", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btniOSTermsOfUse";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDataDeletion", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnDataDeletion";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPrivacyPolicy", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnPrivacyPolicy";
		}
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsButton6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOldGarageMigration", (object)settingsButton6);
		if (settingsButton6.StyleId == null)
		{
			settingsButton6.StyleId = "btnOldGarageMigration";
		}
		settingsButton7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDriveCycleStatisticsMigration", (object)settingsButton7);
		if (settingsButton7.StyleId == null)
		{
			settingsButton7.StyleId = "btnDriveCycleStatisticsMigration";
		}
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelCopyright", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "labelCopyright";
		}
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelPublisher", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "labelPublisher";
		}
		boxView.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = settingsInfo;
		labelBuild = settingsLabel2;
		profilesDBVersion = settingsLabel3;
		btnCarScannerInfo = settingsButton;
		adsSettingsButton = settingsButton2;
		btniOSTermsOfUse = settingsButton3;
		btnDataDeletion = settingsButton4;
		btnPrivacyPolicy = settingsButton5;
		btnOldGarageMigration = settingsButton6;
		btnDriveCycleStatisticsMigration = settingsButton7;
		labelCopyright = label;
		labelPublisher = label2;
		this.activityFrame = activityFrame;
		translateExtension.Text = "settingsRoot_Info";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsInfo.SetBinding(Page.TitleProperty, binding);
		settingsInfo.SetValue(BindableObject.BindingContextProperty, current);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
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
		array[3] = settingsInfo;
		object obj3;
		xamlServiceProvider.Add(typeFromHandle, obj3 = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInfo));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 34)));
		object obj4 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		image.SetValue(View.MarginProperty, new Thickness(40.0));
		image.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		appThemeBindingExtension.Light = "logo200.png";
		appThemeBindingExtension.Dark = "logo200_white.png";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		xamlServiceProvider2.Add(typeof(IProvideValueTarget), new ValueTargetProvider(image, Image.SourceProperty));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(26, 21)));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		image.SetBinding(Image.SourceProperty, binding2);
		tapGestureRecognizer.SetValue(TapGestureRecognizer.NumberOfTapsRequiredProperty, 1);
		tapGestureRecognizer.Tapped += settingsInfo.ImageTapGestureRecognizer_Tapped;
		image.GestureRecognizers.Add(tapGestureRecognizer);
		verticalStackLayout.Children.Add(image);
		translateExtension2.Text = "settingsInfo_Version";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsLabel.SetValue(SettingsLabel.ValueProperty, version);
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension3.Text = "settingsInfo_Build";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsLabel2.SetValue(SettingsLabel.ValueProperty, build);
		verticalStackLayout.Children.Add(settingsLabel2);
		translateExtension4.Text = "settingsInfo_ProfilesDBVersion";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.TitleProperty, binding5);
		verticalStackLayout.Children.Add(settingsLabel3);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "https://carscanner.info");
		settingsButton.Tapped += settingsInfo.btnCarScannerInfo_Tapped;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension5.Text = "settingsInfo_GDPR_ChangeAdsSettings";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsButton2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton2.Tapped += settingsInfo.adsSettingsButton_Tapped;
		verticalStackLayout.Children.Add(settingsButton2);
		translateExtension6.Text = "settingsInfo_TermsOfUse";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsButton3.Tapped += settingsInfo.btniOSTermsOfUse_Tapped;
		obj.Platform = new List<string>(1) { "iOS" };
		obj.Value = "True";
		onPlatform.Platforms.Add(obj);
		obj2.Platform = new List<string>(1) { "Android" };
		obj2.Value = "False";
		onPlatform.Platforms.Add(obj2);
		settingsButton3.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform);
		verticalStackLayout.Children.Add(settingsButton3);
		translateExtension7.Text = "settingsInfo_dataDeletionBtn";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsButton4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton4.Tapped += settingsInfo.btnDataDeletion_Tapped;
		verticalStackLayout.Children.Add(settingsButton4);
		translateExtension8.Text = "settingsInfo_PrivacyPolicy";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton5.Tapped += settingsInfo.btnPrivacyPolicy_Tapped;
		verticalStackLayout.Children.Add(settingsButton5);
		translateExtension9.Text = "settingsInfo_AllowBackgroudUpdates";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension.Path = "AllowProfilesBackgroundUpdate";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AllowProfilesBackgroundUpdate, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AllowProfilesBackgroundUpdate = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AllowProfilesBackgroundUpdate")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension10.Text = "settingsInfo_ShowExperimentalFeatures";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension2.Path = "ShowExperimental";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowExperimental = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding2);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension11.Text = "settingsInfo_OldGarageMigration";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsButton6.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsButton6.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton6.Tapped += settingsInfo.btnOldGarageMigration_Tapped;
		verticalStackLayout.Children.Add(settingsButton6);
		translateExtension12.Text = "settingsInfo_DriveCycleStatisticsMigration";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsButton7.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsButton7.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		settingsButton7.Tapped += settingsInfo.btnDriveCycleStatisticsMigration_Tapped;
		verticalStackLayout.Children.Add(settingsButton7);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		staticResourceExtension2.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = settingsInfo;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle2, obj5 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInfo));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(87, 21)));
		object obj6 = staticResourceExtension7.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		label.SetValue(Label.TextProperty, "Copyright (c) 0vZ 2016-2025");
		verticalStackLayout.Children.Add(label);
		label2.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		label2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension3.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label2;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = settingsInfo;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle3, obj7 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInfo));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 21)));
		object obj8 = staticResourceExtension8.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		label2.SetValue(Label.TextProperty, "Publishing: LLC Car Scanner");
		verticalStackLayout.Children.Add(label2);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 21)));
		object obj9 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? ((object)(bool)obj9) : obj9);
		staticResourceExtension4.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = appThemeBindingExtension2;
		array4[1] = boxView;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = grid;
		array4[5] = settingsInfo;
		object obj10;
		xamlServiceProvider6.Add(typeFromHandle4, obj10 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInfo));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 21)));
		object light = staticResourceExtension9.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Light = light;
		staticResourceExtension5.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension2;
		array5[1] = boxView;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = grid;
		array5[5] = settingsInfo;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle5, obj11 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInfo));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 21)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
		appThemeBindingExtension2.Dark = dark;
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 21)));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
		boxView.SetBinding(BoxView.ColorProperty, binding14);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(activityFrame);
		settingsInfo.SetValue(ContentPage.ContentProperty, grid);
	}
}
