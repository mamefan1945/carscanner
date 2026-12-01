using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using CarScannerMaui.Controls;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Settings.SettingsPages;

[XamlFilePath("Settings\\SettingsPages\\SettingsMainScreenConfiguration.xaml")]
public class SettingsMainScreenConfiguration : ContentPage
{
	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnResetToDefault;

	public SettingsMainScreenConfiguration()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsMainScreenConfiguration.xaml.cs", 7);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("settingsInterface_MainScreenConfig");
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsMainScreenConfiguration.xaml.cs", 27);
			InitializeComponent();
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		LifecycleLogger.LogFire("OnNavigatedFrom", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsMainScreenConfiguration.xaml.cs", 37);
		MainPageConfigurationModel.Instance.Save();
		base.OnNavigatedFrom(args);
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsMainScreenConfiguration.xaml.cs", 44);
		return base.OnBackButtonPressed();
	}

	private void btnResetToDefault_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnResetToDefault_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Settings\\SettingsPages\\SettingsMainScreenConfiguration.xaml.cs", 50);
		MainPageConfigurationModel.Instance.ResetToDefault();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("btnResetToDefault")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		MainPageConfigurationModel instance = MainPageConfigurationModel.Instance;
		BindingExtension bindingExtension = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		TranslateExtension translateExtension2 = new TranslateExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		SettingsMainScreenConfiguration settingsMainScreenConfiguration;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(settingsMainScreenConfiguration = this) ?? new NameScope());
		NameScope.SetNameScope(settingsMainScreenConfiguration, nameScope);
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnResetToDefault", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnResetToDefault";
		}
		cv = collectionView;
		btnResetToDefault = settingsButton;
		translateExtension.Text = "settingsInterface_MainScreenConfig";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsMainScreenConfiguration.SetBinding(Page.TitleProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 0);
		collectionView.SetValue(BindableObject.BindingContextProperty, instance);
		collectionView.SetValue(ReorderableItemsView.CanReorderItemsProperty, true);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension.Mode = BindingMode.OneWay;
		bindingExtension.Path = "Configuration";
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(SettingsMainScreenConfiguration).Assembly));
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding2);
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
		NameScope _scope19 = nameScope;
		NameScope _scope20 = nameScope;
		NameScope _scope21 = nameScope;
		NameScope _scope22 = nameScope;
		object[] array = new object[0 + 4];
		array[0] = dataTemplate;
		array[1] = collectionView;
		array[2] = grid;
		array[3] = settingsMainScreenConfiguration;
		object[] parentValues = array;
		SettingsMainScreenConfiguration root = settingsMainScreenConfiguration;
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
			NameScope nameScope21 = _scope19;
			NameScope nameScope22 = _scope20;
			NameScope nameScope23 = _scope21;
			NameScope nameScope24 = _scope22;
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsCheckBox settingsCheckBox = new SettingsCheckBox();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsCheckBox, value);
			bindingExtension2.Path = "LocalizedString.Localized";
			bindingExtension2.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, string>((MainPageConfigurationProxyItem P_0) =>
			{
				object obj = P_0;
				if (obj != null)
				{
					obj = ((MainPageConfigurationProxyItem)obj).LocalizedString;
					if (obj != null)
					{
						return (((LocalizedString)obj).Localized, true);
					}
				}
				return ((string, bool))default;
			}, null, new Tuple<Func<MainPageConfigurationProxyItem, object>, string>[2]
			{
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0, "LocalizedString"),
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0.LocalizedString, "Localized")
			});
			bindingExtension2.TypedBinding.Mode = bindingExtension2.Mode;
			bindingExtension2.TypedBinding.Converter = bindingExtension2.Converter;
			bindingExtension2.TypedBinding.ConverterParameter = bindingExtension2.ConverterParameter;
			bindingExtension2.TypedBinding.StringFormat = bindingExtension2.StringFormat;
			bindingExtension2.TypedBinding.Source = bindingExtension2.Source;
			bindingExtension2.TypedBinding.UpdateSourceEventName = bindingExtension2.UpdateSourceEventName;
			bindingExtension2.TypedBinding.FallbackValue = bindingExtension2.FallbackValue;
			bindingExtension2.TypedBinding.TargetNullValue = bindingExtension2.TargetNullValue;
			BindingBase typedBinding = bindingExtension2.TypedBinding;
			settingsCheckBox.SetBinding(SettingsItemBase.TitleProperty, typedBinding);
			settingsCheckBox.SetValue(View.MarginProperty, new Thickness(0.0, 2.0));
			bindingExtension3.Mode = BindingMode.TwoWay;
			bindingExtension3.Path = "IsVisibleForConfiguration";
			bindingExtension3.TypedBinding = new TypedBinding<MainPageConfigurationProxyItem, bool>((MainPageConfigurationProxyItem P_0) => (P_0 != null) ? (P_0.IsVisibleForConfiguration, true) : default((bool, bool)), (MainPageConfigurationProxyItem P_0, bool P_1) =>
			{
				if (P_0 != null)
				{
					P_0.IsVisibleForConfiguration = P_1;
				}
			}, new Tuple<Func<MainPageConfigurationProxyItem, object>, string>[1]
			{
				new Tuple<Func<MainPageConfigurationProxyItem, object>, string>((MainPageConfigurationProxyItem P_0) => P_0, "IsVisibleForConfiguration")
			});
			bindingExtension3.TypedBinding.Mode = bindingExtension3.Mode;
			bindingExtension3.TypedBinding.Converter = bindingExtension3.Converter;
			bindingExtension3.TypedBinding.ConverterParameter = bindingExtension3.ConverterParameter;
			bindingExtension3.TypedBinding.StringFormat = bindingExtension3.StringFormat;
			bindingExtension3.TypedBinding.Source = bindingExtension3.Source;
			bindingExtension3.TypedBinding.UpdateSourceEventName = bindingExtension3.UpdateSourceEventName;
			bindingExtension3.TypedBinding.FallbackValue = bindingExtension3.FallbackValue;
			bindingExtension3.TypedBinding.TargetNullValue = bindingExtension3.TargetNullValue;
			BindingBase typedBinding2 = bindingExtension3.TypedBinding;
			settingsCheckBox.SetBinding(SettingsCheckBox.ValueProperty, typedBinding2);
			return settingsCheckBox;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		translateExtension2.Text = "settings_SettingsMainScreenConfiguration_Reset";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton.SetValue(Grid.RowProperty, 1);
		settingsButton.Tapped += settingsMainScreenConfiguration.btnResetToDefault_Tapped;
		grid.Children.Add(settingsButton);
		settingsMainScreenConfiguration.SetValue(ContentPage.ContentProperty, grid);
	}
}
