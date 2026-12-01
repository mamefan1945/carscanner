using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Coding.PagesV2;

[XamlFilePath("Coding\\PagesV2\\CodingListPageV2.xaml")]
public class CodingListPageV2 : ContentPage, IQueryAttributable
{
	private bool wasLoaded;

	private CodingListModel Model;

	private string filtertext = "";

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	public CodingListPageV2()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingListPageV2.xaml.cs", 13);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingListPageV2.xaml.cs", 25);
		CodingListPageV2NavigationArgs required = NavigationArgumentReader.GetRequired<CodingListPageV2NavigationArgs>(query);
		Model = required.Model;
		Title = required.Title;
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			wasLoaded = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingListPageV2.xaml.cs", 36);
			InitializeComponent();
			cv.BindingContext = Model;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private async void searchBar_TextChanged(object sender, TextChangedEventArgs e)
	{
		filtertext = searchBar.Text;
		await Task.Delay(500);
		if (filtertext == searchBar.Text)
		{
			try
			{
				Model.Filter = filtertext;
			}
			catch
			{
			}
		}
	}

	private async void item_Tapped(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("item_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Coding\\PagesV2\\CodingListPageV2.xaml.cs", 71);
		if (sender == null || !(sender is BindableObject { BindingContext: not null, BindingContext: ICodingContainer bindingContext }))
		{
			return;
		}
		if (bindingContext.ValueType == AdaptationValueTypes.OptionType)
		{
			if (bindingContext is IServiceProcedure)
			{
				await AppNavigation.GoToAsync(AppRoutes.Coding.CodingServiceProcedurePage, bindingContext);
			}
			else
			{
				await AppNavigation.GoToAsync(AppRoutes.Coding.UniversalCodingPageV2, bindingContext);
			}
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.InputValueType)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.UniversalCodingPageV2, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.MQBLightConfiguration)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.CodingLightConfigurationPage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.InputHexDataType)
		{
			if (bindingContext is CustomizableCodingTemplate)
			{
				await AppNavigation.GoToAsync(AppRoutes.Coding.CodingWithHexInput, bindingContext);
			}
			else
			{
				await AppNavigation.GoToAsync(AppRoutes.Coding.LongCodingPage, bindingContext);
			}
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.MQBColorList)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.CodingWithColorSelectionPage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.MQBParametrizeDump)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.DataSetDumperPage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.InputTextType)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.UniversalCodingPageV2, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.MQBFPAEditor)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.FPAProfileCodingPage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.ToyotaTPMSSensor)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.ToyotaTPMS2APage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.MQBRKDSGenerator)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.VagRKDSPage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.MQBA5Customization)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.CodingA5CustomizationPage, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.InputFloatIEEE754)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.UniversalCodingPageV2, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.TailgateCustomization)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.MQBTailGatePageCustomization, bindingContext);
		}
		else if (bindingContext.ValueType == AdaptationValueTypes.TPMS)
		{
			await AppNavigation.GoToAsync(AppRoutes.Coding.TPMS4WheelsPage, bindingContext);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("cv")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		CustomEntry customEntry = new CustomEntry();
		BindingExtension bindingExtension = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		Grid grid = new Grid();
		CodingListPageV2 codingListPageV;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(codingListPageV = this) ?? new NameScope());
		NameScope.SetNameScope(codingListPageV, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)codingListPageV);
		if (codingListPageV.StyleId == null)
		{
			codingListPageV.StyleId = "page";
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
		page = codingListPageV;
		searchBar = customEntry;
		cv = collectionView;
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star)));
		grid.SetValue(Grid.RowSpacingProperty, 5.0);
		customEntry.SetValue(Grid.RowProperty, 0);
		staticResourceExtension.Key = "SearchEntry";
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
		{
			Key = "SearchEntry"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = customEntry;
		array[1] = grid;
		array[2] = codingListPageV;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, codingListPageV));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(21, 13)));
		object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
		customEntry.SetValue(VisualElement.StyleProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		customEntry.TextChanged += codingListPageV.searchBar_TextChanged;
		grid.Children.Add(customEntry);
		collectionView.SetValue(Grid.RowProperty, 1);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension.Path = "FilteredCollection";
		bindingExtension.TypedBinding = new TypedBinding<CodingListModel, ObservableCollection<ICodingContainer>>((CodingListModel P_0) => (P_0 != null) ? (P_0.FilteredCollection, true) : default((ObservableCollection<ICodingContainer>, bool)), (CodingListModel P_0, ObservableCollection<ICodingContainer> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FilteredCollection = P_1;
			}
		}, new Tuple<Func<CodingListModel, object>, string>[1]
		{
			new Tuple<Func<CodingListModel, object>, string>((CodingListModel P_0) => P_0, "FilteredCollection")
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
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, typedBinding);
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
		object[] array2 = new object[0 + 4];
		array2[0] = dataTemplate;
		array2[1] = collectionView;
		array2[2] = grid;
		array2[3] = codingListPageV;
		object[] parentValues = array2;
		CodingListPageV2 root = codingListPageV;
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
			BindingExtension bindingExtension2 = new BindingExtension();
			BindingExtension bindingExtension3 = new BindingExtension();
			SettingsAction settingsAction = new SettingsAction();
			NameScope value = new NameScope();
			NameScope.SetNameScope(settingsAction, value);
			bindingExtension2.Path = "Name";
			bindingExtension2.TypedBinding = new TypedBinding<ICodingContainer, string>((ICodingContainer P_0) => (P_0 != null) ? (P_0.Name, true) : default((string, bool)), (ICodingContainer P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Name = P_1;
				}
			}, new Tuple<Func<ICodingContainer, object>, string>[1]
			{
				new Tuple<Func<ICodingContainer, object>, string>((ICodingContainer P_0) => P_0, "Name")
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
			settingsAction.SetBinding(SettingsItemBase.TitleProperty, typedBinding2);
			settingsAction.SetValue(View.MarginProperty, new Thickness(0.0, 0.0, 0.0, 4.0));
			settingsAction.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(0.0, 2.0));
			bindingExtension3.Path = "Description";
			bindingExtension3.TypedBinding = new TypedBinding<ICodingContainer, string>((ICodingContainer P_0) => (P_0 != null) ? (P_0.Description, true) : default((string, bool)), null, new Tuple<Func<ICodingContainer, object>, string>[1]
			{
				new Tuple<Func<ICodingContainer, object>, string>((ICodingContainer P_0) => P_0, "Description")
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
			settingsAction.SetBinding(SettingsItemBase.DescriptionProperty, typedBinding3);
			settingsAction.Tapped += root.item_Tapped;
			return settingsAction;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		grid.Children.Add(collectionView);
		codingListPageV.SetValue(ContentPage.ContentProperty, grid);
	}
}
