using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Dashboard;

[XamlFilePath("Dashboard\\PageListPopup.xaml")]
public class PageListPopup : ContentView
{
	private int _reorderVersion;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LegacyCollectionView collectionView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnClose;

	public PageListPopup(ObservableCollection<BaseDashboardPage> pages)
	{
		InitializeComponent();
		collectionView.ItemsSource = pages;
		int currentIdx = DashboardXamlPage.Instance.CurrentIdx;
		if (currentIdx >= 0 && currentIdx < pages.Count)
		{
			collectionView.SelectedItem = pages[currentIdx];
		}
		collectionView.ReorderCompleted += CollectionView_ReorderCompleted;
		Loaded += PageListPopup_Loaded;
	}

	private void PageListPopup_Loaded(object? sender, EventArgs e)
	{
		if (DashboardXamlPage.Instance != null)
		{
			int currentIdx = DashboardXamlPage.Instance.CurrentIdx;
			if (collectionView != null && collectionView.SelectedItem != null)
			{
				collectionView?.ScrollTo(currentIdx, -1, ScrollToPosition.MakeVisible, animate: false);
			}
		}
	}

	private void CollectionView_ReorderCompleted(object? sender, EventArgs e)
	{
		DashboardXamlPage dashboard = DashboardXamlPage.Instance;
		if (dashboard == null)
		{
			return;
		}
		BaseDashboardPage baseDashboardPage = dashboard.RootGrid.Children.OfType<BaseDashboardPage>().FirstOrDefault();
		if (baseDashboardPage == null)
		{
			return;
		}
		int num = dashboard.Pages.IndexOf(baseDashboardPage);
		if (num < 0)
		{
			return;
		}
		dashboard.CurrentIdx = num;
		dashboard.SaveDashboardConfiguration();
		int version = ++_reorderVersion;
		Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(250L), () =>
		{
			if (version == _reorderVersion && DashboardXamlPage.Instance == dashboard)
			{
				dashboard.UpdatePageIndexes();
			}
		});
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		DashboardXamlPage instance = DashboardXamlPage.Instance;
		if (instance != null && sender != null && sender is BindableObject { BindingContext: BaseDashboardPage bindingContext })
		{
			instance.ChangePage(bindingContext, instance.Pages[DashboardXamlPage.Instance.CurrentIdx]);
			instance.ClosePopupAsync();
		}
	}

	private void btnClose_Tapped(object sender, EventArgs e)
	{
		DashboardXamlPage.Instance?.ClosePopupAsync();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("collectionView")]
	[MemberNotNull("btnClose")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Label label = new Label();
		DataTemplate dataTemplate = new DataTemplate();
		LegacyCollectionView legacyCollectionView = new LegacyCollectionView();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		PageListPopup pageListPopup;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(pageListPopup = this) ?? new NameScope());
		NameScope.SetNameScope(pageListPopup, nameScope);
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		legacyCollectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collectionView", (object)legacyCollectionView);
		if (legacyCollectionView.StyleId == null)
		{
			legacyCollectionView.StyleId = "collectionView";
		}
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnClose", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnClose";
		}
		collectionView = legacyCollectionView;
		btnClose = settingsButton;
		staticResourceExtension.Key = "DarkBackgroundSecondary";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "DarkBackgroundSecondary"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = appThemeBindingExtension;
		array[1] = pageListPopup;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[3] { nameScope, nameScope, nameScope }, pageListPopup));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(9, 5)));
		object dark = staticResourceExtension7.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightBackgroundSecondary";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "LightBackgroundSecondary"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = appThemeBindingExtension;
		array2[1] = pageListPopup;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[3] { nameScope, nameScope, nameScope }, pageListPopup));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(9, 5)));
		object light = staticResourceExtension8.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(pageListPopup, VisualElement.BackgroundProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(9, 5)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		pageListPopup.SetBinding(VisualElement.BackgroundProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 5.0);
		label.SetValue(Grid.RowProperty, 0);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension3.Key = "SubheaderFontSize";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "SubheaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = label;
		array3[1] = grid;
		array3[2] = pageListPopup;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array3, Label.FontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, pageListPopup));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(16, 13)));
		object obj4 = staticResourceExtension9.ProvideValue(xamlServiceProvider4);
		label.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		translateExtension.Text = "Dashboard_SelectPage";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		staticResourceExtension4.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension2;
		array4[1] = label;
		array4[2] = grid;
		array4[3] = pageListPopup;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pageListPopup));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 13)));
		object dark2 = staticResourceExtension10.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Dark = dark2;
		staticResourceExtension5.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension2;
		array5[1] = label;
		array5[2] = grid;
		array5[3] = pageListPopup;
		object obj6;
		xamlServiceProvider6.Add(typeFromHandle5, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, pageListPopup));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 13)));
		object light2 = staticResourceExtension11.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Light = light2;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(19, 13)));
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		label.SetBinding(Label.TextColorProperty, binding3);
		label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
		grid.Children.Add(label);
		legacyCollectionView.SetValue(Grid.RowProperty, 1);
		legacyCollectionView.SetValue(ReorderableItemsView.CanReorderItemsProperty, true);
		legacyCollectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.Single);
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
		NameScope _scope23 = nameScope;
		NameScope _scope24 = nameScope;
		NameScope _scope25 = nameScope;
		NameScope _scope26 = nameScope;
		NameScope _scope27 = nameScope;
		NameScope _scope28 = nameScope;
		NameScope _scope29 = nameScope;
		NameScope _scope30 = nameScope;
		NameScope _scope31 = nameScope;
		NameScope _scope32 = nameScope;
		NameScope _scope33 = nameScope;
		NameScope _scope34 = nameScope;
		NameScope _scope35 = nameScope;
		NameScope _scope36 = nameScope;
		NameScope _scope37 = nameScope;
		object[] array6 = new object[0 + 4];
		array6[0] = dataTemplate;
		array6[1] = legacyCollectionView;
		array6[2] = grid;
		array6[3] = pageListPopup;
		object[] parentValues = array6;
		PageListPopup root = pageListPopup;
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
			NameScope nameScope25 = _scope23;
			NameScope nameScope26 = _scope24;
			NameScope nameScope27 = _scope25;
			NameScope nameScope28 = _scope26;
			NameScope nameScope29 = _scope27;
			NameScope nameScope30 = _scope28;
			NameScope nameScope31 = _scope29;
			NameScope nameScope32 = _scope30;
			NameScope nameScope33 = _scope31;
			NameScope nameScope34 = _scope32;
			NameScope nameScope35 = _scope33;
			NameScope nameScope36 = _scope34;
			NameScope nameScope37 = _scope35;
			NameScope nameScope38 = _scope36;
			NameScope nameScope39 = _scope37;
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			BindingExtension bindingExtension2 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			Label label2 = new Label();
			NameScope nameScope40 = new NameScope();
			NameScope.SetNameScope(label2, nameScope40);
			formattedString.transientNamescope = nameScope40;
			span.transientNamescope = nameScope40;
			span2.transientNamescope = nameScope40;
			span3.transientNamescope = nameScope40;
			tapGestureRecognizer.transientNamescope = nameScope40;
			label2.SetValue(View.MarginProperty, new Thickness(0.0, 10.0));
			label2.SetValue(Label.PaddingProperty, new Thickness(0.0, 10.0));
			staticResourceExtension13.Key = "HeaderFontSize";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "HeaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length;
			object[] array8 = new object[(length = parentValues.Length) + 1];
			Array.Copy(parentValues, 0, array8, 1, length);
			array8[0] = label2;
			object obj9;
			xamlServiceProvider9.Add(typeFromHandle7, obj9 = new SimpleValueTargetProvider(array8, Label.FontSizeProperty, new NameScope[6] { nameScope40, nameScope40, nameScope31, nameScope26, nameScope9, nameScope2 }, root));
			xamlServiceProvider9.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(33, 25)));
			object obj10 = staticResourceExtension16.ProvideValue(xamlServiceProvider9);
			label2.SetValue(Label.FontSizeProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? ((object)(double)obj10) : obj10);
			staticResourceExtension14.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IProvideValueTarget);
			int length2;
			object[] array9 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array9, 2, length2);
			array9[0] = appThemeBindingExtension3;
			array9[1] = label2;
			object obj11;
			xamlServiceProvider10.Add(typeFromHandle8, obj11 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope40, nameScope40, nameScope40, nameScope31, nameScope26, nameScope9, nameScope2 }, root));
			xamlServiceProvider10.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 25)));
			object dark3 = staticResourceExtension17.ProvideValue(xamlServiceProvider10);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension15.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length3;
			object[] array10 = new object[(length3 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array10, 2, length3);
			array10[0] = appThemeBindingExtension3;
			array10[1] = label2;
			object obj12;
			xamlServiceProvider11.Add(typeFromHandle9, obj12 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope40, nameScope40, nameScope40, nameScope31, nameScope26, nameScope9, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj12);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj12);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 25)));
			object light3 = staticResourceExtension18.ProvideValue(xamlServiceProvider11);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			xamlServiceProvider12.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(34, 25)));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider12);
			label2.SetBinding(Label.TextColorProperty, binding4);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "PageIndexPlusOne";
			bindingExtension.TypedBinding = new TypedBinding<BaseDashboardPage, int>((BaseDashboardPage P_0) => (P_0 != null) ? (P_0.PageIndexPlusOne, true) : default((int, bool)), null, new Tuple<Func<BaseDashboardPage, object>, string>[1]
			{
				new Tuple<Func<BaseDashboardPage, object>, string>((BaseDashboardPage P_0) => P_0, "PageIndexPlusOne")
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
			span.SetBinding(Span.TextProperty, typedBinding);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ") ");
			formattedString.Spans.Add(span2);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "Title";
			bindingExtension2.TypedBinding = new TypedBinding<BaseDashboardPage, string>((BaseDashboardPage P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), null, new Tuple<Func<BaseDashboardPage, object>, string>[1]
			{
				new Tuple<Func<BaseDashboardPage, object>, string>((BaseDashboardPage P_0) => P_0, "Title")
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
			span3.SetBinding(Span.TextProperty, typedBinding2);
			formattedString.Spans.Add(span3);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			label2.GestureRecognizers.Add(tapGestureRecognizer);
			return label2;
		};
		legacyCollectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(legacyCollectionView);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension6.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 3];
		array7[0] = settingsButton;
		array7[1] = grid;
		array7[2] = pageListPopup;
		object obj7;
		xamlServiceProvider8.Add(typeFromHandle6, obj7 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, pageListPopup));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(55, 13)));
		object obj8 = staticResourceExtension12.ProvideValue(xamlServiceProvider8);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? obj8 : obj8);
		settingsButton.Tapped += pageListPopup.btnClose_Tapped;
		grid.Children.Add(settingsButton);
		pageListPopup.SetValue(ContentView.ContentProperty, grid);
	}
}
