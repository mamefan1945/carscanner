using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CarScannerMaui.Coding.DB.MQB;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Coding.PagesV2.VAG_MQB;

[XamlFilePath("Coding\\PagesV2\\VAG_MQB\\FPAProfileEditor.xaml")]
public class FPAProfileEditor : ContentPage, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_11
	{
		internal object[] parentValues;

		internal FPAProfileEditor root;

		internal NameScope _scope0;

		internal NameScope _scope1;

		internal NameScope _scope2;

		internal NameScope _scope3;

		internal NameScope _scope4;

		internal NameScope _scope5;

		internal NameScope _scope6;

		internal NameScope _scope7;

		internal NameScope _scope8;

		internal NameScope _scope9;

		internal NameScope _scope10;

		internal NameScope _scope11;

		internal NameScope _scope12;

		internal NameScope _scope13;

		internal NameScope _scope14;

		internal NameScope _scope15;

		internal NameScope _scope16;

		internal NameScope _scope17;

		internal NameScope _scope18;

		internal object LoadDataTemplate()
		{
			NameScope nameScope = _scope0;
			NameScope nameScope2 = _scope1;
			NameScope nameScope3 = _scope2;
			NameScope nameScope4 = _scope3;
			NameScope nameScope5 = _scope4;
			NameScope nameScope6 = _scope5;
			NameScope nameScope7 = _scope6;
			NameScope nameScope8 = _scope7;
			NameScope nameScope9 = _scope8;
			NameScope nameScope10 = _scope9;
			NameScope nameScope11 = _scope10;
			NameScope nameScope12 = _scope11;
			NameScope nameScope13 = _scope12;
			NameScope nameScope14 = _scope13;
			NameScope nameScope15 = _scope14;
			NameScope nameScope16 = _scope15;
			NameScope nameScope17 = _scope16;
			NameScope nameScope18 = _scope17;
			NameScope nameScope19 = _scope18;
			BindingExtension bindingExtension = new BindingExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
			NameScope nameScope20 = new NameScope();
			NameScope.SetNameScope(settingsLongPicker, nameScope20);
			((INameScope)nameScope20).RegisterName("pickerControlValues", (object)settingsLongPicker);
			if (settingsLongPicker.StyleId == null)
			{
				settingsLongPicker.StyleId = "pickerControlValues";
			}
			bindingExtension.Path = "Title";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_11).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding);
			bindingExtension2.Path = "ControlValues";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_11).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			settingsLongPicker.SetBinding(SettingsLongPicker.ItemsSourceProperty, binding2);
			bindingExtension3.Mode = BindingMode.TwoWay;
			bindingExtension3.Path = "Value";
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_11).Assembly));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
			settingsLongPicker.SetBinding(SettingsLongPicker.SelectedIndexProperty, binding3);
			return settingsLongPicker;
		}
	}

	public FPAProfileEditor()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\VAG_MQB\\FPAProfileEditor.xaml.cs", 9);
		InitializeComponent();
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		FPAProfile required = NavigationArgumentReader.GetRequired<FPAProfile>(query);
		BindingContext = required;
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private void InitializeComponent()
	{
		BindingExtension bindingExtension = new BindingExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		SettingsPicker settingsPicker = new SettingsPicker();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		Label label = new Label();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		Grid grid = new Grid();
		FPAProfileEditor fPAProfileEditor;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(fPAProfileEditor = this) ?? new NameScope());
		NameScope.SetNameScope(fPAProfileEditor, nameScope);
		grid.transientNamescope = nameScope;
		settingsPicker.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		settingsPicker.SetValue(SettingsItemBase.TitleProperty, "Return to profile after restart:");
		bindingExtension.Path = "ReturnToValues";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(FPAProfileEditor).Assembly));
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		settingsPicker.SetBinding(SettingsPicker.ItemsSourceProperty, binding);
		bindingExtension2.Mode = BindingMode.TwoWay;
		bindingExtension2.Path = "ReturnAfterRestart";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(FPAProfileEditor).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
		settingsPicker.SetBinding(SettingsPicker.SelectedIndexProperty, binding2);
		grid.Children.Add(settingsPicker);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension3.Path = "Controls";
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
		xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xamlServiceProvider3.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver3, typeof(FPAProfileEditor).Assembly));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider3);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding3);
		staticResourceExtension.Key = "HeaderLabelStyle";
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
		{
			Key = "HeaderLabelStyle"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = label;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = fPAProfileEditor;
		object obj;
		xamlServiceProvider4.Add(typeFromHandle4, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, fPAProfileEditor));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(14, 24)));
		object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider4);
		label.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		label.SetValue(Label.TextProperty, "Controls:");
		collectionView.SetValue(StructuredItemsView.HeaderProperty, label);
		NameScope _scope0 = nameScope;
		NameScope _scope1 = nameScope;
		NameScope _scope2 = nameScope;
		NameScope _scope3 = nameScope;
		NameScope _scope4 = nameScope;
		NameScope _scope5 = nameScope;
		NameScope _scope6 = nameScope;
		NameScope _scope7 = nameScope;
		NameScope _scope8 = nameScope;
		NameScope _scope9 = nameScope;
		NameScope _scope10 = nameScope;
		NameScope _scope11 = nameScope;
		NameScope _scope12 = nameScope;
		NameScope _scope13 = nameScope;
		NameScope _scope14 = nameScope;
		NameScope _scope15 = nameScope;
		NameScope _scope16 = nameScope;
		NameScope _scope17 = nameScope;
		NameScope _scope18 = nameScope;
		object[] array2 = new object[0 + 4];
		array2[0] = dataTemplate;
		array2[1] = collectionView;
		array2[2] = grid;
		array2[3] = fPAProfileEditor;
		object[] parentValues = array2;
		FPAProfileEditor root = fPAProfileEditor;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope2 = _scope0;
			NameScope nameScope3 = _scope1;
			NameScope nameScope4 = _scope2;
			NameScope nameScope5 = _scope3;
			NameScope nameScope6 = _scope4;
			NameScope nameScope7 = _scope5;
			NameScope nameScope8 = _scope6;
			NameScope nameScope9 = _scope7;
			NameScope nameScope10 = _scope8;
			NameScope nameScope11 = _scope9;
			NameScope nameScope12 = _scope10;
			NameScope nameScope13 = _scope11;
			NameScope nameScope14 = _scope12;
			NameScope nameScope15 = _scope13;
			NameScope nameScope16 = _scope14;
			NameScope nameScope17 = _scope15;
			NameScope nameScope18 = _scope16;
			NameScope nameScope19 = _scope17;
			NameScope nameScope20 = _scope18;
			BindingExtension bindingExtension4 = new BindingExtension();
			BindingExtension bindingExtension5 = new BindingExtension();
			BindingExtension bindingExtension6 = new BindingExtension();
			SettingsLongPicker settingsLongPicker = new SettingsLongPicker();
			NameScope nameScope21 = new NameScope();
			NameScope.SetNameScope(settingsLongPicker, nameScope21);
			((INameScope)nameScope21).RegisterName("pickerControlValues", (object)settingsLongPicker);
			if (settingsLongPicker.StyleId == null)
			{
				settingsLongPicker.StyleId = "pickerControlValues";
			}
			bindingExtension4.Path = "Title";
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver4 = new XmlNamespaceResolver();
			xmlNamespaceResolver4.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver4.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver4.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver4, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_11).Assembly));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider5);
			settingsLongPicker.SetBinding(SettingsVerticalItemBase.TitleProperty, binding4);
			bindingExtension5.Path = "ControlValues";
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver5 = new XmlNamespaceResolver();
			xmlNamespaceResolver5.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver5.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver5.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xamlServiceProvider6.Add(typeFromHandle6, new XamlTypeResolver(xmlNamespaceResolver5, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_11).Assembly));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider6);
			settingsLongPicker.SetBinding(SettingsLongPicker.ItemsSourceProperty, binding5);
			bindingExtension6.Mode = BindingMode.TwoWay;
			bindingExtension6.Path = "Value";
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver6 = new XmlNamespaceResolver();
			xmlNamespaceResolver6.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver6.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver6.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xamlServiceProvider7.Add(typeFromHandle7, new XamlTypeResolver(xmlNamespaceResolver6, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_11).Assembly));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)bindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider7);
			settingsLongPicker.SetBinding(SettingsLongPicker.SelectedIndexProperty, binding6);
			return settingsLongPicker;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		fPAProfileEditor.SetValue(ContentPage.ContentProperty, grid);
	}
}
