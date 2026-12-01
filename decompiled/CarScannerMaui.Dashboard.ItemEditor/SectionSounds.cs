using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.ViewModels;
using CarScannerMaui.PlatformAdapters;
using LocalizationResourceManager.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Dashboard.ItemEditor;

[XamlFilePath("Dashboard\\ItemEditor\\SectionSounds.xaml")]
public class SectionSounds : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPlayHigh;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnPlayLow;

	public SectionSounds()
	{
		InitializeComponent();
	}

	private void btnPlayHigh_Tapped(object sender, EventArgs e)
	{
		if (BindingContext != null && BindingContext is DashboardItemViewModel dashboardItemViewModel)
		{
			PlatformHelper.CommonService.PlaySound(dashboardItemViewModel.SoundNameHigh);
		}
	}

	private void btnPlayLow_Tapped(object sender, EventArgs e)
	{
		if (BindingContext != null && BindingContext is DashboardItemViewModel dashboardItemViewModel)
		{
			PlatformHelper.CommonService.PlaySound(dashboardItemViewModel.SoundNameLow);
		}
	}

	private void ElementVisible_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsVisible" && Content is VerticalStackLayout view)
		{
			view.InvalidateMeasure();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("btnPlayHigh")]
	[MemberNotNull("btnPlayLow")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		TranslateExtension translateExtension2 = new TranslateExtension();
		BindingExtension bindingExtension = new BindingExtension();
		SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
		BindingExtension bindingExtension2 = new BindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension3 = new TranslateExtension();
		List<string> soundsList = StaticLists.SoundsList;
		BindingExtension bindingExtension3 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		TranslateExtension translateExtension4 = new TranslateExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		TranslateExtension translateExtension5 = new TranslateExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		SettingsCheckBox settingsCheckBox2 = new SettingsCheckBox();
		BindingExtension bindingExtension6 = new BindingExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		TranslateExtension translateExtension6 = new TranslateExtension();
		List<string> soundsList2 = StaticLists.SoundsList;
		BindingExtension bindingExtension7 = new BindingExtension();
		SettingsPicker settingsPicker2 = new SettingsPicker();
		TranslateExtension translateExtension7 = new TranslateExtension();
		BindingExtension bindingExtension8 = new BindingExtension();
		SettingsNumericEntry settingsNumericEntry2 = new SettingsNumericEntry();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		SectionSounds sectionSounds;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(sectionSounds = this) ?? new NameScope());
		NameScope.SetNameScope(sectionSounds, nameScope);
		verticalStackLayout3.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsCheckBox.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		settingsNumericEntry.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPlayHigh", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnPlayHigh";
		}
		settingsCheckBox2.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		settingsPicker2.transientNamescope = nameScope;
		settingsNumericEntry2.transientNamescope = nameScope;
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPlayLow", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnPlayLow";
		}
		btnPlayHigh = settingsButton;
		btnPlayLow = settingsButton2;
		staticResourceExtension.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = verticalStackLayout3;
		array[1] = sectionSounds;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[3] { nameScope, nameScope, nameScope }, sectionSounds));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 26)));
		object obj2 = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		verticalStackLayout3.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		staticResourceExtension2.Key = "SettingsLabelTitle";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "SettingsLabelTitle"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = label;
		array2[1] = verticalStackLayout3;
		array2[2] = sectionSounds;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionSounds));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(15, 16)));
		object obj4 = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		label.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		translateExtension.Text = "DashboardItemEditor_SoundWarnings";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding);
		verticalStackLayout3.Children.Add(label);
		translateExtension2.Text = "DashboardItemEditor_PlaySound";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, binding2);
		bindingExtension.Mode = BindingMode.TwoWay;
		bindingExtension.Path = "PlaySoundHigh";
		bindingExtension.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.PlaySoundHigh, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PlaySoundHigh = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "PlaySoundHigh")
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
		verticalStackLayout3.Children.Add(settingsCheckBox);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "PlaySoundHigh";
		bindingExtension2.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.PlaySoundHigh, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "PlaySoundHigh")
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
		verticalStackLayout.SetBinding(VisualElement.IsVisibleProperty, typedBinding2);
		verticalStackLayout.PropertyChanged += sectionSounds.ElementVisible_PropertyChanged;
		staticResourceExtension3.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = verticalStackLayout;
		array3[1] = verticalStackLayout3;
		array3[2] = sectionSounds;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionSounds));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(20, 13)));
		object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		translateExtension3.Text = "DashboardItemEditor_SoundName";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		settingsPicker.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsPicker.SetValue(SettingsPicker.ItemsSourceProperty, soundsList);
		bindingExtension3.Mode = BindingMode.TwoWay;
		bindingExtension3.Path = "SoundNameHigh";
		bindingExtension3.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.SoundNameHigh, true) : default((string, bool)), (DashboardItemViewModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SoundNameHigh = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "SoundNameHigh")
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
		settingsPicker.SetBinding(SettingsPicker.ValueProperty, typedBinding3);
		verticalStackLayout.Children.Add(settingsPicker);
		translateExtension4.Text = "DashboardItemEditor_Threshold";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		settingsNumericEntry.SetBinding(SettingsEntryItemBase.TitleProperty, binding4);
		settingsNumericEntry.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension4.Path = "SoundStartHigh";
		bindingExtension4.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.SoundStartHigh, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SoundStartHigh = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "SoundStartHigh")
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
		settingsNumericEntry.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding4);
		verticalStackLayout.Children.Add(settingsNumericEntry);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "►");
		settingsButton.Tapped += sectionSounds.btnPlayHigh_Tapped;
		settingsButton.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension4.Key = "TitleFontSize";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "TitleFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = settingsButton;
		array4[1] = verticalStackLayout;
		array4[2] = verticalStackLayout3;
		array4[3] = sectionSounds;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, SettingsItemBase.TitleFontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionSounds));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 17)));
		object obj8 = staticResourceExtension10.ProvideValue(xamlServiceProvider4);
		settingsButton.SetValue(SettingsItemBase.TitleFontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
		verticalStackLayout.Children.Add(settingsButton);
		verticalStackLayout3.Children.Add(verticalStackLayout);
		translateExtension5.Text = "DashboardItemEditor_PlaySoundLow";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		settingsCheckBox2.SetBinding(SettingsItemBase.TitleProperty, binding5);
		bindingExtension5.Mode = BindingMode.TwoWay;
		bindingExtension5.Path = "PlaySoundLow";
		bindingExtension5.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.PlaySoundLow, true) : default((bool, bool)), (DashboardItemViewModel P_0, bool P_1) =>
		{
			if (P_0 != null)
			{
				P_0.PlaySoundLow = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "PlaySoundLow")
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
		verticalStackLayout3.Children.Add(settingsCheckBox2);
		bindingExtension6.Mode = BindingMode.OneWay;
		bindingExtension6.Path = "PlaySoundLow";
		bindingExtension6.TypedBinding = new TypedBinding<DashboardItemViewModel, bool>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.PlaySoundLow, true) : default((bool, bool)), null, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "PlaySoundLow")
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
		verticalStackLayout2.SetBinding(VisualElement.IsVisibleProperty, typedBinding6);
		verticalStackLayout2.PropertyChanged += sectionSounds.ElementVisible_PropertyChanged;
		staticResourceExtension5.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = verticalStackLayout2;
		array5[1] = verticalStackLayout3;
		array5[2] = sectionSounds;
		object obj9;
		xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, sectionSounds));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(41, 13)));
		object obj10 = staticResourceExtension11.ProvideValue(xamlServiceProvider5);
		verticalStackLayout2.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension6.Text = "DashboardItemEditor_SoundName";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		settingsPicker2.SetBinding(SettingsItemBase.TitleProperty, binding6);
		settingsPicker2.SetValue(SettingsPicker.ItemsSourceProperty, soundsList2);
		bindingExtension7.Mode = BindingMode.TwoWay;
		bindingExtension7.Path = "SoundNameLow";
		bindingExtension7.TypedBinding = new TypedBinding<DashboardItemViewModel, string>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.SoundNameLow, true) : default((string, bool)), (DashboardItemViewModel P_0, string P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SoundNameLow = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "SoundNameLow")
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
		settingsPicker2.SetBinding(SettingsPicker.ValueProperty, typedBinding7);
		verticalStackLayout2.Children.Add(settingsPicker2);
		translateExtension7.Text = "DashboardItemEditor_Threshold";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		settingsNumericEntry2.SetBinding(SettingsEntryItemBase.TitleProperty, binding7);
		settingsNumericEntry2.SetValue(SettingsNumericEntry.DecimalPlacesProperty, 8);
		bindingExtension8.Path = "SoundStartLow";
		bindingExtension8.TypedBinding = new TypedBinding<DashboardItemViewModel, double>((DashboardItemViewModel P_0) => (P_0 != null) ? (P_0.SoundStartLow, true) : default((double, bool)), (DashboardItemViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.SoundStartLow = P_1;
			}
		}, new Tuple<Func<DashboardItemViewModel, object>, string>[1]
		{
			new Tuple<Func<DashboardItemViewModel, object>, string>((DashboardItemViewModel P_0) => P_0, "SoundStartLow")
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
		settingsNumericEntry2.SetBinding(SettingsNumericEntry.ValueProperty, typedBinding8);
		verticalStackLayout2.Children.Add(settingsNumericEntry2);
		settingsButton2.SetValue(SettingsItemBase.TitleProperty, "►");
		settingsButton2.Tapped += sectionSounds.btnPlayLow_Tapped;
		settingsButton2.SetValue(SettingsItemBase.TitleFontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension6.Key = "TitleFontSize";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "TitleFontSize"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = settingsButton2;
		array6[1] = verticalStackLayout2;
		array6[2] = verticalStackLayout3;
		array6[3] = sectionSounds;
		object obj11;
		xamlServiceProvider6.Add(typeFromHandle6, obj11 = new SimpleValueTargetProvider(array6, SettingsItemBase.TitleFontSizeProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, sectionSounds));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 17)));
		object obj12 = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
		settingsButton2.SetValue(SettingsItemBase.TitleFontSizeProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? ((object)(double)obj12) : obj12);
		verticalStackLayout2.Children.Add(settingsButton2);
		verticalStackLayout3.Children.Add(verticalStackLayout2);
		sectionSounds.SetValue(ContentView.ContentProperty, verticalStackLayout3);
	}
}
