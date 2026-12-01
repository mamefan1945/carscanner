using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Dashboard.Views;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Dispatching;

namespace CarScannerMaui.Dashboard;

[XamlFilePath("Dashboard\\DashboardPageReorderPopup.xaml")]
public class DashboardPageReorderPopup : ContentView
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_13
	{
		internal object[] parentValues;

		internal DashboardPageReorderPopup root;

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

		internal NameScope _scope19;

		internal NameScope _scope20;

		internal NameScope _scope21;

		internal NameScope _scope22;

		internal NameScope _scope23;

		internal NameScope _scope24;

		internal NameScope _scope25;

		internal NameScope _scope26;

		internal NameScope _scope27;

		internal NameScope _scope28;

		internal NameScope _scope29;

		internal NameScope _scope30;

		internal NameScope _scope31;

		internal NameScope _scope32;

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
			NameScope nameScope20 = _scope19;
			NameScope nameScope21 = _scope20;
			NameScope nameScope22 = _scope21;
			NameScope nameScope23 = _scope22;
			NameScope nameScope24 = _scope23;
			NameScope nameScope25 = _scope24;
			NameScope nameScope26 = _scope25;
			NameScope nameScope27 = _scope26;
			NameScope nameScope28 = _scope27;
			NameScope nameScope29 = _scope28;
			NameScope nameScope30 = _scope29;
			NameScope nameScope31 = _scope30;
			NameScope nameScope32 = _scope31;
			NameScope nameScope33 = _scope32;
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Span span = new Span();
			FormattedString formattedString = new FormattedString();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			Grid grid = new Grid();
			VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
			NameScope nameScope34 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout, nameScope34);
			label.transientNamescope = nameScope34;
			formattedString.transientNamescope = nameScope34;
			span.transientNamescope = nameScope34;
			tapGestureRecognizer.transientNamescope = nameScope34;
			grid.transientNamescope = nameScope34;
			verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			label.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
			label.SetValue(Label.PaddingProperty, new Thickness(0.0, 4.0));
			staticResourceExtension.Key = "HeaderFontSize";
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
			{
				Key = "HeaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array, 2, length);
			array[0] = label;
			array[1] = verticalStackLayout;
			object obj;
			xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Label.FontSizeProperty, new NameScope[7] { nameScope34, nameScope34, nameScope34, nameScope17, nameScope10, nameScope8, nameScope }, root));
			xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 29)));
			object obj2 = staticResourceExtension6.ProvideValue(xamlServiceProvider);
			label.SetValue(Label.FontSizeProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
			staticResourceExtension2.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length2);
			array2[0] = appThemeBindingExtension;
			array2[1] = label;
			array2[2] = verticalStackLayout;
			object obj3;
			xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope17, nameScope10, nameScope8, nameScope }, root));
			xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
			xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
			xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 29)));
			object dark = staticResourceExtension7.ProvideValue(xamlServiceProvider2);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension3.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length3;
			object[] array3 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array3, 3, length3);
			array3[0] = appThemeBindingExtension;
			array3[1] = label;
			array3[2] = verticalStackLayout;
			object obj4;
			xamlServiceProvider3.Add(typeFromHandle3, obj4 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope17, nameScope10, nameScope8, nameScope }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj4);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj4);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 29)));
			object light = staticResourceExtension8.ProvideValue(xamlServiceProvider3);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label, Label.TextColorProperty));
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 29)));
			BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
			label.SetBinding(Label.TextColorProperty, binding);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "VM.Title";
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("dashItems", "clr-namespace:CarScannerMaui.Dashboard.Models");
			xmlNamespaceResolver.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider5.Add(typeFromHandle4, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_13).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
			span.SetBinding(Span.TextProperty, binding2);
			formattedString.Spans.Add(span);
			label.SetValue(Label.FormattedTextProperty, formattedString);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			label.GestureRecognizers.Add(tapGestureRecognizer);
			verticalStackLayout.Children.Add(label);
			grid.SetValue(View.MarginProperty, new Thickness(5.0, 2.0));
			staticResourceExtension4.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length4;
			object[] array4 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array4, 3, length4);
			array4[0] = appThemeBindingExtension2;
			array4[1] = grid;
			array4[2] = verticalStackLayout;
			object obj5;
			xamlServiceProvider6.Add(typeFromHandle5, obj5 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope17, nameScope10, nameScope8, nameScope }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			object dark2 = staticResourceExtension9.ProvideValue(xamlServiceProvider6);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension5.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length5;
			object[] array5 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array5, 3, length5);
			array5[0] = appThemeBindingExtension2;
			array5[1] = grid;
			array5[2] = verticalStackLayout;
			object obj6;
			xamlServiceProvider7.Add(typeFromHandle6, obj6 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope34, nameScope34, nameScope34, nameScope34, nameScope17, nameScope10, nameScope8, nameScope }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj6);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj6);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			object light2 = staticResourceExtension10.ProvideValue(xamlServiceProvider7);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			xamlServiceProvider8.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider8);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding3);
			grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
			verticalStackLayout.Children.Add(grid);
			return verticalStackLayout;
		}
	}

	private BaseDashboardPage page;

	private IDispatcherTimer debounceTimer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnClose;

	public DashboardPageReorderPopup(BaseDashboardPage page)
	{
		this.page = page;
		InitializeComponent();
		cv.ItemsSource = page.ViewsItems;
	}

	private void cv_ReorderCompleted(object sender, EventArgs e)
	{
		if (debounceTimer == null)
		{
			debounceTimer = Dispatcher.CreateTimer();
			debounceTimer.Interval = TimeSpan.FromSeconds(1L);
			debounceTimer.IsRepeating = false;
			debounceTimer.Tick += DebounceTimer_Tick;
		}
		debounceTimer.Start();
	}

	private void DebounceTimer_Tick(object? sender, EventArgs e)
	{
		DoReorder();
	}

	private void DoReorder()
	{
		SynchronizeModelsWithItems(page);
		page.ReloadControls();
		DashboardXamlPage.Instance?.SaveDashboardConfiguration();
	}

	private void SynchronizeModelsWithItems(BaseDashboardPage page)
	{
		page.ItemsModels.Clear();
		foreach (BaseDashboardItemView viewsItem in page.ViewsItems)
		{
			page.ItemsModels.Add(viewsItem.VM);
		}
	}

	private async void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if ((debounceTimer == null || !debounceTimer.IsRunning) && sender != null && sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext } && bindingContext is BaseDashboardItemView dashView)
		{
			await (DashboardXamlPage.Instance?.ClosePopupAsync());
			await (DashboardXamlPage.Instance?.OpenItemEditor(dashView));
		}
	}

	private void cv_ChildrenReordered(object sender, EventArgs e)
	{
		debounceTimer?.Stop();
	}

	private void btnClose_Tapped(object sender, EventArgs e)
	{
		debounceTimer?.Stop();
		DashboardXamlPage.Instance?.ClosePopupAsync();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("btnClose")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		Grid grid = new Grid();
		DashboardPageReorderPopup dashboardPageReorderPopup;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dashboardPageReorderPopup = this) ?? new NameScope());
		NameScope.SetNameScope(dashboardPageReorderPopup, nameScope);
		grid.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		label.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnClose", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnClose";
		}
		cv = collectionView;
		btnClose = settingsButton;
		staticResourceExtension.Key = "DarkBackgroundSecondary";
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension
		{
			Key = "DarkBackgroundSecondary"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = appThemeBindingExtension;
		array[1] = dashboardPageReorderPopup;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[3] { nameScope, nameScope, nameScope }, dashboardPageReorderPopup));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		object dark = staticResourceExtension5.ProvideValue(xamlServiceProvider);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightBackgroundSecondary";
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension
		{
			Key = "LightBackgroundSecondary"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 2];
		array2[0] = appThemeBindingExtension;
		array2[1] = dashboardPageReorderPopup;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle2, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[3] { nameScope, nameScope, nameScope }, dashboardPageReorderPopup));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		object light = staticResourceExtension6.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		xamlServiceProvider3.Add(typeof(IProvideValueTarget), new ValueTargetProvider(dashboardPageReorderPopup, VisualElement.BackgroundProperty));
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(10, 5)));
		BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider3);
		dashboardPageReorderPopup.SetBinding(VisualElement.BackgroundProperty, binding);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 0);
		collectionView.SetValue(ReorderableItemsView.CanReorderItemsProperty, true);
		collectionView.ChildrenReordered += dashboardPageReorderPopup.cv_ChildrenReordered;
		collectionView.ReorderCompleted += dashboardPageReorderPopup.cv_ReorderCompleted;
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.Single);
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
		object[] array3 = new object[0 + 4];
		array3[0] = dataTemplate;
		array3[1] = collectionView;
		array3[2] = grid;
		array3[3] = dashboardPageReorderPopup;
		object[] parentValues = array3;
		DashboardPageReorderPopup root = dashboardPageReorderPopup;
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
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Span span = new Span();
			FormattedString formattedString = new FormattedString();
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
			NameScope nameScope35 = new NameScope();
			NameScope.SetNameScope(verticalStackLayout, nameScope35);
			label2.transientNamescope = nameScope35;
			formattedString.transientNamescope = nameScope35;
			span.transientNamescope = nameScope35;
			tapGestureRecognizer.transientNamescope = nameScope35;
			grid2.transientNamescope = nameScope35;
			verticalStackLayout.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			label2.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 2.0));
			label2.SetValue(Label.PaddingProperty, new Thickness(0.0, 4.0));
			staticResourceExtension9.Key = "HeaderFontSize";
			StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
			{
				Key = "HeaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length;
			object[] array6 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array6, 2, length);
			array6[0] = label2;
			array6[1] = verticalStackLayout;
			object obj7;
			xamlServiceProvider6.Add(typeFromHandle5, obj7 = new SimpleValueTargetProvider(array6, Label.FontSizeProperty, new NameScope[7] { nameScope35, nameScope35, nameScope35, nameScope18, nameScope11, nameScope9, nameScope2 }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(28, 29)));
			object obj8 = staticResourceExtension14.ProvideValue(xamlServiceProvider6);
			label2.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
			staticResourceExtension10.Key = "DarkTextPrimary";
			StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
			{
				Key = "DarkTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length2;
			object[] array7 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array7, 3, length2);
			array7[0] = appThemeBindingExtension2;
			array7[1] = label2;
			array7[2] = verticalStackLayout;
			object obj9;
			xamlServiceProvider7.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope35, nameScope35, nameScope35, nameScope35, nameScope18, nameScope11, nameScope9, nameScope2 }, root));
			xamlServiceProvider7.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 29)));
			object dark2 = staticResourceExtension15.ProvideValue(xamlServiceProvider7);
			appThemeBindingExtension2.Dark = dark2;
			staticResourceExtension11.Key = "LightTextPrimary";
			StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
			{
				Key = "LightTextPrimary"
			};
			XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
			Type? typeFromHandle7 = typeof(IProvideValueTarget);
			int length3;
			object[] array8 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array8, 3, length3);
			array8[0] = appThemeBindingExtension2;
			array8[1] = label2;
			array8[2] = verticalStackLayout;
			object obj10;
			xamlServiceProvider8.Add(typeFromHandle7, obj10 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope35, nameScope35, nameScope35, nameScope35, nameScope18, nameScope11, nameScope9, nameScope2 }, root));
			xamlServiceProvider8.Add(typeof(IReferenceProvider), obj10);
			xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj10);
			xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 29)));
			object light2 = staticResourceExtension16.ProvideValue(xamlServiceProvider8);
			appThemeBindingExtension2.Light = light2;
			XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
			xamlServiceProvider9.Add(typeof(IProvideValueTarget), new ValueTargetProvider(label2, Label.TextColorProperty));
			xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(29, 29)));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider9);
			label2.SetBinding(Label.TextColorProperty, binding3);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "VM.Title";
			XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
			Type? typeFromHandle8 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("dashItems", "clr-namespace:CarScannerMaui.Dashboard.Models");
			xmlNamespaceResolver.Add("dashModels", "clr-namespace:CarScannerMaui.Dashboard.ViewModels");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider10.Add(typeFromHandle8, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_13).Assembly));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider10);
			span.SetBinding(Span.TextProperty, binding4);
			formattedString.Spans.Add(span);
			label2.SetValue(Label.FormattedTextProperty, formattedString);
			tapGestureRecognizer.Tapped += root.TapGestureRecognizer_Tapped;
			label2.GestureRecognizers.Add(tapGestureRecognizer);
			verticalStackLayout.Children.Add(label2);
			grid2.SetValue(View.MarginProperty, new Thickness(5.0, 2.0));
			staticResourceExtension12.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle9 = typeof(IProvideValueTarget);
			int length4;
			object[] array9 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array9, 3, length4);
			array9[0] = appThemeBindingExtension3;
			array9[1] = grid2;
			array9[2] = verticalStackLayout;
			object obj11;
			xamlServiceProvider11.Add(typeFromHandle9, obj11 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope35, nameScope35, nameScope35, nameScope35, nameScope18, nameScope11, nameScope9, nameScope2 }, root));
			xamlServiceProvider11.Add(typeof(IReferenceProvider), obj11);
			xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj11);
			xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			object dark3 = staticResourceExtension17.ProvideValue(xamlServiceProvider11);
			appThemeBindingExtension3.Dark = dark3;
			staticResourceExtension13.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle10 = typeof(IProvideValueTarget);
			int length5;
			object[] array10 = new object[(length5 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array10, 3, length5);
			array10[0] = appThemeBindingExtension3;
			array10[1] = grid2;
			array10[2] = verticalStackLayout;
			object obj12;
			xamlServiceProvider12.Add(typeFromHandle10, obj12 = new SimpleValueTargetProvider(array10, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope35, nameScope35, nameScope35, nameScope35, nameScope18, nameScope11, nameScope9, nameScope2 }, root));
			xamlServiceProvider12.Add(typeof(IReferenceProvider), obj12);
			xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj12);
			xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			object light3 = staticResourceExtension18.ProvideValue(xamlServiceProvider12);
			appThemeBindingExtension3.Light = light3;
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(42, 29)));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider13);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding5);
			grid2.SetValue(VisualElement.HeightRequestProperty, 2.0);
			verticalStackLayout.Children.Add(grid2);
			return verticalStackLayout;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		label.SetValue(Grid.RowProperty, 1);
		label.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
		staticResourceExtension3.Key = "SmallFontSize";
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension
		{
			Key = "SmallFontSize"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = label;
		array4[1] = grid;
		array4[2] = dashboardPageReorderPopup;
		object obj3;
		xamlServiceProvider4.Add(typeFromHandle3, obj3 = new SimpleValueTargetProvider(array4, Label.FontSizeProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dashboardPageReorderPopup));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(53, 13)));
		object obj4 = staticResourceExtension7.ProvideValue(xamlServiceProvider4);
		label.SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		label.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
		label.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Center);
		translateExtension.Text = "Dashboard_ItemsOrderHint";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		label.SetBinding(Label.TextProperty, binding2);
		grid.Children.Add(label);
		settingsButton.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton.SetValue(Grid.RowProperty, 2);
		staticResourceExtension4.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 3];
		array5[0] = settingsButton;
		array5[1] = grid;
		array5[2] = dashboardPageReorderPopup;
		object obj5;
		xamlServiceProvider5.Add(typeFromHandle4, obj5 = new SimpleValueTargetProvider(array5, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dashboardPageReorderPopup));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(61, 13)));
		object obj6 = staticResourceExtension8.ProvideValue(xamlServiceProvider5);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		settingsButton.Tapped += dashboardPageReorderPopup.btnClose_Tapped;
		grid.Children.Add(settingsButton);
		dashboardPageReorderPopup.SetValue(ContentView.ContentProperty, grid);
	}
}
