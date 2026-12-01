using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsConnectionELM327Advanced.xaml")]
public class SettingsConnectionELM327Advanced : ContentPage
{
	private volatile bool wasLoaded;

	private volatile bool loadStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	public SettingsConnectionELM327Advanced()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnectionELM327Advanced.xaml.cs", 9);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsAdapter_btnAdvancedElm327");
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
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		SharedSettings current = SharedSettings.Current;
		ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid connectionTypeToBTVisibleBoolConverterOnlyForAndroid = new ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid();
		ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid connectionTypeToWiFiVisibleBoolConverterOnlyAndroid = new ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid();
		ConnectionTypeToBTLEVisibleBoolConverter connectionTypeToBTLEVisibleBoolConverter = new ConnectionTypeToBTLEVisibleBoolConverter();
		BoolToNegativeConverter value = new BoolToNegativeConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension6 = new TranslateExtension();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		ReadPartialErrorActions readPartialErrorActions = ReadPartialErrorActions.FullReset;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		ReadPartialErrorActions readPartialErrorActions2 = ReadPartialErrorActions.Ignore;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		ReadPartialErrorActions readPartialErrorActions3 = ReadPartialErrorActions.ResetConnection;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		AndroidWiFiConnectionModes androidWiFiConnectionModes = AndroidWiFiConnectionModes.Auto;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		BindingExtension bindingExtension14 = new BindingExtension();
		AndroidWiFiConnectionModes androidWiFiConnectionModes2 = AndroidWiFiConnectionModes.ModernBind;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		BindingExtension bindingExtension15 = new BindingExtension();
		AndroidWiFiConnectionModes androidWiFiConnectionModes3 = AndroidWiFiConnectionModes.LegacyBind;
		SettingsRadioItem settingsRadioItem6 = new SettingsRadioItem();
		BindingExtension bindingExtension16 = new BindingExtension();
		AndroidWiFiConnectionModes androidWiFiConnectionModes4 = AndroidWiFiConnectionModes.ModernDontBind;
		SettingsRadioItem settingsRadioItem7 = new SettingsRadioItem();
		BindingExtension bindingExtension17 = new BindingExtension();
		AndroidWiFiConnectionModes androidWiFiConnectionModes5 = AndroidWiFiConnectionModes.LegacyDontBind;
		SettingsRadioItem settingsRadioItem8 = new SettingsRadioItem();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		TranslateExtension translateExtension17 = new TranslateExtension();
		List<string> androidConnectionMethods = StaticLists.AndroidConnectionMethods;
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension19 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension21 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsConnectionELM327Advanced settingsConnectionELM327Advanced;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsConnectionELM327Advanced = this) ?? new NameScope());
		NameScope.SetNameScope(settingsConnectionELM327Advanced, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsConnectionELM327Advanced);
		if (settingsConnectionELM327Advanced.StyleId == null)
		{
			settingsConnectionELM327Advanced.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsRadioItem6.transientNamescope = nameScope;
		settingsRadioItem7.transientNamescope = nameScope;
		settingsRadioItem8.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		page = settingsConnectionELM327Advanced;
		translateExtension.Text = "settingsAdapter_btnAdvancedElm327";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsConnectionELM327Advanced.SetBinding(Page.TitleProperty, binding);
		settingsConnectionELM327Advanced.SetValue(BindableObject.BindingContextProperty, current);
		settingsConnectionELM327Advanced.Resources.Add("ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid", connectionTypeToBTVisibleBoolConverterOnlyForAndroid);
		settingsConnectionELM327Advanced.Resources.Add("ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid", connectionTypeToWiFiVisibleBoolConverterOnlyAndroid);
		settingsConnectionELM327Advanced.Resources.Add("ConnectionTypeToBTLEVisibleBoolConverter", connectionTypeToBTLEVisibleBoolConverter);
		settingsConnectionELM327Advanced.Resources.Add("BoolToNegativeConverter", value);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout4;
		array[1] = scrollView;
		array[2] = settingsConnectionELM327Advanced;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 30)));
		object obj2 = staticResourceExtension15.ProvideValue(xamlServiceProvider);
		verticalStackLayout4.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "settingElm327Adv_ShowBadELMWarning";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "ShowBadELMWarning";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowBadELMWarning, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowBadELMWarning = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowBadELMWarning")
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
		verticalStackLayout4.Children.Add(settingsCheckBox);
		translateExtension3.Text = "settingElm327Adv_IOTimeout";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding3);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty maximumProperty = SettingsNumericEntry.MaximumProperty;
		decimal.TryParse("60", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(maximumProperty, result);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry.SetValue(minimumProperty, result2);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "IOTimeout";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.IOTimeout, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IOTimeout = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "IOTimeout")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding2);
		verticalStackLayout4.Children.Add(settingsNumericEntry);
		translateExtension4.Text = "settingElm327Adv_SendAZTATE";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "SendATZATE";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SendATZATE, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SendATZATE = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SendATZATE")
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
		settingsCheckBox2.SetBinding(SettingsCheckBox.ValueProperty, typedBinding3);
		verticalStackLayout4.Children.Add(settingsCheckBox2);
		translateExtension5.Text = "settingElm327Adv_NoDelayConnection";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "NoDelayELM327Init";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.NoDelayELM327Init, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.NoDelayELM327Init = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "NoDelayELM327Init")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding4);
		verticalStackLayout4.Children.Add(settingsCheckBox3);
		translateExtension6.Text = "settingElm327Adv_ELM327ConnectionAttempts";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding6);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		translateExtension7.Text = "settingElm327Adv_ELM327ConnectionAttempts_Hint";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.DescriptionProperty, binding7);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result3);
		settingsNumericEntry2.SetValue(minimumProperty2, result3);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "ELM327ConnectionAttempts";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.ELM327ConnectionAttempts, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ELM327ConnectionAttempts = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ELM327ConnectionAttempts")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding5);
		verticalStackLayout4.Children.Add(settingsNumericEntry2);
		staticResourceExtension2.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = verticalStackLayout;
		array2[1] = verticalStackLayout4;
		array2[2] = scrollView;
		array2[3] = settingsConnectionELM327Advanced;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(44, 34)));
		object obj4 = staticResourceExtension16.ProvideValue(xamlServiceProvider2);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = label;
		array3[1] = verticalStackLayout;
		array3[2] = verticalStackLayout4;
		array3[3] = scrollView;
		array3[4] = settingsConnectionELM327Advanced;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 24)));
		object obj6 = staticResourceExtension17.ProvideValue(xamlServiceProvider3);
		label.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension8.Text = "settingElm327Adv_ReadPartialErrorAction";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout.Children.Add(label);
		translateExtension9.Text = "settingElm327Adv_ReadPartialErrorAction_FullReset";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "ReadPartialErrorAction";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, ReadPartialErrorActions>((SharedSettings P_0) => (P_0 != null) ? (P_0.ReadPartialErrorAction, true) : default((ReadPartialErrorActions, bool)), (SharedSettings P_0, ReadPartialErrorActions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReadPartialErrorAction = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ReadPartialErrorAction")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding6);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, readPartialErrorActions);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension10.Text = "settingElm327Adv_ReadPartialErrorAction_Ignore";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "ReadPartialErrorAction";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, ReadPartialErrorActions>((SharedSettings P_0) => (P_0 != null) ? (P_0.ReadPartialErrorAction, true) : default((ReadPartialErrorActions, bool)), (SharedSettings P_0, ReadPartialErrorActions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReadPartialErrorAction = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ReadPartialErrorAction")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, readPartialErrorActions2);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension11.Text = "settingElm327Adv_ReadPartialErrorAction_ResetConnection";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "ReadPartialErrorAction";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, ReadPartialErrorActions>((SharedSettings P_0) => (P_0 != null) ? (P_0.ReadPartialErrorAction, true) : default((ReadPartialErrorActions, bool)), (SharedSettings P_0, ReadPartialErrorActions P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReadPartialErrorAction = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ReadPartialErrorAction")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding8);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, readPartialErrorActions3);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		verticalStackLayout4.Children.Add(verticalStackLayout);
		translateExtension12.Text = "settingElm327Adv_NoDataLimit";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding12);
		settingsNumericEntry3.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty3 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result4);
		settingsNumericEntry3.SetValue(minimumProperty3, result4);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "NoDataLimit";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.NoDataLimit, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.NoDataLimit = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "NoDataLimit")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding9);
		verticalStackLayout4.Children.Add(settingsNumericEntry3);
		translateExtension13.Text = "settingElm327Adv_SendDelay";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding13);
		settingsNumericEntry4.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension10.Path = "ShowExperimental";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ShowExperimental = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsNumericEntry4.SetBinding(VisualElement.IsVisibleProperty, typedBinding10);
		BindableProperty minimumProperty4 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result5);
		settingsNumericEntry4.SetValue(minimumProperty4, result5);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "SendDelay";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.SendDelay, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SendDelay = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SendDelay")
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding11);
		verticalStackLayout4.Children.Add(settingsNumericEntry4);
		bindingExtension12.Mode = BindingMode.OneWay;
		staticResourceExtension4.Key = "ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid";
		bindingExtension12.Converter = connectionTypeToWiFiVisibleBoolConverterOnlyAndroid;
		bindingExtension12.Path = "ConnectionType";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding12);
		staticResourceExtension5.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = verticalStackLayout2;
		array4[1] = verticalStackLayout4;
		array4[2] = scrollView;
		array4[3] = settingsConnectionELM327Advanced;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 164)));
		object obj8 = staticResourceExtension18.ProvideValue(xamlServiceProvider4);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = label2;
		array5[1] = verticalStackLayout2;
		array5[2] = verticalStackLayout4;
		array5[3] = scrollView;
		array5[4] = settingsConnectionELM327Advanced;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(76, 24)));
		object obj10 = staticResourceExtension19.ProvideValue(xamlServiceProvider5);
		label2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension14.Text = "settingElm327Adv_droid_WiFiMode";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding14);
		verticalStackLayout2.Children.Add(label2);
		translateExtension15.Text = "common_SelectAutomatically";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding15);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "AndroidWiFiMode";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, AndroidWiFiConnectionModes>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidWiFiMode, true) : default((AndroidWiFiConnectionModes, bool)), (SharedSettings P_0, AndroidWiFiConnectionModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidWiFiMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidWiFiMode")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding13);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, androidWiFiConnectionModes);
		verticalStackLayout2.Children.Add(settingsRadioItem4);
		settingsRadioItem5.SetValue(SettingsItemBase.TitleProperty, "Modern (bind)");
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "AndroidWiFiMode";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, AndroidWiFiConnectionModes>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidWiFiMode, true) : default((AndroidWiFiConnectionModes, bool)), (SharedSettings P_0, AndroidWiFiConnectionModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidWiFiMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidWiFiMode")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding14);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, androidWiFiConnectionModes2);
		verticalStackLayout2.Children.Add(settingsRadioItem5);
		settingsRadioItem6.SetValue(SettingsItemBase.TitleProperty, "Legacy (bind)");
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "AndroidWiFiMode";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, AndroidWiFiConnectionModes>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidWiFiMode, true) : default((AndroidWiFiConnectionModes, bool)), (SharedSettings P_0, AndroidWiFiConnectionModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidWiFiMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidWiFiMode")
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
		settingsRadioItem6.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding15);
		settingsRadioItem6.SetValue(SettingsRadioItem.ValueProperty, androidWiFiConnectionModes3);
		verticalStackLayout2.Children.Add(settingsRadioItem6);
		settingsRadioItem7.SetValue(SettingsItemBase.TitleProperty, "Modern (don't bind)");
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "AndroidWiFiMode";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, AndroidWiFiConnectionModes>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidWiFiMode, true) : default((AndroidWiFiConnectionModes, bool)), (SharedSettings P_0, AndroidWiFiConnectionModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidWiFiMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidWiFiMode")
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
		settingsRadioItem7.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding16);
		settingsRadioItem7.SetValue(SettingsRadioItem.ValueProperty, androidWiFiConnectionModes4);
		verticalStackLayout2.Children.Add(settingsRadioItem7);
		settingsRadioItem8.SetValue(SettingsItemBase.TitleProperty, "Legacy (don't bind)");
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "AndroidWiFiMode";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, AndroidWiFiConnectionModes>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidWiFiMode, true) : default((AndroidWiFiConnectionModes, bool)), (SharedSettings P_0, AndroidWiFiConnectionModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidWiFiMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidWiFiMode")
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
		settingsRadioItem8.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding17);
		settingsRadioItem8.SetValue(SettingsRadioItem.ValueProperty, androidWiFiConnectionModes5);
		verticalStackLayout2.Children.Add(settingsRadioItem8);
		verticalStackLayout4.Children.Add(verticalStackLayout2);
		bindingExtension18.Mode = BindingMode.OneWay;
		staticResourceExtension7.Key = "ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid";
		bindingExtension18.Converter = connectionTypeToBTVisibleBoolConverterOnlyForAndroid;
		bindingExtension18.Path = "ConnectionType";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		verticalStackLayout3.SetBinding(VisualElement.IsVisibleProperty, typedBinding18);
		staticResourceExtension8.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = verticalStackLayout3;
		array6[1] = verticalStackLayout4;
		array6[2] = scrollView;
		array6[3] = settingsConnectionELM327Advanced;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(103, 165)));
		object obj12 = staticResourceExtension20.ProvideValue(xamlServiceProvider6);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		staticResourceExtension9.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = label3;
		array7[1] = verticalStackLayout3;
		array7[2] = verticalStackLayout4;
		array7[3] = scrollView;
		array7[4] = settingsConnectionELM327Advanced;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(104, 24)));
		object obj14 = staticResourceExtension21.ProvideValue(xamlServiceProvider7);
		label3.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		label3.SetValue(Label.TextProperty, "Bluetooth");
		verticalStackLayout3.Children.Add(label3);
		translateExtension16.Text = "settingElm327Adv_BluetoothConnectionTimeout";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding16);
		settingsNumericEntry5.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		BindableProperty minimumProperty5 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("1", NumberStyles.Number, CultureInfo.InvariantCulture, out var result6);
		settingsNumericEntry5.SetValue(minimumProperty5, result6);
		bindingExtension19.Mode = BindingMode.TwoWay;
		bindingExtension19.Path = "BluetoothConnectionTimeout";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.BluetoothConnectionTimeout, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BluetoothConnectionTimeout = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BluetoothConnectionTimeout")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding19);
		verticalStackLayout3.Children.Add(settingsNumericEntry5);
		translateExtension17.Text = "settingElm327Adv_droid_BT_Method";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, androidConnectionMethods);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "AndroidBluetoothConnectionMethod";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.AndroidBluetoothConnectionMethod, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AndroidBluetoothConnectionMethod = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AndroidBluetoothConnectionMethod")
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
		settingsPicker.SetBinding(SettingsPicker.SelectedIndexProperty, typedBinding20);
		verticalStackLayout3.Children.Add(settingsPicker);
		translateExtension18.Text = "settingElm327Adv_DroidAskForBluetoothPermissions";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding18);
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "DroidAskForBluetoothPermissions";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DroidAskForBluetoothPermissions, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DroidAskForBluetoothPermissions = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DroidAskForBluetoothPermissions")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding21);
		verticalStackLayout3.Children.Add(settingsCheckBox4);
		translateExtension19.Text = "settingElm327Adv_droid_TryTurnOnBluetooth";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding19);
		bindingExtension22.Mode = BindingMode.TwoWay;
		bindingExtension22.Path = "DroidTryTurnOnBluetooth";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DroidTryTurnOnBluetooth, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DroidTryTurnOnBluetooth = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DroidTryTurnOnBluetooth")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding22);
		verticalStackLayout3.Children.Add(settingsCheckBox5);
		translateExtension20.Text = "settingElm327Adv_CheckBluetoothState";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding20);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "CheckBluetoothTurnedOn";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.CheckBluetoothTurnedOn, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CheckBluetoothTurnedOn = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CheckBluetoothTurnedOn")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding23);
		verticalStackLayout3.Children.Add(settingsCheckBox6);
		verticalStackLayout4.Children.Add(verticalStackLayout3);
		bindingExtension24.Mode = BindingMode.OneWay;
		staticResourceExtension10.Key = "ConnectionTypeToBTLEVisibleBoolConverter";
		bindingExtension24.Converter = connectionTypeToBTLEVisibleBoolConverter;
		bindingExtension24.Path = "ConnectionType";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		label4.SetBinding(VisualElement.IsVisibleProperty, typedBinding24);
		staticResourceExtension11.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 4];
		array8[0] = label4;
		array8[1] = verticalStackLayout4;
		array8[2] = scrollView;
		array8[3] = settingsConnectionELM327Advanced;
		object obj15;
		xamlServiceProvider8.Add(typeFromHandle8, obj15 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(121, 17)));
		object obj16 = staticResourceExtension22.ProvideValue(xamlServiceProvider8);
		label4.SetValue(VisualElement.StyleProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? obj16 : obj16);
		label4.SetValue(Label.TextProperty, "Bluetooth LE");
		verticalStackLayout4.Children.Add(label4);
		translateExtension21.Text = "settingElm327Adv_BTLEShowDevicesWithoutName";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		settingsCheckBox7.SetBinding(SettingsItemBase.TitleProperty, binding21);
		bindingExtension25.Mode = BindingMode.OneWay;
		staticResourceExtension12.Key = "ConnectionTypeToBTLEVisibleBoolConverter";
		bindingExtension25.Converter = connectionTypeToBTLEVisibleBoolConverter;
		bindingExtension25.Path = "ConnectionType";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, ConnectionTypes>((SharedSettings P_0) => (P_0 != null) ? (P_0.ConnectionType, true) : default((ConnectionTypes, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ConnectionType")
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
		settingsCheckBox7.SetBinding(VisualElement.IsVisibleProperty, typedBinding25);
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "BTLEShowDevicesWithoutName";
		bindingExtension26.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.BTLEShowDevicesWithoutName, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BTLEShowDevicesWithoutName = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BTLEShowDevicesWithoutName")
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
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding26);
		verticalStackLayout4.Children.Add(settingsCheckBox7);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(129, 17)));
		object obj17 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider9);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj17 == null || !typeof(BindingBase).IsAssignableFrom(obj17.GetType())) ? ((object)(bool)obj17) : obj17);
		staticResourceExtension13.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension;
		array9[1] = boxView;
		array9[2] = verticalStackLayout4;
		array9[3] = scrollView;
		array9[4] = settingsConnectionELM327Advanced;
		object obj18;
		xamlServiceProvider10.Add(typeFromHandle9, obj18 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 17)));
		object light = staticResourceExtension23.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Light = light;
		staticResourceExtension14.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 5];
		array10[0] = appThemeBindingExtension;
		array10[1] = boxView;
		array10[2] = verticalStackLayout4;
		array10[3] = scrollView;
		array10[4] = settingsConnectionELM327Advanced;
		object obj19;
		xamlServiceProvider11.Add(typeFromHandle10, obj19 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionELM327Advanced));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 17)));
		object dark = staticResourceExtension24.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(132, 17)));
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider12);
		boxView.SetBinding(BoxView.ColorProperty, binding22);
		verticalStackLayout4.Children.Add(boxView);
		scrollView.Content = verticalStackLayout4;
		settingsConnectionELM327Advanced.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
