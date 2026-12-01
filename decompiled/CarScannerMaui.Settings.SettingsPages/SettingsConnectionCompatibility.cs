using System;
using System.CodeDom.Compiler;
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

[XamlFilePath("Settings\\SettingsPages\\SettingsConnectionCompatibility.xaml")]
public class SettingsConnectionCompatibility : ContentPage
{
	private volatile bool wasLoaded;

	private volatile bool loadStarted;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	public SettingsConnectionCompatibility()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnectionCompatibility.xaml.cs", 9);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsAdapter_btnCompatibilityPatches");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsConnectionCompatibility.xaml.cs", 29);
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
		ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid value = new ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid();
		ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid value2 = new ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid();
		ConnectionTypeToBTLEVisibleBoolConverter value3 = new ConnectionTypeToBTLEVisibleBoolConverter();
		BoolToNegativeConverter value4 = new BoolToNegativeConverter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		TranslateExtension translateExtension3 = new TranslateExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsCheckBox settingsCheckBox3 = new SettingsCheckBox();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsCheckBox settingsCheckBox4 = new SettingsCheckBox();
		TranslateExtension translateExtension6 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsCheckBox settingsCheckBox5 = new SettingsCheckBox();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		SettingsCheckBox settingsCheckBox6 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension8 = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension9 = new TranslateExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		FlowControlOverrides flowControlOverrides = FlowControlOverrides.Off;
		SettingsRadioItem settingsRadioItem = new SettingsRadioItem();
		TranslateExtension translateExtension10 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		FlowControlOverrides flowControlOverrides2 = FlowControlOverrides.ForceOnFor7Ex;
		SettingsRadioItem settingsRadioItem2 = new SettingsRadioItem();
		TranslateExtension translateExtension11 = new TranslateExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		FlowControlOverrides flowControlOverrides3 = FlowControlOverrides.ForceOffFor7Ex;
		SettingsRadioItem settingsRadioItem3 = new SettingsRadioItem();
		TranslateExtension translateExtension12 = new TranslateExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		FlowControlOverrides flowControlOverrides4 = FlowControlOverrides.ForceOnForAll;
		SettingsRadioItem settingsRadioItem4 = new SettingsRadioItem();
		TranslateExtension translateExtension13 = new TranslateExtension();
		BindingExtension bindingExtension11 = new BindingExtension();
		FlowControlOverrides flowControlOverrides5 = FlowControlOverrides.ForceOffForAll;
		SettingsRadioItem settingsRadioItem5 = new SettingsRadioItem();
		TranslateExtension translateExtension14 = new TranslateExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		SettingsCheckBox settingsCheckBox7 = new SettingsCheckBox();
		TranslateExtension translateExtension15 = new TranslateExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		SettingsCheckBox settingsCheckBox8 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		Label label2 = new Label();
		TranslateExtension translateExtension16 = new TranslateExtension();
		BindingExtension bindingExtension14 = new BindingExtension();
		SettingsCheckBox settingsCheckBox9 = new SettingsCheckBox();
		TranslateExtension translateExtension17 = new TranslateExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		SettingsCheckBox settingsCheckBox10 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		Label label3 = new Label();
		TranslateExtension translateExtension18 = new TranslateExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		SettingsCheckBox settingsCheckBox11 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		Label label4 = new Label();
		TranslateExtension translateExtension19 = new TranslateExtension();
		TranslateExtension translateExtension20 = new TranslateExtension();
		BindingExtension bindingExtension17 = new BindingExtension();
		SettingsCheckBox settingsCheckBox12 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		TranslateExtension translateExtension21 = new TranslateExtension();
		Label label5 = new Label();
		TranslateExtension translateExtension22 = new TranslateExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		SettingsCheckBox settingsCheckBox13 = new SettingsCheckBox();
		TranslateExtension translateExtension23 = new TranslateExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		BindingExtension bindingExtension20 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		TranslateExtension translateExtension24 = new TranslateExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		SettingsCheckBox settingsCheckBox14 = new SettingsCheckBox();
		TranslateExtension translateExtension25 = new TranslateExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		TranslateExtension translateExtension26 = new TranslateExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		SettingsCheckBox settingsCheckBox15 = new SettingsCheckBox();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		Label label6 = new Label();
		TranslateExtension translateExtension27 = new TranslateExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry3 = new SettingsNumericEntry();
		TranslateExtension translateExtension28 = new TranslateExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry4 = new SettingsNumericEntry();
		TranslateExtension translateExtension29 = new TranslateExtension();
		BindingExtension bindingExtension27 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry5 = new SettingsNumericEntry();
		OnPlatformExtension onPlatformExtension = new OnPlatformExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		BoxView boxView = new BoxView();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		ScrollView scrollView = new ScrollView();
		SettingsConnectionCompatibility settingsConnectionCompatibility;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsConnectionCompatibility = this) ?? new NameScope());
		NameScope.SetNameScope(settingsConnectionCompatibility, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)settingsConnectionCompatibility);
		if (settingsConnectionCompatibility.StyleId == null)
		{
			settingsConnectionCompatibility.StyleId = "page";
		}
		scrollView.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		settingsCheckBox2.transientNamescope = nameScope;
		settingsCheckBox3.transientNamescope = nameScope;
		settingsCheckBox4.transientNamescope = nameScope;
		settingsCheckBox5.transientNamescope = nameScope;
		settingsCheckBox6.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsRadioItem.transientNamescope = nameScope;
		settingsRadioItem2.transientNamescope = nameScope;
		settingsRadioItem3.transientNamescope = nameScope;
		settingsRadioItem4.transientNamescope = nameScope;
		settingsRadioItem5.transientNamescope = nameScope;
		settingsCheckBox7.transientNamescope = nameScope;
		settingsCheckBox8.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		settingsCheckBox9.transientNamescope = nameScope;
		settingsCheckBox10.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		settingsCheckBox11.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		settingsCheckBox12.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		settingsCheckBox13.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsCheckBox14.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsCheckBox15.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		settingsNumericEntry3.transientNamescope = nameScope;
		settingsNumericEntry4.transientNamescope = nameScope;
		settingsNumericEntry5.transientNamescope = nameScope;
		boxView.transientNamescope = nameScope;
		page = settingsConnectionCompatibility;
		translateExtension.Text = "settingsAdapter_btnCompatibilityPatches";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsConnectionCompatibility.SetBinding(Page.TitleProperty, binding);
		settingsConnectionCompatibility.SetValue(BindableObject.BindingContextProperty, current);
		settingsConnectionCompatibility.Resources.Add("ConnectionTypeToBTVisibleBoolConverterOnlyForAndroid", value);
		settingsConnectionCompatibility.Resources.Add("ConnectionTypeToWiFiVisibleBoolConverterOnlyAndroid", value2);
		settingsConnectionCompatibility.Resources.Add("ConnectionTypeToBTLEVisibleBoolConverter", value3);
		settingsConnectionCompatibility.Resources.Add("BoolToNegativeConverter", value4);
		scrollView.SetValue(ScrollView.OrientationProperty, ScrollOrientation.Vertical);
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = verticalStackLayout;
		array[1] = scrollView;
		array[2] = settingsConnectionCompatibility;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(25, 30)));
		object obj2 = staticResourceExtension10.ProvideValue(xamlServiceProvider);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		translateExtension2.Text = "settingsCompatibility_PingECUWhenIdle";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "AlwaysPingECU";
		bindingExtension.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AlwaysPingECU, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AlwaysPingECU = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AlwaysPingECU")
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
		translateExtension3.Text = "settingsCompatibility_LongResponsesSafeMode";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "LongResponsesSafeMode";
		bindingExtension2.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.LongResponsesSafeMode, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.LongResponsesSafeMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "LongResponsesSafeMode")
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
		translateExtension4.Text = "settingsCompatibility_KWPConcatResponseLines";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsCheckBox3.SetBinding(SettingsItemBase.TitleProperty, binding4);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "KWPConcatResponseLines";
		bindingExtension3.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.KWPConcatResponseLines, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.KWPConcatResponseLines = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "KWPConcatResponseLines")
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
		settingsCheckBox3.SetBinding(SettingsCheckBox.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsCheckBox3);
		translateExtension5.Text = "settingsCompatibility_ReplaceATTAWithATCER";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox4.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension4.Mode = BindingMode.TwoWay;
		bindingExtension4.Path = "ReplaceATTAWithATCER";
		bindingExtension4.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ReplaceATTAWithATCER, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ReplaceATTAWithATCER = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ReplaceATTAWithATCER")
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
		settingsCheckBox4.SetBinding(SettingsCheckBox.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsCheckBox4);
		translateExtension6.Text = "settingsCompatibility_SendTesterPresentWhileLongUploadTimeVag5f";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsCheckBox5.SetBinding(SettingsItemBase.TitleProperty, binding6);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "SendTesterPresentWhileLongUploadTimeVag5f";
		bindingExtension5.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.SendTesterPresentWhileLongUploadTimeVag5f, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SendTesterPresentWhileLongUploadTimeVag5f = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SendTesterPresentWhileLongUploadTimeVag5f")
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
		settingsCheckBox5.SetBinding(SettingsCheckBox.ValueProperty, typedBinding5);
		verticalStackLayout.Children.Add(settingsCheckBox5);
		translateExtension7.Text = "settingsCompatibility_ServiceOnlyPositiveResponse";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsCheckBox6.SetBinding(SettingsItemBase.TitleProperty, binding7);
		bindingExtension6.Mode = BindingMode.TwoWay;
		bindingExtension6.Path = "UseServiceResponseForPositiveResponseMarker";
		bindingExtension6.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.UseServiceResponseForPositiveResponseMarker, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.UseServiceResponseForPositiveResponseMarker = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "UseServiceResponseForPositiveResponseMarker")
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
		settingsCheckBox6.SetBinding(SettingsCheckBox.ValueProperty, typedBinding6);
		verticalStackLayout.Children.Add(settingsCheckBox6);
		staticResourceExtension2.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = label;
		array2[1] = verticalStackLayout;
		array2[2] = scrollView;
		array2[3] = settingsConnectionCompatibility;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(38, 20)));
		object obj4 = staticResourceExtension11.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension8.Text = "settingsCompatibility_FlowControlOverrideMode";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding8);
		verticalStackLayout.Children.Add(label);
		translateExtension9.Text = "settingsCompatibility_FlowControlOverrides_Off";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		settingsRadioItem.SetBinding(SettingsItemBase.TitleProperty, binding9);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "FlowControlOverrideMode";
		bindingExtension7.TypedBinding = new TypedBinding<SharedSettings, FlowControlOverrides>((SharedSettings P_0) => (P_0 != null) ? (P_0.FlowControlOverrideMode, true) : default((FlowControlOverrides, bool)), (SharedSettings P_0, FlowControlOverrides P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FlowControlOverrideMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FlowControlOverrideMode")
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
		settingsRadioItem.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding7);
		settingsRadioItem.SetValue(SettingsRadioItem.ValueProperty, flowControlOverrides);
		verticalStackLayout.Children.Add(settingsRadioItem);
		translateExtension10.Text = "settingsCompatibility_FlowControlOverrides_ForceOnFor7Ex";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		settingsRadioItem2.SetBinding(SettingsItemBase.TitleProperty, binding10);
		bindingExtension8.Mode = BindingMode.TwoWay;
		bindingExtension8.Path = "FlowControlOverrideMode";
		bindingExtension8.TypedBinding = new TypedBinding<SharedSettings, FlowControlOverrides>((SharedSettings P_0) => (P_0 != null) ? (P_0.FlowControlOverrideMode, true) : default((FlowControlOverrides, bool)), (SharedSettings P_0, FlowControlOverrides P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FlowControlOverrideMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FlowControlOverrideMode")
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
		settingsRadioItem2.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding8);
		settingsRadioItem2.SetValue(SettingsRadioItem.ValueProperty, flowControlOverrides2);
		verticalStackLayout.Children.Add(settingsRadioItem2);
		translateExtension11.Text = "settingsCompatibility_FlowControlOverrides_ForceOffFor7Ex";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		settingsRadioItem3.SetBinding(SettingsItemBase.TitleProperty, binding11);
		bindingExtension9.Mode = BindingMode.TwoWay;
		bindingExtension9.Path = "FlowControlOverrideMode";
		bindingExtension9.TypedBinding = new TypedBinding<SharedSettings, FlowControlOverrides>((SharedSettings P_0) => (P_0 != null) ? (P_0.FlowControlOverrideMode, true) : default((FlowControlOverrides, bool)), (SharedSettings P_0, FlowControlOverrides P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FlowControlOverrideMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FlowControlOverrideMode")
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
		settingsRadioItem3.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding9);
		settingsRadioItem3.SetValue(SettingsRadioItem.ValueProperty, flowControlOverrides3);
		verticalStackLayout.Children.Add(settingsRadioItem3);
		translateExtension12.Text = "settingsCompatibility_FlowControlOverrides_ForceOnForAll";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		settingsRadioItem4.SetBinding(SettingsItemBase.TitleProperty, binding12);
		bindingExtension10.Mode = BindingMode.TwoWay;
		bindingExtension10.Path = "FlowControlOverrideMode";
		bindingExtension10.TypedBinding = new TypedBinding<SharedSettings, FlowControlOverrides>((SharedSettings P_0) => (P_0 != null) ? (P_0.FlowControlOverrideMode, true) : default((FlowControlOverrides, bool)), (SharedSettings P_0, FlowControlOverrides P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FlowControlOverrideMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FlowControlOverrideMode")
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
		settingsRadioItem4.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding10);
		settingsRadioItem4.SetValue(SettingsRadioItem.ValueProperty, flowControlOverrides4);
		verticalStackLayout.Children.Add(settingsRadioItem4);
		translateExtension13.Text = "settingsCompatibility_FlowControlOverrides_ForceOffForAll";
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		settingsRadioItem5.SetBinding(SettingsItemBase.TitleProperty, binding13);
		bindingExtension11.Mode = BindingMode.TwoWay;
		bindingExtension11.Path = "FlowControlOverrideMode";
		bindingExtension11.TypedBinding = new TypedBinding<SharedSettings, FlowControlOverrides>((SharedSettings P_0) => (P_0 != null) ? (P_0.FlowControlOverrideMode, true) : default((FlowControlOverrides, bool)), (SharedSettings P_0, FlowControlOverrides P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FlowControlOverrideMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "FlowControlOverrideMode")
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
		settingsRadioItem5.SetBinding(SettingsRadioItem.GroupValueProperty, typedBinding11);
		settingsRadioItem5.SetValue(SettingsRadioItem.ValueProperty, flowControlOverrides5);
		verticalStackLayout.Children.Add(settingsRadioItem5);
		translateExtension14.Text = "settingsCompatibility_ForceFlowControlReading";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		settingsCheckBox7.SetBinding(SettingsItemBase.TitleProperty, binding14);
		bindingExtension12.Mode = BindingMode.TwoWay;
		bindingExtension12.Path = "ForceUseManualFlowControlWhileReadingData";
		bindingExtension12.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ForceUseManualFlowControlWhileReadingData, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ForceUseManualFlowControlWhileReadingData = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ForceUseManualFlowControlWhileReadingData")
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
		settingsCheckBox7.SetBinding(SettingsCheckBox.ValueProperty, typedBinding12);
		verticalStackLayout.Children.Add(settingsCheckBox7);
		translateExtension15.Text = "settingsCompatibility_BadCAN29bitCompatibilityMode";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		settingsCheckBox8.SetBinding(SettingsItemBase.TitleProperty, binding15);
		bindingExtension13.Mode = BindingMode.TwoWay;
		bindingExtension13.Path = "BadDeviceCAN29bitSafeMode";
		bindingExtension13.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.BadDeviceCAN29bitSafeMode, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.BadDeviceCAN29bitSafeMode = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "BadDeviceCAN29bitSafeMode")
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
		settingsCheckBox8.SetBinding(SettingsCheckBox.ValueProperty, typedBinding13);
		verticalStackLayout.Children.Add(settingsCheckBox8);
		staticResourceExtension3.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = label2;
		array3[1] = verticalStackLayout;
		array3[2] = scrollView;
		array3[3] = settingsConnectionCompatibility;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(62, 20)));
		object obj6 = staticResourceExtension12.ProvideValue(xamlServiceProvider3);
		label2.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		label2.SetValue(Label.TextProperty, "Nissan Consult 3");
		verticalStackLayout.Children.Add(label2);
		translateExtension16.Text = "settingsCompatibility_AddNissanConsult3Pids";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		settingsCheckBox9.SetBinding(SettingsItemBase.TitleProperty, binding16);
		settingsCheckBox9.SetValue(SettingsItemBase.DescriptionProperty, "Nissan, Infiniti");
		bindingExtension14.Mode = BindingMode.TwoWay;
		bindingExtension14.Path = "AddNissanConsult3Pids";
		bindingExtension14.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.AddNissanConsult3Pids, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AddNissanConsult3Pids = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "AddNissanConsult3Pids")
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
		settingsCheckBox9.SetBinding(SettingsCheckBox.ValueProperty, typedBinding14);
		verticalStackLayout.Children.Add(settingsCheckBox9);
		translateExtension17.Text = "settingsCompatibility_NissanConsult3OpenCloseSession";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		settingsCheckBox10.SetBinding(SettingsItemBase.TitleProperty, binding17);
		settingsCheckBox10.SetValue(SettingsItemBase.DescriptionProperty, "Nissan, Infiniti");
		bindingExtension15.Mode = BindingMode.TwoWay;
		bindingExtension15.Path = "NissanConsult3OpenCloseSession";
		bindingExtension15.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.NissanConsult3OpenCloseSession, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.NissanConsult3OpenCloseSession = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "NissanConsult3OpenCloseSession")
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
		settingsCheckBox10.SetBinding(SettingsCheckBox.ValueProperty, typedBinding15);
		verticalStackLayout.Children.Add(settingsCheckBox10);
		staticResourceExtension4.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = label3;
		array4[1] = verticalStackLayout;
		array4[2] = scrollView;
		array4[3] = settingsConnectionCompatibility;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(72, 20)));
		object obj8 = staticResourceExtension13.ProvideValue(xamlServiceProvider4);
		label3.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		label3.SetValue(Label.TextProperty, "Mitsubishi");
		verticalStackLayout.Children.Add(label3);
		translateExtension18.Text = "settingsCompatibility_MUT2";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		settingsCheckBox11.SetBinding(SettingsItemBase.TitleProperty, binding18);
		bindingExtension16.Mode = BindingMode.TwoWay;
		bindingExtension16.Path = "DecodeMUT2Compatible";
		bindingExtension16.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DecodeMUT2Compatible, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DecodeMUT2Compatible = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DecodeMUT2Compatible")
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
		settingsCheckBox11.SetBinding(SettingsCheckBox.ValueProperty, typedBinding16);
		verticalStackLayout.Children.Add(settingsCheckBox11);
		staticResourceExtension5.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = label4;
		array5[1] = verticalStackLayout;
		array5[2] = scrollView;
		array5[3] = settingsConnectionCompatibility;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 20)));
		object obj10 = staticResourceExtension14.ProvideValue(xamlServiceProvider5);
		label4.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		label4.SetValue(Label.TextProperty, "Daihatsu");
		verticalStackLayout.Children.Add(label4);
		translateExtension19.Text = "settingsCompatibility_DaihatsuMode";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		settingsCheckBox12.SetBinding(SettingsItemBase.TitleProperty, binding19);
		translateExtension20.Text = "settingsCompatibility_DaihatsuWarning";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		settingsCheckBox12.SetBinding(SettingsItemBase.DescriptionProperty, binding20);
		bindingExtension17.Mode = BindingMode.TwoWay;
		bindingExtension17.Path = "DaihatsuKLine";
		bindingExtension17.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.DaihatsuKLine, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DaihatsuKLine = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DaihatsuKLine")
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
		settingsCheckBox12.SetBinding(SettingsCheckBox.ValueProperty, typedBinding17);
		verticalStackLayout.Children.Add(settingsCheckBox12);
		staticResourceExtension6.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = label5;
		array6[1] = verticalStackLayout;
		array6[2] = scrollView;
		array6[3] = settingsConnectionCompatibility;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(82, 20)));
		object obj12 = staticResourceExtension15.ProvideValue(xamlServiceProvider6);
		label5.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		translateExtension21.Text = "main_btnCoding";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		label5.SetBinding(Label.TextProperty, binding21);
		verticalStackLayout.Children.Add(label5);
		translateExtension22.Text = "settingsCompatibility_ForceFlowControlCoding";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		settingsCheckBox13.SetBinding(SettingsItemBase.TitleProperty, binding22);
		bindingExtension18.Mode = BindingMode.TwoWay;
		bindingExtension18.Path = "ForceUseManualFlowControlForCodingOperations";
		bindingExtension18.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ForceUseManualFlowControlForCodingOperations, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ForceUseManualFlowControlForCodingOperations = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ForceUseManualFlowControlForCodingOperations")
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
		settingsCheckBox13.SetBinding(SettingsCheckBox.ValueProperty, typedBinding18);
		verticalStackLayout.Children.Add(settingsCheckBox13);
		translateExtension23.Text = "settingsCompatibility_DatasetUploadMaxBlockSize";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding23);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension19.Mode = BindingMode.OneWay;
		bindingExtension19.Path = "ShowExperimental";
		bindingExtension19.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsNumericEntry.SetBinding(VisualElement.IsVisibleProperty, typedBinding19);
		BindableProperty minimumProperty = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result);
		settingsNumericEntry.SetValue(minimumProperty, result);
		bindingExtension20.Mode = BindingMode.TwoWay;
		bindingExtension20.Path = "DatasetUploadMaxBlockSize";
		bindingExtension20.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.DatasetUploadMaxBlockSize, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DatasetUploadMaxBlockSize = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "DatasetUploadMaxBlockSize")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding20);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		translateExtension24.Text = "settingsCompatibility_coding_ignore_fails";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		settingsCheckBox14.SetBinding(SettingsItemBase.TitleProperty, binding24);
		settingsCheckBox14.SetValue(SettingsItemBase.DescriptionProperty, "VAG (VW, Audi, Skoda, Seat)");
		bindingExtension21.Mode = BindingMode.TwoWay;
		bindingExtension21.Path = "IgnoreCodingErrors";
		bindingExtension21.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.IgnoreCodingErrors, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.IgnoreCodingErrors = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "IgnoreCodingErrors")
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
		settingsCheckBox14.SetBinding(SettingsCheckBox.ValueProperty, typedBinding21);
		verticalStackLayout.Children.Add(settingsCheckBox14);
		translateExtension25.Text = "settingsCompatibility_SendTesterPresentWhileUpload";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding25);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 0);
		bindingExtension22.Mode = BindingMode.OneWay;
		bindingExtension22.Path = "ShowExperimental";
		bindingExtension22.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.ShowExperimental, true) : default((bool, bool)), null, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "ShowExperimental")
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
		settingsNumericEntry2.SetBinding(VisualElement.IsVisibleProperty, typedBinding22);
		BindableProperty minimumProperty2 = SettingsNumericEntry.MinimumProperty;
		decimal.TryParse("0", NumberStyles.Number, CultureInfo.InvariantCulture, out var result2);
		settingsNumericEntry2.SetValue(minimumProperty2, result2);
		bindingExtension23.Mode = BindingMode.TwoWay;
		bindingExtension23.Path = "SendTesterPresentWhileLongUploadTimeMs";
		bindingExtension23.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.SendTesterPresentWhileLongUploadTimeMs, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SendTesterPresentWhileLongUploadTimeMs = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "SendTesterPresentWhileLongUploadTimeMs")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding23);
		verticalStackLayout.Children.Add(settingsNumericEntry2);
		translateExtension26.Text = "settingsCompatibility_CANLongRequestATR0";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		settingsCheckBox15.SetBinding(SettingsItemBase.TitleProperty, binding26);
		bindingExtension24.Mode = BindingMode.TwoWay;
		bindingExtension24.Path = "CANLongRequestATR0";
		bindingExtension24.TypedBinding = new TypedBinding<SharedSettings, bool>((SharedSettings P_0) => (P_0 != null) ? (P_0.CANLongRequestATR0, true) : default((bool, bool)), (SharedSettings P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.CANLongRequestATR0 = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "CANLongRequestATR0")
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
		settingsCheckBox15.SetBinding(SettingsCheckBox.ValueProperty, typedBinding24);
		verticalStackLayout.Children.Add(settingsCheckBox15);
		staticResourceExtension7.Key = "SettingsLabelHeader";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "SettingsLabelHeader"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = label6;
		array7[1] = verticalStackLayout;
		array7[2] = scrollView;
		array7[3] = settingsConnectionCompatibility;
		object obj13;
		xamlServiceProvider7.Add(typeFromHandle7, obj13 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(106, 20)));
		object obj14 = staticResourceExtension16.ProvideValue(xamlServiceProvider7);
		label6.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		label6.SetValue(Label.TextProperty, "VW TP 2.0");
		verticalStackLayout.Children.Add(label6);
		translateExtension27.Text = "settingsCompatibility_VW_TP_ChannelSetupATST";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		settingsNumericEntry3.SetBinding(SettingsEntryItemBase.TitleProperty, binding27);
		bindingExtension25.Mode = BindingMode.TwoWay;
		bindingExtension25.Path = "VWTP_ChannelSetupATST";
		bindingExtension25.TypedBinding = new TypedBinding<SharedSettings, string>((SharedSettings P_0) => (P_0 != null) ? (P_0.VWTP_ChannelSetupATST, true) : default((string, bool)), (SharedSettings P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VWTP_ChannelSetupATST = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VWTP_ChannelSetupATST")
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
		settingsNumericEntry3.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding25);
		verticalStackLayout.Children.Add(settingsNumericEntry3);
		translateExtension28.Text = "settingsCompatibility_VW_TP_ActiveConnectionTimeout";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
		settingsNumericEntry4.SetBinding(SettingsEntryItemBase.TitleProperty, binding28);
		bindingExtension26.Mode = BindingMode.TwoWay;
		bindingExtension26.Path = "VWTP_ActiveConnectionTestTimeout";
		bindingExtension26.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VWTP_ActiveConnectionTestTimeout, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VWTP_ActiveConnectionTestTimeout = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VWTP_ActiveConnectionTestTimeout")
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
		settingsNumericEntry4.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding26);
		verticalStackLayout.Children.Add(settingsNumericEntry4);
		translateExtension29.Text = "settingsCompatibility_VW_TP_SendA3Period";
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
		settingsNumericEntry5.SetBinding(SettingsEntryItemBase.TitleProperty, binding29);
		bindingExtension27.Mode = BindingMode.TwoWay;
		bindingExtension27.Path = "VWTP_SendConnectionConfirmationPeriod";
		bindingExtension27.TypedBinding = new TypedBinding<SharedSettings, int>((SharedSettings P_0) => (P_0 != null) ? (P_0.VWTP_SendConnectionConfirmationPeriod, true) : default((int, bool)), (SharedSettings P_0, int P_1) =>
		{
			if (P_0 != null)
			{
				P_0.VWTP_SendConnectionConfirmationPeriod = P_1;
			}
		}, new Tuple<Func<SharedSettings, object>, string>[1]
		{
			new Tuple<Func<SharedSettings, object>, string>((SharedSettings P_0) => P_0, "VWTP_SendConnectionConfirmationPeriod")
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
		settingsNumericEntry5.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding27);
		verticalStackLayout.Children.Add(settingsNumericEntry5);
		boxView.SetValue(VisualElement.HeightRequestProperty, 50.0);
		onPlatformExtension.Android = "True";
		onPlatformExtension.iOS = "False";
		onPlatformExtension.Default = "False";
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, VisualElement.IsVisibleProperty));
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(113, 17)));
		object obj15 = ((IMarkupExtension)onPlatformExtension).ProvideValue((IServiceProvider)xamlServiceProvider8);
		boxView.SetValue(VisualElement.IsVisibleProperty, (obj15 == null || !typeof(BindingBase).IsAssignableFrom(obj15.GetType())) ? ((object)(bool)obj15) : obj15);
		staticResourceExtension8.Key = "LightBackgroundPrimary";
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
		{
			Key = "LightBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = appThemeBindingExtension;
		array8[1] = boxView;
		array8[2] = verticalStackLayout;
		array8[3] = scrollView;
		array8[4] = settingsConnectionCompatibility;
		object obj16;
		xamlServiceProvider9.Add(typeFromHandle8, obj16 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 17)));
		object light = staticResourceExtension17.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension.Light = light;
		staticResourceExtension9.Key = "DarkBackgroundPrimary";
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
		{
			Key = "DarkBackgroundPrimary"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 5];
		array9[0] = appThemeBindingExtension;
		array9[1] = boxView;
		array9[2] = verticalStackLayout;
		array9[3] = scrollView;
		array9[4] = settingsConnectionCompatibility;
		object obj17;
		xamlServiceProvider10.Add(typeFromHandle9, obj17 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, settingsConnectionCompatibility));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 17)));
		object dark = staticResourceExtension18.ProvideValue(xamlServiceProvider10);
		appThemeBindingExtension.Dark = dark;
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		xamlServiceProvider11.Add(typeof(IProvideValueTarget), new ValueTargetProvider(boxView, BoxView.ColorProperty));
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(116, 17)));
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider11);
		boxView.SetBinding(BoxView.ColorProperty, binding30);
		verticalStackLayout.Children.Add(boxView);
		scrollView.Content = verticalStackLayout;
		settingsConnectionCompatibility.SetValue(ContentPage.ContentProperty, scrollView);
	}
}
