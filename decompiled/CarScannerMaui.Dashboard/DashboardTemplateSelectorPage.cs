using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Dashboard.DashboardPageTemplates;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Xaml;

namespace CarScannerMaui.Dashboard;

[XamlFilePath("Dashboard\\DashboardTemplateSelectorPage.xaml")]
public class DashboardTemplateSelectorPage : AutoAdjustableContentPage, IQueryAttributable
{
	private int _itemsCount;

	private DashboardTypes? PreselectedTemplate;

	private readonly NavigationResultController<DashboardTypes?> _navigationResult = new NavigationResultController<DashboardTypes?>();

	private volatile bool loadStarted;

	private volatile bool pageLoaded;

	private List<BaseDashboardPage> list;

	private int PreselectedCount;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView collectionView;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private GridItemsLayout gridLayout;

	public DashboardTypes? SelectionResult { get; private set; }

	public static async Task<DashboardTypes?> SelectTemplateAsync(DashboardTypes? preselectedTemplate = null, int itemsCount = 0)
	{
		LifecycleLogger.LogFire("SelectTemplateAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardTemplateSelectorPage.xaml.cs", 13);
		NavigationResultSource<DashboardTypes?> resultSource = new NavigationResultSource<DashboardTypes?>();
		DashboardTemplateSelectorPageNavigationArgs args = new DashboardTemplateSelectorPageNavigationArgs(preselectedTemplate, itemsCount, resultSource);
		await SafeNavigationService.RunAsync(() => AppNavigation.GoToAsync(AppRoutes.Dashboard.DashboardTemplateSelectorPage, args));
		return await resultSource.Task;
	}

