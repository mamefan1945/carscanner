using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsSensors.xaml")]
public class SettingsSensors : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout rootLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnCustom;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnOBDII;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnProfileActive;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnPorilfeDisabled;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnProfileAll;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction bthSupported;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnPriority;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnRoles;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public SettingsSensors()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 15);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Sensors");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 34);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private void LockElement(object sender)
	{
		LifecycleLogger.LogFire("LockElement", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 44);
		rootLayout.IsEnabled = false;
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = false;
		}
	}

	private void UnlockELement(object sender)
	{
		LifecycleLogger.LogFire("UnlockELement", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 53);
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = true;
		}
		rootLayout.IsEnabled = true;
	}

	private async Task LoadSensors()
	{
		LifecycleLogger.LogFire("LoadSensors", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 62);
		activityFrame.IsVisible = true;
		await CustomPIDViewModel.LoadAllSafeAsync();
		activityFrame.IsVisible = false;
	}

	private async void btnOBDII_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOBDII_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 70);
		LockElement(sender);
		await LoadSensors();
		List<PID> pids = App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A")).ToList();
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, pids, PidListModel.PidListModelTypes.OBDII);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void btnProfileAll_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnProfileAll_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 87);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>(CustomPIDViewModel.CurrentProfile.PidCollection.Count + CustomPIDViewModel.DisabledProfile.PidCollection.Count);
		list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
		list.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.ProfileAll, displayExportImport: false, isEnableButtonVisible: false, isDisableButtonVisible: false, isTestSupportedButtonVisible: true);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void btnProfileActive_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnProfileActive_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 108);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>(CustomPIDViewModel.CurrentProfile.PidCollection.Count);
		list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.ProfileActive, displayExportImport: false, isEnableButtonVisible: false, isDisableButtonVisible: true, isTestSupportedButtonVisible: true);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void btnPorilfeDisabled_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPorilfeDisabled_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 129);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>(CustomPIDViewModel.DisabledProfile.PidCollection.Count);
		list.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.ProfileDisabled, displayExportImport: false, isEnableButtonVisible: true, isDisableButtonVisible: false, isTestSupportedButtonVisible: true);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void bthSupported_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("bthSupported_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 151);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>();
		if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.ConnectedToECU)
		{
			List<PID> collection = LiveDataPIDModel.PIDCollection.Where((PID pID2) => pID2 is IPIDFloatValue || pID2 is IPIDWithStringValue || pID2 is PID0103_FuelSystemStatus || pID2 is PID_Status).ToList();
			list.AddRange(collection);
		}
		else if (!string.IsNullOrEmpty(SharedSettings.Current.LastCarAvailableSensors))
		{
			IEnumerable<int> enumerable = from text in SharedSettings.Current.LastCarAvailableSensors.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries)
				select int.Parse(text);
			List<PID> list2 = new List<PID>();
			list2.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID2) => pID2 is IPIDFloatValue || pID2 is IPIDWithStringValue || pID2 is PID0103_FuelSystemStatus || pID2 is PID_Status));
			list2.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection);
			list2.AddRange(CustomPIDViewModel.DisabledProfile.PidCollection);
			list2.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection);
			foreach (int id in enumerable)
			{
				PID pID = list2.FirstOrDefault((PID pID2) => pID2.Id == id);
				if (pID != null)
				{
					list.Add(pID);
				}
			}
		}
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.Supported, displayExportImport: false, isEnableButtonVisible: false, isDisableButtonVisible: false, isTestSupportedButtonVisible: true);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void btnPriority_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPriority_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 194);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>();
		list.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A") && pID.SkipCycles != 0));
		list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
		list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.WithPriority);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void btnRoles_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnRoles_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 222);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>();
		list.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => (pID is IPIDFloatValue || pID is IPIDWithStringValue || pID is PID0103_FuelSystemStatus || pID is PID_Status) && !pID.Command.StartsWith("09") && !pID.Command.StartsWith("1A") && pID.Role != Roles.None));
		list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
		list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.Role != Roles.None));
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.WithRole, displayExportImport: false, isEnableButtonVisible: false, isDisableButtonVisible: false, isTestSupportedButtonVisible: false, isResetRolesButtonVisible: true);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async void btnCustom_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCustom_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsSensors.xaml.cs", 250);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>(CustomPIDViewModel.DisabledProfile.PidCollection.Count);
		list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection);
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.Custom, displayExportImport: true, isEnableButtonVisible: false, isDisableButtonVisible: false, isTestSupportedButtonVisible: false, isResetRolesButtonVisible: false, isDeleteAllButtonVisible: true);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootLayout")]
	[MemberNotNull("btnCustom")]
	[MemberNotNull("btnOBDII")]
	[MemberNotNull("btnProfileActive")]
	[MemberNotNull("btnPorilfeDisabled")]
	[MemberNotNull("btnProfileAll")]
	[MemberNotNull("bthSupported")]
	[MemberNotNull("btnPriority")]
	[MemberNotNull("btnRoles")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		TranslateExtension translateExtension3 = new TranslateExtension();
		SettingsAction settingsAction2 = new SettingsAction();
		TranslateExtension translateExtension4 = new TranslateExtension();
		SettingsAction settingsAction3 = new SettingsAction();
		TranslateExtension translateExtension5 = new TranslateExtension();
		SettingsAction settingsAction4 = new SettingsAction();
		TranslateExtension translateExtension6 = new TranslateExtension();
		SettingsAction settingsAction5 = new SettingsAction();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsAction settingsAction6 = new SettingsAction();
		TranslateExtension translateExtension8 = new TranslateExtension();
		SettingsAction settingsAction7 = new SettingsAction();
		TranslateExtension translateExtension9 = new TranslateExtension();
		SettingsAction settingsAction8 = new SettingsAction();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		SettingsSensors settingsSensors;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsSensors = this) ?? new NameScope());
		NameScope.SetNameScope(settingsSensors, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsSensors);
		if (settingsSensors.StyleId == null)
		{
			settingsSensors.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootLayout", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "rootLayout";
		}
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnCustom", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnCustom";
		}
		settingsAction2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOBDII", (object)settingsAction2);
		if (settingsAction2.StyleId == null)
		{
			settingsAction2.StyleId = "btnOBDII";
		}
		settingsAction3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnProfileActive", (object)settingsAction3);
		if (settingsAction3.StyleId == null)
		{
			settingsAction3.StyleId = "btnProfileActive";
		}
		settingsAction4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPorilfeDisabled", (object)settingsAction4);
		if (settingsAction4.StyleId == null)
		{
			settingsAction4.StyleId = "btnPorilfeDisabled";
		}
		settingsAction5.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnProfileAll", (object)settingsAction5);
		if (settingsAction5.StyleId == null)
		{
			settingsAction5.StyleId = "btnProfileAll";
		}
		settingsAction6.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("bthSupported", (object)settingsAction6);
		if (settingsAction6.StyleId == null)
		{
			settingsAction6.StyleId = "bthSupported";
		}
		settingsAction7.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPriority", (object)settingsAction7);
		if (settingsAction7.StyleId == null)
		{
			settingsAction7.StyleId = "btnPriority";
		}
		settingsAction8.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnRoles", (object)settingsAction8);
		if (settingsAction8.StyleId == null)
		{
			settingsAction8.StyleId = "btnRoles";
		}
		boxView.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = settingsSensors;
		rootLayout = verticalStackLayout;
		btnCustom = settingsAction;
		btnOBDII = settingsAction2;
		btnProfileActive = settingsAction3;
		btnPorilfeDisabled = settingsAction4;
		btnProfileAll = settingsAction5;
		bthSupported = settingsAction6;
		btnPriority = settingsAction7;
		btnRoles = settingsAction8;
		this.activityFrame = activityFrame;
		translateExtension.Text = "settingsRoot_Sensors";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsSensors.SetBinding(Page.TitleProperty, binding);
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
		array[3] = settingsSensors;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensors));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 54)));
		object obj2 = staticResourceExtension4.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "settingsSensors_Custom";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsAction.Tapped += settingsSensors.btnCustom_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		translateExtension3.Text = "settingsSensors_Sensors_OBDII";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsAction2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsAction2.Tapped += settingsSensors.btnOBDII_Tapped;
		verticalStackLayout.Children.Add(settingsAction2);
		translateExtension4.Text = "settingsSensors_ProfileActive";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsAction3.SetBinding(SettingsItemBase.TitleProperty, binding4);
		settingsAction3.Tapped += settingsSensors.btnProfileActive_Tapped;
		verticalStackLayout.Children.Add(settingsAction3);
		translateExtension5.Text = "settingsSensors_ProfileDisabled";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsAction4.SetBinding(SettingsItemBase.TitleProperty, binding5);
		settingsAction4.Tapped += settingsSensors.btnPorilfeDisabled_Tapped;
		verticalStackLayout.Children.Add(settingsAction4);
		translateExtension6.Text = "settingsSensors_ProfileAll";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsAction5.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsAction5.Tapped += settingsSensors.btnProfileAll_Tapped;
		verticalStackLayout.Children.Add(settingsAction5);
		translateExtension7.Text = "settingsSensors_Supported";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsAction6.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsAction6.Tapped += settingsSensors.bthSupported_Tapped;
		verticalStackLayout.Children.Add(settingsAction6);
		translateExtension8.Text = "settingsSensors_WithPriority";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsAction7.SetBinding(SettingsItemBase.TitleProperty, binding8);
		settingsAction7.Tapped += settingsSensors.btnPriority_Tapped;
		verticalStackLayout.Children.Add(settingsAction7);
		translateExtension9.Text = "settingsSensors_WithRole";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsAction8.SetBinding(SettingsItemBase.TitleProperty, binding9);
		settingsAction8.Tapped += settingsSensors.btnRoles_Tapped;
		verticalStackLayout.Children.Add(settingsAction8);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		xamlServiceProvider2.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 21)));
		object obj3 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? ((object)(bool)obj3) : obj3);
		staticResourceExtension2.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 6];
		array2[0] = appThemeBindingExtension;
		array2[1] = boxView;
		array2[2] = verticalStackLayout;
		array2[3] = scrollView;
		array2[4] = grid;
		array2[5] = settingsSensors;
		object obj4;
		xamlServiceProvider3.Add(typeFromHandle2, obj4 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensors));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 21)));
		object light = staticResourceExtension5.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		staticResourceExtension3.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = appThemeBindingExtension;
		array3[1] = boxView;
		array3[2] = verticalStackLayout;
		array3[3] = scrollView;
		array3[4] = grid;
		array3[5] = settingsSensors;
		object obj5;
		xamlServiceProvider4.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsSensors));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 21)));
		object dark = staticResourceExtension6.ProvideValue(xamlServiceProvider4);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 21)));
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		boxView.SetBinding(BoxView.ColorProperty, binding10);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(activityFrame);
		settingsSensors.SetValue(ContentPage.ContentProperty, grid);
	}
}
