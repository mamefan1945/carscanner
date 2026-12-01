using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Navigation.Arguments;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.Pages;

[XamlFilePath("Pages\\LiveDataChartPage.xaml")]
public class LiveDataChartPage : AutoAdjustableContentPage, IQueryAttributable
{
	private IPID pid;

	private volatile bool loadStarted;

	private volatile bool wasLoaded;

	private LiveDataPageSettings LDPS;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid chartGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LiveDataChartView chart0;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LiveDataChartView chart1;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LiveDataChartView chart2;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private LiveDataChartView chart3;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ComplexAdViewV2 ad;

	private LiveDataChartModelV2 Model0 { get; set; } = new LiveDataChartModelV2();

	private LiveDataChartModelV2 Model1 { get; set; } = new LiveDataChartModelV2();

	private LiveDataChartModelV2 Model2 { get; set; } = new LiveDataChartModelV2();

	private LiveDataChartModelV2 Model3 { get; set; } = new LiveDataChartModelV2();

	public LiveDataChartPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 16);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnLiveData");
		SizeChanged += LiveDataChartPage_SizeChanged;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		try
		{
			LiveDataChartPageNavigationArgs required = NavigationArgumentReader.GetRequired<LiveDataChartPageNavigationArgs>(query);
			pid = required.pid;
		}
		catch (Exception)
		{
		}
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
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 52);
			InitializeComponent();
			if (SharedSettings.Current.AdsProductPurchased)
			{
				ad.IsVisible = false;
			}
			else
			{
				ad.IsVisible = true;
			}
			ToolbarItems.Add(new ToolbarItem("1", "", Set1Chart));
			ToolbarItems.Add(new ToolbarItem("2", "", Set2Charts));
			ToolbarItems.Add(new ToolbarItem("3", "", Set3Charts));
			ToolbarItems.Add(new ToolbarItem("4", "", Set4Charts));
			MainAppRequestProducer.Delegate = UpdateRequestsDelegate;
			LDPS = LiveDataPageSettings.Load();
			if (pid != null)
			{
				LDPS.ChartsVisible = 1;
				LDPS.PIDId0 = pid.Id;
			}
			Model0.SelectedPID = App.OBDReader.CurrentCarData.FindPIDById(LDPS.PIDId0) ?? PID.Empty;
			Model1.SelectedPID = App.OBDReader.CurrentCarData.FindPIDById(LDPS.PIDId1) ?? PID.Empty;
			Model2.SelectedPID = App.OBDReader.CurrentCarData.FindPIDById(LDPS.PIDId2) ?? PID.Empty;
			Model3.SelectedPID = App.OBDReader.CurrentCarData.FindPIDById(LDPS.PIDId3) ?? PID.Empty;
			Model0.DoubleFormatIdx = LDPS.PIDId0_DoubleFormat;
			Model1.DoubleFormatIdx = LDPS.PIDId1_DoubleFormat;
			Model2.DoubleFormatIdx = LDPS.PIDId2_DoubleFormat;
			Model3.DoubleFormatIdx = LDPS.PIDId3_DoubleFormat;
			if (!SharedSettings.Current.AdsProductPurchased && LDPS.ChartsVisible > 2)
			{
				LDPS.ChartsVisible = 2;
				LDPS.PIDId2 = PID.Empty.Id;
				LDPS.PIDId3 = PID.Empty.Id;
			}
			switch (LDPS.ChartsVisible)
			{
			case 1:
				Set1Chart();
				break;
			case 2:
				Set2Charts();
				break;
			case 3:
				Set3Charts();
				break;
			case 4:
				Set4Charts();
				break;
			}
			Model0.PropertyChanged += Model_PropertyChanged;
			Model1.PropertyChanged += Model_PropertyChanged;
			Model2.PropertyChanged += Model_PropertyChanged;
			Model3.PropertyChanged += Model_PropertyChanged;
			chart0.BindingContext = Model0;
			chart1.BindingContext = Model1;
			chart2.BindingContext = Model2;
			chart3.BindingContext = Model3;
			wasLoaded = true;
		}
		base.OnNavigatedTo(args);
	}

	private async void LiveDataChartPage_SizeChanged(object? sender, EventArgs e)
	{
		if (!wasLoaded)
		{
			return;
		}
		double width = Width;
		double height = Height;
		await Task.Delay(100);
		if (Width == width && Height == height)
		{
			switch (LDPS.ChartsVisible)
			{
			case 1:
				Set1Chart();
				break;
			case 2:
				Set2Charts();
				break;
			case 3:
				Set3Charts();
				break;
			case 4:
				Set4Charts();
				break;
			}
		}
	}

	private void Model_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedPID" || e.PropertyName == "DoubleFormatIdx")
		{
			OBDRequestProducerStatic.UpdateOBDReaderRequests();
			LDPS.PIDId0 = ((Model0.SelectedPID == null) ? PID.Empty.Id : Model0.SelectedPID.Id);
			LDPS.PIDId1 = ((Model1.SelectedPID == null) ? PID.Empty.Id : Model1.SelectedPID.Id);
			LDPS.PIDId2 = ((Model2.SelectedPID == null) ? PID.Empty.Id : Model2.SelectedPID.Id);
			LDPS.PIDId3 = ((Model3.SelectedPID == null) ? PID.Empty.Id : Model3.SelectedPID.Id);
			LDPS.PIDId0_DoubleFormat = Model0.DoubleFormatIdx;
			LDPS.PIDId1_DoubleFormat = Model1.DoubleFormatIdx;
			LDPS.PIDId2_DoubleFormat = Model2.DoubleFormatIdx;
			LDPS.PIDId3_DoubleFormat = Model3.DoubleFormatIdx;
			LDPS.Save();
		}
	}

	private void UpdateRequestsDelegate(List<OBDRequest> requests)
	{
		switch (LDPS.ChartsVisible)
		{
		case 1:
			LiveDataPIDModel.GetRequests(Model0.SelectedPID, requests);
			break;
		case 2:
			LiveDataPIDModel.GetRequests(Model0.SelectedPID, requests);
			LiveDataPIDModel.GetRequests(Model1.SelectedPID, requests);
			break;
		case 3:
			LiveDataPIDModel.GetRequests(Model0.SelectedPID, requests);
			LiveDataPIDModel.GetRequests(Model1.SelectedPID, requests);
			LiveDataPIDModel.GetRequests(Model2.SelectedPID, requests);
			break;
		case 4:
			LiveDataPIDModel.GetRequests(Model0.SelectedPID, requests);
			LiveDataPIDModel.GetRequests(Model1.SelectedPID, requests);
			LiveDataPIDModel.GetRequests(Model2.SelectedPID, requests);
			LiveDataPIDModel.GetRequests(Model3.SelectedPID, requests);
			break;
		}
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 215);
		Model0.Unsubscribe();
		Model1.Unsubscribe();
		Model2.Unsubscribe();
		Model3.Unsubscribe();
		Model0.PropertyChanged -= Model_PropertyChanged;
		Model1.PropertyChanged -= Model_PropertyChanged;
		Model2.PropertyChanged -= Model_PropertyChanged;
		Model3.PropertyChanged -= Model_PropertyChanged;
		MainAppRequestProducer.Delegate = null;
		chart0?.UnsubscribeAndClear();
		chart1?.UnsubscribeAndClear();
		chart2?.UnsubscribeAndClear();
		chart3?.UnsubscribeAndClear();
		return base.OnBackButtonPressed();
	}

	private void Set1Chart()
	{
		LifecycleLogger.LogFire("Set1Chart", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 234);
		chart0.IsVisible = true;
		chart1.IsVisible = false;
		chart2.IsVisible = false;
		chart3.IsVisible = false;
		chartGrid.RowDefinitions.Clear();
		chartGrid.ColumnDefinitions.Clear();
		if (Width > Height)
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
		}
		else
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
		}
		LDPS.ChartsVisible = 1;
		LDPS.Save();
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private void Set2Charts()
	{
		LifecycleLogger.LogFire("Set2Charts", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 268);
		chart0.IsVisible = true;
		chart1.IsVisible = true;
		chart2.IsVisible = false;
		chart3.IsVisible = false;
		chartGrid.RowDefinitions.Clear();
		chartGrid.ColumnDefinitions.Clear();
		if (Width > Height)
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
			Grid.SetRow((BindableObject)chart1, 0);
			Grid.SetColumn((BindableObject)chart1, 1);
		}
		else
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
			Grid.SetRow((BindableObject)chart1, 1);
			Grid.SetColumn((BindableObject)chart1, 0);
		}
		LDPS.ChartsVisible = 2;
		LDPS.Save();
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private async void Set3Charts()
	{
		LifecycleLogger.LogFire("Set3Charts", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 306);
		if (!SharedSettings.Current.AdsProductPurchased)
		{
			string format = Translate.GetString("DataRecordItemsSelectorPage_FreeLimit2");
			format = string.Format(format, 3);
			await DisplayAlert("Car Scanner Pro", format, "OK");
			return;
		}
		chart0.IsVisible = true;
		chart1.IsVisible = true;
		chart2.IsVisible = true;
		chart3.IsVisible = false;
		chartGrid.RowDefinitions.Clear();
		chartGrid.ColumnDefinitions.Clear();
		if (Width > Height)
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
			Grid.SetRow((BindableObject)chart1, 0);
			Grid.SetColumn((BindableObject)chart1, 1);
			Grid.SetRow((BindableObject)chart2, 0);
			Grid.SetColumn((BindableObject)chart2, 2);
		}
		else
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
			Grid.SetRow((BindableObject)chart1, 1);
			Grid.SetColumn((BindableObject)chart1, 0);
			Grid.SetRow((BindableObject)chart2, 2);
			Grid.SetColumn((BindableObject)chart2, 0);
		}
		LDPS.ChartsVisible = 3;
		LDPS.Save();
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	private async void Set4Charts()
	{
		LifecycleLogger.LogFire("Set4Charts", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\Pages\\LiveDataChartPage.xaml.cs", 360);
		if (!SharedSettings.Current.AdsProductPurchased)
		{
			string format = Translate.GetString("DataRecordItemsSelectorPage_FreeLimit2");
			format = string.Format(format, 4);
			await DisplayAlert("Car Scanner Pro", format, "OK");
			return;
		}
		chart0.IsVisible = true;
		chart1.IsVisible = true;
		chart2.IsVisible = true;
		chart3.IsVisible = true;
		chartGrid.RowDefinitions.Clear();
		chartGrid.ColumnDefinitions.Clear();
		if (Width > Height)
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
			Grid.SetRow((BindableObject)chart1, 0);
			Grid.SetColumn((BindableObject)chart1, 1);
			Grid.SetRow((BindableObject)chart2, 0);
			Grid.SetColumn((BindableObject)chart2, 2);
			Grid.SetRow((BindableObject)chart3, 0);
			Grid.SetColumn((BindableObject)chart3, 3);
		}
		else
		{
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			chartGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
			Grid.SetRow((BindableObject)chart0, 0);
			Grid.SetColumn((BindableObject)chart0, 0);
			Grid.SetRow((BindableObject)chart1, 0);
			Grid.SetColumn((BindableObject)chart1, 1);
			Grid.SetRow((BindableObject)chart2, 1);
			Grid.SetColumn((BindableObject)chart2, 0);
			Grid.SetRow((BindableObject)chart3, 1);
			Grid.SetColumn((BindableObject)chart3, 1);
		}
		LDPS.ChartsVisible = 4;
		LDPS.Save();
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("chartGrid")]
	[MemberNotNull("chart0")]
	[MemberNotNull("chart1")]
	[MemberNotNull("chart2")]
	[MemberNotNull("chart3")]
	[MemberNotNull("ad")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		LiveDataChartView liveDataChartView = new LiveDataChartView();
		LiveDataChartView liveDataChartView2 = new LiveDataChartView();
		LiveDataChartView liveDataChartView3 = new LiveDataChartView();
		LiveDataChartView liveDataChartView4 = new LiveDataChartView();
		Grid grid = new Grid();
		ComplexAdViewV2 complexAdViewV = new ComplexAdViewV2();
		Grid grid2 = new Grid();
		LiveDataChartPage liveDataChartPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(liveDataChartPage = this) ?? new NameScope());
		NameScope.SetNameScope(liveDataChartPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)liveDataChartPage);
		if (liveDataChartPage.StyleId == null)
		{
			liveDataChartPage.StyleId = "page";
		}
		grid2.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chartGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "chartGrid";
		}
		liveDataChartView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart0", (object)liveDataChartView);
		if (liveDataChartView.StyleId == null)
		{
			liveDataChartView.StyleId = "chart0";
		}
		liveDataChartView2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart1", (object)liveDataChartView2);
		if (liveDataChartView2.StyleId == null)
		{
			liveDataChartView2.StyleId = "chart1";
		}
		liveDataChartView3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart2", (object)liveDataChartView3);
		if (liveDataChartView3.StyleId == null)
		{
			liveDataChartView3.StyleId = "chart2";
		}
		liveDataChartView4.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chart3", (object)liveDataChartView4);
		if (liveDataChartView4.StyleId == null)
		{
			liveDataChartView4.StyleId = "chart3";
		}
		complexAdViewV.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("ad", (object)complexAdViewV);
		if (complexAdViewV.StyleId == null)
		{
			complexAdViewV.StyleId = "ad";
		}
		page = liveDataChartPage;
		chartGrid = grid;
		chart0 = liveDataChartView;
		chart1 = liveDataChartView2;
		chart2 = liveDataChartView3;
		chart3 = liveDataChartView4;
		ad = complexAdViewV;
		translateExtension.Text = "main_btnLiveData";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		liveDataChartPage.SetBinding(Page.TitleProperty, binding);
		staticResourceExtension.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = grid2;
		array[1] = liveDataChartPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[3] { nameScope, nameScope, nameScope }, liveDataChartPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(17, 11)));
		object obj2 = staticResourceExtension2.ProvideValue(xamlServiceProvider);
		grid2.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowProperty, 0);
		grid.Children.Add(liveDataChartView);
		liveDataChartView2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(liveDataChartView2);
		liveDataChartView3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(liveDataChartView3);
		liveDataChartView4.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		grid.Children.Add(liveDataChartView4);
		grid2.Children.Add(grid);
		complexAdViewV.SetValue(Grid.RowProperty, 1);
		grid2.Children.Add(complexAdViewV);
		liveDataChartPage.SetValue(ContentPage.ContentProperty, grid2);
	}
}