	public DashboardTemplateSelectorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardTemplateSelectorPage.xaml.cs", 29);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("DashboardTemplateSelectorPage_ChooseDashboardPageType");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoaded)
		{
			if (loadStarted)
			{
				return;
			}
			loadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardTemplateSelectorPage.xaml.cs", 66);
			InitializeComponent();
			list = new List<BaseDashboardPage>(36)
			{
				new Dash_CustomPage(),
				new Dash_just1(),
				new Dash_just2(),
				new Dash_1_6(),
				new Dash_1big2small(),
				new Dash_1big4small_top(),
				new Dash_2_1_1_2table(),
				new Dash_2_1_2_2(),
				new Dash_3_1_1_3table(),
				new Dash_3_1_2_2(),
				new Dash_3_1_2_3(),
				new Dash_3_1_3_3(),
				new Dash_3_1_3table(),
				new Dash_3_2_3(),
				new Dash_3_3_1_3_3(),
				new Dash_3vertical(),
				new Dash_3x3(),
				new Dash_3x3_w_vert_spaces(),
				new Dash_3x4table(),
				new Dash_3x5table(),
				new Dash_4square_6lines(),
				new Dash_4table(),
				new Dash_4vertical(),
				new Dash_4x4(),
				new Dash_4x5(),
				new Dash_4x6(),
				new Dash_5_big_in_center(),
				new Dash_5vertical(),
				new Dash_5x2(),
				new Dash_5x5(),
				new Dash_6_2_1_2_1(),
				new Dash_6table(),
				new Dash_6x5(),
				new Dash_8table(),
				new Dash_8vertical()
			};
			if (_itemsCount > 0)
			{
				list = list.Where((BaseDashboardPage baseDashboardPage2) => baseDashboardPage2.ItemsCount == _itemsCount || baseDashboardPage2 is Dash_CustomPage).ToList();
			}
			list = list.OrderBy((BaseDashboardPage baseDashboardPage2) => baseDashboardPage2.ItemsCount).ToList();
			collectionView.ItemsSource = list;
			if (PreselectedTemplate.HasValue && PreselectedTemplate.HasValue)
			{
				BaseDashboardPage baseDashboardPage = list.FirstOrDefault((BaseDashboardPage baseDashboardPage2) => baseDashboardPage2.DashboardType == PreselectedTemplate.Value);
				if (baseDashboardPage != null)
				{
					collectionView.SelectedItem = baseDashboardPage;
					PreselectedCount = baseDashboardPage.ItemsCount;
				}
				collectionView.ScrollTo(baseDashboardPage, null, ScrollToPosition.MakeVisible, animate: false);
			}
			collectionView.SelectionChanged += collectionView_SelectionChanged;
			pageLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	protected override void OnNavigatedFrom(NavigatedFromEventArgs args)
	{
		base.OnNavigatedFrom(args);
		_navigationResult.CompleteDefaultIfPending();
	}

	private void ContentPagePlus_SizeChanged(object sender, EventArgs e)
	{
		if (Width > Height)
		{
			gridLayout.Span = 5;
		}
		else
		{
			gridLayout.Span = 3;
		}
	}

	private async void collectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		LifecycleLogger.LogFire("collectionView_SelectionChanged", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardTemplateSelectorPage.xaml.cs", 172);
		if (e.CurrentSelection == e.PreviousSelection || e.CurrentSelection == null || e.CurrentSelection.Count == 0)
		{
			return;
		}
		object obj = e.CurrentSelection[0];
		if (!(obj is BaseDashboardPage newDashPage))
		{
			return;
		}
		if (!PreselectedTemplate.HasValue)
		{
			await ReturnResultAsync(newDashPage.DashboardType);
		}
		else
		{
			if (newDashPage.DashboardType == PreselectedTemplate)
			{
				return;
			}
			if (newDashPage.DashboardType == DashboardTypes.Custom || PreselectedCount <= newDashPage.ItemsCount || await DisplayAlert(Translate.GetString("DashboardTemplateSelectorPage_TemplateSmaller_Title"), Translate.GetString("DashboardTemplateSelectorPage_TemplateSmaller_Text"), Translate.GetString("common_Yes"), Translate.GetString("common_Cancel")))
			{
				await ReturnResultAsync(newDashPage.DashboardType);
				return;
			}
			collectionView.SelectedItem = list.FirstOrDefault((BaseDashboardPage baseDashboardPage) => baseDashboardPage.DashboardType == PreselectedTemplate);
		}
	}

	private async Task ReturnResultAsync(DashboardTypes? result)
	{
		LifecycleLogger.LogFire("ReturnResultAsync", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Dashboard\\DashboardTemplateSelectorPage.xaml.cs", 216);
		SelectionResult = result;
		await _navigationResult.CompleteAndGoBackAsync(result);
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		DashboardTemplateSelectorPageNavigationArgs required = NavigationArgumentReader.GetRequired<DashboardTemplateSelectorPageNavigationArgs>(query);
		PreselectedTemplate = required.PreselectedTemplate;
		_itemsCount = required.ItemsCount;
		_navigationResult.Initialize(required.ResultSource);
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("collectionView")]
	[MemberNotNull("gridLayout")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		GridItemsLayout gridItemsLayout = new GridItemsLayout(ItemsLayoutOrientation.Vertical);
		DataTemplate dataTemplate = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		DashboardTemplateSelectorPage dashboardTemplateSelectorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dashboardTemplateSelectorPage = this) ?? new NameScope());
		NameScope.SetNameScope(dashboardTemplateSelectorPage, nameScope);
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("collectionView", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "collectionView";
		}
		((INameScope)nameScope).RegisterName("gridLayout", (object)gridItemsLayout);
		this.collectionView = collectionView;
		gridLayout = gridItemsLayout;
		translateExtension.Text = "DashboardTemplateSelectorPage_ChooseDashboardPageType";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		dashboardTemplateSelectorPage.SetBinding(Microsoft.Maui.Controls.Page.TitleProperty, binding);
		dashboardTemplateSelectorPage.SetValue(Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page.UseSafeAreaProperty, true);
		dashboardTemplateSelectorPage.SizeChanged += dashboardTemplateSelectorPage.ContentPagePlus_SizeChanged;
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.Single);
		gridItemsLayout.SetValue(GridItemsLayout.SpanProperty, 3);
		collectionView.SetValue(StructuredItemsView.ItemsLayoutProperty, gridItemsLayout);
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
		object[] array = new object[0 + 3];
		array[0] = dataTemplate;
		array[1] = collectionView;
		array[2] = dashboardTemplateSelectorPage;
		object[] parentValues = array;
		DashboardTemplateSelectorPage root = dashboardTemplateSelectorPage;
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
			BindingExtension bindingExtension = new BindingExtension();
			Image image = new Image();
			NameScope value = new NameScope();
			NameScope.SetNameScope(image, value);
			image.SetValue(View.MarginProperty, new Thickness(10.0));
			image.SetValue(Microsoft.Maui.Controls.VisualElement.HeightRequestProperty, 200.0);
			bindingExtension.Mode = BindingMode.OneTime;
			bindingExtension.Path = "PreviewFile";
			bindingExtension.TypedBinding = new TypedBinding<BaseDashboardPage, string>((BaseDashboardPage P_0) => (P_0 != null) ? (P_0.PreviewFile, true) : default((string, bool)), null, null);
			bindingExtension.TypedBinding.Mode = bindingExtension.Mode;
			bindingExtension.TypedBinding.Converter = bindingExtension.Converter;
			bindingExtension.TypedBinding.ConverterParameter = bindingExtension.ConverterParameter;
			bindingExtension.TypedBinding.StringFormat = bindingExtension.StringFormat;
			bindingExtension.TypedBinding.Source = bindingExtension.Source;
			bindingExtension.TypedBinding.UpdateSourceEventName = bindingExtension.UpdateSourceEventName;
			bindingExtension.TypedBinding.FallbackValue = bindingExtension.FallbackValue;
			bindingExtension.TypedBinding.TargetNullValue = bindingExtension.TargetNullValue;
			BindingBase typedBinding = bindingExtension.TypedBinding;
			image.SetBinding(Image.SourceProperty, typedBinding);
			return image;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		dashboardTemplateSelectorPage.SetValue(ContentPage.ContentProperty, collectionView);
	}
}
