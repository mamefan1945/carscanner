using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Controls;
using CarScannerMaui.Navigation;
using CarScannerMaui.Settings;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;

namespace CarScannerMaui.DataRecorder;

[XamlFilePath("DataRecorder\\DataRecordItemsSelectorPage.xaml")]
public class DataRecordItemsSelectorPage : AutoAdjustableContentPage, IQueryAttributable
{
	[CompilerGenerated]
	private sealed class _003CInitializeComponent_003E_anonXamlCDataTemplate_27
	{
		internal object[] parentValues;

		internal DataRecordItemsSelectorPage root;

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

		internal NameScope _scope33;

		internal NameScope _scope34;

		internal NameScope _scope35;

		internal NameScope _scope36;

		internal NameScope _scope37;

		internal NameScope _scope38;

		internal NameScope _scope39;

		internal NameScope _scope40;

		internal NameScope _scope41;

		internal NameScope _scope42;

		internal NameScope _scope43;

		internal NameScope _scope44;

		internal NameScope _scope45;

		internal NameScope _scope46;

		internal NameScope _scope47;

		internal NameScope _scope48;

		internal NameScope _scope49;

		internal NameScope _scope50;

		internal NameScope _scope51;

		internal NameScope _scope52;

		internal NameScope _scope53;

		internal NameScope _scope54;

		internal NameScope _scope55;

		internal NameScope _scope56;

		internal NameScope _scope57;

		internal NameScope _scope58;

		internal NameScope _scope59;

		internal NameScope _scope60;

		internal NameScope _scope61;

		internal NameScope _scope62;

		internal NameScope _scope63;

		internal NameScope _scope64;

		internal NameScope _scope65;

		internal NameScope _scope66;

		internal NameScope _scope67;

		internal NameScope _scope68;

