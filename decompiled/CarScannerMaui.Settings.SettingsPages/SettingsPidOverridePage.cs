using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CarScannerMaui.ABRP;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsPidOverridePage.xaml")]
public class SettingsPidOverridePage : ContentPagePlus, IQueryAttributable
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private Action<IPID> ActionCallback;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPagePlus page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry tbCustomName;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongTextEntry tbCustomShortName;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelNotForCalculated;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker pickerRole;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout panelUnits;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsLongPicker pickerUnits;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsPicker pickerAbrpRole;

	public IPID Pid { get; private set; }

	public SettingsPidOverridePage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsPidOverridePage.xaml.cs", 14);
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsPidOverridePage.xaml.cs", 37);
			InitializeComponent();
			Array values = Enum.GetValues(typeof(Roles));
			pickerRole.ItemsSource = values;
			Array values2 = Enum.GetValues(typeof(ABRPRoles));
			pickerAbrpRole.ItemsSource = values2;
			if (Pid is CalculatedPIDV2)
			{
				panelNotForCalculated.IsVisible = false;
			}
			if (Pid is IPIDFloatValue)
			{
				UnitsHelper.Units[] possibleConversionsForUnit = UnitsHelper.GetPossibleConversionsForUnit(((IPIDFloatValue)Pid).Units);
				if (possibleConversionsForUnit.Length > 1)
				{
					panelUnits.IsVisible = true;
					List<UnitsHelper.Units> list = new List<UnitsHelper.Units>();
					list.Add(UnitsHelper.Units.None);
					list.AddRange(possibleConversionsForUnit);
					pickerUnits.ItemsSource = list;
				}
				else
				{
					panelUnits.IsVisible = false;
				}
			}
			else
			{
				panelUnits.IsVisible = false;
			}
			BindingContext = Pid;
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsPidOverridePage.xaml.cs", 88);
		try
		{
			Pid.CustomName = tbCustomName.Value;
			Pid.CustomShortName = tbCustomShortName.Value;
			ActionCallback?.Invoke(Pid);
		}
		catch (Exception)
		{
		}
		return base.OnBackButtonPressed();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		SettingsPidOverrideNavigationArgs required = NavigationArgumentReader.GetRequired<SettingsPidOverrideNavigationArgs>(query);
		ActionCallback = required.Callback;
		Pid = required.Pid;
		if (Pid != null)
		{
			Title = Pid.OriginalShortName;
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("tbCustomName")]
	[MemberNotNull("tbCustomShortName")]
	[MemberNotNull("panelNotForCalculated")]
	[MemberNotNull("pickerRole")]
	[MemberNotNull("panelUnits")]
	[MemberNotNull("pickerUnits")]
	[MemberNotNull("pickerAbrpRole")]
	private void InitializeComponent()
	{
		BindingExtension bindingExtension = new BindingExtension();
		SkipCyclesIntToPriorityStringConverter value = new SkipCyclesIntToPriorityStringConverter();
		UnitsToStringInvariantConverter value2 = new UnitsToStringInvariantConverter();
		UnitsToStringConverter value3 = new UnitsToStringConverter();
		EnumToIntConverter value4 = new EnumToIntConverter();
		UnitsToIntConverter value5 = new UnitsToIntConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Label label = new Label();
		TranslateExtension translateExtension = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry = new SettingsLongTextEntry();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsLongTextEntry settingsLongTextEntry2 = new SettingsLongTextEntry();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsLabel settingsLabel = new SettingsLabel();
		TranslateExtension translateExtension4 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		Type typeFromHandle = typeof(string);
		string text = "1/1";
		string text2 = "1/2";
		string text3 = "1/3";
		string text4 = "1/4";
		string text5 = "1/5";
		string text6 = "1/6";
		string text7 = "1/7";
		string text8 = "1/8";
		string text9 = "1/9";
		string text10 = "1/10";
		string text11 = "1/15";
		string text12 = "1/20";
		string text13 = "1/25";
		string text14 = "1/50";
		string text15 = "1/75";
		string text16 = "1/100";
		string text17 = "1/150";
		string text18 = "1/200";
		string text19 = "1/250";
		string text20 = "1/300";
		string text21 = "1/400";
		string text22 = "1/500";
		string text23 = "1/750";
		string text24 = "1/1000";
		string[] value6 = new string[24]
		{
			text, text2, text3, text4, text5, text6, text7, text8, text9, text10,
			text11, text12, text13, text14, text15, text16, text17, text18, text19, text20,
			text21, text22, text23, text24
		};
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension5 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsLabel settingsLabel2 = new SettingsLabel();
		TranslateExtension translateExtension6 = new TranslateExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsLabel settingsLabel3 = new SettingsLabel();
		TranslateExtension translateExtension9 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		TranslateExtension translateExtension10 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsLabel settingsLabel4 = new SettingsLabel();
		TranslateExtension translateExtension11 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsPicker settingsPicker3 = new SettingsPicker();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsPidOverridePage settingsPidOverridePage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsPidOverridePage = this) ?? new NameScope());
		NameScope.SetNameScope(settingsPidOverridePage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsPidOverridePage);
		if (settingsPidOverridePage.StyleId == null)
		{
			settingsPidOverridePage.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsLongTextEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("tbCustomName", (object)settingsLongTextEntry);
		if (settingsLongTextEntry.StyleId == null)
		{
			settingsLongTextEntry.StyleId = "tbCustomName";
		}
		settingsLongTextEntry2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("tbCustomShortName", (object)settingsLongTextEntry2);
		if (settingsLongTextEntry2.StyleId == null)
		{
			settingsLongTextEntry2.StyleId = "tbCustomShortName";
		}
		verticalStackLayout.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelNotForCalculated", (object)verticalStackLayout);
		if (verticalStackLayout.StyleId == null)
		{
			verticalStackLayout.StyleId = "panelNotForCalculated";
		}
		settingsLabel.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsLabel2.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerRole", (object)settingsPicker2);
		if (settingsPicker2.StyleId == null)
		{
			settingsPicker2.StyleId = "pickerRole";
		}
		verticalStackLayout2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("panelUnits", (object)verticalStackLayout2);
		if (verticalStackLayout2.StyleId == null)
		{
			verticalStackLayout2.StyleId = "panelUnits";
		}
		settingsLabel3.transientNamescope = nameScope;
		settingsLongPicker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerUnits", (object)settingsLongPicker);
		if (settingsLongPicker.StyleId == null)
		{
			settingsLongPicker.StyleId = "pickerUnits";
		}
		settingsLabel4.transientNamescope = nameScope;
		settingsPicker3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("pickerAbrpRole", (object)settingsPicker3);
		if (settingsPicker3.StyleId == null)
		{
			settingsPicker3.StyleId = "pickerAbrpRole";
		}
		boxView.transientNamescope = nameScope;
		page = settingsPidOverridePage;
		tbCustomName = settingsLongTextEntry;
		tbCustomShortName = settingsLongTextEntry2;
		panelNotForCalculated = verticalStackLayout;
		pickerRole = settingsPicker2;
		panelUnits = verticalStackLayout2;
		pickerUnits = settingsLongPicker;
		pickerAbrpRole = settingsPicker3;
		bindingExtension.Path = "OriginalShortName";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		settingsPidOverridePage.SetBinding(Page.TitleProperty, binding);
		settingsPidOverridePage.Resources.Add("SkipCyclesIntToPriorityStringConverter", value);
		settingsPidOverridePage.Resources.Add("UnitsToStringInvariantConverter", value2);
		settingsPidOverridePage.Resources.Add("UnitsToStringConverter", value3);
		settingsPidOverridePage.Resources.Add("EnumToIntConverter", value4);
		settingsPidOverridePage.Resources.Add("UnitsToIntConverter", value5);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2;
		int num;
		object[] array = (array2 = new object[(num = 0) + 3]);
		array[0] = verticalStackLayout3;
		array[1] = scrollView;
		array[2] = settingsPidOverridePage;
		object obj;
		xamlServiceProvider2.Add(typeFromHandle3, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(27, 30)));
		object obj2 = staticResourceExtension25.ProvideValue(xamlServiceProvider2);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4;
		int num2;
		object[] array3 = (array4 = new object[(num2 = 0) + 4]);
		array3[0] = label;
		array3[1] = verticalStackLayout3;
		array3[2] = scrollView;
		array3[3] = settingsPidOverridePage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle4, obj3 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 20)));
		object obj4 = staticResourceExtension26.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		bindingExtension2.Path = "OriginalName";
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver2.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver2.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver2.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver2.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider4.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver2, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider4);
		label.SetBinding(Label.TextProperty, binding2);
		verticalStackLayout3.Children.Add(label);
		translateExtension.Text = "pid_override_CustomName";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry.SetBinding(SettingsVerticalItemBase.TitleProperty, binding3);
		bindingExtension3.Mode = BindingMode.OneTime;
		bindingExtension3.Path = "CustomName";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver3.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver3.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver3.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver3.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver3.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver3.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver3.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver3.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver3, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider5);
		settingsLongTextEntry.SetBinding(SettingsLongTextEntry.ValueProperty, binding4);
		verticalStackLayout3.Children.Add(settingsLongTextEntry);
		translateExtension2.Text = "pid_override_CustomShortName";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsLongTextEntry2.SetBinding(SettingsVerticalItemBase.TitleProperty, binding5);
		bindingExtension4.Mode = BindingMode.OneTime;
		bindingExtension4.Path = "CustomShortName";
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
		xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver4.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver4.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver4.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver4.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver4.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver4.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver4.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver4.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver4.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver4.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider6.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver4, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider6);
		settingsLongTextEntry2.SetBinding(SettingsLongTextEntry.ValueProperty, binding6);
		verticalStackLayout3.Children.Add(settingsLongTextEntry2);
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array6;
		int num3;
		object[] array5 = (array6 = new object[(num3 = 0) + 4]);
		array5[0] = verticalStackLayout;
		array5[1] = verticalStackLayout3;
		array5[2] = scrollView;
		array5[3] = settingsPidOverridePage;
		object obj5;
		xamlServiceProvider7.Add(typeFromHandle8, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(37, 65)));
		object obj6 = staticResourceExtension27.ProvideValue(xamlServiceProvider7);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "pid_override_DefaultPriority";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsLabel.SetBinding(SettingsItemBase.TitleProperty, binding7);
		staticResourceExtension4.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array8;
		int num4;
		object[] array7 = (array8 = new object[(num4 = 0) + 6]);
		array7[0] = appThemeBindingExtension;
		array7[1] = settingsLabel;
		array7[2] = verticalStackLayout;
		array7[3] = verticalStackLayout3;
		array7[4] = scrollView;
		array7[5] = settingsPidOverridePage;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle9, obj7 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
		object light = staticResourceExtension28.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension.Light = light;
		staticResourceExtension5.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10;
		int num5;
		object[] array9 = (array10 = new object[(num5 = 0) + 6]);
		array9[0] = appThemeBindingExtension;
		array9[1] = settingsLabel;
		array9[2] = verticalStackLayout;
		array9[3] = verticalStackLayout3;
		array9[4] = scrollView;
		array9[5] = settingsPidOverridePage;
		object obj8;
		xamlServiceProvider9.Add(typeFromHandle10, obj8 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
		object dark = staticResourceExtension29.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsLabel, SettingsLabel.ValueFontColorProperty));
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 21)));
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
		settingsLabel.SetBinding(SettingsLabel.ValueFontColorProperty, binding8);
		bindingExtension5.Mode = BindingMode.TwoWay;
		staticResourceExtension6.Key = "SkipCyclesIntToPriorityStringConverter";
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension
		{
			Key = "SkipCyclesIntToPriorityStringConverter"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array12;
		int num6;
		object[] array11 = (array12 = new object[(num6 = 0) + 6]);
		array11[0] = bindingExtension5;
		array11[1] = settingsLabel;
		array11[2] = verticalStackLayout;
		array11[3] = verticalStackLayout3;
		array11[4] = scrollView;
		array11[5] = settingsPidOverridePage;
		object obj9;
		xamlServiceProvider11.Add(typeFromHandle11, obj9 = new SimpleValueTargetProvider(array11, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 21)));
		object converter = staticResourceExtension30.ProvideValue(xamlServiceProvider11);
		bindingExtension5.Converter = (IValueConverter)converter;
		bindingExtension5.Path = "OriginalSkipCycles";
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
		xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver5.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver5.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver5.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver5.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver5.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver5.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver5.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver5.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver5.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver5.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider12.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver5, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider12);
		settingsLabel.SetBinding(SettingsLabel.ValueProperty, binding9);
		verticalStackLayout.Children.Add(settingsLabel);
		translateExtension4.Text = "pid_override_Priority";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension6.Mode = BindingMode.TwoWay;
		staticResourceExtension7.Key = "SkipCyclesIntToPriorityStringConverter";
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension
		{
			Key = "SkipCyclesIntToPriorityStringConverter"
		};
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array14;
		int num7;
		object[] array13 = (array14 = new object[(num7 = 0) + 6]);
		array13[0] = bindingExtension6;
		array13[1] = settingsPicker;
		array13[2] = verticalStackLayout;
		array13[3] = verticalStackLayout3;
		array13[4] = scrollView;
		array13[5] = settingsPidOverridePage;
		object obj10;
		xamlServiceProvider13.Add(typeFromHandle13, obj10 = new SimpleValueTargetProvider(array13, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider13.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 99)));
		object converter2 = staticResourceExtension31.ProvideValue(xamlServiceProvider13);
		bindingExtension6.Converter = (IValueConverter)converter2;
		bindingExtension6.Path = "CustomSkipCycles";
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
		xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver6.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver6.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver6.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver6.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver6.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver6.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver6.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver6.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver6.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver6.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider14.Add(typeFromHandle14, new XamlTypeResolver(xmlNamespaceResolver6, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider14);
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, binding11);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, value6);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension5.Text = "pid_override_DefaultRole";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsLabel2.SetBinding(SettingsItemBase.TitleProperty, binding12);
		staticResourceExtension8.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array16;
		int num8;
		object[] array15 = (array16 = new object[(num8 = 0) + 6]);
		array15[0] = appThemeBindingExtension2;
		array15[1] = settingsLabel2;
		array15[2] = verticalStackLayout;
		array15[3] = verticalStackLayout3;
		array15[4] = scrollView;
		array15[5] = settingsPidOverridePage;
		object obj11;
		xamlServiceProvider15.Add(typeFromHandle15, obj11 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 21)));
		object light2 = staticResourceExtension32.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension2.Light = light2;
		staticResourceExtension9.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array18;
		int num9;
		object[] array17 = (array18 = new object[(num9 = 0) + 6]);
		array17[0] = appThemeBindingExtension2;
		array17[1] = settingsLabel2;
		array17[2] = verticalStackLayout;
		array17[3] = verticalStackLayout3;
		array17[4] = scrollView;
		array17[5] = settingsPidOverridePage;
		object obj12;
		xamlServiceProvider16.Add(typeFromHandle16, obj12 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 21)));
		object dark2 = staticResourceExtension33.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension2.Dark = dark2;
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		xamlServiceProvider17.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsLabel2, SettingsLabel.ValueFontColorProperty));
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(77, 21)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider17);
		settingsLabel2.SetBinding(SettingsLabel.ValueFontColorProperty, binding13);
		bindingExtension7.Mode = BindingMode.OneWay;
		bindingExtension7.Path = "OriginalRole";
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver7 = new XmlNamespaceResolver();
		xmlNamespaceResolver7.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver7.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver7.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver7.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver7.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver7.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver7.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver7.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver7.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver7.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver7.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver7.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver7.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider18.Add(typeFromHandle17, new XamlTypeResolver(xmlNamespaceResolver7, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)bindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider18);
		settingsLabel2.SetBinding(SettingsLabel.ValueProperty, binding14);
		verticalStackLayout.Children.Add(settingsLabel2);
		translateExtension6.Text = "PidEditor_OverrideRole";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding15);
		translateExtension7.Text = "PidEditor_DontTouchRoles";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.DescriptionProperty, binding16);
		staticResourceExtension10.Key = "DarkError";
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array20;
		int num10;
		object[] array19 = (array20 = new object[(num10 = 0) + 6]);
		array19[0] = appThemeBindingExtension3;
		array19[1] = settingsPicker2;
		array19[2] = verticalStackLayout;
		array19[3] = verticalStackLayout3;
		array19[4] = scrollView;
		array19[5] = settingsPidOverridePage;
		object obj13;
		xamlServiceProvider19.Add(typeFromHandle18, obj13 = new SimpleValueTargetProvider(array19, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 21)));
		object dark3 = staticResourceExtension34.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension3.Dark = dark3;
		staticResourceExtension11.Key = "LightError";
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array22;
		int num11;
		object[] array21 = (array22 = new object[(num11 = 0) + 6]);
		array21[0] = appThemeBindingExtension3;
		array21[1] = settingsPicker2;
		array21[2] = verticalStackLayout;
		array21[3] = verticalStackLayout3;
		array21[4] = scrollView;
		array21[5] = settingsPidOverridePage;
		object obj14;
		xamlServiceProvider20.Add(typeFromHandle19, obj14 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 21)));
		object light3 = staticResourceExtension35.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension3.Light = light3;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsPicker2, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(85, 21)));
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider21);
		settingsPicker2.SetBinding(SettingsItemBase.DescriptionColorProperty, binding17);
		settingsPicker2.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension8.Mode = BindingMode.TwoWay;
		staticResourceExtension12.Key = "EnumToIntConverter";
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension
		{
			Key = "EnumToIntConverter"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array24;
		int num12;
		object[] array23 = (array24 = new object[(num12 = 0) + 6]);
		array23[0] = bindingExtension8;
		array23[1] = settingsPicker2;
		array23[2] = verticalStackLayout;
		array23[3] = verticalStackLayout3;
		array23[4] = scrollView;
		array23[5] = settingsPidOverridePage;
		object obj15;
		xamlServiceProvider22.Add(typeFromHandle20, obj15 = new SimpleValueTargetProvider(array23, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 21)));
		object converter3 = staticResourceExtension36.ProvideValue(xamlServiceProvider22);
		bindingExtension8.Converter = (IValueConverter)converter3;
		bindingExtension8.Path = "CustomRole";
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver8 = new XmlNamespaceResolver();
		xmlNamespaceResolver8.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver8.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver8.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver8.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver8.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver8.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver8.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver8.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver8.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver8.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver8.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver8.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver8.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider23.Add(typeFromHandle21, new XamlTypeResolver(xmlNamespaceResolver8, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)bindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider23);
		settingsPicker2.SetBinding(SettingsPicker.SelectedIndexProperty, binding18);
		verticalStackLayout.Children.Add(settingsPicker2);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		staticResourceExtension13.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array26;
		int num13;
		object[] array25 = (array26 = new object[(num13 = 0) + 4]);
		array25[0] = verticalStackLayout2;
		array25[1] = verticalStackLayout3;
		array25[2] = scrollView;
		array25[3] = settingsPidOverridePage;
		object obj16;
		xamlServiceProvider24.Add(typeFromHandle22, obj16 = new SimpleValueTargetProvider(array25, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(90, 54)));
		object obj17 = staticResourceExtension37.ProvideValue(xamlServiceProvider24);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? obj17 : obj17);
		translateExtension8.Text = "pid_override_DefaultUnits";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		settingsLabel3.SetBinding(SettingsItemBase.TitleProperty, binding19);
		staticResourceExtension14.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array28;
		int num14;
		object[] array27 = (array28 = new object[(num14 = 0) + 6]);
		array27[0] = appThemeBindingExtension4;
		array27[1] = settingsLabel3;
		array27[2] = verticalStackLayout2;
		array27[3] = verticalStackLayout3;
		array27[4] = scrollView;
		array27[5] = settingsPidOverridePage;
		object obj18;
		xamlServiceProvider25.Add(typeFromHandle23, obj18 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider25.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider25.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 21)));
		object light4 = staticResourceExtension38.ProvideValue(xamlServiceProvider25);
		appThemeBindingExtension4.Light = light4;
		staticResourceExtension15.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array30;
		int num15;
		object[] array29 = (array30 = new object[(num15 = 0) + 6]);
		array29[0] = appThemeBindingExtension4;
		array29[1] = settingsLabel3;
		array29[2] = verticalStackLayout2;
		array29[3] = verticalStackLayout3;
		array29[4] = scrollView;
		array29[5] = settingsPidOverridePage;
		object obj19;
		xamlServiceProvider26.Add(typeFromHandle24, obj19 = new SimpleValueTargetProvider(array29, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 21)));
		object dark4 = staticResourceExtension39.ProvideValue(xamlServiceProvider26);
		appThemeBindingExtension4.Dark = dark4;
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		xamlServiceProvider27.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsLabel3, SettingsLabel.ValueFontColorProperty));
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(93, 21)));
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider27);
		settingsLabel3.SetBinding(SettingsLabel.ValueFontColorProperty, binding20);
		staticResourceExtension16.Key = "UnitsToStringConverter";
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension
		{
			Key = "UnitsToStringConverter"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array32;
		int num16;
		object[] array31 = (array32 = new object[(num16 = 0) + 6]);
		array31[0] = bindingExtension9;
		array31[1] = settingsLabel3;
		array31[2] = verticalStackLayout2;
		array31[3] = verticalStackLayout3;
		array31[4] = scrollView;
		array31[5] = settingsPidOverridePage;
		object obj20;
		xamlServiceProvider28.Add(typeFromHandle25, obj20 = new SimpleValueTargetProvider(array31, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(95, 21)));
		object converter4 = staticResourceExtension40.ProvideValue(xamlServiceProvider28);
		bindingExtension9.Converter = (IValueConverter)converter4;
		bindingExtension9.Path = "Units";
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver9 = new XmlNamespaceResolver();
		xmlNamespaceResolver9.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver9.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver9.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver9.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver9.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver9.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver9.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver9.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver9.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver9.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver9.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver9.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver9.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider29.Add(typeFromHandle26, new XamlTypeResolver(xmlNamespaceResolver9, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)bindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider29);
		settingsLabel3.SetBinding(SettingsLabel.ValueProperty, binding21);
		verticalStackLayout2.Children.Add(settingsLabel3);
		translateExtension9.Text = "pid_override_Units";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding22);
		staticResourceExtension17.Key = "UnitsToStringInvariantConverter";
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension
		{
			Key = "UnitsToStringInvariantConverter"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array34;
		int num17;
		object[] array33 = (array34 = new object[(num17 = 0) + 5]);
		array33[0] = settingsLongPicker;
		array33[1] = verticalStackLayout2;
		array33[2] = verticalStackLayout3;
		array33[3] = scrollView;
		array33[4] = settingsPidOverridePage;
		object obj21;
		xamlServiceProvider30.Add(typeFromHandle27, obj21 = new SimpleValueTargetProvider(array33, SettingsLongPicker.ItemDisplayConverterProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(99, 21)));
		object obj22 = staticResourceExtension41.ProvideValue(xamlServiceProvider30);
		settingsLongPicker.SetValue(SettingsLongPicker.ItemDisplayConverterProperty, (obj22 == null || !typeof(BindingBase).IsAssignableFrom(obj22.GetType())) ? obj22 : obj22);
		settingsLongPicker.SetValue(SettingsLongPicker.ItemDisplayPropertyProperty, ".");
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "CustomUnit";
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver10 = new XmlNamespaceResolver();
		xmlNamespaceResolver10.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver10.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver10.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver10.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver10.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver10.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver10.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver10.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver10.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver10.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver10.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver10.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver10.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider31.Add(typeFromHandle28, new XamlTypeResolver(xmlNamespaceResolver10, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)bindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider31);
		settingsLongPicker.SetBinding(SettingsLongPicker.ValueProperty, binding23);
		verticalStackLayout2.Children.Add(settingsLongPicker);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		translateExtension10.Text = "pid_override_AbrpRole";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsLabel4.SetBinding(SettingsItemBase.TitleProperty, binding24);
		staticResourceExtension18.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array36;
		int num18;
		object[] array35 = (array36 = new object[(num18 = 0) + 5]);
		array35[0] = appThemeBindingExtension5;
		array35[1] = settingsLabel4;
		array35[2] = verticalStackLayout3;
		array35[3] = scrollView;
		array35[4] = settingsPidOverridePage;
		object obj23;
		xamlServiceProvider32.Add(typeFromHandle29, obj23 = new SimpleValueTargetProvider(array35, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 17)));
		object light5 = staticResourceExtension42.ProvideValue(xamlServiceProvider32);
		appThemeBindingExtension5.Light = light5;
		staticResourceExtension19.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array38;
		int num19;
		object[] array37 = (array38 = new object[(num19 = 0) + 5]);
		array37[0] = appThemeBindingExtension5;
		array37[1] = settingsLabel4;
		array37[2] = verticalStackLayout3;
		array37[3] = scrollView;
		array37[4] = settingsPidOverridePage;
		object obj24;
		xamlServiceProvider33.Add(typeFromHandle30, obj24 = new SimpleValueTargetProvider(array37, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider33.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider33.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 17)));
		object dark5 = staticResourceExtension43.ProvideValue(xamlServiceProvider33);
		appThemeBindingExtension5.Dark = dark5;
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		xamlServiceProvider34.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsLabel4, SettingsLabel.ValueFontColorProperty));
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(108, 17)));
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider34);
		settingsLabel4.SetBinding(SettingsLabel.ValueFontColorProperty, binding25);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "OriginalAbrpRole";
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver11 = new XmlNamespaceResolver();
		xmlNamespaceResolver11.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver11.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver11.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver11.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver11.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver11.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver11.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver11.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver11.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver11.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver11.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver11.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver11.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider35.Add(typeFromHandle31, new XamlTypeResolver(xmlNamespaceResolver11, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)bindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider35);
		settingsLabel4.SetBinding(SettingsLabel.ValueProperty, binding26);
		verticalStackLayout3.Children.Add(settingsLabel4);
		translateExtension11.Text = "PidEditor_OverrideAbrpRole";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsPicker3.SetBinding(SettingsItemBase.TitleProperty, binding27);
		staticResourceExtension20.Key = "DarkError";
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension
		{
			Key = "DarkError"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array40;
		int num20;
		object[] array39 = (array40 = new object[(num20 = 0) + 5]);
		array39[0] = appThemeBindingExtension6;
		array39[1] = settingsPicker3;
		array39[2] = verticalStackLayout3;
		array39[3] = scrollView;
		array39[4] = settingsPidOverridePage;
		object obj25;
		xamlServiceProvider36.Add(typeFromHandle32, obj25 = new SimpleValueTargetProvider(array39, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 17)));
		object dark6 = staticResourceExtension44.ProvideValue(xamlServiceProvider36);
		appThemeBindingExtension6.Dark = dark6;
		staticResourceExtension21.Key = "LightError";
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension
		{
			Key = "LightError"
		};
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array42;
		int num21;
		object[] array41 = (array42 = new object[(num21 = 0) + 5]);
		array41[0] = appThemeBindingExtension6;
		array41[1] = settingsPicker3;
		array41[2] = verticalStackLayout3;
		array41[3] = scrollView;
		array41[4] = settingsPidOverridePage;
		object obj26;
		xamlServiceProvider37.Add(typeFromHandle33, obj26 = new SimpleValueTargetProvider(array41, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider37.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider37.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 17)));
		object light6 = staticResourceExtension45.ProvideValue(xamlServiceProvider37);
		appThemeBindingExtension6.Light = light6;
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		xamlServiceProvider38.Add(typeof(IProvideValueTarget), new ValueTargetProvider(settingsPicker3, SettingsItemBase.DescriptionColorProperty));
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(114, 17)));
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider38);
		settingsPicker3.SetBinding(SettingsItemBase.DescriptionColorProperty, binding28);
		settingsPicker3.SetValue(SettingsItemBase.DescriptionFontAttributesProperty, FontAttributes.Bold);
		bindingExtension12.Mode = BindingMode.TwoWay;
		staticResourceExtension22.Key = "EnumToIntConverter";
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension
		{
			Key = "EnumToIntConverter"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array44;
		int num22;
		object[] array43 = (array44 = new object[(num22 = 0) + 5]);
		array43[0] = bindingExtension12;
		array43[1] = settingsPicker3;
		array43[2] = verticalStackLayout3;
		array43[3] = scrollView;
		array43[4] = settingsPidOverridePage;
		object obj27;
		xamlServiceProvider39.Add(typeFromHandle34, obj27 = new SimpleValueTargetProvider(array43, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(117, 17)));
		object converter5 = staticResourceExtension46.ProvideValue(xamlServiceProvider39);
		bindingExtension12.Converter = (IValueConverter)converter5;
		bindingExtension12.Path = "CustomAbrpRole";
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver12 = new XmlNamespaceResolver();
		xmlNamespaceResolver12.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver12.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver12.Add("System", "clr-namespace:System;assembly=netstandard");
		xmlNamespaceResolver12.Add("appmodel", "clr-namespace:Microsoft.Maui.ApplicationModel;assembly=Microsoft.Maui.Essentials");
		xmlNamespaceResolver12.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver12.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver12.Add("dash", "clr-namespace:CarScannerMaui.Dashboard");
		xmlNamespaceResolver12.Add("local", "clr-namespace:CarScannerMaui");
		xmlNamespaceResolver12.Add("obd2", "clr-namespace:CarScannerMaui.OBD2");
		xmlNamespaceResolver12.Add("pids", "clr-namespace:CarScannerMaui.OBD2.PIDS");
		xmlNamespaceResolver12.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver12.Add("settings_pages", "clr-namespace:CarScannerMaui.Settings.SettingsPages");
		xmlNamespaceResolver12.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider40.Add(typeFromHandle35, new XamlTypeResolver(xmlNamespaceResolver12, typeof(SettingsPidOverridePage).Assembly));
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)bindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider40);
		settingsPicker3.SetBinding(SettingsPicker.SelectedIndexProperty, binding29);
		verticalStackLayout3.Children.Add(settingsPicker3);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		xamlServiceProvider41.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(121, 17)));
		object obj28 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider41);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj28 == null || !typeof(BindingBase).IsAssignableFrom(obj28.GetType())) ? ((object)(bool)obj28) : obj28);
		staticResourceExtension23.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array46;
		int num23;
		object[] array45 = (array46 = new object[(num23 = 0) + 5]);
		array45[0] = appThemeBindingExtension7;
		array45[1] = boxView;
		array45[2] = verticalStackLayout3;
		array45[3] = scrollView;
		array45[4] = settingsPidOverridePage;
		object obj29;
		xamlServiceProvider42.Add(typeFromHandle36, obj29 = new SimpleValueTargetProvider(array45, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj29);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj29);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 17)));
		object light7 = staticResourceExtension47.ProvideValue(xamlServiceProvider42);
		appThemeBindingExtension7.Light = light7;
		staticResourceExtension24.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array48;
		int num24;
		object[] array47 = (array48 = new object[(num24 = 0) + 5]);
		array47[0] = appThemeBindingExtension7;
		array47[1] = boxView;
		array47[2] = verticalStackLayout3;
		array47[3] = scrollView;
		array47[4] = settingsPidOverridePage;
		object obj30;
		xamlServiceProvider43.Add(typeFromHandle37, obj30 = new SimpleValueTargetProvider(array47, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsPidOverridePage));
		xamlServiceProvider43.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider43.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 17)));
		object dark7 = staticResourceExtension48.ProvideValue(xamlServiceProvider43);
		appThemeBindingExtension7.Dark = dark7;
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		xamlServiceProvider44.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(124, 17)));
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider44);
		boxView.SetBinding(BoxView.ColorProperty, binding30);
		verticalStackLayout3.Children.Add(boxView);
		scrollView.Content = verticalStackLayout3;
		settingsPidOverridePage.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
