using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsAbrp.xaml")]
public class SettingsAbrp : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private PermissionStatus? _HasGPSPermission;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootLayout;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLabel btnGPSPermissionStatus;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnAbrpPids;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	public PermissionStatus HasGPSPermission
	{
		get
		{
			if (!_HasGPSPermission.HasValue)
			{
				PermissionHelper.CheckLocationPermissionStatus((PermissionStatus status) =>
				{
					HasGPSPermission = status;
				});
			}
			return _HasGPSPermission.GetValueOrDefault();
		}
		private set
		{
			_HasGPSPermission = value;
			OnPropertyChanged("HasGPSPermission");
		}
	}

	public SettingsAbrp()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 15);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Abrp");
	}

	private void SettingsAbrp_AppResumed(object? sender, EventArgs e)
	{
		MainThreadHelper.InvokeOnMainThread(async () =>
		{
			await CheckGPSPermission();
		});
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 43);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private async Task CheckGPSPermission()
	{
		LifecycleLogger.LogFire("CheckGPSPermission", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 53);
		HasGPSPermission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
	}

	private async void btnAbrpPids_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnAbrpPids_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 78);
		LockElement(sender);
		await LoadSensors();
		List<PID> list = new List<PID>();
		list.AddRange(App.OBDReader.CurrentCarData.LiveDataPIDs.Where((PID pID) => pID is IPIDFloatValue && pID.ABRPRole != ABRPRoles.None && pID.ABRPRole != ABRPRoles.UNDEFINED));
		list.AddRange(CustomPIDViewModel.CurrentProfile.PidCollection.Where((CustomPID customPID) => customPID.ABRPRole != ABRPRoles.None && customPID.ABRPRole != ABRPRoles.UNDEFINED));
		list.AddRange(CustomPIDViewModel.CurrentCustom.PidCollection.Where((CustomPID customPID) => customPID.ABRPRole != ABRPRoles.None && customPID.ABRPRole != ABRPRoles.UNDEFINED));
		PidListModel model = new PidListModel((sender as SettingsItemBase).Title, list, PidListModel.PidListModelTypes.Abrp);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsSensorsList, new SettingsSensorsListNavigationArgs(model));
		UnlockELement(sender);
	}

	private async Task LoadSensors()
	{
		LifecycleLogger.LogFire("LoadSensors", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 94);
		activityFrame.IsVisible = true;
		await CustomPIDViewModel.LoadAllSafeAsync();
		activityFrame.IsVisible = false;
	}

	private void LockElement(object sender)
	{
		LifecycleLogger.LogFire("LockElement", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 102);
		rootLayout.IsEnabled = false;
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = false;
		}
	}

	private void UnlockELement(object sender)
	{
		LifecycleLogger.LogFire("UnlockELement", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 111);
		if (sender is VisualElement visualElement)
		{
			visualElement.IsEnabled = true;
		}
		rootLayout.IsEnabled = true;
	}

	private void btnGPSPermissionStatus_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnGPSPermissionStatus_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 120);
		PermissionHelper.OpenPermissionsSettings();
	}

	private async void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsAbrp.xaml.cs", 126);
		await CheckGPSPermission();
	}

	private void page_NavigatedTo(object sender, NavigatedToEventArgs e)
	{
		App.Instance.AppResumed -= SettingsAbrp_AppResumed;
		App.Instance.AppResumed += SettingsAbrp_AppResumed;
	}

	private void page_NavigatedFrom(object sender, NavigatedFromEventArgs e)
	{
		App.Instance.AppResumed -= SettingsAbrp_AppResumed;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootLayout")]
	[MemberNotNull("btnGPSPermissionStatus")]
	[MemberNotNull("btnAbrpPids")]
	[MemberNotNull("activityFrame")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		BoolToIntConverter value = new BoolToIntConverter();
		PermissionStatusToColorConverter permissionStatusToColorConverter = new PermissionStatusToColorConverter();
		PermissionStatusToStringConverter permissionStatusToStringConverter = new PermissionStatusToStringConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension6 = new TranslateExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		SharedSettings current2 = SharedSettings.Current;
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsAction settingsAction = new SettingsAction();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		ActivityFrame activityFrame = new ActivityFrame();
		Grid grid = new Grid();
		SettingsAbrp settingsAbrp;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsAbrp = this) ?? new NameScope());
		NameScope.SetNameScope(settingsAbrp, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsAbrp);
		if (settingsAbrp.StyleId == null)
		{
			settingsAbrp.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootLayout", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootLayout";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsLabel.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnGPSPermissionStatus", (object)settingsLabel);
		if (settingsLabel.StyleId == null)
		{
			settingsLabel.StyleId = "btnGPSPermissionStatus";
		}
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnAbrpPids", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnAbrpPids";
		}
		boxView.transientNamescope = nameScope;
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		page = settingsAbrp;
		rootLayout = grid;
		btnGPSPermissionStatus = settingsLabel;
		btnAbrpPids = settingsAction;
		this.activityFrame = activityFrame;
		translateExtension.Text = "settingsRoot_Abrp";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsAbrp.SetBinding(Page.TitleProperty, binding);
		settingsAbrp.SetValue(BindableObject.BindingContextProperty, current);
		settingsAbrp.Loaded += settingsAbrp.page_Loaded;
		settingsAbrp.NavigatedFrom += settingsAbrp.page_NavigatedFrom;
		settingsAbrp.NavigatedTo += settingsAbrp.page_NavigatedTo;
		settingsAbrp.Resources.Add("BoolToIntConverter", value);
		settingsAbrp.Resources.Add("PermissionStatusToColorConverter", permissionStatusToColorConverter);
		settingsAbrp.Resources.Add("PermissionStatusToStringConverter", permissionStatusToStringConverter);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid;
		array[3] = settingsAbrp;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsAbrp));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 34)));
		object obj2 = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "SettingsAbrp_EnableTelemetry";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "AbrpEnabled";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpEnabled, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AbrpEnabled = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpEnabled")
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
		staticResourceExtension2.Key = "SettingsLabelFooterInformationText";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelFooterInformationText"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = grid;
		array2[4] = settingsAbrp;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsAbrp));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 24)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension3.Text = "SettingsAbrp_PrivacyWarning";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label);
		translateExtension4.Text = "SettingsAbrp_VehicleToken";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "AbrpEnabled";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpEnabled, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpEnabled")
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
		settingsLongTextEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding2);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "AbrpVehicleToken";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpVehicleToken, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AbrpVehicleToken = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpVehicleToken")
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
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsLongTextEntry);
		translateExtension5.Text = "SettingsAbrp_SendLocation";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension4.Mode = BindingMode.OneWay;
		bindingExtension4.Path = "AbrpEnabled";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpEnabled, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpEnabled")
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
		settingsCheckBox2.SetBinding(VisualElement.IsVisibleProperty, typedBinding4);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "AbrpSendLocation";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpSendLocation, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AbrpSendLocation = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpSendLocation")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension6.Text = "settingsVehicleOptions_GPSPermissionStatus";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding6);
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = settingsLabel;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid;
		array3[4] = settingsAbrp;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, BindableObject.BindingContextProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsAbrp));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		object obj6 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		settingsLabel.SetValue(BindableObject.BindingContextProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Source = current2;
		bindingExtension6.Path = "AbrpEnabled";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpEnabled, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpEnabled")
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
		settingsLabel.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		settingsLabel.Tapped += settingsAbrp.btnGPSPermissionStatus_Tapped;
		bindingExtension7.Mode = BindingMode.OneWay;
		staticResourceExtension3.Key = "PermissionStatusToColorConverter";
		bindingExtension7.Converter = permissionStatusToColorConverter;
		bindingExtension7.Path = "HasGPSPermission";
		bindingExtension7.TypedBinding = new TypedBinding<SettingsAbrp, PermissionStatus>((SettingsAbrp P_0) => (P_0 != null) ? (P_0.HasGPSPermission, true) : default((PermissionStatus, bool)), null, new Tuple<Func<SettingsAbrp, object>, string>[1]
		{
			new Tuple<Func<SettingsAbrp, object>, string>((SettingsAbrp P_0) => P_0, "HasGPSPermission")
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
		settingsLabel.SetBinding(SettingsLabel.ValueFontColorProperty, typedBinding7);
		bindingExtension8.Mode = BindingMode.OneWay;
		staticResourceExtension4.Key = "PermissionStatusToStringConverter";
		bindingExtension8.Converter = permissionStatusToStringConverter;
		bindingExtension8.Path = "HasGPSPermission";
		bindingExtension8.TypedBinding = new TypedBinding<SettingsAbrp, PermissionStatus>((SettingsAbrp P_0) => (P_0 != null) ? (P_0.HasGPSPermission, true) : default((PermissionStatus, bool)), null, new Tuple<Func<SettingsAbrp, object>, string>[1]
		{
			new Tuple<Func<SettingsAbrp, object>, string>((SettingsAbrp P_0) => P_0, "HasGPSPermission")
		});
		bindingExtension8.TypedBinding.Mode = bindingExtension8.Mode;
		bindingExtension8.TypedBinding.Converter = bindingExtension8.Converter;
		bindingExtension8.TypedBinding.ConverterParameter = bindingExtension8.ConverterParameter;
		bindingExtension8.TypedBinding.StringFormat = bindingExtension8.StringFormat;
		bindingExtension8.TypedBinding.Source = bindingExtension8.Source;
		bindingExtension8.TypedBinding.UpdateSourceEventName = bindingExtension8.UpdateSourceEventName;
		bindingExtension8.TypedBinding.FallbackValue = bindingExtension8.FallbackValue;
		bindingExtension8.TypedBinding.TargetNullValue = bindingExtension8.TargetNullValue;
		BindingBase typedBinding8 = bindingExtension8.TypedBinding;
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsLabel);
		settingsAction.SetValue(SettingsItemBase.TitleProperty, "ABRP sensors");
		settingsAction.SetValue(SettingsItemBase.DescriptionProperty, "List of sensors, that could be potenitally used to collect and transfer data to ABRP");
		bindingExtension9.Mode = BindingMode.OneWay;
		bindingExtension9.Path = "AbrpEnabled";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AbrpEnabled, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AbrpEnabled")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension9.TypedBinding;
		settingsAction.SetBinding(VisualElement.IsVisibleProperty, typedBinding9);
		settingsAction.Tapped += settingsAbrp.btnAbrpPids_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 21)));
		object obj7 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? ((object)(bool)obj7) : obj7);
		staticResourceExtension5.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 6];
		array4[0] = appThemeBindingExtension;
		array4[1] = boxView;
		array4[2] = verticalStackLayout;
		array4[3] = scrollView;
		array4[4] = grid;
		array4[5] = settingsAbrp;
		object obj8;
		xamlServiceProvider5.Add(typeFromHandle4, obj8 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsAbrp));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 21)));
		object light = staticResourceExtension9.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension.Light = light;
		staticResourceExtension6.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 6];
		array5[0] = appThemeBindingExtension;
		array5[1] = boxView;
		array5[2] = verticalStackLayout;
		array5[3] = scrollView;
		array5[4] = grid;
		array5[5] = settingsAbrp;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsAbrp));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 21)));
		object dark = staticResourceExtension10.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 21)));
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
		boxView.SetBinding(BoxView.ColorProperty, binding7);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		grid.Children.Add(scrollView);
		activityFrame.SetValue(Grid.RowProperty, 0);
		activityFrame.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(activityFrame);
		settingsAbrp.SetValue(ContentPage.ContentProperty, grid);
	}
}