		internal NameScope _scope69;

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
			NameScope nameScope34 = _scope33;
			NameScope nameScope35 = _scope34;
			NameScope nameScope36 = _scope35;
			NameScope nameScope37 = _scope36;
			NameScope nameScope38 = _scope37;
			NameScope nameScope39 = _scope38;
			NameScope nameScope40 = _scope39;
			NameScope nameScope41 = _scope40;
			NameScope nameScope42 = _scope41;
			NameScope nameScope43 = _scope42;
			NameScope nameScope44 = _scope43;
			NameScope nameScope45 = _scope44;
			NameScope nameScope46 = _scope45;
			NameScope nameScope47 = _scope46;
			NameScope nameScope48 = _scope47;
			NameScope nameScope49 = _scope48;
			NameScope nameScope50 = _scope49;
			NameScope nameScope51 = _scope50;
			NameScope nameScope52 = _scope51;
			NameScope nameScope53 = _scope52;
			NameScope nameScope54 = _scope53;
			NameScope nameScope55 = _scope54;
			NameScope nameScope56 = _scope55;
			NameScope nameScope57 = _scope56;
			NameScope nameScope58 = _scope57;
			NameScope nameScope59 = _scope58;
			NameScope nameScope60 = _scope59;
			NameScope nameScope61 = _scope60;
			NameScope nameScope62 = _scope61;
			NameScope nameScope63 = _scope62;
			NameScope nameScope64 = _scope63;
			NameScope nameScope65 = _scope64;
			NameScope nameScope66 = _scope65;
			NameScope nameScope67 = _scope66;
			NameScope nameScope68 = _scope67;
			NameScope nameScope69 = _scope68;
			NameScope nameScope70 = _scope69;
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			BindingExtension bindingExtension2 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid = new Grid();
			Grid grid2 = new Grid();
			NameScope nameScope71 = new NameScope();
			NameScope.SetNameScope(grid2, nameScope71);
			tapGestureRecognizer.transientNamescope = nameScope71;
			checkBox.transientNamescope = nameScope71;
			label.transientNamescope = nameScope71;
			grid.transientNamescope = nameScope71;
			grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid2.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid2.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid2.SetValue(Grid.RowSpacingProperty, 2.0);
			tapGestureRecognizer.Tapped += root.item_Tapped;
			grid2.GestureRecognizers.Add(tapGestureRecognizer);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension.Mode = BindingMode.OneWay;
			bindingExtension.Path = "IsSelected";
			XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
			Type? typeFromHandle = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
			xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider.Add(typeFromHandle, new XamlTypeResolver(xmlNamespaceResolver, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_27).Assembly));
			BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
			checkBox.SetBinding(CheckBox.IsCheckedProperty, binding);
			grid2.Children.Add(checkBox);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 1);
			bindingExtension2.Path = "Name";
			XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
			Type? typeFromHandle2 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider2.Add(typeFromHandle2, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_27).Assembly));
			BindingBase binding2 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider2);
			label.SetBinding(Label.TextProperty, binding2);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid2.Children.Add(label);
			grid.SetValue(Grid.RowProperty, 1);
			grid.SetValue(Grid.ColumnProperty, 0);
			grid.SetValue(Grid.ColumnSpanProperty, 2);
			grid.SetValue(View.MarginProperty, new Thickness(5.0));
			staticResourceExtension.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
			Type? typeFromHandle3 = typeof(IProvideValueTarget);
			int length;
			object[] array = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array, 3, length);
			array[0] = appThemeBindingExtension;
			array[1] = grid;
			array[2] = grid2;
			object obj;
			xamlServiceProvider3.Add(typeFromHandle3, obj = new SimpleValueTargetProvider(array, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope71, nameScope71, nameScope71, nameScope71, nameScope30, nameScope22, nameScope10, nameScope }, root));
			xamlServiceProvider3.Add(typeof(IReferenceProvider), obj);
			xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj);
			xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			object dark = staticResourceExtension3.ProvideValue(xamlServiceProvider3);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension2.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
			Type? typeFromHandle4 = typeof(IProvideValueTarget);
			int length2;
			object[] array2 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array2, 3, length2);
			array2[0] = appThemeBindingExtension;
			array2[1] = grid;
			array2[2] = grid2;
			object obj2;
			xamlServiceProvider4.Add(typeFromHandle4, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope71, nameScope71, nameScope71, nameScope71, nameScope30, nameScope22, nameScope10, nameScope }, root));
			xamlServiceProvider4.Add(typeof(IReferenceProvider), obj2);
			xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj2);
			xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			object light = staticResourceExtension4.ProvideValue(xamlServiceProvider4);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
			xamlServiceProvider5.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid, VisualElement.BackgroundColorProperty));
			xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			BindingBase binding3 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
			grid.SetBinding(VisualElement.BackgroundColorProperty, binding3);
			grid.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid2.Children.Add(grid);
			return grid2;
		}
	}

	private volatile bool pageLoadStarted;

	private volatile bool pageLoadFinished;

	private ObservableCollection<DataRecord> PidList;

	private SmartCollection<DataRecord> _FilteredPidList = new SmartCollection<DataRecord>();

	private string _Filter = "";

	private string filtertext = "";

	private Timer _rotateTimer;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private AutoAdjustableContentPage page;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid rootGrid;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CustomEntry searchBar;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnDTC;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnSpeedTest;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ActivityFrame activityFrame;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SettingsButton btnOK;

	public IDataRecordContainer Container { get; set; }

	public SmartCollection<DataRecord> FilteredPidList => _FilteredPidList;

	public string Filter
	{
		get
		{
			return _Filter;
		}
		set
		{
			_Filter = value;
			OnPropertyChanged("Filter");
			UpdateFilter();
		}
	}

	public DataRecordItemsSelectorPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 18);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		LifecycleLogger.LogFire("ApplyQueryAttributes", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 29);
		IDataRecordContainer dataRecordContainer = (Container = NavigationArgumentReader.GetRequired<IDataRecordContainer>(query));
		Title = Container.Title;
		PidList = new ObservableCollection<DataRecord>(dataRecordContainer.Records);
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!pageLoadStarted)
		{
			pageLoadStarted = true;
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 45);
			UpdateFilter();
			InitializeComponent();
			btnOK.SetPadding(new Thickness(0.0, 10.0));
			_rotateTimer = new Timer(500.0);
			_rotateTimer.AutoReset = false;
			_rotateTimer.Elapsed += _rotateTimer_Elapsed;
			if (PidList.Count == 0)
			{
				searchBar.IsVisible = false;
				btnOK.IsVisible = false;
			}
			bool flag = PidList.Count > 0;
			new List<SettingsButton>();
			if (Container.HasDTC)
			{
				btnDTC.IsVisible = true;
			}
			if (Container.HasSpeedTests)
			{
				btnSpeedTest.IsVisible = true;
			}
			if (flag)
			{
				btnOK.IsVisible = true;
			}
			ToolbarItem item = new ToolbarItem("", "toolbar_checked.png", () =>
			{
				foreach (DataRecord record in Container.Records)
				{
					record.IsSelected = true;
				}
			});
			ToolbarItem item2 = new ToolbarItem("", "toolbar_unchecked.png", () =>
			{
				foreach (DataRecord record2 in Container.Records)
				{
					record2.IsSelected = false;
				}
			});
			ToolbarItem item3 = new ToolbarItem("", "toolbar_filter.png", () =>
			{
				searchBar.IsVisible = !searchBar.IsVisible;
			});
			ToolbarItems.Add(item);
			ToolbarItems.Add(item2);
			ToolbarItems.Add(item3);
			pageLoadFinished = true;
			page_SizeChanged(this, EventArgs.Empty);
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
	}

	private void SetVerticalLayout()
	{
		rootGrid.RowDefinitions.Clear();
		rootGrid.ColumnDefinitions.Clear();
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		Grid.SetRow((BindableObject)searchBar, 0);
		Grid.SetColumn((BindableObject)searchBar, 0);
		Grid.SetColumnSpan((BindableObject)searchBar, 1);
		Grid.SetRow((BindableObject)cv, 1);
		Grid.SetColumn((BindableObject)cv, 0);
		Grid.SetColumnSpan((BindableObject)cv, 1);
		Grid.SetRow((BindableObject)activityFrame, 1);
		Grid.SetColumn((BindableObject)activityFrame, 0);
		Grid.SetColumnSpan((BindableObject)activityFrame, 1);
		Grid.SetRow((BindableObject)btnOK, 2);
		Grid.SetColumn((BindableObject)btnOK, 0);
		Grid.SetColumnSpan((BindableObject)btnOK, 1);
	}

	private async void SetHorizontalLayout()
	{
		double value = 0.9;
		double value2 = 0.1;
		rootGrid.RowDefinitions.Clear();
		rootGrid.ColumnDefinitions.Clear();
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));
		rootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
		rootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(value, GridUnitType.Star)));
		rootGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(value2, GridUnitType.Star)));
		Grid.SetRow((BindableObject)searchBar, 0);
		Grid.SetColumn((BindableObject)searchBar, 0);
		Grid.SetColumnSpan((BindableObject)searchBar, 2);
		Grid.SetRow((BindableObject)cv, 1);
		Grid.SetColumn((BindableObject)cv, 0);
		Grid.SetColumnSpan((BindableObject)cv, 1);
		Grid.SetRow((BindableObject)activityFrame, 1);
		Grid.SetColumn((BindableObject)activityFrame, 0);
		Grid.SetColumnSpan((BindableObject)activityFrame, 1);
		Grid.SetRow((BindableObject)btnOK, 1);
		Grid.SetColumn((BindableObject)btnOK, 1);
		Grid.SetColumnSpan((BindableObject)btnOK, 1);
	}

	private void UpdateFilter()
	{
		if (string.IsNullOrEmpty(Filter))
		{
			FilteredPidList.Reset(PidList);
			return;
		}
		string text = Filter.Trim();
		IEnumerable<DataRecord> enumerable = PidList;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(new char[1] { ' ' });
			foreach (string word in array)
			{
				enumerable = enumerable.Where((DataRecord dataRecord) => (!string.IsNullOrEmpty(dataRecord.Name) && dataRecord.Name.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0) || (!string.IsNullOrEmpty(dataRecord.ShortName) && dataRecord.ShortName.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0));
			}
		}
		FilteredPidList.Reset(enumerable);
	}

	private async void searchBar_TextChanged(object sender, TextChangedEventArgs e)
	{
		filtertext = searchBar.Text;
		await Task.Delay(500);
		if (filtertext == searchBar.Text)
		{
			try
			{
				Filter = filtertext;
			}
			catch
			{
			}
		}
	}

	private void item_Tapped(object sender, TappedEventArgs e)
	{
		LifecycleLogger.LogFire("item_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 250);
		if (sender != null && sender is BindableObject { BindingContext: not null, BindingContext: DataRecord bindingContext })
		{
			bindingContext.IsSelected = !bindingContext.IsSelected;
		}
	}

	private void page_Appearing(object sender, EventArgs e)
	{
		if (activityFrame != null)
		{
			activityFrame.IsVisible = false;
		}
	}

	private async void btnOK_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnOK_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 277);
		int num = Enumerable.Count(Container.Records, (DataRecord dataRecord) => dataRecord.IsSelected);
		if (num == 0)
		{
			await DisplayAlert(Translate.GetString("DataRecordItemsSelectorPage_NoItemsSelectedTitle"), Translate.GetString("DataRecordItemsSelectorPage_NoItemsSelectedText"), "OK");
			return;
		}
		bool show = false;
		if (SharedSettings.Current.AdsProductPurchased)
		{
			show = true;
		}
		else if (num <= 2)
		{
			show = true;
		}
		else
		{
			string format = Translate.GetString("DataRecordItemsSelectorPage_FreeLimit2");
			format = string.Format(format, num.ToString());
			await DisplayAlert("Car Scanner Pro", format, "OK");
		}
		if (show)
		{
			btnOK.IsEnabled = false;
			string multiChart = Translate.GetString("DataRecordItemsSelectorPage_ShowRecordOneChart");
			string separateChart = Translate.GetString("DataRecordItemsSelectorPage_ShowRecordMultiCharts");
			string map1 = Translate.GetString("DataRecordItemsSelectorPage_MapWithChart");
			List<string> list = new List<string>(3);
			int num2 = Enumerable.Count(Container.Records, (DataRecord dataRecord) => dataRecord.IsSelected);
			switch (num2)
			{
			case 1:
				list.Add(multiChart);
				break;
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
				list.Add(multiChart);
				list.Add(separateChart);
				break;
			default:
				list.Add(separateChart);
				break;
			}
			if (Container.HasGeolocationData && num2 < 21)
			{
				list.Add(map1);
			}
			string text = ((list.Count <= 1) ? list[0] : (await this.DisplayActionSheetCustom(list.ToArray())));
			if (text == separateChart)
			{
				await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecorderSeparateChartsPage, Container);
			}
			else if (text == multiChart)
			{
				await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecorderMultiChartPage, Container);
			}
			else if (text == map1)
			{
				await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecorderMapWithChartPage, Container);
			}
			btnOK.IsEnabled = true;
		}
	}

	private async void btnDTC_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnDTC_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 360);
		await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecorderDTCViewerPage, Container);
	}

	private async void btnSpeedTest_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnSpeedTest_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DataRecorder\\DataRecordItemsSelectorPage.xaml.cs", 367);
		await AppNavigation.GoToAsync(AppRoutes.DataRecorder.DataRecorderSpeedTestViewerPage, Container);
	}

	private void page_SizeChanged(object sender, EventArgs e)
	{
		if (pageLoadFinished)
		{
			_rotateTimer?.Stop();
			_rotateTimer?.Start();
		}
	}

	private void _rotateTimer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		if (!pageLoadFinished || App.GetCurrentPage() != this || Width < 0.0 || Height < 0.0 || !double.IsFinite(Width) || !double.IsFinite(Height))
		{
			return;
		}
		MainThreadHelper.InvokeOnMainThread(() =>
		{
			try
			{
				if (Width > Height)
				{
					SetHorizontalLayout();
				}
				else
				{
					SetVerticalLayout();
				}
				cv.InvalidateMeasure();
				foreach (Grid item in cv.GetVisualTreeDescendants().OfType<Grid>())
				{
					item.InvalidateMeasure();
				}
			}
			catch (Exception)
			{
			}
		});
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("page")]
	[MemberNotNull("rootGrid")]
	[MemberNotNull("searchBar")]
	[MemberNotNull("cv")]
	[MemberNotNull("btnDTC")]
	[MemberNotNull("btnSpeedTest")]
	[MemberNotNull("activityFrame")]
	[MemberNotNull("btnOK")]
	private void InitializeComponent()
	{
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		ReferenceExtension referenceExtension = new ReferenceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		CustomEntry customEntry = new CustomEntry();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		BindingExtension bindingExtension = new BindingExtension();
		DataTemplate dataTemplate = new DataTemplate();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		TranslateExtension translateExtension = new TranslateExtension();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		SettingsButton settingsButton = new SettingsButton();
		TranslateExtension translateExtension2 = new TranslateExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		SettingsButton settingsButton2 = new SettingsButton();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		CollectionView collectionView = new CollectionView();
		ActivityFrame activityFrame = new ActivityFrame();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		SettingsButton settingsButton3 = new SettingsButton();
		Grid grid = new Grid();
		DataRecordItemsSelectorPage dataRecordItemsSelectorPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(dataRecordItemsSelectorPage = this) ?? new NameScope());
		NameScope.SetNameScope(dataRecordItemsSelectorPage, nameScope);
		((INameScope)nameScope).RegisterName("page", (object)dataRecordItemsSelectorPage);
		if (dataRecordItemsSelectorPage.StyleId == null)
		{
			dataRecordItemsSelectorPage.StyleId = "page";
		}
		grid.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rootGrid", (object)grid);
		if (grid.StyleId == null)
		{
			grid.StyleId = "rootGrid";
		}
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
		verticalStackLayout.transientNamescope = nameScope;
		settingsButton.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnDTC", (object)settingsButton);
		if (settingsButton.StyleId == null)
		{
			settingsButton.StyleId = "btnDTC";
		}
		settingsButton2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnSpeedTest", (object)settingsButton2);
		if (settingsButton2.StyleId == null)
		{
			settingsButton2.StyleId = "btnSpeedTest";
		}
		activityFrame.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("activityFrame", (object)activityFrame);
		if (activityFrame.StyleId == null)
		{
			activityFrame.StyleId = "activityFrame";
		}
		settingsButton3.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnOK", (object)settingsButton3);
		if (settingsButton3.StyleId == null)
		{
			settingsButton3.StyleId = "btnOK";
		}
		page = dataRecordItemsSelectorPage;
		rootGrid = grid;
		searchBar = customEntry;
		cv = collectionView;
		btnDTC = settingsButton;
		btnSpeedTest = settingsButton2;
		this.activityFrame = activityFrame;
		btnOK = settingsButton3;
		staticResourceExtension.Key = "VerticalPagePadding";
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension
		{
			Key = "VerticalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = dataRecordItemsSelectorPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle, obj = new SimpleValueTargetProvider(array, Page.PaddingProperty, new NameScope[2] { nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(9, 5)));
		object obj2 = staticResourceExtension9.ProvideValue(xamlServiceProvider);
		dataRecordItemsSelectorPage.SetValue(Page.PaddingProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		dataRecordItemsSelectorPage.Appearing += dataRecordItemsSelectorPage.page_Appearing;
		referenceExtension.Name = "page";
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 1];
		array2[0] = dataRecordItemsSelectorPage;
		object obj3;
		xamlServiceProvider2.Add(typeFromHandle2, obj3 = new SimpleValueTargetProvider(array2, BindableObject.BindingContextProperty, new NameScope[2] { nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj3);
		object obj4 = ((IMarkupExtension)referenceExtension).ProvideValue((IServiceProvider)xamlServiceProvider2);
		dataRecordItemsSelectorPage.SetValue(BindableObject.BindingContextProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? obj4 : obj4);
		dataRecordItemsSelectorPage.SizeChanged += dataRecordItemsSelectorPage.page_SizeChanged;
		grid.SetValue(Grid.ColumnSpacingProperty, 5.0);
		grid.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		grid.SetValue(Grid.RowSpacingProperty, 5.0);
		customEntry.SetValue(Grid.RowProperty, 0);
		customEntry.SetValue(View.MarginProperty, new Thickness(0.0, 0.0));
		staticResourceExtension2.Key = "SearchBarCustomEntryStyle";
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension
		{
			Key = "SearchBarCustomEntryStyle"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 3];
		array3[0] = customEntry;
		array3[1] = grid;
		array3[2] = dataRecordItemsSelectorPage;
		object obj5;
		xamlServiceProvider3.Add(typeFromHandle3, obj5 = new SimpleValueTargetProvider(array3, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(23, 13)));
		object obj6 = staticResourceExtension10.ProvideValue(xamlServiceProvider3);
		customEntry.SetValue(VisualElement.StyleProperty, (obj6 == null || !typeof(BindingBase).IsAssignableFrom(obj6.GetType())) ? obj6 : obj6);
		customEntry.TextChanged += dataRecordItemsSelectorPage.searchBar_TextChanged;
		grid.Children.Add(customEntry);
		collectionView.SetValue(Grid.RowProperty, 1);
		staticResourceExtension3.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 3];
		array4[0] = collectionView;
		array4[1] = grid;
		array4[2] = dataRecordItemsSelectorPage;
		object obj7;
		xamlServiceProvider4.Add(typeFromHandle4, obj7 = new SimpleValueTargetProvider(array4, View.MarginProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider4.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider4.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(31, 13)));
		object obj8 = staticResourceExtension11.ProvideValue(xamlServiceProvider4);
		collectionView.SetValue(View.MarginProperty, (obj8 == null || !typeof(BindingBase).IsAssignableFrom(obj8.GetType())) ? ((object)(Thickness)obj8) : obj8);
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureAllItems);
		bindingExtension.Path = "FilteredPidList";
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xamlServiceProvider5.Add(typeFromHandle5, new XamlTypeResolver(xmlNamespaceResolver, typeof(DataRecordItemsSelectorPage).Assembly));
		BindingBase binding = ((IMarkupExtension<BindingBase>)bindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider5);
		collectionView.SetBinding(ItemsView.ItemsSourceProperty, binding);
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
		NameScope _scope38 = nameScope;
		NameScope _scope39 = nameScope;
		NameScope _scope40 = nameScope;
		NameScope _scope41 = nameScope;
		NameScope _scope42 = nameScope;
		NameScope _scope43 = nameScope;
		NameScope _scope44 = nameScope;
		NameScope _scope45 = nameScope;
		NameScope _scope46 = nameScope;
		NameScope _scope47 = nameScope;
		NameScope _scope48 = nameScope;
		NameScope _scope49 = nameScope;
		NameScope _scope50 = nameScope;
		NameScope _scope51 = nameScope;
		NameScope _scope52 = nameScope;
		NameScope _scope53 = nameScope;
		NameScope _scope54 = nameScope;
		NameScope _scope55 = nameScope;
		NameScope _scope56 = nameScope;
		NameScope _scope57 = nameScope;
		NameScope _scope58 = nameScope;
		NameScope _scope59 = nameScope;
		NameScope _scope60 = nameScope;
		NameScope _scope61 = nameScope;
		NameScope _scope62 = nameScope;
		NameScope _scope63 = nameScope;
		NameScope _scope64 = nameScope;
		NameScope _scope65 = nameScope;
		NameScope _scope66 = nameScope;
		NameScope _scope67 = nameScope;
		NameScope _scope68 = nameScope;
		NameScope _scope69 = nameScope;
		object[] array5 = new object[0 + 4];
		array5[0] = dataTemplate;
		array5[1] = collectionView;
		array5[2] = grid;
		array5[3] = dataRecordItemsSelectorPage;
		object[] parentValues = array5;
		DataRecordItemsSelectorPage root = dataRecordItemsSelectorPage;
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
			NameScope nameScope40 = _scope38;
			NameScope nameScope41 = _scope39;
			NameScope nameScope42 = _scope40;
			NameScope nameScope43 = _scope41;
			NameScope nameScope44 = _scope42;
			NameScope nameScope45 = _scope43;
			NameScope nameScope46 = _scope44;
			NameScope nameScope47 = _scope45;
			NameScope nameScope48 = _scope46;
			NameScope nameScope49 = _scope47;
			NameScope nameScope50 = _scope48;
			NameScope nameScope51 = _scope49;
			NameScope nameScope52 = _scope50;
			NameScope nameScope53 = _scope51;
			NameScope nameScope54 = _scope52;
			NameScope nameScope55 = _scope53;
			NameScope nameScope56 = _scope54;
			NameScope nameScope57 = _scope55;
			NameScope nameScope58 = _scope56;
			NameScope nameScope59 = _scope57;
			NameScope nameScope60 = _scope58;
			NameScope nameScope61 = _scope59;
			NameScope nameScope62 = _scope60;
			NameScope nameScope63 = _scope61;
			NameScope nameScope64 = _scope62;
			NameScope nameScope65 = _scope63;
			NameScope nameScope66 = _scope64;
			NameScope nameScope67 = _scope65;
			NameScope nameScope68 = _scope66;
			NameScope nameScope69 = _scope67;
			NameScope nameScope70 = _scope68;
			NameScope nameScope71 = _scope69;
			TapGestureRecognizer tapGestureRecognizer = new TapGestureRecognizer();
			BindingExtension bindingExtension2 = new BindingExtension();
			CheckBox checkBox = new CheckBox();
			BindingExtension bindingExtension3 = new BindingExtension();
			Label label = new Label();
			StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
			StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
			AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
			Grid grid2 = new Grid();
			Grid grid3 = new Grid();
			NameScope nameScope72 = new NameScope();
			NameScope.SetNameScope(grid3, nameScope72);
			tapGestureRecognizer.transientNamescope = nameScope72;
			checkBox.transientNamescope = nameScope72;
			label.transientNamescope = nameScope72;
			grid2.transientNamescope = nameScope72;
			grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
			grid3.SetValue(Grid.ColumnSpacingProperty, 5.0);
			grid3.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Auto)));
			grid3.SetValue(Grid.RowSpacingProperty, 2.0);
			tapGestureRecognizer.Tapped += root.item_Tapped;
			grid3.GestureRecognizers.Add(tapGestureRecognizer);
			checkBox.SetValue(Grid.RowProperty, 0);
			checkBox.SetValue(Grid.ColumnProperty, 0);
			checkBox.SetValue(VisualElement.InputTransparentProperty, true);
			bindingExtension2.Mode = BindingMode.OneWay;
			bindingExtension2.Path = "IsSelected";
			XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
			Type? typeFromHandle11 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
			xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider11.Add(typeFromHandle11, new XamlTypeResolver(xmlNamespaceResolver2, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_27).Assembly));
			BindingBase binding4 = ((IMarkupExtension<BindingBase>)bindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider11);
			checkBox.SetBinding(CheckBox.IsCheckedProperty, binding4);
			grid3.Children.Add(checkBox);
			label.SetValue(Grid.RowProperty, 0);
			label.SetValue(Grid.ColumnProperty, 1);
			bindingExtension3.Path = "Name";
			XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
			Type? typeFromHandle12 = typeof(IXamlTypeResolver);
			XmlNamespaceResolver xmlNamespaceResolver3 = new XmlNamespaceResolver();
			xmlNamespaceResolver3.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
			xmlNamespaceResolver3.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
			xmlNamespaceResolver3.Add("controls", "clr-namespace:CarScannerMaui.Controls");
			xmlNamespaceResolver3.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
			xamlServiceProvider12.Add(typeFromHandle12, new XamlTypeResolver(xmlNamespaceResolver3, typeof(_003CInitializeComponent_003E_anonXamlCDataTemplate_27).Assembly));
			BindingBase binding5 = ((IMarkupExtension<BindingBase>)bindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider12);
			label.SetBinding(Label.TextProperty, binding5);
			label.SetValue(View.VerticalOptionsProperty, LayoutOptions.Center);
			grid3.Children.Add(label);
			grid2.SetValue(Grid.RowProperty, 1);
			grid2.SetValue(Grid.ColumnProperty, 0);
			grid2.SetValue(Grid.ColumnSpanProperty, 2);
			grid2.SetValue(View.MarginProperty, new Thickness(5.0));
			staticResourceExtension17.Key = "DarkDivider";
			StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension
			{
				Key = "DarkDivider"
			};
			XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
			Type? typeFromHandle13 = typeof(IProvideValueTarget);
			int length;
			object[] array11 = new object[(length = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array11, 3, length);
			array11[0] = appThemeBindingExtension;
			array11[1] = grid2;
			array11[2] = grid3;
			object obj19;
			xamlServiceProvider13.Add(typeFromHandle13, obj19 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope72, nameScope72, nameScope72, nameScope72, nameScope31, nameScope23, nameScope11, nameScope2 }, root));
			xamlServiceProvider13.Add(typeof(IReferenceProvider), obj19);
			xamlServiceProvider13.Add(typeof(IRootObjectProvider), obj19);
			xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			object dark = staticResourceExtension19.ProvideValue(xamlServiceProvider13);
			appThemeBindingExtension.Dark = dark;
			staticResourceExtension18.Key = "LightDivider";
			StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension
			{
				Key = "LightDivider"
			};
			XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
			Type? typeFromHandle14 = typeof(IProvideValueTarget);
			int length2;
			object[] array12 = new object[(length2 = parentValues.Length) + 3];
			Array.Copy(parentValues, 0, array12, 3, length2);
			array12[0] = appThemeBindingExtension;
			array12[1] = grid2;
			array12[2] = grid3;
			object obj20;
			xamlServiceProvider14.Add(typeFromHandle14, obj20 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope72, nameScope72, nameScope72, nameScope72, nameScope31, nameScope23, nameScope11, nameScope2 }, root));
			xamlServiceProvider14.Add(typeof(IReferenceProvider), obj20);
			xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj20);
			xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			object light = staticResourceExtension20.ProvideValue(xamlServiceProvider14);
			appThemeBindingExtension.Light = light;
			XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
			xamlServiceProvider15.Add(typeof(IProvideValueTarget), new ValueTargetProvider(grid2, VisualElement.BackgroundColorProperty));
			xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(59, 29)));
			BindingBase binding6 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider15);
			grid2.SetBinding(VisualElement.BackgroundColorProperty, binding6);
			grid2.SetValue(VisualElement.HeightRequestProperty, 2.0);
			grid3.Children.Add(grid2);
			return grid3;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate);
		staticResourceExtension4.Key = "SettingsVerticalLayout";
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension
		{
			Key = "SettingsVerticalLayout"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = verticalStackLayout;
		array6[1] = collectionView;
		array6[2] = grid;
		array6[3] = dataRecordItemsSelectorPage;
		object obj9;
		xamlServiceProvider6.Add(typeFromHandle6, obj9 = new SimpleValueTargetProvider(array6, VisualElement.StyleProperty, new NameScope[5] { nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(66, 38)));
		object obj10 = staticResourceExtension12.ProvideValue(xamlServiceProvider6);
		verticalStackLayout.SetValue(VisualElement.StyleProperty, (obj10 == null || !typeof(BindingBase).IsAssignableFrom(obj10.GetType())) ? obj10 : obj10);
		translateExtension.Text = "main_btnDtcErrors";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		settingsButton.SetBinding(SettingsItemBase.TitleProperty, binding2);
		settingsButton.SetValue(SettingsItemBase.IconHeightProperty, 24.0);
		settingsButton.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("main_dtc.png"));
		settingsButton.SetValue(SettingsItemBase.IconWidthProperty, 24.0);
		settingsButton.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension5.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 5];
		array7[0] = settingsButton;
		array7[1] = verticalStackLayout;
		array7[2] = collectionView;
		array7[3] = grid;
		array7[4] = dataRecordItemsSelectorPage;
		object obj11;
		xamlServiceProvider7.Add(typeFromHandle7, obj11 = new SimpleValueTargetProvider(array7, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider7.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider7.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 25)));
		object obj12 = staticResourceExtension13.ProvideValue(xamlServiceProvider7);
		settingsButton.SetValue(VisualElement.StyleProperty, (obj12 == null || !typeof(BindingBase).IsAssignableFrom(obj12.GetType())) ? obj12 : obj12);
		settingsButton.Tapped += dataRecordItemsSelectorPage.btnDTC_Clicked;
		verticalStackLayout.Children.Add(settingsButton);
		translateExtension2.Text = "main_btnSpeedTest";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		settingsButton2.SetBinding(SettingsItemBase.TitleProperty, binding3);
		settingsButton2.SetValue(SettingsItemBase.IconHeightProperty, 24.0);
		settingsButton2.SetValue(SettingsItemBase.IconSourceProperty, ImageSource.FromFile("main_race.png"));
		settingsButton2.SetValue(SettingsItemBase.IconWidthProperty, 24.0);
		settingsButton2.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension6.Key = "ApplySettingsButton";
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension
		{
			Key = "ApplySettingsButton"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 5];
		array8[0] = settingsButton2;
		array8[1] = verticalStackLayout;
		array8[2] = collectionView;
		array8[3] = grid;
		array8[4] = dataRecordItemsSelectorPage;
		object obj13;
		xamlServiceProvider8.Add(typeFromHandle8, obj13 = new SimpleValueTargetProvider(array8, VisualElement.StyleProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 25)));
		object obj14 = staticResourceExtension14.ProvideValue(xamlServiceProvider8);
		settingsButton2.SetValue(VisualElement.StyleProperty, (obj14 == null || !typeof(BindingBase).IsAssignableFrom(obj14.GetType())) ? obj14 : obj14);
		settingsButton2.Tapped += dataRecordItemsSelectorPage.btnSpeedTest_Clicked;
		verticalStackLayout.Children.Add(settingsButton2);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout);
		grid.Children.Add(collectionView);
		activityFrame.SetValue(Grid.RowProperty, 1);
		activityFrame.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("false"));
		activityFrame.SetValue(View.VerticalOptionsProperty, LayoutOptions.Start);
		grid.Children.Add(activityFrame);
		settingsButton3.SetValue(SettingsItemBase.TitleProperty, "OK");
		settingsButton3.SetValue(Grid.RowProperty, 2);
		staticResourceExtension7.Key = "HorizontalPagePadding";
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension
		{
			Key = "HorizontalPagePadding"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 3];
		array9[0] = settingsButton3;
		array9[1] = grid;
		array9[2] = dataRecordItemsSelectorPage;
		object obj15;
		xamlServiceProvider9.Add(typeFromHandle9, obj15 = new SimpleValueTargetProvider(array9, Microsoft.Maui.Controls.Layout.PaddingProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(100, 13)));
		object obj16 = staticResourceExtension15.ProvideValue(xamlServiceProvider9);
		settingsButton3.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, (obj16 == null || !typeof(BindingBase).IsAssignableFrom(obj16.GetType())) ? ((object)(Thickness)obj16) : obj16);
		settingsButton3.SetValue(VisualElement.IsVisibleProperty, new VisibilityConverter().ConvertFromInvariantString("False"));
		staticResourceExtension8.Key = "ConnectSettingsButton";
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension
		{
			Key = "ConnectSettingsButton"
		};
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = settingsButton3;
		array10[1] = grid;
		array10[2] = dataRecordItemsSelectorPage;
		object obj17;
		xamlServiceProvider10.Add(typeFromHandle10, obj17 = new SimpleValueTargetProvider(array10, VisualElement.StyleProperty, new NameScope[4] { nameScope, nameScope, nameScope, nameScope }, dataRecordItemsSelectorPage));
		xamlServiceProvider10.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider10.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(102, 13)));
		object obj18 = staticResourceExtension16.ProvideValue(xamlServiceProvider10);
		settingsButton3.SetValue(VisualElement.StyleProperty, (obj18 == null || !typeof(BindingBase).IsAssignableFrom(obj18.GetType())) ? obj18 : obj18);
		settingsButton3.Tapped += dataRecordItemsSelectorPage.btnOK_Clicked;
		grid.Children.Add(settingsButton3);
		dataRecordItemsSelectorPage.SetValue(ContentPage.ContentProperty, grid);
	}
}
