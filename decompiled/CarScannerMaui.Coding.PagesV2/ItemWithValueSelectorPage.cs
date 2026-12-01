using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\ItemWithValueSelectorPage.xaml")]
public class ItemWithValueSelectorPage : ContentPage, IQueryAttributable
{
	private Action<ValueItemWithTranslation> selected_callback;

	private List<ValueItemWithTranslation> items;

	private bool wasLoaded;

	private volatile bool _tapped;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	public ObservableCollection<ValueItemWithTranslation> FilteredItems { get; private set; }

	public ItemWithValueSelectorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ItemWithValueSelectorPage.xaml.cs", 13);
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ItemWithValueSelectorPage.xaml.cs", 23);
		ItemWithValueSelectorPageNavigationArgs required = NavigationArgumentReader.GetRequired<ItemWithValueSelectorPageNavigationArgs>(query);
		items = required.Items.ToList();
		FilteredItems = new ObservableCollection<ValueItemWithTranslation>(items);
		selected_callback = required.SelectedCallback;
		InitializeComponent();
		Title = required.Title;
		cv.ItemsSource = FilteredItems;
		cv.SelectedItem = required.SelectedItem;
	}

	private async void searchBar_TextChanged(object sender, TextChangedEventArgs e)
	{
		LifecycleLogger.LogFire("searchBar_TextChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ItemWithValueSelectorPage.xaml.cs", 38);
		string filtertext = searchBar.Text;
		await Task.Delay(500);
		if (!(filtertext == searchBar.Text))
		{
			return;
		}
		try
		{
			if (string.IsNullOrEmpty(filtertext))
			{
				SetFilteredCollection(items);
				return;
			}
			List<ValueItemWithTranslation> list = new List<ValueItemWithTranslation>(items);
			string[] array = filtertext.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string word in array)
			{
				list = list.Where((ValueItemWithTranslation valueItemWithTranslation) => (!string.IsNullOrEmpty(valueItemWithTranslation.Title) && valueItemWithTranslation.Title.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(valueItemWithTranslation.Description) && valueItemWithTranslation.Description.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();
			}
			SetFilteredCollection(list);
		}
		catch
		{
		}
	}

	private void SetFilteredCollection(IEnumerable<ValueItemWithTranslation> input)
	{
		LifecycleLogger.LogFire("SetFilteredCollection", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ItemWithValueSelectorPage.xaml.cs", 70);
		FilteredItems.Clear();
		foreach (ValueItemWithTranslation item in input)
		{
			FilteredItems.Add(item);
		}
	}

	private void page_Loaded(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("page_Loaded", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ItemWithValueSelectorPage.xaml.cs", 80);
		if (!wasLoaded)
		{
			wasLoaded = true;
			cv.ScrollTo(cv.SelectedItem, null, ScrollToPosition.Center, animate: false);
		}
	}

	private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
	}

	private async void itemGrid_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("itemGrid_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\ItemWithValueSelectorPage.xaml.cs", 106);
		if (!_tapped && wasLoaded && sender != null && sender is BindableObject { BindingContext: not null, BindingContext: ValueItemWithTranslation bindingContext })
		{
			_tapped = true;
			selected_callback(bindingContext);
			await AppNavigation.GoBackAsync();
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("cv")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		CustomEntry customEntry = new CustomEntry();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		Grid grid = new Grid();
		ItemWithValueSelectorPage itemWithValueSelectorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(itemWithValueSelectorPage = this) ?? new NameScope());
		NameScope.SetNameScope(itemWithValueSelectorPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)itemWithValueSelectorPage);
		if (itemWithValueSelectorPage.StyleId == null)
		{
			itemWithValueSelectorPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		customEntry.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("searchBar", (object)customEntry);
		if (customEntry.StyleId == null)
		{
			customEntry.StyleId = "searchBar";
		}
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		page = itemWithValueSelectorPage;
		searchBar = customEntry;
		cv = collectionView;
		itemWithValueSelectorPage.Loaded += itemWithValueSelectorPage.page_Loaded;
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid;
		array[1] = itemWithValueSelectorPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, itemWithValueSelectorPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(18, 11)));
		object obj2 = staticResourceExtension3.ProvideValue(xamlServiceProvider);
		grid.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		customEntry.SetValue(Grid.RowProperty, 0);
		staticResourceExtension2.Key = "SearchEntry";
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
		{
			Key = "SearchEntry"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 3];
		array2[0] = customEntry;
		array2[1] = grid;
		array2[2] = itemWithValueSelectorPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, itemWithValueSelectorPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(22, 13)));
		object obj4 = staticResourceExtension4.ProvideValue(xamlServiceProvider2);
		customEntry.SetValue(VisualElement.StyleProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		customEntry.TextChanged += itemWithValueSelectorPage.searchBar_TextChanged;
		grid.Children.Add(customEntry);
		collectionView.SetValue(Grid.RowProperty, 1);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		collectionView.SelectionChanged += itemWithValueSelectorPage.CollectionView_SelectionChanged;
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
		object[] array3 = new object[0 + 4];
		array3[0] = dataTemplate;
		array3[1] = collectionView;
		array3[2] = grid;
		array3[3] = itemWithValueSelectorPage;
		object[] parentValues = array3;
		ItemWithValueSelectorPage root = itemWithValueSelectorPage;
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
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
			BindingExtension bindingExtension = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label2 = new Label();
			StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope25 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope25);
			tapGestureRecognizer.transientNamescope = nameScope25;
			label.transientNamescope = nameScope25;
			label2.transientNamescope = nameScope25;
			grid2.transientNamescope = nameScope25;
			grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			tapGestureRecognizer.Tapped += root.itemGrid_Tapped;
			grid3.GestureRecognizers.Add(tapGestureRecognizer);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension5.Key = "HeaderFontSize";
			StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
			{
				Key = "HeaderFontSize"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length;
			object[] array4 = new object[(length = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array4, 2, length);
			array4[0] = label;
			array4[1] = grid3;
			object obj5;
			xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array4, Label.FontSizeProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope17, nameScope7, nameScope2 }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(39, 29)));
			object obj6 = staticResourceExtension9.ProvideValue(xamlServiceProvider3);
			label.SetValue(Label.FontSizeProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? ((object)(double)obj6) : obj6);
			label.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension.Path = "Title";
			bindingExtension.TypedBinding = new TypedBinding<ValueItemWithTranslation, string>((ValueItemWithTranslation P_0) => (P_0 != null) ? (P_0.Title, true) : default((string, bool)), (ValueItemWithTranslation P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Title = P_1;
				}
			}, new Tuple<Func<ValueItemWithTranslation, object>, string>[1]
			{
				new Tuple<Func<ValueItemWithTranslation, object>, string>((ValueItemWithTranslation P_0) => P_0, "Title")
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
			label.SetBinding(Label.TextProperty, typedBinding);
			grid3.Children.Add(label);
			label2.SetValue(Grid.RowProperty, 1);
			label2.SetValue(Label.FontAttributesProperty, FontAttributes.Italic);
			staticResourceExtension6.Key = "NormalFontSize";
			StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
			{
				Key = "NormalFontSize"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length2;
			object[] array5 = new object[(length2 = parentValues.Length) + 2];
			Array.Copy(parentValues, 0, array5, 2, length2);
			array5[0] = label2;
			array5[1] = grid3;
			object obj7;
			xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array5, Label.FontSizeProperty, new NameScope[7] { nameScope25, nameScope25, nameScope25, nameScope23, nameScope17, nameScope7, nameScope2 }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(45, 29)));
			object obj8 = staticResourceExtension10.ProvideValue(xamlServiceProvider4);
			label2.SetValue(Label.FontSizeProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(double)obj8) : obj8);
			label2.SetValue(Label.LineBreakModeProperty, LineBreakMode.WordWrap);
			bindingExtension2.Path = "Description";
			bindingExtension2.TypedBinding = new TypedBinding<ValueItemWithTranslation, string>((ValueItemWithTranslation P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), (ValueItemWithTranslation P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Description = P_1;
				}
			}, new Tuple<Func<ValueItemWithTranslation, object>, string>[1]
			{
				new Tuple<Func<ValueItemWithTranslation, object>, string>((ValueItemWithTranslation P_0) => P_0, "Description")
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
			label2.SetBinding(Label.TextProperty, typedBinding2);
			grid3.Children.Add(label2);
			grid2.SetValue(Grid.RowProperty, 2);
			staticResourceExtension7.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			Type? typeFromHandle5 = typeof(IProvideValueTarget);
			int length3;
			object[] array6 = new object[(length3 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array6, 3, length3);
			array6[0] = appThemeBindingExtension;
			array6[1] = grid2;
			array6[2] = grid3;
			object obj9;
			xamlServiceProvider5.Add(typeFromHandle5, obj9 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope17, nameScope7, nameScope2 }, root));
			xamlServiceProvider5.Add(typeof(IReferenceProvider), obj9);
			xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj9);
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 29)));
			object dark = staticResourceExtension11.ProvideValue(xamlServiceProvider5);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension8.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
			Type? typeFromHandle6 = typeof(IProvideValueTarget);
			int length4;
			object[] array7 = new object[(length4 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array7, 3, length4);
			array7[0] = appThemeBindingExtension;
			array7[1] = grid2;
			array7[2] = grid3;
			object obj10;
			xamlServiceProvider6.Add(typeFromHandle6, obj10 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope25, nameScope25, nameScope25, nameScope25, nameScope23, nameScope17, nameScope7, nameScope2 }, root));
			xamlServiceProvider6.Add(typeof(IReferenceProvider), obj10);
			xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj10);
			xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 29)));
			object light = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
			xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(50, 29)));
			BindingBase binding = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider7);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding);
			grid2.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid3.Children.Add(grid2);
			return grid3;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		itemWithValueSelectorPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
