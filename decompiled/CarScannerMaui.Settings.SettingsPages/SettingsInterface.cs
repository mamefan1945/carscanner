using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.Models;
using CarScannerMaui.Localization;
using CarScannerMaui.Navigation;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsInterface.xaml")]
public class SettingsInterface : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private bool _languageCultureSubscribed;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker languagePicker;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsAction btnMainScreenConfiguration;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsCheckBox cbDroidWriteUISizeToLog;

	public SettingsInterface()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInterface.xaml.cs", 14);
		Title = Translate.GetString("settingsRoot_Interface");
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInterface.xaml.cs", 40);
			InitializeComponent();
			if (PlatformHelper.AppMarket == Markets.RUS)
			{
				languagePicker.IsVisible = false;
			}
			if (OperatingSystem.IsAndroid() && SharedSettings.Current.ShowExperimental)
			{
				cbDroidWriteUISizeToLog.IsVisible = true;
			}
			wasLoaded = true;
		}
		if (!_languageCultureSubscribed && wasLoaded)
		{
			LanguageCatalog.CultureChanged += OnLanguageCultureChanged;
			_languageCultureSubscribed = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		if (_languageCultureSubscribed)
		{
			LanguageCatalog.CultureChanged -= OnLanguageCultureChanged;
			_languageCultureSubscribed = false;
		}
		base.OnNavigatedFrom(args);
	}

	private void OnLanguageCultureChanged(object? sender, EventArgs args)
	{
		Dispatcher.Dispatch(() =>
		{
			if (_languageCultureSubscribed && wasLoaded)
			{
				languagePicker.ItemsSource = LanguageCatalog.DisplayItems.ToArray();
			}
		});
	}

	private async void btnMainScreenConfiguration_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnMainScreenConfiguration_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsInterface.xaml.cs", 95);
		await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsMainScreenConfiguration);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("languagePicker")]
	[MemberNotNull("btnMainScreenConfiguration")]
	[MemberNotNull("cbDroidWriteUISizeToLog")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		LanguageIdToDefinitionConverter languageIdToDefinitionConverter = new LanguageIdToDefinitionConverter();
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
		Type typeFromHandle2 = typeof(ChartItemTypes);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		ChartItemTypes chartItemTypes = ChartItemTypes.Line;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		ChartItemTypes chartItemTypes2 = ChartItemTypes.SplineLine;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping2 = new EnumMapping();
		ChartItemTypes chartItemTypes3 = ChartItemTypes.Area;
		TranslateExtension translateExtension4 = new TranslateExtension();
		EnumMapping enumMapping3 = new EnumMapping();
		ChartItemTypes chartItemTypes4 = ChartItemTypes.SplineArea;
		TranslateExtension translateExtension5 = new TranslateExtension();
		EnumMapping enumMapping4 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		IReadOnlyList<LanguageDefinition> displayItems = LanguageCatalog.DisplayItems;
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension7 = new TranslateExtension();
		SettingsAction settingsAction = new SettingsAction();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		AppTheme appTheme = AppTheme.Unspecified;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		AppTheme appTheme2 = AppTheme.Light;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		AppTheme appTheme3 = AppTheme.Dark;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension12 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension16 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension17 = new TranslateExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		bool flag = true;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		bool flag2 = false;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		TranslateExtension translateExtension20 = new TranslateExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension21 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		int num37 = 0;
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		int num38 = 1;
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		int num39 = 2;
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		On obj = new On();
		On obj2 = new On();
		OnPlatform<bool> onPlatform = new OnPlatform<bool>();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		TranslateExtension translateExtension28 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension29 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsPicker settingsPicker3 = new SettingsPicker();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		TranslateExtension translateExtension30 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension31 = new TranslateExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem9 = new SettingsRadioItem();
		TranslateExtension translateExtension32 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem10 = new SettingsRadioItem();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension33 = new TranslateExtension();
		Label label6 = new Label();
		TranslateExtension translateExtension34 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem11 = new SettingsRadioItem();
		TranslateExtension translateExtension35 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		SettingsRadioItem settingsRadioItem12 = new SettingsRadioItem();
		TranslateExtension translateExtension36 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension37 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsCheckBox settingsCheckBox8 = new SettingsCheckBox();
		TranslateExtension translateExtension38 = new TranslateExtension();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsCheckBox settingsCheckBox9 = new SettingsCheckBox();
		OnPlatformExtension onPlatformExtension2 = new OnPlatformExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsCheckBox settingsCheckBox10 = new SettingsCheckBox();
		BindingExtension bindingExtension28 = new BindingExtension();
		SettingsCheckBox settingsCheckBox11 = new SettingsCheckBox();
		OnPlatformExtension onPlatformExtension3 = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsInterface settingsInterface;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsInterface = this) ?? new NameScope());
		NameScope.SetNameScope(settingsInterface, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsInterface);
		if (settingsInterface.StyleId == null)
		{
			settingsInterface.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("languagePicker", (object)settingsPicker);
		if (settingsPicker.StyleId == null)
		{
			settingsPicker.StyleId = "languagePicker";
		}
		settingsAction.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnMainScreenConfiguration", (object)settingsAction);
		if (settingsAction.StyleId == null)
		{
			settingsAction.StyleId = "btnMainScreenConfiguration";
		}
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsRadioItem7.transientNamescope = nameScope;
		settingsRadioItem8.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsRadioItem9.transientNamescope = nameScope;
		settingsRadioItem10.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsRadioItem11.transientNamescope = nameScope;
		settingsRadioItem12.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsCheckBox8.transientNamescope = nameScope;
		settingsCheckBox9.transientNamescope = nameScope;
		settingsCheckBox10.transientNamescope = nameScope;
		settingsCheckBox11.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cbDroidWriteUISizeToLog", (object)settingsCheckBox11);
		if (settingsCheckBox11.StyleId == null)
		{
			settingsCheckBox11.StyleId = "cbDroidWriteUISizeToLog";
		}
		boxView.transientNamescope = nameScope;
		page = settingsInterface;
		languagePicker = settingsPicker;
		btnMainScreenConfiguration = settingsAction;
		cbDroidWriteUISizeToLog = settingsCheckBox11;
		translateExtension.Text = "settingsRoot_Interface";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsInterface.SetBinding(Page.TitleProperty, binding);
		settingsInterface.SetValue(BindableObject.BindingContextProperty, current);
		settingsInterface.Resources.Add("LanguageIdToDefinitionConverter", languageIdToDefinitionConverter);
		settingsInterface.Resources.Add("IntItems_Minus15_Plus15", value);
		enumValuesExtension.EnumType = typeFromHandle2;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2;
		int num40;
		object[] array = (array2 = new object[(num40 = 0) + 1]);
		array[0] = settingsInterface;
		object obj3;
		xamlServiceProvider.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj3);
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard.Models");
		xmlNamespaceResolver.Add("localization", "clr-namespace:CarScannerMaui.Localization");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsInterface).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 10)));
		IEnumerable value2 = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		settingsInterface.Resources.Add("ChartItemTypesValues", value2);
		enumMapping.SetValue(EnumMapping.FromProperty, chartItemTypes);
		translateExtension2.Text = "settingsInterface_ChartStyle_FastLine";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, chartItemTypes2);
		translateExtension3.Text = "settingsInterface_ChartStyle_Spline";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping2.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, chartItemTypes3);
		translateExtension4.Text = "settingsInterface_ChartStyle_Area";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		enumMapping3.SetBinding(EnumMapping.ToProperty, binding4);
		enumMappingConverter.Mappings.Add(enumMapping3);
		enumMapping4.SetValue(EnumMapping.FromProperty, chartItemTypes4);
		translateExtension5.Text = "settingsInterface_ChartStyle_SplineArea";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		enumMapping4.SetBinding(EnumMapping.ToProperty, binding5);
		enumMappingConverter.Mappings.Add(enumMapping4);
		settingsInterface.Resources.Add("ChartItemTypesConverter", enumMappingConverter);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array4;
		int num41;
		object[] array3 = (array4 = new object[(num41 = 0) + 3]);
		array3[0] = verticalStackLayout;
		array3[1] = scrollView;
		array3[2] = settingsInterface;
		object obj4;
		xamlServiceProvider2.Add(typeFromHandle5, obj4 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 30)));
		object obj5 = staticResourceExtension18.ProvideValue(xamlServiceProvider2);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj5 == null || !typeof(BindingBase).IsAssignableFrom(obj5.GetType())) ? obj5 : obj5);
		translateExtension6.Text = "settingsInterface_Language";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsPicker.SetValue(SettingsPicker.ItemDisplayPropertyProperty, "DisplayName");
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, displayItems);
		bindingExtension.Mode = BindingMode.TwoWay;
		staticResourceExtension2.Key = "LanguageIdToDefinitionConverter";
		bindingExtension.Converter = languageIdToDefinitionConverter;
		bindingExtension.Path = "Language";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.Language, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Language = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "Language")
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
		translateExtension7.Text = "settingsInterface_MainScreenConfig";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsAction.SetBinding(SettingsItemBase.TitleProperty, binding7);
		settingsAction.Tapped += settingsInterface.btnMainScreenConfiguration_Tapped;
		verticalStackLayout.Children.Add(settingsAction);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6;
		int num42;
		object[] array5 = (array6 = new object[(num42 = 0) + 4]);
		array5[0] = label;
		array5[1] = verticalStackLayout;
		array5[2] = scrollView;
		array5[3] = settingsInterface;
		object obj6;
		xamlServiceProvider3.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 20)));
		object obj7 = staticResourceExtension19.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj7 == null || !typeof(BindingBase).IsAssignableFrom(obj7.GetType())) ? obj7 : obj7);
		translateExtension8.Text = "settingsInterface_Theme";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout.Children.Add(label);
		translateExtension9.Text = "settingsInterface_Theme_Auto";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding9);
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
		translateExtension10.Text = "settingsInterface_Theme_Light";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding10);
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
		translateExtension11.Text = "settingsInterface_Theme_Dark";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding11);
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
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array8;
		int num43;
		object[] array7 = (array8 = new object[(num43 = 0) + 4]);
		array7[0] = label2;
		array7[1] = verticalStackLayout;
		array7[2] = scrollView;
		array7[3] = settingsInterface;
		object obj8;
		xamlServiceProvider4.Add(typeFromHandle7, obj8 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 20)));
		object obj9 = staticResourceExtension20.ProvideValue(xamlServiceProvider4);
		label2.SetValue(VisualElement.StyleProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? obj9 : obj9);
		translateExtension12.Text = "settingsInterface_Common";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding12);
		verticalStackLayout.Children.Add(label2);
		translateExtension13.Text = "settingsInterface_UIAnimations";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "UIAnimations";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UIAnimations, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UIAnimations = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UIAnimations")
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
		settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsCheckBox);
		translateExtension14.Text = "settingsInterface_ShowPing";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding14);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "ShowPing";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowPing, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowPing = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowPing")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsCheckBox2);
		translateExtension15.Text = "settingsInterface_ShowConnectionStatusOverlay";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding15);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "ShowConnectionStatusOverlay";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowConnectionStatusOverlay, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowConnectionStatusOverlay = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowConnectionStatusOverlay")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding7);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension16.Text = "settingsInterface_FontSize";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding16);
		staticResourceExtension5.Key = "IntItems_Minus15_Plus15";
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, value);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "FontSizePatch";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.FontSizePatch, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FontSizePatch = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FontSizePatch")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding8);
		verticalStackLayout.Children.Add(settingsPicker2);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array10;
		int num44;
		object[] array9 = (array10 = new object[(num44 = 0) + 4]);
		array9[0] = label3;
		array9[1] = verticalStackLayout;
		array9[2] = scrollView;
		array9[3] = settingsInterface;
		object obj10;
		xamlServiceProvider5.Add(typeFromHandle8, obj10 = new SimpleValueTargetProvider(array9, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(123, 20)));
		object obj11 = staticResourceExtension21.ProvideValue(xamlServiceProvider5);
		label3.SetValue(VisualElement.StyleProperty, (obj11 == null || !typeof(BindingBase).IsAssignableFrom(obj11.GetType())) ? obj11 : obj11);
		translateExtension17.Text = "settingsInterface_PIDSelectorType";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		label3.SetBinding(Label.TextProperty, binding17);
		verticalStackLayout.Children.Add(label3);
		translateExtension18.Text = "settingsInterface_PIDSelectorWithValuePreview";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding18);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "PIDSelectorWithValuePreview";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.PIDSelectorWithValuePreview, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PIDSelectorWithValuePreview = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "PIDSelectorWithValuePreview")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding9);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, flag);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension19.Text = "settingsInterface_PIDSelectorWithoutValuePreview";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "PIDSelectorWithValuePreview";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.PIDSelectorWithValuePreview, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PIDSelectorWithValuePreview = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "PIDSelectorWithValuePreview")
		});
		bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
		bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
		bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
		bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
		bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
		bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
		bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
		bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension10.TypedBinding;
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, flag2);
		verticalStackLayout.Children.Add(settingsRadioItem5);
		staticResourceExtension7.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array12;
		int num45;
		object[] array11 = (array12 = new object[(num45 = 0) + 4]);
		array11[0] = label4;
		array11[1] = verticalStackLayout;
		array11[2] = scrollView;
		array11[3] = settingsInterface;
		object obj12;
		xamlServiceProvider6.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array11, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(137, 20)));
		object obj13 = staticResourceExtension22.ProvideValue(xamlServiceProvider6);
		label4.SetValue(VisualElement.StyleProperty, (obj13 == null || !typeof(BindingBase).IsAssignableFrom(obj13.GetType())) ? obj13 : obj13);
		translateExtension20.Text = "settingsInterface_ChartsMode";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		label4.SetBinding(Label.TextProperty, binding20);
		verticalStackLayout.Children.Add(label4);
		translateExtension21.Text = "settingsInterface_ChartsMode_Ask";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsRadioItem6.SetBinding(SettingsItemBase.TitleProperty, binding21);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "ChartsView";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ChartsView, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartsView = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ChartsView")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding11 = bindingExtension11.TypedBinding;
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding11);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, num37);
		verticalStackLayout.Children.Add(settingsRadioItem6);
		translateExtension22.Text = "settingsInterface_ChartsMode_Combined";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsRadioItem7.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "ChartsView";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ChartsView, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartsView = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ChartsView")
		});
		bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
		bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
		bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
		bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
		bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
		bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
		bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
		bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension12.TypedBinding;
		settingsRadioItem7.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding12);
		settingsRadioItem7.SetValue(SettingsRadioItem.ValueProperty, num38);
		verticalStackLayout.Children.Add(settingsRadioItem7);
		translateExtension23.Text = "settingsInterface_ChartsMode_Separate";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsRadioItem8.SetBinding(SettingsItemBase.TitleProperty, binding23);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "ChartsView";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ChartsView, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartsView = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ChartsView")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding13 = bindingExtension13.TypedBinding;
		settingsRadioItem8.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding13);
		settingsRadioItem8.SetValue(SettingsRadioItem.ValueProperty, num39);
		verticalStackLayout.Children.Add(settingsRadioItem8);
		translateExtension24.Text = "settingsInterface_ShowAverageOnChart";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding24);
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "ChartShowAverageValue";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ChartShowAverageValue, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartShowAverageValue = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ChartShowAverageValue")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension14.TypedBinding;
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		translateExtension25.Text = "settingsInterface_DisplayMinMax";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding25);
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "ShowMinMaxValues";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowMinMaxValues, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowMinMaxValues = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowMinMaxValues")
		});
		bindingExtension15.TypedBinding.Mode = bindingExtension15.Mode;
		bindingExtension15.TypedBinding.Converter = bindingExtension15.Converter;
		bindingExtension15.TypedBinding.ConverterParameter = bindingExtension15.ConverterParameter;
		bindingExtension15.TypedBinding.StringFormat = bindingExtension15.StringFormat;
		bindingExtension15.TypedBinding.Source = bindingExtension15.Source;
		bindingExtension15.TypedBinding.UpdateSourceEventName = bindingExtension15.UpdateSourceEventName;
		bindingExtension15.TypedBinding.FallbackValue = bindingExtension15.FallbackValue;
		bindingExtension15.TypedBinding.TargetNullValue = bindingExtension15.TargetNullValue;
		BindingBase typedBinding15 = bindingExtension15.TypedBinding;
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding15);
		verticalStackLayout.Children.Add(settingsCheckBox5);
		translateExtension26.Text = "settingsInterface_MultiChart_PauseRequests";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding26);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "MultiChartPauseHidden";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.MultiChartPauseHidden, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.MultiChartPauseHidden = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "MultiChartPauseHidden")
		});
		bindingExtension16.TypedBinding.Mode = bindingExtension16.Mode;
		bindingExtension16.TypedBinding.Converter = bindingExtension16.Converter;
		bindingExtension16.TypedBinding.ConverterParameter = bindingExtension16.ConverterParameter;
		bindingExtension16.TypedBinding.StringFormat = bindingExtension16.StringFormat;
		bindingExtension16.TypedBinding.Source = bindingExtension16.Source;
		bindingExtension16.TypedBinding.UpdateSourceEventName = bindingExtension16.UpdateSourceEventName;
		bindingExtension16.TypedBinding.FallbackValue = bindingExtension16.FallbackValue;
		bindingExtension16.TypedBinding.TargetNullValue = bindingExtension16.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension16.TypedBinding;
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding16);
		verticalStackLayout.Children.Add(settingsCheckBox6);
		translateExtension27.Text = "settingsInterface_ChartRenderingSafeMode";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsCheckBox7.SetBinding(SettingsItemBase.TitleProperty, binding27);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "AndroidChartRenderingSafeMode";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidChartRenderingSafeMode, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidChartRenderingSafeMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidChartRenderingSafeMode")
		});
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension17.TypedBinding;
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding17);
		obj.Platform = new List<string>(1) { "Android" };
		obj.Value = "True";
		onPlatform.Platforms.Add(obj);
		obj2.Platform = new List<string>(1) { "iOS" };
		obj2.Value = "False";
		onPlatform.Platforms.Add(obj2);
		settingsCheckBox7.SetValue(VisualElement.IsVisibleProperty, (bool)onPlatform);
		verticalStackLayout.Children.Add(settingsCheckBox7);
		translateExtension28.Text = "settingsInterface_ChartVisibleTime";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding28);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "LiveDataShowTime";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.LiveDataShowTime, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LiveDataShowTime = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "LiveDataShowTime")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension18.TypedBinding;
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding18);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension29.Text = "settingsInterface_ChartStyle";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding29);
		staticResourceExtension8.Key = "ChartItemTypesConverter";
		settingsPicker3.SetValue(SettingsPicker.ItemDisplayConverterProperty, enumMappingConverter);
		staticResourceExtension9.Key = "ChartItemTypesValues";
		settingsPicker3.SetValue(SettingsPicker.ItemsSourceProperty, value2);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "ChartDisplayStyle";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, ChartItemTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ChartDisplayStyle, true) : default((ChartItemTypes, bool)), (SharedSettings P_0, ChartItemTypes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartDisplayStyle = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ChartDisplayStyle")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		settingsPicker3.SetBinding(SettingsPicker.ValueProperty, typedBinding19);
		verticalStackLayout.Children.Add(settingsPicker3);
		staticResourceExtension10.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array14;
		int num46;
		object[] array13 = (array14 = new object[(num46 = 0) + 4]);
		array13[0] = label5;
		array13[1] = verticalStackLayout;
		array13[2] = scrollView;
		array13[3] = settingsInterface;
		object obj14;
		xamlServiceProvider7.Add(typeFromHandle10, obj14 = new SimpleValueTargetProvider(array13, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(202, 20)));
		object obj15 = staticResourceExtension23.ProvideValue(xamlServiceProvider7);
		label5.SetValue(VisualElement.StyleProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? obj15 : obj15);
		translateExtension30.Text = "settingsInterface_ChartMinMax";
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding30);
		verticalStackLayout.Children.Add(label5);
		translateExtension31.Text = "settingsInterface_ChartMinMax_VisibleValues";
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
		settingsRadioItem9.SetBinding(SettingsItemBase.TitleProperty, binding31);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "SetChartMinMaxOnlyVisibleArea";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SetChartMinMaxOnlyVisibleArea, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SetChartMinMaxOnlyVisibleArea = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SetChartMinMaxOnlyVisibleArea")
		});
		bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
		bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
		bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
		bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
		bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
		bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
		bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
		bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension20.TypedBinding;
		settingsRadioItem9.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding20);
		staticResourceExtension11.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array16;
		int num47;
		object[] array15 = (array16 = new object[(num47 = 0) + 4]);
		array15[0] = settingsRadioItem9;
		array15[1] = verticalStackLayout;
		array15[2] = scrollView;
		array15[3] = settingsInterface;
		object obj16;
		xamlServiceProvider8.Add(typeFromHandle11, obj16 = new SimpleValueTargetProvider(array15, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(206, 17)));
		object obj17 = staticResourceExtension24.ProvideValue(xamlServiceProvider8);
		settingsRadioItem9.SetValue(SettingsRadioItem.ValueProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
		verticalStackLayout.Children.Add(settingsRadioItem9);
		translateExtension32.Text = "settingsInterface_ChartMinMax_AllValues";
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
		settingsRadioItem10.SetBinding(SettingsItemBase.TitleProperty, binding32);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "SetChartMinMaxOnlyVisibleArea";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SetChartMinMaxOnlyVisibleArea, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SetChartMinMaxOnlyVisibleArea = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SetChartMinMaxOnlyVisibleArea")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension21.TypedBinding;
		settingsRadioItem10.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding21);
		staticResourceExtension12.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array18;
		int num48;
		object[] array17 = (array18 = new object[(num48 = 0) + 4]);
		array17[0] = settingsRadioItem10;
		array17[1] = verticalStackLayout;
		array17[2] = scrollView;
		array17[3] = settingsInterface;
		object obj18;
		xamlServiceProvider9.Add(typeFromHandle12, obj18 = new SimpleValueTargetProvider(array17, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(210, 17)));
		object obj19 = staticResourceExtension25.ProvideValue(xamlServiceProvider9);
		settingsRadioItem10.SetValue(SettingsRadioItem.ValueProperty, (obj19 == null || !typeof(BindingBase).IsAssignableFrom(obj19.GetType())) ? obj19 : obj19);
		verticalStackLayout.Children.Add(settingsRadioItem10);
		staticResourceExtension13.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array20;
		int num49;
		object[] array19 = (array20 = new object[(num49 = 0) + 4]);
		array19[0] = label6;
		array19[1] = verticalStackLayout;
		array19[2] = scrollView;
		array19[3] = settingsInterface;
		object obj20;
		xamlServiceProvider10.Add(typeFromHandle13, obj20 = new SimpleValueTargetProvider(array19, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(214, 20)));
		object obj21 = staticResourceExtension26.ProvideValue(xamlServiceProvider10);
		label6.SetValue(VisualElement.StyleProperty, (obj21 == null || !typeof(BindingBase).IsAssignableFrom(obj21.GetType())) ? obj21 : obj21);
		translateExtension33.Text = "settingsInterface_LiveDataListPageUpdateOnlyVisible";
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding33);
		verticalStackLayout.Children.Add(label6);
		translateExtension34.Text = "settingsInterface_AllSensors_UpdateOnlyVisible";
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
		settingsRadioItem11.SetBinding(SettingsItemBase.TitleProperty, binding34);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "LiveDataListPageUpdateOnlyVisible";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.LiveDataListPageUpdateOnlyVisible, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LiveDataListPageUpdateOnlyVisible = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "LiveDataListPageUpdateOnlyVisible")
		});
		bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
		bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
		bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
		bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
		bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
		bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
		bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
		bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension22.TypedBinding;
		settingsRadioItem11.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding22);
		staticResourceExtension14.Key = "TrueValue";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "TrueValue"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array22;
		int num50;
		object[] array21 = (array22 = new object[(num50 = 0) + 4]);
		array21[0] = settingsRadioItem11;
		array21[1] = verticalStackLayout;
		array21[2] = scrollView;
		array21[3] = settingsInterface;
		object obj22;
		xamlServiceProvider11.Add(typeFromHandle14, obj22 = new SimpleValueTargetProvider(array21, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(218, 17)));
		object obj23 = staticResourceExtension27.ProvideValue(xamlServiceProvider11);
		settingsRadioItem11.SetValue(SettingsRadioItem.ValueProperty, (obj23 == null || !typeof(BindingBase).IsAssignableFrom(obj23.GetType())) ? obj23 : obj23);
		verticalStackLayout.Children.Add(settingsRadioItem11);
		translateExtension35.Text = "settingsInterface_AllSensorsUpdateAllSensors";
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)translateExtension35).ProvideValue((IServiceProvider)null);
		settingsRadioItem12.SetBinding(SettingsItemBase.TitleProperty, binding35);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "LiveDataListPageUpdateOnlyVisible";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.LiveDataListPageUpdateOnlyVisible, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LiveDataListPageUpdateOnlyVisible = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "LiveDataListPageUpdateOnlyVisible")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension23.TypedBinding;
		settingsRadioItem12.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding23);
		staticResourceExtension15.Key = "FalseValue";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "FalseValue"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array24;
		int num51;
		object[] array23 = (array24 = new object[(num51 = 0) + 4]);
		array23[0] = settingsRadioItem12;
		array23[1] = verticalStackLayout;
		array23[2] = scrollView;
		array23[3] = settingsInterface;
		object obj24;
		xamlServiceProvider12.Add(typeFromHandle15, obj24 = new SimpleValueTargetProvider(array23, SettingsRadioItem.ValueProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(222, 17)));
		object obj25 = staticResourceExtension28.ProvideValue(xamlServiceProvider12);
		settingsRadioItem12.SetValue(SettingsRadioItem.ValueProperty, (obj25 == null || !typeof(BindingBase).IsAssignableFrom(obj25.GetType())) ? obj25 : obj25);
		verticalStackLayout.Children.Add(settingsRadioItem12);
		translateExtension36.Text = "settingsInterface_DataRecordLineSplitterTime";
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)translateExtension36).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding36);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(minimumProperty2, result2);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "DataRecordLineSplitterTime";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.DataRecordLineSplitterTime, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DataRecordLineSplitterTime = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DataRecordLineSplitterTime")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding24);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension37.Text = "settingsInterface_CurrentTimeShowSeconds";
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)translateExtension37).ProvideValue((IServiceProvider)null);
		settingsCheckBox8.SetBinding(SettingsItemBase.TitleProperty, binding37);
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "CurrentTimeShowSeconds";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.CurrentTimeShowSeconds, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CurrentTimeShowSeconds = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CurrentTimeShowSeconds")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		settingsCheckBox8.SetBinding(SettingsCheckBox.ValueProperty, typedBinding25);
		verticalStackLayout.Children.Add(settingsCheckBox8);
		translateExtension38.Text = "settingsInterface_ScrollDelaysContentTouches";
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)translateExtension38).ProvideValue((IServiceProvider)null);
		settingsCheckBox9.SetBinding(SettingsItemBase.TitleProperty, binding38);
		onPlatformExtension.iOS = "True";
		onPlatformExtension.Android = "False";
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsCheckBox9, VisualElement.IsVisibleProperty));
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(235, 17)));
		object obj26 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider13);
		settingsCheckBox9.SetValue(VisualElement.IsVisibleProperty, (obj26 == null || !typeof(BindingBase).IsAssignableFrom(obj26.GetType())) ? ((object)(bool)obj26) : obj26);
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "ScrollDelaysContentTouches";
		bindingExtension26.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ScrollDelaysContentTouches, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ScrollDelaysContentTouches = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ScrollDelaysContentTouches")
		});
		bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
		bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
		bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
		bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
		bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
		bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
		bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
		bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
		BindingBase typedBinding26 = bindingExtension26.TypedBinding;
		settingsCheckBox9.SetBinding(SettingsCheckBox.ValueProperty, typedBinding26);
		verticalStackLayout.Children.Add(settingsCheckBox9);
		settingsCheckBox10.SetValue(SettingsItemBase.TitleProperty, "Auto adjust page size");
		onPlatformExtension2.Android = "True";
		onPlatformExtension2.iOS = "False";
		onPlatformExtension2.Default = "False";
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		xamlServiceProvider14.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsCheckBox10, VisualElement.IsVisibleProperty));
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(242, 17)));
		object obj27 = ((IMarkupExtension)onPlatformExtension2).ProvideValue((IServiceProvider)xamlServiceProvider14);
		settingsCheckBox10.SetValue(VisualElement.IsVisibleProperty, (obj27 == null || !typeof(BindingBase).IsAssignableFrom(obj27.GetType())) ? ((object)(bool)obj27) : obj27);
		bindingExtension27.Path = "DroidAutoAdjustableContentPageEnabled";
		bindingExtension27.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DroidAutoAdjustableContentPageEnabled, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DroidAutoAdjustableContentPageEnabled = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DroidAutoAdjustableContentPageEnabled")
		});
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension27.TypedBinding;
		settingsCheckBox10.SetBinding(SettingsCheckBox.ValueProperty, typedBinding27);
		verticalStackLayout.Children.Add(settingsCheckBox10);
		settingsCheckBox11.SetValue(SettingsItemBase.TitleProperty, "Write to log UI size");
		settingsCheckBox11.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		bindingExtension28.Path = "DroidWriteUISizeToLog";
		bindingExtension28.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DroidWriteUISizeToLog, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DroidWriteUISizeToLog = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DroidWriteUISizeToLog")
		});
		bindingExtension28.TypedBinding.Mode = bindingExtension28.Mode;
		bindingExtension28.TypedBinding.Converter = bindingExtension28.Converter;
		bindingExtension28.TypedBinding.ConverterParameter = bindingExtension28.ConverterParameter;
		bindingExtension28.TypedBinding.StringFormat = bindingExtension28.StringFormat;
		bindingExtension28.TypedBinding.Source = bindingExtension28.Source;
		bindingExtension28.TypedBinding.UpdateSourceEventName = bindingExtension28.UpdateSourceEventName;
		bindingExtension28.TypedBinding.FallbackValue = bindingExtension28.FallbackValue;
		bindingExtension28.TypedBinding.TargetNullValue = bindingExtension28.TargetNullValue;
		BindingBase typedBinding28 = bindingExtension28.TypedBinding;
		settingsCheckBox11.SetBinding(SettingsCheckBox.ValueProperty, typedBinding28);
		verticalStackLayout.Children.Add(settingsCheckBox11);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension3.Android = "True";
		onPlatformExtension3.iOS = "False";
		onPlatformExtension3.Default = "False";
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(254, 17)));
		object obj28 = ((IMarkupExtension)onPlatformExtension3).ProvideValue((IServiceProvider)xamlServiceProvider15);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? ((object)(bool)obj28) : obj28);
		staticResourceExtension16.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array26;
		int num52;
		object[] array25 = (array26 = new object[(num52 = 0) + 5]);
		array25[0] = appThemeBindingExtension;
		array25[1] = boxView;
		array25[2] = verticalStackLayout;
		array25[3] = scrollView;
		array25[4] = settingsInterface;
		object obj29;
		xamlServiceProvider16.Add(typeFromHandle16, obj29 = new SimpleValueTargetProvider(array25, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 17)));
		object light = staticResourceExtension29.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension.Light = light;
		staticResourceExtension17.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array28;
		int num53;
		object[] array27 = (array28 = new object[(num53 = 0) + 5]);
		array27[0] = appThemeBindingExtension;
		array27[1] = boxView;
		array27[2] = verticalStackLayout;
		array27[3] = scrollView;
		array27[4] = settingsInterface;
		object obj30;
		xamlServiceProvider17.Add(typeFromHandle17, obj30 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsInterface));
		xamlServiceProvider17.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider17.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 17)));
		object dark = staticResourceExtension30.ProvideValue(xamlServiceProvider17);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		xamlServiceProvider18.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 17)));
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider18);
		boxView.SetBinding(BoxView.ColorProperty, binding39);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsInterface.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
