using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.DriveCyclesV2;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsFuelCalibration.xaml")]
public class SettingsFuelCalibration : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelBeforeCalibrationStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryOdometerStart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnStartCalibration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel labelCalibrationFactor;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panel_ManualCalibrationSet;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryFuelCorrectionManual;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOK_ManualCalibration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnFuelCalibrationManual;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetCalibration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelAfterCalibrationStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryFuelFilled;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsNumericEntry entryOdometerFinish;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnFinishCalibration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnCancelCalibration;

	public SettingsFuelCalibration()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 12);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("SettingsCalibration_tbFuelCalibration");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 33);
			BindingContext = SharedSettings.Current;
			InitializeComponent();
			entryOdometerStart.Description = (SharedSettings.Current.Use_km ? Translate.GetString("SettingsCalibration_tbKm") : Translate.GetString("SettingsCalibration_tbMiles"));
			entryOdometerFinish.Description = entryOdometerStart.Description;
			entryFuelFilled.Description = (SharedSettings.Current.UseLitersForVolume ? Translate.GetString("SettingsCalibration_tbLiters") : Translate.GetString("SettingsCalibration_tbGalons"));
			if (SharedSettings.Current.Use_km)
			{
				entryOdometerFinish.Value = SharedSettings.Current.CalibrationStartOdometer.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				entryOdometerFinish.Value = (SharedSettings.Current.CalibrationStartOdometer / 1.60934).ToString(CultureInfo.InvariantCulture);
			}
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private async void btnStartCalibration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnStartCalibration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 57);
		double num;
		try
		{
			num = (double)(decimal)entryOdometerStart.Value;
			if (num < 1.0)
			{
				throw new Exception("Odometer too low");
			}
		}
		catch (Exception ex)
		{
			_ = ex;
			await DisplayAlert(Translate.GetString("SettingsCalibration_IncorrectOdoTitle"), Translate.GetString("SettingsCalibration_IncorrectOdoText"), "OK");
			return;
		}
		if (!SharedSettings.Current.Use_km)
		{
			num *= 1.609344;
		}
		SharedSettings.Current.CalibrationStartOdometer = num;
		if (SharedSettings.Current.Use_km)
		{
			entryOdometerFinish.Value = SharedSettings.Current.CalibrationStartOdometer.ToString(CultureInfo.InvariantCulture);
		}
		else
		{
			entryOdometerFinish.Value = (SharedSettings.Current.CalibrationStartOdometer / 1.60934).ToString(CultureInfo.InvariantCulture);
		}
		string text = Translate.GetString("SettingsCalibration_CalibrationJustFilledFuelTankFull");
		if (SharedSettings.Current.FuelFlowCorrectionFactor > 1.0 || SharedSettings.Current.FuelFlowCorrectionFactor < 1.0)
		{
			text = text + "\r\n" + Translate.GetString("SettingsCalibration_StartResetCurrent");
		}
		if (await DisplayAlert(Translate.GetString("SettingsCalibration_CalibrationStartQuestion"), text, Translate.GetString("common_Yes"), Translate.GetString("common_No")))
		{
			SharedSettings.Current.CalibrationStartTime = DateTime.Now;
			DriveCycleRecorderV2.Instance.Reset();
			if (!SharedSettings.Current.AlwaysRecordFuelConsumption && await DisplayAlert(Translate.GetString("SettingsCalibration_RecomendationAlwayRecordFuelConsumptionTitle"), Translate.GetString("SettingsCalibration_RecomendationAlwayRecordFuelConsumptionText"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
			{
				SharedSettings.Current.AlwaysRecordFuelConsumption = true;
			}
			if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
			{
				OBDRequestProducerStatic.UpdateOBDReaderRequests();
			}
			await DisplayAlert(Translate.GetString("SettingsCalibration_StartedMessageTitle"), Translate.GetString("SettingsCalibration_tbReadyToFinishCalibration"), "OK");
			await AppNavigation.GoBackAsync();
		}
	}

	private void btnOK_ManualCalibration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOK_ManualCalibration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 113);
		panel_ManualCalibrationSet.IsVisible = false;
		labelCalibrationFactor.IsVisible = true;
	}

	private void btnFuelCalibrationManual_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnFuelCalibrationManual_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 120);
		panel_ManualCalibrationSet.IsVisible = !panel_ManualCalibrationSet.IsVisible;
		labelCalibrationFactor.IsVisible = !panel_ManualCalibrationSet.IsVisible;
	}

	private async void btnResetCalibration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetCalibration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 127);
		if (await DisplayAlert(Translate.GetString("SettingsCalibration_ResetCalibrationTitle"), Translate.GetString("SettingsCalibration_ResetCalibrationText"), "OK", Translate.GetString("common_Cancel")))
		{
			SharedSettings.Current.FuelFlowCorrectionFactor = 1.0;
		}
	}

	private async void btnFinishCalibration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnFinishCalibration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 139);
		double fuel_vol;
		try
		{
			fuel_vol = (double)(decimal)entryFuelFilled.Value;
			if (fuel_vol < 0.01)
			{
				throw new Exception("Fuel volume too low");
			}
		}
		catch (Exception ex)
		{
			_ = ex;
			await DisplayAlert(Translate.GetString("SettingsCalibration_IncorrectFuelTitle"), Translate.GetString("SettingsCalibration_IncorrectFuelText"), "OK");
			return;
		}
		double odo;
		try
		{
			odo = (double)(decimal)entryOdometerFinish.Value;
		}
		catch (Exception ex2)
		{
			_ = ex2;
			await DisplayAlert(Translate.GetString("SettingsCalibration_IncorrectOdoTitle"), Translate.GetString("SettingsCalibration_IncorrectOdoText"), "OK");
			return;
		}
		if (!SharedSettings.Current.Use_km)
		{
			odo *= 1.609344;
		}
		if (odo <= SharedSettings.Current.CalibrationStartOdometer)
		{
			await DisplayAlert(Translate.GetString("SettingsCalibration_IncorrectOdoTitle"), Translate.GetString("SettingsCalibration_IncorrectOdoText"), "OK");
			return;
		}
		if (!SharedSettings.Current.UseLitersForVolume)
		{
			fuel_vol = ((!SharedSettings.Current.UseUSGallon) ? (fuel_vol * 4.54609) : (fuel_vol * 3.78541));
		}
		if (await DisplayAlert(Translate.GetString("SettingsCalibration_FinishTitle"), Translate.GetString("SettingsCalibration_FinishText"), Translate.GetString("common_Yes"), Translate.GetString("common_No")))
		{
			btnFinishCalibration.IsEnabled = false;
			TripStats tripStats = DriveStats.ForPeriod(SharedSettings.Current.CalibrationStartTime, DateTime.Now);
			double value = UnitsHelper.GetValue(tripStats.FuelUsedL / tripStats.DistanceKm * 100.0, UnitsHelper.Units.liters100km);
			double num = fuel_vol / (odo - SharedSettings.Current.CalibrationStartOdometer) * 100.0;
			double num2 = Math.Abs(num / value);
			if (double.IsInfinity(num2) || double.IsNaN(num2) || num2 <= 0.0)
			{
				btnFinishCalibration.IsEnabled = true;
				string format = Translate.GetString("SettingsCalibration_ErrorTitle");
				format = string.Format(format, num, value);
				await DisplayAlert(Translate.GetString("SettingsCalibration_ErrorText"), format, "OK");
			}
			else
			{
				SharedSettings.Current.FuelFlowCorrectionFactor = num2;
				btnFinishCalibration.IsEnabled = true;
				SharedSettings.Current.CalibrationStartTime = DateTime.MinValue;
				SharedSettings.Current.CalibrationStartOdometer = 0.0;
			}
		}
	}

	private void btnCancelCalibration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCancelCalibration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsFuelCalibration.xaml.cs", 215);
		SharedSettings.Current.CalibrationStartTime = DateTime.MinValue;
		SharedSettings.Current.CalibrationStartOdometer = 0.0;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("panelBeforeCalibrationStarted")]
	[MemberNotNull("entryOdometerStart")]
	[MemberNotNull("btnStartCalibration")]
	[MemberNotNull("labelCalibrationFactor")]
	[MemberNotNull("panel_ManualCalibrationSet")]
	[MemberNotNull("entryFuelCorrectionManual")]
	[MemberNotNull("btnOK_ManualCalibration")]
	[MemberNotNull("btnFuelCalibrationManual")]
	[MemberNotNull("btnResetCalibration")]
	[MemberNotNull("panelAfterCalibrationStarted")]
	[MemberNotNull("entryFuelFilled")]
	[MemberNotNull("entryOdometerFinish")]
	[MemberNotNull("btnFinishCalibration")]
	[MemberNotNull("btnCancelCalibration")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsButton settingsButton4 = new SettingsButton();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		BindingExtension bindingExtension4 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension10 = new TranslateExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension11 = new TranslateExtension();
		SettingsButton settingsButton5 = new SettingsButton();
		TranslateExtension translateExtension12 = new TranslateExtension();
		SettingsButton settingsButton6 = new SettingsButton();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsFuelCalibration settingsFuelCalibration;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsFuelCalibration = this) ?? new NameScope());
		NameScope.SetNameScope(settingsFuelCalibration, nameScope);
		scrollView.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelBeforeCalibrationStarted", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "panelBeforeCalibrationStarted";
		}
		label.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryOdometerStart", (object)settingsNumericEntry);
		if (settingsNumericEntry.StyleId == null)
		{
			settingsNumericEntry.StyleId = "entryOdometerStart";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnStartCalibration", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnStartCalibration";
		}
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("labelCalibrationFactor", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "labelCalibrationFactor";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panel_ManualCalibrationSet", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panel_ManualCalibrationSet";
		}
		settingsNumericEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryFuelCorrectionManual", (object)settingsNumericEntry2);
		if (settingsNumericEntry2.StyleId == null)
		{
			settingsNumericEntry2.StyleId = "entryFuelCorrectionManual";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOK_ManualCalibration", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnOK_ManualCalibration";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnFuelCalibrationManual", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnFuelCalibrationManual";
		}
		settingsButton4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetCalibration", (object)settingsButton4);
		if (settingsButton4.StyleId == null)
		{
			settingsButton4.StyleId = "btnResetCalibration";
		}
		verticalStackLayout3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelAfterCalibrationStarted", (object)verticalStackLayout3);
		if (verticalStackLayout3.StyleId == null)
		{
			verticalStackLayout3.StyleId = "panelAfterCalibrationStarted";
		}
		label2.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryFuelFilled", (object)settingsNumericEntry3);
		if (settingsNumericEntry3.StyleId == null)
		{
			settingsNumericEntry3.StyleId = "entryFuelFilled";
		}
		settingsNumericEntry4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("entryOdometerFinish", (object)settingsNumericEntry4);
		if (settingsNumericEntry4.StyleId == null)
		{
			settingsNumericEntry4.StyleId = "entryOdometerFinish";
		}
		settingsButton5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnFinishCalibration", (object)settingsButton5);
		if (settingsButton5.StyleId == null)
		{
			settingsButton5.StyleId = "btnFinishCalibration";
		}
		settingsButton6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCancelCalibration", (object)settingsButton6);
		if (settingsButton6.StyleId == null)
		{
			settingsButton6.StyleId = "btnCancelCalibration";
		}
		boxView.transientNamescope = nameScope;
		panelBeforeCalibrationStarted = verticalStackLayout2;
		entryOdometerStart = settingsNumericEntry;
		btnStartCalibration = settingsButton;
		labelCalibrationFactor = settingsLabel;
		panel_ManualCalibrationSet = verticalStackLayout;
		entryFuelCorrectionManual = settingsNumericEntry2;
		btnOK_ManualCalibration = settingsButton2;
		btnFuelCalibrationManual = settingsButton3;
		btnResetCalibration = settingsButton4;
		panelAfterCalibrationStarted = verticalStackLayout3;
		entryFuelFilled = settingsNumericEntry3;
		entryOdometerFinish = settingsNumericEntry4;
		btnFinishCalibration = settingsButton5;
		btnCancelCalibration = settingsButton6;
		translateExtension.Text = "SettingsCalibration_tbFuelCalibration";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsFuelCalibration.SetBinding(Page.TitleProperty, binding);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "BoolToNegativeConverter";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "BoolToNegativeConverter"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = bindingExtension;
		array[1] = verticalStackLayout2;
		array[2] = verticalStackLayout4;
		array[3] = scrollView;
		array[4] = settingsFuelCalibration;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 17)));
		object converter = staticResourceExtension9.ProvideValue(xamlServiceProvider);
		bindingExtension.Converter = (IValueConverter)converter;
		bindingExtension.Path = "IsCalibrationStartTimeSet";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsFuelCalibration).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, binding2);
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = verticalStackLayout2;
		array2[1] = verticalStackLayout4;
		array2[2] = scrollView;
		array2[3] = settingsFuelCalibration;
		object obj2;
		xamlServiceProvider3.Add(typeFromHandle3, obj2 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 17)));
		object obj3 = staticResourceExtension10.ProvideValue(xamlServiceProvider3);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? obj3 : obj3);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = verticalStackLayout2;
		array3[2] = verticalStackLayout4;
		array3[3] = scrollView;
		array3[4] = settingsFuelCalibration;
		object obj4;
		xamlServiceProvider4.Add(typeFromHandle4, obj4 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 24)));
		object obj5 = staticResourceExtension11.ProvideValue(xamlServiceProvider4);
		label.SetValue(VisualElement.StyleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? obj5 : obj5);
		translateExtension2.Text = "SettingsCalibration_tbCalibrationBeforeStart";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout2.Children.Add(label);
		translateExtension3.Text = "SettingsCalibration_tbOdoInput";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding4);
		settingsNumericEntry.SetValue(SettingsNumericEntry.ValueProperty, "0");
		verticalStackLayout2.Children.Add(settingsNumericEntry);
		translateExtension4.Text = "SettingsCalibration_btnStartCalibration";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsButton.Tapped += settingsFuelCalibration.btnStartCalibration_Tapped;
		verticalStackLayout2.Children.Add(settingsButton);
		translateExtension5.Text = "SettingsCalibration_tbCurrentCalibration";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension2.Path = "FuelFlowCorrectionFactor";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SettingsFuelCalibration).Assembly));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider5);
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, binding7);
		verticalStackLayout2.Children.Add(settingsLabel);
		verticalStackLayout.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension4.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = verticalStackLayout;
		array4[1] = verticalStackLayout2;
		array4[2] = verticalStackLayout4;
		array4[3] = scrollView;
		array4[4] = settingsFuelCalibration;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(35, 21)));
		object obj7 = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.00000001", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry2.SetValue(minimumProperty, result);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "FuelFlowCorrectionFactor";
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider7.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SettingsFuelCalibration).Assembly));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider7);
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, binding8);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		settingsButton2.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton2.Tapped += settingsFuelCalibration.btnOK_ManualCalibration_Tapped;
		verticalStackLayout.Children.Add(settingsButton2);
		verticalStackLayout2.Children.Add(verticalStackLayout);
		translateExtension6.Text = "SettingsCalibration_FuelCalibrationManual";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsButton3.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsButton3.Tapped += settingsFuelCalibration.btnFuelCalibrationManual_Tapped;
		verticalStackLayout2.Children.Add(settingsButton3);
		translateExtension7.Text = "SettingsCalibration_btnResetCalibration";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsButton4.SetBinding(SettingsItemBase.TitleProperty, binding10);
		settingsButton4.Tapped += settingsFuelCalibration.btnResetCalibration_Tapped;
		verticalStackLayout2.Children.Add(settingsButton4);
		verticalStackLayout4.Children.Add(verticalStackLayout2);
		bindingExtension4.Path = "IsCalibrationStartTimeSet";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider8.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SettingsFuelCalibration).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider8);
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, binding11);
		staticResourceExtension5.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = verticalStackLayout3;
		array5[1] = verticalStackLayout4;
		array5[2] = scrollView;
		array5[3] = settingsFuelCalibration;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle9, obj8 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 17)));
		object obj9 = staticResourceExtension13.ProvideValue(xamlServiceProvider9);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 5];
		array6[0] = label2;
		array6[1] = verticalStackLayout3;
		array6[2] = verticalStackLayout4;
		array6[3] = scrollView;
		array6[4] = settingsFuelCalibration;
		object obj10;
		xamlServiceProvider10.Add(typeFromHandle10, obj10 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 24)));
		object obj11 = staticResourceExtension14.ProvideValue(xamlServiceProvider10);
		label2.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		translateExtension8.Text = "SettingsCalibration_tbReadyToFinishCalibration";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding12);
		verticalStackLayout3.Children.Add(label2);
		translateExtension9.Text = "SettingsCalibration_tbCalibrationFinishFuel";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding13);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 2);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0.01", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry3.SetValue(minimumProperty2, result2);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.ValueProperty, "0");
		verticalStackLayout3.Children.Add(settingsNumericEntry3);
		translateExtension10.Text = "SettingsCalibration_tbOdoInput";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding14);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry4.SetValue(minimumProperty3, result3);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.ValueProperty, "0");
		verticalStackLayout3.Children.Add(settingsNumericEntry4);
		translateExtension11.Text = "SettingsCalibration_btnFinishCalibration";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsButton5.SetBinding(SettingsItemBase.TitleProperty, binding15);
		settingsButton5.Tapped += settingsFuelCalibration.btnFinishCalibration_Tapped;
		verticalStackLayout3.Children.Add(settingsButton5);
		translateExtension12.Text = "SettingsCalibration_btnCancelCalibration";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsButton6.SetBinding(SettingsItemBase.TitleProperty, binding16);
		settingsButton6.Tapped += settingsFuelCalibration.btnCancelCalibration_Tapped;
		verticalStackLayout3.Children.Add(settingsButton6);
		verticalStackLayout4.Children.Add(verticalStackLayout3);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(86, 17)));
		object obj12 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(bool)obj12) : obj12);
		staticResourceExtension7.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = appThemeBindingExtension;
		array7[1] = boxView;
		array7[2] = verticalStackLayout4;
		array7[3] = scrollView;
		array7[4] = settingsFuelCalibration;
		object obj13;
		xamlServiceProvider12.Add(typeFromHandle11, obj13 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 17)));
		object light = staticResourceExtension15.ProvideValue(xamlServiceProvider12);
		appThemeBindingExtension.Light = light;
		staticResourceExtension8.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension;
		array8[1] = boxView;
		array8[2] = verticalStackLayout4;
		array8[3] = scrollView;
		array8[4] = settingsFuelCalibration;
		object obj14;
		xamlServiceProvider13.Add(typeFromHandle12, obj14 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsFuelCalibration));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 17)));
		object dark = staticResourceExtension16.ProvideValue(xamlServiceProvider13);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 17)));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider14);
		boxView.SetBinding(BoxView.ColorProperty, binding17);
		verticalStackLayout4.Children.Add(boxView);
		scrollView.Content = verticalStackLayout4;
		settingsFuelCalibration.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
