using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.Dashboard.Views;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\WelcomePage_Interface.xaml")]
public class WelcomePage_Interface : AutoAdjustableContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private FakePid fakePid = new FakePid(0.0, 7000.0)
	{
		Units = UnitsHelper.Units.rpm
	};

	private DashboardItemViewModel dashVM;

	private BaseDashboardItemView dashView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid previewGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnNext;

	public WelcomePage_Interface()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Interface.xaml.cs", 20);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsRoot_Interface");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			if (loadStarted)
			{
				base.OnNavigatedTo(args);
				return;
			}
			loadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Interface.xaml.cs", 44);
			InitializeComponent();
			BuildPreview();
			wasLoaded = true;
		}
		else
		{
			try
			{
				fakePid?.Start();
			}
			catch
			{
			}
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		try
		{
			fakePid?.Stop();
		}
		catch
		{
		}
		base.OnNavigatedFrom(args);
	}

	private void BuildPreview()
	{
		try
		{
			fakePid?.Stop();
		}
		catch
		{
		}
		if (dashView != null)
		{
			previewGrid.Children.Clear();
			dashView.ClearResources();
			dashView.BindingContext = null;
			dashView = null;
			dashVM = null;
		}
		DashboardItem item = new DashboardItem
		{
			ItemType = DashboardItemTypes.Gauge,
			Minimum = 0.0,
			Maximum = 7000.0,
			ShowAvg = false,
			ShowMinMax = false,
			GaugeRedRangeColor = Colors.Red,
			GaugeRedRangeEndValue = 6000.0,
			GaugeRedRangeStartValue = 7000.0,
			GaugeRedRangeVisible = true,
			CustomInterval = 1000.0,
			UseCustomInterval = true,
			TitleFontSize = 0.0,
			HighWarningValueStart = 6000.0,
			HighWarningValueChangeColor = true,
			HighWarningValueColor = Colors.Red,
			DataSources = 
			{
				new DashboardItemDataSource
				{
					ItemColor = Colors.DarkRed,
					PID_Id = 0
				}
			}
		};
		switch (SharedSettings.Current.DashboardTheme)
		{
		case DashboardThemes.CarScanner:
			item.ApplyCarScannerTheme();
			break;
		case DashboardThemes.Dark:
			item.ApplyDarkTheme();
			break;
		case DashboardThemes.Light:
			item.ApplyLightTheme();
			break;
		}
		dashVM = new DashboardItemViewModel(item);
		dashVM.FirstLiveDataModel.SelectedPID = fakePid;
		fakePid.Steps = 7;
		dashView = new BaseDashboardItemView
		{
			BindingContext = dashVM,
			HorizontalOptions = LayoutOptions.Fill
		};
		fakePid.Start();
		previewGrid.Children.Add(dashView);
	}

	private void SettingsRadioItem_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("SettingsRadioItem_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Interface.xaml.cs", 161);
		BuildPreview();
	}

	private async void btnNext_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnNext_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\WelcomePage_Interface.xaml.cs", 167);
		btnNext.IsEnabled = false;
		await AppNavigation.GoToAsync(AppRoutes.WelcomePages.WelcomePage_Units);
		btnNext.IsEnabled = true;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("previewGrid")]
	[MemberNotNull("btnNext")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		Type typeFromHandle = typeof(int);
		int num = -15;
		int num2 = -14;
		int num3 = -13;
		int num4 = -12;
		int num5 = -11;
		int num6 = -10;
		int num7 = -9;
		int num8 = -8;
		int num9 = -7;
		int num10 = -6;
		int num11 = -5;
		int num12 = -4;
		int num13 = -3;
		int num14 = -2;
		int num15 = -1;
		int num16 = 0;
		int num17 = 1;
		int num18 = 2;
		int num19 = 3;
		int num20 = 4;
		int num21 = 5;
		int num22 = 6;
		int num23 = 7;
		int num24 = 8;
		int num25 = 9;
		int num26 = 10;
		int num27 = 11;
		int num28 = 12;
		int num29 = 13;
		int num30 = 14;
		int num31 = 15;
		int num32 = 16;
		int num33 = 17;
		int num34 = 18;
		int num35 = 19;
		int num36 = 20;
		int[] value = new int[36]
		{
			num, num2, num3, num4, num5, num6, num7, num8, num9, num10,
			num11, num12, num13, num14, num15, num16, num17, num18, num19, num20,
			num21, num22, num23, num24, num25, num26, num27, num28, num29, num30,
			num31, num32, num33, num34, num35, num36
		};
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		AppTheme appTheme = AppTheme.Unspecified;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		AppTheme appTheme2 = AppTheme.Light;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		AppTheme appTheme3 = AppTheme.Dark;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		Label label2 = new Label();
		Grid grid = new Grid();
		TranslateExtension translateExtension8 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		DashboardThemes dashboardThemes = DashboardThemes.CarScanner;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		DashboardThemes dashboardThemes2 = DashboardThemes.Dark;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		DashboardThemes dashboardThemes3 = DashboardThemes.Light;
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		TranslateExtension translateExtension12 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid2 = new Grid();
		WelcomePage_Interface welcomePage_Interface;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(welcomePage_Interface = this) ?? new NameScope());
		NameScope.SetNameScope(welcomePage_Interface, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)welcomePage_Interface);
		if (welcomePage_Interface.StyleId == null)
		{
			welcomePage_Interface.StyleId = "page";
		}
		grid2.transientNamescope = nameScope;
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("previewGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "previewGrid";
		}
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnNext", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnNext";
		}
		page = welcomePage_Interface;
		previewGrid = grid;
		btnNext = settingsButton;
		translateExtension.Text = "settingsRoot_Interface";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		welcomePage_Interface.SetBinding(Page.TitleProperty, binding);
		welcomePage_Interface.SetValue(BindableObject.BindingContextProperty, current);
		welcomePage_Interface.Resources.Add("IntItems_Minus15_Plus15", value);
		grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0, 0.0, 0.0));
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		scrollView.SetValue(Grid.RowProperty, 0);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2;
		int num37;
		object[] array = (array2 = new object[(num37 = 0) + 4]);
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = grid2;
		array[3] = welcomePage_Interface;
		object obj;
		xamlServiceProvider.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Interface));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(58, 34)));
		object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "settingsInterface_FontSize";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding2);
		staticResourceExtension2.Key = "IntItems_Minus15_Plus15";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "IntItems_Minus15_Plus15"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4;
		int num38;
		object[] array3 = (array4 = new object[(num38 = 0) + 5]);
		array3[0] = settingsPicker;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = grid2;
		array3[4] = welcomePage_Interface;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, SettingsPicker.ItemsSourceProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Interface));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 21)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "FontSizePatch";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.FontSizePatch, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FontSizePatch = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FontSizePatch")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding);
		verticalStackLayout.Children.Add(settingsPicker);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array6;
		int num39;
		object[] array5 = (array6 = new object[(num39 = 0) + 5]);
		array5[0] = label;
		array5[1] = verticalStackLayout;
		array5[2] = scrollView;
		array5[3] = grid2;
		array5[4] = welcomePage_Interface;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Interface));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 24)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "settingsInterface_Theme";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding3);
		verticalStackLayout.Children.Add(label);
		translateExtension4.Text = "settingsInterface_Theme_Auto";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "InterfaceTheme";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, AppTheme>((SharedSettings P_0) => (P_0 != null) ? (P_0.InterfaceTheme, true) : default((AppTheme, bool)), (SharedSettings P_0, AppTheme P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InterfaceTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "InterfaceTheme")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding2);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, appTheme);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension5.Text = "settingsInterface_Theme_Light";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "InterfaceTheme";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, AppTheme>((SharedSettings P_0) => (P_0 != null) ? (P_0.InterfaceTheme, true) : default((AppTheme, bool)), (SharedSettings P_0, AppTheme P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InterfaceTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "InterfaceTheme")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding3);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, appTheme2);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension6.Text = "settingsInterface_Theme_Dark";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "InterfaceTheme";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, AppTheme>((SharedSettings P_0) => (P_0 != null) ? (P_0.InterfaceTheme, true) : default((AppTheme, bool)), (SharedSettings P_0, AppTheme P_1) =>
		{
			if (P_0 != null)
			{
				P_0.InterfaceTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "InterfaceTheme")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding4);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, appTheme3);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array8;
		int num40;
		object[] array7 = (array8 = new object[(num40 = 0) + 5]);
		array7[0] = label2;
		array7[1] = verticalStackLayout;
		array7[2] = scrollView;
		array7[3] = grid2;
		array7[4] = welcomePage_Interface;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, welcomePage_Interface));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 24)));
		object obj8 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		translateExtension7.Text = "settingsDashboard_ChooseTheme";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding7);
		verticalStackLayout.Children.Add(label2);
		grid.SetValue(VisualElement.HeightRequestProperty, 250.0);
		grid.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		verticalStackLayout.Children.Add(grid);
		translateExtension8.Text = "settingsDashboard_ThemeCarScanner";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding8);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "DashboardTheme";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, DashboardThemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardTheme, true) : default((DashboardThemes, bool)), (SharedSettings P_0, DashboardThemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardTheme")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding5);
		settingsRadioItem4.Tapped += welcomePage_Interface.SettingsRadioItem_Tapped;
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, dashboardThemes);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension9.Text = "settingsDashboard_ThemeDark";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "DashboardTheme";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, DashboardThemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardTheme, true) : default((DashboardThemes, bool)), (SharedSettings P_0, DashboardThemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardTheme")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		settingsRadioItem5.Tapped += welcomePage_Interface.SettingsRadioItem_Tapped;
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, dashboardThemes2);
		verticalStackLayout.Children.Add(settingsRadioItem5);
		translateExtension10.Text = "settingsDashboard_ThemeLight";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "DashboardTheme";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, DashboardThemes>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardTheme, true) : default((DashboardThemes, bool)), (SharedSettings P_0, DashboardThemes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardTheme = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardTheme")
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
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		settingsRadioItem6.Tapped += welcomePage_Interface.SettingsRadioItem_Tapped;
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, dashboardThemes3);
		verticalStackLayout.Children.Add(settingsRadioItem6);
		translateExtension11.Text = "settingsDashboard_CircularGaugeAnimation";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "DashboardCircularGaugeAnimation";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DashboardCircularGaugeAnimation, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DashboardCircularGaugeAnimation = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DashboardCircularGaugeAnimation")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsCheckBox);
		scrollView.Content = verticalStackLayout;
		grid2.Children.Add(scrollView);
		translateExtension12.Text = "common_Next";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding12);
		settingsButton.SetValue(Grid.RowProperty, 1);
		staticResourceExtension5.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array10;
		int num41;
		object[] array9 = (array10 = new object[(num41 = 0) + 3]);
		array9[0] = settingsButton;
		array9[1] = grid2;
		array9[2] = welcomePage_Interface;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, welcomePage_Interface));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(115, 13)));
		object obj10 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		settingsButton.Tapped += welcomePage_Interface.btnNext_Tapped;
		grid2.Children.Add(settingsButton);
		welcomePage_Interface.SetValue(ContentPage.ContentProperty, grid2);
	}
}
