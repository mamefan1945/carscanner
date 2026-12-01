using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ProfilesV2;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.DTC;

[XamlFilePath("DTC\\DTCWizardSetupPage.xaml")]
public class DTCWizardSetupPage : AutoAdjustableContentPage, IQueryAttributable
{
	public enum DTCMode
	{
		Read,
		Clear
	}

	private DTCWizardSetupModes _setupMode = DTCWizardSetupModes.Custom;

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	public DTCMode Mode;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelSelectMode;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid panelMode;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbProfile;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsRadioItem rbAdvanced;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ScrollView panelDTCAdvancedSettings;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Slider sliderSettings;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelVariantDescription;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ScrollView panelProfileWarning;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label labelBrandAndProfile;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnStart;

	public DTCWizardSetupModes SetupMode
	{
		get
		{
			return _setupMode;
		}
		set
		{
			if (value != _setupMode)
			{
				_setupMode = value;
				OnPropertyChanged("SetupMode");
				if (value == DTCWizardSetupModes.Profile)
				{
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
				}
				else
				{
					panelDTCAdvancedSettings.IsVisible = true;
					panelProfileWarning.IsVisible = false;
				}
			}
		}
	}

	public DTCWizardSetupPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardSetupPage.xaml.cs", 13);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnDtcErrors");
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		DTCMode required = NavigationArgumentReader.GetRequired<DTCMode>(query);
		Mode = required;
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardSetupPage.xaml.cs", 63);
			if (loadStarted)
			{
				return;
			}
			loadStarted = true;
			InitializeComponent();
			if (SharedSettings.Current.ShowExperimental)
			{
				sliderSettings.Maximum = 6.0;
			}
			labelBrandAndProfile.BindingContext = SharedSettings.Current;
			string text = SharedSettings.Current.SelectedBrand;
			if (string.IsNullOrEmpty(text))
			{
				text = SharedSettings.Current.BrandAndProfile;
			}
			if (text.Contains("nissan") || text.Contains("renault") || text.Contains("dacia") || text.Contains("samsung") || text.Contains("infinit"))
			{
				sliderSettings.Value = 1.0;
				sliderSettings_ValueChanged(sliderSettings, new ValueChangedEventArgs(1.0, 1.0));
			}
			else
			{
				switch (text)
				{
				case "Kia":
				case "Hyundai":
				case "Genesis":
					sliderSettings.Value = 3.0;
					sliderSettings_ValueChanged(sliderSettings, new ValueChangedEventArgs(3.0, 3.0));
					break;
				default:
					sliderSettings.Value = 1.0;
					sliderSettings_ValueChanged(sliderSettings, new ValueChangedEventArgs(1.0, 1.0));
					break;
				}
			}
			if (Mode == DTCMode.Read)
			{
				Title = Translate.GetString("dtc_btnRead");
				btnStart.Title = Title;
				OBDRequest[] profileSequence = DTCWorker.GetProfileSequence(SharedSettings.Current.DTCReadingSequence, read: true);
				if (profileSequence.Length != 0 && (SharedSettings.Current.DTCReadingModeV2 == DTCModeV2.AddToAuto || SharedSettings.Current.DTCReadingModeV2 == DTCModeV2.Auto))
				{
					SetupMode = DTCWizardSetupModes.Profile;
					panelMode.IsVisible = true;
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
					labelSelectMode.IsVisible = true;
				}
				else if (profileSequence.Length != 0 && SharedSettings.Current.DTCReadingModeV2 == DTCModeV2.ReplaceAuto)
				{
					SetupMode = DTCWizardSetupModes.Profile;
					panelMode.IsVisible = false;
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
					labelSelectMode.IsVisible = false;
				}
				else if (App.OBDReader.IsNissanConsult2Protocol && App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
				{
					SetupMode = DTCWizardSetupModes.Profile;
					panelMode.IsVisible = false;
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
					labelSelectMode.IsVisible = false;
				}
				else
				{
					SetupMode = DTCWizardSetupModes.Custom;
					panelMode.IsVisible = false;
					panelDTCAdvancedSettings.IsVisible = true;
					panelProfileWarning.IsVisible = false;
					labelSelectMode.IsVisible = true;
				}
			}
			else
			{
				OBDRequest[] profileSequence2 = DTCWorker.GetProfileSequence(SharedSettings.Current.DTCClearingSequence, read: false);
				Title = Translate.GetString("dtc_btnClear");
				btnStart.Title = Title;
				if (profileSequence2.Length != 0 && SharedSettings.Current.DTCClearingModeV2 == DTCModeV2.ReplaceAuto)
				{
					panelMode.IsVisible = false;
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
					labelSelectMode.IsVisible = false;
				}
				else if (profileSequence2.Length != 0 && (SharedSettings.Current.DTCClearingModeV2 == DTCModeV2.AddToAuto || SharedSettings.Current.DTCClearingModeV2 == DTCModeV2.Auto))
				{
					panelMode.IsVisible = true;
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
					labelSelectMode.IsVisible = true;
				}
				else if (App.OBDReader.IsNissanConsult2Protocol && App.OBDReader.CurrentELMFormat == ELMFormat.KWP)
				{
					panelMode.IsVisible = false;
					panelDTCAdvancedSettings.IsVisible = false;
					panelProfileWarning.IsVisible = true;
					labelSelectMode.IsVisible = false;
				}
				else
				{
					panelMode.IsVisible = false;
					panelDTCAdvancedSettings.IsVisible = true;
					panelProfileWarning.IsVisible = false;
					labelSelectMode.IsVisible = true;
				}
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void sliderSettings_ValueChanged(object sender, ValueChangedEventArgs e)
	{
		if (!wasLoaded)
		{
			return;
		}
		LifecycleLogger.LogFire("sliderSettings_ValueChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardSetupPage.xaml.cs", 207);
		if (sender is Slider slider)
		{
			int num = (int)Math.Round(e.NewValue);
			slider.Value = num;
			labelTitle.Text = Translate.GetString("dtc_OldStyle_DTCVar" + num + "_Title");
			labelVariantDescription.Text = Translate.GetString("dtc_OldStyle_DTCVar" + num + "_Description");
			switch (num)
			{
			case 0:
			case 1:
			case 3:
				labelTitle.SetAppThemeColor(Label.TextColorProperty, (Color)Application.Current.Resources["LightSuccess"], (Color)Application.Current.Resources["DarkSuccess"]);
				break;
			case 2:
			case 4:
			case 5:
				labelTitle.SetAppThemeColor(Label.TextColorProperty, (Color)Application.Current.Resources["LightWarning"], (Color)Application.Current.Resources["DarkWarning"]);
				break;
			default:
				labelTitle.SetAppThemeColor(Label.TextColorProperty, (Color)Application.Current.Resources["LightError"], (Color)Application.Current.Resources["DarkError"]);
				break;
			}
		}
	}

	private void btnStart_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnStart_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardSetupPage.xaml.cs", 250);
		btnStart.IsEnabled = false;
		if (Mode == DTCMode.Clear)
		{
			StartClear();
		}
		else
		{
			StartRead();
		}
		btnStart.IsEnabled = true;
	}

	private async void StartRead()
	{
		LifecycleLogger.LogFire("StartRead", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardSetupPage.xaml.cs", 267);
		btnStart.IsEnabled = false;
		if (App.OBDSimulator.IsActive)
		{
			DescriptionLoader.ResetCache();
			DescriptionLoader.PreloadDescriptionsForBrand(string.IsNullOrEmpty(SharedSettings.Current.BrandForDTC) ? SharedSettings.Current.SelectedBrand : SharedSettings.Current.BrandForDTC);
			DTCItemV2 dTCItemV = new DTCItemV2(new byte[2] { 22, 147 }, "", "7E8", "03", DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC, "");
			DTCItemV2 dTCItemV2 = new DTCItemV2(new byte[2] { 1, 35 }, "", "7E8", "07", DTCStatusHelper.DTCStatus.uds_bit2_pendingDTC, "");
			DTCItemV2 dTCItemV3 = new DTCItemV2(new byte[2] { 3, 1 }, "", "7E8", "03", DTCStatusHelper.DTCStatus.uds_bit3_confirmedDTC, "");
			DTCItemV2 dTCItemV4 = new DTCItemV2(new byte[3] { 0, 21, 147 }, "7E0", "7E8", "1902FA", DTCStatusHelper.DTCStatus.uds_bit5_testFailedSinceLastClear, "");
			dTCItemV.LoadDescription();
			dTCItemV2.LoadDescription();
			dTCItemV3.LoadDescription();
			dTCItemV4.LoadDescription();
			App.OBDReader.CurrentCarData.DTCs.Clear();
			App.OBDReader.CurrentCarData.DTCs.Enqueue(dTCItemV);
			App.OBDReader.CurrentCarData.DTCs.Enqueue(dTCItemV3);
			App.OBDReader.CurrentCarData.DTCs.Enqueue(dTCItemV2);
			App.OBDReader.CurrentCarData.DTCs.Enqueue(dTCItemV4);
			await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardResultsPage, new DTCWizardResultsPageNavigationArgs(DTCMode.Read, new OBDRequest[0]));
		}
		else
		{
			_ = new OBDRequest[0];
			OBDRequest[] commands;
			if (SetupMode == DTCWizardSetupModes.Profile)
			{
				await (App.OBDReader?.DebugWrite("\n[DTCRead:Auto]\n"));
				commands = ((!App.OBDReader.IsNissanConsult2Protocol || App.OBDReader.CurrentELMFormat != ELMFormat.KWP) ? DTCWorker.GetProfileSequence(SharedSettings.Current.DTCReadingSequence, read: true) : new OBDRequest[1]
				{
					new OBDRequest("A3", false, (PID)null)
				});
			}
			else
			{
				if (((int)sliderSettings.Value == 2 || (int)sliderSettings.Value >= 4) && !(await DisplayAlert(Translate.GetString("dtc_OldStyle_DTCWarningTitle"), Translate.GetString("dtc_OldStyle_DTCWarningText"), "OK", Translate.GetString("common_Cancel"))))
				{
					return;
				}
				await (App.OBDReader?.DebugWrite($"\n[DTCRead:Manual({(int)sliderSettings.Value})]\n"));
				commands = DTCWorker.GetClassicCommands((int)sliderSettings.Value, IsReading: true);
			}
			App.OBDReader.CurrentCarData.DTCs.Clear();
			await App.OBDReader.ClearRequestQueue();
			OBDRequest[] array = commands;
			foreach (OBDRequest oBDRequest in array)
			{
				if (oBDRequest.Command != null && !oBDRequest.Command.StartsWith("AT"))
				{
					oBDRequest.ResponseReceived += DTCWorker.Request_ResponseReceivedCheckForNR78;
				}
			}
			await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardResultsPage, new DTCWizardResultsPageNavigationArgs(DTCMode.Read, commands));
		}
		btnStart.IsEnabled = true;
	}

	private async void StartClear()
	{
		LifecycleLogger.LogFire("StartClear", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DTC\\DTCWizardSetupPage.xaml.cs", 342);
		if (!(await DisplayAlert(Translate.GetString("common_WARNING"), Translate.GetString("dtc_OldStyle_CleanCodes_Text"), "OK", Translate.GetString("common_Cancel"))))
		{
			return;
		}
		if (App.OBDSimulator.IsActive)
		{
			await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardResultsPage, new DTCWizardResultsPageNavigationArgs(DTCMode.Clear, new OBDRequest[0]));
		}
		else
		{
			if (((int)sliderSettings.Value == 2 || (int)sliderSettings.Value >= 4) && !(await DisplayAlert(Translate.GetString("common_WARNING"), Translate.GetString("dtc_OldStyle_DTCWarningText"), "OK", Translate.GetString("common_Cancel"))))
			{
				return;
			}
			_ = new OBDRequest[0];
			OBDRequest[] commands;
			if (SetupMode == DTCWizardSetupModes.Profile)
			{
				commands = ((!App.OBDReader.IsNissanConsult2Protocol || App.OBDReader.CurrentELMFormat != ELMFormat.KWP) ? DTCWorker.GetProfileSequence(SharedSettings.Current.DTCClearingSequence, read: false) : new string[6] { "14", "14FF00", "14FFFF", "14FFFFFF", "140000", "1400FF00" }.Select((string cmd) => new OBDRequest(cmd, false, (PID)null)
				{
					DoNotDecode = true
				}).ToArray());
				await (App.OBDReader?.DebugWrite("\n[DTCCLear:Auto]\n"));
			}
			else
			{
				commands = DTCWorker.GetClassicCommands((int)sliderSettings.Value, IsReading: false);
				await (App.OBDReader?.DebugWrite($"\n[DTCCLear:Manual({(int)sliderSettings.Value})]\n"));
			}
			await App.OBDReader.ClearRequestQueue();
			await AppNavigation.GoToAsync(AppRoutes.DTC.DTCWizardResultsPage, new DTCWizardResultsPageNavigationArgs(DTCMode.Clear, commands));
		}
	}

	private void rbProfile_Tapped(object sender, EventArgs e)
	{
	}

	private void rbAdvanced_Tapped(object sender, EventArgs e)
	{
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("labelSelectMode")]
	[MemberNotNull("panelMode")]
	[MemberNotNull("rbProfile")]
	[MemberNotNull("rbAdvanced")]
	[MemberNotNull("panelDTCAdvancedSettings")]
	[MemberNotNull("labelTitle")]
	[MemberNotNull("sliderSettings")]
	[MemberNotNull("labelVariantDescription")]
	[MemberNotNull("panelProfileWarning")]
	[MemberNotNull("labelBrandAndProfile")]
	[MemberNotNull("btnStart")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		DTCWizardSetupModes dTCWizardSetupModes = DTCWizardSetupModes.Profile;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		DTCWizardSetupModes dTCWizardSetupModes2 = DTCWizardSetupModes.Custom;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		Grid grid = new Grid();
		Label label2 = new Label();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		Slider slider = new Slider();
		Label label3 = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SharedSettings current2 = SharedSettings.Current;
		TranslateExtension translateExtension6 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label4 = new Label();
		SharedSettings current3 = SharedSettings.Current;
		BindingExtension bindingExtension5 = new BindingExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SharedSettings current4 = SharedSettings.Current;
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SharedSettings current5 = SharedSettings.Current;
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		ScrollView scrollView2 = new ScrollView();
		TranslateExtension translateExtension11 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid2 = new Grid();
		DTCWizardSetupPage dTCWizardSetupPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dTCWizardSetupPage = this) ?? new NameScope());
		NameScope.SetNameScope(dTCWizardSetupPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dTCWizardSetupPage);
		if (dTCWizardSetupPage.StyleId == null)
		{
			dTCWizardSetupPage.StyleId = "page";
		}
		grid2.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelSelectMode", (object)label);
		if (label.StyleId == null)
		{
			label.StyleId = "labelSelectMode";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelMode", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "panelMode";
		}
		settingsRadioItem.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbProfile", (object)settingsRadioItem);
		if (settingsRadioItem.StyleId == null)
		{
			settingsRadioItem.StyleId = "rbProfile";
		}
		settingsRadioItem2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rbAdvanced", (object)settingsRadioItem2);
		if (settingsRadioItem2.StyleId == null)
		{
			settingsRadioItem2.StyleId = "rbAdvanced";
		}
		scrollView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelDTCAdvancedSettings", (object)scrollView);
		if (scrollView.StyleId == null)
		{
			scrollView.StyleId = "panelDTCAdvancedSettings";
		}
		verticalStackLayout.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelTitle", (object)label2);
		if (label2.StyleId == null)
		{
			label2.StyleId = "labelTitle";
		}
		slider.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("sliderSettings", (object)slider);
		if (slider.StyleId == null)
		{
			slider.StyleId = "sliderSettings";
		}
		label3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelVariantDescription", (object)label3);
		if (label3.StyleId == null)
		{
			label3.StyleId = "labelVariantDescription";
		}
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		scrollView2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelProfileWarning", (object)scrollView2);
		if (scrollView2.StyleId == null)
		{
			scrollView2.StyleId = "panelProfileWarning";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelBrandAndProfile", (object)label5);
		if (label5.StyleId == null)
		{
			label5.StyleId = "labelBrandAndProfile";
		}
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnStart", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnStart";
		}
		page = dTCWizardSetupPage;
		labelSelectMode = label;
		panelMode = grid;
		rbProfile = settingsRadioItem;
		rbAdvanced = settingsRadioItem2;
		panelDTCAdvancedSettings = scrollView;
		labelTitle = label2;
		sliderSettings = slider;
		labelVariantDescription = label3;
		panelProfileWarning = scrollView2;
		labelBrandAndProfile = label5;
		btnStart = settingsButton;
		dTCWizardSetupPage.SetValue(Page.TitleProperty, "DTCWizardSetupPage");
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid2;
		array[1] = dTCWizardSetupPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 11)));
		object obj2 = staticResourceExtension12.ProvideValue(xamlServiceProvider);
		grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension.Text = "dtc_OldStyle_DTCSettingsTitle";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		grid2.Children.Add(label);
		grid.SetValue(Grid.RowProperty, 1);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = grid;
		array2[1] = grid2;
		array2[2] = dTCWizardSetupPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, BindableObject.BindingContextProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		object obj4 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		grid.SetValue(BindableObject.BindingContextProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		translateExtension2.Text = "dtc_OldStyle_Automatic";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsRadioItem.SetValue(Grid.ColumnProperty, 0);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "SetupMode";
		bindingExtension.TypedBinding = new TypedBinding<DTCWizardSetupPage, DTCWizardSetupModes>((DTCWizardSetupPage P_0) => (P_0 != null) ? (P_0.SetupMode, true) : default((DTCWizardSetupModes, bool)), (DTCWizardSetupPage P_0, DTCWizardSetupModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SetupMode = P_1;
			}
		}, new Tuple<Func<DTCWizardSetupPage, object>, string>[1]
		{
			new Tuple<Func<DTCWizardSetupPage, object>, string>((DTCWizardSetupPage P_0) => P_0, "SetupMode")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, dTCWizardSetupModes);
		grid.Children.Add(settingsRadioItem);
		translateExtension3.Text = "dtc_OldStyle_Advanced";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsRadioItem2.SetValue(Grid.ColumnProperty, 1);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "SetupMode";
		bindingExtension2.TypedBinding = new TypedBinding<DTCWizardSetupPage, DTCWizardSetupModes>((DTCWizardSetupPage P_0) => (P_0 != null) ? (P_0.SetupMode, true) : default((DTCWizardSetupModes, bool)), (DTCWizardSetupPage P_0, DTCWizardSetupModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SetupMode = P_1;
			}
		}, new Tuple<Func<DTCWizardSetupPage, object>, string>[1]
		{
			new Tuple<Func<DTCWizardSetupPage, object>, string>((DTCWizardSetupPage P_0) => P_0, "SetupMode")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, dTCWizardSetupModes2);
		grid.Children.Add(settingsRadioItem2);
		grid2.Children.Add(grid);
		scrollView.SetValue(Grid.RowProperty, 2);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		label2.SetValue(Label.TextProperty, "Select read/clean variant");
		verticalStackLayout.Children.Add(label2);
		slider.SetValue(View.MarginProperty, new Thickness(20.0, 0.0));
		slider.SetValue(VisualElement.BackgroundProperty, Brush.Transparent);
		slider.SetValue(VisualElement.BackgroundColorProperty, Colors.LightGray);
		slider.SetValue(Slider.MaximumProperty, 4.0);
		slider.SetValue(Slider.MinimumProperty, 0.0);
		staticResourceExtension2.Key = "DefaultSliderStyle";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "DefaultSliderStyle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = slider;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid2;
		array3[4] = dTCWizardSetupPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 21)));
		object obj6 = staticResourceExtension13.ProvideValue(xamlServiceProvider3);
		slider.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		slider.ValueChanged += dTCWizardSetupPage.sliderSettings_ValueChanged;
		slider.SetValue(Slider.ValueProperty, 1.0);
		verticalStackLayout.Children.Add(slider);
		verticalStackLayout.Children.Add(label3);
		translateExtension4.Text = "dtc_ShowArchiveDTC";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsCheckBox.SetValue(BindableObject.BindingContextProperty, current);
		bindingExtension3.Mode = BindingMode.TwoWay;
		staticResourceExtension3.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = bindingExtension3;
		array4[1] = settingsCheckBox;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = grid2;
		array4[5] = dTCWizardSetupPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(67, 21)));
		object converter = staticResourceExtension14.ProvideValue(xamlServiceProvider4);
		bindingExtension3.Converter = (IValueConverter)converter;
		bindingExtension3.Path = "HideArchiveDTC";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideArchiveDTC, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideArchiveDTC = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideArchiveDTC")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension5.Text = "dtc_ShowDTCWithUncomplitedTests";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsCheckBox2.SetValue(BindableObject.BindingContextProperty, current2);
		translateExtension6.Text = "dtc_ShowDTCWithUncomplitedTestsDescription";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.DescriptionProperty, binding6);
		staticResourceExtension4.Key = "DarkError";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension;
		array5[1] = settingsCheckBox2;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = grid2;
		array5[5] = dTCWizardSetupPage;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle5, obj8 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 21)));
		object dark = staticResourceExtension15.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension5.Key = "LightError";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 6];
		array6[0] = appThemeBindingExtension;
		array6[1] = settingsCheckBox2;
		array6[2] = verticalStackLayout;
		array6[3] = scrollView;
		array6[4] = grid2;
		array6[5] = dTCWizardSetupPage;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 21)));
		object light = staticResourceExtension16.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsCheckBox2, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(73, 21)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
		settingsCheckBox2.SetBinding(SettingsItemBase.DescriptionColorProperty, binding7);
		settingsCheckBox2.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension4.Mode = BindingMode.TwoWay;
		staticResourceExtension6.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 6];
		array7[0] = bindingExtension4;
		array7[1] = settingsCheckBox2;
		array7[2] = verticalStackLayout;
		array7[3] = scrollView;
		array7[4] = grid2;
		array7[5] = dTCWizardSetupPage;
		object obj10;
		xamlServiceProvider8.Add(typeFromHandle7, obj10 = new SimpleValueTargetProvider(array7, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 21)));
		object converter2 = staticResourceExtension17.ProvideValue(xamlServiceProvider8);
		bindingExtension4.Converter = (IValueConverter)converter2;
		bindingExtension4.Path = "HideDTCWithUncomplitedTests";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideDTCWithUncomplitedTests, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideDTCWithUncomplitedTests = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideDTCWithUncomplitedTests")
		});
		bindingExtension4.TypedBinding.Mode = bindingExtension4.Mode;
		bindingExtension4.TypedBinding.Converter = bindingExtension4.Converter;
		bindingExtension4.TypedBinding.ConverterParameter = bindingExtension4.ConverterParameter;
		bindingExtension4.TypedBinding.StringFormat = bindingExtension4.StringFormat;
		bindingExtension4.TypedBinding.Source = bindingExtension4.Source;
		bindingExtension4.TypedBinding.UpdateSourceEventName = bindingExtension4.UpdateSourceEventName;
		bindingExtension4.TypedBinding.FallbackValue = bindingExtension4.FallbackValue;
		bindingExtension4.TypedBinding.TargetNullValue = bindingExtension4.TargetNullValue;
		BindingBase typedBinding4 = bindingExtension4.TypedBinding;
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		scrollView.Content = verticalStackLayout;
		grid2.Children.Add(scrollView);
		scrollView2.SetValue(Grid.RowProperty, 2);
		scrollView2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		scrollView2.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		translateExtension7.Text = "dtc_OldStyle_ConfirmSelectedProfile";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout2.Children.Add(label4);
		label5.SetValue(BindableObject.BindingContextProperty, current3);
		label5.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		label5.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label5.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		bindingExtension5.Mode = BindingMode.OneWay;
		bindingExtension5.Path = "BrandAndProfile";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.BrandAndProfile, true) : default((string, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BrandAndProfile")
		});
		bindingExtension5.TypedBinding.Mode = bindingExtension5.Mode;
		bindingExtension5.TypedBinding.Converter = bindingExtension5.Converter;
		bindingExtension5.TypedBinding.ConverterParameter = bindingExtension5.ConverterParameter;
		bindingExtension5.TypedBinding.StringFormat = bindingExtension5.StringFormat;
		bindingExtension5.TypedBinding.Source = bindingExtension5.Source;
		bindingExtension5.TypedBinding.UpdateSourceEventName = bindingExtension5.UpdateSourceEventName;
		bindingExtension5.TypedBinding.FallbackValue = bindingExtension5.FallbackValue;
		bindingExtension5.TypedBinding.TargetNullValue = bindingExtension5.TargetNullValue;
		BindingBase typedBinding5 = bindingExtension5.TypedBinding;
		label5.SetBinding(Label.TextProperty, typedBinding5);
		verticalStackLayout2.Children.Add(label5);
		translateExtension8.Text = "dtc_ShowArchiveDTC";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsCheckBox3.SetValue(BindableObject.BindingContextProperty, current4);
		bindingExtension6.Mode = BindingMode.TwoWay;
		staticResourceExtension7.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = bindingExtension6;
		array8[1] = settingsCheckBox3;
		array8[2] = verticalStackLayout2;
		array8[3] = scrollView2;
		array8[4] = grid2;
		array8[5] = dTCWizardSetupPage;
		object obj11;
		xamlServiceProvider9.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array8, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(98, 21)));
		object converter3 = staticResourceExtension18.ProvideValue(xamlServiceProvider9);
		bindingExtension6.Converter = (IValueConverter)converter3;
		bindingExtension6.Path = "HideArchiveDTC";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideArchiveDTC, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideArchiveDTC = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideArchiveDTC")
		});
		bindingExtension6.TypedBinding.Mode = bindingExtension6.Mode;
		bindingExtension6.TypedBinding.Converter = bindingExtension6.Converter;
		bindingExtension6.TypedBinding.ConverterParameter = bindingExtension6.ConverterParameter;
		bindingExtension6.TypedBinding.StringFormat = bindingExtension6.StringFormat;
		bindingExtension6.TypedBinding.Source = bindingExtension6.Source;
		bindingExtension6.TypedBinding.UpdateSourceEventName = bindingExtension6.UpdateSourceEventName;
		bindingExtension6.TypedBinding.FallbackValue = bindingExtension6.FallbackValue;
		bindingExtension6.TypedBinding.TargetNullValue = bindingExtension6.TargetNullValue;
		BindingBase typedBinding6 = bindingExtension6.TypedBinding;
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding6);
		verticalStackLayout2.Children.Add(settingsCheckBox3);
		translateExtension9.Text = "dtc_ShowDTCWithUncomplitedTests";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsCheckBox4.SetValue(BindableObject.BindingContextProperty, current5);
		translateExtension10.Text = "dtc_ShowDTCWithUncomplitedTestsDescription";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.DescriptionProperty, binding11);
		staticResourceExtension8.Key = "DarkError";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = appThemeBindingExtension2;
		array9[1] = settingsCheckBox4;
		array9[2] = verticalStackLayout2;
		array9[3] = scrollView2;
		array9[4] = grid2;
		array9[5] = dTCWizardSetupPage;
		object obj12;
		xamlServiceProvider10.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 21)));
		object dark2 = staticResourceExtension19.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension9.Key = "LightError";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 6];
		array10[0] = appThemeBindingExtension2;
		array10[1] = settingsCheckBox4;
		array10[2] = verticalStackLayout2;
		array10[3] = scrollView2;
		array10[4] = grid2;
		array10[5] = dTCWizardSetupPage;
		object obj13;
		xamlServiceProvider11.Add(typeFromHandle10, obj13 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 21)));
		object light2 = staticResourceExtension20.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsCheckBox4, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 21)));
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider12);
		settingsCheckBox4.SetBinding(SettingsItemBase.DescriptionColorProperty, binding12);
		settingsCheckBox4.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension7.Mode = BindingMode.TwoWay;
		staticResourceExtension10.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 6];
		array11[0] = bindingExtension7;
		array11[1] = settingsCheckBox4;
		array11[2] = verticalStackLayout2;
		array11[3] = scrollView2;
		array11[4] = grid2;
		array11[5] = dTCWizardSetupPage;
		object obj14;
		xamlServiceProvider13.Add(typeFromHandle11, obj14 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(107, 21)));
		object converter4 = staticResourceExtension21.ProvideValue(xamlServiceProvider13);
		bindingExtension7.Converter = (IValueConverter)converter4;
		bindingExtension7.Path = "HideDTCWithUncomplitedTests";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.HideDTCWithUncomplitedTests, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.HideDTCWithUncomplitedTests = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "HideDTCWithUncomplitedTests")
		});
		bindingExtension7.TypedBinding.Mode = bindingExtension7.Mode;
		bindingExtension7.TypedBinding.Converter = bindingExtension7.Converter;
		bindingExtension7.TypedBinding.ConverterParameter = bindingExtension7.ConverterParameter;
		bindingExtension7.TypedBinding.StringFormat = bindingExtension7.StringFormat;
		bindingExtension7.TypedBinding.Source = bindingExtension7.Source;
		bindingExtension7.TypedBinding.UpdateSourceEventName = bindingExtension7.UpdateSourceEventName;
		bindingExtension7.TypedBinding.FallbackValue = bindingExtension7.FallbackValue;
		bindingExtension7.TypedBinding.TargetNullValue = bindingExtension7.TargetNullValue;
		BindingBase typedBinding7 = bindingExtension7.TypedBinding;
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding7);
		verticalStackLayout2.Children.Add(settingsCheckBox4);
		scrollView2.Content = verticalStackLayout2;
		grid2.Children.Add(scrollView2);
		translateExtension11.Text = "dtc_OldStyle_btnStart";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding13);
		settingsButton.SetValue(Grid.RowProperty, 3);
		staticResourceExtension11.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 3];
		array12[0] = settingsButton;
		array12[1] = grid2;
		array12[2] = dTCWizardSetupPage;
		object obj15;
		xamlServiceProvider14.Add(typeFromHandle12, obj15 = new SimpleValueTargetProvider(array12, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dTCWizardSetupPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 13)));
		object obj16 = staticResourceExtension22.ProvideValue(xamlServiceProvider14);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		settingsButton.Tapped += dTCWizardSetupPage.btnStart_Clicked;
		grid2.Children.Add(settingsButton);
		dTCWizardSetupPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
