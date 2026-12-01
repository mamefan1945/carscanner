using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Timers;
using CarScannerMaui.Common;
using CarScannerMaui.Common.XAMLConverters;
using CarScannerMaui.Controls;
using CarScannerMaui.DriveCyclesV2.Models;
using CarScannerMaui.Navigation;
using CarScannerMaui.OBD2;
using CarScannerMaui.OBD2.PIDS;
using CarScannerMaui.OBD2.PIDS.CalculatedPIDs.FuelConsumption;
using CarScannerMaui.OBD2.RequestProducers;
using CarScannerMaui.Settings;
using CarScannerMaui.ViewModels;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Extensions;
using LocalizationResourceManager.Maui;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Charts;

namespace CarScannerMaui.DriveCyclesV2;

[XamlFilePath("DriveCyclesV2\\TripsPage.xaml")]
public class TripsPage : ContentPagePlus
{
	private volatile bool wasLoaded;

	private volatile bool startedLoading;

	private volatile bool _resettingStatistics;

	private Timer _updateTimer = new Timer();

	private ToolbarItem btnReset;

	private ToolbarItem btnSettings;

	private ToolbarItem btnExport;

	private bool popupOpened;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private CollectionView cv;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private VerticalStackLayout headerRootStack;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Button btnPeriod;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Picker chartPicker;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label leftTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Label rightTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SfCartesianChart DailyChart;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis LeftAxis;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private NumericalAxis RightAxis;

	internal TripsPageViewModel Model { get; private set; }

	public TripsPage()
	{
		LifecycleLogger.LogFire(".ctor", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 25);
		Content = new ActivityIndicator
		{
			IsRunning = true,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		Title = Translate.GetString("main_btnStatistics");
	}

	protected override void OnNavigatedTo(NavigatedToEventArgs args)
	{
		if (!wasLoaded)
		{
			LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 43);
			if (!startedLoading)
			{
				startedLoading = true;
				LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 48);
				InitializeComponent();
				Model = new TripsPageViewModel();
				Model.ChartModeChanged += TripsPageViewModel_ChartModeChanged;
				BindingContext = Model;
				switch (SharedSettings.Current.TripsPageLastPeriod)
				{
				case TripsPagePeriods.Last30Days:
					Model.Last30DaysCommand?.Execute(null);
					break;
				case TripsPagePeriods.Last7Days:
					Model.Last7DaysCommand?.Execute(null);
					break;
				case TripsPagePeriods.Last180Days:
					Model.Last180DaysCommand?.Execute(null);
					break;
				case TripsPagePeriods.Last90Days:
					Model.Last90DaysCommand?.Execute(null);
					break;
				case TripsPagePeriods.Last365Days:
					Model.Last365DaysCommand?.Execute(null);
					break;
				case TripsPagePeriods.AllTime:
					Model.AllTimeCommand?.Execute(null);
					break;
				case TripsPagePeriods.ThisMonths:
					Model.ThisMonthCommand?.Execute(null);
					break;
				case TripsPagePeriods.ThisWeek:
					Model.ThisWeekCommand?.Execute(null);
					break;
				case TripsPagePeriods.ThisYear:
					Model.ThisYearCommand?.Execute(null);
					break;
				case TripsPagePeriods.Today:
					Model.TodayCommand?.Execute(null);
					break;
				case TripsPagePeriods.Yesterday:
					Model.YesterdayCommand?.Execute(null);
					break;
				}
				_ = BindingContext is TripsPageViewModel;
				btnReset = new ToolbarItem("", "toolbar_recycle.png", btnReset_Tapped);
				btnSettings = new ToolbarItem("", "toolbar_settings.png", async () =>
				{
					LifecycleLogger.LogFire("OnNavigatedTo", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 100);
					try
					{
						await AppNavigation.GoToAsync(AppRoutes.Settings.SettingsFuelRate);
					}
					catch (Exception)
					{
					}
				});
				btnExport = new ToolbarItem("", "toolbar_export.png", async () =>
				{
					try
					{
						string contents = DriveCycleCsvExporter.ExportDriveCycles(Model.FilteredRawDriveCycles.ToList());
						string periodText = Model.PeriodText;
						periodText = periodText.Replace("/", "-").Replace(":", "_");
						string cacheFilePath = FileSystemHelper.GetCacheFilePath("driveCycles_" + periodText + ".csv");
						if (File.Exists(cacheFilePath))
						{
							File.Delete(cacheFilePath);
						}
						File.WriteAllText(cacheFilePath, contents);
						await Share.RequestAsync(new ShareFileRequest(new ShareFile(cacheFilePath, "text/csv; charset=utf-8"))
						{
							Title = Model.PeriodText,
							PresentationSourceBounds = ((DeviceInfo.Platform == DevicePlatform.iOS && DeviceInfo.Idiom == DeviceIdiom.Tablet) ? new Rect(0.0, 20.0, 0.0, 0.0) : Rect.Zero)
						});
					}
					catch (Exception ex)
					{
						await DisplayAlert(Translate.GetString("common_Error"), ex.Message, "OK");
					}
				});
				ToolbarItems.Add(btnExport);
				ToolbarItems.Add(btnReset);
				ToolbarItems.Add(btnSettings);
				if (_updateTimer != null)
				{
					_updateTimer.Elapsed += _timer_Elapsed;
					_updateTimer.Interval = 10000.0;
					_updateTimer.AutoReset = true;
				}
				Loaded += TripsPage_Loaded;
				wasLoaded = true;
			}
		}
		base.OnNavigatedTo(args);
	}

	protected override void OnSizeAllocated(double width, double height)
	{
		LifecycleLogger.LogFire("OnSizeAllocated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 159);
		base.OnSizeAllocated(width, height);
		if (!wasLoaded)
		{
			return;
		}
		LifecycleLogger.LogFire("OnSizeAllocated", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 163);
		headerRootStack.InvalidateMeasure();
		headerRootStack.Layout(new Rect(0.0, 0.0, width, height));
		cv.InvalidateMeasure();
		foreach (Border item in cv.GetVisualTreeDescendants().OfType<Border>())
		{
			item.InvalidateMeasure();
		}
	}

	private void _timer_Elapsed(object? sender, ElapsedEventArgs e)
	{
		if (_resettingStatistics)
		{
			return;
		}
		try
		{
			if (App.GetCurrentPage() == this)
			{
				if (App.OBDReader.CurrentStatus == OBDDataReaderStatus.Disconnected)
				{
					return;
				}
				MainThreadHelper.InvokeOnMainThread(() =>
				{
					if (!_resettingStatistics)
					{
						DriveCycleRecorderV2.Instance.SaveCurrentSync();
						Model?.UpdateFilter();
					}
				});
			}
			else
			{
				_updateTimer.Stop();
			}
		}
		catch (Exception)
		{
			_updateTimer.Stop();
		}
	}

	private void TripsPage_Loaded(object? sender, EventArgs e)
	{
		_updateTimer.Start();
		MainAppRequestProducer.Delegate = AddRequestsDelegate;
		OBDRequestProducerStatic.UpdateOBDReaderRequests();
	}

	protected override bool OnBackButtonPressed()
	{
		LifecycleLogger.LogFire("OnBackButtonPressed", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 226);
		try
		{
			_updateTimer?.Stop();
		}
		catch
		{
		}
		MainAppRequestProducer.Delegate = null;
		return base.OnBackButtonPressed();
	}

	private async void btnReset_Tapped()
	{
		LifecycleLogger.LogFire("btnReset_Tapped", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 238);
		if (!(await DisplayAlert(Translate.GetString("TripsPage_RemoveTitle"), "", "OK", Translate.GetString("common_Cancel"))))
		{
			return;
		}
		bool timerWasRunning = _updateTimer?.Enabled ?? false;
		_resettingStatistics = true;
		_updateTimer?.Stop();
		try
		{
			await DriveCycleRepository.Instance.DeleteCurrentCarTripsAsync();
			DriveCycleRecorderV2.Instance?.Reset();
			if (BindingContext is TripsPageViewModel tripsPageViewModel)
			{
				tripsPageViewModel.UpdateFilter();
			}
			App.OBDReader?.CurrentCarData?.InitializeCalculatedPIDs();
		}
		catch (Exception)
		{
		}
		finally
		{
			_resettingStatistics = false;
			if (timerWasRunning)
			{
				_updateTimer?.Start();
			}
		}
	}

	private void AddRequestsDelegate(List<OBDRequest> requests)
	{
		PID pID = LiveDataPIDModel.PIDCollection.FirstOrDefault((PID pID2) => pID2 is PID_AVGFuelConsumption);
		if (pID != null)
		{
			LiveDataPIDModel.GetRequests(pID, requests);
		}
	}

	private void CategoryAxis_LabelCreated(object sender, ChartAxisLabelEventArgs e)
	{
	}

	private void NumericalAxis_LabelCreated(object sender, ChartAxisLabelEventArgs e)
	{
	}

	private void TripsPageViewModel_ChartModeChanged(object sender, TripsPageChartModes e)
	{
		DataTemplate trackballLabelTemplate = (DataTemplate)Resources["trackballLabelTemplate"];
		foreach (ChartSeries item52 in DailyChart.Series)
		{
			item52.IsVisible = false;
			item52.IsVisibleOnLegend = false;
		}
		switch (e)
		{
		case TripsPageChartModes.Distance:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item48 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "DistanceTotal",
				Label = Translate.GetString("TripsPage_Distance"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				EmptyPointMode = EmptyPointMode.None
			};
			DailyChart.Series.Add(item48);
			bool flag19 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.DistanceICE_mm > 0);
			bool flag20 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.DistanceEV_mm > 0);
			bool flag21 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.DistanceCombined_mm > 0);
			int num = 0;
			if (flag19)
			{
				num++;
			}
			if (flag20)
			{
				num++;
			}
			if (flag21)
			{
				num++;
			}
			if (num > 1)
			{
				if (flag19)
				{
					LineSeries item49 = new LineSeries
					{
						XBindingPath = "StartedLocal",
						YBindingPath = "DistanceICE",
						Label = Translate.GetString("TripsPage_DistanceICE"),
						ItemsSource = Model.FilteredDayDriveCycles,
						Fill = Colors.Red,
						IsVisible = true,
						IsVisibleOnLegend = true,
						ShowMarkers = true,
						StrokeWidth = 2.0,
						TrackballLabelTemplate = trackballLabelTemplate
					};
					DailyChart.Series.Add(item49);
				}
				if (flag20)
				{
					LineSeries item50 = new LineSeries
					{
						XBindingPath = "StartedLocal",
						YBindingPath = "DistanceEV",
						Label = Translate.GetString("TripsPage_DistanceEV"),
						ItemsSource = Model.FilteredDayDriveCycles,
						Fill = Colors.Green,
						IsVisible = true,
						IsVisibleOnLegend = true,
						ShowMarkers = true,
						StrokeWidth = 2.0,
						TrackballLabelTemplate = trackballLabelTemplate
					};
					DailyChart.Series.Add(item50);
				}
				if (flag21)
				{
					LineSeries item51 = new LineSeries
					{
						XBindingPath = "StartedLocal",
						YBindingPath = "DistanceCombined",
						Label = Translate.GetString("TripsPage_DistanceHybrid"),
						ItemsSource = Model.FilteredDayDriveCycles,
						Fill = Colors.Orange,
						IsVisible = true,
						IsVisibleOnLegend = true,
						ShowMarkers = true,
						StrokeWidth = 2.0,
						TrackballLabelTemplate = trackballLabelTemplate
					};
					DailyChart.Series.Add(item51);
				}
			}
			break;
		}
		case TripsPageChartModes.Consumption:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			bool flag7 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.AvgFuelConsumption > 0.0);
			bool flag8 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.AvgEnergyConsumption > 0.0);
			if (flag7 && !flag8)
			{
				ColumnSeries item15 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgFuelConsumption",
					Label = Translate.GetString("TripsPage_Consumption"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item15);
			}
			else if (!flag7 && flag8)
			{
				ColumnSeries item16 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgEnergyConsumption",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item16);
			}
			else if (flag7 & flag8)
			{
				RightAxis.IsVisible = true;
				rightTitle.Text = Model.AvgEnergyConsumptionUnit;
				leftTitle.Text = Model.AvgFuelConsumptionUnit;
				rightTitle.IsVisible = true;
				leftTitle.IsVisible = true;
				ColumnSeries item17 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgFuelConsumption",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = LeftAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item17);
				LineSeries item18 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgEnergyConsumption",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					ShowMarkers = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item18);
			}
			break;
		}
		case TripsPageChartModes.Fuel_EV_Used:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			bool flag3 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag4 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag3 && !flag4)
			{
				ColumnSeries item6 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "FuelUsed",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item6);
			}
			else if (!flag3 && flag4)
			{
				ColumnSeries item7 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "EnergyUsed_kWh",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item7);
			}
			else if (flag3 & flag4)
			{
				RightAxis.IsVisible = true;
				leftTitle.Text = Model.FuelUsedUnit;
				rightTitle.Text = Model.FuelUsedUnit;
				rightTitle.IsVisible = true;
				leftTitle.IsVisible = true;
				ColumnSeries item8 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "FuelUsed",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = LeftAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item8);
				LineSeries item9 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "EnergyUsed_kWh",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					ShowMarkers = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item9);
			}
			break;
		}
		case TripsPageChartModes.Costs:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			bool flag5 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag6 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag5 && !flag6)
			{
				ColumnSeries item10 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayFuelCosts",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item10);
			}
			else if (!flag5 && flag6)
			{
				ColumnSeries item11 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayEnergyCosts",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item11);
			}
			else if (flag5 & flag6)
			{
				ColumnSeries item12 = new ColumnSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayTotalCosts",
					Label = Translate.GetString("TripsPage_CostsFE"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Blue,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = LeftAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item12);
				LineSeries item13 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayFuelCosts",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = LeftAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item13);
				LineSeries item14 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayEnergyCosts",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					ShowMarkers = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item14);
			}
			break;
		}
		case TripsPageChartModes.Distance_Costs:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item42 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "DistanceTotal",
				Label = Translate.GetString("TripsPage_Distance"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				YAxisName = LeftAxis.Name
			};
			DailyChart.Series.Add(item42);
			bool flag17 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag18 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag17 && !flag18)
			{
				LineSeries item43 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayFuelCosts",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item43);
			}
			else if (!flag17 && flag18)
			{
				LineSeries item44 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayEnergyCosts",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item44);
			}
			else if (flag17 && flag18)
			{
				LineSeries item45 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayTotalCosts",
					Label = Translate.GetString("TripsPage_CostsFE"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Orange,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item45);
				LineSeries item46 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayFuelCosts",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item46);
				LineSeries item47 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayEnergyCosts",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item47);
			}
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.DistanceUnit;
			rightTitle.Text = SharedSettings.Current.Currency;
			rightTitle.IsVisible = true;
			leftTitle.IsVisible = true;
			break;
		}
		case TripsPageChartModes.Distance_FuelEnergy:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item30 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "FuelUsed",
				Label = Translate.GetString("TripsPage_Distance"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Orange,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate
			};
			DailyChart.Series.Add(item30);
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.DistanceUnit;
			rightTitle.Text = "";
			rightTitle.IsVisible = false;
			bool flag13 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag14 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag13 && !flag14)
			{
				LineSeries item31 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "FuelUsed",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item31);
				rightTitle.Text = Model.FuelUsedUnit;
				rightTitle.IsVisible = true;
			}
			else if (!flag13 && flag14)
			{
				LineSeries item32 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "EnergyUsed_kWh",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item32);
				rightTitle.Text = Model.EnergyUsedUnit;
				rightTitle.IsVisible = true;
			}
			else if (flag13 & flag14)
			{
				LineSeries item33 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "FuelUsed",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item33);
				LineSeries item34 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "EnergyUsed_kWh",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item34);
			}
			leftTitle.IsVisible = true;
			break;
		}
		case TripsPageChartModes.Distance_AvgSpeed:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item35 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "DistanceTotal",
				Label = Translate.GetString("TripsPage_Distance"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				YAxisName = LeftAxis.Name
			};
			DailyChart.Series.Add(item35);
			LineSeries item36 = new LineSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "AvgDrivingSpeed",
				Label = Translate.GetString("TripsPage_AvgSpeed"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Red,
				IsVisible = true,
				IsVisibleOnLegend = true,
				YAxisName = RightAxis.Name,
				TrackballLabelTemplate = trackballLabelTemplate
			};
			DailyChart.Series.Add(item36);
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.DistanceUnit;
			rightTitle.Text = Model.AvgSpeedUnit;
			rightTitle.IsVisible = true;
			leftTitle.IsVisible = true;
			break;
		}
		case TripsPageChartModes.Distance_AvgConsumption:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item37 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "DistanceTotal",
				Label = Translate.GetString("TripsPage_Distance"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				YAxisName = LeftAxis.Name
			};
			DailyChart.Series.Add(item37);
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.DistanceUnit;
			leftTitle.IsVisible = true;
			bool flag15 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag16 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag15 && !flag16)
			{
				LineSeries item38 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgFuelConsumption",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item38);
				rightTitle.Text = Model.AvgFuelConsumptionUnit;
				rightTitle.IsVisible = true;
			}
			else if (!flag15 && flag16)
			{
				LineSeries item39 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgEnergyConsumption",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item39);
				rightTitle.Text = Model.AvgEnergyConsumptionUnit;
				rightTitle.IsVisible = true;
			}
			else if (flag15 & flag16)
			{
				LineSeries item40 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgFuelConsumption",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item40);
				LineSeries item41 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgEnergyConsumption",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item41);
				rightTitle.Text = "";
				rightTitle.IsVisible = false;
			}
			break;
		}
		case TripsPageChartModes.AvgSpeed_FuelEnergy:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item25 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "AvgDrivingSpeed",
				Label = Translate.GetString("TripsPage_AvgSpeed"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				YAxisName = LeftAxis.Name
			};
			DailyChart.Series.Add(item25);
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.AvgSpeedUnit;
			leftTitle.IsVisible = true;
			bool flag11 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag12 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag11 && !flag12)
			{
				LineSeries item26 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "FuelUsed",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item26);
				rightTitle.Text = Model.FuelUsedUnit;
				rightTitle.IsVisible = true;
			}
			else if (!flag11 && flag12)
			{
				LineSeries item27 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "EnergyUsed_kWh",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item27);
				rightTitle.Text = Model.EnergyUsedUnit;
				rightTitle.IsVisible = true;
			}
			else if (flag11 & flag12)
			{
				LineSeries item28 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "FuelUsed",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item28);
				LineSeries item29 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "EnergyUsed_kWh",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					TrackballLabelTemplate = trackballLabelTemplate,
					YAxisName = RightAxis.Name,
					ShowMarkers = true
				};
				DailyChart.Series.Add(item29);
				rightTitle.Text = "";
				rightTitle.IsVisible = false;
			}
			break;
		}
		case TripsPageChartModes.AvgSpeed_Costs:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item19 = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "AvgDrivingSpeed",
				Label = Translate.GetString("TripsPage_AvgSpeed"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				YAxisName = LeftAxis.Name
			};
			DailyChart.Series.Add(item19);
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.AvgSpeedUnit;
			leftTitle.IsVisible = true;
			bool flag9 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag10 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag9 && !flag10)
			{
				LineSeries item20 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayFuelCosts",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item20);
			}
			else if (!flag9 && flag10)
			{
				LineSeries item21 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayEnergyCosts",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item21);
			}
			else if (flag9 && flag10)
			{
				LineSeries item22 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayTotalCosts",
					Label = Translate.GetString("TripsPage_CostsFE"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Orange,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item22);
				LineSeries item23 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayFuelCosts",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item23);
				LineSeries item24 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "DayEnergyCosts",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item24);
			}
			rightTitle.Text = SharedSettings.Current.Currency;
			rightTitle.IsVisible = true;
			break;
		}
		case TripsPageChartModes.AvgSpeed_Consumption:
		{
			DailyChart.Series.Clear();
			RightAxis.IsVisible = false;
			rightTitle.IsVisible = false;
			leftTitle.IsVisible = false;
			ColumnSeries item = new ColumnSeries
			{
				XBindingPath = "StartedLocal",
				YBindingPath = "AvgDrivingSpeed",
				Label = Translate.GetString("TripsPage_AvgSpeed"),
				ItemsSource = Model.FilteredDayDriveCycles,
				Fill = Colors.Blue,
				IsVisible = true,
				IsVisibleOnLegend = true,
				TrackballLabelTemplate = trackballLabelTemplate,
				YAxisName = LeftAxis.Name
			};
			DailyChart.Series.Add(item);
			RightAxis.IsVisible = true;
			leftTitle.Text = Model.AvgSpeedUnit;
			leftTitle.IsVisible = true;
			bool flag = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.FuelUsed_ul > 0);
			bool flag2 = Model.FilteredDayDriveCycles.Any((DriveCycleV2 driveCycleV) => driveCycleV.EnergyUsed_mWh > 0);
			if (flag && !flag2)
			{
				LineSeries item2 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgFuelConsumption",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item2);
				rightTitle.Text = Model.AvgFuelConsumptionUnit;
				rightTitle.IsVisible = true;
			}
			else if (!flag && flag2)
			{
				LineSeries item3 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgEnergyConsumption",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item3);
				rightTitle.Text = Model.AvgEnergyConsumptionUnit;
				rightTitle.IsVisible = true;
			}
			else if (flag && flag2)
			{
				LineSeries item4 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgFuelConsumption",
					Label = Translate.GetString("TripsPage_Costs_Fuel"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Red,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item4);
				LineSeries item5 = new LineSeries
				{
					XBindingPath = "StartedLocal",
					YBindingPath = "AvgEnergyConsumption",
					Label = Translate.GetString("TripsPage_Costs_EV"),
					ItemsSource = Model.FilteredDayDriveCycles,
					Fill = Colors.Green,
					IsVisible = true,
					IsVisibleOnLegend = true,
					YAxisName = RightAxis.Name,
					TrackballLabelTemplate = trackballLabelTemplate
				};
				DailyChart.Series.Add(item5);
				rightTitle.Text = "";
				rightTitle.IsVisible = false;
			}
			break;
		}
		}
	}

	private async void btnCustomPeriod_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnCustomPeriod_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 1291);
		if (popupOpened)
		{
			return;
		}
		popupOpened = true;
		try
		{
			_ = 1;
			try
			{
				IReadOnlyList<TripDto> readOnlyList = await DriveCycleRepository.Instance.GetTripsAsync(TripFilter.CurrentCarFilter, TripSort.StartedAsc, new PagingOptions
				{
					Limit = 1
				});
				_ = DateTime.Now.Date;
				DateTime startDate = ((readOnlyList != null && readOnlyList.Count != 0) ? readOnlyList[0].Data.StartedLocal.Date : DateTime.Now.Date);
				DateTimeIntervalSelectorPopup dateTimeIntervalSelectorPopup = new DateTimeIntervalSelectorPopup(startDate, Model.FromDate, Model.ToDate);
				dateTimeIntervalSelectorPopup.PeriodSelected += Selector_PeriodSelected;
				double num = Math.Min(Width, Height);
				dateTimeIntervalSelectorPopup.WidthRequest = num * 0.8;
				await this.ShowPopupAsync(dateTimeIntervalSelectorPopup, new PopupOptions
				{
					CanBeDismissedByTappingOutsideOfPopup = false,
					PageOverlayColor = Colors.Black.WithAlpha(0.75f),
					Shape = null
				});
			}
			catch (Exception)
			{
			}
		}
		finally
		{
			await Task.Delay(750);
			popupOpened = false;
		}
	}

	private void Selector_PeriodSelected(object? sender, (DateTime, DateTime) e)
	{
		LifecycleLogger.LogFire("Selector_PeriodSelected", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 1335);
		if (sender is DateTimeIntervalSelectorPopup dateTimeIntervalSelectorPopup)
		{
			dateTimeIntervalSelectorPopup.PeriodSelected -= Selector_PeriodSelected;
		}
		Model.FromDate = e.Item1;
		Model.ToDate = e.Item2;
		Model.UpdateFilter();
	}

	private void ChartLegend_LegendItemCreated(object sender, LegendItemEventArgs e)
	{
		e.LegendItem.DisableBrush = Colors.Gray;
	}

	private async void TouchBehavior_LongPressCompleted(object sender, LongPressCompletedEventArgs e)
	{
		LifecycleLogger.LogFire("TouchBehavior_LongPressCompleted", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 1352);
		if (sender is BindableObject { BindingContext: not null, BindingContext: var bindingContext } && bindingContext is DriveCycleV2 dc && await this.DisplayActionSheetCustom(Translate.GetString("common_SelectAction"), Translate.GetString("common_Cancel"), null, Translate.GetString("common_Remove")) == Translate.GetString("common_Remove"))
		{
			await DriveCycleRepository.Instance.DeleteTripAsync(dc.Id);
			Model.UpdateFilter();
		}
	}

	private async void btnPeriod_Clicked(object sender, EventArgs e)
	{
		LifecycleLogger.LogFire("btnPeriod_Clicked", "C:\\xp\\CarScannerMAUI\\CarScannerMaui\\CarScannerMaui\\DriveCyclesV2\\TripsPage.xaml.cs", 1367);
		string TripsPage_Today = Translate.GetString("TripsPage_Today");
		string TripsPage_Yesterday = Translate.GetString("TripsPage_Yesterday");
		string TripsPage_ThisWeek = Translate.GetString("TripsPage_ThisWeek");
		string TripsPage_7Days = Translate.GetString("TripsPage_7Days");
		string TripsPage_ThisMonth = Translate.GetString("TripsPage_ThisMonth");
		string TripsPage_30Days = Translate.GetString("TripsPage_30Days");
		string TripsPage_90Days = Translate.GetString("TripsPage_90Days");
		string TripsPage_180Days = Translate.GetString("TripsPage_180Days");
		string TripsPage_ThisYear = Translate.GetString("TripsPage_ThisYear");
		string TripsPage_365Days = Translate.GetString("TripsPage_365Days");
		string TripsPage_AllTime = Translate.GetString("TripsPage_AllTime");
		string TripsPage_CustomDays = Translate.GetString("TripsPage_CustomDays");
		string[] buttons = new string[12]
		{
			TripsPage_Today, TripsPage_Yesterday, TripsPage_ThisWeek, TripsPage_7Days, TripsPage_ThisMonth, TripsPage_30Days, TripsPage_90Days, TripsPage_180Days, TripsPage_ThisYear, TripsPage_365Days,
			TripsPage_AllTime, TripsPage_CustomDays
		};
		string text = await this.DisplayActionSheetCustom(buttons);
		if (text == TripsPage_Today)
		{
			Model.TodayCommand.Execute(null);
		}
		else if (text == TripsPage_Yesterday)
		{
			Model.YesterdayCommand.Execute(null);
		}
		else if (text == TripsPage_ThisWeek)
		{
			Model.ThisWeekCommand.Execute(null);
		}
		else if (text == TripsPage_7Days)
		{
			Model.Last7DaysCommand.Execute(null);
		}
		else if (text == TripsPage_ThisMonth)
		{
			Model.ThisMonthCommand.Execute(null);
		}
		else if (text == TripsPage_30Days)
		{
			Model.Last30DaysCommand.Execute(null);
		}
		else if (text == TripsPage_90Days)
		{
			Model.Last90DaysCommand.Execute(null);
		}
		else if (text == TripsPage_180Days)
		{
			Model.Last180DaysCommand.Execute(null);
		}
		else if (text == TripsPage_ThisYear)
		{
			Model.ThisYearCommand.Execute(null);
		}
		else if (text == TripsPage_365Days)
		{
			Model.Last365DaysCommand.Execute(null);
		}
		else if (text == TripsPage_AllTime)
		{
			Model.AllTimeCommand.Execute(null);
		}
		else if (text == TripsPage_CustomDays)
		{
			btnCustomPeriod_Clicked(sender, e);
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("cv")]
	[MemberNotNull("headerRootStack")]
	[MemberNotNull("btnPeriod")]
	[MemberNotNull("chartPicker")]
	[MemberNotNull("leftTitle")]
	[MemberNotNull("rightTitle")]
	[MemberNotNull("DailyChart")]
	[MemberNotNull("LeftAxis")]
	[MemberNotNull("RightAxis")]
	private void InitializeComponent()
	{
		TranslateExtension translateExtension = new TranslateExtension();
		DoubleToCurrencyStringConverter value = new DoubleToCurrencyStringConverter();
		StringToStringWithDoubleFormatConverter value2 = new StringToStringWithDoubleFormatConverter();
		TimeSpanToTripsTimeStringConverter value3 = new TimeSpanToTripsTimeStringConverter();
		Type typeFromHandle = typeof(TripsPageChartModes);
		EnumValuesExtension enumValuesExtension = new EnumValuesExtension();
		TripsPageChartModes tripsPageChartModes = TripsPageChartModes.Distance;
		TranslateExtension translateExtension2 = new TranslateExtension();
		EnumMapping enumMapping = new EnumMapping();
		TripsPageChartModes tripsPageChartModes2 = TripsPageChartModes.Consumption;
		TranslateExtension translateExtension3 = new TranslateExtension();
		EnumMapping enumMapping2 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes3 = TripsPageChartModes.Fuel_EV_Used;
		TranslateExtension translateExtension4 = new TranslateExtension();
		EnumMapping enumMapping3 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes4 = TripsPageChartModes.Costs;
		TranslateExtension translateExtension5 = new TranslateExtension();
		EnumMapping enumMapping4 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes5 = TripsPageChartModes.AvgSpeed_Costs;
		TranslateExtension translateExtension6 = new TranslateExtension();
		EnumMapping enumMapping5 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes6 = TripsPageChartModes.AvgSpeed_FuelEnergy;
		TranslateExtension translateExtension7 = new TranslateExtension();
		EnumMapping enumMapping6 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes7 = TripsPageChartModes.Distance_AvgSpeed;
		TranslateExtension translateExtension8 = new TranslateExtension();
		EnumMapping enumMapping7 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes8 = TripsPageChartModes.Distance_Costs;
		TranslateExtension translateExtension9 = new TranslateExtension();
		EnumMapping enumMapping8 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes9 = TripsPageChartModes.Distance_FuelEnergy;
		TranslateExtension translateExtension10 = new TranslateExtension();
		EnumMapping enumMapping9 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes10 = TripsPageChartModes.Distance_AvgConsumption;
		TranslateExtension translateExtension11 = new TranslateExtension();
		EnumMapping enumMapping10 = new EnumMapping();
		TripsPageChartModes tripsPageChartModes11 = TripsPageChartModes.AvgSpeed_Consumption;
		TranslateExtension translateExtension12 = new TranslateExtension();
		EnumMapping enumMapping11 = new EnumMapping();
		EnumMappingConverter enumMappingConverter = new EnumMappingConverter();
		Setter setter = new Setter();
		Setter setter2 = new Setter();
		StaticResourceExtension staticResourceExtension = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension2 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension = new AppThemeBindingExtension();
		Setter setter3 = new Setter();
		Style style = new Style(typeof(Button));
		RoundRectangle roundRectangle = new RoundRectangle();
		Setter setter4 = new Setter();
		Setter setter5 = new Setter();
		Setter setter6 = new Setter();
		StaticResourceExtension staticResourceExtension3 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension4 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension2 = new AppThemeBindingExtension();
		Setter setter7 = new Setter();
		StaticResourceExtension staticResourceExtension5 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension6 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension3 = new AppThemeBindingExtension();
		Setter setter8 = new Setter();
		StaticResourceExtension staticResourceExtension7 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension8 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension4 = new AppThemeBindingExtension();
		SolidColorBrush solidColorBrush = new SolidColorBrush();
		Shadow shadow = new Shadow();
		Setter setter9 = new Setter();
		Setter setter10 = new Setter();
		Setter setter11 = new Setter();
		Style style2 = new Style(typeof(Border));
		StaticResourceExtension staticResourceExtension9 = new StaticResourceExtension();
		Setter setter12 = new Setter();
		StaticResourceExtension staticResourceExtension10 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension11 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension5 = new AppThemeBindingExtension();
		Setter setter13 = new Setter();
		Setter setter14 = new Setter();
		Style style3 = new Style(typeof(Label));
		StaticResourceExtension staticResourceExtension12 = new StaticResourceExtension();
		Setter setter15 = new Setter();
		Setter setter16 = new Setter();
		StaticResourceExtension staticResourceExtension13 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension14 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension6 = new AppThemeBindingExtension();
		Setter setter17 = new Setter();
		Style style4 = new Style(typeof(Label));
		StaticResourceExtension staticResourceExtension15 = new StaticResourceExtension();
		Setter setter18 = new Setter();
		StaticResourceExtension staticResourceExtension16 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension17 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension7 = new AppThemeBindingExtension();
		Setter setter19 = new Setter();
		Style style5 = new Style(typeof(Label));
		StaticResourceExtension staticResourceExtension18 = new StaticResourceExtension();
		Setter setter20 = new Setter();
		Setter setter21 = new Setter();
		Setter setter22 = new Setter();
		StaticResourceExtension staticResourceExtension19 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension20 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension8 = new AppThemeBindingExtension();
		Setter setter23 = new Setter();
		Style style6 = new Style(typeof(Label));
		StaticResourceExtension staticResourceExtension21 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension22 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension23 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension9 = new AppThemeBindingExtension();
		Setter setter24 = new Setter();
		Style style7 = new Style(typeof(Border));
		StaticResourceExtension staticResourceExtension24 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension25 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension26 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension10 = new AppThemeBindingExtension();
		Setter setter25 = new Setter();
		Style style8 = new Style(typeof(Border));
		MillimetersToKmConverter value4 = new MillimetersToKmConverter();
		MicroLitersToLitersConverter value5 = new MicroLitersToLitersConverter();
		MilliWattHourToKWhConverter value6 = new MilliWattHourToKWhConverter();
		UnixDateToLocalConverter value7 = new UnixDateToLocalConverter();
		TicksToHHmmConverter value8 = new TicksToHHmmConverter();
		DataTemplate dataTemplate = new DataTemplate();
		BindingExtension bindingExtension = new BindingExtension();
		StaticResourceExtension staticResourceExtension27 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension28 = new StaticResourceExtension();
		BindingExtension bindingExtension2 = new BindingExtension();
		Button button = new Button();
		BindingExtension bindingExtension3 = new BindingExtension();
		StaticResourceExtension staticResourceExtension29 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension30 = new StaticResourceExtension();
		Label label = new Label();
		StaticResourceExtension staticResourceExtension31 = new StaticResourceExtension();
		TranslateExtension translateExtension13 = new TranslateExtension();
		Label label2 = new Label();
		Grid grid = new Grid();
		StaticResourceExtension staticResourceExtension32 = new StaticResourceExtension();
		BindingExtension bindingExtension4 = new BindingExtension();
		Label label3 = new Label();
		StaticResourceExtension staticResourceExtension33 = new StaticResourceExtension();
		BindingExtension bindingExtension5 = new BindingExtension();
		Label label4 = new Label();
		Grid grid2 = new Grid();
		VerticalStackLayout verticalStackLayout = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension34 = new StaticResourceExtension();
		Label label5 = new Label();
		StaticResourceExtension staticResourceExtension35 = new StaticResourceExtension();
		TranslateExtension translateExtension14 = new TranslateExtension();
		Label label6 = new Label();
		Grid grid3 = new Grid();
		StaticResourceExtension staticResourceExtension36 = new StaticResourceExtension();
		BindingExtension bindingExtension6 = new BindingExtension();
		Label label7 = new Label();
		StaticResourceExtension staticResourceExtension37 = new StaticResourceExtension();
		BindingExtension bindingExtension7 = new BindingExtension();
		Label label8 = new Label();
		Grid grid4 = new Grid();
		VerticalStackLayout verticalStackLayout2 = new VerticalStackLayout();
		Grid grid5 = new Grid();
		BindingExtension bindingExtension8 = new BindingExtension();
		StaticResourceExtension staticResourceExtension38 = new StaticResourceExtension();
		TranslateExtension translateExtension15 = new TranslateExtension();
		Label label9 = new Label();
		StaticResourceExtension staticResourceExtension39 = new StaticResourceExtension();
		BindingExtension bindingExtension9 = new BindingExtension();
		Label label10 = new Label();
		StaticResourceExtension staticResourceExtension40 = new StaticResourceExtension();
		BindingExtension bindingExtension10 = new BindingExtension();
		Label label11 = new Label();
		Grid grid6 = new Grid();
		BindingExtension bindingExtension11 = new BindingExtension();
		StaticResourceExtension staticResourceExtension41 = new StaticResourceExtension();
		TranslateExtension translateExtension16 = new TranslateExtension();
		Label label12 = new Label();
		StaticResourceExtension staticResourceExtension42 = new StaticResourceExtension();
		BindingExtension bindingExtension12 = new BindingExtension();
		Label label13 = new Label();
		StaticResourceExtension staticResourceExtension43 = new StaticResourceExtension();
		BindingExtension bindingExtension13 = new BindingExtension();
		Label label14 = new Label();
		Grid grid7 = new Grid();
		BindingExtension bindingExtension14 = new BindingExtension();
		StaticResourceExtension staticResourceExtension44 = new StaticResourceExtension();
		TranslateExtension translateExtension17 = new TranslateExtension();
		Label label15 = new Label();
		StaticResourceExtension staticResourceExtension45 = new StaticResourceExtension();
		BindingExtension bindingExtension15 = new BindingExtension();
		Label label16 = new Label();
		StaticResourceExtension staticResourceExtension46 = new StaticResourceExtension();
		BindingExtension bindingExtension16 = new BindingExtension();
		Label label17 = new Label();
		Grid grid8 = new Grid();
		BindingExtension bindingExtension17 = new BindingExtension();
		StaticResourceExtension staticResourceExtension47 = new StaticResourceExtension();
		TranslateExtension translateExtension18 = new TranslateExtension();
		Label label18 = new Label();
		StaticResourceExtension staticResourceExtension48 = new StaticResourceExtension();
		BindingExtension bindingExtension18 = new BindingExtension();
		Label label19 = new Label();
		StaticResourceExtension staticResourceExtension49 = new StaticResourceExtension();
		BindingExtension bindingExtension19 = new BindingExtension();
		Label label20 = new Label();
		Grid grid9 = new Grid();
		VerticalStackLayout verticalStackLayout3 = new VerticalStackLayout();
		Border border = new Border();
		BindingExtension bindingExtension20 = new BindingExtension();
		StaticResourceExtension staticResourceExtension50 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension51 = new StaticResourceExtension();
		Label label21 = new Label();
		StaticResourceExtension staticResourceExtension52 = new StaticResourceExtension();
		TranslateExtension translateExtension19 = new TranslateExtension();
		Label label22 = new Label();
		Grid grid10 = new Grid();
		StaticResourceExtension staticResourceExtension53 = new StaticResourceExtension();
		BindingExtension bindingExtension21 = new BindingExtension();
		Label label23 = new Label();
		StaticResourceExtension staticResourceExtension54 = new StaticResourceExtension();
		BindingExtension bindingExtension22 = new BindingExtension();
		Label label24 = new Label();
		Grid grid11 = new Grid();
		VerticalStackLayout verticalStackLayout4 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension55 = new StaticResourceExtension();
		Label label25 = new Label();
		StaticResourceExtension staticResourceExtension56 = new StaticResourceExtension();
		TranslateExtension translateExtension20 = new TranslateExtension();
		Label label26 = new Label();
		Grid grid12 = new Grid();
		StaticResourceExtension staticResourceExtension57 = new StaticResourceExtension();
		BindingExtension bindingExtension23 = new BindingExtension();
		Label label27 = new Label();
		StaticResourceExtension staticResourceExtension58 = new StaticResourceExtension();
		BindingExtension bindingExtension24 = new BindingExtension();
		Label label28 = new Label();
		Grid grid13 = new Grid();
		VerticalStackLayout verticalStackLayout5 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension59 = new StaticResourceExtension();
		Label label29 = new Label();
		StaticResourceExtension staticResourceExtension60 = new StaticResourceExtension();
		TranslateExtension translateExtension21 = new TranslateExtension();
		Label label30 = new Label();
		Grid grid14 = new Grid();
		StaticResourceExtension staticResourceExtension61 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension62 = new StaticResourceExtension();
		BindingExtension bindingExtension25 = new BindingExtension();
		Label label31 = new Label();
		StaticResourceExtension staticResourceExtension63 = new StaticResourceExtension();
		BindingExtension bindingExtension26 = new BindingExtension();
		Label label32 = new Label();
		Grid grid15 = new Grid();
		VerticalStackLayout verticalStackLayout6 = new VerticalStackLayout();
		Grid grid16 = new Grid();
		Border border2 = new Border();
		BindingExtension bindingExtension27 = new BindingExtension();
		StaticResourceExtension staticResourceExtension64 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension65 = new StaticResourceExtension();
		Label label33 = new Label();
		StaticResourceExtension staticResourceExtension66 = new StaticResourceExtension();
		TranslateExtension translateExtension22 = new TranslateExtension();
		Label label34 = new Label();
		Grid grid17 = new Grid();
		StaticResourceExtension staticResourceExtension67 = new StaticResourceExtension();
		BindingExtension bindingExtension28 = new BindingExtension();
		Label label35 = new Label();
		StaticResourceExtension staticResourceExtension68 = new StaticResourceExtension();
		BindingExtension bindingExtension29 = new BindingExtension();
		Label label36 = new Label();
		Grid grid18 = new Grid();
		VerticalStackLayout verticalStackLayout7 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension69 = new StaticResourceExtension();
		Label label37 = new Label();
		StaticResourceExtension staticResourceExtension70 = new StaticResourceExtension();
		TranslateExtension translateExtension23 = new TranslateExtension();
		Label label38 = new Label();
		Grid grid19 = new Grid();
		StaticResourceExtension staticResourceExtension71 = new StaticResourceExtension();
		BindingExtension bindingExtension30 = new BindingExtension();
		Label label39 = new Label();
		StaticResourceExtension staticResourceExtension72 = new StaticResourceExtension();
		BindingExtension bindingExtension31 = new BindingExtension();
		Label label40 = new Label();
		Grid grid20 = new Grid();
		VerticalStackLayout verticalStackLayout8 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension73 = new StaticResourceExtension();
		Label label41 = new Label();
		StaticResourceExtension staticResourceExtension74 = new StaticResourceExtension();
		TranslateExtension translateExtension24 = new TranslateExtension();
		Label label42 = new Label();
		Grid grid21 = new Grid();
		StaticResourceExtension staticResourceExtension75 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension76 = new StaticResourceExtension();
		BindingExtension bindingExtension32 = new BindingExtension();
		Label label43 = new Label();
		StaticResourceExtension staticResourceExtension77 = new StaticResourceExtension();
		BindingExtension bindingExtension33 = new BindingExtension();
		Label label44 = new Label();
		Grid grid22 = new Grid();
		VerticalStackLayout verticalStackLayout9 = new VerticalStackLayout();
		Grid grid23 = new Grid();
		Border border3 = new Border();
		BindingExtension bindingExtension34 = new BindingExtension();
		StaticResourceExtension staticResourceExtension78 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension79 = new StaticResourceExtension();
		Label label45 = new Label();
		StaticResourceExtension staticResourceExtension80 = new StaticResourceExtension();
		TranslateExtension translateExtension25 = new TranslateExtension();
		Label label46 = new Label();
		Grid grid24 = new Grid();
		StaticResourceExtension staticResourceExtension81 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension82 = new StaticResourceExtension();
		BindingExtension bindingExtension35 = new BindingExtension();
		Label label47 = new Label();
		Grid grid25 = new Grid();
		VerticalStackLayout verticalStackLayout10 = new VerticalStackLayout();
		BindingExtension bindingExtension36 = new BindingExtension();
		StaticResourceExtension staticResourceExtension83 = new StaticResourceExtension();
		Label label48 = new Label();
		StaticResourceExtension staticResourceExtension84 = new StaticResourceExtension();
		TranslateExtension translateExtension26 = new TranslateExtension();
		Label label49 = new Label();
		Grid grid26 = new Grid();
		StaticResourceExtension staticResourceExtension85 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension86 = new StaticResourceExtension();
		BindingExtension bindingExtension37 = new BindingExtension();
		Label label50 = new Label();
		Grid grid27 = new Grid();
		VerticalStackLayout verticalStackLayout11 = new VerticalStackLayout();
		BindingExtension bindingExtension38 = new BindingExtension();
		StaticResourceExtension staticResourceExtension87 = new StaticResourceExtension();
		Label label51 = new Label();
		StaticResourceExtension staticResourceExtension88 = new StaticResourceExtension();
		TranslateExtension translateExtension27 = new TranslateExtension();
		Label label52 = new Label();
		Grid grid28 = new Grid();
		StaticResourceExtension staticResourceExtension89 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension90 = new StaticResourceExtension();
		BindingExtension bindingExtension39 = new BindingExtension();
		Label label53 = new Label();
		Grid grid29 = new Grid();
		VerticalStackLayout verticalStackLayout12 = new VerticalStackLayout();
		Grid grid30 = new Grid();
		Border border4 = new Border();
		VerticalStackLayout verticalStackLayout13 = new VerticalStackLayout();
		StaticResourceExtension staticResourceExtension91 = new StaticResourceExtension();
		BindingExtension bindingExtension40 = new BindingExtension();
		StaticResourceExtension staticResourceExtension92 = new StaticResourceExtension();
		BindingExtension bindingExtension41 = new BindingExtension();
		StaticResourceExtension staticResourceExtension93 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension94 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension11 = new AppThemeBindingExtension();
		Picker picker = new Picker();
		Label label54 = new Label();
		Label label55 = new Label();
		Grid grid31 = new Grid();
		BindingExtension bindingExtension42 = new BindingExtension();
		StaticResourceExtension staticResourceExtension95 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension96 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension12 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension97 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension98 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension13 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension99 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension100 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension14 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension101 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension102 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension15 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle2 = new ChartLineStyle();
		CategoryAxis categoryAxis = new CategoryAxis();
		StaticResourceExtension staticResourceExtension103 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension104 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension105 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension16 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle2 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension106 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension107 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension17 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle3 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension108 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension109 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension18 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle4 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension110 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension111 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension19 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle2 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension112 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension113 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension20 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle3 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension114 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension115 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension21 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle5 = new ChartLineStyle();
		NumericalAxis numericalAxis = new NumericalAxis();
		double num = double.MaxValue;
		StaticResourceExtension staticResourceExtension116 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension117 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension118 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension22 = new AppThemeBindingExtension();
		ChartAxisLabelStyle chartAxisLabelStyle3 = new ChartAxisLabelStyle();
		StaticResourceExtension staticResourceExtension119 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension120 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension23 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle6 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension121 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension122 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension24 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle7 = new ChartLineStyle();
		StaticResourceExtension staticResourceExtension123 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension124 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension25 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle4 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension125 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension126 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension26 = new AppThemeBindingExtension();
		ChartAxisTickStyle chartAxisTickStyle5 = new ChartAxisTickStyle();
		StaticResourceExtension staticResourceExtension127 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension128 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension27 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle8 = new ChartLineStyle();
		NumericalAxis numericalAxis2 = new NumericalAxis();
		ChartLegend chartLegend = new ChartLegend();
		StaticResourceExtension staticResourceExtension129 = new StaticResourceExtension();
		StaticResourceExtension staticResourceExtension130 = new StaticResourceExtension();
		AppThemeBindingExtension appThemeBindingExtension28 = new AppThemeBindingExtension();
		ChartLineStyle chartLineStyle9 = new ChartLineStyle();
		ChartTrackballBehavior chartTrackballBehavior = new ChartTrackballBehavior();
		SfCartesianChart sfCartesianChart = new SfCartesianChart();
		VerticalStackLayout verticalStackLayout14 = new VerticalStackLayout();
		DataTemplate dataTemplate2 = new DataTemplate();
		CollectionView collectionView = new CollectionView();
		Grid grid32 = new Grid();
		TripsPage tripsPage;
		NameScope nameScope = (NameScope)(NameScope.GetNameScope(tripsPage = this) ?? new NameScope());
		NameScope.SetNameScope(tripsPage, nameScope);
		NameScope nameScope2 = new NameScope();
		NameScope nameScope3 = new NameScope();
		NameScope nameScope4 = new NameScope();
		NameScope nameScope5 = (NameScope)(roundRectangle.transientNamescope = new NameScope());
		NameScope nameScope6 = new NameScope();
		NameScope nameScope7 = new NameScope();
		NameScope nameScope8 = new NameScope();
		NameScope nameScope9 = new NameScope();
		NameScope nameScope10 = (NameScope)(solidColorBrush.transientNamescope = (shadow.transientNamescope = new NameScope()));
		NameScope nameScope11 = new NameScope();
		NameScope nameScope12 = new NameScope();
		NameScope nameScope13 = new NameScope();
		NameScope nameScope14 = new NameScope();
		NameScope nameScope15 = new NameScope();
		NameScope nameScope16 = new NameScope();
		NameScope nameScope17 = new NameScope();
		NameScope nameScope18 = new NameScope();
		NameScope nameScope19 = new NameScope();
		NameScope nameScope20 = new NameScope();
		NameScope nameScope21 = new NameScope();
		NameScope nameScope22 = new NameScope();
		NameScope nameScope23 = new NameScope();
		NameScope nameScope24 = new NameScope();
		NameScope nameScope25 = new NameScope();
		NameScope nameScope26 = new NameScope();
		NameScope nameScope27 = new NameScope();
		NameScope nameScope28 = new NameScope();
		grid32.transientNamescope = nameScope;
		collectionView.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("cv", (object)collectionView);
		if (collectionView.StyleId == null)
		{
			collectionView.StyleId = "cv";
		}
		verticalStackLayout14.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("headerRootStack", (object)verticalStackLayout14);
		if (verticalStackLayout14.StyleId == null)
		{
			verticalStackLayout14.StyleId = "headerRootStack";
		}
		verticalStackLayout13.transientNamescope = nameScope;
		button.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("btnPeriod", (object)button);
		if (button.StyleId == null)
		{
			button.StyleId = "btnPeriod";
		}
		border.transientNamescope = nameScope;
		verticalStackLayout3.transientNamescope = nameScope;
		grid5.transientNamescope = nameScope;
		verticalStackLayout.transientNamescope = nameScope;
		grid.transientNamescope = nameScope;
		label.transientNamescope = nameScope;
		label2.transientNamescope = nameScope;
		label3.transientNamescope = nameScope;
		label4.transientNamescope = nameScope;
		grid2.transientNamescope = nameScope;
		verticalStackLayout2.transientNamescope = nameScope;
		grid3.transientNamescope = nameScope;
		label5.transientNamescope = nameScope;
		label6.transientNamescope = nameScope;
		label7.transientNamescope = nameScope;
		label8.transientNamescope = nameScope;
		grid4.transientNamescope = nameScope;
		grid6.transientNamescope = nameScope;
		label9.transientNamescope = nameScope;
		label10.transientNamescope = nameScope;
		label11.transientNamescope = nameScope;
		grid7.transientNamescope = nameScope;
		label12.transientNamescope = nameScope;
		label13.transientNamescope = nameScope;
		label14.transientNamescope = nameScope;
		grid8.transientNamescope = nameScope;
		label15.transientNamescope = nameScope;
		label16.transientNamescope = nameScope;
		label17.transientNamescope = nameScope;
		grid9.transientNamescope = nameScope;
		label18.transientNamescope = nameScope;
		label19.transientNamescope = nameScope;
		label20.transientNamescope = nameScope;
		border2.transientNamescope = nameScope;
		grid16.transientNamescope = nameScope;
		verticalStackLayout4.transientNamescope = nameScope;
		grid10.transientNamescope = nameScope;
		label21.transientNamescope = nameScope;
		label22.transientNamescope = nameScope;
		label23.transientNamescope = nameScope;
		label24.transientNamescope = nameScope;
		grid11.transientNamescope = nameScope;
		verticalStackLayout5.transientNamescope = nameScope;
		grid12.transientNamescope = nameScope;
		label25.transientNamescope = nameScope;
		label26.transientNamescope = nameScope;
		label27.transientNamescope = nameScope;
		label28.transientNamescope = nameScope;
		grid13.transientNamescope = nameScope;
		verticalStackLayout6.transientNamescope = nameScope;
		grid14.transientNamescope = nameScope;
		label29.transientNamescope = nameScope;
		label30.transientNamescope = nameScope;
		label31.transientNamescope = nameScope;
		label32.transientNamescope = nameScope;
		grid15.transientNamescope = nameScope;
		border3.transientNamescope = nameScope;
		grid23.transientNamescope = nameScope;
		verticalStackLayout7.transientNamescope = nameScope;
		grid17.transientNamescope = nameScope;
		label33.transientNamescope = nameScope;
		label34.transientNamescope = nameScope;
		label35.transientNamescope = nameScope;
		label36.transientNamescope = nameScope;
		grid18.transientNamescope = nameScope;
		verticalStackLayout8.transientNamescope = nameScope;
		grid19.transientNamescope = nameScope;
		label37.transientNamescope = nameScope;
		label38.transientNamescope = nameScope;
		label39.transientNamescope = nameScope;
		label40.transientNamescope = nameScope;
		grid20.transientNamescope = nameScope;
		verticalStackLayout9.transientNamescope = nameScope;
		grid21.transientNamescope = nameScope;
		label41.transientNamescope = nameScope;
		label42.transientNamescope = nameScope;
		label43.transientNamescope = nameScope;
		label44.transientNamescope = nameScope;
		grid22.transientNamescope = nameScope;
		border4.transientNamescope = nameScope;
		grid30.transientNamescope = nameScope;
		verticalStackLayout10.transientNamescope = nameScope;
		grid24.transientNamescope = nameScope;
		label45.transientNamescope = nameScope;
		label46.transientNamescope = nameScope;
		grid25.transientNamescope = nameScope;
		label47.transientNamescope = nameScope;
		verticalStackLayout11.transientNamescope = nameScope;
		grid26.transientNamescope = nameScope;
		label48.transientNamescope = nameScope;
		label49.transientNamescope = nameScope;
		grid27.transientNamescope = nameScope;
		label50.transientNamescope = nameScope;
		verticalStackLayout12.transientNamescope = nameScope;
		grid28.transientNamescope = nameScope;
		label51.transientNamescope = nameScope;
		label52.transientNamescope = nameScope;
		grid29.transientNamescope = nameScope;
		label53.transientNamescope = nameScope;
		picker.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("chartPicker", (object)picker);
		if (picker.StyleId == null)
		{
			picker.StyleId = "chartPicker";
		}
		grid31.transientNamescope = nameScope;
		label54.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("leftTitle", (object)label54);
		if (label54.StyleId == null)
		{
			label54.StyleId = "leftTitle";
		}
		label55.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("rightTitle", (object)label55);
		if (label55.StyleId == null)
		{
			label55.StyleId = "rightTitle";
		}
		sfCartesianChart.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("DailyChart", (object)sfCartesianChart);
		if (sfCartesianChart.StyleId == null)
		{
			sfCartesianChart.StyleId = "DailyChart";
		}
		categoryAxis.transientNamescope = nameScope;
		chartAxisLabelStyle.transientNamescope = nameScope;
		chartLineStyle.transientNamescope = nameScope;
		chartAxisTickStyle.transientNamescope = nameScope;
		chartLineStyle2.transientNamescope = nameScope;
		numericalAxis.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("LeftAxis", (object)numericalAxis);
		if (numericalAxis.StyleId == null)
		{
			numericalAxis.StyleId = "LeftAxis";
		}
		chartAxisLabelStyle2.transientNamescope = nameScope;
		chartLineStyle3.transientNamescope = nameScope;
		chartLineStyle4.transientNamescope = nameScope;
		chartAxisTickStyle2.transientNamescope = nameScope;
		chartAxisTickStyle3.transientNamescope = nameScope;
		chartLineStyle5.transientNamescope = nameScope;
		numericalAxis2.transientNamescope = nameScope;
		((INameScope)nameScope).RegisterName("RightAxis", (object)numericalAxis2);
		if (numericalAxis2.StyleId == null)
		{
			numericalAxis2.StyleId = "RightAxis";
		}
		chartAxisLabelStyle3.transientNamescope = nameScope;
		chartLineStyle6.transientNamescope = nameScope;
		chartLineStyle7.transientNamescope = nameScope;
		chartAxisTickStyle4.transientNamescope = nameScope;
		chartAxisTickStyle5.transientNamescope = nameScope;
		chartLineStyle8.transientNamescope = nameScope;
		chartLegend.transientNamescope = nameScope;
		chartTrackballBehavior.transientNamescope = nameScope;
		chartLineStyle9.transientNamescope = nameScope;
		cv = collectionView;
		headerRootStack = verticalStackLayout14;
		btnPeriod = button;
		chartPicker = picker;
		leftTitle = label54;
		rightTitle = label55;
		DailyChart = sfCartesianChart;
		LeftAxis = numericalAxis;
		RightAxis = numericalAxis2;
		translateExtension.Text = "main_btnStatistics";
		BindingBase binding = ((IMarkupExtension<BindingBase>)translateExtension).ProvideValue((IServiceProvider)null);
		tripsPage.SetBinding(Page.TitleProperty, binding);
		tripsPage.Resources.Add("DoubleToCurrencyStringConverter", value);
		tripsPage.Resources.Add("StringToStringWithDoubleFormatConverter", value2);
		tripsPage.Resources.Add("TimeSpanToTripsTimeStringConverter", value3);
		enumValuesExtension.EnumType = typeFromHandle;
		XamlServiceProvider xamlServiceProvider = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 1];
		array[0] = tripsPage;
		object obj;
		xamlServiceProvider.Add(typeFromHandle2, obj = new SimpleValueTargetProvider(array, null, new NameScope[3] { nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider.Add(typeof(IReferenceProvider), obj);
		xamlServiceProvider.Add(typeof(IRootObjectProvider), obj);
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver = new XmlNamespaceResolver();
		xmlNamespaceResolver.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver.Add("datePicker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver.Add("dc", "clr-namespace:CarScannerMaui.DriveCyclesV2");
		xmlNamespaceResolver.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver.Add("sfCharts", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver.Add("sfCore", "clr-namespace:Syncfusion.Maui.Toolkit;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver.Add("vm", "clr-namespace:CarScannerMaui.DriveCyclesV2.Models");
		xamlServiceProvider.Add(typeFromHandle3, new XamlTypeResolver(xmlNamespaceResolver, typeof(TripsPage).Assembly));
		xamlServiceProvider.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(24, 10)));
		IEnumerable value9 = ((IMarkupExtension<IEnumerable>)enumValuesExtension).ProvideValue((IServiceProvider)xamlServiceProvider);
		tripsPage.Resources.Add("TripsPageChartModesValues", value9);
		enumMapping.SetValue(EnumMapping.FromProperty, tripsPageChartModes);
		translateExtension2.Text = "TripsPage_Distance";
		BindingBase binding2 = ((IMarkupExtension<BindingBase>)translateExtension2).ProvideValue((IServiceProvider)null);
		enumMapping.SetBinding(EnumMapping.ToProperty, binding2);
		enumMappingConverter.Mappings.Add(enumMapping);
		enumMapping2.SetValue(EnumMapping.FromProperty, tripsPageChartModes2);
		translateExtension3.Text = "TripsPage_Consumption";
		BindingBase binding3 = ((IMarkupExtension<BindingBase>)translateExtension3).ProvideValue((IServiceProvider)null);
		enumMapping2.SetBinding(EnumMapping.ToProperty, binding3);
		enumMappingConverter.Mappings.Add(enumMapping2);
		enumMapping3.SetValue(EnumMapping.FromProperty, tripsPageChartModes3);
		translateExtension4.Text = "TripsPage_FuelUsed";
		BindingBase binding4 = ((IMarkupExtension<BindingBase>)translateExtension4).ProvideValue((IServiceProvider)null);
		enumMapping3.SetBinding(EnumMapping.ToProperty, binding4);
		enumMappingConverter.Mappings.Add(enumMapping3);
		enumMapping4.SetValue(EnumMapping.FromProperty, tripsPageChartModes4);
		translateExtension5.Text = "TripsPage_CostsFE";
		BindingBase binding5 = ((IMarkupExtension<BindingBase>)translateExtension5).ProvideValue((IServiceProvider)null);
		enumMapping4.SetBinding(EnumMapping.ToProperty, binding5);
		enumMappingConverter.Mappings.Add(enumMapping4);
		enumMapping5.SetValue(EnumMapping.FromProperty, tripsPageChartModes5);
		translateExtension6.Text = "TripsPage_ChartModes_AvgSpeed_Costs";
		BindingBase binding6 = ((IMarkupExtension<BindingBase>)translateExtension6).ProvideValue((IServiceProvider)null);
		enumMapping5.SetBinding(EnumMapping.ToProperty, binding6);
		enumMappingConverter.Mappings.Add(enumMapping5);
		enumMapping6.SetValue(EnumMapping.FromProperty, tripsPageChartModes6);
		translateExtension7.Text = "TripsPage_ChartModes_AvgSpeed_FuelEnergy";
		BindingBase binding7 = ((IMarkupExtension<BindingBase>)translateExtension7).ProvideValue((IServiceProvider)null);
		enumMapping6.SetBinding(EnumMapping.ToProperty, binding7);
		enumMappingConverter.Mappings.Add(enumMapping6);
		enumMapping7.SetValue(EnumMapping.FromProperty, tripsPageChartModes7);
		translateExtension8.Text = "TripsPage_ChartModes_Distance_AvgSpeed";
		BindingBase binding8 = ((IMarkupExtension<BindingBase>)translateExtension8).ProvideValue((IServiceProvider)null);
		enumMapping7.SetBinding(EnumMapping.ToProperty, binding8);
		enumMappingConverter.Mappings.Add(enumMapping7);
		enumMapping8.SetValue(EnumMapping.FromProperty, tripsPageChartModes8);
		translateExtension9.Text = "TripsPage_ChartModes_Distance_Costs";
		BindingBase binding9 = ((IMarkupExtension<BindingBase>)translateExtension9).ProvideValue((IServiceProvider)null);
		enumMapping8.SetBinding(EnumMapping.ToProperty, binding9);
		enumMappingConverter.Mappings.Add(enumMapping8);
		enumMapping9.SetValue(EnumMapping.FromProperty, tripsPageChartModes9);
		translateExtension10.Text = "TripsPage_ChartModes_Distance_FuelEnergy";
		BindingBase binding10 = ((IMarkupExtension<BindingBase>)translateExtension10).ProvideValue((IServiceProvider)null);
		enumMapping9.SetBinding(EnumMapping.ToProperty, binding10);
		enumMappingConverter.Mappings.Add(enumMapping9);
		enumMapping10.SetValue(EnumMapping.FromProperty, tripsPageChartModes10);
		translateExtension11.Text = "TripsPage_ChartModes_Distance_AvgConsumption";
		BindingBase binding11 = ((IMarkupExtension<BindingBase>)translateExtension11).ProvideValue((IServiceProvider)null);
		enumMapping10.SetBinding(EnumMapping.ToProperty, binding11);
		enumMappingConverter.Mappings.Add(enumMapping10);
		enumMapping11.SetValue(EnumMapping.FromProperty, tripsPageChartModes11);
		translateExtension12.Text = "TripsPage_ChartModes_AvgSpeed_AvgConsumption";
		BindingBase binding12 = ((IMarkupExtension<BindingBase>)translateExtension12).ProvideValue((IServiceProvider)null);
		enumMapping11.SetBinding(EnumMapping.ToProperty, binding12);
		enumMappingConverter.Mappings.Add(enumMapping11);
		tripsPage.Resources.Add("TripsPageChartModesConverter", enumMappingConverter);
		setter.Property = VisualElement.BackgroundColorProperty;
		setter.Value = "Transparent";
		setter.Value = Colors.Transparent;
		style.Setters.Add(setter);
		setter2.Property = Button.BorderColorProperty;
		setter2.Value = "Transparent";
		setter2.Value = Colors.Transparent;
		style.Setters.Add(setter2);
		setter3.Property = Button.TextColorProperty;
		staticResourceExtension.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension131 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider2 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = appThemeBindingExtension;
		array2[1] = setter3;
		array2[2] = style;
		array2[3] = tripsPage;
		object obj2;
		xamlServiceProvider2.Add(typeFromHandle4, obj2 = new SimpleValueTargetProvider(array2, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope4, nameScope4, nameScope4, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider2.Add(typeof(IReferenceProvider), obj2);
		xamlServiceProvider2.Add(typeof(IRootObjectProvider), obj2);
		xamlServiceProvider2.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 42)));
		object dark = staticResourceExtension131.ProvideValue(xamlServiceProvider2);
		appThemeBindingExtension.Dark = dark;
		staticResourceExtension2.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension132 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider3 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = appThemeBindingExtension;
		array3[1] = setter3;
		array3[2] = style;
		array3[3] = tripsPage;
		object obj3;
		xamlServiceProvider3.Add(typeFromHandle5, obj3 = new SimpleValueTargetProvider(array3, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope4, nameScope4, nameScope4, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider3.Add(typeof(IReferenceProvider), obj3);
		xamlServiceProvider3.Add(typeof(IRootObjectProvider), obj3);
		xamlServiceProvider3.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 42)));
		object light = staticResourceExtension132.ProvideValue(xamlServiceProvider3);
		appThemeBindingExtension.Light = light;
		XamlServiceProvider xamlServiceProvider4 = new XamlServiceProvider();
		xamlServiceProvider4.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter3, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider4.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(43, 42)));
		BindingBase value10 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension).ProvideValue((IServiceProvider)xamlServiceProvider4);
		setter3.Value = value10;
		style.Setters.Add(setter3);
		tripsPage.Resources.Add("periodButtonStyle", style);
		setter4.Property = Border.StrokeShapeProperty;
		roundRectangle.SetValue(RoundRectangle.CornerRadiusProperty, new CornerRadius(16.0));
		setter4.Value = roundRectangle;
		style2.Setters.Add(setter4);
		setter5.Property = Border.PaddingProperty;
		setter5.Value = "10";
		setter5.Value = new Thickness(10.0);
		style2.Setters.Add(setter5);
		setter6.Property = Border.StrokeThicknessProperty;
		setter6.Value = "1";
		setter6.Value = 1.0;
		style2.Setters.Add(setter6);
		setter7.Property = Border.StrokeProperty;
		staticResourceExtension3.Key = "LightControlBorder";
		StaticResourceExtension staticResourceExtension133 = new StaticResourceExtension
		{
			Key = "LightControlBorder"
		};
		XamlServiceProvider xamlServiceProvider5 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 4];
		array4[0] = appThemeBindingExtension2;
		array4[1] = setter7;
		array4[2] = style2;
		array4[3] = tripsPage;
		object obj4;
		xamlServiceProvider5.Add(typeFromHandle6, obj4 = new SimpleValueTargetProvider(array4, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope8, nameScope8, nameScope8, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider5.Add(typeof(IReferenceProvider), obj4);
		xamlServiceProvider5.Add(typeof(IRootObjectProvider), obj4);
		xamlServiceProvider5.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 39)));
		object light2 = staticResourceExtension133.ProvideValue(xamlServiceProvider5);
		appThemeBindingExtension2.Light = light2;
		staticResourceExtension4.Key = "DarkControlBorder";
		StaticResourceExtension staticResourceExtension134 = new StaticResourceExtension
		{
			Key = "DarkControlBorder"
		};
		XamlServiceProvider xamlServiceProvider6 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 4];
		array5[0] = appThemeBindingExtension2;
		array5[1] = setter7;
		array5[2] = style2;
		array5[3] = tripsPage;
		object obj5;
		xamlServiceProvider6.Add(typeFromHandle7, obj5 = new SimpleValueTargetProvider(array5, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope8, nameScope8, nameScope8, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider6.Add(typeof(IReferenceProvider), obj5);
		xamlServiceProvider6.Add(typeof(IRootObjectProvider), obj5);
		xamlServiceProvider6.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 39)));
		object dark2 = staticResourceExtension134.ProvideValue(xamlServiceProvider6);
		appThemeBindingExtension2.Dark = dark2;
		XamlServiceProvider xamlServiceProvider7 = new XamlServiceProvider();
		xamlServiceProvider7.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter7, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider7.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(56, 39)));
		BindingBase value11 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension2).ProvideValue((IServiceProvider)xamlServiceProvider7);
		setter7.Value = value11;
		style2.Setters.Add(setter7);
		setter8.Property = VisualElement.BackgroundProperty;
		staticResourceExtension5.Key = "LightControlBackground";
		StaticResourceExtension staticResourceExtension135 = new StaticResourceExtension
		{
			Key = "LightControlBackground"
		};
		XamlServiceProvider xamlServiceProvider8 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = appThemeBindingExtension3;
		array6[1] = setter8;
		array6[2] = style2;
		array6[3] = tripsPage;
		object obj6;
		xamlServiceProvider8.Add(typeFromHandle8, obj6 = new SimpleValueTargetProvider(array6, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope9, nameScope9, nameScope9, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider8.Add(typeof(IReferenceProvider), obj6);
		xamlServiceProvider8.Add(typeof(IRootObjectProvider), obj6);
		xamlServiceProvider8.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 43)));
		object light3 = staticResourceExtension135.ProvideValue(xamlServiceProvider8);
		appThemeBindingExtension3.Light = light3;
		staticResourceExtension6.Key = "DarkControlBackground";
		StaticResourceExtension staticResourceExtension136 = new StaticResourceExtension
		{
			Key = "DarkControlBackground"
		};
		XamlServiceProvider xamlServiceProvider9 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = appThemeBindingExtension3;
		array7[1] = setter8;
		array7[2] = style2;
		array7[3] = tripsPage;
		object obj7;
		xamlServiceProvider9.Add(typeFromHandle9, obj7 = new SimpleValueTargetProvider(array7, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope9, nameScope9, nameScope9, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider9.Add(typeof(IReferenceProvider), obj7);
		xamlServiceProvider9.Add(typeof(IRootObjectProvider), obj7);
		xamlServiceProvider9.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 43)));
		object dark3 = staticResourceExtension136.ProvideValue(xamlServiceProvider9);
		appThemeBindingExtension3.Dark = dark3;
		XamlServiceProvider xamlServiceProvider10 = new XamlServiceProvider();
		xamlServiceProvider10.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter8, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider10.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(57, 43)));
		BindingBase value12 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension3).ProvideValue((IServiceProvider)xamlServiceProvider10);
		setter8.Value = value12;
		style2.Setters.Add(setter8);
		setter9.Property = VisualElement.ShadowProperty;
		shadow.SetValue(Microsoft.Maui.Controls.Shadow.OpacityProperty, 0.15f);
		shadow.SetValue(Microsoft.Maui.Controls.Shadow.RadiusProperty, 8f);
		staticResourceExtension7.Key = "LightShadowColor";
		StaticResourceExtension staticResourceExtension137 = new StaticResourceExtension
		{
			Key = "LightShadowColor"
		};
		XamlServiceProvider xamlServiceProvider11 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 6];
		array8[0] = appThemeBindingExtension4;
		array8[1] = solidColorBrush;
		array8[2] = shadow;
		array8[3] = setter9;
		array8[4] = style2;
		array8[5] = tripsPage;
		object obj8;
		xamlServiceProvider11.Add(typeFromHandle10, obj8 = new SimpleValueTargetProvider(array8, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[8] { nameScope10, nameScope10, nameScope10, nameScope10, nameScope10, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider11.Add(typeof(IReferenceProvider), obj8);
		xamlServiceProvider11.Add(typeof(IRootObjectProvider), obj8);
		xamlServiceProvider11.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 46)));
		object light4 = staticResourceExtension137.ProvideValue(xamlServiceProvider11);
		appThemeBindingExtension4.Light = light4;
		staticResourceExtension8.Key = "DarkShadowColor";
		StaticResourceExtension staticResourceExtension138 = new StaticResourceExtension
		{
			Key = "DarkShadowColor"
		};
		XamlServiceProvider xamlServiceProvider12 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 6];
		array9[0] = appThemeBindingExtension4;
		array9[1] = solidColorBrush;
		array9[2] = shadow;
		array9[3] = setter9;
		array9[4] = style2;
		array9[5] = tripsPage;
		object obj9;
		xamlServiceProvider12.Add(typeFromHandle11, obj9 = new SimpleValueTargetProvider(array9, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[8] { nameScope10, nameScope10, nameScope10, nameScope10, nameScope10, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider12.Add(typeof(IReferenceProvider), obj9);
		xamlServiceProvider12.Add(typeof(IRootObjectProvider), obj9);
		xamlServiceProvider12.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 46)));
		object dark4 = staticResourceExtension138.ProvideValue(xamlServiceProvider12);
		appThemeBindingExtension4.Dark = dark4;
		XamlServiceProvider xamlServiceProvider13 = new XamlServiceProvider();
		xamlServiceProvider13.Add(typeof(IProvideValueTarget), new ValueTargetProvider(solidColorBrush, SolidColorBrush.ColorProperty));
		xamlServiceProvider13.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(63, 46)));
		BindingBase binding13 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension4).ProvideValue((IServiceProvider)xamlServiceProvider13);
		solidColorBrush.SetBinding(SolidColorBrush.ColorProperty, binding13);
		shadow.SetValue(Microsoft.Maui.Controls.Shadow.BrushProperty, solidColorBrush);
		setter9.Value = shadow;
		style2.Setters.Add(setter9);
		setter10.Property = FlexLayout.GrowProperty;
		setter10.Value = "1";
		setter10.Value = 1f;
		style2.Setters.Add(setter10);
		setter11.Property = View.MarginProperty;
		setter11.Value = "5";
		setter11.Value = new Thickness(5.0);
		style2.Setters.Add(setter11);
		tripsPage.Resources.Add("MetricTileStyle", style2);
		setter12.Property = Label.FontSizeProperty;
		staticResourceExtension9.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension139 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider14 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array10 = new object[0 + 3];
		array10[0] = setter12;
		array10[1] = style3;
		array10[2] = tripsPage;
		object obj10;
		xamlServiceProvider14.Add(typeFromHandle12, obj10 = new SimpleValueTargetProvider(array10, typeof(Setter).GetRuntimeProperty("Value"), new NameScope[5] { nameScope13, nameScope13, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider14.Add(typeof(IReferenceProvider), obj10);
		xamlServiceProvider14.Add(typeof(IRootObjectProvider), obj10);
		xamlServiceProvider14.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(74, 41)));
		object value13 = staticResourceExtension139.ProvideValue(xamlServiceProvider14);
		setter12.Value = value13;
		style3.Setters.Add(setter12);
		setter13.Property = Label.TextColorProperty;
		staticResourceExtension10.Key = "LightTextSecondary";
		StaticResourceExtension staticResourceExtension140 = new StaticResourceExtension
		{
			Key = "LightTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider15 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array11 = new object[0 + 4];
		array11[0] = appThemeBindingExtension5;
		array11[1] = setter13;
		array11[2] = style3;
		array11[3] = tripsPage;
		object obj11;
		xamlServiceProvider15.Add(typeFromHandle13, obj11 = new SimpleValueTargetProvider(array11, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope14, nameScope14, nameScope14, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider15.Add(typeof(IReferenceProvider), obj11);
		xamlServiceProvider15.Add(typeof(IRootObjectProvider), obj11);
		xamlServiceProvider15.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 42)));
		object light5 = staticResourceExtension140.ProvideValue(xamlServiceProvider15);
		appThemeBindingExtension5.Light = light5;
		staticResourceExtension11.Key = "DarkTextSecondary";
		StaticResourceExtension staticResourceExtension141 = new StaticResourceExtension
		{
			Key = "DarkTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider16 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array12 = new object[0 + 4];
		array12[0] = appThemeBindingExtension5;
		array12[1] = setter13;
		array12[2] = style3;
		array12[3] = tripsPage;
		object obj12;
		xamlServiceProvider16.Add(typeFromHandle14, obj12 = new SimpleValueTargetProvider(array12, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope14, nameScope14, nameScope14, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider16.Add(typeof(IReferenceProvider), obj12);
		xamlServiceProvider16.Add(typeof(IRootObjectProvider), obj12);
		xamlServiceProvider16.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 42)));
		object dark5 = staticResourceExtension141.ProvideValue(xamlServiceProvider16);
		appThemeBindingExtension5.Dark = dark5;
		XamlServiceProvider xamlServiceProvider17 = new XamlServiceProvider();
		xamlServiceProvider17.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter13, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider17.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(75, 42)));
		BindingBase value14 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension5).ProvideValue((IServiceProvider)xamlServiceProvider17);
		setter13.Value = value14;
		style3.Setters.Add(setter13);
		setter14.Property = Label.LineBreakModeProperty;
		setter14.Value = "WordWrap";
		setter14.Value = LineBreakMode.WordWrap;
		style3.Setters.Add(setter14);
		tripsPage.Resources.Add("MetricTitleStyle", style3);
		setter15.Property = Label.FontSizeProperty;
		staticResourceExtension12.Key = "TitleFontSize";
		StaticResourceExtension staticResourceExtension142 = new StaticResourceExtension
		{
			Key = "TitleFontSize"
		};
		XamlServiceProvider xamlServiceProvider18 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IProvideValueTarget);
		object[] array13 = new object[0 + 3];
		array13[0] = setter15;
		array13[1] = style4;
		array13[2] = tripsPage;
		object obj13;
		xamlServiceProvider18.Add(typeFromHandle15, obj13 = new SimpleValueTargetProvider(array13, typeof(Setter).GetRuntimeProperty("Value"), new NameScope[5] { nameScope16, nameScope16, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider18.Add(typeof(IReferenceProvider), obj13);
		xamlServiceProvider18.Add(typeof(IRootObjectProvider), obj13);
		xamlServiceProvider18.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(81, 41)));
		object value15 = staticResourceExtension142.ProvideValue(xamlServiceProvider18);
		setter15.Value = value15;
		style4.Setters.Add(setter15);
		setter16.Property = Label.FontAttributesProperty;
		setter16.Value = "Bold";
		setter16.Value = FontAttributes.Bold;
		style4.Setters.Add(setter16);
		setter17.Property = Label.TextColorProperty;
		staticResourceExtension13.Key = "LightTextPrimary";
		StaticResourceExtension staticResourceExtension143 = new StaticResourceExtension
		{
			Key = "LightTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider19 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array14 = new object[0 + 4];
		array14[0] = appThemeBindingExtension6;
		array14[1] = setter17;
		array14[2] = style4;
		array14[3] = tripsPage;
		object obj14;
		xamlServiceProvider19.Add(typeFromHandle16, obj14 = new SimpleValueTargetProvider(array14, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope18, nameScope18, nameScope18, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider19.Add(typeof(IReferenceProvider), obj14);
		xamlServiceProvider19.Add(typeof(IRootObjectProvider), obj14);
		xamlServiceProvider19.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 42)));
		object light6 = staticResourceExtension143.ProvideValue(xamlServiceProvider19);
		appThemeBindingExtension6.Light = light6;
		staticResourceExtension14.Key = "DarkTextPrimary";
		StaticResourceExtension staticResourceExtension144 = new StaticResourceExtension
		{
			Key = "DarkTextPrimary"
		};
		XamlServiceProvider xamlServiceProvider20 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array15 = new object[0 + 4];
		array15[0] = appThemeBindingExtension6;
		array15[1] = setter17;
		array15[2] = style4;
		array15[3] = tripsPage;
		object obj15;
		xamlServiceProvider20.Add(typeFromHandle17, obj15 = new SimpleValueTargetProvider(array15, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope18, nameScope18, nameScope18, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider20.Add(typeof(IReferenceProvider), obj15);
		xamlServiceProvider20.Add(typeof(IRootObjectProvider), obj15);
		xamlServiceProvider20.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 42)));
		object dark6 = staticResourceExtension144.ProvideValue(xamlServiceProvider20);
		appThemeBindingExtension6.Dark = dark6;
		XamlServiceProvider xamlServiceProvider21 = new XamlServiceProvider();
		xamlServiceProvider21.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter17, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider21.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(83, 42)));
		BindingBase value16 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension6).ProvideValue((IServiceProvider)xamlServiceProvider21);
		setter17.Value = value16;
		style4.Setters.Add(setter17);
		tripsPage.Resources.Add("MetricValueStyle", style4);
		setter18.Property = Label.FontSizeProperty;
		staticResourceExtension15.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension145 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider22 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array16 = new object[0 + 3];
		array16[0] = setter18;
		array16[1] = style5;
		array16[2] = tripsPage;
		object obj16;
		xamlServiceProvider22.Add(typeFromHandle18, obj16 = new SimpleValueTargetProvider(array16, typeof(Setter).GetRuntimeProperty("Value"), new NameScope[5] { nameScope19, nameScope19, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider22.Add(typeof(IReferenceProvider), obj16);
		xamlServiceProvider22.Add(typeof(IRootObjectProvider), obj16);
		xamlServiceProvider22.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(88, 41)));
		object value17 = staticResourceExtension145.ProvideValue(xamlServiceProvider22);
		setter18.Value = value17;
		style5.Setters.Add(setter18);
		setter19.Property = Label.TextColorProperty;
		staticResourceExtension16.Key = "LightTextSecondary";
		StaticResourceExtension staticResourceExtension146 = new StaticResourceExtension
		{
			Key = "LightTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider23 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array17 = new object[0 + 4];
		array17[0] = appThemeBindingExtension7;
		array17[1] = setter19;
		array17[2] = style5;
		array17[3] = tripsPage;
		object obj17;
		xamlServiceProvider23.Add(typeFromHandle19, obj17 = new SimpleValueTargetProvider(array17, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope20, nameScope20, nameScope20, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider23.Add(typeof(IReferenceProvider), obj17);
		xamlServiceProvider23.Add(typeof(IRootObjectProvider), obj17);
		xamlServiceProvider23.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 42)));
		object light7 = staticResourceExtension146.ProvideValue(xamlServiceProvider23);
		appThemeBindingExtension7.Light = light7;
		staticResourceExtension17.Key = "DarkTextSecondary";
		StaticResourceExtension staticResourceExtension147 = new StaticResourceExtension
		{
			Key = "DarkTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider24 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IProvideValueTarget);
		object[] array18 = new object[0 + 4];
		array18[0] = appThemeBindingExtension7;
		array18[1] = setter19;
		array18[2] = style5;
		array18[3] = tripsPage;
		object obj18;
		xamlServiceProvider24.Add(typeFromHandle20, obj18 = new SimpleValueTargetProvider(array18, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope20, nameScope20, nameScope20, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider24.Add(typeof(IReferenceProvider), obj18);
		xamlServiceProvider24.Add(typeof(IRootObjectProvider), obj18);
		xamlServiceProvider24.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 42)));
		object dark7 = staticResourceExtension147.ProvideValue(xamlServiceProvider24);
		appThemeBindingExtension7.Dark = dark7;
		XamlServiceProvider xamlServiceProvider25 = new XamlServiceProvider();
		xamlServiceProvider25.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter19, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider25.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(89, 42)));
		BindingBase value18 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension7).ProvideValue((IServiceProvider)xamlServiceProvider25);
		setter19.Value = value18;
		style5.Setters.Add(setter19);
		tripsPage.Resources.Add("MetricUnitStyle", style5);
		setter20.Property = Label.FontSizeProperty;
		staticResourceExtension18.Key = "SubheaderFontSize";
		StaticResourceExtension staticResourceExtension148 = new StaticResourceExtension
		{
			Key = "SubheaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider26 = new XamlServiceProvider();
		Type? typeFromHandle21 = typeof(IProvideValueTarget);
		object[] array19 = new object[0 + 3];
		array19[0] = setter20;
		array19[1] = style6;
		array19[2] = tripsPage;
		object obj19;
		xamlServiceProvider26.Add(typeFromHandle21, obj19 = new SimpleValueTargetProvider(array19, typeof(Setter).GetRuntimeProperty("Value"), new NameScope[5] { nameScope21, nameScope21, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider26.Add(typeof(IReferenceProvider), obj19);
		xamlServiceProvider26.Add(typeof(IRootObjectProvider), obj19);
		xamlServiceProvider26.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(94, 41)));
		object value19 = staticResourceExtension148.ProvideValue(xamlServiceProvider26);
		setter20.Value = value19;
		style6.Setters.Add(setter20);
		setter21.Property = Label.VerticalTextAlignmentProperty;
		setter21.Value = "Center";
		setter21.Value = TextAlignment.Center;
		style6.Setters.Add(setter21);
		setter22.Property = View.MarginProperty;
		setter22.Value = "0,0,8,0";
		setter22.Value = new Thickness(0.0, 0.0, 8.0, 0.0);
		style6.Setters.Add(setter22);
		setter23.Property = Label.TextColorProperty;
		staticResourceExtension19.Key = "LightTextSecondary";
		StaticResourceExtension staticResourceExtension149 = new StaticResourceExtension
		{
			Key = "LightTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider27 = new XamlServiceProvider();
		Type? typeFromHandle22 = typeof(IProvideValueTarget);
		object[] array20 = new object[0 + 4];
		array20[0] = appThemeBindingExtension8;
		array20[1] = setter23;
		array20[2] = style6;
		array20[3] = tripsPage;
		object obj20;
		xamlServiceProvider27.Add(typeFromHandle22, obj20 = new SimpleValueTargetProvider(array20, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope24, nameScope24, nameScope24, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider27.Add(typeof(IReferenceProvider), obj20);
		xamlServiceProvider27.Add(typeof(IRootObjectProvider), obj20);
		xamlServiceProvider27.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 42)));
		object light8 = staticResourceExtension149.ProvideValue(xamlServiceProvider27);
		appThemeBindingExtension8.Light = light8;
		staticResourceExtension20.Key = "DarkTextSecondary";
		StaticResourceExtension staticResourceExtension150 = new StaticResourceExtension
		{
			Key = "DarkTextSecondary"
		};
		XamlServiceProvider xamlServiceProvider28 = new XamlServiceProvider();
		Type? typeFromHandle23 = typeof(IProvideValueTarget);
		object[] array21 = new object[0 + 4];
		array21[0] = appThemeBindingExtension8;
		array21[1] = setter23;
		array21[2] = style6;
		array21[3] = tripsPage;
		object obj21;
		xamlServiceProvider28.Add(typeFromHandle23, obj21 = new SimpleValueTargetProvider(array21, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope24, nameScope24, nameScope24, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider28.Add(typeof(IReferenceProvider), obj21);
		xamlServiceProvider28.Add(typeof(IRootObjectProvider), obj21);
		xamlServiceProvider28.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 42)));
		object dark8 = staticResourceExtension150.ProvideValue(xamlServiceProvider28);
		appThemeBindingExtension8.Dark = dark8;
		XamlServiceProvider xamlServiceProvider29 = new XamlServiceProvider();
		xamlServiceProvider29.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter23, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider29.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(97, 42)));
		BindingBase value20 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension8).ProvideValue((IServiceProvider)xamlServiceProvider29);
		setter23.Value = value20;
		style6.Setters.Add(setter23);
		tripsPage.Resources.Add("MetricIconStyle", style6);
		staticResourceExtension21.Key = "MetricTileStyle";
		StaticResourceExtension staticResourceExtension151 = new StaticResourceExtension
		{
			Key = "MetricTileStyle"
		};
		XamlServiceProvider xamlServiceProvider30 = new XamlServiceProvider();
		Type? typeFromHandle24 = typeof(IProvideValueTarget);
		object[] array22 = new object[0 + 2];
		array22[0] = style7;
		array22[1] = tripsPage;
		object obj22;
		xamlServiceProvider30.Add(typeFromHandle24, obj22 = new SimpleValueTargetProvider(array22, typeof(Style).GetRuntimeProperty("BasedOn"), new NameScope[4] { nameScope25, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider30.Add(typeof(IReferenceProvider), obj22);
		xamlServiceProvider30.Add(typeof(IRootObjectProvider), obj22);
		xamlServiceProvider30.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(103, 13)));
		object basedOn = staticResourceExtension151.ProvideValue(xamlServiceProvider30);
		style7.BasedOn = (Style)basedOn;
		setter24.Property = Border.StrokeProperty;
		staticResourceExtension22.Key = "LightInfo";
		StaticResourceExtension staticResourceExtension152 = new StaticResourceExtension
		{
			Key = "LightInfo"
		};
		XamlServiceProvider xamlServiceProvider31 = new XamlServiceProvider();
		Type? typeFromHandle25 = typeof(IProvideValueTarget);
		object[] array23 = new object[0 + 4];
		array23[0] = appThemeBindingExtension9;
		array23[1] = setter24;
		array23[2] = style7;
		array23[3] = tripsPage;
		object obj23;
		xamlServiceProvider31.Add(typeFromHandle25, obj23 = new SimpleValueTargetProvider(array23, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope26, nameScope26, nameScope26, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider31.Add(typeof(IReferenceProvider), obj23);
		xamlServiceProvider31.Add(typeof(IRootObjectProvider), obj23);
		xamlServiceProvider31.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 39)));
		object light9 = staticResourceExtension152.ProvideValue(xamlServiceProvider31);
		appThemeBindingExtension9.Light = light9;
		staticResourceExtension23.Key = "DarkInfo";
		StaticResourceExtension staticResourceExtension153 = new StaticResourceExtension
		{
			Key = "DarkInfo"
		};
		XamlServiceProvider xamlServiceProvider32 = new XamlServiceProvider();
		Type? typeFromHandle26 = typeof(IProvideValueTarget);
		object[] array24 = new object[0 + 4];
		array24[0] = appThemeBindingExtension9;
		array24[1] = setter24;
		array24[2] = style7;
		array24[3] = tripsPage;
		object obj24;
		xamlServiceProvider32.Add(typeFromHandle26, obj24 = new SimpleValueTargetProvider(array24, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope26, nameScope26, nameScope26, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider32.Add(typeof(IReferenceProvider), obj24);
		xamlServiceProvider32.Add(typeof(IRootObjectProvider), obj24);
		xamlServiceProvider32.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 39)));
		object dark9 = staticResourceExtension153.ProvideValue(xamlServiceProvider32);
		appThemeBindingExtension9.Dark = dark9;
		XamlServiceProvider xamlServiceProvider33 = new XamlServiceProvider();
		xamlServiceProvider33.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter24, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider33.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(105, 39)));
		BindingBase value21 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension9).ProvideValue((IServiceProvider)xamlServiceProvider33);
		setter24.Value = value21;
		style7.Setters.Add(setter24);
		tripsPage.Resources.Add("MetricTileAccentEV", style7);
		staticResourceExtension24.Key = "MetricTileStyle";
		StaticResourceExtension staticResourceExtension154 = new StaticResourceExtension
		{
			Key = "MetricTileStyle"
		};
		XamlServiceProvider xamlServiceProvider34 = new XamlServiceProvider();
		Type? typeFromHandle27 = typeof(IProvideValueTarget);
		object[] array25 = new object[0 + 2];
		array25[0] = style8;
		array25[1] = tripsPage;
		object obj25;
		xamlServiceProvider34.Add(typeFromHandle27, obj25 = new SimpleValueTargetProvider(array25, typeof(Style).GetRuntimeProperty("BasedOn"), new NameScope[4] { nameScope27, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider34.Add(typeof(IReferenceProvider), obj25);
		xamlServiceProvider34.Add(typeof(IRootObjectProvider), obj25);
		xamlServiceProvider34.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(109, 13)));
		object basedOn2 = staticResourceExtension154.ProvideValue(xamlServiceProvider34);
		style8.BasedOn = (Style)basedOn2;
		setter25.Property = Border.StrokeProperty;
		staticResourceExtension25.Key = "LightWarning";
		StaticResourceExtension staticResourceExtension155 = new StaticResourceExtension
		{
			Key = "LightWarning"
		};
		XamlServiceProvider xamlServiceProvider35 = new XamlServiceProvider();
		Type? typeFromHandle28 = typeof(IProvideValueTarget);
		object[] array26 = new object[0 + 4];
		array26[0] = appThemeBindingExtension10;
		array26[1] = setter25;
		array26[2] = style8;
		array26[3] = tripsPage;
		object obj26;
		xamlServiceProvider35.Add(typeFromHandle28, obj26 = new SimpleValueTargetProvider(array26, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[6] { nameScope28, nameScope28, nameScope28, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider35.Add(typeof(IReferenceProvider), obj26);
		xamlServiceProvider35.Add(typeof(IRootObjectProvider), obj26);
		xamlServiceProvider35.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 39)));
		object light10 = staticResourceExtension155.ProvideValue(xamlServiceProvider35);
		appThemeBindingExtension10.Light = light10;
		staticResourceExtension26.Key = "DarkWarning";
		StaticResourceExtension staticResourceExtension156 = new StaticResourceExtension
		{
			Key = "DarkWarning"
		};
		XamlServiceProvider xamlServiceProvider36 = new XamlServiceProvider();
		Type? typeFromHandle29 = typeof(IProvideValueTarget);
		object[] array27 = new object[0 + 4];
		array27[0] = appThemeBindingExtension10;
		array27[1] = setter25;
		array27[2] = style8;
		array27[3] = tripsPage;
		object obj27;
		xamlServiceProvider36.Add(typeFromHandle29, obj27 = new SimpleValueTargetProvider(array27, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[6] { nameScope28, nameScope28, nameScope28, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider36.Add(typeof(IReferenceProvider), obj27);
		xamlServiceProvider36.Add(typeof(IRootObjectProvider), obj27);
		xamlServiceProvider36.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 39)));
		object dark10 = staticResourceExtension156.ProvideValue(xamlServiceProvider36);
		appThemeBindingExtension10.Dark = dark10;
		XamlServiceProvider xamlServiceProvider37 = new XamlServiceProvider();
		xamlServiceProvider37.Add(typeof(IProvideValueTarget), new ValueTargetProvider(setter25, typeof(Setter).GetRuntimeProperty("Value")));
		xamlServiceProvider37.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(111, 39)));
		BindingBase value22 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension10).ProvideValue((IServiceProvider)xamlServiceProvider37);
		setter25.Value = value22;
		style8.Setters.Add(setter25);
		tripsPage.Resources.Add("MetricTileAccentFuel", style8);
		tripsPage.Resources.Add("MmToKm", value4);
		tripsPage.Resources.Add("UlToL", value5);
		tripsPage.Resources.Add("MWhToKWh", value6);
		tripsPage.Resources.Add("UnixDateToLocalConverter", value7);
		tripsPage.Resources.Add("TicksToHHmmConverter", value8);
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
		NameScope _scope66 = nameScope2;
		NameScope _scope67 = nameScope2;
		NameScope _scope68 = nameScope2;
		NameScope _scope69 = nameScope3;
		NameScope _scope70 = nameScope3;
		NameScope _scope71 = nameScope3;
		NameScope _scope72 = nameScope4;
		NameScope _scope73 = nameScope4;
		NameScope _scope74 = nameScope4;
		NameScope _scope75 = nameScope4;
		NameScope _scope76 = nameScope4;
		NameScope _scope77 = nameScope4;
		NameScope _scope78 = nameScope4;
		NameScope _scope79 = nameScope;
		NameScope _scope80 = nameScope;
		NameScope _scope81 = nameScope;
		NameScope _scope82 = nameScope5;
		NameScope _scope83 = nameScope5;
		NameScope _scope84 = nameScope5;
		NameScope _scope85 = nameScope5;
		NameScope _scope86 = nameScope6;
		NameScope _scope87 = nameScope6;
		NameScope _scope88 = nameScope6;
		NameScope _scope89 = nameScope7;
		NameScope _scope90 = nameScope7;
		NameScope _scope91 = nameScope7;
		NameScope _scope92 = nameScope8;
		NameScope _scope93 = nameScope8;
		NameScope _scope94 = nameScope8;
		NameScope _scope95 = nameScope8;
		NameScope _scope96 = nameScope8;
		NameScope _scope97 = nameScope8;
		NameScope _scope98 = nameScope8;
		NameScope _scope99 = nameScope9;
		NameScope _scope100 = nameScope9;
		NameScope _scope101 = nameScope9;
		NameScope _scope102 = nameScope9;
		NameScope _scope103 = nameScope9;
		NameScope _scope104 = nameScope9;
		NameScope _scope105 = nameScope9;
		NameScope _scope106 = nameScope10;
		NameScope _scope107 = nameScope10;
		NameScope _scope108 = nameScope10;
		NameScope _scope109 = nameScope10;
		NameScope _scope110 = nameScope10;
		NameScope _scope111 = nameScope10;
		NameScope _scope112 = nameScope10;
		NameScope _scope113 = nameScope10;
		NameScope _scope114 = nameScope10;
		NameScope _scope115 = nameScope10;
		NameScope _scope116 = nameScope10;
		NameScope _scope117 = nameScope11;
		NameScope _scope118 = nameScope11;
		NameScope _scope119 = nameScope11;
		NameScope _scope120 = nameScope12;
		NameScope _scope121 = nameScope12;
		NameScope _scope122 = nameScope12;
		NameScope _scope123 = nameScope;
		NameScope _scope124 = nameScope;
		NameScope _scope125 = nameScope;
		NameScope _scope126 = nameScope13;
		NameScope _scope127 = nameScope13;
		NameScope _scope128 = nameScope13;
		NameScope _scope129 = nameScope13;
		NameScope _scope130 = nameScope14;
		NameScope _scope131 = nameScope14;
		NameScope _scope132 = nameScope14;
		NameScope _scope133 = nameScope14;
		NameScope _scope134 = nameScope14;
		NameScope _scope135 = nameScope14;
		NameScope _scope136 = nameScope14;
		NameScope _scope137 = nameScope15;
		NameScope _scope138 = nameScope15;
		NameScope _scope139 = nameScope15;
		NameScope _scope140 = nameScope;
		NameScope _scope141 = nameScope;
		NameScope _scope142 = nameScope;
		NameScope _scope143 = nameScope16;
		NameScope _scope144 = nameScope16;
		NameScope _scope145 = nameScope16;
		NameScope _scope146 = nameScope16;
		NameScope _scope147 = nameScope17;
		NameScope _scope148 = nameScope17;
		NameScope _scope149 = nameScope17;
		NameScope _scope150 = nameScope18;
		NameScope _scope151 = nameScope18;
		NameScope _scope152 = nameScope18;
		NameScope _scope153 = nameScope18;
		NameScope _scope154 = nameScope18;
		NameScope _scope155 = nameScope18;
		NameScope _scope156 = nameScope18;
		NameScope _scope157 = nameScope;
		NameScope _scope158 = nameScope;
		NameScope _scope159 = nameScope;
		NameScope _scope160 = nameScope19;
		NameScope _scope161 = nameScope19;
		NameScope _scope162 = nameScope19;
		NameScope _scope163 = nameScope19;
		NameScope _scope164 = nameScope20;
		NameScope _scope165 = nameScope20;
		NameScope _scope166 = nameScope20;
		NameScope _scope167 = nameScope20;
		NameScope _scope168 = nameScope20;
		NameScope _scope169 = nameScope20;
		NameScope _scope170 = nameScope20;
		NameScope _scope171 = nameScope;
		NameScope _scope172 = nameScope;
		NameScope _scope173 = nameScope;
		NameScope _scope174 = nameScope21;
		NameScope _scope175 = nameScope21;
		NameScope _scope176 = nameScope21;
		NameScope _scope177 = nameScope21;
		NameScope _scope178 = nameScope22;
		NameScope _scope179 = nameScope22;
		NameScope _scope180 = nameScope22;
		NameScope _scope181 = nameScope23;
		NameScope _scope182 = nameScope23;
		NameScope _scope183 = nameScope23;
		NameScope _scope184 = nameScope24;
		NameScope _scope185 = nameScope24;
		NameScope _scope186 = nameScope24;
		NameScope _scope187 = nameScope24;
		NameScope _scope188 = nameScope24;
		NameScope _scope189 = nameScope24;
		NameScope _scope190 = nameScope24;
		NameScope _scope191 = nameScope;
		NameScope _scope192 = nameScope;
		NameScope _scope193 = nameScope25;
		NameScope _scope194 = nameScope25;
		NameScope _scope195 = nameScope;
		NameScope _scope196 = nameScope26;
		NameScope _scope197 = nameScope26;
		NameScope _scope198 = nameScope26;
		NameScope _scope199 = nameScope26;
		NameScope _scope200 = nameScope26;
		NameScope _scope201 = nameScope26;
		NameScope _scope202 = nameScope26;
		NameScope _scope203 = nameScope;
		NameScope _scope204 = nameScope;
		NameScope _scope205 = nameScope27;
		NameScope _scope206 = nameScope27;
		NameScope _scope207 = nameScope;
		NameScope _scope208 = nameScope28;
		NameScope _scope209 = nameScope28;
		NameScope _scope210 = nameScope28;
		NameScope _scope211 = nameScope28;
		NameScope _scope212 = nameScope28;
		NameScope _scope213 = nameScope28;
		NameScope _scope214 = nameScope28;
		NameScope _scope215 = nameScope;
		NameScope _scope216 = nameScope;
		NameScope _scope217 = nameScope;
		NameScope _scope218 = nameScope;
		NameScope _scope219 = nameScope;
		NameScope _scope220 = nameScope;
		NameScope _scope221 = nameScope;
		NameScope _scope222 = nameScope;
		NameScope _scope223 = nameScope;
		NameScope _scope224 = nameScope;
		NameScope _scope225 = nameScope;
		NameScope _scope226 = nameScope;
		NameScope _scope227 = nameScope;
		NameScope _scope228 = nameScope;
		NameScope _scope229 = nameScope;
		NameScope _scope230 = nameScope;
		NameScope _scope231 = nameScope;
		NameScope _scope232 = nameScope;
		NameScope _scope233 = nameScope;
		NameScope _scope234 = nameScope;
		NameScope _scope235 = nameScope;
		NameScope _scope236 = nameScope;
		NameScope _scope237 = nameScope;
		NameScope _scope238 = nameScope;
		NameScope _scope239 = nameScope;
		NameScope _scope240 = nameScope;
		NameScope _scope241 = nameScope;
		NameScope _scope242 = nameScope;
		NameScope _scope243 = nameScope;
		NameScope _scope244 = nameScope;
		NameScope _scope245 = nameScope;
		NameScope _scope246 = nameScope;
		NameScope _scope247 = nameScope;
		NameScope _scope248 = nameScope;
		NameScope _scope249 = nameScope;
		NameScope _scope250 = nameScope;
		NameScope _scope251 = nameScope;
		NameScope _scope252 = nameScope;
		NameScope _scope253 = nameScope;
		NameScope _scope254 = nameScope;
		NameScope _scope255 = nameScope;
		NameScope _scope256 = nameScope;
		NameScope _scope257 = nameScope;
		NameScope _scope258 = nameScope;
		NameScope _scope259 = nameScope;
		NameScope _scope260 = nameScope;
		NameScope _scope261 = nameScope;
		NameScope _scope262 = nameScope;
		NameScope _scope263 = nameScope;
		NameScope _scope264 = nameScope;
		NameScope _scope265 = nameScope;
		NameScope _scope266 = nameScope;
		NameScope _scope267 = nameScope;
		NameScope _scope268 = nameScope;
		NameScope _scope269 = nameScope;
		NameScope _scope270 = nameScope;
		NameScope _scope271 = nameScope;
		NameScope _scope272 = nameScope;
		NameScope _scope273 = nameScope;
		NameScope _scope274 = nameScope;
		NameScope _scope275 = nameScope;
		NameScope _scope276 = nameScope;
		NameScope _scope277 = nameScope;
		NameScope _scope278 = nameScope;
		NameScope _scope279 = nameScope;
		NameScope _scope280 = nameScope;
		NameScope _scope281 = nameScope;
		NameScope _scope282 = nameScope;
		NameScope _scope283 = nameScope;
		NameScope _scope284 = nameScope;
		NameScope _scope285 = nameScope;
		NameScope _scope286 = nameScope;
		NameScope _scope287 = nameScope;
		NameScope _scope288 = nameScope;
		NameScope _scope289 = nameScope;
		NameScope _scope290 = nameScope;
		NameScope _scope291 = nameScope;
		NameScope _scope292 = nameScope;
		NameScope _scope293 = nameScope;
		NameScope _scope294 = nameScope;
		NameScope _scope295 = nameScope;
		NameScope _scope296 = nameScope;
		NameScope _scope297 = nameScope;
		NameScope _scope298 = nameScope;
		NameScope _scope299 = nameScope;
		NameScope _scope300 = nameScope;
		NameScope _scope301 = nameScope;
		NameScope _scope302 = nameScope;
		NameScope _scope303 = nameScope;
		NameScope _scope304 = nameScope;
		NameScope _scope305 = nameScope;
		NameScope _scope306 = nameScope;
		NameScope _scope307 = nameScope;
		NameScope _scope308 = nameScope;
		NameScope _scope309 = nameScope;
		NameScope _scope310 = nameScope;
		NameScope _scope311 = nameScope;
		NameScope _scope312 = nameScope;
		NameScope _scope313 = nameScope;
		NameScope _scope314 = nameScope;
		NameScope _scope315 = nameScope;
		NameScope _scope316 = nameScope;
		NameScope _scope317 = nameScope;
		NameScope _scope318 = nameScope;
		NameScope _scope319 = nameScope;
		NameScope _scope320 = nameScope;
		NameScope _scope321 = nameScope;
		NameScope _scope322 = nameScope;
		NameScope _scope323 = nameScope;
		NameScope _scope324 = nameScope;
		NameScope _scope325 = nameScope;
		NameScope _scope326 = nameScope;
		NameScope _scope327 = nameScope;
		NameScope _scope328 = nameScope;
		NameScope _scope329 = nameScope;
		NameScope _scope330 = nameScope;
		NameScope _scope331 = nameScope;
		NameScope _scope332 = nameScope;
		NameScope _scope333 = nameScope;
		NameScope _scope334 = nameScope;
		NameScope _scope335 = nameScope;
		NameScope _scope336 = nameScope;
		NameScope _scope337 = nameScope;
		NameScope _scope338 = nameScope;
		NameScope _scope339 = nameScope;
		NameScope _scope340 = nameScope;
		NameScope _scope341 = nameScope;
		NameScope _scope342 = nameScope;
		NameScope _scope343 = nameScope;
		NameScope _scope344 = nameScope;
		NameScope _scope345 = nameScope;
		NameScope _scope346 = nameScope;
		NameScope _scope347 = nameScope;
		NameScope _scope348 = nameScope;
		NameScope _scope349 = nameScope;
		NameScope _scope350 = nameScope;
		NameScope _scope351 = nameScope;
		NameScope _scope352 = nameScope;
		NameScope _scope353 = nameScope;
		NameScope _scope354 = nameScope;
		NameScope _scope355 = nameScope;
		NameScope _scope356 = nameScope;
		NameScope _scope357 = nameScope;
		NameScope _scope358 = nameScope;
		NameScope _scope359 = nameScope;
		NameScope _scope360 = nameScope;
		NameScope _scope361 = nameScope;
		NameScope _scope362 = nameScope;
		NameScope _scope363 = nameScope;
		NameScope _scope364 = nameScope;
		NameScope _scope365 = nameScope;
		NameScope _scope366 = nameScope;
		NameScope _scope367 = nameScope;
		NameScope _scope368 = nameScope;
		NameScope _scope369 = nameScope;
		NameScope _scope370 = nameScope;
		NameScope _scope371 = nameScope;
		NameScope _scope372 = nameScope;
		NameScope _scope373 = nameScope;
		NameScope _scope374 = nameScope;
		NameScope _scope375 = nameScope;
		NameScope _scope376 = nameScope;
		NameScope _scope377 = nameScope;
		NameScope _scope378 = nameScope;
		NameScope _scope379 = nameScope;
		NameScope _scope380 = nameScope;
		NameScope _scope381 = nameScope;
		NameScope _scope382 = nameScope;
		NameScope _scope383 = nameScope;
		NameScope _scope384 = nameScope;
		NameScope _scope385 = nameScope;
		NameScope _scope386 = nameScope;
		NameScope _scope387 = nameScope;
		NameScope _scope388 = nameScope;
		NameScope _scope389 = nameScope;
		NameScope _scope390 = nameScope;
		NameScope _scope391 = nameScope;
		NameScope _scope392 = nameScope;
		NameScope _scope393 = nameScope;
		NameScope _scope394 = nameScope;
		NameScope _scope395 = nameScope;
		NameScope _scope396 = nameScope;
		NameScope _scope397 = nameScope;
		NameScope _scope398 = nameScope;
		NameScope _scope399 = nameScope;
		NameScope _scope400 = nameScope;
		NameScope _scope401 = nameScope;
		NameScope _scope402 = nameScope;
		NameScope _scope403 = nameScope;
		NameScope _scope404 = nameScope;
		NameScope _scope405 = nameScope;
		NameScope _scope406 = nameScope;
		NameScope _scope407 = nameScope;
		NameScope _scope408 = nameScope;
		NameScope _scope409 = nameScope;
		NameScope _scope410 = nameScope;
		NameScope _scope411 = nameScope;
		NameScope _scope412 = nameScope;
		NameScope _scope413 = nameScope;
		NameScope _scope414 = nameScope;
		NameScope _scope415 = nameScope;
		NameScope _scope416 = nameScope;
		NameScope _scope417 = nameScope;
		NameScope _scope418 = nameScope;
		NameScope _scope419 = nameScope;
		NameScope _scope420 = nameScope;
		NameScope _scope421 = nameScope;
		NameScope _scope422 = nameScope;
		NameScope _scope423 = nameScope;
		NameScope _scope424 = nameScope;
		NameScope _scope425 = nameScope;
		NameScope _scope426 = nameScope;
		NameScope _scope427 = nameScope;
		NameScope _scope428 = nameScope;
		NameScope _scope429 = nameScope;
		NameScope _scope430 = nameScope;
		NameScope _scope431 = nameScope;
		NameScope _scope432 = nameScope;
		NameScope _scope433 = nameScope;
		NameScope _scope434 = nameScope;
		NameScope _scope435 = nameScope;
		NameScope _scope436 = nameScope;
		NameScope _scope437 = nameScope;
		NameScope _scope438 = nameScope;
		NameScope _scope439 = nameScope;
		NameScope _scope440 = nameScope;
		NameScope _scope441 = nameScope;
		NameScope _scope442 = nameScope;
		NameScope _scope443 = nameScope;
		NameScope _scope444 = nameScope;
		NameScope _scope445 = nameScope;
		NameScope _scope446 = nameScope;
		NameScope _scope447 = nameScope;
		NameScope _scope448 = nameScope;
		NameScope _scope449 = nameScope;
		NameScope _scope450 = nameScope;
		NameScope _scope451 = nameScope;
		NameScope _scope452 = nameScope;
		NameScope _scope453 = nameScope;
		NameScope _scope454 = nameScope;
		NameScope _scope455 = nameScope;
		NameScope _scope456 = nameScope;
		NameScope _scope457 = nameScope;
		NameScope _scope458 = nameScope;
		NameScope _scope459 = nameScope;
		NameScope _scope460 = nameScope;
		NameScope _scope461 = nameScope;
		NameScope _scope462 = nameScope;
		NameScope _scope463 = nameScope;
		NameScope _scope464 = nameScope;
		NameScope _scope465 = nameScope;
		NameScope _scope466 = nameScope;
		NameScope _scope467 = nameScope;
		NameScope _scope468 = nameScope;
		NameScope _scope469 = nameScope;
		NameScope _scope470 = nameScope;
		NameScope _scope471 = nameScope;
		NameScope _scope472 = nameScope;
		NameScope _scope473 = nameScope;
		NameScope _scope474 = nameScope;
		NameScope _scope475 = nameScope;
		NameScope _scope476 = nameScope;
		NameScope _scope477 = nameScope;
		NameScope _scope478 = nameScope;
		NameScope _scope479 = nameScope;
		NameScope _scope480 = nameScope;
		NameScope _scope481 = nameScope;
		NameScope _scope482 = nameScope;
		NameScope _scope483 = nameScope;
		NameScope _scope484 = nameScope;
		NameScope _scope485 = nameScope;
		NameScope _scope486 = nameScope;
		NameScope _scope487 = nameScope;
		NameScope _scope488 = nameScope;
		NameScope _scope489 = nameScope;
		NameScope _scope490 = nameScope;
		NameScope _scope491 = nameScope;
		NameScope _scope492 = nameScope;
		NameScope _scope493 = nameScope;
		NameScope _scope494 = nameScope;
		NameScope _scope495 = nameScope;
		NameScope _scope496 = nameScope;
		NameScope _scope497 = nameScope;
		NameScope _scope498 = nameScope;
		NameScope _scope499 = nameScope;
		NameScope _scope500 = nameScope;
		NameScope _scope501 = nameScope;
		NameScope _scope502 = nameScope;
		NameScope _scope503 = nameScope;
		NameScope _scope504 = nameScope;
		NameScope _scope505 = nameScope;
		NameScope _scope506 = nameScope;
		NameScope _scope507 = nameScope;
		NameScope _scope508 = nameScope;
		NameScope _scope509 = nameScope;
		NameScope _scope510 = nameScope;
		NameScope _scope511 = nameScope;
		NameScope _scope512 = nameScope;
		NameScope _scope513 = nameScope;
		NameScope _scope514 = nameScope;
		NameScope _scope515 = nameScope;
		NameScope _scope516 = nameScope;
		NameScope _scope517 = nameScope;
		NameScope _scope518 = nameScope;
		NameScope _scope519 = nameScope;
		NameScope _scope520 = nameScope;
		NameScope _scope521 = nameScope;
		NameScope _scope522 = nameScope;
		NameScope _scope523 = nameScope;
		NameScope _scope524 = nameScope;
		NameScope _scope525 = nameScope;
		NameScope _scope526 = nameScope;
		NameScope _scope527 = nameScope;
		NameScope _scope528 = nameScope;
		NameScope _scope529 = nameScope;
		NameScope _scope530 = nameScope;
		NameScope _scope531 = nameScope;
		NameScope _scope532 = nameScope;
		NameScope _scope533 = nameScope;
		NameScope _scope534 = nameScope;
		NameScope _scope535 = nameScope;
		NameScope _scope536 = nameScope;
		NameScope _scope537 = nameScope;
		NameScope _scope538 = nameScope;
		NameScope _scope539 = nameScope;
		NameScope _scope540 = nameScope;
		NameScope _scope541 = nameScope;
		NameScope _scope542 = nameScope;
		NameScope _scope543 = nameScope;
		NameScope _scope544 = nameScope;
		NameScope _scope545 = nameScope;
		NameScope _scope546 = nameScope;
		NameScope _scope547 = nameScope;
		NameScope _scope548 = nameScope;
		NameScope _scope549 = nameScope;
		NameScope _scope550 = nameScope;
		NameScope _scope551 = nameScope;
		NameScope _scope552 = nameScope;
		NameScope _scope553 = nameScope;
		NameScope _scope554 = nameScope;
		NameScope _scope555 = nameScope;
		NameScope _scope556 = nameScope;
		NameScope _scope557 = nameScope;
		NameScope _scope558 = nameScope;
		NameScope _scope559 = nameScope;
		NameScope _scope560 = nameScope;
		NameScope _scope561 = nameScope;
		NameScope _scope562 = nameScope;
		NameScope _scope563 = nameScope;
		NameScope _scope564 = nameScope;
		NameScope _scope565 = nameScope;
		NameScope _scope566 = nameScope;
		NameScope _scope567 = nameScope;
		NameScope _scope568 = nameScope;
		NameScope _scope569 = nameScope;
		NameScope _scope570 = nameScope;
		NameScope _scope571 = nameScope;
		NameScope _scope572 = nameScope;
		NameScope _scope573 = nameScope;
		NameScope _scope574 = nameScope;
		NameScope _scope575 = nameScope;
		NameScope _scope576 = nameScope;
		NameScope _scope577 = nameScope;
		NameScope _scope578 = nameScope;
		NameScope _scope579 = nameScope;
		NameScope _scope580 = nameScope;
		NameScope _scope581 = nameScope;
		NameScope _scope582 = nameScope;
		NameScope _scope583 = nameScope;
		NameScope _scope584 = nameScope;
		NameScope _scope585 = nameScope;
		NameScope _scope586 = nameScope;
		NameScope _scope587 = nameScope;
		NameScope _scope588 = nameScope;
		NameScope _scope589 = nameScope;
		NameScope _scope590 = nameScope;
		NameScope _scope591 = nameScope;
		NameScope _scope592 = nameScope;
		NameScope _scope593 = nameScope;
		NameScope _scope594 = nameScope;
		NameScope _scope595 = nameScope;
		NameScope _scope596 = nameScope;
		NameScope _scope597 = nameScope;
		NameScope _scope598 = nameScope;
		NameScope _scope599 = nameScope;
		NameScope _scope600 = nameScope;
		NameScope _scope601 = nameScope;
		NameScope _scope602 = nameScope;
		NameScope _scope603 = nameScope;
		NameScope _scope604 = nameScope;
		NameScope _scope605 = nameScope;
		NameScope _scope606 = nameScope;
		NameScope _scope607 = nameScope;
		NameScope _scope608 = nameScope;
		NameScope _scope609 = nameScope;
		NameScope _scope610 = nameScope;
		NameScope _scope611 = nameScope;
		NameScope _scope612 = nameScope;
		NameScope _scope613 = nameScope;
		NameScope _scope614 = nameScope;
		NameScope _scope615 = nameScope;
		NameScope _scope616 = nameScope;
		NameScope _scope617 = nameScope;
		NameScope _scope618 = nameScope;
		NameScope _scope619 = nameScope;
		NameScope _scope620 = nameScope;
		NameScope _scope621 = nameScope;
		NameScope _scope622 = nameScope;
		NameScope _scope623 = nameScope;
		NameScope _scope624 = nameScope;
		NameScope _scope625 = nameScope;
		NameScope _scope626 = nameScope;
		NameScope _scope627 = nameScope;
		NameScope _scope628 = nameScope;
		NameScope _scope629 = nameScope;
		NameScope _scope630 = nameScope;
		NameScope _scope631 = nameScope;
		NameScope _scope632 = nameScope;
		NameScope _scope633 = nameScope;
		NameScope _scope634 = nameScope;
		NameScope _scope635 = nameScope;
		NameScope _scope636 = nameScope;
		NameScope _scope637 = nameScope;
		NameScope _scope638 = nameScope;
		NameScope _scope639 = nameScope;
		NameScope _scope640 = nameScope;
		NameScope _scope641 = nameScope;
		NameScope _scope642 = nameScope;
		NameScope _scope643 = nameScope;
		NameScope _scope644 = nameScope;
		NameScope _scope645 = nameScope;
		NameScope _scope646 = nameScope;
		NameScope _scope647 = nameScope;
		NameScope _scope648 = nameScope;
		NameScope _scope649 = nameScope;
		NameScope _scope650 = nameScope;
		NameScope _scope651 = nameScope;
		NameScope _scope652 = nameScope;
		NameScope _scope653 = nameScope;
		NameScope _scope654 = nameScope;
		NameScope _scope655 = nameScope;
		NameScope _scope656 = nameScope;
		NameScope _scope657 = nameScope;
		NameScope _scope658 = nameScope;
		NameScope _scope659 = nameScope;
		NameScope _scope660 = nameScope;
		NameScope _scope661 = nameScope;
		NameScope _scope662 = nameScope;
		NameScope _scope663 = nameScope;
		NameScope _scope664 = nameScope;
		NameScope _scope665 = nameScope;
		NameScope _scope666 = nameScope;
		NameScope _scope667 = nameScope;
		NameScope _scope668 = nameScope;
		NameScope _scope669 = nameScope;
		NameScope _scope670 = nameScope;
		NameScope _scope671 = nameScope;
		NameScope _scope672 = nameScope;
		NameScope _scope673 = nameScope;
		NameScope _scope674 = nameScope;
		NameScope _scope675 = nameScope;
		NameScope _scope676 = nameScope;
		NameScope _scope677 = nameScope;
		NameScope _scope678 = nameScope;
		NameScope _scope679 = nameScope;
		NameScope _scope680 = nameScope;
		NameScope _scope681 = nameScope;
		NameScope _scope682 = nameScope;
		NameScope _scope683 = nameScope;
		NameScope _scope684 = nameScope;
		NameScope _scope685 = nameScope;
		NameScope _scope686 = nameScope;
		NameScope _scope687 = nameScope;
		NameScope _scope688 = nameScope;
		NameScope _scope689 = nameScope;
		NameScope _scope690 = nameScope;
		NameScope _scope691 = nameScope;
		NameScope _scope692 = nameScope;
		NameScope _scope693 = nameScope;
		NameScope _scope694 = nameScope;
		NameScope _scope695 = nameScope;
		NameScope _scope696 = nameScope;
		NameScope _scope697 = nameScope;
		NameScope _scope698 = nameScope;
		NameScope _scope699 = nameScope;
		NameScope _scope700 = nameScope;
		NameScope _scope701 = nameScope;
		NameScope _scope702 = nameScope;
		NameScope _scope703 = nameScope;
		NameScope _scope704 = nameScope;
		NameScope _scope705 = nameScope;
		NameScope _scope706 = nameScope;
		NameScope _scope707 = nameScope;
		NameScope _scope708 = nameScope;
		NameScope _scope709 = nameScope;
		NameScope _scope710 = nameScope;
		NameScope _scope711 = nameScope;
		NameScope _scope712 = nameScope;
		NameScope _scope713 = nameScope;
		NameScope _scope714 = nameScope;
		NameScope _scope715 = nameScope;
		NameScope _scope716 = nameScope;
		NameScope _scope717 = nameScope;
		NameScope _scope718 = nameScope;
		NameScope _scope719 = nameScope;
		NameScope _scope720 = nameScope;
		NameScope _scope721 = nameScope;
		NameScope _scope722 = nameScope;
		NameScope _scope723 = nameScope;
		NameScope _scope724 = nameScope;
		NameScope _scope725 = nameScope;
		NameScope _scope726 = nameScope;
		NameScope _scope727 = nameScope;
		NameScope _scope728 = nameScope;
		NameScope _scope729 = nameScope;
		NameScope _scope730 = nameScope;
		NameScope _scope731 = nameScope;
		NameScope _scope732 = nameScope;
		NameScope _scope733 = nameScope;
		NameScope _scope734 = nameScope;
		NameScope _scope735 = nameScope;
		NameScope _scope736 = nameScope;
		NameScope _scope737 = nameScope;
		NameScope _scope738 = nameScope;
		NameScope _scope739 = nameScope;
		NameScope _scope740 = nameScope;
		NameScope _scope741 = nameScope;
		NameScope _scope742 = nameScope;
		NameScope _scope743 = nameScope;
		NameScope _scope744 = nameScope;
		NameScope _scope745 = nameScope;
		NameScope _scope746 = nameScope;
		NameScope _scope747 = nameScope;
		NameScope _scope748 = nameScope;
		NameScope _scope749 = nameScope;
		NameScope _scope750 = nameScope;
		NameScope _scope751 = nameScope;
		NameScope _scope752 = nameScope;
		NameScope _scope753 = nameScope;
		NameScope _scope754 = nameScope;
		NameScope _scope755 = nameScope;
		NameScope _scope756 = nameScope;
		NameScope _scope757 = nameScope;
		NameScope _scope758 = nameScope;
		NameScope _scope759 = nameScope;
		NameScope _scope760 = nameScope;
		NameScope _scope761 = nameScope;
		NameScope _scope762 = nameScope;
		NameScope _scope763 = nameScope;
		NameScope _scope764 = nameScope;
		NameScope _scope765 = nameScope;
		NameScope _scope766 = nameScope;
		NameScope _scope767 = nameScope;
		NameScope _scope768 = nameScope;
		NameScope _scope769 = nameScope;
		NameScope _scope770 = nameScope;
		NameScope _scope771 = nameScope;
		NameScope _scope772 = nameScope;
		NameScope _scope773 = nameScope;
		NameScope _scope774 = nameScope;
		NameScope _scope775 = nameScope;
		NameScope _scope776 = nameScope;
		NameScope _scope777 = nameScope;
		NameScope _scope778 = nameScope;
		NameScope _scope779 = nameScope;
		NameScope _scope780 = nameScope;
		NameScope _scope781 = nameScope;
		NameScope _scope782 = nameScope;
		NameScope _scope783 = nameScope;
		NameScope _scope784 = nameScope;
		NameScope _scope785 = nameScope;
		NameScope _scope786 = nameScope;
		NameScope _scope787 = nameScope;
		NameScope _scope788 = nameScope;
		NameScope _scope789 = nameScope;
		NameScope _scope790 = nameScope;
		NameScope _scope791 = nameScope;
		NameScope _scope792 = nameScope;
		NameScope _scope793 = nameScope;
		NameScope _scope794 = nameScope;
		NameScope _scope795 = nameScope;
		NameScope _scope796 = nameScope;
		NameScope _scope797 = nameScope;
		NameScope _scope798 = nameScope;
		NameScope _scope799 = nameScope;
		NameScope _scope800 = nameScope;
		NameScope _scope801 = nameScope;
		NameScope _scope802 = nameScope;
		NameScope _scope803 = nameScope;
		NameScope _scope804 = nameScope;
		NameScope _scope805 = nameScope;
		NameScope _scope806 = nameScope;
		NameScope _scope807 = nameScope;
		NameScope _scope808 = nameScope;
		NameScope _scope809 = nameScope;
		NameScope _scope810 = nameScope;
		NameScope _scope811 = nameScope;
		NameScope _scope812 = nameScope;
		NameScope _scope813 = nameScope;
		NameScope _scope814 = nameScope;
		NameScope _scope815 = nameScope;
		NameScope _scope816 = nameScope;
		NameScope _scope817 = nameScope;
		NameScope _scope818 = nameScope;
		NameScope _scope819 = nameScope;
		NameScope _scope820 = nameScope;
		NameScope _scope821 = nameScope;
		NameScope _scope822 = nameScope;
		NameScope _scope823 = nameScope;
		NameScope _scope824 = nameScope;
		NameScope _scope825 = nameScope;
		NameScope _scope826 = nameScope;
		NameScope _scope827 = nameScope;
		NameScope _scope828 = nameScope;
		NameScope _scope829 = nameScope;
		NameScope _scope830 = nameScope;
		NameScope _scope831 = nameScope;
		NameScope _scope832 = nameScope;
		NameScope _scope833 = nameScope;
		NameScope _scope834 = nameScope;
		NameScope _scope835 = nameScope;
		NameScope _scope836 = nameScope;
		NameScope _scope837 = nameScope;
		NameScope _scope838 = nameScope;
		NameScope _scope839 = nameScope;
		NameScope _scope840 = nameScope;
		NameScope _scope841 = nameScope;
		NameScope _scope842 = nameScope;
		NameScope _scope843 = nameScope;
		NameScope _scope844 = nameScope;
		NameScope _scope845 = nameScope;
		NameScope _scope846 = nameScope;
		NameScope _scope847 = nameScope;
		NameScope _scope848 = nameScope;
		NameScope _scope849 = nameScope;
		NameScope _scope850 = nameScope;
		NameScope _scope851 = nameScope;
		NameScope _scope852 = nameScope;
		NameScope _scope853 = nameScope;
		NameScope _scope854 = nameScope;
		NameScope _scope855 = nameScope;
		NameScope _scope856 = nameScope;
		NameScope _scope857 = nameScope;
		NameScope _scope858 = nameScope;
		NameScope _scope859 = nameScope;
		NameScope _scope860 = nameScope;
		NameScope _scope861 = nameScope;
		NameScope _scope862 = nameScope;
		NameScope _scope863 = nameScope;
		NameScope _scope864 = nameScope;
		NameScope _scope865 = nameScope;
		NameScope _scope866 = nameScope;
		NameScope _scope867 = nameScope;
		NameScope _scope868 = nameScope;
		NameScope _scope869 = nameScope;
		NameScope _scope870 = nameScope;
		NameScope _scope871 = nameScope;
		NameScope _scope872 = nameScope;
		NameScope _scope873 = nameScope;
		NameScope _scope874 = nameScope;
		NameScope _scope875 = nameScope;
		NameScope _scope876 = nameScope;
		NameScope _scope877 = nameScope;
		NameScope _scope878 = nameScope;
		NameScope _scope879 = nameScope;
		NameScope _scope880 = nameScope;
		NameScope _scope881 = nameScope;
		NameScope _scope882 = nameScope;
		NameScope _scope883 = nameScope;
		NameScope _scope884 = nameScope;
		NameScope _scope885 = nameScope;
		NameScope _scope886 = nameScope;
		NameScope _scope887 = nameScope;
		NameScope _scope888 = nameScope;
		NameScope _scope889 = nameScope;
		NameScope _scope890 = nameScope;
		NameScope _scope891 = nameScope;
		NameScope _scope892 = nameScope;
		NameScope _scope893 = nameScope;
		NameScope _scope894 = nameScope;
		NameScope _scope895 = nameScope;
		NameScope _scope896 = nameScope;
		NameScope _scope897 = nameScope;
		NameScope _scope898 = nameScope;
		NameScope _scope899 = nameScope;
		NameScope _scope900 = nameScope;
		NameScope _scope901 = nameScope;
		NameScope _scope902 = nameScope;
		NameScope _scope903 = nameScope;
		NameScope _scope904 = nameScope;
		NameScope _scope905 = nameScope;
		NameScope _scope906 = nameScope;
		NameScope _scope907 = nameScope;
		NameScope _scope908 = nameScope;
		NameScope _scope909 = nameScope;
		NameScope _scope910 = nameScope;
		NameScope _scope911 = nameScope;
		NameScope _scope912 = nameScope;
		NameScope _scope913 = nameScope;
		NameScope _scope914 = nameScope;
		NameScope _scope915 = nameScope;
		NameScope _scope916 = nameScope;
		NameScope _scope917 = nameScope;
		NameScope _scope918 = nameScope;
		NameScope _scope919 = nameScope;
		NameScope _scope920 = nameScope;
		NameScope _scope921 = nameScope;
		NameScope _scope922 = nameScope;
		NameScope _scope923 = nameScope;
		NameScope _scope924 = nameScope;
		NameScope _scope925 = nameScope;
		NameScope _scope926 = nameScope;
		object[] array28 = new object[0 + 2];
		array28[0] = dataTemplate;
		array28[1] = tripsPage;
		object[] parentValues = array28;
		TripsPage root = tripsPage;
		dataTemplate.LoadTemplate = () =>
		{
			NameScope nameScope29 = _scope0;
			NameScope nameScope30 = _scope1;
			NameScope nameScope31 = _scope2;
			NameScope nameScope32 = _scope3;
			NameScope nameScope33 = _scope4;
			NameScope nameScope34 = _scope5;
			NameScope nameScope35 = _scope6;
			NameScope nameScope36 = _scope7;
			NameScope nameScope37 = _scope8;
			NameScope nameScope38 = _scope9;
			NameScope nameScope39 = _scope10;
			NameScope nameScope40 = _scope11;
			NameScope nameScope41 = _scope12;
			NameScope nameScope42 = _scope13;
			NameScope nameScope43 = _scope14;
			NameScope nameScope44 = _scope15;
			NameScope nameScope45 = _scope16;
			NameScope nameScope46 = _scope17;
			NameScope nameScope47 = _scope18;
			NameScope nameScope48 = _scope19;
			NameScope nameScope49 = _scope20;
			NameScope nameScope50 = _scope21;
			NameScope nameScope51 = _scope22;
			NameScope nameScope52 = _scope23;
			NameScope nameScope53 = _scope24;
			NameScope nameScope54 = _scope25;
			NameScope nameScope55 = _scope26;
			NameScope nameScope56 = _scope27;
			NameScope nameScope57 = _scope28;
			NameScope nameScope58 = _scope29;
			NameScope nameScope59 = _scope30;
			NameScope nameScope60 = _scope31;
			NameScope nameScope61 = _scope32;
			NameScope nameScope62 = _scope33;
			NameScope nameScope63 = _scope34;
			NameScope nameScope64 = _scope35;
			NameScope nameScope65 = _scope36;
			NameScope nameScope66 = _scope37;
			NameScope nameScope67 = _scope38;
			NameScope nameScope68 = _scope39;
			NameScope nameScope69 = _scope40;
			NameScope nameScope70 = _scope41;
			NameScope nameScope71 = _scope42;
			NameScope nameScope72 = _scope43;
			NameScope nameScope73 = _scope44;
			NameScope nameScope74 = _scope45;
			NameScope nameScope75 = _scope46;
			NameScope nameScope76 = _scope47;
			NameScope nameScope77 = _scope48;
			NameScope nameScope78 = _scope49;
			NameScope nameScope79 = _scope50;
			NameScope nameScope80 = _scope51;
			NameScope nameScope81 = _scope52;
			NameScope nameScope82 = _scope53;
			NameScope nameScope83 = _scope54;
			NameScope nameScope84 = _scope55;
			NameScope nameScope85 = _scope56;
			NameScope nameScope86 = _scope57;
			NameScope nameScope87 = _scope58;
			NameScope nameScope88 = _scope59;
			NameScope nameScope89 = _scope60;
			NameScope nameScope90 = _scope61;
			NameScope nameScope91 = _scope62;
			NameScope nameScope92 = _scope63;
			NameScope nameScope93 = _scope64;
			NameScope nameScope94 = _scope65;
			NameScope nameScope95 = _scope66;
			NameScope nameScope96 = _scope67;
			NameScope nameScope97 = _scope68;
			NameScope nameScope98 = _scope69;
			NameScope nameScope99 = _scope70;
			NameScope nameScope100 = _scope71;
			NameScope nameScope101 = _scope72;
			NameScope nameScope102 = _scope73;
			NameScope nameScope103 = _scope74;
			NameScope nameScope104 = _scope75;
			NameScope nameScope105 = _scope76;
			NameScope nameScope106 = _scope77;
			NameScope nameScope107 = _scope78;
			NameScope nameScope108 = _scope79;
			NameScope nameScope109 = _scope80;
			NameScope nameScope110 = _scope81;
			NameScope nameScope111 = _scope82;
			NameScope nameScope112 = _scope83;
			NameScope nameScope113 = _scope84;
			NameScope nameScope114 = _scope85;
			NameScope nameScope115 = _scope86;
			NameScope nameScope116 = _scope87;
			NameScope nameScope117 = _scope88;
			NameScope nameScope118 = _scope89;
			NameScope nameScope119 = _scope90;
			NameScope nameScope120 = _scope91;
			NameScope nameScope121 = _scope92;
			NameScope nameScope122 = _scope93;
			NameScope nameScope123 = _scope94;
			NameScope nameScope124 = _scope95;
			NameScope nameScope125 = _scope96;
			NameScope nameScope126 = _scope97;
			NameScope nameScope127 = _scope98;
			NameScope nameScope128 = _scope99;
			NameScope nameScope129 = _scope100;
			NameScope nameScope130 = _scope101;
			NameScope nameScope131 = _scope102;
			NameScope nameScope132 = _scope103;
			NameScope nameScope133 = _scope104;
			NameScope nameScope134 = _scope105;
			NameScope nameScope135 = _scope106;
			NameScope nameScope136 = _scope107;
			NameScope nameScope137 = _scope108;
			NameScope nameScope138 = _scope109;
			NameScope nameScope139 = _scope110;
			NameScope nameScope140 = _scope111;
			NameScope nameScope141 = _scope112;
			NameScope nameScope142 = _scope113;
			NameScope nameScope143 = _scope114;
			NameScope nameScope144 = _scope115;
			NameScope nameScope145 = _scope116;
			NameScope nameScope146 = _scope117;
			NameScope nameScope147 = _scope118;
			NameScope nameScope148 = _scope119;
			NameScope nameScope149 = _scope120;
			NameScope nameScope150 = _scope121;
			NameScope nameScope151 = _scope122;
			NameScope nameScope152 = _scope123;
			NameScope nameScope153 = _scope124;
			NameScope nameScope154 = _scope125;
			NameScope nameScope155 = _scope126;
			NameScope nameScope156 = _scope127;
			NameScope nameScope157 = _scope128;
			NameScope nameScope158 = _scope129;
			NameScope nameScope159 = _scope130;
			NameScope nameScope160 = _scope131;
			NameScope nameScope161 = _scope132;
			NameScope nameScope162 = _scope133;
			NameScope nameScope163 = _scope134;
			NameScope nameScope164 = _scope135;
			NameScope nameScope165 = _scope136;
			NameScope nameScope166 = _scope137;
			NameScope nameScope167 = _scope138;
			NameScope nameScope168 = _scope139;
			NameScope nameScope169 = _scope140;
			NameScope nameScope170 = _scope141;
			NameScope nameScope171 = _scope142;
			NameScope nameScope172 = _scope143;
			NameScope nameScope173 = _scope144;
			NameScope nameScope174 = _scope145;
			NameScope nameScope175 = _scope146;
			NameScope nameScope176 = _scope147;
			NameScope nameScope177 = _scope148;
			NameScope nameScope178 = _scope149;
			NameScope nameScope179 = _scope150;
			NameScope nameScope180 = _scope151;
			NameScope nameScope181 = _scope152;
			NameScope nameScope182 = _scope153;
			NameScope nameScope183 = _scope154;
			NameScope nameScope184 = _scope155;
			NameScope nameScope185 = _scope156;
			NameScope nameScope186 = _scope157;
			NameScope nameScope187 = _scope158;
			NameScope nameScope188 = _scope159;
			NameScope nameScope189 = _scope160;
			NameScope nameScope190 = _scope161;
			NameScope nameScope191 = _scope162;
			NameScope nameScope192 = _scope163;
			NameScope nameScope193 = _scope164;
			NameScope nameScope194 = _scope165;
			NameScope nameScope195 = _scope166;
			NameScope nameScope196 = _scope167;
			NameScope nameScope197 = _scope168;
			NameScope nameScope198 = _scope169;
			NameScope nameScope199 = _scope170;
			NameScope nameScope200 = _scope171;
			NameScope nameScope201 = _scope172;
			NameScope nameScope202 = _scope173;
			NameScope nameScope203 = _scope174;
			NameScope nameScope204 = _scope175;
			NameScope nameScope205 = _scope176;
			NameScope nameScope206 = _scope177;
			NameScope nameScope207 = _scope178;
			NameScope nameScope208 = _scope179;
			NameScope nameScope209 = _scope180;
			NameScope nameScope210 = _scope181;
			NameScope nameScope211 = _scope182;
			NameScope nameScope212 = _scope183;
			NameScope nameScope213 = _scope184;
			NameScope nameScope214 = _scope185;
			NameScope nameScope215 = _scope186;
			NameScope nameScope216 = _scope187;
			NameScope nameScope217 = _scope188;
			NameScope nameScope218 = _scope189;
			NameScope nameScope219 = _scope190;
			NameScope nameScope220 = _scope191;
			NameScope nameScope221 = _scope192;
			NameScope nameScope222 = _scope193;
			NameScope nameScope223 = _scope194;
			NameScope nameScope224 = _scope195;
			NameScope nameScope225 = _scope196;
			NameScope nameScope226 = _scope197;
			NameScope nameScope227 = _scope198;
			NameScope nameScope228 = _scope199;
			NameScope nameScope229 = _scope200;
			NameScope nameScope230 = _scope201;
			NameScope nameScope231 = _scope202;
			NameScope nameScope232 = _scope203;
			NameScope nameScope233 = _scope204;
			NameScope nameScope234 = _scope205;
			NameScope nameScope235 = _scope206;
			NameScope nameScope236 = _scope207;
			NameScope nameScope237 = _scope208;
			NameScope nameScope238 = _scope209;
			NameScope nameScope239 = _scope210;
			NameScope nameScope240 = _scope211;
			NameScope nameScope241 = _scope212;
			NameScope nameScope242 = _scope213;
			NameScope nameScope243 = _scope214;
			NameScope nameScope244 = _scope215;
			NameScope nameScope245 = _scope216;
			NameScope nameScope246 = _scope217;
			NameScope nameScope247 = _scope218;
			NameScope nameScope248 = _scope219;
			NameScope nameScope249 = _scope220;
			NameScope nameScope250 = _scope221;
			NameScope nameScope251 = _scope222;
			NameScope nameScope252 = _scope223;
			NameScope nameScope253 = _scope224;
			NameScope nameScope254 = _scope225;
			NameScope nameScope255 = _scope226;
			NameScope nameScope256 = _scope227;
			NameScope nameScope257 = _scope228;
			NameScope nameScope258 = _scope229;
			NameScope nameScope259 = _scope230;
			NameScope nameScope260 = _scope231;
			NameScope nameScope261 = _scope232;
			NameScope nameScope262 = _scope233;
			NameScope nameScope263 = _scope234;
			NameScope nameScope264 = _scope235;
			NameScope nameScope265 = _scope236;
			NameScope nameScope266 = _scope237;
			NameScope nameScope267 = _scope238;
			NameScope nameScope268 = _scope239;
			NameScope nameScope269 = _scope240;
			NameScope nameScope270 = _scope241;
			NameScope nameScope271 = _scope242;
			NameScope nameScope272 = _scope243;
			NameScope nameScope273 = _scope244;
			NameScope nameScope274 = _scope245;
			NameScope nameScope275 = _scope246;
			NameScope nameScope276 = _scope247;
			NameScope nameScope277 = _scope248;
			NameScope nameScope278 = _scope249;
			NameScope nameScope279 = _scope250;
			NameScope nameScope280 = _scope251;
			NameScope nameScope281 = _scope252;
			NameScope nameScope282 = _scope253;
			NameScope nameScope283 = _scope254;
			NameScope nameScope284 = _scope255;
			NameScope nameScope285 = _scope256;
			NameScope nameScope286 = _scope257;
			NameScope nameScope287 = _scope258;
			NameScope nameScope288 = _scope259;
			NameScope nameScope289 = _scope260;
			NameScope nameScope290 = _scope261;
			NameScope nameScope291 = _scope262;
			NameScope nameScope292 = _scope263;
			NameScope nameScope293 = _scope264;
			NameScope nameScope294 = _scope265;
			NameScope nameScope295 = _scope266;
			NameScope nameScope296 = _scope267;
			NameScope nameScope297 = _scope268;
			NameScope nameScope298 = _scope269;
			NameScope nameScope299 = _scope270;
			NameScope nameScope300 = _scope271;
			NameScope nameScope301 = _scope272;
			NameScope nameScope302 = _scope273;
			NameScope nameScope303 = _scope274;
			NameScope nameScope304 = _scope275;
			NameScope nameScope305 = _scope276;
			NameScope nameScope306 = _scope277;
			NameScope nameScope307 = _scope278;
			NameScope nameScope308 = _scope279;
			NameScope nameScope309 = _scope280;
			NameScope nameScope310 = _scope281;
			NameScope nameScope311 = _scope282;
			NameScope nameScope312 = _scope283;
			NameScope nameScope313 = _scope284;
			NameScope nameScope314 = _scope285;
			NameScope nameScope315 = _scope286;
			NameScope nameScope316 = _scope287;
			NameScope nameScope317 = _scope288;
			NameScope nameScope318 = _scope289;
			NameScope nameScope319 = _scope290;
			NameScope nameScope320 = _scope291;
			NameScope nameScope321 = _scope292;
			NameScope nameScope322 = _scope293;
			NameScope nameScope323 = _scope294;
			NameScope nameScope324 = _scope295;
			NameScope nameScope325 = _scope296;
			NameScope nameScope326 = _scope297;
			NameScope nameScope327 = _scope298;
			NameScope nameScope328 = _scope299;
			NameScope nameScope329 = _scope300;
			NameScope nameScope330 = _scope301;
			NameScope nameScope331 = _scope302;
			NameScope nameScope332 = _scope303;
			NameScope nameScope333 = _scope304;
			NameScope nameScope334 = _scope305;
			NameScope nameScope335 = _scope306;
			NameScope nameScope336 = _scope307;
			NameScope nameScope337 = _scope308;
			NameScope nameScope338 = _scope309;
			NameScope nameScope339 = _scope310;
			NameScope nameScope340 = _scope311;
			NameScope nameScope341 = _scope312;
			NameScope nameScope342 = _scope313;
			NameScope nameScope343 = _scope314;
			NameScope nameScope344 = _scope315;
			NameScope nameScope345 = _scope316;
			NameScope nameScope346 = _scope317;
			NameScope nameScope347 = _scope318;
			NameScope nameScope348 = _scope319;
			NameScope nameScope349 = _scope320;
			NameScope nameScope350 = _scope321;
			NameScope nameScope351 = _scope322;
			NameScope nameScope352 = _scope323;
			NameScope nameScope353 = _scope324;
			NameScope nameScope354 = _scope325;
			NameScope nameScope355 = _scope326;
			NameScope nameScope356 = _scope327;
			NameScope nameScope357 = _scope328;
			NameScope nameScope358 = _scope329;
			NameScope nameScope359 = _scope330;
			NameScope nameScope360 = _scope331;
			NameScope nameScope361 = _scope332;
			NameScope nameScope362 = _scope333;
			NameScope nameScope363 = _scope334;
			NameScope nameScope364 = _scope335;
			NameScope nameScope365 = _scope336;
			NameScope nameScope366 = _scope337;
			NameScope nameScope367 = _scope338;
			NameScope nameScope368 = _scope339;
			NameScope nameScope369 = _scope340;
			NameScope nameScope370 = _scope341;
			NameScope nameScope371 = _scope342;
			NameScope nameScope372 = _scope343;
			NameScope nameScope373 = _scope344;
			NameScope nameScope374 = _scope345;
			NameScope nameScope375 = _scope346;
			NameScope nameScope376 = _scope347;
			NameScope nameScope377 = _scope348;
			NameScope nameScope378 = _scope349;
			NameScope nameScope379 = _scope350;
			NameScope nameScope380 = _scope351;
			NameScope nameScope381 = _scope352;
			NameScope nameScope382 = _scope353;
			NameScope nameScope383 = _scope354;
			NameScope nameScope384 = _scope355;
			NameScope nameScope385 = _scope356;
			NameScope nameScope386 = _scope357;
			NameScope nameScope387 = _scope358;
			NameScope nameScope388 = _scope359;
			NameScope nameScope389 = _scope360;
			NameScope nameScope390 = _scope361;
			NameScope nameScope391 = _scope362;
			NameScope nameScope392 = _scope363;
			NameScope nameScope393 = _scope364;
			NameScope nameScope394 = _scope365;
			NameScope nameScope395 = _scope366;
			NameScope nameScope396 = _scope367;
			NameScope nameScope397 = _scope368;
			NameScope nameScope398 = _scope369;
			NameScope nameScope399 = _scope370;
			NameScope nameScope400 = _scope371;
			NameScope nameScope401 = _scope372;
			NameScope nameScope402 = _scope373;
			NameScope nameScope403 = _scope374;
			NameScope nameScope404 = _scope375;
			NameScope nameScope405 = _scope376;
			NameScope nameScope406 = _scope377;
			NameScope nameScope407 = _scope378;
			NameScope nameScope408 = _scope379;
			NameScope nameScope409 = _scope380;
			NameScope nameScope410 = _scope381;
			NameScope nameScope411 = _scope382;
			NameScope nameScope412 = _scope383;
			NameScope nameScope413 = _scope384;
			NameScope nameScope414 = _scope385;
			NameScope nameScope415 = _scope386;
			NameScope nameScope416 = _scope387;
			NameScope nameScope417 = _scope388;
			NameScope nameScope418 = _scope389;
			NameScope nameScope419 = _scope390;
			NameScope nameScope420 = _scope391;
			NameScope nameScope421 = _scope392;
			NameScope nameScope422 = _scope393;
			NameScope nameScope423 = _scope394;
			NameScope nameScope424 = _scope395;
			NameScope nameScope425 = _scope396;
			NameScope nameScope426 = _scope397;
			NameScope nameScope427 = _scope398;
			NameScope nameScope428 = _scope399;
			NameScope nameScope429 = _scope400;
			NameScope nameScope430 = _scope401;
			NameScope nameScope431 = _scope402;
			NameScope nameScope432 = _scope403;
			NameScope nameScope433 = _scope404;
			NameScope nameScope434 = _scope405;
			NameScope nameScope435 = _scope406;
			NameScope nameScope436 = _scope407;
			NameScope nameScope437 = _scope408;
			NameScope nameScope438 = _scope409;
			NameScope nameScope439 = _scope410;
			NameScope nameScope440 = _scope411;
			NameScope nameScope441 = _scope412;
			NameScope nameScope442 = _scope413;
			NameScope nameScope443 = _scope414;
			NameScope nameScope444 = _scope415;
			NameScope nameScope445 = _scope416;
			NameScope nameScope446 = _scope417;
			NameScope nameScope447 = _scope418;
			NameScope nameScope448 = _scope419;
			NameScope nameScope449 = _scope420;
			NameScope nameScope450 = _scope421;
			NameScope nameScope451 = _scope422;
			NameScope nameScope452 = _scope423;
			NameScope nameScope453 = _scope424;
			NameScope nameScope454 = _scope425;
			NameScope nameScope455 = _scope426;
			NameScope nameScope456 = _scope427;
			NameScope nameScope457 = _scope428;
			NameScope nameScope458 = _scope429;
			NameScope nameScope459 = _scope430;
			NameScope nameScope460 = _scope431;
			NameScope nameScope461 = _scope432;
			NameScope nameScope462 = _scope433;
			NameScope nameScope463 = _scope434;
			NameScope nameScope464 = _scope435;
			NameScope nameScope465 = _scope436;
			NameScope nameScope466 = _scope437;
			NameScope nameScope467 = _scope438;
			NameScope nameScope468 = _scope439;
			NameScope nameScope469 = _scope440;
			NameScope nameScope470 = _scope441;
			NameScope nameScope471 = _scope442;
			NameScope nameScope472 = _scope443;
			NameScope nameScope473 = _scope444;
			NameScope nameScope474 = _scope445;
			NameScope nameScope475 = _scope446;
			NameScope nameScope476 = _scope447;
			NameScope nameScope477 = _scope448;
			NameScope nameScope478 = _scope449;
			NameScope nameScope479 = _scope450;
			NameScope nameScope480 = _scope451;
			NameScope nameScope481 = _scope452;
			NameScope nameScope482 = _scope453;
			NameScope nameScope483 = _scope454;
			NameScope nameScope484 = _scope455;
			NameScope nameScope485 = _scope456;
			NameScope nameScope486 = _scope457;
			NameScope nameScope487 = _scope458;
			NameScope nameScope488 = _scope459;
			NameScope nameScope489 = _scope460;
			NameScope nameScope490 = _scope461;
			NameScope nameScope491 = _scope462;
			NameScope nameScope492 = _scope463;
			NameScope nameScope493 = _scope464;
			NameScope nameScope494 = _scope465;
			NameScope nameScope495 = _scope466;
			NameScope nameScope496 = _scope467;
			NameScope nameScope497 = _scope468;
			NameScope nameScope498 = _scope469;
			NameScope nameScope499 = _scope470;
			NameScope nameScope500 = _scope471;
			NameScope nameScope501 = _scope472;
			NameScope nameScope502 = _scope473;
			NameScope nameScope503 = _scope474;
			NameScope nameScope504 = _scope475;
			NameScope nameScope505 = _scope476;
			NameScope nameScope506 = _scope477;
			NameScope nameScope507 = _scope478;
			NameScope nameScope508 = _scope479;
			NameScope nameScope509 = _scope480;
			NameScope nameScope510 = _scope481;
			NameScope nameScope511 = _scope482;
			NameScope nameScope512 = _scope483;
			NameScope nameScope513 = _scope484;
			NameScope nameScope514 = _scope485;
			NameScope nameScope515 = _scope486;
			NameScope nameScope516 = _scope487;
			NameScope nameScope517 = _scope488;
			NameScope nameScope518 = _scope489;
			NameScope nameScope519 = _scope490;
			NameScope nameScope520 = _scope491;
			NameScope nameScope521 = _scope492;
			NameScope nameScope522 = _scope493;
			NameScope nameScope523 = _scope494;
			NameScope nameScope524 = _scope495;
			NameScope nameScope525 = _scope496;
			NameScope nameScope526 = _scope497;
			NameScope nameScope527 = _scope498;
			NameScope nameScope528 = _scope499;
			NameScope nameScope529 = _scope500;
			NameScope nameScope530 = _scope501;
			NameScope nameScope531 = _scope502;
			NameScope nameScope532 = _scope503;
			NameScope nameScope533 = _scope504;
			NameScope nameScope534 = _scope505;
			NameScope nameScope535 = _scope506;
			NameScope nameScope536 = _scope507;
			NameScope nameScope537 = _scope508;
			NameScope nameScope538 = _scope509;
			NameScope nameScope539 = _scope510;
			NameScope nameScope540 = _scope511;
			NameScope nameScope541 = _scope512;
			NameScope nameScope542 = _scope513;
			NameScope nameScope543 = _scope514;
			NameScope nameScope544 = _scope515;
			NameScope nameScope545 = _scope516;
			NameScope nameScope546 = _scope517;
			NameScope nameScope547 = _scope518;
			NameScope nameScope548 = _scope519;
			NameScope nameScope549 = _scope520;
			NameScope nameScope550 = _scope521;
			NameScope nameScope551 = _scope522;
			NameScope nameScope552 = _scope523;
			NameScope nameScope553 = _scope524;
			NameScope nameScope554 = _scope525;
			NameScope nameScope555 = _scope526;
			NameScope nameScope556 = _scope527;
			NameScope nameScope557 = _scope528;
			NameScope nameScope558 = _scope529;
			NameScope nameScope559 = _scope530;
			NameScope nameScope560 = _scope531;
			NameScope nameScope561 = _scope532;
			NameScope nameScope562 = _scope533;
			NameScope nameScope563 = _scope534;
			NameScope nameScope564 = _scope535;
			NameScope nameScope565 = _scope536;
			NameScope nameScope566 = _scope537;
			NameScope nameScope567 = _scope538;
			NameScope nameScope568 = _scope539;
			NameScope nameScope569 = _scope540;
			NameScope nameScope570 = _scope541;
			NameScope nameScope571 = _scope542;
			NameScope nameScope572 = _scope543;
			NameScope nameScope573 = _scope544;
			NameScope nameScope574 = _scope545;
			NameScope nameScope575 = _scope546;
			NameScope nameScope576 = _scope547;
			NameScope nameScope577 = _scope548;
			NameScope nameScope578 = _scope549;
			NameScope nameScope579 = _scope550;
			NameScope nameScope580 = _scope551;
			NameScope nameScope581 = _scope552;
			NameScope nameScope582 = _scope553;
			NameScope nameScope583 = _scope554;
			NameScope nameScope584 = _scope555;
			NameScope nameScope585 = _scope556;
			NameScope nameScope586 = _scope557;
			NameScope nameScope587 = _scope558;
			NameScope nameScope588 = _scope559;
			NameScope nameScope589 = _scope560;
			NameScope nameScope590 = _scope561;
			NameScope nameScope591 = _scope562;
			NameScope nameScope592 = _scope563;
			NameScope nameScope593 = _scope564;
			NameScope nameScope594 = _scope565;
			NameScope nameScope595 = _scope566;
			NameScope nameScope596 = _scope567;
			NameScope nameScope597 = _scope568;
			NameScope nameScope598 = _scope569;
			NameScope nameScope599 = _scope570;
			NameScope nameScope600 = _scope571;
			NameScope nameScope601 = _scope572;
			NameScope nameScope602 = _scope573;
			NameScope nameScope603 = _scope574;
			NameScope nameScope604 = _scope575;
			NameScope nameScope605 = _scope576;
			NameScope nameScope606 = _scope577;
			NameScope nameScope607 = _scope578;
			NameScope nameScope608 = _scope579;
			NameScope nameScope609 = _scope580;
			NameScope nameScope610 = _scope581;
			NameScope nameScope611 = _scope582;
			NameScope nameScope612 = _scope583;
			NameScope nameScope613 = _scope584;
			NameScope nameScope614 = _scope585;
			NameScope nameScope615 = _scope586;
			NameScope nameScope616 = _scope587;
			NameScope nameScope617 = _scope588;
			NameScope nameScope618 = _scope589;
			NameScope nameScope619 = _scope590;
			NameScope nameScope620 = _scope591;
			NameScope nameScope621 = _scope592;
			NameScope nameScope622 = _scope593;
			NameScope nameScope623 = _scope594;
			NameScope nameScope624 = _scope595;
			NameScope nameScope625 = _scope596;
			NameScope nameScope626 = _scope597;
			NameScope nameScope627 = _scope598;
			NameScope nameScope628 = _scope599;
			NameScope nameScope629 = _scope600;
			NameScope nameScope630 = _scope601;
			NameScope nameScope631 = _scope602;
			NameScope nameScope632 = _scope603;
			NameScope nameScope633 = _scope604;
			NameScope nameScope634 = _scope605;
			NameScope nameScope635 = _scope606;
			NameScope nameScope636 = _scope607;
			NameScope nameScope637 = _scope608;
			NameScope nameScope638 = _scope609;
			NameScope nameScope639 = _scope610;
			NameScope nameScope640 = _scope611;
			NameScope nameScope641 = _scope612;
			NameScope nameScope642 = _scope613;
			NameScope nameScope643 = _scope614;
			NameScope nameScope644 = _scope615;
			NameScope nameScope645 = _scope616;
			NameScope nameScope646 = _scope617;
			NameScope nameScope647 = _scope618;
			NameScope nameScope648 = _scope619;
			NameScope nameScope649 = _scope620;
			NameScope nameScope650 = _scope621;
			NameScope nameScope651 = _scope622;
			NameScope nameScope652 = _scope623;
			NameScope nameScope653 = _scope624;
			NameScope nameScope654 = _scope625;
			NameScope nameScope655 = _scope626;
			NameScope nameScope656 = _scope627;
			NameScope nameScope657 = _scope628;
			NameScope nameScope658 = _scope629;
			NameScope nameScope659 = _scope630;
			NameScope nameScope660 = _scope631;
			NameScope nameScope661 = _scope632;
			NameScope nameScope662 = _scope633;
			NameScope nameScope663 = _scope634;
			NameScope nameScope664 = _scope635;
			NameScope nameScope665 = _scope636;
			NameScope nameScope666 = _scope637;
			NameScope nameScope667 = _scope638;
			NameScope nameScope668 = _scope639;
			NameScope nameScope669 = _scope640;
			NameScope nameScope670 = _scope641;
			NameScope nameScope671 = _scope642;
			NameScope nameScope672 = _scope643;
			NameScope nameScope673 = _scope644;
			NameScope nameScope674 = _scope645;
			NameScope nameScope675 = _scope646;
			NameScope nameScope676 = _scope647;
			NameScope nameScope677 = _scope648;
			NameScope nameScope678 = _scope649;
			NameScope nameScope679 = _scope650;
			NameScope nameScope680 = _scope651;
			NameScope nameScope681 = _scope652;
			NameScope nameScope682 = _scope653;
			NameScope nameScope683 = _scope654;
			NameScope nameScope684 = _scope655;
			NameScope nameScope685 = _scope656;
			NameScope nameScope686 = _scope657;
			NameScope nameScope687 = _scope658;
			NameScope nameScope688 = _scope659;
			NameScope nameScope689 = _scope660;
			NameScope nameScope690 = _scope661;
			NameScope nameScope691 = _scope662;
			NameScope nameScope692 = _scope663;
			NameScope nameScope693 = _scope664;
			NameScope nameScope694 = _scope665;
			NameScope nameScope695 = _scope666;
			NameScope nameScope696 = _scope667;
			NameScope nameScope697 = _scope668;
			NameScope nameScope698 = _scope669;
			NameScope nameScope699 = _scope670;
			NameScope nameScope700 = _scope671;
			NameScope nameScope701 = _scope672;
			NameScope nameScope702 = _scope673;
			NameScope nameScope703 = _scope674;
			NameScope nameScope704 = _scope675;
			NameScope nameScope705 = _scope676;
			NameScope nameScope706 = _scope677;
			NameScope nameScope707 = _scope678;
			NameScope nameScope708 = _scope679;
			NameScope nameScope709 = _scope680;
			NameScope nameScope710 = _scope681;
			NameScope nameScope711 = _scope682;
			NameScope nameScope712 = _scope683;
			NameScope nameScope713 = _scope684;
			NameScope nameScope714 = _scope685;
			NameScope nameScope715 = _scope686;
			NameScope nameScope716 = _scope687;
			NameScope nameScope717 = _scope688;
			NameScope nameScope718 = _scope689;
			NameScope nameScope719 = _scope690;
			NameScope nameScope720 = _scope691;
			NameScope nameScope721 = _scope692;
			NameScope nameScope722 = _scope693;
			NameScope nameScope723 = _scope694;
			NameScope nameScope724 = _scope695;
			NameScope nameScope725 = _scope696;
			NameScope nameScope726 = _scope697;
			NameScope nameScope727 = _scope698;
			NameScope nameScope728 = _scope699;
			NameScope nameScope729 = _scope700;
			NameScope nameScope730 = _scope701;
			NameScope nameScope731 = _scope702;
			NameScope nameScope732 = _scope703;
			NameScope nameScope733 = _scope704;
			NameScope nameScope734 = _scope705;
			NameScope nameScope735 = _scope706;
			NameScope nameScope736 = _scope707;
			NameScope nameScope737 = _scope708;
			NameScope nameScope738 = _scope709;
			NameScope nameScope739 = _scope710;
			NameScope nameScope740 = _scope711;
			NameScope nameScope741 = _scope712;
			NameScope nameScope742 = _scope713;
			NameScope nameScope743 = _scope714;
			NameScope nameScope744 = _scope715;
			NameScope nameScope745 = _scope716;
			NameScope nameScope746 = _scope717;
			NameScope nameScope747 = _scope718;
			NameScope nameScope748 = _scope719;
			NameScope nameScope749 = _scope720;
			NameScope nameScope750 = _scope721;
			NameScope nameScope751 = _scope722;
			NameScope nameScope752 = _scope723;
			NameScope nameScope753 = _scope724;
			NameScope nameScope754 = _scope725;
			NameScope nameScope755 = _scope726;
			NameScope nameScope756 = _scope727;
			NameScope nameScope757 = _scope728;
			NameScope nameScope758 = _scope729;
			NameScope nameScope759 = _scope730;
			NameScope nameScope760 = _scope731;
			NameScope nameScope761 = _scope732;
			NameScope nameScope762 = _scope733;
			NameScope nameScope763 = _scope734;
			NameScope nameScope764 = _scope735;
			NameScope nameScope765 = _scope736;
			NameScope nameScope766 = _scope737;
			NameScope nameScope767 = _scope738;
			NameScope nameScope768 = _scope739;
			NameScope nameScope769 = _scope740;
			NameScope nameScope770 = _scope741;
			NameScope nameScope771 = _scope742;
			NameScope nameScope772 = _scope743;
			NameScope nameScope773 = _scope744;
			NameScope nameScope774 = _scope745;
			NameScope nameScope775 = _scope746;
			NameScope nameScope776 = _scope747;
			NameScope nameScope777 = _scope748;
			NameScope nameScope778 = _scope749;
			NameScope nameScope779 = _scope750;
			NameScope nameScope780 = _scope751;
			NameScope nameScope781 = _scope752;
			NameScope nameScope782 = _scope753;
			NameScope nameScope783 = _scope754;
			NameScope nameScope784 = _scope755;
			NameScope nameScope785 = _scope756;
			NameScope nameScope786 = _scope757;
			NameScope nameScope787 = _scope758;
			NameScope nameScope788 = _scope759;
			NameScope nameScope789 = _scope760;
			NameScope nameScope790 = _scope761;
			NameScope nameScope791 = _scope762;
			NameScope nameScope792 = _scope763;
			NameScope nameScope793 = _scope764;
			NameScope nameScope794 = _scope765;
			NameScope nameScope795 = _scope766;
			NameScope nameScope796 = _scope767;
			NameScope nameScope797 = _scope768;
			NameScope nameScope798 = _scope769;
			NameScope nameScope799 = _scope770;
			NameScope nameScope800 = _scope771;
			NameScope nameScope801 = _scope772;
			NameScope nameScope802 = _scope773;
			NameScope nameScope803 = _scope774;
			NameScope nameScope804 = _scope775;
			NameScope nameScope805 = _scope776;
			NameScope nameScope806 = _scope777;
			NameScope nameScope807 = _scope778;
			NameScope nameScope808 = _scope779;
			NameScope nameScope809 = _scope780;
			NameScope nameScope810 = _scope781;
			NameScope nameScope811 = _scope782;
			NameScope nameScope812 = _scope783;
			NameScope nameScope813 = _scope784;
			NameScope nameScope814 = _scope785;
			NameScope nameScope815 = _scope786;
			NameScope nameScope816 = _scope787;
			NameScope nameScope817 = _scope788;
			NameScope nameScope818 = _scope789;
			NameScope nameScope819 = _scope790;
			NameScope nameScope820 = _scope791;
			NameScope nameScope821 = _scope792;
			NameScope nameScope822 = _scope793;
			NameScope nameScope823 = _scope794;
			NameScope nameScope824 = _scope795;
			NameScope nameScope825 = _scope796;
			NameScope nameScope826 = _scope797;
			NameScope nameScope827 = _scope798;
			NameScope nameScope828 = _scope799;
			NameScope nameScope829 = _scope800;
			NameScope nameScope830 = _scope801;
			NameScope nameScope831 = _scope802;
			NameScope nameScope832 = _scope803;
			NameScope nameScope833 = _scope804;
			NameScope nameScope834 = _scope805;
			NameScope nameScope835 = _scope806;
			NameScope nameScope836 = _scope807;
			NameScope nameScope837 = _scope808;
			NameScope nameScope838 = _scope809;
			NameScope nameScope839 = _scope810;
			NameScope nameScope840 = _scope811;
			NameScope nameScope841 = _scope812;
			NameScope nameScope842 = _scope813;
			NameScope nameScope843 = _scope814;
			NameScope nameScope844 = _scope815;
			NameScope nameScope845 = _scope816;
			NameScope nameScope846 = _scope817;
			NameScope nameScope847 = _scope818;
			NameScope nameScope848 = _scope819;
			NameScope nameScope849 = _scope820;
			NameScope nameScope850 = _scope821;
			NameScope nameScope851 = _scope822;
			NameScope nameScope852 = _scope823;
			NameScope nameScope853 = _scope824;
			NameScope nameScope854 = _scope825;
			NameScope nameScope855 = _scope826;
			NameScope nameScope856 = _scope827;
			NameScope nameScope857 = _scope828;
			NameScope nameScope858 = _scope829;
			NameScope nameScope859 = _scope830;
			NameScope nameScope860 = _scope831;
			NameScope nameScope861 = _scope832;
			NameScope nameScope862 = _scope833;
			NameScope nameScope863 = _scope834;
			NameScope nameScope864 = _scope835;
			NameScope nameScope865 = _scope836;
			NameScope nameScope866 = _scope837;
			NameScope nameScope867 = _scope838;
			NameScope nameScope868 = _scope839;
			NameScope nameScope869 = _scope840;
			NameScope nameScope870 = _scope841;
			NameScope nameScope871 = _scope842;
			NameScope nameScope872 = _scope843;
			NameScope nameScope873 = _scope844;
			NameScope nameScope874 = _scope845;
			NameScope nameScope875 = _scope846;
			NameScope nameScope876 = _scope847;
			NameScope nameScope877 = _scope848;
			NameScope nameScope878 = _scope849;
			NameScope nameScope879 = _scope850;
			NameScope nameScope880 = _scope851;
			NameScope nameScope881 = _scope852;
			NameScope nameScope882 = _scope853;
			NameScope nameScope883 = _scope854;
			NameScope nameScope884 = _scope855;
			NameScope nameScope885 = _scope856;
			NameScope nameScope886 = _scope857;
			NameScope nameScope887 = _scope858;
			NameScope nameScope888 = _scope859;
			NameScope nameScope889 = _scope860;
			NameScope nameScope890 = _scope861;
			NameScope nameScope891 = _scope862;
			NameScope nameScope892 = _scope863;
			NameScope nameScope893 = _scope864;
			NameScope nameScope894 = _scope865;
			NameScope nameScope895 = _scope866;
			NameScope nameScope896 = _scope867;
			NameScope nameScope897 = _scope868;
			NameScope nameScope898 = _scope869;
			NameScope nameScope899 = _scope870;
			NameScope nameScope900 = _scope871;
			NameScope nameScope901 = _scope872;
			NameScope nameScope902 = _scope873;
			NameScope nameScope903 = _scope874;
			NameScope nameScope904 = _scope875;
			NameScope nameScope905 = _scope876;
			NameScope nameScope906 = _scope877;
			NameScope nameScope907 = _scope878;
			NameScope nameScope908 = _scope879;
			NameScope nameScope909 = _scope880;
			NameScope nameScope910 = _scope881;
			NameScope nameScope911 = _scope882;
			NameScope nameScope912 = _scope883;
			NameScope nameScope913 = _scope884;
			NameScope nameScope914 = _scope885;
			NameScope nameScope915 = _scope886;
			NameScope nameScope916 = _scope887;
			NameScope nameScope917 = _scope888;
			NameScope nameScope918 = _scope889;
			NameScope nameScope919 = _scope890;
			NameScope nameScope920 = _scope891;
			NameScope nameScope921 = _scope892;
			NameScope nameScope922 = _scope893;
			NameScope nameScope923 = _scope894;
			NameScope nameScope924 = _scope895;
			NameScope nameScope925 = _scope896;
			NameScope nameScope926 = _scope897;
			NameScope nameScope927 = _scope898;
			NameScope nameScope928 = _scope899;
			NameScope nameScope929 = _scope900;
			NameScope nameScope930 = _scope901;
			NameScope nameScope931 = _scope902;
			NameScope nameScope932 = _scope903;
			NameScope nameScope933 = _scope904;
			NameScope nameScope934 = _scope905;
			NameScope nameScope935 = _scope906;
			NameScope nameScope936 = _scope907;
			NameScope nameScope937 = _scope908;
			NameScope nameScope938 = _scope909;
			NameScope nameScope939 = _scope910;
			NameScope nameScope940 = _scope911;
			NameScope nameScope941 = _scope912;
			NameScope nameScope942 = _scope913;
			NameScope nameScope943 = _scope914;
			NameScope nameScope944 = _scope915;
			NameScope nameScope945 = _scope916;
			NameScope nameScope946 = _scope917;
			NameScope nameScope947 = _scope918;
			NameScope nameScope948 = _scope919;
			NameScope nameScope949 = _scope920;
			NameScope nameScope950 = _scope921;
			NameScope nameScope951 = _scope922;
			NameScope nameScope952 = _scope923;
			NameScope nameScope953 = _scope924;
			NameScope nameScope954 = _scope925;
			NameScope nameScope955 = _scope926;
			BindingExtension bindingExtension43 = new BindingExtension();
			BindingExtension bindingExtension44 = new BindingExtension();
			Span span = new Span();
			Span span2 = new Span();
			StaticResourceExtension staticResourceExtension261 = new StaticResourceExtension();
			BindingExtension bindingExtension45 = new BindingExtension();
			Span span3 = new Span();
			FormattedString formattedString = new FormattedString();
			Label label56 = new Label();
			Border border5 = new Border();
			NameScope nameScope956 = new NameScope();
			NameScope.SetNameScope(border5, nameScope956);
			label56.transientNamescope = nameScope956;
			formattedString.transientNamescope = nameScope956;
			span.transientNamescope = nameScope956;
			span2.transientNamescope = nameScope956;
			span3.transientNamescope = nameScope956;
			border5.SetValue(View.MarginProperty, new Thickness(0.0));
			border5.SetValue(Border.PaddingProperty, new Thickness(0.0));
			bindingExtension43.Path = "Series.Fill";
			bindingExtension43.TypedBinding = new TypedBinding<TrackballPointInfo, Brush>((TrackballPointInfo P_0) =>
			{
				object obj195 = P_0;
				if (obj195 != null)
				{
					obj195 = ((TrackballPointInfo)obj195).Series;
					if (obj195 != null)
					{
						return (((ChartSeries)obj195).Fill, true);
					}
				}
				return ((Brush, bool))default;
			}, (TrackballPointInfo P_0, Brush P_1) =>
			{
				object obj195 = P_0;
				if (obj195 != null)
				{
					obj195 = ((TrackballPointInfo)obj195).Series;
					if (obj195 != null)
					{
						((ChartSeries)obj195).Fill = P_1;
					}
				}
			}, new Tuple<Func<TrackballPointInfo, object>, string>[2]
			{
				new Tuple<Func<TrackballPointInfo, object>, string>((TrackballPointInfo P_0) => P_0, "Series"),
				new Tuple<Func<TrackballPointInfo, object>, string>((TrackballPointInfo P_0) => P_0.Series, "Fill")
			});
			bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
			bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
			bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
			bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
			bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
			bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
			bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
			bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
			BindingBase typedBinding42 = bindingExtension43.TypedBinding;
			border5.SetBinding(VisualElement.BackgroundProperty, typedBinding42);
			label56.SetValue(Label.FontSizeProperty, 12.0);
			label56.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Center);
			label56.SetValue(Label.TextColorProperty, Colors.White);
			bindingExtension44.Path = "Series.Label";
			bindingExtension44.TypedBinding = new TypedBinding<TrackballPointInfo, string>((TrackballPointInfo P_0) =>
			{
				object obj195 = P_0;
				if (obj195 != null)
				{
					obj195 = ((TrackballPointInfo)obj195).Series;
					if (obj195 != null)
					{
						return (((CartesianSeries)obj195).Label, true);
					}
				}
				return ((string, bool))default;
			}, (TrackballPointInfo P_0, string P_1) =>
			{
				object obj195 = P_0;
				if (obj195 != null)
				{
					obj195 = ((TrackballPointInfo)obj195).Series;
					if (obj195 != null)
					{
						((CartesianSeries)obj195).Label = P_1;
					}
				}
			}, new Tuple<Func<TrackballPointInfo, object>, string>[2]
			{
				new Tuple<Func<TrackballPointInfo, object>, string>((TrackballPointInfo P_0) => P_0, "Series"),
				new Tuple<Func<TrackballPointInfo, object>, string>((TrackballPointInfo P_0) => P_0.Series, "Label")
			});
			bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
			bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
			bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
			bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
			bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
			bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
			bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
			bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
			BindingBase typedBinding43 = bindingExtension44.TypedBinding;
			span.SetBinding(Span.TextProperty, typedBinding43);
			formattedString.Spans.Add(span);
			span2.SetValue(Span.TextProperty, ": ");
			formattedString.Spans.Add(span2);
			staticResourceExtension261.Key = "StringToStringWithDoubleFormatConverter";
			StaticResourceExtension staticResourceExtension262 = new StaticResourceExtension
			{
				Key = "StringToStringWithDoubleFormatConverter"
			};
			XamlServiceProvider xamlServiceProvider161 = new XamlServiceProvider();
			Type? typeFromHandle135 = typeof(IProvideValueTarget);
			int length;
			object[] array134 = new object[(length = parentValues.Length) + 5];
			Array.Copy(parentValues, 0, array134, 5, length);
			array134[0] = bindingExtension45;
			array134[1] = span3;
			array134[2] = formattedString;
			array134[3] = label56;
			array134[4] = border5;
			object obj194;
			xamlServiceProvider161.Add(typeFromHandle135, obj194 = new SimpleValueTargetProvider(array134, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope254, nameScope34, nameScope29 }, root));
			xamlServiceProvider161.Add(typeof(IReferenceProvider), obj194);
			xamlServiceProvider161.Add(typeof(IRootObjectProvider), obj194);
			xamlServiceProvider161.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(135, 35)));
			object converter7 = staticResourceExtension262.ProvideValue(xamlServiceProvider161);
			bindingExtension45.Converter = (IValueConverter)converter7;
			bindingExtension45.Path = "Label";
			bindingExtension45.TypedBinding = new TypedBinding<TrackballPointInfo, string>((TrackballPointInfo P_0) => (P_0 != null) ? (P_0.Label, true) : default((string, bool)), (TrackballPointInfo P_0, string P_1) =>
			{
				if (P_0 != null)
				{
					P_0.Label = P_1;
				}
			}, new Tuple<Func<TrackballPointInfo, object>, string>[1]
			{
				new Tuple<Func<TrackballPointInfo, object>, string>((TrackballPointInfo P_0) => P_0, "Label")
			});
			bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
			bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
			bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
			bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
			bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
			bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
			bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
			bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
			BindingBase typedBinding44 = bindingExtension45.TypedBinding;
			span3.SetBinding(Span.TextProperty, typedBinding44);
			formattedString.Spans.Add(span3);
			label56.SetValue(Label.FormattedTextProperty, formattedString);
			border5.SetValue(Border.ContentProperty, label56);
			return border5;
		};
		tripsPage.Resources.Add("trackballLabelTemplate", dataTemplate);
		grid32.SetValue(Grid.RowDefinitionsProperty, new RowDefinitionCollection(new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)));
		collectionView.SetValue(Grid.RowProperty, 0);
		collectionView.SetValue(View.MarginProperty, new Thickness(0.0));
		collectionView.SetValue(StructuredItemsView.ItemSizingStrategyProperty, ItemSizingStrategy.MeasureFirstItem);
		bindingExtension.Path = "FilteredRawDriveCycles";
		bindingExtension.TypedBinding = new TypedBinding<TripsPageViewModel, SmartCollection<DriveCycleV2>>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.FilteredRawDriveCycles, true) : default((SmartCollection<DriveCycleV2>, bool)), (TripsPageViewModel P_0, SmartCollection<DriveCycleV2> P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FilteredRawDriveCycles = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "FilteredRawDriveCycles")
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
		collectionView.SetValue(ItemsView.ItemsUpdatingScrollModeProperty, ItemsUpdatingScrollMode.KeepScrollOffset);
		collectionView.SetValue(SelectableItemsView.SelectionModeProperty, SelectionMode.None);
		verticalStackLayout13.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(5.0, 4.0));
		verticalStackLayout13.SetValue(StackBase.SpacingProperty, 8.0);
		button.Clicked += tripsPage.btnPeriod_Clicked;
		button.SetValue(Button.FontAttributesProperty, FontAttributes.Bold);
		staticResourceExtension27.Key = "HeaderFontSize";
		StaticResourceExtension staticResourceExtension157 = new StaticResourceExtension
		{
			Key = "HeaderFontSize"
		};
		XamlServiceProvider xamlServiceProvider38 = new XamlServiceProvider();
		Type? typeFromHandle30 = typeof(IProvideValueTarget);
		object[] array29 = new object[0 + 6];
		array29[0] = button;
		array29[1] = verticalStackLayout13;
		array29[2] = verticalStackLayout14;
		array29[3] = collectionView;
		array29[4] = grid32;
		array29[5] = tripsPage;
		object obj28;
		xamlServiceProvider38.Add(typeFromHandle30, obj28 = new SimpleValueTargetProvider(array29, Button.FontSizeProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider38.Add(typeof(IReferenceProvider), obj28);
		xamlServiceProvider38.Add(typeof(IRootObjectProvider), obj28);
		xamlServiceProvider38.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(161, 29)));
		object obj29 = staticResourceExtension157.ProvideValue(xamlServiceProvider38);
		button.SetValue(Button.FontSizeProperty, (obj29 == null || !typeof(BindingBase).IsAssignableFrom(obj29.GetType())) ? ((object)(double)obj29) : obj29);
		staticResourceExtension28.Key = "LinkButton";
		StaticResourceExtension staticResourceExtension158 = new StaticResourceExtension
		{
			Key = "LinkButton"
		};
		XamlServiceProvider xamlServiceProvider39 = new XamlServiceProvider();
		Type? typeFromHandle31 = typeof(IProvideValueTarget);
		object[] array30 = new object[0 + 6];
		array30[0] = button;
		array30[1] = verticalStackLayout13;
		array30[2] = verticalStackLayout14;
		array30[3] = collectionView;
		array30[4] = grid32;
		array30[5] = tripsPage;
		object obj30;
		xamlServiceProvider39.Add(typeFromHandle31, obj30 = new SimpleValueTargetProvider(array30, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider39.Add(typeof(IReferenceProvider), obj30);
		xamlServiceProvider39.Add(typeof(IRootObjectProvider), obj30);
		xamlServiceProvider39.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(162, 29)));
		object obj31 = staticResourceExtension158.ProvideValue(xamlServiceProvider39);
		button.SetValue(VisualElement.StyleProperty, (obj31 == null || !typeof(BindingBase).IsAssignableFrom(obj31.GetType())) ? obj31 : obj31);
		bindingExtension2.Mode = BindingMode.OneWay;
		bindingExtension2.Path = "PeriodText";
		bindingExtension2.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.PeriodText, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "PeriodText")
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
		button.SetBinding(Button.TextProperty, typedBinding2);
		verticalStackLayout13.Children.Add(button);
		border.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		bindingExtension3.Mode = BindingMode.OneWay;
		bindingExtension3.Path = "HasICEData";
		bindingExtension3.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.HasICEData, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "HasICEData")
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
		border.SetBinding(VisualElement.IsVisibleProperty, typedBinding3);
		staticResourceExtension29.Key = "MetricTileStyle";
		StaticResourceExtension staticResourceExtension159 = new StaticResourceExtension
		{
			Key = "MetricTileStyle"
		};
		XamlServiceProvider xamlServiceProvider40 = new XamlServiceProvider();
		Type? typeFromHandle32 = typeof(IProvideValueTarget);
		object[] array31 = new object[0 + 6];
		array31[0] = border;
		array31[1] = verticalStackLayout13;
		array31[2] = verticalStackLayout14;
		array31[3] = collectionView;
		array31[4] = grid32;
		array31[5] = tripsPage;
		object obj32;
		xamlServiceProvider40.Add(typeFromHandle32, obj32 = new SimpleValueTargetProvider(array31, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider40.Add(typeof(IReferenceProvider), obj32);
		xamlServiceProvider40.Add(typeof(IRootObjectProvider), obj32);
		xamlServiceProvider40.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(169, 29)));
		object obj33 = staticResourceExtension159.ProvideValue(xamlServiceProvider40);
		border.SetValue(VisualElement.StyleProperty, (obj33 == null || !typeof(BindingBase).IsAssignableFrom(obj33.GetType())) ? obj33 : obj33);
		grid5.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		verticalStackLayout.SetValue(Grid.ColumnProperty, 0);
		grid.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension30.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension160 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider41 = new XamlServiceProvider();
		Type? typeFromHandle33 = typeof(IProvideValueTarget);
		object[] array32 = new object[0 + 11];
		array32[0] = label;
		array32[1] = grid;
		array32[2] = verticalStackLayout;
		array32[3] = grid5;
		array32[4] = verticalStackLayout3;
		array32[5] = border;
		array32[6] = verticalStackLayout13;
		array32[7] = verticalStackLayout14;
		array32[8] = collectionView;
		array32[9] = grid32;
		array32[10] = tripsPage;
		object obj34;
		xamlServiceProvider41.Add(typeFromHandle33, obj34 = new SimpleValueTargetProvider(array32, VisualElement.StyleProperty, new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider41.Add(typeof(IReferenceProvider), obj34);
		xamlServiceProvider41.Add(typeof(IRootObjectProvider), obj34);
		xamlServiceProvider41.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(177, 49)));
		object obj35 = staticResourceExtension160.ProvideValue(xamlServiceProvider41);
		label.SetValue(VisualElement.StyleProperty, (obj35 == null || !typeof(BindingBase).IsAssignableFrom(obj35.GetType())) ? obj35 : obj35);
		label.SetValue(Label.TextProperty, "\ud83d\ude97");
		grid.Children.Add(label);
		label2.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension31.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension161 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider42 = new XamlServiceProvider();
		Type? typeFromHandle34 = typeof(IProvideValueTarget);
		object[] array33 = new object[0 + 11];
		array33[0] = label2;
		array33[1] = grid;
		array33[2] = verticalStackLayout;
		array33[3] = grid5;
		array33[4] = verticalStackLayout3;
		array33[5] = border;
		array33[6] = verticalStackLayout13;
		array33[7] = verticalStackLayout14;
		array33[8] = collectionView;
		array33[9] = grid32;
		array33[10] = tripsPage;
		object obj36;
		xamlServiceProvider42.Add(typeFromHandle34, obj36 = new SimpleValueTargetProvider(array33, VisualElement.StyleProperty, new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider42.Add(typeof(IReferenceProvider), obj36);
		xamlServiceProvider42.Add(typeof(IRootObjectProvider), obj36);
		xamlServiceProvider42.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(181, 49)));
		object obj37 = staticResourceExtension161.ProvideValue(xamlServiceProvider42);
		label2.SetValue(VisualElement.StyleProperty, (obj37 == null || !typeof(BindingBase).IsAssignableFrom(obj37.GetType())) ? obj37 : obj37);
		translateExtension13.Text = "TripsPage_Distance";
		BindingBase binding14 = ((IMarkupExtension<BindingBase>)translateExtension13).ProvideValue((IServiceProvider)null);
		label2.SetBinding(Label.TextProperty, binding14);
		grid.Children.Add(label2);
		verticalStackLayout.Children.Add(grid);
		label3.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension32.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension162 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider43 = new XamlServiceProvider();
		Type? typeFromHandle35 = typeof(IProvideValueTarget);
		object[] array34 = new object[0 + 10];
		array34[0] = label3;
		array34[1] = verticalStackLayout;
		array34[2] = grid5;
		array34[3] = verticalStackLayout3;
		array34[4] = border;
		array34[5] = verticalStackLayout13;
		array34[6] = verticalStackLayout14;
		array34[7] = collectionView;
		array34[8] = grid32;
		array34[9] = tripsPage;
		object obj38;
		xamlServiceProvider43.Add(typeFromHandle35, obj38 = new SimpleValueTargetProvider(array34, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider43.Add(typeof(IReferenceProvider), obj38);
		xamlServiceProvider43.Add(typeof(IRootObjectProvider), obj38);
		xamlServiceProvider43.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(186, 45)));
		object obj39 = staticResourceExtension162.ProvideValue(xamlServiceProvider43);
		label3.SetValue(VisualElement.StyleProperty, (obj39 == null || !typeof(BindingBase).IsAssignableFrom(obj39.GetType())) ? obj39 : obj39);
		bindingExtension4.StringFormat = "{0:0.##}";
		bindingExtension4.Path = "Distance";
		bindingExtension4.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.Distance, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.Distance = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "Distance")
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
		label3.SetBinding(Label.TextProperty, typedBinding4);
		verticalStackLayout.Children.Add(label3);
		label4.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension33.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension163 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider44 = new XamlServiceProvider();
		Type? typeFromHandle36 = typeof(IProvideValueTarget);
		object[] array35 = new object[0 + 10];
		array35[0] = label4;
		array35[1] = verticalStackLayout;
		array35[2] = grid5;
		array35[3] = verticalStackLayout3;
		array35[4] = border;
		array35[5] = verticalStackLayout13;
		array35[6] = verticalStackLayout14;
		array35[7] = collectionView;
		array35[8] = grid32;
		array35[9] = tripsPage;
		object obj40;
		xamlServiceProvider44.Add(typeFromHandle36, obj40 = new SimpleValueTargetProvider(array35, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider44.Add(typeof(IReferenceProvider), obj40);
		xamlServiceProvider44.Add(typeof(IRootObjectProvider), obj40);
		xamlServiceProvider44.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(190, 45)));
		object obj41 = staticResourceExtension163.ProvideValue(xamlServiceProvider44);
		label4.SetValue(VisualElement.StyleProperty, (obj41 == null || !typeof(BindingBase).IsAssignableFrom(obj41.GetType())) ? obj41 : obj41);
		bindingExtension5.Path = "DistanceUnit";
		bindingExtension5.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceUnit")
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
		label4.SetBinding(Label.TextProperty, typedBinding5);
		verticalStackLayout.Children.Add(label4);
		grid2.SetValue(View.MarginProperty, new Thickness(0.0, 6.0, 0.0, 0.0));
		grid2.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid2.SetValue(Grid.ColumnSpacingProperty, 6.0);
		grid2.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
		verticalStackLayout.Children.Add(grid2);
		grid5.Children.Add(verticalStackLayout);
		verticalStackLayout2.SetValue(Grid.ColumnProperty, 1);
		grid3.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label5.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension34.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension164 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider45 = new XamlServiceProvider();
		Type? typeFromHandle37 = typeof(IProvideValueTarget);
		object[] array36 = new object[0 + 11];
		array36[0] = label5;
		array36[1] = grid3;
		array36[2] = verticalStackLayout2;
		array36[3] = grid5;
		array36[4] = verticalStackLayout3;
		array36[5] = border;
		array36[6] = verticalStackLayout13;
		array36[7] = verticalStackLayout14;
		array36[8] = collectionView;
		array36[9] = grid32;
		array36[10] = tripsPage;
		object obj42;
		xamlServiceProvider45.Add(typeFromHandle37, obj42 = new SimpleValueTargetProvider(array36, VisualElement.StyleProperty, new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider45.Add(typeof(IReferenceProvider), obj42);
		xamlServiceProvider45.Add(typeof(IRootObjectProvider), obj42);
		xamlServiceProvider45.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(204, 49)));
		object obj43 = staticResourceExtension164.ProvideValue(xamlServiceProvider45);
		label5.SetValue(VisualElement.StyleProperty, (obj43 == null || !typeof(BindingBase).IsAssignableFrom(obj43.GetType())) ? obj43 : obj43);
		label5.SetValue(Label.TextProperty, "\ud83d\udd52");
		grid3.Children.Add(label5);
		label6.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension35.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension165 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider46 = new XamlServiceProvider();
		Type? typeFromHandle38 = typeof(IProvideValueTarget);
		object[] array37 = new object[0 + 11];
		array37[0] = label6;
		array37[1] = grid3;
		array37[2] = verticalStackLayout2;
		array37[3] = grid5;
		array37[4] = verticalStackLayout3;
		array37[5] = border;
		array37[6] = verticalStackLayout13;
		array37[7] = verticalStackLayout14;
		array37[8] = collectionView;
		array37[9] = grid32;
		array37[10] = tripsPage;
		object obj44;
		xamlServiceProvider46.Add(typeFromHandle38, obj44 = new SimpleValueTargetProvider(array37, VisualElement.StyleProperty, new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider46.Add(typeof(IReferenceProvider), obj44);
		xamlServiceProvider46.Add(typeof(IRootObjectProvider), obj44);
		xamlServiceProvider46.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(208, 49)));
		object obj45 = staticResourceExtension165.ProvideValue(xamlServiceProvider46);
		label6.SetValue(VisualElement.StyleProperty, (obj45 == null || !typeof(BindingBase).IsAssignableFrom(obj45.GetType())) ? obj45 : obj45);
		translateExtension14.Text = "TripsPage_AvgSpeed";
		BindingBase binding15 = ((IMarkupExtension<BindingBase>)translateExtension14).ProvideValue((IServiceProvider)null);
		label6.SetBinding(Label.TextProperty, binding15);
		grid3.Children.Add(label6);
		verticalStackLayout2.Children.Add(grid3);
		label7.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension36.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension166 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider47 = new XamlServiceProvider();
		Type? typeFromHandle39 = typeof(IProvideValueTarget);
		object[] array38 = new object[0 + 10];
		array38[0] = label7;
		array38[1] = verticalStackLayout2;
		array38[2] = grid5;
		array38[3] = verticalStackLayout3;
		array38[4] = border;
		array38[5] = verticalStackLayout13;
		array38[6] = verticalStackLayout14;
		array38[7] = collectionView;
		array38[8] = grid32;
		array38[9] = tripsPage;
		object obj46;
		xamlServiceProvider47.Add(typeFromHandle39, obj46 = new SimpleValueTargetProvider(array38, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider47.Add(typeof(IReferenceProvider), obj46);
		xamlServiceProvider47.Add(typeof(IRootObjectProvider), obj46);
		xamlServiceProvider47.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(213, 45)));
		object obj47 = staticResourceExtension166.ProvideValue(xamlServiceProvider47);
		label7.SetValue(VisualElement.StyleProperty, (obj47 == null || !typeof(BindingBase).IsAssignableFrom(obj47.GetType())) ? obj47 : obj47);
		bindingExtension6.StringFormat = "{0:0.#}";
		bindingExtension6.Path = "AvgSpeed";
		bindingExtension6.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.AvgSpeed, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AvgSpeed = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "AvgSpeed")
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
		label7.SetBinding(Label.TextProperty, typedBinding6);
		verticalStackLayout2.Children.Add(label7);
		label8.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension37.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension167 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider48 = new XamlServiceProvider();
		Type? typeFromHandle40 = typeof(IProvideValueTarget);
		object[] array39 = new object[0 + 10];
		array39[0] = label8;
		array39[1] = verticalStackLayout2;
		array39[2] = grid5;
		array39[3] = verticalStackLayout3;
		array39[4] = border;
		array39[5] = verticalStackLayout13;
		array39[6] = verticalStackLayout14;
		array39[7] = collectionView;
		array39[8] = grid32;
		array39[9] = tripsPage;
		object obj48;
		xamlServiceProvider48.Add(typeFromHandle40, obj48 = new SimpleValueTargetProvider(array39, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider48.Add(typeof(IReferenceProvider), obj48);
		xamlServiceProvider48.Add(typeof(IRootObjectProvider), obj48);
		xamlServiceProvider48.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(217, 45)));
		object obj49 = staticResourceExtension167.ProvideValue(xamlServiceProvider48);
		label8.SetValue(VisualElement.StyleProperty, (obj49 == null || !typeof(BindingBase).IsAssignableFrom(obj49.GetType())) ? obj49 : obj49);
		bindingExtension7.Path = "AvgSpeedUnit";
		bindingExtension7.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.AvgSpeedUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "AvgSpeedUnit")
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
		label8.SetBinding(Label.TextProperty, typedBinding7);
		verticalStackLayout2.Children.Add(label8);
		grid4.SetValue(View.MarginProperty, new Thickness(0.0, 6.0, 0.0, 0.0));
		grid4.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid4.SetValue(Grid.ColumnSpacingProperty, 6.0);
		verticalStackLayout2.Children.Add(grid4);
		grid5.Children.Add(verticalStackLayout2);
		verticalStackLayout3.Children.Add(grid5);
		grid6.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid6.SetValue(Grid.ColumnSpacingProperty, 6.0);
		bindingExtension8.Mode = BindingMode.OneWay;
		bindingExtension8.Path = "DisplayICEDistance";
		bindingExtension8.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DisplayICEDistance, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DisplayICEDistance")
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
		grid6.SetBinding(VisualElement.IsVisibleProperty, typedBinding8);
		label9.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension38.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension168 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider49 = new XamlServiceProvider();
		Type? typeFromHandle41 = typeof(IProvideValueTarget);
		object[] array40 = new object[0 + 9];
		array40[0] = label9;
		array40[1] = grid6;
		array40[2] = verticalStackLayout3;
		array40[3] = border;
		array40[4] = verticalStackLayout13;
		array40[5] = verticalStackLayout14;
		array40[6] = collectionView;
		array40[7] = grid32;
		array40[8] = tripsPage;
		object obj50;
		xamlServiceProvider49.Add(typeFromHandle41, obj50 = new SimpleValueTargetProvider(array40, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider49.Add(typeof(IReferenceProvider), obj50);
		xamlServiceProvider49.Add(typeof(IRootObjectProvider), obj50);
		xamlServiceProvider49.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(232, 41)));
		object obj51 = staticResourceExtension168.ProvideValue(xamlServiceProvider49);
		label9.SetValue(VisualElement.StyleProperty, (obj51 == null || !typeof(BindingBase).IsAssignableFrom(obj51.GetType())) ? obj51 : obj51);
		translateExtension15.Text = "TripsPage_DistanceICE";
		BindingBase binding16 = ((IMarkupExtension<BindingBase>)translateExtension15).ProvideValue((IServiceProvider)null);
		label9.SetBinding(Label.TextProperty, binding16);
		grid6.Children.Add(label9);
		label10.SetValue(Grid.ColumnProperty, 1);
		label10.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		staticResourceExtension39.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension169 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider50 = new XamlServiceProvider();
		Type? typeFromHandle42 = typeof(IProvideValueTarget);
		object[] array41 = new object[0 + 9];
		array41[0] = label10;
		array41[1] = grid6;
		array41[2] = verticalStackLayout3;
		array41[3] = border;
		array41[4] = verticalStackLayout13;
		array41[5] = verticalStackLayout14;
		array41[6] = collectionView;
		array41[7] = grid32;
		array41[8] = tripsPage;
		object obj52;
		xamlServiceProvider50.Add(typeFromHandle42, obj52 = new SimpleValueTargetProvider(array41, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider50.Add(typeof(IReferenceProvider), obj52);
		xamlServiceProvider50.Add(typeof(IRootObjectProvider), obj52);
		xamlServiceProvider50.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(237, 41)));
		object obj53 = staticResourceExtension169.ProvideValue(xamlServiceProvider50);
		label10.SetValue(VisualElement.StyleProperty, (obj53 == null || !typeof(BindingBase).IsAssignableFrom(obj53.GetType())) ? obj53 : obj53);
		bindingExtension9.StringFormat = "{0:0.##}";
		bindingExtension9.Path = "DistanceICE";
		bindingExtension9.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceICE, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DistanceICE = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceICE")
		});
		bindingExtension9.TypedBinding.Mode = bindingExtension9.Mode;
		bindingExtension9.TypedBinding.Converter = bindingExtension9.Converter;
		bindingExtension9.TypedBinding.ConverterParameter = bindingExtension9.ConverterParameter;
		bindingExtension9.TypedBinding.StringFormat = bindingExtension9.StringFormat;
		bindingExtension9.TypedBinding.Source = bindingExtension9.Source;
		bindingExtension9.TypedBinding.UpdateSourceEventName = bindingExtension9.UpdateSourceEventName;
		bindingExtension9.TypedBinding.FallbackValue = bindingExtension9.FallbackValue;
		bindingExtension9.TypedBinding.TargetNullValue = bindingExtension9.TargetNullValue;
		BindingBase typedBinding9 = bindingExtension9.TypedBinding;
		label10.SetBinding(Label.TextProperty, typedBinding9);
		grid6.Children.Add(label10);
		label11.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension40.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension170 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider51 = new XamlServiceProvider();
		Type? typeFromHandle43 = typeof(IProvideValueTarget);
		object[] array42 = new object[0 + 9];
		array42[0] = label11;
		array42[1] = grid6;
		array42[2] = verticalStackLayout3;
		array42[3] = border;
		array42[4] = verticalStackLayout13;
		array42[5] = verticalStackLayout14;
		array42[6] = collectionView;
		array42[7] = grid32;
		array42[8] = tripsPage;
		object obj54;
		xamlServiceProvider51.Add(typeFromHandle43, obj54 = new SimpleValueTargetProvider(array42, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider51.Add(typeof(IReferenceProvider), obj54);
		xamlServiceProvider51.Add(typeof(IRootObjectProvider), obj54);
		xamlServiceProvider51.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(241, 41)));
		object obj55 = staticResourceExtension170.ProvideValue(xamlServiceProvider51);
		label11.SetValue(VisualElement.StyleProperty, (obj55 == null || !typeof(BindingBase).IsAssignableFrom(obj55.GetType())) ? obj55 : obj55);
		bindingExtension10.Path = "DistanceUnit";
		bindingExtension10.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceUnit")
		});
		bindingExtension10.TypedBinding.Mode = bindingExtension10.Mode;
		bindingExtension10.TypedBinding.Converter = bindingExtension10.Converter;
		bindingExtension10.TypedBinding.ConverterParameter = bindingExtension10.ConverterParameter;
		bindingExtension10.TypedBinding.StringFormat = bindingExtension10.StringFormat;
		bindingExtension10.TypedBinding.Source = bindingExtension10.Source;
		bindingExtension10.TypedBinding.UpdateSourceEventName = bindingExtension10.UpdateSourceEventName;
		bindingExtension10.TypedBinding.FallbackValue = bindingExtension10.FallbackValue;
		bindingExtension10.TypedBinding.TargetNullValue = bindingExtension10.TargetNullValue;
		BindingBase typedBinding10 = bindingExtension10.TypedBinding;
		label11.SetBinding(Label.TextProperty, typedBinding10);
		grid6.Children.Add(label11);
		verticalStackLayout3.Children.Add(grid6);
		grid7.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid7.SetValue(Grid.ColumnSpacingProperty, 6.0);
		bindingExtension11.Mode = BindingMode.OneWay;
		bindingExtension11.Path = "DisplayEVDistance";
		bindingExtension11.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DisplayEVDistance, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DisplayEVDistance")
		});
		bindingExtension11.TypedBinding.Mode = bindingExtension11.Mode;
		bindingExtension11.TypedBinding.Converter = bindingExtension11.Converter;
		bindingExtension11.TypedBinding.ConverterParameter = bindingExtension11.ConverterParameter;
		bindingExtension11.TypedBinding.StringFormat = bindingExtension11.StringFormat;
		bindingExtension11.TypedBinding.Source = bindingExtension11.Source;
		bindingExtension11.TypedBinding.UpdateSourceEventName = bindingExtension11.UpdateSourceEventName;
		bindingExtension11.TypedBinding.FallbackValue = bindingExtension11.FallbackValue;
		bindingExtension11.TypedBinding.TargetNullValue = bindingExtension11.TargetNullValue;
		BindingBase typedBinding11 = bindingExtension11.TypedBinding;
		grid7.SetBinding(VisualElement.IsVisibleProperty, typedBinding11);
		label12.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension41.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension171 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider52 = new XamlServiceProvider();
		Type? typeFromHandle44 = typeof(IProvideValueTarget);
		object[] array43 = new object[0 + 9];
		array43[0] = label12;
		array43[1] = grid7;
		array43[2] = verticalStackLayout3;
		array43[3] = border;
		array43[4] = verticalStackLayout13;
		array43[5] = verticalStackLayout14;
		array43[6] = collectionView;
		array43[7] = grid32;
		array43[8] = tripsPage;
		object obj56;
		xamlServiceProvider52.Add(typeFromHandle44, obj56 = new SimpleValueTargetProvider(array43, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider52.Add(typeof(IReferenceProvider), obj56);
		xamlServiceProvider52.Add(typeof(IRootObjectProvider), obj56);
		xamlServiceProvider52.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(252, 41)));
		object obj57 = staticResourceExtension171.ProvideValue(xamlServiceProvider52);
		label12.SetValue(VisualElement.StyleProperty, (obj57 == null || !typeof(BindingBase).IsAssignableFrom(obj57.GetType())) ? obj57 : obj57);
		translateExtension16.Text = "TripsPage_DistanceEV";
		BindingBase binding17 = ((IMarkupExtension<BindingBase>)translateExtension16).ProvideValue((IServiceProvider)null);
		label12.SetBinding(Label.TextProperty, binding17);
		grid7.Children.Add(label12);
		label13.SetValue(Grid.ColumnProperty, 1);
		label13.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		staticResourceExtension42.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension172 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider53 = new XamlServiceProvider();
		Type? typeFromHandle45 = typeof(IProvideValueTarget);
		object[] array44 = new object[0 + 9];
		array44[0] = label13;
		array44[1] = grid7;
		array44[2] = verticalStackLayout3;
		array44[3] = border;
		array44[4] = verticalStackLayout13;
		array44[5] = verticalStackLayout14;
		array44[6] = collectionView;
		array44[7] = grid32;
		array44[8] = tripsPage;
		object obj58;
		xamlServiceProvider53.Add(typeFromHandle45, obj58 = new SimpleValueTargetProvider(array44, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider53.Add(typeof(IReferenceProvider), obj58);
		xamlServiceProvider53.Add(typeof(IRootObjectProvider), obj58);
		xamlServiceProvider53.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(257, 41)));
		object obj59 = staticResourceExtension172.ProvideValue(xamlServiceProvider53);
		label13.SetValue(VisualElement.StyleProperty, (obj59 == null || !typeof(BindingBase).IsAssignableFrom(obj59.GetType())) ? obj59 : obj59);
		bindingExtension12.StringFormat = "{0:0.##}";
		bindingExtension12.Path = "DistanceEV";
		bindingExtension12.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceEV, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DistanceEV = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceEV")
		});
		bindingExtension12.TypedBinding.Mode = bindingExtension12.Mode;
		bindingExtension12.TypedBinding.Converter = bindingExtension12.Converter;
		bindingExtension12.TypedBinding.ConverterParameter = bindingExtension12.ConverterParameter;
		bindingExtension12.TypedBinding.StringFormat = bindingExtension12.StringFormat;
		bindingExtension12.TypedBinding.Source = bindingExtension12.Source;
		bindingExtension12.TypedBinding.UpdateSourceEventName = bindingExtension12.UpdateSourceEventName;
		bindingExtension12.TypedBinding.FallbackValue = bindingExtension12.FallbackValue;
		bindingExtension12.TypedBinding.TargetNullValue = bindingExtension12.TargetNullValue;
		BindingBase typedBinding12 = bindingExtension12.TypedBinding;
		label13.SetBinding(Label.TextProperty, typedBinding12);
		grid7.Children.Add(label13);
		label14.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension43.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension173 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider54 = new XamlServiceProvider();
		Type? typeFromHandle46 = typeof(IProvideValueTarget);
		object[] array45 = new object[0 + 9];
		array45[0] = label14;
		array45[1] = grid7;
		array45[2] = verticalStackLayout3;
		array45[3] = border;
		array45[4] = verticalStackLayout13;
		array45[5] = verticalStackLayout14;
		array45[6] = collectionView;
		array45[7] = grid32;
		array45[8] = tripsPage;
		object obj60;
		xamlServiceProvider54.Add(typeFromHandle46, obj60 = new SimpleValueTargetProvider(array45, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider54.Add(typeof(IReferenceProvider), obj60);
		xamlServiceProvider54.Add(typeof(IRootObjectProvider), obj60);
		xamlServiceProvider54.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(261, 41)));
		object obj61 = staticResourceExtension173.ProvideValue(xamlServiceProvider54);
		label14.SetValue(VisualElement.StyleProperty, (obj61 == null || !typeof(BindingBase).IsAssignableFrom(obj61.GetType())) ? obj61 : obj61);
		bindingExtension13.Path = "DistanceUnit";
		bindingExtension13.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceUnit")
		});
		bindingExtension13.TypedBinding.Mode = bindingExtension13.Mode;
		bindingExtension13.TypedBinding.Converter = bindingExtension13.Converter;
		bindingExtension13.TypedBinding.ConverterParameter = bindingExtension13.ConverterParameter;
		bindingExtension13.TypedBinding.StringFormat = bindingExtension13.StringFormat;
		bindingExtension13.TypedBinding.Source = bindingExtension13.Source;
		bindingExtension13.TypedBinding.UpdateSourceEventName = bindingExtension13.UpdateSourceEventName;
		bindingExtension13.TypedBinding.FallbackValue = bindingExtension13.FallbackValue;
		bindingExtension13.TypedBinding.TargetNullValue = bindingExtension13.TargetNullValue;
		BindingBase typedBinding13 = bindingExtension13.TypedBinding;
		label14.SetBinding(Label.TextProperty, typedBinding13);
		grid7.Children.Add(label14);
		verticalStackLayout3.Children.Add(grid7);
		grid8.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid8.SetValue(Grid.ColumnSpacingProperty, 6.0);
		bindingExtension14.Mode = BindingMode.OneWay;
		bindingExtension14.Path = "DisplayCombinedDistance";
		bindingExtension14.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DisplayCombinedDistance, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DisplayCombinedDistance")
		});
		bindingExtension14.TypedBinding.Mode = bindingExtension14.Mode;
		bindingExtension14.TypedBinding.Converter = bindingExtension14.Converter;
		bindingExtension14.TypedBinding.ConverterParameter = bindingExtension14.ConverterParameter;
		bindingExtension14.TypedBinding.StringFormat = bindingExtension14.StringFormat;
		bindingExtension14.TypedBinding.Source = bindingExtension14.Source;
		bindingExtension14.TypedBinding.UpdateSourceEventName = bindingExtension14.UpdateSourceEventName;
		bindingExtension14.TypedBinding.FallbackValue = bindingExtension14.FallbackValue;
		bindingExtension14.TypedBinding.TargetNullValue = bindingExtension14.TargetNullValue;
		BindingBase typedBinding14 = bindingExtension14.TypedBinding;
		grid8.SetBinding(VisualElement.IsVisibleProperty, typedBinding14);
		label15.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension44.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension174 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider55 = new XamlServiceProvider();
		Type? typeFromHandle47 = typeof(IProvideValueTarget);
		object[] array46 = new object[0 + 9];
		array46[0] = label15;
		array46[1] = grid8;
		array46[2] = verticalStackLayout3;
		array46[3] = border;
		array46[4] = verticalStackLayout13;
		array46[5] = verticalStackLayout14;
		array46[6] = collectionView;
		array46[7] = grid32;
		array46[8] = tripsPage;
		object obj62;
		xamlServiceProvider55.Add(typeFromHandle47, obj62 = new SimpleValueTargetProvider(array46, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider55.Add(typeof(IReferenceProvider), obj62);
		xamlServiceProvider55.Add(typeof(IRootObjectProvider), obj62);
		xamlServiceProvider55.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(272, 41)));
		object obj63 = staticResourceExtension174.ProvideValue(xamlServiceProvider55);
		label15.SetValue(VisualElement.StyleProperty, (obj63 == null || !typeof(BindingBase).IsAssignableFrom(obj63.GetType())) ? obj63 : obj63);
		translateExtension17.Text = "TripsPage_DistanceHybrid";
		BindingBase binding18 = ((IMarkupExtension<BindingBase>)translateExtension17).ProvideValue((IServiceProvider)null);
		label15.SetBinding(Label.TextProperty, binding18);
		grid8.Children.Add(label15);
		label16.SetValue(Grid.ColumnProperty, 1);
		label16.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		staticResourceExtension45.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension175 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider56 = new XamlServiceProvider();
		Type? typeFromHandle48 = typeof(IProvideValueTarget);
		object[] array47 = new object[0 + 9];
		array47[0] = label16;
		array47[1] = grid8;
		array47[2] = verticalStackLayout3;
		array47[3] = border;
		array47[4] = verticalStackLayout13;
		array47[5] = verticalStackLayout14;
		array47[6] = collectionView;
		array47[7] = grid32;
		array47[8] = tripsPage;
		object obj64;
		xamlServiceProvider56.Add(typeFromHandle48, obj64 = new SimpleValueTargetProvider(array47, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider56.Add(typeof(IReferenceProvider), obj64);
		xamlServiceProvider56.Add(typeof(IRootObjectProvider), obj64);
		xamlServiceProvider56.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(277, 41)));
		object obj65 = staticResourceExtension175.ProvideValue(xamlServiceProvider56);
		label16.SetValue(VisualElement.StyleProperty, (obj65 == null || !typeof(BindingBase).IsAssignableFrom(obj65.GetType())) ? obj65 : obj65);
		bindingExtension15.StringFormat = "{0:0.##}";
		bindingExtension15.Path = "DistanceCombined";
		bindingExtension15.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceCombined, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DistanceCombined = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceCombined")
		});
		bindingExtension15.TypedBinding.Mode = bindingExtension15.Mode;
		bindingExtension15.TypedBinding.Converter = bindingExtension15.Converter;
		bindingExtension15.TypedBinding.ConverterParameter = bindingExtension15.ConverterParameter;
		bindingExtension15.TypedBinding.StringFormat = bindingExtension15.StringFormat;
		bindingExtension15.TypedBinding.Source = bindingExtension15.Source;
		bindingExtension15.TypedBinding.UpdateSourceEventName = bindingExtension15.UpdateSourceEventName;
		bindingExtension15.TypedBinding.FallbackValue = bindingExtension15.FallbackValue;
		bindingExtension15.TypedBinding.TargetNullValue = bindingExtension15.TargetNullValue;
		BindingBase typedBinding15 = bindingExtension15.TypedBinding;
		label16.SetBinding(Label.TextProperty, typedBinding15);
		grid8.Children.Add(label16);
		label17.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension46.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension176 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider57 = new XamlServiceProvider();
		Type? typeFromHandle49 = typeof(IProvideValueTarget);
		object[] array48 = new object[0 + 9];
		array48[0] = label17;
		array48[1] = grid8;
		array48[2] = verticalStackLayout3;
		array48[3] = border;
		array48[4] = verticalStackLayout13;
		array48[5] = verticalStackLayout14;
		array48[6] = collectionView;
		array48[7] = grid32;
		array48[8] = tripsPage;
		object obj66;
		xamlServiceProvider57.Add(typeFromHandle49, obj66 = new SimpleValueTargetProvider(array48, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider57.Add(typeof(IReferenceProvider), obj66);
		xamlServiceProvider57.Add(typeof(IRootObjectProvider), obj66);
		xamlServiceProvider57.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(281, 41)));
		object obj67 = staticResourceExtension176.ProvideValue(xamlServiceProvider57);
		label17.SetValue(VisualElement.StyleProperty, (obj67 == null || !typeof(BindingBase).IsAssignableFrom(obj67.GetType())) ? obj67 : obj67);
		bindingExtension16.Path = "DistanceUnit";
		bindingExtension16.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceUnit")
		});
		bindingExtension16.TypedBinding.Mode = bindingExtension16.Mode;
		bindingExtension16.TypedBinding.Converter = bindingExtension16.Converter;
		bindingExtension16.TypedBinding.ConverterParameter = bindingExtension16.ConverterParameter;
		bindingExtension16.TypedBinding.StringFormat = bindingExtension16.StringFormat;
		bindingExtension16.TypedBinding.Source = bindingExtension16.Source;
		bindingExtension16.TypedBinding.UpdateSourceEventName = bindingExtension16.UpdateSourceEventName;
		bindingExtension16.TypedBinding.FallbackValue = bindingExtension16.FallbackValue;
		bindingExtension16.TypedBinding.TargetNullValue = bindingExtension16.TargetNullValue;
		BindingBase typedBinding16 = bindingExtension16.TypedBinding;
		label17.SetBinding(Label.TextProperty, typedBinding16);
		grid8.Children.Add(label17);
		verticalStackLayout3.Children.Add(grid8);
		grid9.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		grid9.SetValue(Grid.ColumnSpacingProperty, 6.0);
		bindingExtension17.Mode = BindingMode.OneWay;
		bindingExtension17.Path = "DisplayUnknownDistance";
		bindingExtension17.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DisplayUnknownDistance, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DisplayUnknownDistance")
		});
		bindingExtension17.TypedBinding.Mode = bindingExtension17.Mode;
		bindingExtension17.TypedBinding.Converter = bindingExtension17.Converter;
		bindingExtension17.TypedBinding.ConverterParameter = bindingExtension17.ConverterParameter;
		bindingExtension17.TypedBinding.StringFormat = bindingExtension17.StringFormat;
		bindingExtension17.TypedBinding.Source = bindingExtension17.Source;
		bindingExtension17.TypedBinding.UpdateSourceEventName = bindingExtension17.UpdateSourceEventName;
		bindingExtension17.TypedBinding.FallbackValue = bindingExtension17.FallbackValue;
		bindingExtension17.TypedBinding.TargetNullValue = bindingExtension17.TargetNullValue;
		BindingBase typedBinding17 = bindingExtension17.TypedBinding;
		grid9.SetBinding(VisualElement.IsVisibleProperty, typedBinding17);
		label18.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension47.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension177 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider58 = new XamlServiceProvider();
		Type? typeFromHandle50 = typeof(IProvideValueTarget);
		object[] array49 = new object[0 + 9];
		array49[0] = label18;
		array49[1] = grid9;
		array49[2] = verticalStackLayout3;
		array49[3] = border;
		array49[4] = verticalStackLayout13;
		array49[5] = verticalStackLayout14;
		array49[6] = collectionView;
		array49[7] = grid32;
		array49[8] = tripsPage;
		object obj68;
		xamlServiceProvider58.Add(typeFromHandle50, obj68 = new SimpleValueTargetProvider(array49, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider58.Add(typeof(IReferenceProvider), obj68);
		xamlServiceProvider58.Add(typeof(IRootObjectProvider), obj68);
		xamlServiceProvider58.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(291, 41)));
		object obj69 = staticResourceExtension177.ProvideValue(xamlServiceProvider58);
		label18.SetValue(VisualElement.StyleProperty, (obj69 == null || !typeof(BindingBase).IsAssignableFrom(obj69.GetType())) ? obj69 : obj69);
		translateExtension18.Text = "TripsPage_DistanceUnknown";
		BindingBase binding19 = ((IMarkupExtension<BindingBase>)translateExtension18).ProvideValue((IServiceProvider)null);
		label18.SetBinding(Label.TextProperty, binding19);
		grid9.Children.Add(label18);
		label19.SetValue(Grid.ColumnProperty, 1);
		label19.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		staticResourceExtension48.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension178 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider59 = new XamlServiceProvider();
		Type? typeFromHandle51 = typeof(IProvideValueTarget);
		object[] array50 = new object[0 + 9];
		array50[0] = label19;
		array50[1] = grid9;
		array50[2] = verticalStackLayout3;
		array50[3] = border;
		array50[4] = verticalStackLayout13;
		array50[5] = verticalStackLayout14;
		array50[6] = collectionView;
		array50[7] = grid32;
		array50[8] = tripsPage;
		object obj70;
		xamlServiceProvider59.Add(typeFromHandle51, obj70 = new SimpleValueTargetProvider(array50, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider59.Add(typeof(IReferenceProvider), obj70);
		xamlServiceProvider59.Add(typeof(IRootObjectProvider), obj70);
		xamlServiceProvider59.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(296, 41)));
		object obj71 = staticResourceExtension178.ProvideValue(xamlServiceProvider59);
		label19.SetValue(VisualElement.StyleProperty, (obj71 == null || !typeof(BindingBase).IsAssignableFrom(obj71.GetType())) ? obj71 : obj71);
		bindingExtension18.StringFormat = "{0:0.##}";
		bindingExtension18.Path = "DistanceUnknown";
		bindingExtension18.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceUnknown, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.DistanceUnknown = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceUnknown")
		});
		bindingExtension18.TypedBinding.Mode = bindingExtension18.Mode;
		bindingExtension18.TypedBinding.Converter = bindingExtension18.Converter;
		bindingExtension18.TypedBinding.ConverterParameter = bindingExtension18.ConverterParameter;
		bindingExtension18.TypedBinding.StringFormat = bindingExtension18.StringFormat;
		bindingExtension18.TypedBinding.Source = bindingExtension18.Source;
		bindingExtension18.TypedBinding.UpdateSourceEventName = bindingExtension18.UpdateSourceEventName;
		bindingExtension18.TypedBinding.FallbackValue = bindingExtension18.FallbackValue;
		bindingExtension18.TypedBinding.TargetNullValue = bindingExtension18.TargetNullValue;
		BindingBase typedBinding18 = bindingExtension18.TypedBinding;
		label19.SetBinding(Label.TextProperty, typedBinding18);
		grid9.Children.Add(label19);
		label20.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension49.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension179 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider60 = new XamlServiceProvider();
		Type? typeFromHandle52 = typeof(IProvideValueTarget);
		object[] array51 = new object[0 + 9];
		array51[0] = label20;
		array51[1] = grid9;
		array51[2] = verticalStackLayout3;
		array51[3] = border;
		array51[4] = verticalStackLayout13;
		array51[5] = verticalStackLayout14;
		array51[6] = collectionView;
		array51[7] = grid32;
		array51[8] = tripsPage;
		object obj72;
		xamlServiceProvider60.Add(typeFromHandle52, obj72 = new SimpleValueTargetProvider(array51, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider60.Add(typeof(IReferenceProvider), obj72);
		xamlServiceProvider60.Add(typeof(IRootObjectProvider), obj72);
		xamlServiceProvider60.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(300, 41)));
		object obj73 = staticResourceExtension179.ProvideValue(xamlServiceProvider60);
		label20.SetValue(VisualElement.StyleProperty, (obj73 == null || !typeof(BindingBase).IsAssignableFrom(obj73.GetType())) ? obj73 : obj73);
		bindingExtension19.Path = "DistanceUnit";
		bindingExtension19.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DistanceUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DistanceUnit")
		});
		bindingExtension19.TypedBinding.Mode = bindingExtension19.Mode;
		bindingExtension19.TypedBinding.Converter = bindingExtension19.Converter;
		bindingExtension19.TypedBinding.ConverterParameter = bindingExtension19.ConverterParameter;
		bindingExtension19.TypedBinding.StringFormat = bindingExtension19.StringFormat;
		bindingExtension19.TypedBinding.Source = bindingExtension19.Source;
		bindingExtension19.TypedBinding.UpdateSourceEventName = bindingExtension19.UpdateSourceEventName;
		bindingExtension19.TypedBinding.FallbackValue = bindingExtension19.FallbackValue;
		bindingExtension19.TypedBinding.TargetNullValue = bindingExtension19.TargetNullValue;
		BindingBase typedBinding19 = bindingExtension19.TypedBinding;
		label20.SetBinding(Label.TextProperty, typedBinding19);
		grid9.Children.Add(label20);
		verticalStackLayout3.Children.Add(grid9);
		border.SetValue(Border.ContentProperty, verticalStackLayout3);
		verticalStackLayout13.Children.Add(border);
		border2.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		bindingExtension20.Mode = BindingMode.OneWay;
		bindingExtension20.Path = "HasICEData";
		bindingExtension20.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.HasICEData, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "HasICEData")
		});
		bindingExtension20.TypedBinding.Mode = bindingExtension20.Mode;
		bindingExtension20.TypedBinding.Converter = bindingExtension20.Converter;
		bindingExtension20.TypedBinding.ConverterParameter = bindingExtension20.ConverterParameter;
		bindingExtension20.TypedBinding.StringFormat = bindingExtension20.StringFormat;
		bindingExtension20.TypedBinding.Source = bindingExtension20.Source;
		bindingExtension20.TypedBinding.UpdateSourceEventName = bindingExtension20.UpdateSourceEventName;
		bindingExtension20.TypedBinding.FallbackValue = bindingExtension20.FallbackValue;
		bindingExtension20.TypedBinding.TargetNullValue = bindingExtension20.TargetNullValue;
		BindingBase typedBinding20 = bindingExtension20.TypedBinding;
		border2.SetBinding(VisualElement.IsVisibleProperty, typedBinding20);
		staticResourceExtension50.Key = "MetricTileStyle";
		StaticResourceExtension staticResourceExtension180 = new StaticResourceExtension
		{
			Key = "MetricTileStyle"
		};
		XamlServiceProvider xamlServiceProvider61 = new XamlServiceProvider();
		Type? typeFromHandle53 = typeof(IProvideValueTarget);
		object[] array52 = new object[0 + 6];
		array52[0] = border2;
		array52[1] = verticalStackLayout13;
		array52[2] = verticalStackLayout14;
		array52[3] = collectionView;
		array52[4] = grid32;
		array52[5] = tripsPage;
		object obj74;
		xamlServiceProvider61.Add(typeFromHandle53, obj74 = new SimpleValueTargetProvider(array52, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider61.Add(typeof(IReferenceProvider), obj74);
		xamlServiceProvider61.Add(typeof(IRootObjectProvider), obj74);
		xamlServiceProvider61.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(315, 29)));
		object obj75 = staticResourceExtension180.ProvideValue(xamlServiceProvider61);
		border2.SetValue(VisualElement.StyleProperty, (obj75 == null || !typeof(BindingBase).IsAssignableFrom(obj75.GetType())) ? obj75 : obj75);
		grid16.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		verticalStackLayout4.SetValue(Grid.ColumnProperty, 0);
		grid10.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label21.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension51.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension181 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider62 = new XamlServiceProvider();
		Type? typeFromHandle54 = typeof(IProvideValueTarget);
		object[] array53 = new object[0 + 10];
		array53[0] = label21;
		array53[1] = grid10;
		array53[2] = verticalStackLayout4;
		array53[3] = grid16;
		array53[4] = border2;
		array53[5] = verticalStackLayout13;
		array53[6] = verticalStackLayout14;
		array53[7] = collectionView;
		array53[8] = grid32;
		array53[9] = tripsPage;
		object obj76;
		xamlServiceProvider62.Add(typeFromHandle54, obj76 = new SimpleValueTargetProvider(array53, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider62.Add(typeof(IReferenceProvider), obj76);
		xamlServiceProvider62.Add(typeof(IRootObjectProvider), obj76);
		xamlServiceProvider62.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(321, 45)));
		object obj77 = staticResourceExtension181.ProvideValue(xamlServiceProvider62);
		label21.SetValue(VisualElement.StyleProperty, (obj77 == null || !typeof(BindingBase).IsAssignableFrom(obj77.GetType())) ? obj77 : obj77);
		label21.SetValue(Label.TextProperty, "\ud83d\udee2\ufe0f");
		grid10.Children.Add(label21);
		label22.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension52.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension182 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider63 = new XamlServiceProvider();
		Type? typeFromHandle55 = typeof(IProvideValueTarget);
		object[] array54 = new object[0 + 10];
		array54[0] = label22;
		array54[1] = grid10;
		array54[2] = verticalStackLayout4;
		array54[3] = grid16;
		array54[4] = border2;
		array54[5] = verticalStackLayout13;
		array54[6] = verticalStackLayout14;
		array54[7] = collectionView;
		array54[8] = grid32;
		array54[9] = tripsPage;
		object obj78;
		xamlServiceProvider63.Add(typeFromHandle55, obj78 = new SimpleValueTargetProvider(array54, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider63.Add(typeof(IReferenceProvider), obj78);
		xamlServiceProvider63.Add(typeof(IRootObjectProvider), obj78);
		xamlServiceProvider63.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(325, 45)));
		object obj79 = staticResourceExtension182.ProvideValue(xamlServiceProvider63);
		label22.SetValue(VisualElement.StyleProperty, (obj79 == null || !typeof(BindingBase).IsAssignableFrom(obj79.GetType())) ? obj79 : obj79);
		translateExtension19.Text = "TripsPage_FuelUsed";
		BindingBase binding20 = ((IMarkupExtension<BindingBase>)translateExtension19).ProvideValue((IServiceProvider)null);
		label22.SetBinding(Label.TextProperty, binding20);
		grid10.Children.Add(label22);
		verticalStackLayout4.Children.Add(grid10);
		label23.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension53.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension183 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider64 = new XamlServiceProvider();
		Type? typeFromHandle56 = typeof(IProvideValueTarget);
		object[] array55 = new object[0 + 9];
		array55[0] = label23;
		array55[1] = verticalStackLayout4;
		array55[2] = grid16;
		array55[3] = border2;
		array55[4] = verticalStackLayout13;
		array55[5] = verticalStackLayout14;
		array55[6] = collectionView;
		array55[7] = grid32;
		array55[8] = tripsPage;
		object obj80;
		xamlServiceProvider64.Add(typeFromHandle56, obj80 = new SimpleValueTargetProvider(array55, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider64.Add(typeof(IReferenceProvider), obj80);
		xamlServiceProvider64.Add(typeof(IRootObjectProvider), obj80);
		xamlServiceProvider64.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(330, 41)));
		object obj81 = staticResourceExtension183.ProvideValue(xamlServiceProvider64);
		label23.SetValue(VisualElement.StyleProperty, (obj81 == null || !typeof(BindingBase).IsAssignableFrom(obj81.GetType())) ? obj81 : obj81);
		bindingExtension21.StringFormat = "{0:0.#}";
		bindingExtension21.Path = "FuelUsed";
		bindingExtension21.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.FuelUsed, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.FuelUsed = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "FuelUsed")
		});
		bindingExtension21.TypedBinding.Mode = bindingExtension21.Mode;
		bindingExtension21.TypedBinding.Converter = bindingExtension21.Converter;
		bindingExtension21.TypedBinding.ConverterParameter = bindingExtension21.ConverterParameter;
		bindingExtension21.TypedBinding.StringFormat = bindingExtension21.StringFormat;
		bindingExtension21.TypedBinding.Source = bindingExtension21.Source;
		bindingExtension21.TypedBinding.UpdateSourceEventName = bindingExtension21.UpdateSourceEventName;
		bindingExtension21.TypedBinding.FallbackValue = bindingExtension21.FallbackValue;
		bindingExtension21.TypedBinding.TargetNullValue = bindingExtension21.TargetNullValue;
		BindingBase typedBinding21 = bindingExtension21.TypedBinding;
		label23.SetBinding(Label.TextProperty, typedBinding21);
		verticalStackLayout4.Children.Add(label23);
		label24.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension54.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension184 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider65 = new XamlServiceProvider();
		Type? typeFromHandle57 = typeof(IProvideValueTarget);
		object[] array56 = new object[0 + 9];
		array56[0] = label24;
		array56[1] = verticalStackLayout4;
		array56[2] = grid16;
		array56[3] = border2;
		array56[4] = verticalStackLayout13;
		array56[5] = verticalStackLayout14;
		array56[6] = collectionView;
		array56[7] = grid32;
		array56[8] = tripsPage;
		object obj82;
		xamlServiceProvider65.Add(typeFromHandle57, obj82 = new SimpleValueTargetProvider(array56, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider65.Add(typeof(IReferenceProvider), obj82);
		xamlServiceProvider65.Add(typeof(IRootObjectProvider), obj82);
		xamlServiceProvider65.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(334, 41)));
		object obj83 = staticResourceExtension184.ProvideValue(xamlServiceProvider65);
		label24.SetValue(VisualElement.StyleProperty, (obj83 == null || !typeof(BindingBase).IsAssignableFrom(obj83.GetType())) ? obj83 : obj83);
		bindingExtension22.Path = "FuelUsedUnit";
		bindingExtension22.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.FuelUsedUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "FuelUsedUnit")
		});
		bindingExtension22.TypedBinding.Mode = bindingExtension22.Mode;
		bindingExtension22.TypedBinding.Converter = bindingExtension22.Converter;
		bindingExtension22.TypedBinding.ConverterParameter = bindingExtension22.ConverterParameter;
		bindingExtension22.TypedBinding.StringFormat = bindingExtension22.StringFormat;
		bindingExtension22.TypedBinding.Source = bindingExtension22.Source;
		bindingExtension22.TypedBinding.UpdateSourceEventName = bindingExtension22.UpdateSourceEventName;
		bindingExtension22.TypedBinding.FallbackValue = bindingExtension22.FallbackValue;
		bindingExtension22.TypedBinding.TargetNullValue = bindingExtension22.TargetNullValue;
		BindingBase typedBinding22 = bindingExtension22.TypedBinding;
		label24.SetBinding(Label.TextProperty, typedBinding22);
		verticalStackLayout4.Children.Add(label24);
		grid11.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid11.SetValue(Grid.ColumnSpacingProperty, 6.0);
		verticalStackLayout4.Children.Add(grid11);
		grid16.Children.Add(verticalStackLayout4);
		verticalStackLayout5.SetValue(Grid.ColumnProperty, 1);
		grid12.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label25.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension55.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension185 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider66 = new XamlServiceProvider();
		Type? typeFromHandle58 = typeof(IProvideValueTarget);
		object[] array57 = new object[0 + 10];
		array57[0] = label25;
		array57[1] = grid12;
		array57[2] = verticalStackLayout5;
		array57[3] = grid16;
		array57[4] = border2;
		array57[5] = verticalStackLayout13;
		array57[6] = verticalStackLayout14;
		array57[7] = collectionView;
		array57[8] = grid32;
		array57[9] = tripsPage;
		object obj84;
		xamlServiceProvider66.Add(typeFromHandle58, obj84 = new SimpleValueTargetProvider(array57, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider66.Add(typeof(IReferenceProvider), obj84);
		xamlServiceProvider66.Add(typeof(IRootObjectProvider), obj84);
		xamlServiceProvider66.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(343, 45)));
		object obj85 = staticResourceExtension185.ProvideValue(xamlServiceProvider66);
		label25.SetValue(VisualElement.StyleProperty, (obj85 == null || !typeof(BindingBase).IsAssignableFrom(obj85.GetType())) ? obj85 : obj85);
		label25.SetValue(Label.TextProperty, "\ud83d\udcc9");
		grid12.Children.Add(label25);
		label26.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension56.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension186 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider67 = new XamlServiceProvider();
		Type? typeFromHandle59 = typeof(IProvideValueTarget);
		object[] array58 = new object[0 + 10];
		array58[0] = label26;
		array58[1] = grid12;
		array58[2] = verticalStackLayout5;
		array58[3] = grid16;
		array58[4] = border2;
		array58[5] = verticalStackLayout13;
		array58[6] = verticalStackLayout14;
		array58[7] = collectionView;
		array58[8] = grid32;
		array58[9] = tripsPage;
		object obj86;
		xamlServiceProvider67.Add(typeFromHandle59, obj86 = new SimpleValueTargetProvider(array58, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider67.Add(typeof(IReferenceProvider), obj86);
		xamlServiceProvider67.Add(typeof(IRootObjectProvider), obj86);
		xamlServiceProvider67.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(347, 45)));
		object obj87 = staticResourceExtension186.ProvideValue(xamlServiceProvider67);
		label26.SetValue(VisualElement.StyleProperty, (obj87 == null || !typeof(BindingBase).IsAssignableFrom(obj87.GetType())) ? obj87 : obj87);
		translateExtension20.Text = "TripsPage_Consumption";
		BindingBase binding21 = ((IMarkupExtension<BindingBase>)translateExtension20).ProvideValue((IServiceProvider)null);
		label26.SetBinding(Label.TextProperty, binding21);
		grid12.Children.Add(label26);
		verticalStackLayout5.Children.Add(grid12);
		label27.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension57.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension187 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider68 = new XamlServiceProvider();
		Type? typeFromHandle60 = typeof(IProvideValueTarget);
		object[] array59 = new object[0 + 9];
		array59[0] = label27;
		array59[1] = verticalStackLayout5;
		array59[2] = grid16;
		array59[3] = border2;
		array59[4] = verticalStackLayout13;
		array59[5] = verticalStackLayout14;
		array59[6] = collectionView;
		array59[7] = grid32;
		array59[8] = tripsPage;
		object obj88;
		xamlServiceProvider68.Add(typeFromHandle60, obj88 = new SimpleValueTargetProvider(array59, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider68.Add(typeof(IReferenceProvider), obj88);
		xamlServiceProvider68.Add(typeof(IRootObjectProvider), obj88);
		xamlServiceProvider68.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(353, 41)));
		object obj89 = staticResourceExtension187.ProvideValue(xamlServiceProvider68);
		label27.SetValue(VisualElement.StyleProperty, (obj89 == null || !typeof(BindingBase).IsAssignableFrom(obj89.GetType())) ? obj89 : obj89);
		bindingExtension23.StringFormat = "{0:0.##}";
		bindingExtension23.Path = "AvgFuelConsumption";
		bindingExtension23.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.AvgFuelConsumption, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AvgFuelConsumption = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "AvgFuelConsumption")
		});
		bindingExtension23.TypedBinding.Mode = bindingExtension23.Mode;
		bindingExtension23.TypedBinding.Converter = bindingExtension23.Converter;
		bindingExtension23.TypedBinding.ConverterParameter = bindingExtension23.ConverterParameter;
		bindingExtension23.TypedBinding.StringFormat = bindingExtension23.StringFormat;
		bindingExtension23.TypedBinding.Source = bindingExtension23.Source;
		bindingExtension23.TypedBinding.UpdateSourceEventName = bindingExtension23.UpdateSourceEventName;
		bindingExtension23.TypedBinding.FallbackValue = bindingExtension23.FallbackValue;
		bindingExtension23.TypedBinding.TargetNullValue = bindingExtension23.TargetNullValue;
		BindingBase typedBinding23 = bindingExtension23.TypedBinding;
		label27.SetBinding(Label.TextProperty, typedBinding23);
		verticalStackLayout5.Children.Add(label27);
		label28.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension58.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension188 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider69 = new XamlServiceProvider();
		Type? typeFromHandle61 = typeof(IProvideValueTarget);
		object[] array60 = new object[0 + 9];
		array60[0] = label28;
		array60[1] = verticalStackLayout5;
		array60[2] = grid16;
		array60[3] = border2;
		array60[4] = verticalStackLayout13;
		array60[5] = verticalStackLayout14;
		array60[6] = collectionView;
		array60[7] = grid32;
		array60[8] = tripsPage;
		object obj90;
		xamlServiceProvider69.Add(typeFromHandle61, obj90 = new SimpleValueTargetProvider(array60, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider69.Add(typeof(IReferenceProvider), obj90);
		xamlServiceProvider69.Add(typeof(IRootObjectProvider), obj90);
		xamlServiceProvider69.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(357, 41)));
		object obj91 = staticResourceExtension188.ProvideValue(xamlServiceProvider69);
		label28.SetValue(VisualElement.StyleProperty, (obj91 == null || !typeof(BindingBase).IsAssignableFrom(obj91.GetType())) ? obj91 : obj91);
		bindingExtension24.Path = "AvgFuelConsumptionUnit";
		bindingExtension24.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.AvgFuelConsumptionUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "AvgFuelConsumptionUnit")
		});
		bindingExtension24.TypedBinding.Mode = bindingExtension24.Mode;
		bindingExtension24.TypedBinding.Converter = bindingExtension24.Converter;
		bindingExtension24.TypedBinding.ConverterParameter = bindingExtension24.ConverterParameter;
		bindingExtension24.TypedBinding.StringFormat = bindingExtension24.StringFormat;
		bindingExtension24.TypedBinding.Source = bindingExtension24.Source;
		bindingExtension24.TypedBinding.UpdateSourceEventName = bindingExtension24.UpdateSourceEventName;
		bindingExtension24.TypedBinding.FallbackValue = bindingExtension24.FallbackValue;
		bindingExtension24.TypedBinding.TargetNullValue = bindingExtension24.TargetNullValue;
		BindingBase typedBinding24 = bindingExtension24.TypedBinding;
		label28.SetBinding(Label.TextProperty, typedBinding24);
		verticalStackLayout5.Children.Add(label28);
		grid13.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid13.SetValue(Grid.ColumnSpacingProperty, 6.0);
		verticalStackLayout5.Children.Add(grid13);
		grid16.Children.Add(verticalStackLayout5);
		verticalStackLayout6.SetValue(Grid.ColumnProperty, 2);
		grid14.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label29.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension59.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension189 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider70 = new XamlServiceProvider();
		Type? typeFromHandle62 = typeof(IProvideValueTarget);
		object[] array61 = new object[0 + 10];
		array61[0] = label29;
		array61[1] = grid14;
		array61[2] = verticalStackLayout6;
		array61[3] = grid16;
		array61[4] = border2;
		array61[5] = verticalStackLayout13;
		array61[6] = verticalStackLayout14;
		array61[7] = collectionView;
		array61[8] = grid32;
		array61[9] = tripsPage;
		object obj92;
		xamlServiceProvider70.Add(typeFromHandle62, obj92 = new SimpleValueTargetProvider(array61, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider70.Add(typeof(IReferenceProvider), obj92);
		xamlServiceProvider70.Add(typeof(IRootObjectProvider), obj92);
		xamlServiceProvider70.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(366, 45)));
		object obj93 = staticResourceExtension189.ProvideValue(xamlServiceProvider70);
		label29.SetValue(VisualElement.StyleProperty, (obj93 == null || !typeof(BindingBase).IsAssignableFrom(obj93.GetType())) ? obj93 : obj93);
		label29.SetValue(Label.TextProperty, "\ud83d\udcb0");
		grid14.Children.Add(label29);
		label30.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension60.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension190 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider71 = new XamlServiceProvider();
		Type? typeFromHandle63 = typeof(IProvideValueTarget);
		object[] array62 = new object[0 + 10];
		array62[0] = label30;
		array62[1] = grid14;
		array62[2] = verticalStackLayout6;
		array62[3] = grid16;
		array62[4] = border2;
		array62[5] = verticalStackLayout13;
		array62[6] = verticalStackLayout14;
		array62[7] = collectionView;
		array62[8] = grid32;
		array62[9] = tripsPage;
		object obj94;
		xamlServiceProvider71.Add(typeFromHandle63, obj94 = new SimpleValueTargetProvider(array62, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider71.Add(typeof(IReferenceProvider), obj94);
		xamlServiceProvider71.Add(typeof(IRootObjectProvider), obj94);
		xamlServiceProvider71.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(370, 45)));
		object obj95 = staticResourceExtension190.ProvideValue(xamlServiceProvider71);
		label30.SetValue(VisualElement.StyleProperty, (obj95 == null || !typeof(BindingBase).IsAssignableFrom(obj95.GetType())) ? obj95 : obj95);
		translateExtension21.Text = "TripsPage_CostsFE";
		BindingBase binding22 = ((IMarkupExtension<BindingBase>)translateExtension21).ProvideValue((IServiceProvider)null);
		label30.SetBinding(Label.TextProperty, binding22);
		grid14.Children.Add(label30);
		verticalStackLayout6.Children.Add(grid14);
		label31.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension61.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension191 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider72 = new XamlServiceProvider();
		Type? typeFromHandle64 = typeof(IProvideValueTarget);
		object[] array63 = new object[0 + 9];
		array63[0] = label31;
		array63[1] = verticalStackLayout6;
		array63[2] = grid16;
		array63[3] = border2;
		array63[4] = verticalStackLayout13;
		array63[5] = verticalStackLayout14;
		array63[6] = collectionView;
		array63[7] = grid32;
		array63[8] = tripsPage;
		object obj96;
		xamlServiceProvider72.Add(typeFromHandle64, obj96 = new SimpleValueTargetProvider(array63, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider72.Add(typeof(IReferenceProvider), obj96);
		xamlServiceProvider72.Add(typeof(IRootObjectProvider), obj96);
		xamlServiceProvider72.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(381, 41)));
		object obj97 = staticResourceExtension191.ProvideValue(xamlServiceProvider72);
		label31.SetValue(VisualElement.StyleProperty, (obj97 == null || !typeof(BindingBase).IsAssignableFrom(obj97.GetType())) ? obj97 : obj97);
		bindingExtension25.Mode = BindingMode.OneWay;
		staticResourceExtension62.Key = "DoubleToCurrencyStringConverter";
		StaticResourceExtension staticResourceExtension192 = new StaticResourceExtension
		{
			Key = "DoubleToCurrencyStringConverter"
		};
		XamlServiceProvider xamlServiceProvider73 = new XamlServiceProvider();
		Type? typeFromHandle65 = typeof(IProvideValueTarget);
		object[] array64 = new object[0 + 10];
		array64[0] = bindingExtension25;
		array64[1] = label31;
		array64[2] = verticalStackLayout6;
		array64[3] = grid16;
		array64[4] = border2;
		array64[5] = verticalStackLayout13;
		array64[6] = verticalStackLayout14;
		array64[7] = collectionView;
		array64[8] = grid32;
		array64[9] = tripsPage;
		object obj98;
		xamlServiceProvider73.Add(typeFromHandle65, obj98 = new SimpleValueTargetProvider(array64, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider73.Add(typeof(IReferenceProvider), obj98);
		xamlServiceProvider73.Add(typeof(IRootObjectProvider), obj98);
		xamlServiceProvider73.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(382, 41)));
		object converter = staticResourceExtension192.ProvideValue(xamlServiceProvider73);
		bindingExtension25.Converter = (IValueConverter)converter;
		bindingExtension25.Path = "FuelCosts";
		bindingExtension25.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.FuelCosts, true) : default((double, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "FuelCosts")
		});
		bindingExtension25.TypedBinding.Mode = bindingExtension25.Mode;
		bindingExtension25.TypedBinding.Converter = bindingExtension25.Converter;
		bindingExtension25.TypedBinding.ConverterParameter = bindingExtension25.ConverterParameter;
		bindingExtension25.TypedBinding.StringFormat = bindingExtension25.StringFormat;
		bindingExtension25.TypedBinding.Source = bindingExtension25.Source;
		bindingExtension25.TypedBinding.UpdateSourceEventName = bindingExtension25.UpdateSourceEventName;
		bindingExtension25.TypedBinding.FallbackValue = bindingExtension25.FallbackValue;
		bindingExtension25.TypedBinding.TargetNullValue = bindingExtension25.TargetNullValue;
		BindingBase typedBinding25 = bindingExtension25.TypedBinding;
		label31.SetBinding(Label.TextProperty, typedBinding25);
		verticalStackLayout6.Children.Add(label31);
		label32.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension63.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension193 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider74 = new XamlServiceProvider();
		Type? typeFromHandle66 = typeof(IProvideValueTarget);
		object[] array65 = new object[0 + 9];
		array65[0] = label32;
		array65[1] = verticalStackLayout6;
		array65[2] = grid16;
		array65[3] = border2;
		array65[4] = verticalStackLayout13;
		array65[5] = verticalStackLayout14;
		array65[6] = collectionView;
		array65[7] = grid32;
		array65[8] = tripsPage;
		object obj99;
		xamlServiceProvider74.Add(typeFromHandle66, obj99 = new SimpleValueTargetProvider(array65, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider74.Add(typeof(IReferenceProvider), obj99);
		xamlServiceProvider74.Add(typeof(IRootObjectProvider), obj99);
		xamlServiceProvider74.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(385, 41)));
		object obj100 = staticResourceExtension193.ProvideValue(xamlServiceProvider74);
		label32.SetValue(VisualElement.StyleProperty, (obj100 == null || !typeof(BindingBase).IsAssignableFrom(obj100.GetType())) ? obj100 : obj100);
		bindingExtension26.Mode = BindingMode.OneTime;
		bindingExtension26.Path = "CurrencySymbol";
		bindingExtension26.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.CurrencySymbol, true) : default((string, bool)), null, null);
		bindingExtension26.TypedBinding.Mode = bindingExtension26.Mode;
		bindingExtension26.TypedBinding.Converter = bindingExtension26.Converter;
		bindingExtension26.TypedBinding.ConverterParameter = bindingExtension26.ConverterParameter;
		bindingExtension26.TypedBinding.StringFormat = bindingExtension26.StringFormat;
		bindingExtension26.TypedBinding.Source = bindingExtension26.Source;
		bindingExtension26.TypedBinding.UpdateSourceEventName = bindingExtension26.UpdateSourceEventName;
		bindingExtension26.TypedBinding.FallbackValue = bindingExtension26.FallbackValue;
		bindingExtension26.TypedBinding.TargetNullValue = bindingExtension26.TargetNullValue;
		BindingBase typedBinding26 = bindingExtension26.TypedBinding;
		label32.SetBinding(Label.TextProperty, typedBinding26);
		verticalStackLayout6.Children.Add(label32);
		grid15.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Auto)));
		verticalStackLayout6.Children.Add(grid15);
		grid16.Children.Add(verticalStackLayout6);
		border2.SetValue(Border.ContentProperty, grid16);
		verticalStackLayout13.Children.Add(border2);
		border3.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		bindingExtension27.Mode = BindingMode.OneWay;
		bindingExtension27.Path = "HasEVData";
		bindingExtension27.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.HasEVData, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "HasEVData")
		});
		bindingExtension27.TypedBinding.Mode = bindingExtension27.Mode;
		bindingExtension27.TypedBinding.Converter = bindingExtension27.Converter;
		bindingExtension27.TypedBinding.ConverterParameter = bindingExtension27.ConverterParameter;
		bindingExtension27.TypedBinding.StringFormat = bindingExtension27.StringFormat;
		bindingExtension27.TypedBinding.Source = bindingExtension27.Source;
		bindingExtension27.TypedBinding.UpdateSourceEventName = bindingExtension27.UpdateSourceEventName;
		bindingExtension27.TypedBinding.FallbackValue = bindingExtension27.FallbackValue;
		bindingExtension27.TypedBinding.TargetNullValue = bindingExtension27.TargetNullValue;
		BindingBase typedBinding27 = bindingExtension27.TypedBinding;
		border3.SetBinding(VisualElement.IsVisibleProperty, typedBinding27);
		staticResourceExtension64.Key = "MetricTileStyle";
		StaticResourceExtension staticResourceExtension194 = new StaticResourceExtension
		{
			Key = "MetricTileStyle"
		};
		XamlServiceProvider xamlServiceProvider75 = new XamlServiceProvider();
		Type? typeFromHandle67 = typeof(IProvideValueTarget);
		object[] array66 = new object[0 + 6];
		array66[0] = border3;
		array66[1] = verticalStackLayout13;
		array66[2] = verticalStackLayout14;
		array66[3] = collectionView;
		array66[4] = grid32;
		array66[5] = tripsPage;
		object obj101;
		xamlServiceProvider75.Add(typeFromHandle67, obj101 = new SimpleValueTargetProvider(array66, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider75.Add(typeof(IReferenceProvider), obj101);
		xamlServiceProvider75.Add(typeof(IRootObjectProvider), obj101);
		xamlServiceProvider75.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(399, 29)));
		object obj102 = staticResourceExtension194.ProvideValue(xamlServiceProvider75);
		border3.SetValue(VisualElement.StyleProperty, (obj102 == null || !typeof(BindingBase).IsAssignableFrom(obj102.GetType())) ? obj102 : obj102);
		grid23.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		verticalStackLayout7.SetValue(Grid.ColumnProperty, 0);
		grid17.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label33.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension65.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension195 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider76 = new XamlServiceProvider();
		Type? typeFromHandle68 = typeof(IProvideValueTarget);
		object[] array67 = new object[0 + 10];
		array67[0] = label33;
		array67[1] = grid17;
		array67[2] = verticalStackLayout7;
		array67[3] = grid23;
		array67[4] = border3;
		array67[5] = verticalStackLayout13;
		array67[6] = verticalStackLayout14;
		array67[7] = collectionView;
		array67[8] = grid32;
		array67[9] = tripsPage;
		object obj103;
		xamlServiceProvider76.Add(typeFromHandle68, obj103 = new SimpleValueTargetProvider(array67, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider76.Add(typeof(IReferenceProvider), obj103);
		xamlServiceProvider76.Add(typeof(IRootObjectProvider), obj103);
		xamlServiceProvider76.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(405, 45)));
		object obj104 = staticResourceExtension195.ProvideValue(xamlServiceProvider76);
		label33.SetValue(VisualElement.StyleProperty, (obj104 == null || !typeof(BindingBase).IsAssignableFrom(obj104.GetType())) ? obj104 : obj104);
		label33.SetValue(Label.TextProperty, "\ud83d\udd0c");
		grid17.Children.Add(label33);
		label34.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension66.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension196 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider77 = new XamlServiceProvider();
		Type? typeFromHandle69 = typeof(IProvideValueTarget);
		object[] array68 = new object[0 + 10];
		array68[0] = label34;
		array68[1] = grid17;
		array68[2] = verticalStackLayout7;
		array68[3] = grid23;
		array68[4] = border3;
		array68[5] = verticalStackLayout13;
		array68[6] = verticalStackLayout14;
		array68[7] = collectionView;
		array68[8] = grid32;
		array68[9] = tripsPage;
		object obj105;
		xamlServiceProvider77.Add(typeFromHandle69, obj105 = new SimpleValueTargetProvider(array68, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider77.Add(typeof(IReferenceProvider), obj105);
		xamlServiceProvider77.Add(typeof(IRootObjectProvider), obj105);
		xamlServiceProvider77.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(409, 45)));
		object obj106 = staticResourceExtension196.ProvideValue(xamlServiceProvider77);
		label34.SetValue(VisualElement.StyleProperty, (obj106 == null || !typeof(BindingBase).IsAssignableFrom(obj106.GetType())) ? obj106 : obj106);
		translateExtension22.Text = "TripsPage_EnergyUsed";
		BindingBase binding23 = ((IMarkupExtension<BindingBase>)translateExtension22).ProvideValue((IServiceProvider)null);
		label34.SetBinding(Label.TextProperty, binding23);
		grid17.Children.Add(label34);
		verticalStackLayout7.Children.Add(grid17);
		label35.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension67.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension197 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider78 = new XamlServiceProvider();
		Type? typeFromHandle70 = typeof(IProvideValueTarget);
		object[] array69 = new object[0 + 9];
		array69[0] = label35;
		array69[1] = verticalStackLayout7;
		array69[2] = grid23;
		array69[3] = border3;
		array69[4] = verticalStackLayout13;
		array69[5] = verticalStackLayout14;
		array69[6] = collectionView;
		array69[7] = grid32;
		array69[8] = tripsPage;
		object obj107;
		xamlServiceProvider78.Add(typeFromHandle70, obj107 = new SimpleValueTargetProvider(array69, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider78.Add(typeof(IReferenceProvider), obj107);
		xamlServiceProvider78.Add(typeof(IRootObjectProvider), obj107);
		xamlServiceProvider78.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(414, 41)));
		object obj108 = staticResourceExtension197.ProvideValue(xamlServiceProvider78);
		label35.SetValue(VisualElement.StyleProperty, (obj108 == null || !typeof(BindingBase).IsAssignableFrom(obj108.GetType())) ? obj108 : obj108);
		bindingExtension28.StringFormat = "{0:0.#}";
		bindingExtension28.Path = "EnergyUsed";
		bindingExtension28.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.EnergyUsed, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.EnergyUsed = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "EnergyUsed")
		});
		bindingExtension28.TypedBinding.Mode = bindingExtension28.Mode;
		bindingExtension28.TypedBinding.Converter = bindingExtension28.Converter;
		bindingExtension28.TypedBinding.ConverterParameter = bindingExtension28.ConverterParameter;
		bindingExtension28.TypedBinding.StringFormat = bindingExtension28.StringFormat;
		bindingExtension28.TypedBinding.Source = bindingExtension28.Source;
		bindingExtension28.TypedBinding.UpdateSourceEventName = bindingExtension28.UpdateSourceEventName;
		bindingExtension28.TypedBinding.FallbackValue = bindingExtension28.FallbackValue;
		bindingExtension28.TypedBinding.TargetNullValue = bindingExtension28.TargetNullValue;
		BindingBase typedBinding28 = bindingExtension28.TypedBinding;
		label35.SetBinding(Label.TextProperty, typedBinding28);
		verticalStackLayout7.Children.Add(label35);
		label36.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension68.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension198 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider79 = new XamlServiceProvider();
		Type? typeFromHandle71 = typeof(IProvideValueTarget);
		object[] array70 = new object[0 + 9];
		array70[0] = label36;
		array70[1] = verticalStackLayout7;
		array70[2] = grid23;
		array70[3] = border3;
		array70[4] = verticalStackLayout13;
		array70[5] = verticalStackLayout14;
		array70[6] = collectionView;
		array70[7] = grid32;
		array70[8] = tripsPage;
		object obj109;
		xamlServiceProvider79.Add(typeFromHandle71, obj109 = new SimpleValueTargetProvider(array70, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider79.Add(typeof(IReferenceProvider), obj109);
		xamlServiceProvider79.Add(typeof(IRootObjectProvider), obj109);
		xamlServiceProvider79.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(418, 41)));
		object obj110 = staticResourceExtension198.ProvideValue(xamlServiceProvider79);
		label36.SetValue(VisualElement.StyleProperty, (obj110 == null || !typeof(BindingBase).IsAssignableFrom(obj110.GetType())) ? obj110 : obj110);
		bindingExtension29.Path = "EnergyUsedUnit";
		bindingExtension29.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.EnergyUsedUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "EnergyUsedUnit")
		});
		bindingExtension29.TypedBinding.Mode = bindingExtension29.Mode;
		bindingExtension29.TypedBinding.Converter = bindingExtension29.Converter;
		bindingExtension29.TypedBinding.ConverterParameter = bindingExtension29.ConverterParameter;
		bindingExtension29.TypedBinding.StringFormat = bindingExtension29.StringFormat;
		bindingExtension29.TypedBinding.Source = bindingExtension29.Source;
		bindingExtension29.TypedBinding.UpdateSourceEventName = bindingExtension29.UpdateSourceEventName;
		bindingExtension29.TypedBinding.FallbackValue = bindingExtension29.FallbackValue;
		bindingExtension29.TypedBinding.TargetNullValue = bindingExtension29.TargetNullValue;
		BindingBase typedBinding29 = bindingExtension29.TypedBinding;
		label36.SetBinding(Label.TextProperty, typedBinding29);
		verticalStackLayout7.Children.Add(label36);
		grid18.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid18.SetValue(Grid.ColumnSpacingProperty, 6.0);
		verticalStackLayout7.Children.Add(grid18);
		grid23.Children.Add(verticalStackLayout7);
		verticalStackLayout8.SetValue(Grid.ColumnProperty, 1);
		grid19.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label37.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension69.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension199 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider80 = new XamlServiceProvider();
		Type? typeFromHandle72 = typeof(IProvideValueTarget);
		object[] array71 = new object[0 + 10];
		array71[0] = label37;
		array71[1] = grid19;
		array71[2] = verticalStackLayout8;
		array71[3] = grid23;
		array71[4] = border3;
		array71[5] = verticalStackLayout13;
		array71[6] = verticalStackLayout14;
		array71[7] = collectionView;
		array71[8] = grid32;
		array71[9] = tripsPage;
		object obj111;
		xamlServiceProvider80.Add(typeFromHandle72, obj111 = new SimpleValueTargetProvider(array71, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider80.Add(typeof(IReferenceProvider), obj111);
		xamlServiceProvider80.Add(typeof(IRootObjectProvider), obj111);
		xamlServiceProvider80.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(427, 45)));
		object obj112 = staticResourceExtension199.ProvideValue(xamlServiceProvider80);
		label37.SetValue(VisualElement.StyleProperty, (obj112 == null || !typeof(BindingBase).IsAssignableFrom(obj112.GetType())) ? obj112 : obj112);
		label37.SetValue(Label.TextProperty, "\ud83d\udcc9");
		grid19.Children.Add(label37);
		label38.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension70.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension200 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider81 = new XamlServiceProvider();
		Type? typeFromHandle73 = typeof(IProvideValueTarget);
		object[] array72 = new object[0 + 10];
		array72[0] = label38;
		array72[1] = grid19;
		array72[2] = verticalStackLayout8;
		array72[3] = grid23;
		array72[4] = border3;
		array72[5] = verticalStackLayout13;
		array72[6] = verticalStackLayout14;
		array72[7] = collectionView;
		array72[8] = grid32;
		array72[9] = tripsPage;
		object obj113;
		xamlServiceProvider81.Add(typeFromHandle73, obj113 = new SimpleValueTargetProvider(array72, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider81.Add(typeof(IReferenceProvider), obj113);
		xamlServiceProvider81.Add(typeof(IRootObjectProvider), obj113);
		xamlServiceProvider81.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(431, 45)));
		object obj114 = staticResourceExtension200.ProvideValue(xamlServiceProvider81);
		label38.SetValue(VisualElement.StyleProperty, (obj114 == null || !typeof(BindingBase).IsAssignableFrom(obj114.GetType())) ? obj114 : obj114);
		translateExtension23.Text = "TripsPage_Consumption";
		BindingBase binding24 = ((IMarkupExtension<BindingBase>)translateExtension23).ProvideValue((IServiceProvider)null);
		label38.SetBinding(Label.TextProperty, binding24);
		grid19.Children.Add(label38);
		verticalStackLayout8.Children.Add(grid19);
		label39.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension71.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension201 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider82 = new XamlServiceProvider();
		Type? typeFromHandle74 = typeof(IProvideValueTarget);
		object[] array73 = new object[0 + 9];
		array73[0] = label39;
		array73[1] = verticalStackLayout8;
		array73[2] = grid23;
		array73[3] = border3;
		array73[4] = verticalStackLayout13;
		array73[5] = verticalStackLayout14;
		array73[6] = collectionView;
		array73[7] = grid32;
		array73[8] = tripsPage;
		object obj115;
		xamlServiceProvider82.Add(typeFromHandle74, obj115 = new SimpleValueTargetProvider(array73, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider82.Add(typeof(IReferenceProvider), obj115);
		xamlServiceProvider82.Add(typeof(IRootObjectProvider), obj115);
		xamlServiceProvider82.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(437, 41)));
		object obj116 = staticResourceExtension201.ProvideValue(xamlServiceProvider82);
		label39.SetValue(VisualElement.StyleProperty, (obj116 == null || !typeof(BindingBase).IsAssignableFrom(obj116.GetType())) ? obj116 : obj116);
		bindingExtension30.StringFormat = "{0:0.##}";
		bindingExtension30.Path = "AvgEnergyConsumption";
		bindingExtension30.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.AvgEnergyConsumption, true) : default((double, bool)), (TripsPageViewModel P_0, double P_1) =>
		{
			if (P_0 != null)
			{
				P_0.AvgEnergyConsumption = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "AvgEnergyConsumption")
		});
		bindingExtension30.TypedBinding.Mode = bindingExtension30.Mode;
		bindingExtension30.TypedBinding.Converter = bindingExtension30.Converter;
		bindingExtension30.TypedBinding.ConverterParameter = bindingExtension30.ConverterParameter;
		bindingExtension30.TypedBinding.StringFormat = bindingExtension30.StringFormat;
		bindingExtension30.TypedBinding.Source = bindingExtension30.Source;
		bindingExtension30.TypedBinding.UpdateSourceEventName = bindingExtension30.UpdateSourceEventName;
		bindingExtension30.TypedBinding.FallbackValue = bindingExtension30.FallbackValue;
		bindingExtension30.TypedBinding.TargetNullValue = bindingExtension30.TargetNullValue;
		BindingBase typedBinding30 = bindingExtension30.TypedBinding;
		label39.SetBinding(Label.TextProperty, typedBinding30);
		verticalStackLayout8.Children.Add(label39);
		label40.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension72.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension202 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider83 = new XamlServiceProvider();
		Type? typeFromHandle75 = typeof(IProvideValueTarget);
		object[] array74 = new object[0 + 9];
		array74[0] = label40;
		array74[1] = verticalStackLayout8;
		array74[2] = grid23;
		array74[3] = border3;
		array74[4] = verticalStackLayout13;
		array74[5] = verticalStackLayout14;
		array74[6] = collectionView;
		array74[7] = grid32;
		array74[8] = tripsPage;
		object obj117;
		xamlServiceProvider83.Add(typeFromHandle75, obj117 = new SimpleValueTargetProvider(array74, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider83.Add(typeof(IReferenceProvider), obj117);
		xamlServiceProvider83.Add(typeof(IRootObjectProvider), obj117);
		xamlServiceProvider83.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(441, 41)));
		object obj118 = staticResourceExtension202.ProvideValue(xamlServiceProvider83);
		label40.SetValue(VisualElement.StyleProperty, (obj118 == null || !typeof(BindingBase).IsAssignableFrom(obj118.GetType())) ? obj118 : obj118);
		bindingExtension31.Path = "AvgEnergyConsumptionUnit";
		bindingExtension31.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.AvgEnergyConsumptionUnit, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "AvgEnergyConsumptionUnit")
		});
		bindingExtension31.TypedBinding.Mode = bindingExtension31.Mode;
		bindingExtension31.TypedBinding.Converter = bindingExtension31.Converter;
		bindingExtension31.TypedBinding.ConverterParameter = bindingExtension31.ConverterParameter;
		bindingExtension31.TypedBinding.StringFormat = bindingExtension31.StringFormat;
		bindingExtension31.TypedBinding.Source = bindingExtension31.Source;
		bindingExtension31.TypedBinding.UpdateSourceEventName = bindingExtension31.UpdateSourceEventName;
		bindingExtension31.TypedBinding.FallbackValue = bindingExtension31.FallbackValue;
		bindingExtension31.TypedBinding.TargetNullValue = bindingExtension31.TargetNullValue;
		BindingBase typedBinding31 = bindingExtension31.TypedBinding;
		label40.SetBinding(Label.TextProperty, typedBinding31);
		verticalStackLayout8.Children.Add(label40);
		grid20.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid20.SetValue(Grid.ColumnSpacingProperty, 6.0);
		verticalStackLayout8.Children.Add(grid20);
		grid23.Children.Add(verticalStackLayout8);
		verticalStackLayout9.SetValue(Grid.ColumnProperty, 2);
		grid21.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label41.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension73.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension203 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider84 = new XamlServiceProvider();
		Type? typeFromHandle76 = typeof(IProvideValueTarget);
		object[] array75 = new object[0 + 10];
		array75[0] = label41;
		array75[1] = grid21;
		array75[2] = verticalStackLayout9;
		array75[3] = grid23;
		array75[4] = border3;
		array75[5] = verticalStackLayout13;
		array75[6] = verticalStackLayout14;
		array75[7] = collectionView;
		array75[8] = grid32;
		array75[9] = tripsPage;
		object obj119;
		xamlServiceProvider84.Add(typeFromHandle76, obj119 = new SimpleValueTargetProvider(array75, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider84.Add(typeof(IReferenceProvider), obj119);
		xamlServiceProvider84.Add(typeof(IRootObjectProvider), obj119);
		xamlServiceProvider84.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(451, 45)));
		object obj120 = staticResourceExtension203.ProvideValue(xamlServiceProvider84);
		label41.SetValue(VisualElement.StyleProperty, (obj120 == null || !typeof(BindingBase).IsAssignableFrom(obj120.GetType())) ? obj120 : obj120);
		label41.SetValue(Label.TextProperty, "\ud83d\udcb0");
		grid21.Children.Add(label41);
		label42.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension74.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension204 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider85 = new XamlServiceProvider();
		Type? typeFromHandle77 = typeof(IProvideValueTarget);
		object[] array76 = new object[0 + 10];
		array76[0] = label42;
		array76[1] = grid21;
		array76[2] = verticalStackLayout9;
		array76[3] = grid23;
		array76[4] = border3;
		array76[5] = verticalStackLayout13;
		array76[6] = verticalStackLayout14;
		array76[7] = collectionView;
		array76[8] = grid32;
		array76[9] = tripsPage;
		object obj121;
		xamlServiceProvider85.Add(typeFromHandle77, obj121 = new SimpleValueTargetProvider(array76, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider85.Add(typeof(IReferenceProvider), obj121);
		xamlServiceProvider85.Add(typeof(IRootObjectProvider), obj121);
		xamlServiceProvider85.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(455, 45)));
		object obj122 = staticResourceExtension204.ProvideValue(xamlServiceProvider85);
		label42.SetValue(VisualElement.StyleProperty, (obj122 == null || !typeof(BindingBase).IsAssignableFrom(obj122.GetType())) ? obj122 : obj122);
		translateExtension24.Text = "TripsPage_CostsFE";
		BindingBase binding25 = ((IMarkupExtension<BindingBase>)translateExtension24).ProvideValue((IServiceProvider)null);
		label42.SetBinding(Label.TextProperty, binding25);
		grid21.Children.Add(label42);
		verticalStackLayout9.Children.Add(grid21);
		label43.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension75.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension205 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider86 = new XamlServiceProvider();
		Type? typeFromHandle78 = typeof(IProvideValueTarget);
		object[] array77 = new object[0 + 9];
		array77[0] = label43;
		array77[1] = verticalStackLayout9;
		array77[2] = grid23;
		array77[3] = border3;
		array77[4] = verticalStackLayout13;
		array77[5] = verticalStackLayout14;
		array77[6] = collectionView;
		array77[7] = grid32;
		array77[8] = tripsPage;
		object obj123;
		xamlServiceProvider86.Add(typeFromHandle78, obj123 = new SimpleValueTargetProvider(array77, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider86.Add(typeof(IReferenceProvider), obj123);
		xamlServiceProvider86.Add(typeof(IRootObjectProvider), obj123);
		xamlServiceProvider86.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(460, 41)));
		object obj124 = staticResourceExtension205.ProvideValue(xamlServiceProvider86);
		label43.SetValue(VisualElement.StyleProperty, (obj124 == null || !typeof(BindingBase).IsAssignableFrom(obj124.GetType())) ? obj124 : obj124);
		bindingExtension32.Mode = BindingMode.OneWay;
		staticResourceExtension76.Key = "DoubleToCurrencyStringConverter";
		StaticResourceExtension staticResourceExtension206 = new StaticResourceExtension
		{
			Key = "DoubleToCurrencyStringConverter"
		};
		XamlServiceProvider xamlServiceProvider87 = new XamlServiceProvider();
		Type? typeFromHandle79 = typeof(IProvideValueTarget);
		object[] array78 = new object[0 + 10];
		array78[0] = bindingExtension32;
		array78[1] = label43;
		array78[2] = verticalStackLayout9;
		array78[3] = grid23;
		array78[4] = border3;
		array78[5] = verticalStackLayout13;
		array78[6] = verticalStackLayout14;
		array78[7] = collectionView;
		array78[8] = grid32;
		array78[9] = tripsPage;
		object obj125;
		xamlServiceProvider87.Add(typeFromHandle79, obj125 = new SimpleValueTargetProvider(array78, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider87.Add(typeof(IReferenceProvider), obj125);
		xamlServiceProvider87.Add(typeof(IRootObjectProvider), obj125);
		xamlServiceProvider87.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(461, 41)));
		object converter2 = staticResourceExtension206.ProvideValue(xamlServiceProvider87);
		bindingExtension32.Converter = (IValueConverter)converter2;
		bindingExtension32.Path = "EnergyCosts";
		bindingExtension32.TypedBinding = new TypedBinding<TripsPageViewModel, double>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.EnergyCosts, true) : default((double, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "EnergyCosts")
		});
		bindingExtension32.TypedBinding.Mode = bindingExtension32.Mode;
		bindingExtension32.TypedBinding.Converter = bindingExtension32.Converter;
		bindingExtension32.TypedBinding.ConverterParameter = bindingExtension32.ConverterParameter;
		bindingExtension32.TypedBinding.StringFormat = bindingExtension32.StringFormat;
		bindingExtension32.TypedBinding.Source = bindingExtension32.Source;
		bindingExtension32.TypedBinding.UpdateSourceEventName = bindingExtension32.UpdateSourceEventName;
		bindingExtension32.TypedBinding.FallbackValue = bindingExtension32.FallbackValue;
		bindingExtension32.TypedBinding.TargetNullValue = bindingExtension32.TargetNullValue;
		BindingBase typedBinding32 = bindingExtension32.TypedBinding;
		label43.SetBinding(Label.TextProperty, typedBinding32);
		verticalStackLayout9.Children.Add(label43);
		label44.SetValue(Grid.ColumnProperty, 2);
		staticResourceExtension77.Key = "MetricUnitStyle";
		StaticResourceExtension staticResourceExtension207 = new StaticResourceExtension
		{
			Key = "MetricUnitStyle"
		};
		XamlServiceProvider xamlServiceProvider88 = new XamlServiceProvider();
		Type? typeFromHandle80 = typeof(IProvideValueTarget);
		object[] array79 = new object[0 + 9];
		array79[0] = label44;
		array79[1] = verticalStackLayout9;
		array79[2] = grid23;
		array79[3] = border3;
		array79[4] = verticalStackLayout13;
		array79[5] = verticalStackLayout14;
		array79[6] = collectionView;
		array79[7] = grid32;
		array79[8] = tripsPage;
		object obj126;
		xamlServiceProvider88.Add(typeFromHandle80, obj126 = new SimpleValueTargetProvider(array79, VisualElement.StyleProperty, new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider88.Add(typeof(IReferenceProvider), obj126);
		xamlServiceProvider88.Add(typeof(IRootObjectProvider), obj126);
		xamlServiceProvider88.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(464, 41)));
		object obj127 = staticResourceExtension207.ProvideValue(xamlServiceProvider88);
		label44.SetValue(VisualElement.StyleProperty, (obj127 == null || !typeof(BindingBase).IsAssignableFrom(obj127.GetType())) ? obj127 : obj127);
		bindingExtension33.Mode = BindingMode.OneTime;
		bindingExtension33.Path = "CurrencySymbol";
		bindingExtension33.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.CurrencySymbol, true) : default((string, bool)), null, null);
		bindingExtension33.TypedBinding.Mode = bindingExtension33.Mode;
		bindingExtension33.TypedBinding.Converter = bindingExtension33.Converter;
		bindingExtension33.TypedBinding.ConverterParameter = bindingExtension33.ConverterParameter;
		bindingExtension33.TypedBinding.StringFormat = bindingExtension33.StringFormat;
		bindingExtension33.TypedBinding.Source = bindingExtension33.Source;
		bindingExtension33.TypedBinding.UpdateSourceEventName = bindingExtension33.UpdateSourceEventName;
		bindingExtension33.TypedBinding.FallbackValue = bindingExtension33.FallbackValue;
		bindingExtension33.TypedBinding.TargetNullValue = bindingExtension33.TargetNullValue;
		BindingBase typedBinding33 = bindingExtension33.TypedBinding;
		label44.SetBinding(Label.TextProperty, typedBinding33);
		verticalStackLayout9.Children.Add(label44);
		grid22.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star)));
		grid22.SetValue(Grid.ColumnSpacingProperty, 6.0);
		verticalStackLayout9.Children.Add(grid22);
		grid23.Children.Add(verticalStackLayout9);
		border3.SetValue(Border.ContentProperty, grid23);
		verticalStackLayout13.Children.Add(border3);
		border4.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Fill);
		bindingExtension34.Mode = BindingMode.OneWay;
		bindingExtension34.Path = "HasICEDataAndTotalTimeAvailable";
		bindingExtension34.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.HasICEDataAndTotalTimeAvailable, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "HasICEDataAndTotalTimeAvailable")
		});
		bindingExtension34.TypedBinding.Mode = bindingExtension34.Mode;
		bindingExtension34.TypedBinding.Converter = bindingExtension34.Converter;
		bindingExtension34.TypedBinding.ConverterParameter = bindingExtension34.ConverterParameter;
		bindingExtension34.TypedBinding.StringFormat = bindingExtension34.StringFormat;
		bindingExtension34.TypedBinding.Source = bindingExtension34.Source;
		bindingExtension34.TypedBinding.UpdateSourceEventName = bindingExtension34.UpdateSourceEventName;
		bindingExtension34.TypedBinding.FallbackValue = bindingExtension34.FallbackValue;
		bindingExtension34.TypedBinding.TargetNullValue = bindingExtension34.TargetNullValue;
		BindingBase typedBinding34 = bindingExtension34.TypedBinding;
		border4.SetBinding(VisualElement.IsVisibleProperty, typedBinding34);
		staticResourceExtension78.Key = "MetricTileStyle";
		StaticResourceExtension staticResourceExtension208 = new StaticResourceExtension
		{
			Key = "MetricTileStyle"
		};
		XamlServiceProvider xamlServiceProvider89 = new XamlServiceProvider();
		Type? typeFromHandle81 = typeof(IProvideValueTarget);
		object[] array80 = new object[0 + 6];
		array80[0] = border4;
		array80[1] = verticalStackLayout13;
		array80[2] = verticalStackLayout14;
		array80[3] = collectionView;
		array80[4] = grid32;
		array80[5] = tripsPage;
		object obj128;
		xamlServiceProvider89.Add(typeFromHandle81, obj128 = new SimpleValueTargetProvider(array80, VisualElement.StyleProperty, new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider89.Add(typeof(IReferenceProvider), obj128);
		xamlServiceProvider89.Add(typeof(IRootObjectProvider), obj128);
		xamlServiceProvider89.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(475, 29)));
		object obj129 = staticResourceExtension208.ProvideValue(xamlServiceProvider89);
		border4.SetValue(VisualElement.StyleProperty, (obj129 == null || !typeof(BindingBase).IsAssignableFrom(obj129.GetType())) ? obj129 : obj129);
		grid30.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		verticalStackLayout10.SetValue(Grid.ColumnProperty, 0);
		grid24.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label45.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension79.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension209 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider90 = new XamlServiceProvider();
		Type? typeFromHandle82 = typeof(IProvideValueTarget);
		object[] array81 = new object[0 + 10];
		array81[0] = label45;
		array81[1] = grid24;
		array81[2] = verticalStackLayout10;
		array81[3] = grid30;
		array81[4] = border4;
		array81[5] = verticalStackLayout13;
		array81[6] = verticalStackLayout14;
		array81[7] = collectionView;
		array81[8] = grid32;
		array81[9] = tripsPage;
		object obj130;
		xamlServiceProvider90.Add(typeFromHandle82, obj130 = new SimpleValueTargetProvider(array81, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider90.Add(typeof(IReferenceProvider), obj130);
		xamlServiceProvider90.Add(typeof(IRootObjectProvider), obj130);
		xamlServiceProvider90.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(481, 45)));
		object obj131 = staticResourceExtension209.ProvideValue(xamlServiceProvider90);
		label45.SetValue(VisualElement.StyleProperty, (obj131 == null || !typeof(BindingBase).IsAssignableFrom(obj131.GetType())) ? obj131 : obj131);
		label45.SetValue(Label.TextProperty, "⏱\ufe0f");
		grid24.Children.Add(label45);
		label46.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension80.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension210 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider91 = new XamlServiceProvider();
		Type? typeFromHandle83 = typeof(IProvideValueTarget);
		object[] array82 = new object[0 + 10];
		array82[0] = label46;
		array82[1] = grid24;
		array82[2] = verticalStackLayout10;
		array82[3] = grid30;
		array82[4] = border4;
		array82[5] = verticalStackLayout13;
		array82[6] = verticalStackLayout14;
		array82[7] = collectionView;
		array82[8] = grid32;
		array82[9] = tripsPage;
		object obj132;
		xamlServiceProvider91.Add(typeFromHandle83, obj132 = new SimpleValueTargetProvider(array82, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider91.Add(typeof(IReferenceProvider), obj132);
		xamlServiceProvider91.Add(typeof(IRootObjectProvider), obj132);
		xamlServiceProvider91.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(485, 45)));
		object obj133 = staticResourceExtension210.ProvideValue(xamlServiceProvider91);
		label46.SetValue(VisualElement.StyleProperty, (obj133 == null || !typeof(BindingBase).IsAssignableFrom(obj133.GetType())) ? obj133 : obj133);
		translateExtension25.Text = "TripsPage_TotalTime";
		BindingBase binding26 = ((IMarkupExtension<BindingBase>)translateExtension25).ProvideValue((IServiceProvider)null);
		label46.SetBinding(Label.TextProperty, binding26);
		grid24.Children.Add(label46);
		verticalStackLayout10.Children.Add(grid24);
		grid25.SetValue(View.MarginProperty, new Thickness(0.0, 6.0, 0.0, 0.0));
		grid25.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star)));
		grid25.SetValue(Grid.ColumnSpacingProperty, 6.0);
		label47.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension81.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension211 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider92 = new XamlServiceProvider();
		Type? typeFromHandle84 = typeof(IProvideValueTarget);
		object[] array83 = new object[0 + 10];
		array83[0] = label47;
		array83[1] = grid25;
		array83[2] = verticalStackLayout10;
		array83[3] = grid30;
		array83[4] = border4;
		array83[5] = verticalStackLayout13;
		array83[6] = verticalStackLayout14;
		array83[7] = collectionView;
		array83[8] = grid32;
		array83[9] = tripsPage;
		object obj134;
		xamlServiceProvider92.Add(typeFromHandle84, obj134 = new SimpleValueTargetProvider(array83, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider92.Add(typeof(IReferenceProvider), obj134);
		xamlServiceProvider92.Add(typeof(IRootObjectProvider), obj134);
		xamlServiceProvider92.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(494, 45)));
		object obj135 = staticResourceExtension211.ProvideValue(xamlServiceProvider92);
		label47.SetValue(VisualElement.StyleProperty, (obj135 == null || !typeof(BindingBase).IsAssignableFrom(obj135.GetType())) ? obj135 : obj135);
		staticResourceExtension82.Key = "TimeSpanToTripsTimeStringConverter";
		StaticResourceExtension staticResourceExtension212 = new StaticResourceExtension
		{
			Key = "TimeSpanToTripsTimeStringConverter"
		};
		XamlServiceProvider xamlServiceProvider93 = new XamlServiceProvider();
		Type? typeFromHandle85 = typeof(IProvideValueTarget);
		object[] array84 = new object[0 + 11];
		array84[0] = bindingExtension35;
		array84[1] = label47;
		array84[2] = grid25;
		array84[3] = verticalStackLayout10;
		array84[4] = grid30;
		array84[5] = border4;
		array84[6] = verticalStackLayout13;
		array84[7] = verticalStackLayout14;
		array84[8] = collectionView;
		array84[9] = grid32;
		array84[10] = tripsPage;
		object obj136;
		xamlServiceProvider93.Add(typeFromHandle85, obj136 = new SimpleValueTargetProvider(array84, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider93.Add(typeof(IReferenceProvider), obj136);
		xamlServiceProvider93.Add(typeof(IRootObjectProvider), obj136);
		xamlServiceProvider93.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(495, 45)));
		object converter3 = staticResourceExtension212.ProvideValue(xamlServiceProvider93);
		bindingExtension35.Converter = (IValueConverter)converter3;
		bindingExtension35.Mode = BindingMode.OneWay;
		bindingExtension35.Path = "TotalTime";
		bindingExtension35.TypedBinding = new TypedBinding<TripsPageViewModel, TimeSpan>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.TotalTime, true) : default((TimeSpan, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "TotalTime")
		});
		bindingExtension35.TypedBinding.Mode = bindingExtension35.Mode;
		bindingExtension35.TypedBinding.Converter = bindingExtension35.Converter;
		bindingExtension35.TypedBinding.ConverterParameter = bindingExtension35.ConverterParameter;
		bindingExtension35.TypedBinding.StringFormat = bindingExtension35.StringFormat;
		bindingExtension35.TypedBinding.Source = bindingExtension35.Source;
		bindingExtension35.TypedBinding.UpdateSourceEventName = bindingExtension35.UpdateSourceEventName;
		bindingExtension35.TypedBinding.FallbackValue = bindingExtension35.FallbackValue;
		bindingExtension35.TypedBinding.TargetNullValue = bindingExtension35.TargetNullValue;
		BindingBase typedBinding35 = bindingExtension35.TypedBinding;
		label47.SetBinding(Label.TextProperty, typedBinding35);
		grid25.Children.Add(label47);
		verticalStackLayout10.Children.Add(grid25);
		grid30.Children.Add(verticalStackLayout10);
		verticalStackLayout11.SetValue(Grid.ColumnProperty, 1);
		bindingExtension36.Mode = BindingMode.OneWay;
		bindingExtension36.Path = "IsDrivingTimeAvailable";
		bindingExtension36.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.IsDrivingTimeAvailable, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "IsDrivingTimeAvailable")
		});
		bindingExtension36.TypedBinding.Mode = bindingExtension36.Mode;
		bindingExtension36.TypedBinding.Converter = bindingExtension36.Converter;
		bindingExtension36.TypedBinding.ConverterParameter = bindingExtension36.ConverterParameter;
		bindingExtension36.TypedBinding.StringFormat = bindingExtension36.StringFormat;
		bindingExtension36.TypedBinding.Source = bindingExtension36.Source;
		bindingExtension36.TypedBinding.UpdateSourceEventName = bindingExtension36.UpdateSourceEventName;
		bindingExtension36.TypedBinding.FallbackValue = bindingExtension36.FallbackValue;
		bindingExtension36.TypedBinding.TargetNullValue = bindingExtension36.TargetNullValue;
		BindingBase typedBinding36 = bindingExtension36.TypedBinding;
		verticalStackLayout11.SetBinding(VisualElement.IsVisibleProperty, typedBinding36);
		grid26.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label48.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension83.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension213 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider94 = new XamlServiceProvider();
		Type? typeFromHandle86 = typeof(IProvideValueTarget);
		object[] array85 = new object[0 + 10];
		array85[0] = label48;
		array85[1] = grid26;
		array85[2] = verticalStackLayout11;
		array85[3] = grid30;
		array85[4] = border4;
		array85[5] = verticalStackLayout13;
		array85[6] = verticalStackLayout14;
		array85[7] = collectionView;
		array85[8] = grid32;
		array85[9] = tripsPage;
		object obj137;
		xamlServiceProvider94.Add(typeFromHandle86, obj137 = new SimpleValueTargetProvider(array85, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider94.Add(typeof(IReferenceProvider), obj137);
		xamlServiceProvider94.Add(typeof(IRootObjectProvider), obj137);
		xamlServiceProvider94.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(504, 45)));
		object obj138 = staticResourceExtension213.ProvideValue(xamlServiceProvider94);
		label48.SetValue(VisualElement.StyleProperty, (obj138 == null || !typeof(BindingBase).IsAssignableFrom(obj138.GetType())) ? obj138 : obj138);
		label48.SetValue(Label.TextProperty, "▶\ufe0f");
		grid26.Children.Add(label48);
		label49.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension84.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension214 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider95 = new XamlServiceProvider();
		Type? typeFromHandle87 = typeof(IProvideValueTarget);
		object[] array86 = new object[0 + 10];
		array86[0] = label49;
		array86[1] = grid26;
		array86[2] = verticalStackLayout11;
		array86[3] = grid30;
		array86[4] = border4;
		array86[5] = verticalStackLayout13;
		array86[6] = verticalStackLayout14;
		array86[7] = collectionView;
		array86[8] = grid32;
		array86[9] = tripsPage;
		object obj139;
		xamlServiceProvider95.Add(typeFromHandle87, obj139 = new SimpleValueTargetProvider(array86, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider95.Add(typeof(IReferenceProvider), obj139);
		xamlServiceProvider95.Add(typeof(IRootObjectProvider), obj139);
		xamlServiceProvider95.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(508, 45)));
		object obj140 = staticResourceExtension214.ProvideValue(xamlServiceProvider95);
		label49.SetValue(VisualElement.StyleProperty, (obj140 == null || !typeof(BindingBase).IsAssignableFrom(obj140.GetType())) ? obj140 : obj140);
		translateExtension26.Text = "TripsPage_DrivingTime";
		BindingBase binding27 = ((IMarkupExtension<BindingBase>)translateExtension26).ProvideValue((IServiceProvider)null);
		label49.SetBinding(Label.TextProperty, binding27);
		grid26.Children.Add(label49);
		verticalStackLayout11.Children.Add(grid26);
		grid27.SetValue(View.MarginProperty, new Thickness(0.0, 6.0, 0.0, 0.0));
		grid27.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		grid27.SetValue(Grid.ColumnSpacingProperty, 6.0);
		label50.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension85.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension215 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider96 = new XamlServiceProvider();
		Type? typeFromHandle88 = typeof(IProvideValueTarget);
		object[] array87 = new object[0 + 10];
		array87[0] = label50;
		array87[1] = grid27;
		array87[2] = verticalStackLayout11;
		array87[3] = grid30;
		array87[4] = border4;
		array87[5] = verticalStackLayout13;
		array87[6] = verticalStackLayout14;
		array87[7] = collectionView;
		array87[8] = grid32;
		array87[9] = tripsPage;
		object obj141;
		xamlServiceProvider96.Add(typeFromHandle88, obj141 = new SimpleValueTargetProvider(array87, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider96.Add(typeof(IReferenceProvider), obj141);
		xamlServiceProvider96.Add(typeof(IRootObjectProvider), obj141);
		xamlServiceProvider96.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(517, 45)));
		object obj142 = staticResourceExtension215.ProvideValue(xamlServiceProvider96);
		label50.SetValue(VisualElement.StyleProperty, (obj142 == null || !typeof(BindingBase).IsAssignableFrom(obj142.GetType())) ? obj142 : obj142);
		staticResourceExtension86.Key = "TimeSpanToTripsTimeStringConverter";
		StaticResourceExtension staticResourceExtension216 = new StaticResourceExtension
		{
			Key = "TimeSpanToTripsTimeStringConverter"
		};
		XamlServiceProvider xamlServiceProvider97 = new XamlServiceProvider();
		Type? typeFromHandle89 = typeof(IProvideValueTarget);
		object[] array88 = new object[0 + 11];
		array88[0] = bindingExtension37;
		array88[1] = label50;
		array88[2] = grid27;
		array88[3] = verticalStackLayout11;
		array88[4] = grid30;
		array88[5] = border4;
		array88[6] = verticalStackLayout13;
		array88[7] = verticalStackLayout14;
		array88[8] = collectionView;
		array88[9] = grid32;
		array88[10] = tripsPage;
		object obj143;
		xamlServiceProvider97.Add(typeFromHandle89, obj143 = new SimpleValueTargetProvider(array88, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider97.Add(typeof(IReferenceProvider), obj143);
		xamlServiceProvider97.Add(typeof(IRootObjectProvider), obj143);
		xamlServiceProvider97.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(518, 45)));
		object converter4 = staticResourceExtension216.ProvideValue(xamlServiceProvider97);
		bindingExtension37.Converter = (IValueConverter)converter4;
		bindingExtension37.Mode = BindingMode.OneWay;
		bindingExtension37.Path = "DrivingTime";
		bindingExtension37.TypedBinding = new TypedBinding<TripsPageViewModel, TimeSpan>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.DrivingTime, true) : default((TimeSpan, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "DrivingTime")
		});
		bindingExtension37.TypedBinding.Mode = bindingExtension37.Mode;
		bindingExtension37.TypedBinding.Converter = bindingExtension37.Converter;
		bindingExtension37.TypedBinding.ConverterParameter = bindingExtension37.ConverterParameter;
		bindingExtension37.TypedBinding.StringFormat = bindingExtension37.StringFormat;
		bindingExtension37.TypedBinding.Source = bindingExtension37.Source;
		bindingExtension37.TypedBinding.UpdateSourceEventName = bindingExtension37.UpdateSourceEventName;
		bindingExtension37.TypedBinding.FallbackValue = bindingExtension37.FallbackValue;
		bindingExtension37.TypedBinding.TargetNullValue = bindingExtension37.TargetNullValue;
		BindingBase typedBinding37 = bindingExtension37.TypedBinding;
		label50.SetBinding(Label.TextProperty, typedBinding37);
		grid27.Children.Add(label50);
		verticalStackLayout11.Children.Add(grid27);
		grid30.Children.Add(verticalStackLayout11);
		verticalStackLayout12.SetValue(Grid.ColumnProperty, 2);
		bindingExtension38.Mode = BindingMode.OneWay;
		bindingExtension38.Path = "IsStandingTimeAvailable";
		bindingExtension38.TypedBinding = new TypedBinding<TripsPageViewModel, bool>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.IsStandingTimeAvailable, true) : default((bool, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "IsStandingTimeAvailable")
		});
		bindingExtension38.TypedBinding.Mode = bindingExtension38.Mode;
		bindingExtension38.TypedBinding.Converter = bindingExtension38.Converter;
		bindingExtension38.TypedBinding.ConverterParameter = bindingExtension38.ConverterParameter;
		bindingExtension38.TypedBinding.StringFormat = bindingExtension38.StringFormat;
		bindingExtension38.TypedBinding.Source = bindingExtension38.Source;
		bindingExtension38.TypedBinding.UpdateSourceEventName = bindingExtension38.UpdateSourceEventName;
		bindingExtension38.TypedBinding.FallbackValue = bindingExtension38.FallbackValue;
		bindingExtension38.TypedBinding.TargetNullValue = bindingExtension38.TargetNullValue;
		BindingBase typedBinding38 = bindingExtension38.TypedBinding;
		verticalStackLayout12.SetBinding(VisualElement.IsVisibleProperty, typedBinding38);
		grid28.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Auto), new ColumnDefinition(GridLength.Star)));
		label51.SetValue(Grid.ColumnProperty, 0);
		staticResourceExtension87.Key = "MetricIconStyle";
		StaticResourceExtension staticResourceExtension217 = new StaticResourceExtension
		{
			Key = "MetricIconStyle"
		};
		XamlServiceProvider xamlServiceProvider98 = new XamlServiceProvider();
		Type? typeFromHandle90 = typeof(IProvideValueTarget);
		object[] array89 = new object[0 + 10];
		array89[0] = label51;
		array89[1] = grid28;
		array89[2] = verticalStackLayout12;
		array89[3] = grid30;
		array89[4] = border4;
		array89[5] = verticalStackLayout13;
		array89[6] = verticalStackLayout14;
		array89[7] = collectionView;
		array89[8] = grid32;
		array89[9] = tripsPage;
		object obj144;
		xamlServiceProvider98.Add(typeFromHandle90, obj144 = new SimpleValueTargetProvider(array89, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider98.Add(typeof(IReferenceProvider), obj144);
		xamlServiceProvider98.Add(typeof(IRootObjectProvider), obj144);
		xamlServiceProvider98.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(534, 45)));
		object obj145 = staticResourceExtension217.ProvideValue(xamlServiceProvider98);
		label51.SetValue(VisualElement.StyleProperty, (obj145 == null || !typeof(BindingBase).IsAssignableFrom(obj145.GetType())) ? obj145 : obj145);
		label51.SetValue(Label.TextProperty, "⏸\ufe0f");
		grid28.Children.Add(label51);
		label52.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension88.Key = "MetricTitleStyle";
		StaticResourceExtension staticResourceExtension218 = new StaticResourceExtension
		{
			Key = "MetricTitleStyle"
		};
		XamlServiceProvider xamlServiceProvider99 = new XamlServiceProvider();
		Type? typeFromHandle91 = typeof(IProvideValueTarget);
		object[] array90 = new object[0 + 10];
		array90[0] = label52;
		array90[1] = grid28;
		array90[2] = verticalStackLayout12;
		array90[3] = grid30;
		array90[4] = border4;
		array90[5] = verticalStackLayout13;
		array90[6] = verticalStackLayout14;
		array90[7] = collectionView;
		array90[8] = grid32;
		array90[9] = tripsPage;
		object obj146;
		xamlServiceProvider99.Add(typeFromHandle91, obj146 = new SimpleValueTargetProvider(array90, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider99.Add(typeof(IReferenceProvider), obj146);
		xamlServiceProvider99.Add(typeof(IRootObjectProvider), obj146);
		xamlServiceProvider99.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(538, 45)));
		object obj147 = staticResourceExtension218.ProvideValue(xamlServiceProvider99);
		label52.SetValue(VisualElement.StyleProperty, (obj147 == null || !typeof(BindingBase).IsAssignableFrom(obj147.GetType())) ? obj147 : obj147);
		translateExtension27.Text = "TripsPage_StandingTime";
		BindingBase binding28 = ((IMarkupExtension<BindingBase>)translateExtension27).ProvideValue((IServiceProvider)null);
		label52.SetBinding(Label.TextProperty, binding28);
		grid28.Children.Add(label52);
		verticalStackLayout12.Children.Add(grid28);
		grid29.SetValue(View.MarginProperty, new Thickness(0.0, 6.0, 0.0, 0.0));
		grid29.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star)));
		grid29.SetValue(Grid.ColumnSpacingProperty, 6.0);
		label53.SetValue(Grid.ColumnProperty, 1);
		staticResourceExtension89.Key = "MetricValueStyle";
		StaticResourceExtension staticResourceExtension219 = new StaticResourceExtension
		{
			Key = "MetricValueStyle"
		};
		XamlServiceProvider xamlServiceProvider100 = new XamlServiceProvider();
		Type? typeFromHandle92 = typeof(IProvideValueTarget);
		object[] array91 = new object[0 + 10];
		array91[0] = label53;
		array91[1] = grid29;
		array91[2] = verticalStackLayout12;
		array91[3] = grid30;
		array91[4] = border4;
		array91[5] = verticalStackLayout13;
		array91[6] = verticalStackLayout14;
		array91[7] = collectionView;
		array91[8] = grid32;
		array91[9] = tripsPage;
		object obj148;
		xamlServiceProvider100.Add(typeFromHandle92, obj148 = new SimpleValueTargetProvider(array91, VisualElement.StyleProperty, new NameScope[11]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope
		}, tripsPage));
		xamlServiceProvider100.Add(typeof(IReferenceProvider), obj148);
		xamlServiceProvider100.Add(typeof(IRootObjectProvider), obj148);
		xamlServiceProvider100.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(547, 45)));
		object obj149 = staticResourceExtension219.ProvideValue(xamlServiceProvider100);
		label53.SetValue(VisualElement.StyleProperty, (obj149 == null || !typeof(BindingBase).IsAssignableFrom(obj149.GetType())) ? obj149 : obj149);
		staticResourceExtension90.Key = "TimeSpanToTripsTimeStringConverter";
		StaticResourceExtension staticResourceExtension220 = new StaticResourceExtension
		{
			Key = "TimeSpanToTripsTimeStringConverter"
		};
		XamlServiceProvider xamlServiceProvider101 = new XamlServiceProvider();
		Type? typeFromHandle93 = typeof(IProvideValueTarget);
		object[] array92 = new object[0 + 11];
		array92[0] = bindingExtension39;
		array92[1] = label53;
		array92[2] = grid29;
		array92[3] = verticalStackLayout12;
		array92[4] = grid30;
		array92[5] = border4;
		array92[6] = verticalStackLayout13;
		array92[7] = verticalStackLayout14;
		array92[8] = collectionView;
		array92[9] = grid32;
		array92[10] = tripsPage;
		object obj150;
		xamlServiceProvider101.Add(typeFromHandle93, obj150 = new SimpleValueTargetProvider(array92, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[12]
		{
			nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope,
			nameScope, nameScope
		}, tripsPage));
		xamlServiceProvider101.Add(typeof(IReferenceProvider), obj150);
		xamlServiceProvider101.Add(typeof(IRootObjectProvider), obj150);
		xamlServiceProvider101.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(548, 45)));
		object converter5 = staticResourceExtension220.ProvideValue(xamlServiceProvider101);
		bindingExtension39.Converter = (IValueConverter)converter5;
		bindingExtension39.Mode = BindingMode.OneWay;
		bindingExtension39.Path = "StandingTime";
		bindingExtension39.TypedBinding = new TypedBinding<TripsPageViewModel, TimeSpan>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.StandingTime, true) : default((TimeSpan, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "StandingTime")
		});
		bindingExtension39.TypedBinding.Mode = bindingExtension39.Mode;
		bindingExtension39.TypedBinding.Converter = bindingExtension39.Converter;
		bindingExtension39.TypedBinding.ConverterParameter = bindingExtension39.ConverterParameter;
		bindingExtension39.TypedBinding.StringFormat = bindingExtension39.StringFormat;
		bindingExtension39.TypedBinding.Source = bindingExtension39.Source;
		bindingExtension39.TypedBinding.UpdateSourceEventName = bindingExtension39.UpdateSourceEventName;
		bindingExtension39.TypedBinding.FallbackValue = bindingExtension39.FallbackValue;
		bindingExtension39.TypedBinding.TargetNullValue = bindingExtension39.TargetNullValue;
		BindingBase typedBinding39 = bindingExtension39.TypedBinding;
		label53.SetBinding(Label.TextProperty, typedBinding39);
		grid29.Children.Add(label53);
		verticalStackLayout12.Children.Add(grid29);
		grid30.Children.Add(verticalStackLayout12);
		border4.SetValue(Border.ContentProperty, grid30);
		verticalStackLayout13.Children.Add(border4);
		verticalStackLayout14.Children.Add(verticalStackLayout13);
		picker.SetValue(View.MarginProperty, new Thickness(12.0, 0.0));
		staticResourceExtension91.Key = "TripsPageChartModesConverter";
		StaticResourceExtension staticResourceExtension221 = new StaticResourceExtension
		{
			Key = "TripsPageChartModesConverter"
		};
		XamlServiceProvider xamlServiceProvider102 = new XamlServiceProvider();
		Type? typeFromHandle94 = typeof(IProvideValueTarget);
		object[] array93 = new object[0 + 6];
		array93[0] = bindingExtension40;
		array93[1] = picker;
		array93[2] = verticalStackLayout14;
		array93[3] = collectionView;
		array93[4] = grid32;
		array93[5] = tripsPage;
		object obj151;
		xamlServiceProvider102.Add(typeFromHandle94, obj151 = new SimpleValueTargetProvider(array93, typeof(BindingExtension).GetRuntimeProperty("Converter"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider102.Add(typeof(IReferenceProvider), obj151);
		xamlServiceProvider102.Add(typeof(IRootObjectProvider), obj151);
		xamlServiceProvider102.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(580, 25)));
		object converter6 = staticResourceExtension221.ProvideValue(xamlServiceProvider102);
		bindingExtension40.Converter = (IValueConverter)converter6;
		bindingExtension40.Path = ".";
		XamlServiceProvider xamlServiceProvider103 = new XamlServiceProvider();
		Type? typeFromHandle95 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver xmlNamespaceResolver2 = new XmlNamespaceResolver();
		xmlNamespaceResolver2.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		xmlNamespaceResolver2.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		xmlNamespaceResolver2.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver2.Add("controls", "clr-namespace:CarScannerMaui.Controls");
		xmlNamespaceResolver2.Add("converters", "clr-namespace:CarScannerMaui.Common.XAMLConverters");
		xmlNamespaceResolver2.Add("datePicker", "clr-namespace:Syncfusion.Maui.Toolkit.Picker;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver2.Add("dc", "clr-namespace:CarScannerMaui.DriveCyclesV2");
		xmlNamespaceResolver2.Add("settings", "clr-namespace:CarScannerMaui.Settings");
		xmlNamespaceResolver2.Add("sfCharts", "clr-namespace:Syncfusion.Maui.Toolkit.Charts;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver2.Add("sfCore", "clr-namespace:Syncfusion.Maui.Toolkit;assembly=Syncfusion.Maui.Toolkit");
		xmlNamespaceResolver2.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		xmlNamespaceResolver2.Add("translate", "clr-namespace:LocalizationResourceManager.Maui;assembly=LocalizationResourceManager.Maui");
		xmlNamespaceResolver2.Add("vm", "clr-namespace:CarScannerMaui.DriveCyclesV2.Models");
		xamlServiceProvider103.Add(typeFromHandle95, new XamlTypeResolver(xmlNamespaceResolver2, typeof(TripsPage).Assembly));
		BindingBase itemDisplayBinding = ((IMarkupExtension<BindingBase>)bindingExtension40).ProvideValue((IServiceProvider)xamlServiceProvider103);
		picker.ItemDisplayBinding = itemDisplayBinding;
		staticResourceExtension92.Key = "TripsPageChartModesValues";
		StaticResourceExtension staticResourceExtension222 = new StaticResourceExtension
		{
			Key = "TripsPageChartModesValues"
		};
		XamlServiceProvider xamlServiceProvider104 = new XamlServiceProvider();
		Type? typeFromHandle96 = typeof(IProvideValueTarget);
		object[] array94 = new object[0 + 5];
		array94[0] = picker;
		array94[1] = verticalStackLayout14;
		array94[2] = collectionView;
		array94[3] = grid32;
		array94[4] = tripsPage;
		object obj152;
		xamlServiceProvider104.Add(typeFromHandle96, obj152 = new SimpleValueTargetProvider(array94, Picker.ItemsSourceProperty, new NameScope[6] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider104.Add(typeof(IReferenceProvider), obj152);
		xamlServiceProvider104.Add(typeof(IRootObjectProvider), obj152);
		xamlServiceProvider104.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(581, 25)));
		object obj153 = staticResourceExtension222.ProvideValue(xamlServiceProvider104);
		picker.SetValue(Picker.ItemsSourceProperty, (obj153 == null || !typeof(BindingBase).IsAssignableFrom(obj153.GetType())) ? obj153 : obj153);
		bindingExtension41.Mode = BindingMode.TwoWay;
		bindingExtension41.Path = "ChartMode";
		bindingExtension41.TypedBinding = new TypedBinding<TripsPageViewModel, TripsPageChartModes>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.ChartMode, true) : default((TripsPageChartModes, bool)), (TripsPageViewModel P_0, TripsPageChartModes P_1) =>
		{
			if (P_0 != null)
			{
				P_0.ChartMode = P_1;
			}
		}, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "ChartMode")
		});
		bindingExtension41.TypedBinding.Mode = bindingExtension41.Mode;
		bindingExtension41.TypedBinding.Converter = bindingExtension41.Converter;
		bindingExtension41.TypedBinding.ConverterParameter = bindingExtension41.ConverterParameter;
		bindingExtension41.TypedBinding.StringFormat = bindingExtension41.StringFormat;
		bindingExtension41.TypedBinding.Source = bindingExtension41.Source;
		bindingExtension41.TypedBinding.UpdateSourceEventName = bindingExtension41.UpdateSourceEventName;
		bindingExtension41.TypedBinding.FallbackValue = bindingExtension41.FallbackValue;
		bindingExtension41.TypedBinding.TargetNullValue = bindingExtension41.TargetNullValue;
		BindingBase typedBinding40 = bindingExtension41.TypedBinding;
		picker.SetBinding(Picker.SelectedItemProperty, typedBinding40);
		staticResourceExtension93.Key = "DarkAccentPrimary";
		StaticResourceExtension staticResourceExtension223 = new StaticResourceExtension
		{
			Key = "DarkAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider105 = new XamlServiceProvider();
		Type? typeFromHandle97 = typeof(IProvideValueTarget);
		object[] array95 = new object[0 + 6];
		array95[0] = appThemeBindingExtension11;
		array95[1] = picker;
		array95[2] = verticalStackLayout14;
		array95[3] = collectionView;
		array95[4] = grid32;
		array95[5] = tripsPage;
		object obj154;
		xamlServiceProvider105.Add(typeFromHandle97, obj154 = new SimpleValueTargetProvider(array95, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider105.Add(typeof(IReferenceProvider), obj154);
		xamlServiceProvider105.Add(typeof(IRootObjectProvider), obj154);
		xamlServiceProvider105.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(583, 25)));
		object dark11 = staticResourceExtension223.ProvideValue(xamlServiceProvider105);
		appThemeBindingExtension11.Dark = dark11;
		staticResourceExtension94.Key = "LightAccentPrimary";
		StaticResourceExtension staticResourceExtension224 = new StaticResourceExtension
		{
			Key = "LightAccentPrimary"
		};
		XamlServiceProvider xamlServiceProvider106 = new XamlServiceProvider();
		Type? typeFromHandle98 = typeof(IProvideValueTarget);
		object[] array96 = new object[0 + 6];
		array96[0] = appThemeBindingExtension11;
		array96[1] = picker;
		array96[2] = verticalStackLayout14;
		array96[3] = collectionView;
		array96[4] = grid32;
		array96[5] = tripsPage;
		object obj155;
		xamlServiceProvider106.Add(typeFromHandle98, obj155 = new SimpleValueTargetProvider(array96, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[7] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider106.Add(typeof(IReferenceProvider), obj155);
		xamlServiceProvider106.Add(typeof(IRootObjectProvider), obj155);
		xamlServiceProvider106.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(583, 25)));
		object light11 = staticResourceExtension224.ProvideValue(xamlServiceProvider106);
		appThemeBindingExtension11.Light = light11;
		XamlServiceProvider xamlServiceProvider107 = new XamlServiceProvider();
		xamlServiceProvider107.Add(typeof(IProvideValueTarget), new ValueTargetProvider(picker, Picker.TextColorProperty));
		xamlServiceProvider107.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(583, 25)));
		BindingBase binding29 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension11).ProvideValue((IServiceProvider)xamlServiceProvider107);
		picker.SetBinding(Picker.TextColorProperty, binding29);
		verticalStackLayout14.Children.Add(picker);
		grid31.SetValue(Microsoft.Maui.Controls.Layout.PaddingProperty, new Thickness(5.0, 0.0, 5.0, 5.0));
		grid31.SetValue(Grid.ColumnDefinitionsProperty, new ColumnDefinitionCollection(new ColumnDefinition(GridLength.Star), new ColumnDefinition(GridLength.Star)));
		label54.SetValue(Grid.ColumnProperty, 0);
		label54.SetValue(View.HorizontalOptionsProperty, LayoutOptions.Start);
		label54.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.Start);
		grid31.Children.Add(label54);
		label55.SetValue(Grid.ColumnProperty, 1);
		label55.SetValue(View.HorizontalOptionsProperty, LayoutOptions.End);
		label55.SetValue(Label.HorizontalTextAlignmentProperty, TextAlignment.End);
		grid31.Children.Add(label55);
		verticalStackLayout14.Children.Add(grid31);
		sfCartesianChart.SetValue(View.MarginProperty, new Thickness(5.0, 0.0));
		sfCartesianChart.SetValue(VisualElement.HeightRequestProperty, 220.0);
		categoryAxis.SetValue(CategoryAxis.IntervalProperty, 1.0);
		categoryAxis.LabelCreated += tripsPage.CategoryAxis_LabelCreated;
		bindingExtension42.Path = "XAxisLabelFormat";
		bindingExtension42.TypedBinding = new TypedBinding<TripsPageViewModel, string>((TripsPageViewModel P_0) => (P_0 != null) ? (P_0.XAxisLabelFormat, true) : default((string, bool)), null, new Tuple<Func<TripsPageViewModel, object>, string>[1]
		{
			new Tuple<Func<TripsPageViewModel, object>, string>((TripsPageViewModel P_0) => P_0, "XAxisLabelFormat")
		});
		bindingExtension42.TypedBinding.Mode = bindingExtension42.Mode;
		bindingExtension42.TypedBinding.Converter = bindingExtension42.Converter;
		bindingExtension42.TypedBinding.ConverterParameter = bindingExtension42.ConverterParameter;
		bindingExtension42.TypedBinding.StringFormat = bindingExtension42.StringFormat;
		bindingExtension42.TypedBinding.Source = bindingExtension42.Source;
		bindingExtension42.TypedBinding.UpdateSourceEventName = bindingExtension42.UpdateSourceEventName;
		bindingExtension42.TypedBinding.FallbackValue = bindingExtension42.FallbackValue;
		bindingExtension42.TypedBinding.TargetNullValue = bindingExtension42.TargetNullValue;
		BindingBase typedBinding41 = bindingExtension42.TypedBinding;
		chartAxisLabelStyle.SetBinding(ChartLabelStyle.LabelFormatProperty, typedBinding41);
		staticResourceExtension95.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension225 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider108 = new XamlServiceProvider();
		Type? typeFromHandle99 = typeof(IProvideValueTarget);
		object[] array97 = new object[0 + 8];
		array97[0] = appThemeBindingExtension12;
		array97[1] = chartAxisLabelStyle;
		array97[2] = categoryAxis;
		array97[3] = sfCartesianChart;
		array97[4] = verticalStackLayout14;
		array97[5] = collectionView;
		array97[6] = grid32;
		array97[7] = tripsPage;
		object obj156;
		xamlServiceProvider108.Add(typeFromHandle99, obj156 = new SimpleValueTargetProvider(array97, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider108.Add(typeof(IReferenceProvider), obj156);
		xamlServiceProvider108.Add(typeof(IRootObjectProvider), obj156);
		xamlServiceProvider108.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(604, 108)));
		object dark12 = staticResourceExtension225.ProvideValue(xamlServiceProvider108);
		appThemeBindingExtension12.Dark = dark12;
		staticResourceExtension96.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension226 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider109 = new XamlServiceProvider();
		Type? typeFromHandle100 = typeof(IProvideValueTarget);
		object[] array98 = new object[0 + 8];
		array98[0] = appThemeBindingExtension12;
		array98[1] = chartAxisLabelStyle;
		array98[2] = categoryAxis;
		array98[3] = sfCartesianChart;
		array98[4] = verticalStackLayout14;
		array98[5] = collectionView;
		array98[6] = grid32;
		array98[7] = tripsPage;
		object obj157;
		xamlServiceProvider109.Add(typeFromHandle100, obj157 = new SimpleValueTargetProvider(array98, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider109.Add(typeof(IReferenceProvider), obj157);
		xamlServiceProvider109.Add(typeof(IRootObjectProvider), obj157);
		xamlServiceProvider109.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(604, 108)));
		object light12 = staticResourceExtension226.ProvideValue(xamlServiceProvider109);
		appThemeBindingExtension12.Light = light12;
		XamlServiceProvider xamlServiceProvider110 = new XamlServiceProvider();
		xamlServiceProvider110.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider110.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(604, 108)));
		BindingBase binding30 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension12).ProvideValue((IServiceProvider)xamlServiceProvider110);
		chartAxisLabelStyle.SetBinding(ChartLabelStyle.TextColorProperty, binding30);
		categoryAxis.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle);
		staticResourceExtension97.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension227 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider111 = new XamlServiceProvider();
		Type? typeFromHandle101 = typeof(IProvideValueTarget);
		object[] array99 = new object[0 + 8];
		array99[0] = appThemeBindingExtension13;
		array99[1] = chartLineStyle;
		array99[2] = categoryAxis;
		array99[3] = sfCartesianChart;
		array99[4] = verticalStackLayout14;
		array99[5] = collectionView;
		array99[6] = grid32;
		array99[7] = tripsPage;
		object obj158;
		xamlServiceProvider111.Add(typeFromHandle101, obj158 = new SimpleValueTargetProvider(array99, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider111.Add(typeof(IReferenceProvider), obj158);
		xamlServiceProvider111.Add(typeof(IRootObjectProvider), obj158);
		xamlServiceProvider111.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(607, 62)));
		object dark13 = staticResourceExtension227.ProvideValue(xamlServiceProvider111);
		appThemeBindingExtension13.Dark = dark13;
		staticResourceExtension98.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension228 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider112 = new XamlServiceProvider();
		Type? typeFromHandle102 = typeof(IProvideValueTarget);
		object[] array100 = new object[0 + 8];
		array100[0] = appThemeBindingExtension13;
		array100[1] = chartLineStyle;
		array100[2] = categoryAxis;
		array100[3] = sfCartesianChart;
		array100[4] = verticalStackLayout14;
		array100[5] = collectionView;
		array100[6] = grid32;
		array100[7] = tripsPage;
		object obj159;
		xamlServiceProvider112.Add(typeFromHandle102, obj159 = new SimpleValueTargetProvider(array100, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider112.Add(typeof(IReferenceProvider), obj159);
		xamlServiceProvider112.Add(typeof(IRootObjectProvider), obj159);
		xamlServiceProvider112.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(607, 62)));
		object light13 = staticResourceExtension228.ProvideValue(xamlServiceProvider112);
		appThemeBindingExtension13.Light = light13;
		XamlServiceProvider xamlServiceProvider113 = new XamlServiceProvider();
		xamlServiceProvider113.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle, ChartLineStyle.StrokeProperty));
		xamlServiceProvider113.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(607, 62)));
		BindingBase binding31 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension13).ProvideValue((IServiceProvider)xamlServiceProvider113);
		chartLineStyle.SetBinding(ChartLineStyle.StrokeProperty, binding31);
		chartLineStyle.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		categoryAxis.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle);
		staticResourceExtension99.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension229 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider114 = new XamlServiceProvider();
		Type? typeFromHandle103 = typeof(IProvideValueTarget);
		object[] array101 = new object[0 + 8];
		array101[0] = appThemeBindingExtension14;
		array101[1] = chartAxisTickStyle;
		array101[2] = categoryAxis;
		array101[3] = sfCartesianChart;
		array101[4] = verticalStackLayout14;
		array101[5] = collectionView;
		array101[6] = grid32;
		array101[7] = tripsPage;
		object obj160;
		xamlServiceProvider114.Add(typeFromHandle103, obj160 = new SimpleValueTargetProvider(array101, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider114.Add(typeof(IReferenceProvider), obj160);
		xamlServiceProvider114.Add(typeof(IRootObjectProvider), obj160);
		xamlServiceProvider114.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(610, 66)));
		object dark14 = staticResourceExtension229.ProvideValue(xamlServiceProvider114);
		appThemeBindingExtension14.Dark = dark14;
		staticResourceExtension100.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension230 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider115 = new XamlServiceProvider();
		Type? typeFromHandle104 = typeof(IProvideValueTarget);
		object[] array102 = new object[0 + 8];
		array102[0] = appThemeBindingExtension14;
		array102[1] = chartAxisTickStyle;
		array102[2] = categoryAxis;
		array102[3] = sfCartesianChart;
		array102[4] = verticalStackLayout14;
		array102[5] = collectionView;
		array102[6] = grid32;
		array102[7] = tripsPage;
		object obj161;
		xamlServiceProvider115.Add(typeFromHandle104, obj161 = new SimpleValueTargetProvider(array102, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider115.Add(typeof(IReferenceProvider), obj161);
		xamlServiceProvider115.Add(typeof(IRootObjectProvider), obj161);
		xamlServiceProvider115.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(610, 66)));
		object light14 = staticResourceExtension230.ProvideValue(xamlServiceProvider115);
		appThemeBindingExtension14.Light = light14;
		XamlServiceProvider xamlServiceProvider116 = new XamlServiceProvider();
		xamlServiceProvider116.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider116.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(610, 66)));
		BindingBase binding32 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension14).ProvideValue((IServiceProvider)xamlServiceProvider116);
		chartAxisTickStyle.SetBinding(ChartAxisTickStyle.StrokeProperty, binding32);
		chartAxisTickStyle.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		categoryAxis.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle);
		staticResourceExtension101.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension231 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider117 = new XamlServiceProvider();
		Type? typeFromHandle105 = typeof(IProvideValueTarget);
		object[] array103 = new object[0 + 8];
		array103[0] = appThemeBindingExtension15;
		array103[1] = chartLineStyle2;
		array103[2] = categoryAxis;
		array103[3] = sfCartesianChart;
		array103[4] = verticalStackLayout14;
		array103[5] = collectionView;
		array103[6] = grid32;
		array103[7] = tripsPage;
		object obj162;
		xamlServiceProvider117.Add(typeFromHandle105, obj162 = new SimpleValueTargetProvider(array103, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider117.Add(typeof(IReferenceProvider), obj162);
		xamlServiceProvider117.Add(typeof(IRootObjectProvider), obj162);
		xamlServiceProvider117.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(613, 62)));
		object dark15 = staticResourceExtension231.ProvideValue(xamlServiceProvider117);
		appThemeBindingExtension15.Dark = dark15;
		staticResourceExtension102.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension232 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider118 = new XamlServiceProvider();
		Type? typeFromHandle106 = typeof(IProvideValueTarget);
		object[] array104 = new object[0 + 8];
		array104[0] = appThemeBindingExtension15;
		array104[1] = chartLineStyle2;
		array104[2] = categoryAxis;
		array104[3] = sfCartesianChart;
		array104[4] = verticalStackLayout14;
		array104[5] = collectionView;
		array104[6] = grid32;
		array104[7] = tripsPage;
		object obj163;
		xamlServiceProvider118.Add(typeFromHandle106, obj163 = new SimpleValueTargetProvider(array104, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider118.Add(typeof(IReferenceProvider), obj163);
		xamlServiceProvider118.Add(typeof(IRootObjectProvider), obj163);
		xamlServiceProvider118.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(613, 62)));
		object light15 = staticResourceExtension232.ProvideValue(xamlServiceProvider118);
		appThemeBindingExtension15.Light = light15;
		XamlServiceProvider xamlServiceProvider119 = new XamlServiceProvider();
		xamlServiceProvider119.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle2, ChartLineStyle.StrokeProperty));
		xamlServiceProvider119.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(613, 62)));
		BindingBase binding33 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension15).ProvideValue((IServiceProvider)xamlServiceProvider119);
		chartLineStyle2.SetBinding(ChartLineStyle.StrokeProperty, binding33);
		chartLineStyle2.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		categoryAxis.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle2);
		sfCartesianChart.XAxes.Add(categoryAxis);
		numericalAxis.SetValue(ChartAxis.NameProperty, "LeftAxis");
		numericalAxis.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis.LabelCreated += tripsPage.NumericalAxis_LabelCreated;
		numericalAxis.SetValue(ChartAxis.LabelsIntersectActionProperty, AxisLabelsIntersectAction.Wrap);
		staticResourceExtension103.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension233 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider120 = new XamlServiceProvider();
		Type? typeFromHandle107 = typeof(IProvideValueTarget);
		object[] array105 = new object[0 + 7];
		array105[0] = chartAxisLabelStyle2;
		array105[1] = numericalAxis;
		array105[2] = sfCartesianChart;
		array105[3] = verticalStackLayout14;
		array105[4] = collectionView;
		array105[5] = grid32;
		array105[6] = tripsPage;
		object obj164;
		xamlServiceProvider120.Add(typeFromHandle107, obj164 = new SimpleValueTargetProvider(array105, ChartLabelStyle.FontSizeProperty, new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider120.Add(typeof(IReferenceProvider), obj164);
		xamlServiceProvider120.Add(typeof(IRootObjectProvider), obj164);
		xamlServiceProvider120.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(645, 41)));
		object obj165 = staticResourceExtension233.ProvideValue(xamlServiceProvider120);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.FontSizeProperty, (obj165 == null || !typeof(BindingBase).IsAssignableFrom(obj165.GetType())) ? ((object)(double)obj165) : obj165);
		chartAxisLabelStyle2.SetValue(ChartLabelStyle.LabelFormatProperty, "0.##");
		staticResourceExtension104.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension234 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider121 = new XamlServiceProvider();
		Type? typeFromHandle108 = typeof(IProvideValueTarget);
		object[] array106 = new object[0 + 8];
		array106[0] = appThemeBindingExtension16;
		array106[1] = chartAxisLabelStyle2;
		array106[2] = numericalAxis;
		array106[3] = sfCartesianChart;
		array106[4] = verticalStackLayout14;
		array106[5] = collectionView;
		array106[6] = grid32;
		array106[7] = tripsPage;
		object obj166;
		xamlServiceProvider121.Add(typeFromHandle108, obj166 = new SimpleValueTargetProvider(array106, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider121.Add(typeof(IReferenceProvider), obj166);
		xamlServiceProvider121.Add(typeof(IRootObjectProvider), obj166);
		xamlServiceProvider121.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(647, 41)));
		object dark16 = staticResourceExtension234.ProvideValue(xamlServiceProvider121);
		appThemeBindingExtension16.Dark = dark16;
		staticResourceExtension105.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension235 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider122 = new XamlServiceProvider();
		Type? typeFromHandle109 = typeof(IProvideValueTarget);
		object[] array107 = new object[0 + 8];
		array107[0] = appThemeBindingExtension16;
		array107[1] = chartAxisLabelStyle2;
		array107[2] = numericalAxis;
		array107[3] = sfCartesianChart;
		array107[4] = verticalStackLayout14;
		array107[5] = collectionView;
		array107[6] = grid32;
		array107[7] = tripsPage;
		object obj167;
		xamlServiceProvider122.Add(typeFromHandle109, obj167 = new SimpleValueTargetProvider(array107, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider122.Add(typeof(IReferenceProvider), obj167);
		xamlServiceProvider122.Add(typeof(IRootObjectProvider), obj167);
		xamlServiceProvider122.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(647, 41)));
		object light16 = staticResourceExtension235.ProvideValue(xamlServiceProvider122);
		appThemeBindingExtension16.Light = light16;
		XamlServiceProvider xamlServiceProvider123 = new XamlServiceProvider();
		xamlServiceProvider123.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle2, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider123.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(647, 41)));
		BindingBase binding34 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension16).ProvideValue((IServiceProvider)xamlServiceProvider123);
		chartAxisLabelStyle2.SetBinding(ChartLabelStyle.TextColorProperty, binding34);
		numericalAxis.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle2);
		staticResourceExtension106.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension236 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider124 = new XamlServiceProvider();
		Type? typeFromHandle110 = typeof(IProvideValueTarget);
		object[] array108 = new object[0 + 8];
		array108[0] = appThemeBindingExtension17;
		array108[1] = chartLineStyle3;
		array108[2] = numericalAxis;
		array108[3] = sfCartesianChart;
		array108[4] = verticalStackLayout14;
		array108[5] = collectionView;
		array108[6] = grid32;
		array108[7] = tripsPage;
		object obj168;
		xamlServiceProvider124.Add(typeFromHandle110, obj168 = new SimpleValueTargetProvider(array108, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider124.Add(typeof(IReferenceProvider), obj168);
		xamlServiceProvider124.Add(typeof(IRootObjectProvider), obj168);
		xamlServiceProvider124.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(651, 62)));
		object dark17 = staticResourceExtension236.ProvideValue(xamlServiceProvider124);
		appThemeBindingExtension17.Dark = dark17;
		staticResourceExtension107.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension237 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider125 = new XamlServiceProvider();
		Type? typeFromHandle111 = typeof(IProvideValueTarget);
		object[] array109 = new object[0 + 8];
		array109[0] = appThemeBindingExtension17;
		array109[1] = chartLineStyle3;
		array109[2] = numericalAxis;
		array109[3] = sfCartesianChart;
		array109[4] = verticalStackLayout14;
		array109[5] = collectionView;
		array109[6] = grid32;
		array109[7] = tripsPage;
		object obj169;
		xamlServiceProvider125.Add(typeFromHandle111, obj169 = new SimpleValueTargetProvider(array109, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider125.Add(typeof(IReferenceProvider), obj169);
		xamlServiceProvider125.Add(typeof(IRootObjectProvider), obj169);
		xamlServiceProvider125.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(651, 62)));
		object light17 = staticResourceExtension237.ProvideValue(xamlServiceProvider125);
		appThemeBindingExtension17.Light = light17;
		XamlServiceProvider xamlServiceProvider126 = new XamlServiceProvider();
		xamlServiceProvider126.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle3, ChartLineStyle.StrokeProperty));
		xamlServiceProvider126.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(651, 62)));
		BindingBase binding35 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension17).ProvideValue((IServiceProvider)xamlServiceProvider126);
		chartLineStyle3.SetBinding(ChartLineStyle.StrokeProperty, binding35);
		chartLineStyle3.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle3);
		staticResourceExtension108.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension238 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider127 = new XamlServiceProvider();
		Type? typeFromHandle112 = typeof(IProvideValueTarget);
		object[] array110 = new object[0 + 8];
		array110[0] = appThemeBindingExtension18;
		array110[1] = chartLineStyle4;
		array110[2] = numericalAxis;
		array110[3] = sfCartesianChart;
		array110[4] = verticalStackLayout14;
		array110[5] = collectionView;
		array110[6] = grid32;
		array110[7] = tripsPage;
		object obj170;
		xamlServiceProvider127.Add(typeFromHandle112, obj170 = new SimpleValueTargetProvider(array110, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider127.Add(typeof(IReferenceProvider), obj170);
		xamlServiceProvider127.Add(typeof(IRootObjectProvider), obj170);
		xamlServiceProvider127.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(654, 62)));
		object dark18 = staticResourceExtension238.ProvideValue(xamlServiceProvider127);
		appThemeBindingExtension18.Dark = dark18;
		staticResourceExtension109.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension239 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider128 = new XamlServiceProvider();
		Type? typeFromHandle113 = typeof(IProvideValueTarget);
		object[] array111 = new object[0 + 8];
		array111[0] = appThemeBindingExtension18;
		array111[1] = chartLineStyle4;
		array111[2] = numericalAxis;
		array111[3] = sfCartesianChart;
		array111[4] = verticalStackLayout14;
		array111[5] = collectionView;
		array111[6] = grid32;
		array111[7] = tripsPage;
		object obj171;
		xamlServiceProvider128.Add(typeFromHandle113, obj171 = new SimpleValueTargetProvider(array111, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider128.Add(typeof(IReferenceProvider), obj171);
		xamlServiceProvider128.Add(typeof(IRootObjectProvider), obj171);
		xamlServiceProvider128.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(654, 62)));
		object light18 = staticResourceExtension239.ProvideValue(xamlServiceProvider128);
		appThemeBindingExtension18.Light = light18;
		XamlServiceProvider xamlServiceProvider129 = new XamlServiceProvider();
		xamlServiceProvider129.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle4, ChartLineStyle.StrokeProperty));
		xamlServiceProvider129.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(654, 62)));
		BindingBase binding36 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension18).ProvideValue((IServiceProvider)xamlServiceProvider129);
		chartLineStyle4.SetBinding(ChartLineStyle.StrokeProperty, binding36);
		chartLineStyle4.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle4);
		staticResourceExtension110.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension240 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider130 = new XamlServiceProvider();
		Type? typeFromHandle114 = typeof(IProvideValueTarget);
		object[] array112 = new object[0 + 8];
		array112[0] = appThemeBindingExtension19;
		array112[1] = chartAxisTickStyle2;
		array112[2] = numericalAxis;
		array112[3] = sfCartesianChart;
		array112[4] = verticalStackLayout14;
		array112[5] = collectionView;
		array112[6] = grid32;
		array112[7] = tripsPage;
		object obj172;
		xamlServiceProvider130.Add(typeFromHandle114, obj172 = new SimpleValueTargetProvider(array112, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider130.Add(typeof(IReferenceProvider), obj172);
		xamlServiceProvider130.Add(typeof(IRootObjectProvider), obj172);
		xamlServiceProvider130.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(657, 66)));
		object dark19 = staticResourceExtension240.ProvideValue(xamlServiceProvider130);
		appThemeBindingExtension19.Dark = dark19;
		staticResourceExtension111.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension241 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider131 = new XamlServiceProvider();
		Type? typeFromHandle115 = typeof(IProvideValueTarget);
		object[] array113 = new object[0 + 8];
		array113[0] = appThemeBindingExtension19;
		array113[1] = chartAxisTickStyle2;
		array113[2] = numericalAxis;
		array113[3] = sfCartesianChart;
		array113[4] = verticalStackLayout14;
		array113[5] = collectionView;
		array113[6] = grid32;
		array113[7] = tripsPage;
		object obj173;
		xamlServiceProvider131.Add(typeFromHandle115, obj173 = new SimpleValueTargetProvider(array113, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider131.Add(typeof(IReferenceProvider), obj173);
		xamlServiceProvider131.Add(typeof(IRootObjectProvider), obj173);
		xamlServiceProvider131.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(657, 66)));
		object light19 = staticResourceExtension241.ProvideValue(xamlServiceProvider131);
		appThemeBindingExtension19.Light = light19;
		XamlServiceProvider xamlServiceProvider132 = new XamlServiceProvider();
		xamlServiceProvider132.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle2, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider132.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(657, 66)));
		BindingBase binding37 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension19).ProvideValue((IServiceProvider)xamlServiceProvider132);
		chartAxisTickStyle2.SetBinding(ChartAxisTickStyle.StrokeProperty, binding37);
		chartAxisTickStyle2.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle2);
		staticResourceExtension112.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension242 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider133 = new XamlServiceProvider();
		Type? typeFromHandle116 = typeof(IProvideValueTarget);
		object[] array114 = new object[0 + 8];
		array114[0] = appThemeBindingExtension20;
		array114[1] = chartAxisTickStyle3;
		array114[2] = numericalAxis;
		array114[3] = sfCartesianChart;
		array114[4] = verticalStackLayout14;
		array114[5] = collectionView;
		array114[6] = grid32;
		array114[7] = tripsPage;
		object obj174;
		xamlServiceProvider133.Add(typeFromHandle116, obj174 = new SimpleValueTargetProvider(array114, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider133.Add(typeof(IReferenceProvider), obj174);
		xamlServiceProvider133.Add(typeof(IRootObjectProvider), obj174);
		xamlServiceProvider133.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(660, 66)));
		object dark20 = staticResourceExtension242.ProvideValue(xamlServiceProvider133);
		appThemeBindingExtension20.Dark = dark20;
		staticResourceExtension113.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension243 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider134 = new XamlServiceProvider();
		Type? typeFromHandle117 = typeof(IProvideValueTarget);
		object[] array115 = new object[0 + 8];
		array115[0] = appThemeBindingExtension20;
		array115[1] = chartAxisTickStyle3;
		array115[2] = numericalAxis;
		array115[3] = sfCartesianChart;
		array115[4] = verticalStackLayout14;
		array115[5] = collectionView;
		array115[6] = grid32;
		array115[7] = tripsPage;
		object obj175;
		xamlServiceProvider134.Add(typeFromHandle117, obj175 = new SimpleValueTargetProvider(array115, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider134.Add(typeof(IReferenceProvider), obj175);
		xamlServiceProvider134.Add(typeof(IRootObjectProvider), obj175);
		xamlServiceProvider134.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(660, 66)));
		object light20 = staticResourceExtension243.ProvideValue(xamlServiceProvider134);
		appThemeBindingExtension20.Light = light20;
		XamlServiceProvider xamlServiceProvider135 = new XamlServiceProvider();
		xamlServiceProvider135.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle3, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider135.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(660, 66)));
		BindingBase binding38 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension20).ProvideValue((IServiceProvider)xamlServiceProvider135);
		chartAxisTickStyle3.SetBinding(ChartAxisTickStyle.StrokeProperty, binding38);
		chartAxisTickStyle3.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle3);
		staticResourceExtension114.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension244 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider136 = new XamlServiceProvider();
		Type? typeFromHandle118 = typeof(IProvideValueTarget);
		object[] array116 = new object[0 + 8];
		array116[0] = appThemeBindingExtension21;
		array116[1] = chartLineStyle5;
		array116[2] = numericalAxis;
		array116[3] = sfCartesianChart;
		array116[4] = verticalStackLayout14;
		array116[5] = collectionView;
		array116[6] = grid32;
		array116[7] = tripsPage;
		object obj176;
		xamlServiceProvider136.Add(typeFromHandle118, obj176 = new SimpleValueTargetProvider(array116, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider136.Add(typeof(IReferenceProvider), obj176);
		xamlServiceProvider136.Add(typeof(IRootObjectProvider), obj176);
		xamlServiceProvider136.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(663, 62)));
		object dark21 = staticResourceExtension244.ProvideValue(xamlServiceProvider136);
		appThemeBindingExtension21.Dark = dark21;
		staticResourceExtension115.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension245 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider137 = new XamlServiceProvider();
		Type? typeFromHandle119 = typeof(IProvideValueTarget);
		object[] array117 = new object[0 + 8];
		array117[0] = appThemeBindingExtension21;
		array117[1] = chartLineStyle5;
		array117[2] = numericalAxis;
		array117[3] = sfCartesianChart;
		array117[4] = verticalStackLayout14;
		array117[5] = collectionView;
		array117[6] = grid32;
		array117[7] = tripsPage;
		object obj177;
		xamlServiceProvider137.Add(typeFromHandle119, obj177 = new SimpleValueTargetProvider(array117, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider137.Add(typeof(IReferenceProvider), obj177);
		xamlServiceProvider137.Add(typeof(IRootObjectProvider), obj177);
		xamlServiceProvider137.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(663, 62)));
		object light21 = staticResourceExtension245.ProvideValue(xamlServiceProvider137);
		appThemeBindingExtension21.Light = light21;
		XamlServiceProvider xamlServiceProvider138 = new XamlServiceProvider();
		xamlServiceProvider138.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle5, ChartLineStyle.StrokeProperty));
		xamlServiceProvider138.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(663, 62)));
		BindingBase binding39 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension21).ProvideValue((IServiceProvider)xamlServiceProvider138);
		chartLineStyle5.SetBinding(ChartLineStyle.StrokeProperty, binding39);
		chartLineStyle5.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle5);
		sfCartesianChart.YAxes.Add(numericalAxis);
		numericalAxis2.SetValue(ChartAxis.NameProperty, "RightAxis");
		numericalAxis2.SetValue(ChartAxis.CrossesAtProperty, num);
		numericalAxis2.SetValue(ChartAxis.EdgeLabelsDrawingModeProperty, EdgeLabelsDrawingMode.Center);
		numericalAxis2.LabelCreated += tripsPage.NumericalAxis_LabelCreated;
		staticResourceExtension116.Key = "NormalFontSize";
		StaticResourceExtension staticResourceExtension246 = new StaticResourceExtension
		{
			Key = "NormalFontSize"
		};
		XamlServiceProvider xamlServiceProvider139 = new XamlServiceProvider();
		Type? typeFromHandle120 = typeof(IProvideValueTarget);
		object[] array118 = new object[0 + 7];
		array118[0] = chartAxisLabelStyle3;
		array118[1] = numericalAxis2;
		array118[2] = sfCartesianChart;
		array118[3] = verticalStackLayout14;
		array118[4] = collectionView;
		array118[5] = grid32;
		array118[6] = tripsPage;
		object obj178;
		xamlServiceProvider139.Add(typeFromHandle120, obj178 = new SimpleValueTargetProvider(array118, ChartLabelStyle.FontSizeProperty, new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider139.Add(typeof(IReferenceProvider), obj178);
		xamlServiceProvider139.Add(typeof(IRootObjectProvider), obj178);
		xamlServiceProvider139.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(674, 41)));
		object obj179 = staticResourceExtension246.ProvideValue(xamlServiceProvider139);
		chartAxisLabelStyle3.SetValue(ChartLabelStyle.FontSizeProperty, (obj179 == null || !typeof(BindingBase).IsAssignableFrom(obj179.GetType())) ? ((object)(double)obj179) : obj179);
		chartAxisLabelStyle3.SetValue(ChartLabelStyle.LabelFormatProperty, "0.###");
		staticResourceExtension117.Key = "DarkChartText";
		StaticResourceExtension staticResourceExtension247 = new StaticResourceExtension
		{
			Key = "DarkChartText"
		};
		XamlServiceProvider xamlServiceProvider140 = new XamlServiceProvider();
		Type? typeFromHandle121 = typeof(IProvideValueTarget);
		object[] array119 = new object[0 + 8];
		array119[0] = appThemeBindingExtension22;
		array119[1] = chartAxisLabelStyle3;
		array119[2] = numericalAxis2;
		array119[3] = sfCartesianChart;
		array119[4] = verticalStackLayout14;
		array119[5] = collectionView;
		array119[6] = grid32;
		array119[7] = tripsPage;
		object obj180;
		xamlServiceProvider140.Add(typeFromHandle121, obj180 = new SimpleValueTargetProvider(array119, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider140.Add(typeof(IReferenceProvider), obj180);
		xamlServiceProvider140.Add(typeof(IRootObjectProvider), obj180);
		xamlServiceProvider140.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(676, 41)));
		object dark22 = staticResourceExtension247.ProvideValue(xamlServiceProvider140);
		appThemeBindingExtension22.Dark = dark22;
		staticResourceExtension118.Key = "LightChartText";
		StaticResourceExtension staticResourceExtension248 = new StaticResourceExtension
		{
			Key = "LightChartText"
		};
		XamlServiceProvider xamlServiceProvider141 = new XamlServiceProvider();
		Type? typeFromHandle122 = typeof(IProvideValueTarget);
		object[] array120 = new object[0 + 8];
		array120[0] = appThemeBindingExtension22;
		array120[1] = chartAxisLabelStyle3;
		array120[2] = numericalAxis2;
		array120[3] = sfCartesianChart;
		array120[4] = verticalStackLayout14;
		array120[5] = collectionView;
		array120[6] = grid32;
		array120[7] = tripsPage;
		object obj181;
		xamlServiceProvider141.Add(typeFromHandle122, obj181 = new SimpleValueTargetProvider(array120, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider141.Add(typeof(IReferenceProvider), obj181);
		xamlServiceProvider141.Add(typeof(IRootObjectProvider), obj181);
		xamlServiceProvider141.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(676, 41)));
		object light22 = staticResourceExtension248.ProvideValue(xamlServiceProvider141);
		appThemeBindingExtension22.Light = light22;
		XamlServiceProvider xamlServiceProvider142 = new XamlServiceProvider();
		xamlServiceProvider142.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisLabelStyle3, ChartLabelStyle.TextColorProperty));
		xamlServiceProvider142.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(676, 41)));
		BindingBase binding40 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension22).ProvideValue((IServiceProvider)xamlServiceProvider142);
		chartAxisLabelStyle3.SetBinding(ChartLabelStyle.TextColorProperty, binding40);
		numericalAxis2.SetValue(ChartAxis.LabelStyleProperty, chartAxisLabelStyle3);
		staticResourceExtension119.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension249 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider143 = new XamlServiceProvider();
		Type? typeFromHandle123 = typeof(IProvideValueTarget);
		object[] array121 = new object[0 + 8];
		array121[0] = appThemeBindingExtension23;
		array121[1] = chartLineStyle6;
		array121[2] = numericalAxis2;
		array121[3] = sfCartesianChart;
		array121[4] = verticalStackLayout14;
		array121[5] = collectionView;
		array121[6] = grid32;
		array121[7] = tripsPage;
		object obj182;
		xamlServiceProvider143.Add(typeFromHandle123, obj182 = new SimpleValueTargetProvider(array121, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider143.Add(typeof(IReferenceProvider), obj182);
		xamlServiceProvider143.Add(typeof(IRootObjectProvider), obj182);
		xamlServiceProvider143.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(680, 62)));
		object dark23 = staticResourceExtension249.ProvideValue(xamlServiceProvider143);
		appThemeBindingExtension23.Dark = dark23;
		staticResourceExtension120.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension250 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider144 = new XamlServiceProvider();
		Type? typeFromHandle124 = typeof(IProvideValueTarget);
		object[] array122 = new object[0 + 8];
		array122[0] = appThemeBindingExtension23;
		array122[1] = chartLineStyle6;
		array122[2] = numericalAxis2;
		array122[3] = sfCartesianChart;
		array122[4] = verticalStackLayout14;
		array122[5] = collectionView;
		array122[6] = grid32;
		array122[7] = tripsPage;
		object obj183;
		xamlServiceProvider144.Add(typeFromHandle124, obj183 = new SimpleValueTargetProvider(array122, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider144.Add(typeof(IReferenceProvider), obj183);
		xamlServiceProvider144.Add(typeof(IRootObjectProvider), obj183);
		xamlServiceProvider144.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(680, 62)));
		object light23 = staticResourceExtension250.ProvideValue(xamlServiceProvider144);
		appThemeBindingExtension23.Light = light23;
		XamlServiceProvider xamlServiceProvider145 = new XamlServiceProvider();
		xamlServiceProvider145.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle6, ChartLineStyle.StrokeProperty));
		xamlServiceProvider145.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(680, 62)));
		BindingBase binding41 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension23).ProvideValue((IServiceProvider)xamlServiceProvider145);
		chartLineStyle6.SetBinding(ChartLineStyle.StrokeProperty, binding41);
		chartLineStyle6.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorGridLineStyleProperty, chartLineStyle6);
		staticResourceExtension121.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension251 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider146 = new XamlServiceProvider();
		Type? typeFromHandle125 = typeof(IProvideValueTarget);
		object[] array123 = new object[0 + 8];
		array123[0] = appThemeBindingExtension24;
		array123[1] = chartLineStyle7;
		array123[2] = numericalAxis2;
		array123[3] = sfCartesianChart;
		array123[4] = verticalStackLayout14;
		array123[5] = collectionView;
		array123[6] = grid32;
		array123[7] = tripsPage;
		object obj184;
		xamlServiceProvider146.Add(typeFromHandle125, obj184 = new SimpleValueTargetProvider(array123, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider146.Add(typeof(IReferenceProvider), obj184);
		xamlServiceProvider146.Add(typeof(IRootObjectProvider), obj184);
		xamlServiceProvider146.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(683, 62)));
		object dark24 = staticResourceExtension251.ProvideValue(xamlServiceProvider146);
		appThemeBindingExtension24.Dark = dark24;
		staticResourceExtension122.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension252 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider147 = new XamlServiceProvider();
		Type? typeFromHandle126 = typeof(IProvideValueTarget);
		object[] array124 = new object[0 + 8];
		array124[0] = appThemeBindingExtension24;
		array124[1] = chartLineStyle7;
		array124[2] = numericalAxis2;
		array124[3] = sfCartesianChart;
		array124[4] = verticalStackLayout14;
		array124[5] = collectionView;
		array124[6] = grid32;
		array124[7] = tripsPage;
		object obj185;
		xamlServiceProvider147.Add(typeFromHandle126, obj185 = new SimpleValueTargetProvider(array124, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider147.Add(typeof(IReferenceProvider), obj185);
		xamlServiceProvider147.Add(typeof(IRootObjectProvider), obj185);
		xamlServiceProvider147.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(683, 62)));
		object light24 = staticResourceExtension252.ProvideValue(xamlServiceProvider147);
		appThemeBindingExtension24.Light = light24;
		XamlServiceProvider xamlServiceProvider148 = new XamlServiceProvider();
		xamlServiceProvider148.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle7, ChartLineStyle.StrokeProperty));
		xamlServiceProvider148.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(683, 62)));
		BindingBase binding42 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension24).ProvideValue((IServiceProvider)xamlServiceProvider148);
		chartLineStyle7.SetBinding(ChartLineStyle.StrokeProperty, binding42);
		chartLineStyle7.SetValue(ChartLineStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorGridLineStyleProperty, chartLineStyle7);
		staticResourceExtension123.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension253 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider149 = new XamlServiceProvider();
		Type? typeFromHandle127 = typeof(IProvideValueTarget);
		object[] array125 = new object[0 + 8];
		array125[0] = appThemeBindingExtension25;
		array125[1] = chartAxisTickStyle4;
		array125[2] = numericalAxis2;
		array125[3] = sfCartesianChart;
		array125[4] = verticalStackLayout14;
		array125[5] = collectionView;
		array125[6] = grid32;
		array125[7] = tripsPage;
		object obj186;
		xamlServiceProvider149.Add(typeFromHandle127, obj186 = new SimpleValueTargetProvider(array125, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider149.Add(typeof(IReferenceProvider), obj186);
		xamlServiceProvider149.Add(typeof(IRootObjectProvider), obj186);
		xamlServiceProvider149.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(686, 66)));
		object dark25 = staticResourceExtension253.ProvideValue(xamlServiceProvider149);
		appThemeBindingExtension25.Dark = dark25;
		staticResourceExtension124.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension254 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider150 = new XamlServiceProvider();
		Type? typeFromHandle128 = typeof(IProvideValueTarget);
		object[] array126 = new object[0 + 8];
		array126[0] = appThemeBindingExtension25;
		array126[1] = chartAxisTickStyle4;
		array126[2] = numericalAxis2;
		array126[3] = sfCartesianChart;
		array126[4] = verticalStackLayout14;
		array126[5] = collectionView;
		array126[6] = grid32;
		array126[7] = tripsPage;
		object obj187;
		xamlServiceProvider150.Add(typeFromHandle128, obj187 = new SimpleValueTargetProvider(array126, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider150.Add(typeof(IReferenceProvider), obj187);
		xamlServiceProvider150.Add(typeof(IRootObjectProvider), obj187);
		xamlServiceProvider150.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(686, 66)));
		object light25 = staticResourceExtension254.ProvideValue(xamlServiceProvider150);
		appThemeBindingExtension25.Light = light25;
		XamlServiceProvider xamlServiceProvider151 = new XamlServiceProvider();
		xamlServiceProvider151.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle4, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider151.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(686, 66)));
		BindingBase binding43 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension25).ProvideValue((IServiceProvider)xamlServiceProvider151);
		chartAxisTickStyle4.SetBinding(ChartAxisTickStyle.StrokeProperty, binding43);
		chartAxisTickStyle4.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(ChartAxis.MajorTickStyleProperty, chartAxisTickStyle4);
		staticResourceExtension125.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension255 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider152 = new XamlServiceProvider();
		Type? typeFromHandle129 = typeof(IProvideValueTarget);
		object[] array127 = new object[0 + 8];
		array127[0] = appThemeBindingExtension26;
		array127[1] = chartAxisTickStyle5;
		array127[2] = numericalAxis2;
		array127[3] = sfCartesianChart;
		array127[4] = verticalStackLayout14;
		array127[5] = collectionView;
		array127[6] = grid32;
		array127[7] = tripsPage;
		object obj188;
		xamlServiceProvider152.Add(typeFromHandle129, obj188 = new SimpleValueTargetProvider(array127, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider152.Add(typeof(IReferenceProvider), obj188);
		xamlServiceProvider152.Add(typeof(IRootObjectProvider), obj188);
		xamlServiceProvider152.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(689, 66)));
		object dark26 = staticResourceExtension255.ProvideValue(xamlServiceProvider152);
		appThemeBindingExtension26.Dark = dark26;
		staticResourceExtension126.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension256 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider153 = new XamlServiceProvider();
		Type? typeFromHandle130 = typeof(IProvideValueTarget);
		object[] array128 = new object[0 + 8];
		array128[0] = appThemeBindingExtension26;
		array128[1] = chartAxisTickStyle5;
		array128[2] = numericalAxis2;
		array128[3] = sfCartesianChart;
		array128[4] = verticalStackLayout14;
		array128[5] = collectionView;
		array128[6] = grid32;
		array128[7] = tripsPage;
		object obj189;
		xamlServiceProvider153.Add(typeFromHandle130, obj189 = new SimpleValueTargetProvider(array128, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider153.Add(typeof(IReferenceProvider), obj189);
		xamlServiceProvider153.Add(typeof(IRootObjectProvider), obj189);
		xamlServiceProvider153.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(689, 66)));
		object light26 = staticResourceExtension256.ProvideValue(xamlServiceProvider153);
		appThemeBindingExtension26.Light = light26;
		XamlServiceProvider xamlServiceProvider154 = new XamlServiceProvider();
		xamlServiceProvider154.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartAxisTickStyle5, ChartAxisTickStyle.StrokeProperty));
		xamlServiceProvider154.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(689, 66)));
		BindingBase binding44 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension26).ProvideValue((IServiceProvider)xamlServiceProvider154);
		chartAxisTickStyle5.SetBinding(ChartAxisTickStyle.StrokeProperty, binding44);
		chartAxisTickStyle5.SetValue(ChartAxisTickStyle.StrokeWidthProperty, 2.0);
		numericalAxis2.SetValue(RangeAxisBase.MinorTickStyleProperty, chartAxisTickStyle5);
		staticResourceExtension127.Key = "DarkChartGridLine";
		StaticResourceExtension staticResourceExtension257 = new StaticResourceExtension
		{
			Key = "DarkChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider155 = new XamlServiceProvider();
		Type? typeFromHandle131 = typeof(IProvideValueTarget);
		object[] array129 = new object[0 + 8];
		array129[0] = appThemeBindingExtension27;
		array129[1] = chartLineStyle8;
		array129[2] = numericalAxis2;
		array129[3] = sfCartesianChart;
		array129[4] = verticalStackLayout14;
		array129[5] = collectionView;
		array129[6] = grid32;
		array129[7] = tripsPage;
		object obj190;
		xamlServiceProvider155.Add(typeFromHandle131, obj190 = new SimpleValueTargetProvider(array129, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider155.Add(typeof(IReferenceProvider), obj190);
		xamlServiceProvider155.Add(typeof(IRootObjectProvider), obj190);
		xamlServiceProvider155.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(692, 62)));
		object dark27 = staticResourceExtension257.ProvideValue(xamlServiceProvider155);
		appThemeBindingExtension27.Dark = dark27;
		staticResourceExtension128.Key = "LightChartGridLine";
		StaticResourceExtension staticResourceExtension258 = new StaticResourceExtension
		{
			Key = "LightChartGridLine"
		};
		XamlServiceProvider xamlServiceProvider156 = new XamlServiceProvider();
		Type? typeFromHandle132 = typeof(IProvideValueTarget);
		object[] array130 = new object[0 + 8];
		array130[0] = appThemeBindingExtension27;
		array130[1] = chartLineStyle8;
		array130[2] = numericalAxis2;
		array130[3] = sfCartesianChart;
		array130[4] = verticalStackLayout14;
		array130[5] = collectionView;
		array130[6] = grid32;
		array130[7] = tripsPage;
		object obj191;
		xamlServiceProvider156.Add(typeFromHandle132, obj191 = new SimpleValueTargetProvider(array130, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[10] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider156.Add(typeof(IReferenceProvider), obj191);
		xamlServiceProvider156.Add(typeof(IRootObjectProvider), obj191);
		xamlServiceProvider156.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(692, 62)));
		object light27 = staticResourceExtension258.ProvideValue(xamlServiceProvider156);
		appThemeBindingExtension27.Light = light27;
		XamlServiceProvider xamlServiceProvider157 = new XamlServiceProvider();
		xamlServiceProvider157.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle8, ChartLineStyle.StrokeProperty));
		xamlServiceProvider157.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(692, 62)));
		BindingBase binding45 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension27).ProvideValue((IServiceProvider)xamlServiceProvider157);
		chartLineStyle8.SetBinding(ChartLineStyle.StrokeProperty, binding45);
		chartLineStyle8.SetValue(ChartLineStyle.StrokeWidthProperty, 3.0);
		numericalAxis2.SetValue(ChartAxis.AxisLineStyleProperty, chartLineStyle8);
		sfCartesianChart.YAxes.Add(numericalAxis2);
		chartLegend.LegendItemCreated += tripsPage.ChartLegend_LegendItemCreated;
		chartLegend.SetValue(ChartLegend.PlacementProperty, LegendPlacement.Bottom);
		chartLegend.SetValue(ChartLegend.ToggleSeriesVisibilityProperty, true);
		sfCartesianChart.SetValue(ChartBase.LegendProperty, chartLegend);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ActivationModeProperty, ChartTrackballActivationMode.TouchMove);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.DisplayModeProperty, LabelDisplayMode.FloatAllPoints);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLabelProperty, true);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowLineProperty, true);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.ShowMarkersProperty, true);
		staticResourceExtension129.Key = "DarkChartLineSecondary";
		StaticResourceExtension staticResourceExtension259 = new StaticResourceExtension
		{
			Key = "DarkChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider158 = new XamlServiceProvider();
		Type? typeFromHandle133 = typeof(IProvideValueTarget);
		object[] array131 = new object[0 + 8];
		array131[0] = appThemeBindingExtension28;
		array131[1] = chartLineStyle9;
		array131[2] = chartTrackballBehavior;
		array131[3] = sfCartesianChart;
		array131[4] = verticalStackLayout14;
		array131[5] = collectionView;
		array131[6] = grid32;
		array131[7] = tripsPage;
		object obj192;
		xamlServiceProvider158.Add(typeFromHandle133, obj192 = new SimpleValueTargetProvider(array131, typeof(AppThemeBindingExtension).GetRuntimeProperty("Dark"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider158.Add(typeof(IReferenceProvider), obj192);
		xamlServiceProvider158.Add(typeof(IRootObjectProvider), obj192);
		xamlServiceProvider158.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(710, 62)));
		object dark28 = staticResourceExtension259.ProvideValue(xamlServiceProvider158);
		appThemeBindingExtension28.Dark = dark28;
		staticResourceExtension130.Key = "LightChartLineSecondary";
		StaticResourceExtension staticResourceExtension260 = new StaticResourceExtension
		{
			Key = "LightChartLineSecondary"
		};
		XamlServiceProvider xamlServiceProvider159 = new XamlServiceProvider();
		Type? typeFromHandle134 = typeof(IProvideValueTarget);
		object[] array132 = new object[0 + 8];
		array132[0] = appThemeBindingExtension28;
		array132[1] = chartLineStyle9;
		array132[2] = chartTrackballBehavior;
		array132[3] = sfCartesianChart;
		array132[4] = verticalStackLayout14;
		array132[5] = collectionView;
		array132[6] = grid32;
		array132[7] = tripsPage;
		object obj193;
		xamlServiceProvider159.Add(typeFromHandle134, obj193 = new SimpleValueTargetProvider(array132, typeof(AppThemeBindingExtension).GetRuntimeProperty("Light"), new NameScope[9] { nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope, nameScope }, tripsPage));
		xamlServiceProvider159.Add(typeof(IReferenceProvider), obj193);
		xamlServiceProvider159.Add(typeof(IRootObjectProvider), obj193);
		xamlServiceProvider159.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(710, 62)));
		object light28 = staticResourceExtension260.ProvideValue(xamlServiceProvider159);
		appThemeBindingExtension28.Light = light28;
		XamlServiceProvider xamlServiceProvider160 = new XamlServiceProvider();
		xamlServiceProvider160.Add(typeof(IProvideValueTarget), new ValueTargetProvider(chartLineStyle9, ChartLineStyle.StrokeProperty));
		xamlServiceProvider160.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(710, 62)));
		BindingBase binding46 = ((IMarkupExtension<BindingBase>)appThemeBindingExtension28).ProvideValue((IServiceProvider)xamlServiceProvider160);
		chartLineStyle9.SetBinding(ChartLineStyle.StrokeProperty, binding46);
		chartTrackballBehavior.SetValue(ChartTrackballBehavior.LineStyleProperty, chartLineStyle9);
		sfCartesianChart.SetValue(SfCartesianChart.TrackballBehaviorProperty, chartTrackballBehavior);
		verticalStackLayout14.Children.Add(sfCartesianChart);
		collectionView.SetValue(StructuredItemsView.HeaderProperty, verticalStackLayout14);
		NameScope _scope927 = nameScope;
		NameScope _scope928 = nameScope;
		NameScope _scope929 = nameScope;
		NameScope _scope930 = nameScope;
		NameScope _scope931 = nameScope;
		NameScope _scope932 = nameScope;
		NameScope _scope933 = nameScope;
		NameScope _scope934 = nameScope;
		NameScope _scope935 = nameScope;
		NameScope _scope936 = nameScope;
		NameScope _scope937 = nameScope;
		NameScope _scope938 = nameScope;
		NameScope _scope939 = nameScope;
		NameScope _scope940 = nameScope;
		NameScope _scope941 = nameScope;
		NameScope _scope942 = nameScope;
		NameScope _scope943 = nameScope;
		NameScope _scope944 = nameScope;
		NameScope _scope945 = nameScope;
		NameScope _scope946 = nameScope;
		NameScope _scope947 = nameScope;
		NameScope _scope948 = nameScope;
		NameScope _scope949 = nameScope;
		NameScope _scope950 = nameScope;
		NameScope _scope951 = nameScope;
		NameScope _scope952 = nameScope;
		NameScope _scope953 = nameScope;
		NameScope _scope954 = nameScope;
		NameScope _scope955 = nameScope;
		NameScope _scope956 = nameScope;
		NameScope _scope957 = nameScope;
		NameScope _scope958 = nameScope;
		NameScope _scope959 = nameScope;
		NameScope _scope960 = nameScope;
		NameScope _scope961 = nameScope;
		NameScope _scope962 = nameScope;
		NameScope _scope963 = nameScope;
		NameScope _scope964 = nameScope;
		NameScope _scope965 = nameScope;
		NameScope _scope966 = nameScope;
		NameScope _scope967 = nameScope;
		NameScope _scope968 = nameScope;
		NameScope _scope969 = nameScope;
		NameScope _scope970 = nameScope;
		NameScope _scope971 = nameScope;
		NameScope _scope972 = nameScope;
		NameScope _scope973 = nameScope;
		NameScope _scope974 = nameScope;
		NameScope _scope975 = nameScope;
		NameScope _scope976 = nameScope;
		NameScope _scope977 = nameScope;
		NameScope _scope978 = nameScope;
		NameScope _scope979 = nameScope;
		NameScope _scope980 = nameScope;
		NameScope _scope981 = nameScope;
		NameScope _scope982 = nameScope;
		NameScope _scope983 = nameScope;
		NameScope _scope984 = nameScope;
		NameScope _scope985 = nameScope;
		NameScope _scope986 = nameScope;
		NameScope _scope987 = nameScope;
		NameScope _scope988 = nameScope;
		NameScope _scope989 = nameScope;
		NameScope _scope990 = nameScope;
		NameScope _scope991 = nameScope;
		NameScope _scope992 = nameScope;
		NameScope _scope993 = nameScope2;
		NameScope _scope994 = nameScope2;
		NameScope _scope995 = nameScope2;
		NameScope _scope996 = nameScope3;
		NameScope _scope997 = nameScope3;
		NameScope _scope998 = nameScope3;
		NameScope _scope999 = nameScope4;
		NameScope _scope1000 = nameScope4;
		NameScope _scope1001 = nameScope4;
		NameScope _scope1002 = nameScope4;
		NameScope _scope1003 = nameScope4;
		NameScope _scope1004 = nameScope4;
		NameScope _scope1005 = nameScope4;
		NameScope _scope1006 = nameScope;
		NameScope _scope1007 = nameScope;
		NameScope _scope1008 = nameScope;
		NameScope _scope1009 = nameScope5;
		NameScope _scope1010 = nameScope5;
		NameScope _scope1011 = nameScope5;
		NameScope _scope1012 = nameScope5;
		NameScope _scope1013 = nameScope6;
		NameScope _scope1014 = nameScope6;
		NameScope _scope1015 = nameScope6;
		NameScope _scope1016 = nameScope7;
		NameScope _scope1017 = nameScope7;
		NameScope _scope1018 = nameScope7;
		NameScope _scope1019 = nameScope8;
		NameScope _scope1020 = nameScope8;
		NameScope _scope1021 = nameScope8;
		NameScope _scope1022 = nameScope8;
		NameScope _scope1023 = nameScope8;
		NameScope _scope1024 = nameScope8;
		NameScope _scope1025 = nameScope8;
		NameScope _scope1026 = nameScope9;
		NameScope _scope1027 = nameScope9;
		NameScope _scope1028 = nameScope9;
		NameScope _scope1029 = nameScope9;
		NameScope _scope1030 = nameScope9;
		NameScope _scope1031 = nameScope9;
		NameScope _scope1032 = nameScope9;
		NameScope _scope1033 = nameScope10;
		NameScope _scope1034 = nameScope10;
		NameScope _scope1035 = nameScope10;
		NameScope _scope1036 = nameScope10;
		NameScope _scope1037 = nameScope10;
		NameScope _scope1038 = nameScope10;
		NameScope _scope1039 = nameScope10;
		NameScope _scope1040 = nameScope10;
		NameScope _scope1041 = nameScope10;
		NameScope _scope1042 = nameScope10;
		NameScope _scope1043 = nameScope10;
		NameScope _scope1044 = nameScope11;
		NameScope _scope1045 = nameScope11;
		NameScope _scope1046 = nameScope11;
		NameScope _scope1047 = nameScope12;
		NameScope _scope1048 = nameScope12;
		NameScope _scope1049 = nameScope12;
		NameScope _scope1050 = nameScope;
		NameScope _scope1051 = nameScope;
		NameScope _scope1052 = nameScope;
		NameScope _scope1053 = nameScope13;
		NameScope _scope1054 = nameScope13;
		NameScope _scope1055 = nameScope13;
		NameScope _scope1056 = nameScope13;
		NameScope _scope1057 = nameScope14;
		NameScope _scope1058 = nameScope14;
		NameScope _scope1059 = nameScope14;
		NameScope _scope1060 = nameScope14;
		NameScope _scope1061 = nameScope14;
		NameScope _scope1062 = nameScope14;
		NameScope _scope1063 = nameScope14;
		NameScope _scope1064 = nameScope15;
		NameScope _scope1065 = nameScope15;
		NameScope _scope1066 = nameScope15;
		NameScope _scope1067 = nameScope;
		NameScope _scope1068 = nameScope;
		NameScope _scope1069 = nameScope;
		NameScope _scope1070 = nameScope16;
		NameScope _scope1071 = nameScope16;
		NameScope _scope1072 = nameScope16;
		NameScope _scope1073 = nameScope16;
		NameScope _scope1074 = nameScope17;
		NameScope _scope1075 = nameScope17;
		NameScope _scope1076 = nameScope17;
		NameScope _scope1077 = nameScope18;
		NameScope _scope1078 = nameScope18;
		NameScope _scope1079 = nameScope18;
		NameScope _scope1080 = nameScope18;
		NameScope _scope1081 = nameScope18;
		NameScope _scope1082 = nameScope18;
		NameScope _scope1083 = nameScope18;
		NameScope _scope1084 = nameScope;
		NameScope _scope1085 = nameScope;
		NameScope _scope1086 = nameScope;
		NameScope _scope1087 = nameScope19;
		NameScope _scope1088 = nameScope19;
		NameScope _scope1089 = nameScope19;
		NameScope _scope1090 = nameScope19;
		NameScope _scope1091 = nameScope20;
		NameScope _scope1092 = nameScope20;
		NameScope _scope1093 = nameScope20;
		NameScope _scope1094 = nameScope20;
		NameScope _scope1095 = nameScope20;
		NameScope _scope1096 = nameScope20;
		NameScope _scope1097 = nameScope20;
		NameScope _scope1098 = nameScope;
		NameScope _scope1099 = nameScope;
		NameScope _scope1100 = nameScope;
		NameScope _scope1101 = nameScope21;
		NameScope _scope1102 = nameScope21;
		NameScope _scope1103 = nameScope21;
		NameScope _scope1104 = nameScope21;
		NameScope _scope1105 = nameScope22;
		NameScope _scope1106 = nameScope22;
		NameScope _scope1107 = nameScope22;
		NameScope _scope1108 = nameScope23;
		NameScope _scope1109 = nameScope23;
		NameScope _scope1110 = nameScope23;
		NameScope _scope1111 = nameScope24;
		NameScope _scope1112 = nameScope24;
		NameScope _scope1113 = nameScope24;
		NameScope _scope1114 = nameScope24;
		NameScope _scope1115 = nameScope24;
		NameScope _scope1116 = nameScope24;
		NameScope _scope1117 = nameScope24;
		NameScope _scope1118 = nameScope;
		NameScope _scope1119 = nameScope;
		NameScope _scope1120 = nameScope25;
		NameScope _scope1121 = nameScope25;
		NameScope _scope1122 = nameScope;
		NameScope _scope1123 = nameScope26;
		NameScope _scope1124 = nameScope26;
		NameScope _scope1125 = nameScope26;
		NameScope _scope1126 = nameScope26;
		NameScope _scope1127 = nameScope26;
		NameScope _scope1128 = nameScope26;
		NameScope _scope1129 = nameScope26;
		NameScope _scope1130 = nameScope;
		NameScope _scope1131 = nameScope;
		NameScope _scope1132 = nameScope27;
		NameScope _scope1133 = nameScope27;
		NameScope _scope1134 = nameScope;
		NameScope _scope1135 = nameScope28;
		NameScope _scope1136 = nameScope28;
		NameScope _scope1137 = nameScope28;
		NameScope _scope1138 = nameScope28;
		NameScope _scope1139 = nameScope28;
		NameScope _scope1140 = nameScope28;
		NameScope _scope1141 = nameScope28;
		NameScope _scope1142 = nameScope;
		NameScope _scope1143 = nameScope;
		NameScope _scope1144 = nameScope;
		NameScope _scope1145 = nameScope;
		NameScope _scope1146 = nameScope;
		NameScope _scope1147 = nameScope;
		NameScope _scope1148 = nameScope;
		NameScope _scope1149 = nameScope;
		NameScope _scope1150 = nameScope;
		NameScope _scope1151 = nameScope;
		NameScope _scope1152 = nameScope;
		NameScope _scope1153 = nameScope;
		NameScope _scope1154 = nameScope;
		NameScope _scope1155 = nameScope;
		NameScope _scope1156 = nameScope;
		NameScope _scope1157 = nameScope;
		NameScope _scope1158 = nameScope;
		NameScope _scope1159 = nameScope;
		NameScope _scope1160 = nameScope;
		NameScope _scope1161 = nameScope;
		NameScope _scope1162 = nameScope;
		NameScope _scope1163 = nameScope;
		NameScope _scope1164 = nameScope;
		NameScope _scope1165 = nameScope;
		NameScope _scope1166 = nameScope;
		NameScope _scope1167 = nameScope;
		NameScope _scope1168 = nameScope;
		NameScope _scope1169 = nameScope;
		NameScope _scope1170 = nameScope;
		NameScope _scope1171 = nameScope;
		NameScope _scope1172 = nameScope;
		NameScope _scope1173 = nameScope;
		NameScope _scope1174 = nameScope;
		NameScope _scope1175 = nameScope;
		NameScope _scope1176 = nameScope;
		NameScope _scope1177 = nameScope;
		NameScope _scope1178 = nameScope;
		NameScope _scope1179 = nameScope;
		NameScope _scope1180 = nameScope;
		NameScope _scope1181 = nameScope;
		NameScope _scope1182 = nameScope;
		NameScope _scope1183 = nameScope;
		NameScope _scope1184 = nameScope;
		NameScope _scope1185 = nameScope;
		NameScope _scope1186 = nameScope;
		NameScope _scope1187 = nameScope;
		NameScope _scope1188 = nameScope;
		NameScope _scope1189 = nameScope;
		NameScope _scope1190 = nameScope;
		NameScope _scope1191 = nameScope;
		NameScope _scope1192 = nameScope;
		NameScope _scope1193 = nameScope;
		NameScope _scope1194 = nameScope;
		NameScope _scope1195 = nameScope;
		NameScope _scope1196 = nameScope;
		NameScope _scope1197 = nameScope;
		NameScope _scope1198 = nameScope;
		NameScope _scope1199 = nameScope;
		NameScope _scope1200 = nameScope;
		NameScope _scope1201 = nameScope;
		NameScope _scope1202 = nameScope;
		NameScope _scope1203 = nameScope;
		NameScope _scope1204 = nameScope;
		NameScope _scope1205 = nameScope;
		NameScope _scope1206 = nameScope;
		NameScope _scope1207 = nameScope;
		NameScope _scope1208 = nameScope;
		NameScope _scope1209 = nameScope;
		NameScope _scope1210 = nameScope;
		NameScope _scope1211 = nameScope;
		NameScope _scope1212 = nameScope;
		NameScope _scope1213 = nameScope;
		NameScope _scope1214 = nameScope;
		NameScope _scope1215 = nameScope;
		NameScope _scope1216 = nameScope;
		NameScope _scope1217 = nameScope;
		NameScope _scope1218 = nameScope;
		NameScope _scope1219 = nameScope;
		NameScope _scope1220 = nameScope;
		NameScope _scope1221 = nameScope;
		NameScope _scope1222 = nameScope;
		NameScope _scope1223 = nameScope;
		NameScope _scope1224 = nameScope;
		NameScope _scope1225 = nameScope;
		NameScope _scope1226 = nameScope;
		NameScope _scope1227 = nameScope;
		NameScope _scope1228 = nameScope;
		NameScope _scope1229 = nameScope;
		NameScope _scope1230 = nameScope;
		NameScope _scope1231 = nameScope;
		NameScope _scope1232 = nameScope;
		NameScope _scope1233 = nameScope;
		NameScope _scope1234 = nameScope;
		NameScope _scope1235 = nameScope;
		NameScope _scope1236 = nameScope;
		NameScope _scope1237 = nameScope;
		NameScope _scope1238 = nameScope;
		NameScope _scope1239 = nameScope;
		NameScope _scope1240 = nameScope;
		NameScope _scope1241 = nameScope;
		NameScope _scope1242 = nameScope;
		NameScope _scope1243 = nameScope;
		NameScope _scope1244 = nameScope;
		NameScope _scope1245 = nameScope;
		NameScope _scope1246 = nameScope;
		NameScope _scope1247 = nameScope;
		NameScope _scope1248 = nameScope;
		NameScope _scope1249 = nameScope;
		NameScope _scope1250 = nameScope;
		NameScope _scope1251 = nameScope;
		NameScope _scope1252 = nameScope;
		NameScope _scope1253 = nameScope;
		NameScope _scope1254 = nameScope;
		NameScope _scope1255 = nameScope;
		NameScope _scope1256 = nameScope;
		NameScope _scope1257 = nameScope;
		NameScope _scope1258 = nameScope;
		NameScope _scope1259 = nameScope;
		NameScope _scope1260 = nameScope;
		NameScope _scope1261 = nameScope;
		NameScope _scope1262 = nameScope;
		NameScope _scope1263 = nameScope;
		NameScope _scope1264 = nameScope;
		NameScope _scope1265 = nameScope;
		NameScope _scope1266 = nameScope;
		NameScope _scope1267 = nameScope;
		NameScope _scope1268 = nameScope;
		NameScope _scope1269 = nameScope;
		NameScope _scope1270 = nameScope;
		NameScope _scope1271 = nameScope;
		NameScope _scope1272 = nameScope;
		NameScope _scope1273 = nameScope;
		NameScope _scope1274 = nameScope;
		NameScope _scope1275 = nameScope;
		NameScope _scope1276 = nameScope;
		NameScope _scope1277 = nameScope;
		NameScope _scope1278 = nameScope;
		NameScope _scope1279 = nameScope;
		NameScope _scope1280 = nameScope;
		NameScope _scope1281 = nameScope;
		NameScope _scope1282 = nameScope;
		NameScope _scope1283 = nameScope;
		NameScope _scope1284 = nameScope;
		NameScope _scope1285 = nameScope;
		NameScope _scope1286 = nameScope;
		NameScope _scope1287 = nameScope;
		NameScope _scope1288 = nameScope;
		NameScope _scope1289 = nameScope;
		NameScope _scope1290 = nameScope;
		NameScope _scope1291 = nameScope;
		NameScope _scope1292 = nameScope;
		NameScope _scope1293 = nameScope;
		NameScope _scope1294 = nameScope;
		NameScope _scope1295 = nameScope;
		NameScope _scope1296 = nameScope;
		NameScope _scope1297 = nameScope;
		NameScope _scope1298 = nameScope;
		NameScope _scope1299 = nameScope;
		NameScope _scope1300 = nameScope;
		NameScope _scope1301 = nameScope;
		NameScope _scope1302 = nameScope;
		NameScope _scope1303 = nameScope;
		NameScope _scope1304 = nameScope;
		NameScope _scope1305 = nameScope;
		NameScope _scope1306 = nameScope;
		NameScope _scope1307 = nameScope;
		NameScope _scope1308 = nameScope;
		NameScope _scope1309 = nameScope;
		NameScope _scope1310 = nameScope;
		NameScope _scope1311 = nameScope;
		NameScope _scope1312 = nameScope;
		NameScope _scope1313 = nameScope;
		NameScope _scope1314 = nameScope;
		NameScope _scope1315 = nameScope;
		NameScope _scope1316 = nameScope;
		NameScope _scope1317 = nameScope;
		NameScope _scope1318 = nameScope;
		NameScope _scope1319 = nameScope;
		NameScope _scope1320 = nameScope;
		NameScope _scope1321 = nameScope;
		NameScope _scope1322 = nameScope;
		NameScope _scope1323 = nameScope;
		NameScope _scope1324 = nameScope;
		NameScope _scope1325 = nameScope;
		NameScope _scope1326 = nameScope;
		NameScope _scope1327 = nameScope;
		NameScope _scope1328 = nameScope;
		NameScope _scope1329 = nameScope;
		NameScope _scope1330 = nameScope;
		NameScope _scope1331 = nameScope;
		NameScope _scope1332 = nameScope;
		NameScope _scope1333 = nameScope;
		NameScope _scope1334 = nameScope;
		NameScope _scope1335 = nameScope;
		NameScope _scope1336 = nameScope;
		NameScope _scope1337 = nameScope;
		NameScope _scope1338 = nameScope;
		NameScope _scope1339 = nameScope;
		NameScope _scope1340 = nameScope;
		NameScope _scope1341 = nameScope;
		NameScope _scope1342 = nameScope;
		NameScope _scope1343 = nameScope;
		NameScope _scope1344 = nameScope;
		NameScope _scope1345 = nameScope;
		NameScope _scope1346 = nameScope;
		NameScope _scope1347 = nameScope;
		NameScope _scope1348 = nameScope;
		NameScope _scope1349 = nameScope;
		NameScope _scope1350 = nameScope;
		NameScope _scope1351 = nameScope;
		NameScope _scope1352 = nameScope;
		NameScope _scope1353 = nameScope;
		NameScope _scope1354 = nameScope;
		NameScope _scope1355 = nameScope;
		NameScope _scope1356 = nameScope;
		NameScope _scope1357 = nameScope;
		NameScope _scope1358 = nameScope;
		NameScope _scope1359 = nameScope;
		NameScope _scope1360 = nameScope;
		NameScope _scope1361 = nameScope;
		NameScope _scope1362 = nameScope;
		NameScope _scope1363 = nameScope;
		NameScope _scope1364 = nameScope;
		NameScope _scope1365 = nameScope;
		NameScope _scope1366 = nameScope;
		NameScope _scope1367 = nameScope;
		NameScope _scope1368 = nameScope;
		NameScope _scope1369 = nameScope;
		NameScope _scope1370 = nameScope;
		NameScope _scope1371 = nameScope;
		NameScope _scope1372 = nameScope;
		NameScope _scope1373 = nameScope;
		NameScope _scope1374 = nameScope;
		NameScope _scope1375 = nameScope;
		NameScope _scope1376 = nameScope;
		NameScope _scope1377 = nameScope;
		NameScope _scope1378 = nameScope;
		NameScope _scope1379 = nameScope;
		NameScope _scope1380 = nameScope;
		NameScope _scope1381 = nameScope;
		NameScope _scope1382 = nameScope;
		NameScope _scope1383 = nameScope;
		NameScope _scope1384 = nameScope;
		NameScope _scope1385 = nameScope;
		NameScope _scope1386 = nameScope;
		NameScope _scope1387 = nameScope;
		NameScope _scope1388 = nameScope;
		NameScope _scope1389 = nameScope;
		NameScope _scope1390 = nameScope;
		NameScope _scope1391 = nameScope;
		NameScope _scope1392 = nameScope;
		NameScope _scope1393 = nameScope;
		NameScope _scope1394 = nameScope;
		NameScope _scope1395 = nameScope;
		NameScope _scope1396 = nameScope;
		NameScope _scope1397 = nameScope;
		NameScope _scope1398 = nameScope;
		NameScope _scope1399 = nameScope;
		NameScope _scope1400 = nameScope;
		NameScope _scope1401 = nameScope;
		NameScope _scope1402 = nameScope;
		NameScope _scope1403 = nameScope;
		NameScope _scope1404 = nameScope;
		NameScope _scope1405 = nameScope;
		NameScope _scope1406 = nameScope;
		NameScope _scope1407 = nameScope;
		NameScope _scope1408 = nameScope;
		NameScope _scope1409 = nameScope;
		NameScope _scope1410 = nameScope;
		NameScope _scope1411 = nameScope;
		NameScope _scope1412 = nameScope;
		NameScope _scope1413 = nameScope;
		NameScope _scope1414 = nameScope;
		NameScope _scope1415 = nameScope;
		NameScope _scope1416 = nameScope;
		NameScope _scope1417 = nameScope;
		NameScope _scope1418 = nameScope;
		NameScope _scope1419 = nameScope;
		NameScope _scope1420 = nameScope;
		NameScope _scope1421 = nameScope;
		NameScope _scope1422 = nameScope;
		NameScope _scope1423 = nameScope;
		NameScope _scope1424 = nameScope;
		NameScope _scope1425 = nameScope;
		NameScope _scope1426 = nameScope;
		NameScope _scope1427 = nameScope;
		NameScope _scope1428 = nameScope;
		NameScope _scope1429 = nameScope;
		NameScope _scope1430 = nameScope;
		NameScope _scope1431 = nameScope;
		NameScope _scope1432 = nameScope;
		NameScope _scope1433 = nameScope;
		NameScope _scope1434 = nameScope;
		NameScope _scope1435 = nameScope;
		NameScope _scope1436 = nameScope;
		NameScope _scope1437 = nameScope;
		NameScope _scope1438 = nameScope;
		NameScope _scope1439 = nameScope;
		NameScope _scope1440 = nameScope;
		NameScope _scope1441 = nameScope;
		NameScope _scope1442 = nameScope;
		NameScope _scope1443 = nameScope;
		NameScope _scope1444 = nameScope;
		NameScope _scope1445 = nameScope;
		NameScope _scope1446 = nameScope;
		NameScope _scope1447 = nameScope;
		NameScope _scope1448 = nameScope;
		NameScope _scope1449 = nameScope;
		NameScope _scope1450 = nameScope;
		NameScope _scope1451 = nameScope;
		NameScope _scope1452 = nameScope;
		NameScope _scope1453 = nameScope;
		NameScope _scope1454 = nameScope;
		NameScope _scope1455 = nameScope;
		NameScope _scope1456 = nameScope;
		NameScope _scope1457 = nameScope;
		NameScope _scope1458 = nameScope;
		NameScope _scope1459 = nameScope;
		NameScope _scope1460 = nameScope;
		NameScope _scope1461 = nameScope;
		NameScope _scope1462 = nameScope;
		NameScope _scope1463 = nameScope;
		NameScope _scope1464 = nameScope;
		NameScope _scope1465 = nameScope;
		NameScope _scope1466 = nameScope;
		NameScope _scope1467 = nameScope;
		NameScope _scope1468 = nameScope;
		NameScope _scope1469 = nameScope;
		NameScope _scope1470 = nameScope;
		NameScope _scope1471 = nameScope;
		NameScope _scope1472 = nameScope;
		NameScope _scope1473 = nameScope;
		NameScope _scope1474 = nameScope;
		NameScope _scope1475 = nameScope;
		NameScope _scope1476 = nameScope;
		NameScope _scope1477 = nameScope;
		NameScope _scope1478 = nameScope;
		NameScope _scope1479 = nameScope;
		NameScope _scope1480 = nameScope;
		NameScope _scope1481 = nameScope;
		NameScope _scope1482 = nameScope;
		NameScope _scope1483 = nameScope;
		NameScope _scope1484 = nameScope;
		NameScope _scope1485 = nameScope;
		NameScope _scope1486 = nameScope;
		NameScope _scope1487 = nameScope;
		NameScope _scope1488 = nameScope;
		NameScope _scope1489 = nameScope;
		NameScope _scope1490 = nameScope;
		NameScope _scope1491 = nameScope;
		NameScope _scope1492 = nameScope;
		NameScope _scope1493 = nameScope;
		NameScope _scope1494 = nameScope;
		NameScope _scope1495 = nameScope;
		NameScope _scope1496 = nameScope;
		NameScope _scope1497 = nameScope;
		NameScope _scope1498 = nameScope;
		NameScope _scope1499 = nameScope;
		NameScope _scope1500 = nameScope;
		NameScope _scope1501 = nameScope;
		NameScope _scope1502 = nameScope;
		NameScope _scope1503 = nameScope;
		NameScope _scope1504 = nameScope;
		NameScope _scope1505 = nameScope;
		NameScope _scope1506 = nameScope;
		NameScope _scope1507 = nameScope;
		NameScope _scope1508 = nameScope;
		NameScope _scope1509 = nameScope;
		NameScope _scope1510 = nameScope;
		NameScope _scope1511 = nameScope;
		NameScope _scope1512 = nameScope;
		NameScope _scope1513 = nameScope;
		NameScope _scope1514 = nameScope;
		NameScope _scope1515 = nameScope;
		NameScope _scope1516 = nameScope;
		NameScope _scope1517 = nameScope;
		NameScope _scope1518 = nameScope;
		NameScope _scope1519 = nameScope;
		NameScope _scope1520 = nameScope;
		NameScope _scope1521 = nameScope;
		NameScope _scope1522 = nameScope;
		NameScope _scope1523 = nameScope;
		NameScope _scope1524 = nameScope;
		NameScope _scope1525 = nameScope;
		NameScope _scope1526 = nameScope;
		NameScope _scope1527 = nameScope;
		NameScope _scope1528 = nameScope;
		NameScope _scope1529 = nameScope;
		NameScope _scope1530 = nameScope;
		NameScope _scope1531 = nameScope;
		NameScope _scope1532 = nameScope;
		NameScope _scope1533 = nameScope;
		NameScope _scope1534 = nameScope;
		NameScope _scope1535 = nameScope;
		NameScope _scope1536 = nameScope;
		NameScope _scope1537 = nameScope;
		NameScope _scope1538 = nameScope;
		NameScope _scope1539 = nameScope;
		NameScope _scope1540 = nameScope;
		NameScope _scope1541 = nameScope;
		NameScope _scope1542 = nameScope;
		NameScope _scope1543 = nameScope;
		NameScope _scope1544 = nameScope;
		NameScope _scope1545 = nameScope;
		NameScope _scope1546 = nameScope;
		NameScope _scope1547 = nameScope;
		NameScope _scope1548 = nameScope;
		NameScope _scope1549 = nameScope;
		NameScope _scope1550 = nameScope;
		NameScope _scope1551 = nameScope;
		NameScope _scope1552 = nameScope;
		NameScope _scope1553 = nameScope;
		NameScope _scope1554 = nameScope;
		NameScope _scope1555 = nameScope;
		NameScope _scope1556 = nameScope;
		NameScope _scope1557 = nameScope;
		NameScope _scope1558 = nameScope;
		NameScope _scope1559 = nameScope;
		NameScope _scope1560 = nameScope;
		NameScope _scope1561 = nameScope;
		NameScope _scope1562 = nameScope;
		NameScope _scope1563 = nameScope;
		NameScope _scope1564 = nameScope;
		NameScope _scope1565 = nameScope;
		NameScope _scope1566 = nameScope;
		NameScope _scope1567 = nameScope;
		NameScope _scope1568 = nameScope;
		NameScope _scope1569 = nameScope;
		NameScope _scope1570 = nameScope;
		NameScope _scope1571 = nameScope;
		NameScope _scope1572 = nameScope;
		NameScope _scope1573 = nameScope;
		NameScope _scope1574 = nameScope;
		NameScope _scope1575 = nameScope;
		NameScope _scope1576 = nameScope;
		NameScope _scope1577 = nameScope;
		NameScope _scope1578 = nameScope;
		NameScope _scope1579 = nameScope;
		NameScope _scope1580 = nameScope;
		NameScope _scope1581 = nameScope;
		NameScope _scope1582 = nameScope;
		NameScope _scope1583 = nameScope;
		NameScope _scope1584 = nameScope;
		NameScope _scope1585 = nameScope;
		NameScope _scope1586 = nameScope;
		NameScope _scope1587 = nameScope;
		NameScope _scope1588 = nameScope;
		NameScope _scope1589 = nameScope;
		NameScope _scope1590 = nameScope;
		NameScope _scope1591 = nameScope;
		NameScope _scope1592 = nameScope;
		NameScope _scope1593 = nameScope;
		NameScope _scope1594 = nameScope;
		NameScope _scope1595 = nameScope;
		NameScope _scope1596 = nameScope;
		NameScope _scope1597 = nameScope;
		NameScope _scope1598 = nameScope;
		NameScope _scope1599 = nameScope;
		NameScope _scope1600 = nameScope;
		NameScope _scope1601 = nameScope;
		NameScope _scope1602 = nameScope;
		NameScope _scope1603 = nameScope;
		NameScope _scope1604 = nameScope;
		NameScope _scope1605 = nameScope;
		NameScope _scope1606 = nameScope;
		NameScope _scope1607 = nameScope;
		NameScope _scope1608 = nameScope;
		NameScope _scope1609 = nameScope;
		NameScope _scope1610 = nameScope;
		NameScope _scope1611 = nameScope;
		NameScope _scope1612 = nameScope;
		NameScope _scope1613 = nameScope;
		NameScope _scope1614 = nameScope;
		NameScope _scope1615 = nameScope;
		NameScope _scope1616 = nameScope;
		NameScope _scope1617 = nameScope;
		NameScope _scope1618 = nameScope;
		NameScope _scope1619 = nameScope;
		NameScope _scope1620 = nameScope;
		NameScope _scope1621 = nameScope;
		NameScope _scope1622 = nameScope;
		NameScope _scope1623 = nameScope;
		NameScope _scope1624 = nameScope;
		NameScope _scope1625 = nameScope;
		NameScope _scope1626 = nameScope;
		NameScope _scope1627 = nameScope;
		NameScope _scope1628 = nameScope;
		NameScope _scope1629 = nameScope;
		NameScope _scope1630 = nameScope;
		NameScope _scope1631 = nameScope;
		NameScope _scope1632 = nameScope;
		NameScope _scope1633 = nameScope;
		NameScope _scope1634 = nameScope;
		NameScope _scope1635 = nameScope;
		NameScope _scope1636 = nameScope;
		NameScope _scope1637 = nameScope;
		NameScope _scope1638 = nameScope;
		NameScope _scope1639 = nameScope;
		NameScope _scope1640 = nameScope;
		NameScope _scope1641 = nameScope;
		NameScope _scope1642 = nameScope;
		NameScope _scope1643 = nameScope;
		NameScope _scope1644 = nameScope;
		NameScope _scope1645 = nameScope;
		NameScope _scope1646 = nameScope;
		NameScope _scope1647 = nameScope;
		NameScope _scope1648 = nameScope;
		NameScope _scope1649 = nameScope;
		NameScope _scope1650 = nameScope;
		NameScope _scope1651 = nameScope;
		NameScope _scope1652 = nameScope;
		NameScope _scope1653 = nameScope;
		NameScope _scope1654 = nameScope;
		NameScope _scope1655 = nameScope;
		NameScope _scope1656 = nameScope;
		NameScope _scope1657 = nameScope;
		NameScope _scope1658 = nameScope;
		NameScope _scope1659 = nameScope;
		NameScope _scope1660 = nameScope;
		NameScope _scope1661 = nameScope;
		NameScope _scope1662 = nameScope;
		NameScope _scope1663 = nameScope;
		NameScope _scope1664 = nameScope;
		NameScope _scope1665 = nameScope;
		NameScope _scope1666 = nameScope;
		NameScope _scope1667 = nameScope;
		NameScope _scope1668 = nameScope;
		NameScope _scope1669 = nameScope;
		NameScope _scope1670 = nameScope;
		NameScope _scope1671 = nameScope;
		NameScope _scope1672 = nameScope;
		NameScope _scope1673 = nameScope;
		NameScope _scope1674 = nameScope;
		NameScope _scope1675 = nameScope;
		NameScope _scope1676 = nameScope;
		NameScope _scope1677 = nameScope;
		NameScope _scope1678 = nameScope;
		NameScope _scope1679 = nameScope;
		NameScope _scope1680 = nameScope;
		NameScope _scope1681 = nameScope;
		NameScope _scope1682 = nameScope;
		NameScope _scope1683 = nameScope;
		NameScope _scope1684 = nameScope;
		NameScope _scope1685 = nameScope;
		NameScope _scope1686 = nameScope;
		NameScope _scope1687 = nameScope;
		NameScope _scope1688 = nameScope;
		NameScope _scope1689 = nameScope;
		NameScope _scope1690 = nameScope;
		NameScope _scope1691 = nameScope;
		NameScope _scope1692 = nameScope;
		NameScope _scope1693 = nameScope;
		NameScope _scope1694 = nameScope;
		NameScope _scope1695 = nameScope;
		NameScope _scope1696 = nameScope;
		NameScope _scope1697 = nameScope;
		NameScope _scope1698 = nameScope;
		NameScope _scope1699 = nameScope;
		NameScope _scope1700 = nameScope;
		NameScope _scope1701 = nameScope;
		NameScope _scope1702 = nameScope;
		NameScope _scope1703 = nameScope;
		NameScope _scope1704 = nameScope;
		NameScope _scope1705 = nameScope;
		NameScope _scope1706 = nameScope;
		NameScope _scope1707 = nameScope;
		NameScope _scope1708 = nameScope;
		NameScope _scope1709 = nameScope;
		NameScope _scope1710 = nameScope;
		NameScope _scope1711 = nameScope;
		NameScope _scope1712 = nameScope;
		NameScope _scope1713 = nameScope;
		NameScope _scope1714 = nameScope;
		NameScope _scope1715 = nameScope;
		NameScope _scope1716 = nameScope;
		NameScope _scope1717 = nameScope;
		NameScope _scope1718 = nameScope;
		NameScope _scope1719 = nameScope;
		NameScope _scope1720 = nameScope;
		NameScope _scope1721 = nameScope;
		NameScope _scope1722 = nameScope;
		NameScope _scope1723 = nameScope;
		NameScope _scope1724 = nameScope;
		NameScope _scope1725 = nameScope;
		NameScope _scope1726 = nameScope;
		NameScope _scope1727 = nameScope;
		NameScope _scope1728 = nameScope;
		NameScope _scope1729 = nameScope;
		NameScope _scope1730 = nameScope;
		NameScope _scope1731 = nameScope;
		NameScope _scope1732 = nameScope;
		NameScope _scope1733 = nameScope;
		NameScope _scope1734 = nameScope;
		NameScope _scope1735 = nameScope;
		NameScope _scope1736 = nameScope;
		NameScope _scope1737 = nameScope;
		NameScope _scope1738 = nameScope;
		NameScope _scope1739 = nameScope;
		NameScope _scope1740 = nameScope;
		NameScope _scope1741 = nameScope;
		NameScope _scope1742 = nameScope;
		NameScope _scope1743 = nameScope;
		NameScope _scope1744 = nameScope;
		NameScope _scope1745 = nameScope;
		NameScope _scope1746 = nameScope;
		NameScope _scope1747 = nameScope;
		NameScope _scope1748 = nameScope;
		NameScope _scope1749 = nameScope;
		NameScope _scope1750 = nameScope;
		NameScope _scope1751 = nameScope;
		NameScope _scope1752 = nameScope;
		NameScope _scope1753 = nameScope;
		NameScope _scope1754 = nameScope;
		NameScope _scope1755 = nameScope;
		NameScope _scope1756 = nameScope;
		NameScope _scope1757 = nameScope;
		NameScope _scope1758 = nameScope;
		NameScope _scope1759 = nameScope;
		NameScope _scope1760 = nameScope;
		NameScope _scope1761 = nameScope;
		NameScope _scope1762 = nameScope;
		NameScope _scope1763 = nameScope;
		NameScope _scope1764 = nameScope;
		NameScope _scope1765 = nameScope;
		NameScope _scope1766 = nameScope;
		NameScope _scope1767 = nameScope;
		NameScope _scope1768 = nameScope;
		NameScope _scope1769 = nameScope;
		NameScope _scope1770 = nameScope;
		NameScope _scope1771 = nameScope;
		NameScope _scope1772 = nameScope;
		NameScope _scope1773 = nameScope;
		NameScope _scope1774 = nameScope;
		NameScope _scope1775 = nameScope;
		NameScope _scope1776 = nameScope;
		NameScope _scope1777 = nameScope;
		NameScope _scope1778 = nameScope;
		NameScope _scope1779 = nameScope;
		NameScope _scope1780 = nameScope;
		NameScope _scope1781 = nameScope;
		NameScope _scope1782 = nameScope;
		NameScope _scope1783 = nameScope;
		NameScope _scope1784 = nameScope;
		NameScope _scope1785 = nameScope;
		NameScope _scope1786 = nameScope;
		NameScope _scope1787 = nameScope;
		NameScope _scope1788 = nameScope;
		NameScope _scope1789 = nameScope;
		NameScope _scope1790 = nameScope;
		NameScope _scope1791 = nameScope;
		NameScope _scope1792 = nameScope;
		NameScope _scope1793 = nameScope;
		NameScope _scope1794 = nameScope;
		NameScope _scope1795 = nameScope;
		NameScope _scope1796 = nameScope;
		NameScope _scope1797 = nameScope;
		NameScope _scope1798 = nameScope;
		NameScope _scope1799 = nameScope;
		NameScope _scope1800 = nameScope;
		NameScope _scope1801 = nameScope;
		NameScope _scope1802 = nameScope;
		NameScope _scope1803 = nameScope;
		NameScope _scope1804 = nameScope;
		NameScope _scope1805 = nameScope;
		NameScope _scope1806 = nameScope;
		NameScope _scope1807 = nameScope;
		NameScope _scope1808 = nameScope;
		NameScope _scope1809 = nameScope;
		NameScope _scope1810 = nameScope;
		NameScope _scope1811 = nameScope;
		NameScope _scope1812 = nameScope;
		NameScope _scope1813 = nameScope;
		NameScope _scope1814 = nameScope;
		NameScope _scope1815 = nameScope;
		NameScope _scope1816 = nameScope;
		NameScope _scope1817 = nameScope;
		NameScope _scope1818 = nameScope;
		NameScope _scope1819 = nameScope;
		NameScope _scope1820 = nameScope;
		NameScope _scope1821 = nameScope;
		NameScope _scope1822 = nameScope;
		NameScope _scope1823 = nameScope;
		NameScope _scope1824 = nameScope;
		NameScope _scope1825 = nameScope;
		NameScope _scope1826 = nameScope;
		NameScope _scope1827 = nameScope;
		NameScope _scope1828 = nameScope;
		NameScope _scope1829 = nameScope;
		NameScope _scope1830 = nameScope;
		NameScope _scope1831 = nameScope;
		NameScope _scope1832 = nameScope;
		NameScope _scope1833 = nameScope;
		NameScope _scope1834 = nameScope;
		NameScope _scope1835 = nameScope;
		NameScope _scope1836 = nameScope;
		NameScope _scope1837 = nameScope;
		NameScope _scope1838 = nameScope;
		NameScope _scope1839 = nameScope;
		NameScope _scope1840 = nameScope;
		NameScope _scope1841 = nameScope;
		NameScope _scope1842 = nameScope;
		NameScope _scope1843 = nameScope;
		NameScope _scope1844 = nameScope;
		NameScope _scope1845 = nameScope;
		NameScope _scope1846 = nameScope;
		NameScope _scope1847 = nameScope;
		NameScope _scope1848 = nameScope;
		NameScope _scope1849 = nameScope;
		NameScope _scope1850 = nameScope;
		NameScope _scope1851 = nameScope;
		NameScope _scope1852 = nameScope;
		NameScope _scope1853 = nameScope;
		object[] array133 = new object[0 + 4];
		array133[0] = dataTemplate2;
		array133[1] = collectionView;
		array133[2] = grid32;
		array133[3] = tripsPage;
		object[] parentValues2 = array133;
		TripsPage root2 = tripsPage;
		dataTemplate2.LoadTemplate = () =>
		{
			NameScope nameScope29 = _scope927;
			NameScope nameScope30 = _scope928;
			NameScope nameScope31 = _scope929;
			NameScope nameScope32 = _scope930;
			NameScope nameScope33 = _scope931;
			NameScope nameScope34 = _scope932;
			NameScope nameScope35 = _scope933;
			NameScope nameScope36 = _scope934;
			NameScope nameScope37 = _scope935;
			NameScope nameScope38 = _scope936;
			NameScope nameScope39 = _scope937;
			NameScope nameScope40 = _scope938;
			NameScope nameScope41 = _scope939;
			NameScope nameScope42 = _scope940;
			NameScope nameScope43 = _scope941;
			NameScope nameScope44 = _scope942;
			NameScope nameScope45 = _scope943;
			NameScope nameScope46 = _scope944;
			NameScope nameScope47 = _scope945;
			NameScope nameScope48 = _scope946;
			NameScope nameScope49 = _scope947;
			NameScope nameScope50 = _scope948;
			NameScope nameScope51 = _scope949;
			NameScope nameScope52 = _scope950;
			NameScope nameScope53 = _scope951;
			NameScope nameScope54 = _scope952;
			NameScope nameScope55 = _scope953;
			NameScope nameScope56 = _scope954;
			NameScope nameScope57 = _scope955;
			NameScope nameScope58 = _scope956;
			NameScope nameScope59 = _scope957;
			NameScope nameScope60 = _scope958;
			NameScope nameScope61 = _scope959;
			NameScope nameScope62 = _scope960;
			NameScope nameScope63 = _scope961;
			NameScope nameScope64 = _scope962;
			NameScope nameScope65 = _scope963;
			NameScope nameScope66 = _scope964;
			NameScope nameScope67 = _scope965;
			NameScope nameScope68 = _scope966;
			NameScope nameScope69 = _scope967;
			NameScope nameScope70 = _scope968;
			NameScope nameScope71 = _scope969;
			NameScope nameScope72 = _scope970;
			NameScope nameScope73 = _scope971;
			NameScope nameScope74 = _scope972;
			NameScope nameScope75 = _scope973;
			NameScope nameScope76 = _scope974;
			NameScope nameScope77 = _scope975;
			NameScope nameScope78 = _scope976;
			NameScope nameScope79 = _scope977;
			NameScope nameScope80 = _scope978;
			NameScope nameScope81 = _scope979;
			NameScope nameScope82 = _scope980;
			NameScope nameScope83 = _scope981;
			NameScope nameScope84 = _scope982;
			NameScope nameScope85 = _scope983;
			NameScope nameScope86 = _scope984;
			NameScope nameScope87 = _scope985;
			NameScope nameScope88 = _scope986;
			NameScope nameScope89 = _scope987;
			NameScope nameScope90 = _scope988;
			NameScope nameScope91 = _scope989;
			NameScope nameScope92 = _scope990;
			NameScope nameScope93 = _scope991;
			NameScope nameScope94 = _scope992;
			NameScope nameScope95 = _scope993;
			NameScope nameScope96 = _scope994;
			NameScope nameScope97 = _scope995;
			NameScope nameScope98 = _scope996;
			NameScope nameScope99 = _scope997;
			NameScope nameScope100 = _scope998;
			NameScope nameScope101 = _scope999;
			NameScope nameScope102 = _scope1000;
			NameScope nameScope103 = _scope1001;
			NameScope nameScope104 = _scope1002;
			NameScope nameScope105 = _scope1003;
			NameScope nameScope106 = _scope1004;
			NameScope nameScope107 = _scope1005;
			NameScope nameScope108 = _scope1006;
			NameScope nameScope109 = _scope1007;
			NameScope nameScope110 = _scope1008;
			NameScope nameScope111 = _scope1009;
			NameScope nameScope112 = _scope1010;
			NameScope nameScope113 = _scope1011;
			NameScope nameScope114 = _scope1012;
			NameScope nameScope115 = _scope1013;
			NameScope nameScope116 = _scope1014;
			NameScope nameScope117 = _scope1015;
			NameScope nameScope118 = _scope1016;
			NameScope nameScope119 = _scope1017;
			NameScope nameScope120 = _scope1018;
			NameScope nameScope121 = _scope1019;
			NameScope nameScope122 = _scope1020;
			NameScope nameScope123 = _scope1021;
			NameScope nameScope124 = _scope1022;
			NameScope nameScope125 = _scope1023;
			NameScope nameScope126 = _scope1024;
			NameScope nameScope127 = _scope1025;
			NameScope nameScope128 = _scope1026;
			NameScope nameScope129 = _scope1027;
			NameScope nameScope130 = _scope1028;
			NameScope nameScope131 = _scope1029;
			NameScope nameScope132 = _scope1030;
			NameScope nameScope133 = _scope1031;
			NameScope nameScope134 = _scope1032;
			NameScope nameScope135 = _scope1033;
			NameScope nameScope136 = _scope1034;
			NameScope nameScope137 = _scope1035;
			NameScope nameScope138 = _scope1036;
			NameScope nameScope139 = _scope1037;
			NameScope nameScope140 = _scope1038;
			NameScope nameScope141 = _scope1039;
			NameScope nameScope142 = _scope1040;
			NameScope nameScope143 = _scope1041;
			NameScope nameScope144 = _scope1042;
			NameScope nameScope145 = _scope1043;
			NameScope nameScope146 = _scope1044;
			NameScope nameScope147 = _scope1045;
			NameScope nameScope148 = _scope1046;
			NameScope nameScope149 = _scope1047;
			NameScope nameScope150 = _scope1048;
			NameScope nameScope151 = _scope1049;
			NameScope nameScope152 = _scope1050;
			NameScope nameScope153 = _scope1051;
			NameScope nameScope154 = _scope1052;
			NameScope nameScope155 = _scope1053;
			NameScope nameScope156 = _scope1054;
			NameScope nameScope157 = _scope1055;
			NameScope nameScope158 = _scope1056;
			NameScope nameScope159 = _scope1057;
			NameScope nameScope160 = _scope1058;
			NameScope nameScope161 = _scope1059;
			NameScope nameScope162 = _scope1060;
			NameScope nameScope163 = _scope1061;
			NameScope nameScope164 = _scope1062;
			NameScope nameScope165 = _scope1063;
			NameScope nameScope166 = _scope1064;
			NameScope nameScope167 = _scope1065;
			NameScope nameScope168 = _scope1066;
			NameScope nameScope169 = _scope1067;
			NameScope nameScope170 = _scope1068;
			NameScope nameScope171 = _scope1069;
			NameScope nameScope172 = _scope1070;
			NameScope nameScope173 = _scope1071;
			NameScope nameScope174 = _scope1072;
			NameScope nameScope175 = _scope1073;
			NameScope nameScope176 = _scope1074;
			NameScope nameScope177 = _scope1075;
			NameScope nameScope178 = _scope1076;
			NameScope nameScope179 = _scope1077;
			NameScope nameScope180 = _scope1078;
			NameScope nameScope181 = _scope1079;
			NameScope nameScope182 = _scope1080;
			NameScope nameScope183 = _scope1081;
			NameScope nameScope184 = _scope1082;
			NameScope nameScope185 = _scope1083;
			NameScope nameScope186 = _scope1084;
			NameScope nameScope187 = _scope1085;
			NameScope nameScope188 = _scope1086;
			NameScope nameScope189 = _scope1087;
			NameScope nameScope190 = _scope1088;
			NameScope nameScope191 = _scope1089;
			NameScope nameScope192 = _scope1090;
			NameScope nameScope193 = _scope1091;
			NameScope nameScope194 = _scope1092;
			NameScope nameScope195 = _scope1093;
			NameScope nameScope196 = _scope1094;
			NameScope nameScope197 = _scope1095;
			NameScope nameScope198 = _scope1096;
			NameScope nameScope199 = _scope1097;
			NameScope nameScope200 = _scope1098;
			NameScope nameScope201 = _scope1099;
			NameScope nameScope202 = _scope1100;
			NameScope nameScope203 = _scope1101;
			NameScope nameScope204 = _scope1102;
			NameScope nameScope205 = _scope1103;
			NameScope nameScope206 = _scope1104;
			NameScope nameScope207 = _scope1105;
			NameScope nameScope208 = _scope1106;
			NameScope nameScope209 = _scope1107;
			NameScope nameScope210 = _scope1108;
			NameScope nameScope211 = _scope1109;
			NameScope nameScope212 = _scope1110;
			NameScope nameScope213 = _scope1111;
			NameScope nameScope214 = _scope1112;
			NameScope nameScope215 = _scope1113;
			NameScope nameScope216 = _scope1114;
			NameScope nameScope217 = _scope1115;
			NameScope nameScope218 = _scope1116;
			NameScope nameScope219 = _scope1117;
			NameScope nameScope220 = _scope1118;
			NameScope nameScope221 = _scope1119;
			NameScope nameScope222 = _scope1120;
			NameScope nameScope223 = _scope1121;
			NameScope nameScope224 = _scope1122;
			NameScope nameScope225 = _scope1123;
			NameScope nameScope226 = _scope1124;
			NameScope nameScope227 = _scope1125;
			NameScope nameScope228 = _scope1126;
			NameScope nameScope229 = _scope1127;
			NameScope nameScope230 = _scope1128;
			NameScope nameScope231 = _scope1129;
			NameScope nameScope232 = _scope1130;
			NameScope nameScope233 = _scope1131;
			NameScope nameScope234 = _scope1132;
			NameScope nameScope235 = _scope1133;
			NameScope nameScope236 = _scope1134;
			NameScope nameScope237 = _scope1135;
			NameScope nameScope238 = _scope1136;
			NameScope nameScope239 = _scope1137;
			NameScope nameScope240 = _scope1138;
			NameScope nameScope241 = _scope1139;
			NameScope nameScope242 = _scope1140;
			NameScope nameScope243 = _scope1141;
			NameScope nameScope244 = _scope1142;
			NameScope nameScope245 = _scope1143;
			NameScope nameScope246 = _scope1144;
			NameScope nameScope247 = _scope1145;
			NameScope nameScope248 = _scope1146;
			NameScope nameScope249 = _scope1147;
			NameScope nameScope250 = _scope1148;
			NameScope nameScope251 = _scope1149;
			NameScope nameScope252 = _scope1150;
			NameScope nameScope253 = _scope1151;
			NameScope nameScope254 = _scope1152;
			NameScope nameScope255 = _scope1153;
			NameScope nameScope256 = _scope1154;
			NameScope nameScope257 = _scope1155;
			NameScope nameScope258 = _scope1156;
			NameScope nameScope259 = _scope1157;
			NameScope nameScope260 = _scope1158;
			NameScope nameScope261 = _scope1159;
			NameScope nameScope262 = _scope1160;
			NameScope nameScope263 = _scope1161;
			NameScope nameScope264 = _scope1162;
			NameScope nameScope265 = _scope1163;
			NameScope nameScope266 = _scope1164;
			NameScope nameScope267 = _scope1165;
			NameScope nameScope268 = _scope1166;
			NameScope nameScope269 = _scope1167;
			NameScope nameScope270 = _scope1168;
			NameScope nameScope271 = _scope1169;
			NameScope nameScope272 = _scope1170;
			NameScope nameScope273 = _scope1171;
			NameScope nameScope274 = _scope1172;
			NameScope nameScope275 = _scope1173;
			NameScope nameScope276 = _scope1174;
			NameScope nameScope277 = _scope1175;
			NameScope nameScope278 = _scope1176;
			NameScope nameScope279 = _scope1177;
			NameScope nameScope280 = _scope1178;
			NameScope nameScope281 = _scope1179;
			NameScope nameScope282 = _scope1180;
			NameScope nameScope283 = _scope1181;
			NameScope nameScope284 = _scope1182;
			NameScope nameScope285 = _scope1183;
			NameScope nameScope286 = _scope1184;
			NameScope nameScope287 = _scope1185;
			NameScope nameScope288 = _scope1186;
			NameScope nameScope289 = _scope1187;
			NameScope nameScope290 = _scope1188;
			NameScope nameScope291 = _scope1189;
			NameScope nameScope292 = _scope1190;
			NameScope nameScope293 = _scope1191;
			NameScope nameScope294 = _scope1192;
			NameScope nameScope295 = _scope1193;
			NameScope nameScope296 = _scope1194;
			NameScope nameScope297 = _scope1195;
			NameScope nameScope298 = _scope1196;
			NameScope nameScope299 = _scope1197;
			NameScope nameScope300 = _scope1198;
			NameScope nameScope301 = _scope1199;
			NameScope nameScope302 = _scope1200;
			NameScope nameScope303 = _scope1201;
			NameScope nameScope304 = _scope1202;
			NameScope nameScope305 = _scope1203;
			NameScope nameScope306 = _scope1204;
			NameScope nameScope307 = _scope1205;
			NameScope nameScope308 = _scope1206;
			NameScope nameScope309 = _scope1207;
			NameScope nameScope310 = _scope1208;
			NameScope nameScope311 = _scope1209;
			NameScope nameScope312 = _scope1210;
			NameScope nameScope313 = _scope1211;
			NameScope nameScope314 = _scope1212;
			NameScope nameScope315 = _scope1213;
			NameScope nameScope316 = _scope1214;
			NameScope nameScope317 = _scope1215;
			NameScope nameScope318 = _scope1216;
			NameScope nameScope319 = _scope1217;
			NameScope nameScope320 = _scope1218;
			NameScope nameScope321 = _scope1219;
			NameScope nameScope322 = _scope1220;
			NameScope nameScope323 = _scope1221;
			NameScope nameScope324 = _scope1222;
			NameScope nameScope325 = _scope1223;
			NameScope nameScope326 = _scope1224;
			NameScope nameScope327 = _scope1225;
			NameScope nameScope328 = _scope1226;
			NameScope nameScope329 = _scope1227;
			NameScope nameScope330 = _scope1228;
			NameScope nameScope331 = _scope1229;
			NameScope nameScope332 = _scope1230;
			NameScope nameScope333 = _scope1231;
			NameScope nameScope334 = _scope1232;
			NameScope nameScope335 = _scope1233;
			NameScope nameScope336 = _scope1234;
			NameScope nameScope337 = _scope1235;
			NameScope nameScope338 = _scope1236;
			NameScope nameScope339 = _scope1237;
			NameScope nameScope340 = _scope1238;
			NameScope nameScope341 = _scope1239;
			NameScope nameScope342 = _scope1240;
			NameScope nameScope343 = _scope1241;
			NameScope nameScope344 = _scope1242;
			NameScope nameScope345 = _scope1243;
			NameScope nameScope346 = _scope1244;
			NameScope nameScope347 = _scope1245;
			NameScope nameScope348 = _scope1246;
			NameScope nameScope349 = _scope1247;
			NameScope nameScope350 = _scope1248;
			NameScope nameScope351 = _scope1249;
			NameScope nameScope352 = _scope1250;
			NameScope nameScope353 = _scope1251;
			NameScope nameScope354 = _scope1252;
			NameScope nameScope355 = _scope1253;
			NameScope nameScope356 = _scope1254;
			NameScope nameScope357 = _scope1255;
			NameScope nameScope358 = _scope1256;
			NameScope nameScope359 = _scope1257;
			NameScope nameScope360 = _scope1258;
			NameScope nameScope361 = _scope1259;
			NameScope nameScope362 = _scope1260;
			NameScope nameScope363 = _scope1261;
			NameScope nameScope364 = _scope1262;
			NameScope nameScope365 = _scope1263;
			NameScope nameScope366 = _scope1264;
			NameScope nameScope367 = _scope1265;
			NameScope nameScope368 = _scope1266;
			NameScope nameScope369 = _scope1267;
			NameScope nameScope370 = _scope1268;
			NameScope nameScope371 = _scope1269;
			NameScope nameScope372 = _scope1270;
			NameScope nameScope373 = _scope1271;
			NameScope nameScope374 = _scope1272;
			NameScope nameScope375 = _scope1273;
			NameScope nameScope376 = _scope1274;
			NameScope nameScope377 = _scope1275;
			NameScope nameScope378 = _scope1276;
			NameScope nameScope379 = _scope1277;
			NameScope nameScope380 = _scope1278;
			NameScope nameScope381 = _scope1279;
			NameScope nameScope382 = _scope1280;
			NameScope nameScope383 = _scope1281;
			NameScope nameScope384 = _scope1282;
			NameScope nameScope385 = _scope1283;
			NameScope nameScope386 = _scope1284;
			NameScope nameScope387 = _scope1285;
			NameScope nameScope388 = _scope1286;
			NameScope nameScope389 = _scope1287;
			NameScope nameScope390 = _scope1288;
			NameScope nameScope391 = _scope1289;
			NameScope nameScope392 = _scope1290;
			NameScope nameScope393 = _scope1291;
			NameScope nameScope394 = _scope1292;
			NameScope nameScope395 = _scope1293;
			NameScope nameScope396 = _scope1294;
			NameScope nameScope397 = _scope1295;
			NameScope nameScope398 = _scope1296;
			NameScope nameScope399 = _scope1297;
			NameScope nameScope400 = _scope1298;
			NameScope nameScope401 = _scope1299;
			NameScope nameScope402 = _scope1300;
			NameScope nameScope403 = _scope1301;
			NameScope nameScope404 = _scope1302;
			NameScope nameScope405 = _scope1303;
			NameScope nameScope406 = _scope1304;
			NameScope nameScope407 = _scope1305;
			NameScope nameScope408 = _scope1306;
			NameScope nameScope409 = _scope1307;
			NameScope nameScope410 = _scope1308;
			NameScope nameScope411 = _scope1309;
			NameScope nameScope412 = _scope1310;
			NameScope nameScope413 = _scope1311;
			NameScope nameScope414 = _scope1312;
			NameScope nameScope415 = _scope1313;
			NameScope nameScope416 = _scope1314;
			NameScope nameScope417 = _scope1315;
			NameScope nameScope418 = _scope1316;
			NameScope nameScope419 = _scope1317;
			NameScope nameScope420 = _scope1318;
			NameScope nameScope421 = _scope1319;
			NameScope nameScope422 = _scope1320;
			NameScope nameScope423 = _scope1321;
			NameScope nameScope424 = _scope1322;
			NameScope nameScope425 = _scope1323;
			NameScope nameScope426 = _scope1324;
			NameScope nameScope427 = _scope1325;
			NameScope nameScope428 = _scope1326;
			NameScope nameScope429 = _scope1327;
			NameScope nameScope430 = _scope1328;
			NameScope nameScope431 = _scope1329;
			NameScope nameScope432 = _scope1330;
			NameScope nameScope433 = _scope1331;
			NameScope nameScope434 = _scope1332;
			NameScope nameScope435 = _scope1333;
			NameScope nameScope436 = _scope1334;
			NameScope nameScope437 = _scope1335;
			NameScope nameScope438 = _scope1336;
			NameScope nameScope439 = _scope1337;
			NameScope nameScope440 = _scope1338;
			NameScope nameScope441 = _scope1339;
			NameScope nameScope442 = _scope1340;
			NameScope nameScope443 = _scope1341;
			NameScope nameScope444 = _scope1342;
			NameScope nameScope445 = _scope1343;
			NameScope nameScope446 = _scope1344;
			NameScope nameScope447 = _scope1345;
			NameScope nameScope448 = _scope1346;
			NameScope nameScope449 = _scope1347;
			NameScope nameScope450 = _scope1348;
			NameScope nameScope451 = _scope1349;
			NameScope nameScope452 = _scope1350;
			NameScope nameScope453 = _scope1351;
			NameScope nameScope454 = _scope1352;
			NameScope nameScope455 = _scope1353;
			NameScope nameScope456 = _scope1354;
			NameScope nameScope457 = _scope1355;
			NameScope nameScope458 = _scope1356;
			NameScope nameScope459 = _scope1357;
			NameScope nameScope460 = _scope1358;
			NameScope nameScope461 = _scope1359;
			NameScope nameScope462 = _scope1360;
			NameScope nameScope463 = _scope1361;
			NameScope nameScope464 = _scope1362;
			NameScope nameScope465 = _scope1363;
			NameScope nameScope466 = _scope1364;
			NameScope nameScope467 = _scope1365;
			NameScope nameScope468 = _scope1366;
			NameScope nameScope469 = _scope1367;
			NameScope nameScope470 = _scope1368;
			NameScope nameScope471 = _scope1369;
			NameScope nameScope472 = _scope1370;
			NameScope nameScope473 = _scope1371;
			NameScope nameScope474 = _scope1372;
			NameScope nameScope475 = _scope1373;
			NameScope nameScope476 = _scope1374;
			NameScope nameScope477 = _scope1375;
			NameScope nameScope478 = _scope1376;
			NameScope nameScope479 = _scope1377;
			NameScope nameScope480 = _scope1378;
			NameScope nameScope481 = _scope1379;
			NameScope nameScope482 = _scope1380;
			NameScope nameScope483 = _scope1381;
			NameScope nameScope484 = _scope1382;
			NameScope nameScope485 = _scope1383;
			NameScope nameScope486 = _scope1384;
			NameScope nameScope487 = _scope1385;
			NameScope nameScope488 = _scope1386;
			NameScope nameScope489 = _scope1387;
			NameScope nameScope490 = _scope1388;
			NameScope nameScope491 = _scope1389;
			NameScope nameScope492 = _scope1390;
			NameScope nameScope493 = _scope1391;
			NameScope nameScope494 = _scope1392;
			NameScope nameScope495 = _scope1393;
			NameScope nameScope496 = _scope1394;
			NameScope nameScope497 = _scope1395;
			NameScope nameScope498 = _scope1396;
			NameScope nameScope499 = _scope1397;
			NameScope nameScope500 = _scope1398;
			NameScope nameScope501 = _scope1399;
			NameScope nameScope502 = _scope1400;
			NameScope nameScope503 = _scope1401;
			NameScope nameScope504 = _scope1402;
			NameScope nameScope505 = _scope1403;
			NameScope nameScope506 = _scope1404;
			NameScope nameScope507 = _scope1405;
			NameScope nameScope508 = _scope1406;
			NameScope nameScope509 = _scope1407;
			NameScope nameScope510 = _scope1408;
			NameScope nameScope511 = _scope1409;
			NameScope nameScope512 = _scope1410;
			NameScope nameScope513 = _scope1411;
			NameScope nameScope514 = _scope1412;
			NameScope nameScope515 = _scope1413;
			NameScope nameScope516 = _scope1414;
			NameScope nameScope517 = _scope1415;
			NameScope nameScope518 = _scope1416;
			NameScope nameScope519 = _scope1417;
			NameScope nameScope520 = _scope1418;
			NameScope nameScope521 = _scope1419;
			NameScope nameScope522 = _scope1420;
			NameScope nameScope523 = _scope1421;
			NameScope nameScope524 = _scope1422;
			NameScope nameScope525 = _scope1423;
			NameScope nameScope526 = _scope1424;
			NameScope nameScope527 = _scope1425;
			NameScope nameScope528 = _scope1426;
			NameScope nameScope529 = _scope1427;
			NameScope nameScope530 = _scope1428;
			NameScope nameScope531 = _scope1429;
			NameScope nameScope532 = _scope1430;
			NameScope nameScope533 = _scope1431;
			NameScope nameScope534 = _scope1432;
			NameScope nameScope535 = _scope1433;
			NameScope nameScope536 = _scope1434;
			NameScope nameScope537 = _scope1435;
			NameScope nameScope538 = _scope1436;
			NameScope nameScope539 = _scope1437;
			NameScope nameScope540 = _scope1438;
			NameScope nameScope541 = _scope1439;
			NameScope nameScope542 = _scope1440;
			NameScope nameScope543 = _scope1441;
			NameScope nameScope544 = _scope1442;
			NameScope nameScope545 = _scope1443;
			NameScope nameScope546 = _scope1444;
			NameScope nameScope547 = _scope1445;
			NameScope nameScope548 = _scope1446;
			NameScope nameScope549 = _scope1447;
			NameScope nameScope550 = _scope1448;
			NameScope nameScope551 = _scope1449;
			NameScope nameScope552 = _scope1450;
			NameScope nameScope553 = _scope1451;
			NameScope nameScope554 = _scope1452;
			NameScope nameScope555 = _scope1453;
			NameScope nameScope556 = _scope1454;
			NameScope nameScope557 = _scope1455;
			NameScope nameScope558 = _scope1456;
			NameScope nameScope559 = _scope1457;
			NameScope nameScope560 = _scope1458;
			NameScope nameScope561 = _scope1459;
			NameScope nameScope562 = _scope1460;
			NameScope nameScope563 = _scope1461;
			NameScope nameScope564 = _scope1462;
			NameScope nameScope565 = _scope1463;
			NameScope nameScope566 = _scope1464;
			NameScope nameScope567 = _scope1465;
			NameScope nameScope568 = _scope1466;
			NameScope nameScope569 = _scope1467;
			NameScope nameScope570 = _scope1468;
			NameScope nameScope571 = _scope1469;
			NameScope nameScope572 = _scope1470;
			NameScope nameScope573 = _scope1471;
			NameScope nameScope574 = _scope1472;
			NameScope nameScope575 = _scope1473;
			NameScope nameScope576 = _scope1474;
			NameScope nameScope577 = _scope1475;
			NameScope nameScope578 = _scope1476;
			NameScope nameScope579 = _scope1477;
			NameScope nameScope580 = _scope1478;
			NameScope nameScope581 = _scope1479;
			NameScope nameScope582 = _scope1480;
			NameScope nameScope583 = _scope1481;
			NameScope nameScope584 = _scope1482;
			NameScope nameScope585 = _scope1483;
			NameScope nameScope586 = _scope1484;
			NameScope nameScope587 = _scope1485;
			NameScope nameScope588 = _scope1486;
			NameScope nameScope589 = _scope1487;
			NameScope nameScope590 = _scope1488;
			NameScope nameScope591 = _scope1489;
			NameScope nameScope592 = _scope1490;
			NameScope nameScope593 = _scope1491;
			NameScope nameScope594 = _scope1492;
			NameScope nameScope595 = _scope1493;
			NameScope nameScope596 = _scope1494;
			NameScope nameScope597 = _scope1495;
			NameScope nameScope598 = _scope1496;
			NameScope nameScope599 = _scope1497;
			NameScope nameScope600 = _scope1498;
			NameScope nameScope601 = _scope1499;
			NameScope nameScope602 = _scope1500;
			NameScope nameScope603 = _scope1501;
			NameScope nameScope604 = _scope1502;
			NameScope nameScope605 = _scope1503;
			NameScope nameScope606 = _scope1504;
			NameScope nameScope607 = _scope1505;
			NameScope nameScope608 = _scope1506;
			NameScope nameScope609 = _scope1507;
			NameScope nameScope610 = _scope1508;
			NameScope nameScope611 = _scope1509;
			NameScope nameScope612 = _scope1510;
			NameScope nameScope613 = _scope1511;
			NameScope nameScope614 = _scope1512;
			NameScope nameScope615 = _scope1513;
			NameScope nameScope616 = _scope1514;
			NameScope nameScope617 = _scope1515;
			NameScope nameScope618 = _scope1516;
			NameScope nameScope619 = _scope1517;
			NameScope nameScope620 = _scope1518;
			NameScope nameScope621 = _scope1519;
			NameScope nameScope622 = _scope1520;
			NameScope nameScope623 = _scope1521;
			NameScope nameScope624 = _scope1522;
			NameScope nameScope625 = _scope1523;
			NameScope nameScope626 = _scope1524;
			NameScope nameScope627 = _scope1525;
			NameScope nameScope628 = _scope1526;
			NameScope nameScope629 = _scope1527;
			NameScope nameScope630 = _scope1528;
			NameScope nameScope631 = _scope1529;
			NameScope nameScope632 = _scope1530;
			NameScope nameScope633 = _scope1531;
			NameScope nameScope634 = _scope1532;
			NameScope nameScope635 = _scope1533;
			NameScope nameScope636 = _scope1534;
			NameScope nameScope637 = _scope1535;
			NameScope nameScope638 = _scope1536;
			NameScope nameScope639 = _scope1537;
			NameScope nameScope640 = _scope1538;
			NameScope nameScope641 = _scope1539;
			NameScope nameScope642 = _scope1540;
			NameScope nameScope643 = _scope1541;
			NameScope nameScope644 = _scope1542;
			NameScope nameScope645 = _scope1543;
			NameScope nameScope646 = _scope1544;
			NameScope nameScope647 = _scope1545;
			NameScope nameScope648 = _scope1546;
			NameScope nameScope649 = _scope1547;
			NameScope nameScope650 = _scope1548;
			NameScope nameScope651 = _scope1549;
			NameScope nameScope652 = _scope1550;
			NameScope nameScope653 = _scope1551;
			NameScope nameScope654 = _scope1552;
			NameScope nameScope655 = _scope1553;
			NameScope nameScope656 = _scope1554;
			NameScope nameScope657 = _scope1555;
			NameScope nameScope658 = _scope1556;
			NameScope nameScope659 = _scope1557;
			NameScope nameScope660 = _scope1558;
			NameScope nameScope661 = _scope1559;
			NameScope nameScope662 = _scope1560;
			NameScope nameScope663 = _scope1561;
			NameScope nameScope664 = _scope1562;
			NameScope nameScope665 = _scope1563;
			NameScope nameScope666 = _scope1564;
			NameScope nameScope667 = _scope1565;
			NameScope nameScope668 = _scope1566;
			NameScope nameScope669 = _scope1567;
			NameScope nameScope670 = _scope1568;
			NameScope nameScope671 = _scope1569;
			NameScope nameScope672 = _scope1570;
			NameScope nameScope673 = _scope1571;
			NameScope nameScope674 = _scope1572;
			NameScope nameScope675 = _scope1573;
			NameScope nameScope676 = _scope1574;
			NameScope nameScope677 = _scope1575;
			NameScope nameScope678 = _scope1576;
			NameScope nameScope679 = _scope1577;
			NameScope nameScope680 = _scope1578;
			NameScope nameScope681 = _scope1579;
			NameScope nameScope682 = _scope1580;
			NameScope nameScope683 = _scope1581;
			NameScope nameScope684 = _scope1582;
			NameScope nameScope685 = _scope1583;
			NameScope nameScope686 = _scope1584;
			NameScope nameScope687 = _scope1585;
			NameScope nameScope688 = _scope1586;
			NameScope nameScope689 = _scope1587;
			NameScope nameScope690 = _scope1588;
			NameScope nameScope691 = _scope1589;
			NameScope nameScope692 = _scope1590;
			NameScope nameScope693 = _scope1591;
			NameScope nameScope694 = _scope1592;
			NameScope nameScope695 = _scope1593;
			NameScope nameScope696 = _scope1594;
			NameScope nameScope697 = _scope1595;
			NameScope nameScope698 = _scope1596;
			NameScope nameScope699 = _scope1597;
			NameScope nameScope700 = _scope1598;
			NameScope nameScope701 = _scope1599;
			NameScope nameScope702 = _scope1600;
			NameScope nameScope703 = _scope1601;
			NameScope nameScope704 = _scope1602;
			NameScope nameScope705 = _scope1603;
			NameScope nameScope706 = _scope1604;
			NameScope nameScope707 = _scope1605;
			NameScope nameScope708 = _scope1606;
			NameScope nameScope709 = _scope1607;
			NameScope nameScope710 = _scope1608;
			NameScope nameScope711 = _scope1609;
			NameScope nameScope712 = _scope1610;
			NameScope nameScope713 = _scope1611;
			NameScope nameScope714 = _scope1612;
			NameScope nameScope715 = _scope1613;
			NameScope nameScope716 = _scope1614;
			NameScope nameScope717 = _scope1615;
			NameScope nameScope718 = _scope1616;
			NameScope nameScope719 = _scope1617;
			NameScope nameScope720 = _scope1618;
			NameScope nameScope721 = _scope1619;
			NameScope nameScope722 = _scope1620;
			NameScope nameScope723 = _scope1621;
			NameScope nameScope724 = _scope1622;
			NameScope nameScope725 = _scope1623;
			NameScope nameScope726 = _scope1624;
			NameScope nameScope727 = _scope1625;
			NameScope nameScope728 = _scope1626;
			NameScope nameScope729 = _scope1627;
			NameScope nameScope730 = _scope1628;
			NameScope nameScope731 = _scope1629;
			NameScope nameScope732 = _scope1630;
			NameScope nameScope733 = _scope1631;
			NameScope nameScope734 = _scope1632;
			NameScope nameScope735 = _scope1633;
			NameScope nameScope736 = _scope1634;
			NameScope nameScope737 = _scope1635;
			NameScope nameScope738 = _scope1636;
			NameScope nameScope739 = _scope1637;
			NameScope nameScope740 = _scope1638;
			NameScope nameScope741 = _scope1639;
			NameScope nameScope742 = _scope1640;
			NameScope nameScope743 = _scope1641;
			NameScope nameScope744 = _scope1642;
			NameScope nameScope745 = _scope1643;
			NameScope nameScope746 = _scope1644;
			NameScope nameScope747 = _scope1645;
			NameScope nameScope748 = _scope1646;
			NameScope nameScope749 = _scope1647;
			NameScope nameScope750 = _scope1648;
			NameScope nameScope751 = _scope1649;
			NameScope nameScope752 = _scope1650;
			NameScope nameScope753 = _scope1651;
			NameScope nameScope754 = _scope1652;
			NameScope nameScope755 = _scope1653;
			NameScope nameScope756 = _scope1654;
			NameScope nameScope757 = _scope1655;
			NameScope nameScope758 = _scope1656;
			NameScope nameScope759 = _scope1657;
			NameScope nameScope760 = _scope1658;
			NameScope nameScope761 = _scope1659;
			NameScope nameScope762 = _scope1660;
			NameScope nameScope763 = _scope1661;
			NameScope nameScope764 = _scope1662;
			NameScope nameScope765 = _scope1663;
			NameScope nameScope766 = _scope1664;
			NameScope nameScope767 = _scope1665;
			NameScope nameScope768 = _scope1666;
			NameScope nameScope769 = _scope1667;
			NameScope nameScope770 = _scope1668;
			NameScope nameScope771 = _scope1669;
			NameScope nameScope772 = _scope1670;
			NameScope nameScope773 = _scope1671;
			NameScope nameScope774 = _scope1672;
			NameScope nameScope775 = _scope1673;
			NameScope nameScope776 = _scope1674;
			NameScope nameScope777 = _scope1675;
			NameScope nameScope778 = _scope1676;
			NameScope nameScope779 = _scope1677;
			NameScope nameScope780 = _scope1678;
			NameScope nameScope781 = _scope1679;
			NameScope nameScope782 = _scope1680;
			NameScope nameScope783 = _scope1681;
			NameScope nameScope784 = _scope1682;
			NameScope nameScope785 = _scope1683;
			NameScope nameScope786 = _scope1684;
			NameScope nameScope787 = _scope1685;
			NameScope nameScope788 = _scope1686;
			NameScope nameScope789 = _scope1687;
			NameScope nameScope790 = _scope1688;
			NameScope nameScope791 = _scope1689;
			NameScope nameScope792 = _scope1690;
			NameScope nameScope793 = _scope1691;
			NameScope nameScope794 = _scope1692;
			NameScope nameScope795 = _scope1693;
			NameScope nameScope796 = _scope1694;
			NameScope nameScope797 = _scope1695;
			NameScope nameScope798 = _scope1696;
			NameScope nameScope799 = _scope1697;
			NameScope nameScope800 = _scope1698;
			NameScope nameScope801 = _scope1699;
			NameScope nameScope802 = _scope1700;
			NameScope nameScope803 = _scope1701;
			NameScope nameScope804 = _scope1702;
			NameScope nameScope805 = _scope1703;
			NameScope nameScope806 = _scope1704;
			NameScope nameScope807 = _scope1705;
			NameScope nameScope808 = _scope1706;
			NameScope nameScope809 = _scope1707;
			NameScope nameScope810 = _scope1708;
			NameScope nameScope811 = _scope1709;
			NameScope nameScope812 = _scope1710;
			NameScope nameScope813 = _scope1711;
			NameScope nameScope814 = _scope1712;
			NameScope nameScope815 = _scope1713;
			NameScope nameScope816 = _scope1714;
			NameScope nameScope817 = _scope1715;
			NameScope nameScope818 = _scope1716;
			NameScope nameScope819 = _scope1717;
			NameScope nameScope820 = _scope1718;
			NameScope nameScope821 = _scope1719;
			NameScope nameScope822 = _scope1720;
			NameScope nameScope823 = _scope1721;
			NameScope nameScope824 = _scope1722;
			NameScope nameScope825 = _scope1723;
			NameScope nameScope826 = _scope1724;
			NameScope nameScope827 = _scope1725;
			NameScope nameScope828 = _scope1726;
			NameScope nameScope829 = _scope1727;
			NameScope nameScope830 = _scope1728;
			NameScope nameScope831 = _scope1729;
			NameScope nameScope832 = _scope1730;
			NameScope nameScope833 = _scope1731;
			NameScope nameScope834 = _scope1732;
			NameScope nameScope835 = _scope1733;
			NameScope nameScope836 = _scope1734;
			NameScope nameScope837 = _scope1735;
			NameScope nameScope838 = _scope1736;
			NameScope nameScope839 = _scope1737;
			NameScope nameScope840 = _scope1738;
			NameScope nameScope841 = _scope1739;
			NameScope nameScope842 = _scope1740;
			NameScope nameScope843 = _scope1741;
			NameScope nameScope844 = _scope1742;
			NameScope nameScope845 = _scope1743;
			NameScope nameScope846 = _scope1744;
			NameScope nameScope847 = _scope1745;
			NameScope nameScope848 = _scope1746;
			NameScope nameScope849 = _scope1747;
			NameScope nameScope850 = _scope1748;
			NameScope nameScope851 = _scope1749;
			NameScope nameScope852 = _scope1750;
			NameScope nameScope853 = _scope1751;
			NameScope nameScope854 = _scope1752;
			NameScope nameScope855 = _scope1753;
			NameScope nameScope856 = _scope1754;
			NameScope nameScope857 = _scope1755;
			NameScope nameScope858 = _scope1756;
			NameScope nameScope859 = _scope1757;
			NameScope nameScope860 = _scope1758;
			NameScope nameScope861 = _scope1759;
			NameScope nameScope862 = _scope1760;
			NameScope nameScope863 = _scope1761;
			NameScope nameScope864 = _scope1762;
			NameScope nameScope865 = _scope1763;
			NameScope nameScope866 = _scope1764;
			NameScope nameScope867 = _scope1765;
			NameScope nameScope868 = _scope1766;
			NameScope nameScope869 = _scope1767;
			NameScope nameScope870 = _scope1768;
			NameScope nameScope871 = _scope1769;
			NameScope nameScope872 = _scope1770;
			NameScope nameScope873 = _scope1771;
			NameScope nameScope874 = _scope1772;
			NameScope nameScope875 = _scope1773;
			NameScope nameScope876 = _scope1774;
			NameScope nameScope877 = _scope1775;
			NameScope nameScope878 = _scope1776;
			NameScope nameScope879 = _scope1777;
			NameScope nameScope880 = _scope1778;
			NameScope nameScope881 = _scope1779;
			NameScope nameScope882 = _scope1780;
			NameScope nameScope883 = _scope1781;
			NameScope nameScope884 = _scope1782;
			NameScope nameScope885 = _scope1783;
			NameScope nameScope886 = _scope1784;
			NameScope nameScope887 = _scope1785;
			NameScope nameScope888 = _scope1786;
			NameScope nameScope889 = _scope1787;
			NameScope nameScope890 = _scope1788;
			NameScope nameScope891 = _scope1789;
			NameScope nameScope892 = _scope1790;
			NameScope nameScope893 = _scope1791;
			NameScope nameScope894 = _scope1792;
			NameScope nameScope895 = _scope1793;
			NameScope nameScope896 = _scope1794;
			NameScope nameScope897 = _scope1795;
			NameScope nameScope898 = _scope1796;
			NameScope nameScope899 = _scope1797;
			NameScope nameScope900 = _scope1798;
			NameScope nameScope901 = _scope1799;
			NameScope nameScope902 = _scope1800;
			NameScope nameScope903 = _scope1801;
			NameScope nameScope904 = _scope1802;
			NameScope nameScope905 = _scope1803;
			NameScope nameScope906 = _scope1804;
			NameScope nameScope907 = _scope1805;
			NameScope nameScope908 = _scope1806;
			NameScope nameScope909 = _scope1807;
			NameScope nameScope910 = _scope1808;
			NameScope nameScope911 = _scope1809;
			NameScope nameScope912 = _scope1810;
			NameScope nameScope913 = _scope1811;
			NameScope nameScope914 = _scope1812;
			NameScope nameScope915 = _scope1813;
			NameScope nameScope916 = _scope1814;
			NameScope nameScope917 = _scope1815;
			NameScope nameScope918 = _scope1816;
			NameScope nameScope919 = _scope1817;
			NameScope nameScope920 = _scope1818;
			NameScope nameScope921 = _scope1819;
			NameScope nameScope922 = _scope1820;
			NameScope nameScope923 = _scope1821;
			NameScope nameScope924 = _scope1822;
			NameScope nameScope925 = _scope1823;
			NameScope nameScope926 = _scope1824;
			NameScope nameScope927 = _scope1825;
			NameScope nameScope928 = _scope1826;
			NameScope nameScope929 = _scope1827;
			NameScope nameScope930 = _scope1828;
			NameScope nameScope931 = _scope1829;
			NameScope nameScope932 = _scope1830;
			NameScope nameScope933 = _scope1831;
			NameScope nameScope934 = _scope1832;
			NameScope nameScope935 = _scope1833;
			NameScope nameScope936 = _scope1834;
			NameScope nameScope937 = _scope1835;
			NameScope nameScope938 = _scope1836;
			NameScope nameScope939 = _scope1837;
			NameScope nameScope940 = _scope1838;
			NameScope nameScope941 = _scope1839;
			NameScope nameScope942 = _scope1840;
			NameScope nameScope943 = _scope1841;
			NameScope nameScope944 = _scope1842;
			NameScope nameScope945 = _scope1843;
			NameScope nameScope946 = _scope1844;
			NameScope nameScope947 = _scope1845;
			NameScope nameScope948 = _scope1846;
			NameScope nameScope949 = _scope1847;
			NameScope nameScope950 = _scope1848;
			NameScope nameScope951 = _scope1849;
			NameScope nameScope952 = _scope1850;
			NameScope nameScope953 = _scope1851;
			NameScope nameScope954 = _scope1852;
			NameScope nameScope955 = _scope1853;
			StaticResourceExtension staticResourceExtension261 = new StaticResourceExtension();
			TouchBehavior touchBehavior = new TouchBehavior();
			StaticResourceExtension staticResourceExtension262 = new StaticResourceExtension();
			Label label56 = new Label();
			StaticResourceExtension staticResourceExtension263 = new StaticResourceExtension();
			BindingExtension bindingExtension43 = new BindingExtension();
			BindingExtension bindingExtension44 = new BindingExtension();
			BindingExtension bindingExtension45 = new BindingExtension();
			MultiBinding multiBinding = new MultiBinding();
			Label label57 = new Label();
			HorizontalStackLayout horizontalStackLayout = new HorizontalStackLayout();
			StaticResourceExtension staticResourceExtension264 = new StaticResourceExtension();
			Label label58 = new Label();
			StaticResourceExtension staticResourceExtension265 = new StaticResourceExtension();
			TranslateExtension translateExtension28 = new TranslateExtension();
			Label label59 = new Label();
			StaticResourceExtension staticResourceExtension266 = new StaticResourceExtension();
			BindingExtension bindingExtension46 = new BindingExtension();
			Label label60 = new Label();
			StaticResourceExtension staticResourceExtension267 = new StaticResourceExtension();
			BindingExtension bindingExtension47 = new BindingExtension();
			Label label61 = new Label();
			HorizontalStackLayout horizontalStackLayout2 = new HorizontalStackLayout();
			StaticResourceExtension staticResourceExtension268 = new StaticResourceExtension();
			Label label62 = new Label();
			StaticResourceExtension staticResourceExtension269 = new StaticResourceExtension();
			TranslateExtension translateExtension29 = new TranslateExtension();
			Label label63 = new Label();
			StaticResourceExtension staticResourceExtension270 = new StaticResourceExtension();
			BindingExtension bindingExtension48 = new BindingExtension();
			Label label64 = new Label();
			StaticResourceExtension staticResourceExtension271 = new StaticResourceExtension();
			BindingExtension bindingExtension49 = new BindingExtension();
			Label label65 = new Label();
			HorizontalStackLayout horizontalStackLayout3 = new HorizontalStackLayout();
			BindingExtension bindingExtension50 = new BindingExtension();
			StaticResourceExtension staticResourceExtension272 = new StaticResourceExtension();
			Label label66 = new Label();
			StaticResourceExtension staticResourceExtension273 = new StaticResourceExtension();
			TranslateExtension translateExtension30 = new TranslateExtension();
			Label label67 = new Label();
			StaticResourceExtension staticResourceExtension274 = new StaticResourceExtension();
			BindingExtension bindingExtension51 = new BindingExtension();
			Label label68 = new Label();
			StaticResourceExtension staticResourceExtension275 = new StaticResourceExtension();
			BindingExtension bindingExtension52 = new BindingExtension();
			Label label69 = new Label();
			HorizontalStackLayout horizontalStackLayout4 = new HorizontalStackLayout();
			BindingExtension bindingExtension53 = new BindingExtension();
			StaticResourceExtension staticResourceExtension276 = new StaticResourceExtension();
			Label label70 = new Label();
			StaticResourceExtension staticResourceExtension277 = new StaticResourceExtension();
			TranslateExtension translateExtension31 = new TranslateExtension();
			Label label71 = new Label();
			StaticResourceExtension staticResourceExtension278 = new StaticResourceExtension();
			BindingExtension bindingExtension54 = new BindingExtension();
			Label label72 = new Label();
			StaticResourceExtension staticResourceExtension279 = new StaticResourceExtension();
			BindingExtension bindingExtension55 = new BindingExtension();
			Label label73 = new Label();
			HorizontalStackLayout horizontalStackLayout5 = new HorizontalStackLayout();
			BindingExtension bindingExtension56 = new BindingExtension();
			StaticResourceExtension staticResourceExtension280 = new StaticResourceExtension();
			Label label74 = new Label();
			StaticResourceExtension staticResourceExtension281 = new StaticResourceExtension();
			TranslateExtension translateExtension32 = new TranslateExtension();
			Label label75 = new Label();
			StaticResourceExtension staticResourceExtension282 = new StaticResourceExtension();
			BindingExtension bindingExtension57 = new BindingExtension();
			Label label76 = new Label();
			StaticResourceExtension staticResourceExtension283 = new StaticResourceExtension();
			BindingExtension bindingExtension58 = new BindingExtension();
			Label label77 = new Label();
			HorizontalStackLayout horizontalStackLayout6 = new HorizontalStackLayout();
			BindingExtension bindingExtension59 = new BindingExtension();
			StaticResourceExtension staticResourceExtension284 = new StaticResourceExtension();
			Label label78 = new Label();
			StaticResourceExtension staticResourceExtension285 = new StaticResourceExtension();
			TranslateExtension translateExtension33 = new TranslateExtension();
			Label label79 = new Label();
			StaticResourceExtension staticResourceExtension286 = new StaticResourceExtension();
			BindingExtension bindingExtension60 = new BindingExtension();
			Label label80 = new Label();
			StaticResourceExtension staticResourceExtension287 = new StaticResourceExtension();
			BindingExtension bindingExtension61 = new BindingExtension();
			Label label81 = new Label();
			HorizontalStackLayout horizontalStackLayout7 = new HorizontalStackLayout();
			StaticResourceExtension staticResourceExtension288 = new StaticResourceExtension();
			Label label82 = new Label();
			StaticResourceExtension staticResourceExtension289 = new StaticResourceExtension();
			TranslateExtension translateExtension34 = new TranslateExtension();
			Label label83 = new Label();
			StaticResourceExtension staticResourceExtension290 = new StaticResourceExtension();
			BindingExtension bindingExtension62 = new BindingExtension();
			Label label84 = new Label();
			StaticResourceExtension staticResourceExtension291 = new StaticResourceExtension();
			BindingExtension bindingExtension63 = new BindingExtension();
			Label label85 = new Label();
			HorizontalStackLayout horizontalStackLayout8 = new HorizontalStackLayout();
			VerticalStackLayout verticalStackLayout15 = new VerticalStackLayout();
			Border border5 = new Border();
			NameScope nameScope956 = new NameScope();
			NameScope.SetNameScope(border5, nameScope956);
			verticalStackLayout15.transientNamescope = nameScope956;
			horizontalStackLayout.transientNamescope = nameScope956;
			label56.transientNamescope = nameScope956;
			label57.transientNamescope = nameScope956;
			horizontalStackLayout2.transientNamescope = nameScope956;
			label58.transientNamescope = nameScope956;
			label59.transientNamescope = nameScope956;
			label60.transientNamescope = nameScope956;
			label61.transientNamescope = nameScope956;
			horizontalStackLayout3.transientNamescope = nameScope956;
			label62.transientNamescope = nameScope956;
			label63.transientNamescope = nameScope956;
			label64.transientNamescope = nameScope956;
			label65.transientNamescope = nameScope956;
			horizontalStackLayout4.transientNamescope = nameScope956;
			((INameScope)nameScope956).RegisterName("FuelRow", (object)horizontalStackLayout4);
			if (horizontalStackLayout4.StyleId == null)
			{
				horizontalStackLayout4.StyleId = "FuelRow";
			}
			label66.transientNamescope = nameScope956;
			label67.transientNamescope = nameScope956;
			label68.transientNamescope = nameScope956;
			label69.transientNamescope = nameScope956;
			horizontalStackLayout5.transientNamescope = nameScope956;
			((INameScope)nameScope956).RegisterName("FuelConsumptionRow", (object)horizontalStackLayout5);
			if (horizontalStackLayout5.StyleId == null)
			{
				horizontalStackLayout5.StyleId = "FuelConsumptionRow";
			}
			label70.transientNamescope = nameScope956;
			label71.transientNamescope = nameScope956;
			label72.transientNamescope = nameScope956;
			label73.transientNamescope = nameScope956;
			horizontalStackLayout6.transientNamescope = nameScope956;
			((INameScope)nameScope956).RegisterName("EnergyRow", (object)horizontalStackLayout6);
			if (horizontalStackLayout6.StyleId == null)
			{
				horizontalStackLayout6.StyleId = "EnergyRow";
			}
			label74.transientNamescope = nameScope956;
			label75.transientNamescope = nameScope956;
			label76.transientNamescope = nameScope956;
			label77.transientNamescope = nameScope956;
			horizontalStackLayout7.transientNamescope = nameScope956;
			((INameScope)nameScope956).RegisterName("EnergyConsumptionRow", (object)horizontalStackLayout7);
			if (horizontalStackLayout7.StyleId == null)
			{
				horizontalStackLayout7.StyleId = "EnergyConsumptionRow";
			}
			label78.transientNamescope = nameScope956;
			label79.transientNamescope = nameScope956;
			label80.transientNamescope = nameScope956;
			label81.transientNamescope = nameScope956;
			horizontalStackLayout8.transientNamescope = nameScope956;
			label82.transientNamescope = nameScope956;
			label83.transientNamescope = nameScope956;
			label84.transientNamescope = nameScope956;
			label85.transientNamescope = nameScope956;
			border5.SetValue(View.MarginProperty, new Thickness(12.0, 6.0));
			staticResourceExtension261.Key = "MetricTileStyle";
			StaticResourceExtension staticResourceExtension292 = new StaticResourceExtension
			{
				Key = "MetricTileStyle"
			};
			XamlServiceProvider xamlServiceProvider161 = new XamlServiceProvider();
			Type? typeFromHandle135 = typeof(IProvideValueTarget);
			int length;
			object[] array134 = new object[(length = parentValues2.Length) + 1];
			Array.Copy(parentValues2, 0, array134, 1, length);
			array134[0] = border5;
			object obj194;
			xamlServiceProvider161.Add(typeFromHandle135, obj194 = new SimpleValueTargetProvider(array134, VisualElement.StyleProperty, new NameScope[6] { nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider161.Add(typeof(IReferenceProvider), obj194);
			xamlServiceProvider161.Add(typeof(IRootObjectProvider), obj194);
			xamlServiceProvider161.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(721, 43)));
			object obj195 = staticResourceExtension292.ProvideValue(xamlServiceProvider161);
			border5.SetValue(VisualElement.StyleProperty, (obj195 == null || !typeof(BindingBase).IsAssignableFrom(obj195.GetType())) ? obj195 : obj195);
			touchBehavior.LongPressCompleted += root2.TouchBehavior_LongPressCompleted;
			((ICollection<Behavior>)border5.GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)touchBehavior);
			verticalStackLayout15.SetValue(StackBase.SpacingProperty, 10.0);
			horizontalStackLayout.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension262.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension293 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider162 = new XamlServiceProvider();
			Type? typeFromHandle136 = typeof(IProvideValueTarget);
			int length2;
			object[] array135 = new object[(length2 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array135, 4, length2);
			array135[0] = label56;
			array135[1] = horizontalStackLayout;
			array135[2] = verticalStackLayout15;
			array135[3] = border5;
			object obj196;
			xamlServiceProvider162.Add(typeFromHandle136, obj196 = new SimpleValueTargetProvider(array135, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider162.Add(typeof(IReferenceProvider), obj196);
			xamlServiceProvider162.Add(typeof(IRootObjectProvider), obj196);
			xamlServiceProvider162.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(733, 40)));
			object obj197 = staticResourceExtension293.ProvideValue(xamlServiceProvider162);
			label56.SetValue(VisualElement.StyleProperty, (obj197 == null || !typeof(BindingBase).IsAssignableFrom(obj197.GetType())) ? obj197 : obj197);
			label56.SetValue(Label.TextProperty, "\ud83d\udcc5");
			horizontalStackLayout.Children.Add(label56);
			label57.SetValue(Label.FontAttributesProperty, FontAttributes.Bold);
			staticResourceExtension263.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension294 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider163 = new XamlServiceProvider();
			Type? typeFromHandle137 = typeof(IProvideValueTarget);
			int length3;
			object[] array136 = new object[(length3 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array136, 4, length3);
			array136[0] = label57;
			array136[1] = horizontalStackLayout;
			array136[2] = verticalStackLayout15;
			array136[3] = border5;
			object obj198;
			xamlServiceProvider163.Add(typeFromHandle137, obj198 = new SimpleValueTargetProvider(array136, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider163.Add(typeof(IReferenceProvider), obj198);
			xamlServiceProvider163.Add(typeof(IRootObjectProvider), obj198);
			xamlServiceProvider163.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(734, 62)));
			object obj199 = staticResourceExtension294.ProvideValue(xamlServiceProvider163);
			label57.SetValue(VisualElement.StyleProperty, (obj199 == null || !typeof(BindingBase).IsAssignableFrom(obj199.GetType())) ? obj199 : obj199);
			multiBinding.StringFormat = "{0:dd MMM yyyy}, {1:HH:mm} – {2:HH:mm}";
			bindingExtension43.Path = "StartedLocal";
			bindingExtension43.TypedBinding = new TypedBinding<DriveCycleV2, DateTime>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.StartedLocal, true) : default((DateTime, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "StartedLocal")
			});
			bindingExtension43.TypedBinding.Mode = bindingExtension43.Mode;
			bindingExtension43.TypedBinding.Converter = bindingExtension43.Converter;
			bindingExtension43.TypedBinding.ConverterParameter = bindingExtension43.ConverterParameter;
			bindingExtension43.TypedBinding.StringFormat = bindingExtension43.StringFormat;
			bindingExtension43.TypedBinding.Source = bindingExtension43.Source;
			bindingExtension43.TypedBinding.UpdateSourceEventName = bindingExtension43.UpdateSourceEventName;
			bindingExtension43.TypedBinding.FallbackValue = bindingExtension43.FallbackValue;
			bindingExtension43.TypedBinding.TargetNullValue = bindingExtension43.TargetNullValue;
			BindingBase typedBinding42 = bindingExtension43.TypedBinding;
			multiBinding.Bindings.Add(typedBinding42);
			bindingExtension44.Path = "StartedLocal";
			bindingExtension44.TypedBinding = new TypedBinding<DriveCycleV2, DateTime>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.StartedLocal, true) : default((DateTime, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "StartedLocal")
			});
			bindingExtension44.TypedBinding.Mode = bindingExtension44.Mode;
			bindingExtension44.TypedBinding.Converter = bindingExtension44.Converter;
			bindingExtension44.TypedBinding.ConverterParameter = bindingExtension44.ConverterParameter;
			bindingExtension44.TypedBinding.StringFormat = bindingExtension44.StringFormat;
			bindingExtension44.TypedBinding.Source = bindingExtension44.Source;
			bindingExtension44.TypedBinding.UpdateSourceEventName = bindingExtension44.UpdateSourceEventName;
			bindingExtension44.TypedBinding.FallbackValue = bindingExtension44.FallbackValue;
			bindingExtension44.TypedBinding.TargetNullValue = bindingExtension44.TargetNullValue;
			BindingBase typedBinding43 = bindingExtension44.TypedBinding;
			multiBinding.Bindings.Add(typedBinding43);
			bindingExtension45.Path = "FinishedLocal";
			bindingExtension45.TypedBinding = new TypedBinding<DriveCycleV2, DateTime>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.FinishedLocal, true) : default((DateTime, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "FinishedLocal")
			});
			bindingExtension45.TypedBinding.Mode = bindingExtension45.Mode;
			bindingExtension45.TypedBinding.Converter = bindingExtension45.Converter;
			bindingExtension45.TypedBinding.ConverterParameter = bindingExtension45.ConverterParameter;
			bindingExtension45.TypedBinding.StringFormat = bindingExtension45.StringFormat;
			bindingExtension45.TypedBinding.Source = bindingExtension45.Source;
			bindingExtension45.TypedBinding.UpdateSourceEventName = bindingExtension45.UpdateSourceEventName;
			bindingExtension45.TypedBinding.FallbackValue = bindingExtension45.FallbackValue;
			bindingExtension45.TypedBinding.TargetNullValue = bindingExtension45.TargetNullValue;
			BindingBase typedBinding44 = bindingExtension45.TypedBinding;
			multiBinding.Bindings.Add(typedBinding44);
			label57.SetBinding(Label.TextProperty, multiBinding);
			horizontalStackLayout.Children.Add(label57);
			verticalStackLayout15.Children.Add(horizontalStackLayout);
			horizontalStackLayout2.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension264.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension295 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider164 = new XamlServiceProvider();
			Type? typeFromHandle138 = typeof(IProvideValueTarget);
			int length4;
			object[] array137 = new object[(length4 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array137, 4, length4);
			array137[0] = label58;
			array137[1] = horizontalStackLayout2;
			array137[2] = verticalStackLayout15;
			array137[3] = border5;
			object obj200;
			xamlServiceProvider164.Add(typeFromHandle138, obj200 = new SimpleValueTargetProvider(array137, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider164.Add(typeof(IReferenceProvider), obj200);
			xamlServiceProvider164.Add(typeof(IRootObjectProvider), obj200);
			xamlServiceProvider164.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(748, 37)));
			object obj201 = staticResourceExtension295.ProvideValue(xamlServiceProvider164);
			label58.SetValue(VisualElement.StyleProperty, (obj201 == null || !typeof(BindingBase).IsAssignableFrom(obj201.GetType())) ? obj201 : obj201);
			label58.SetValue(Label.TextProperty, "\ud83d\ude97");
			label58.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout2.Children.Add(label58);
			staticResourceExtension265.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension296 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider165 = new XamlServiceProvider();
			Type? typeFromHandle139 = typeof(IProvideValueTarget);
			int length5;
			object[] array138 = new object[(length5 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array138, 4, length5);
			array138[0] = label59;
			array138[1] = horizontalStackLayout2;
			array138[2] = verticalStackLayout15;
			array138[3] = border5;
			object obj202;
			xamlServiceProvider165.Add(typeFromHandle139, obj202 = new SimpleValueTargetProvider(array138, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider165.Add(typeof(IReferenceProvider), obj202);
			xamlServiceProvider165.Add(typeof(IRootObjectProvider), obj202);
			xamlServiceProvider165.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(752, 37)));
			object obj203 = staticResourceExtension296.ProvideValue(xamlServiceProvider165);
			label59.SetValue(VisualElement.StyleProperty, (obj203 == null || !typeof(BindingBase).IsAssignableFrom(obj203.GetType())) ? obj203 : obj203);
			translateExtension28.Text = "TripsPage_Distance";
			BindingBase binding47 = ((IMarkupExtension<BindingBase>)translateExtension28).ProvideValue((IServiceProvider)null);
			label59.SetBinding(Label.TextProperty, binding47);
			label59.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout2.Children.Add(label59);
			staticResourceExtension266.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension297 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider166 = new XamlServiceProvider();
			Type? typeFromHandle140 = typeof(IProvideValueTarget);
			int length6;
			object[] array139 = new object[(length6 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array139, 4, length6);
			array139[0] = label60;
			array139[1] = horizontalStackLayout2;
			array139[2] = verticalStackLayout15;
			array139[3] = border5;
			object obj204;
			xamlServiceProvider166.Add(typeFromHandle140, obj204 = new SimpleValueTargetProvider(array139, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider166.Add(typeof(IReferenceProvider), obj204);
			xamlServiceProvider166.Add(typeof(IRootObjectProvider), obj204);
			xamlServiceProvider166.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(755, 40)));
			object obj205 = staticResourceExtension297.ProvideValue(xamlServiceProvider166);
			label60.SetValue(VisualElement.StyleProperty, (obj205 == null || !typeof(BindingBase).IsAssignableFrom(obj205.GetType())) ? obj205 : obj205);
			bindingExtension46.StringFormat = "{0:0.##}";
			bindingExtension46.Path = "DistanceTotal";
			bindingExtension46.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.DistanceTotal, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "DistanceTotal")
			});
			bindingExtension46.TypedBinding.Mode = bindingExtension46.Mode;
			bindingExtension46.TypedBinding.Converter = bindingExtension46.Converter;
			bindingExtension46.TypedBinding.ConverterParameter = bindingExtension46.ConverterParameter;
			bindingExtension46.TypedBinding.StringFormat = bindingExtension46.StringFormat;
			bindingExtension46.TypedBinding.Source = bindingExtension46.Source;
			bindingExtension46.TypedBinding.UpdateSourceEventName = bindingExtension46.UpdateSourceEventName;
			bindingExtension46.TypedBinding.FallbackValue = bindingExtension46.FallbackValue;
			bindingExtension46.TypedBinding.TargetNullValue = bindingExtension46.TargetNullValue;
			BindingBase typedBinding45 = bindingExtension46.TypedBinding;
			label60.SetBinding(Label.TextProperty, typedBinding45);
			horizontalStackLayout2.Children.Add(label60);
			staticResourceExtension267.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension298 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider167 = new XamlServiceProvider();
			Type? typeFromHandle141 = typeof(IProvideValueTarget);
			int length7;
			object[] array140 = new object[(length7 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array140, 4, length7);
			array140[0] = label61;
			array140[1] = horizontalStackLayout2;
			array140[2] = verticalStackLayout15;
			array140[3] = border5;
			object obj206;
			xamlServiceProvider167.Add(typeFromHandle141, obj206 = new SimpleValueTargetProvider(array140, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider167.Add(typeof(IReferenceProvider), obj206);
			xamlServiceProvider167.Add(typeof(IRootObjectProvider), obj206);
			xamlServiceProvider167.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(757, 37)));
			object obj207 = staticResourceExtension298.ProvideValue(xamlServiceProvider167);
			label61.SetValue(VisualElement.StyleProperty, (obj207 == null || !typeof(BindingBase).IsAssignableFrom(obj207.GetType())) ? obj207 : obj207);
			bindingExtension47.Path = "DistanceUnit";
			bindingExtension47.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.DistanceUnit, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "DistanceUnit")
			});
			bindingExtension47.TypedBinding.Mode = bindingExtension47.Mode;
			bindingExtension47.TypedBinding.Converter = bindingExtension47.Converter;
			bindingExtension47.TypedBinding.ConverterParameter = bindingExtension47.ConverterParameter;
			bindingExtension47.TypedBinding.StringFormat = bindingExtension47.StringFormat;
			bindingExtension47.TypedBinding.Source = bindingExtension47.Source;
			bindingExtension47.TypedBinding.UpdateSourceEventName = bindingExtension47.UpdateSourceEventName;
			bindingExtension47.TypedBinding.FallbackValue = bindingExtension47.FallbackValue;
			bindingExtension47.TypedBinding.TargetNullValue = bindingExtension47.TargetNullValue;
			BindingBase typedBinding46 = bindingExtension47.TypedBinding;
			label61.SetBinding(Label.TextProperty, typedBinding46);
			label61.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout2.Children.Add(label61);
			verticalStackLayout15.Children.Add(horizontalStackLayout2);
			horizontalStackLayout3.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension268.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension299 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider168 = new XamlServiceProvider();
			Type? typeFromHandle142 = typeof(IProvideValueTarget);
			int length8;
			object[] array141 = new object[(length8 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array141, 4, length8);
			array141[0] = label62;
			array141[1] = horizontalStackLayout3;
			array141[2] = verticalStackLayout15;
			array141[3] = border5;
			object obj208;
			xamlServiceProvider168.Add(typeFromHandle142, obj208 = new SimpleValueTargetProvider(array141, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider168.Add(typeof(IReferenceProvider), obj208);
			xamlServiceProvider168.Add(typeof(IRootObjectProvider), obj208);
			xamlServiceProvider168.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(765, 37)));
			object obj209 = staticResourceExtension299.ProvideValue(xamlServiceProvider168);
			label62.SetValue(VisualElement.StyleProperty, (obj209 == null || !typeof(BindingBase).IsAssignableFrom(obj209.GetType())) ? obj209 : obj209);
			label62.SetValue(Label.TextProperty, "\ud83d\udd52");
			label62.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout3.Children.Add(label62);
			staticResourceExtension269.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension300 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider169 = new XamlServiceProvider();
			Type? typeFromHandle143 = typeof(IProvideValueTarget);
			int length9;
			object[] array142 = new object[(length9 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array142, 4, length9);
			array142[0] = label63;
			array142[1] = horizontalStackLayout3;
			array142[2] = verticalStackLayout15;
			array142[3] = border5;
			object obj210;
			xamlServiceProvider169.Add(typeFromHandle143, obj210 = new SimpleValueTargetProvider(array142, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider169.Add(typeof(IReferenceProvider), obj210);
			xamlServiceProvider169.Add(typeof(IRootObjectProvider), obj210);
			xamlServiceProvider169.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(769, 37)));
			object obj211 = staticResourceExtension300.ProvideValue(xamlServiceProvider169);
			label63.SetValue(VisualElement.StyleProperty, (obj211 == null || !typeof(BindingBase).IsAssignableFrom(obj211.GetType())) ? obj211 : obj211);
			translateExtension29.Text = "TripsPage_AvgSpeed";
			BindingBase binding48 = ((IMarkupExtension<BindingBase>)translateExtension29).ProvideValue((IServiceProvider)null);
			label63.SetBinding(Label.TextProperty, binding48);
			label63.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout3.Children.Add(label63);
			staticResourceExtension270.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension301 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider170 = new XamlServiceProvider();
			Type? typeFromHandle144 = typeof(IProvideValueTarget);
			int length10;
			object[] array143 = new object[(length10 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array143, 4, length10);
			array143[0] = label64;
			array143[1] = horizontalStackLayout3;
			array143[2] = verticalStackLayout15;
			array143[3] = border5;
			object obj212;
			xamlServiceProvider170.Add(typeFromHandle144, obj212 = new SimpleValueTargetProvider(array143, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider170.Add(typeof(IReferenceProvider), obj212);
			xamlServiceProvider170.Add(typeof(IRootObjectProvider), obj212);
			xamlServiceProvider170.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(772, 40)));
			object obj213 = staticResourceExtension301.ProvideValue(xamlServiceProvider170);
			label64.SetValue(VisualElement.StyleProperty, (obj213 == null || !typeof(BindingBase).IsAssignableFrom(obj213.GetType())) ? obj213 : obj213);
			bindingExtension48.StringFormat = "{0:0.##}";
			bindingExtension48.Path = "AvgDrivingSpeed";
			bindingExtension48.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.AvgDrivingSpeed, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "AvgDrivingSpeed")
			});
			bindingExtension48.TypedBinding.Mode = bindingExtension48.Mode;
			bindingExtension48.TypedBinding.Converter = bindingExtension48.Converter;
			bindingExtension48.TypedBinding.ConverterParameter = bindingExtension48.ConverterParameter;
			bindingExtension48.TypedBinding.StringFormat = bindingExtension48.StringFormat;
			bindingExtension48.TypedBinding.Source = bindingExtension48.Source;
			bindingExtension48.TypedBinding.UpdateSourceEventName = bindingExtension48.UpdateSourceEventName;
			bindingExtension48.TypedBinding.FallbackValue = bindingExtension48.FallbackValue;
			bindingExtension48.TypedBinding.TargetNullValue = bindingExtension48.TargetNullValue;
			BindingBase typedBinding47 = bindingExtension48.TypedBinding;
			label64.SetBinding(Label.TextProperty, typedBinding47);
			horizontalStackLayout3.Children.Add(label64);
			staticResourceExtension271.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension302 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider171 = new XamlServiceProvider();
			Type? typeFromHandle145 = typeof(IProvideValueTarget);
			int length11;
			object[] array144 = new object[(length11 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array144, 4, length11);
			array144[0] = label65;
			array144[1] = horizontalStackLayout3;
			array144[2] = verticalStackLayout15;
			array144[3] = border5;
			object obj214;
			xamlServiceProvider171.Add(typeFromHandle145, obj214 = new SimpleValueTargetProvider(array144, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider171.Add(typeof(IReferenceProvider), obj214);
			xamlServiceProvider171.Add(typeof(IRootObjectProvider), obj214);
			xamlServiceProvider171.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(774, 37)));
			object obj215 = staticResourceExtension302.ProvideValue(xamlServiceProvider171);
			label65.SetValue(VisualElement.StyleProperty, (obj215 == null || !typeof(BindingBase).IsAssignableFrom(obj215.GetType())) ? obj215 : obj215);
			bindingExtension49.Path = "AvgSpeedUnit";
			bindingExtension49.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.AvgSpeedUnit, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "AvgSpeedUnit")
			});
			bindingExtension49.TypedBinding.Mode = bindingExtension49.Mode;
			bindingExtension49.TypedBinding.Converter = bindingExtension49.Converter;
			bindingExtension49.TypedBinding.ConverterParameter = bindingExtension49.ConverterParameter;
			bindingExtension49.TypedBinding.StringFormat = bindingExtension49.StringFormat;
			bindingExtension49.TypedBinding.Source = bindingExtension49.Source;
			bindingExtension49.TypedBinding.UpdateSourceEventName = bindingExtension49.UpdateSourceEventName;
			bindingExtension49.TypedBinding.FallbackValue = bindingExtension49.FallbackValue;
			bindingExtension49.TypedBinding.TargetNullValue = bindingExtension49.TargetNullValue;
			BindingBase typedBinding48 = bindingExtension49.TypedBinding;
			label65.SetBinding(Label.TextProperty, typedBinding48);
			label65.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout3.Children.Add(label65);
			verticalStackLayout15.Children.Add(horizontalStackLayout3);
			bindingExtension50.Path = "HasFuelUsed";
			bindingExtension50.TypedBinding = new TypedBinding<DriveCycleV2, bool>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.HasFuelUsed, true) : default((bool, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "HasFuelUsed")
			});
			bindingExtension50.TypedBinding.Mode = bindingExtension50.Mode;
			bindingExtension50.TypedBinding.Converter = bindingExtension50.Converter;
			bindingExtension50.TypedBinding.ConverterParameter = bindingExtension50.ConverterParameter;
			bindingExtension50.TypedBinding.StringFormat = bindingExtension50.StringFormat;
			bindingExtension50.TypedBinding.Source = bindingExtension50.Source;
			bindingExtension50.TypedBinding.UpdateSourceEventName = bindingExtension50.UpdateSourceEventName;
			bindingExtension50.TypedBinding.FallbackValue = bindingExtension50.FallbackValue;
			bindingExtension50.TypedBinding.TargetNullValue = bindingExtension50.TargetNullValue;
			BindingBase typedBinding49 = bindingExtension50.TypedBinding;
			horizontalStackLayout4.SetBinding(VisualElement.IsVisibleProperty, typedBinding49);
			horizontalStackLayout4.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension272.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension303 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider172 = new XamlServiceProvider();
			Type? typeFromHandle146 = typeof(IProvideValueTarget);
			int length12;
			object[] array145 = new object[(length12 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array145, 4, length12);
			array145[0] = label66;
			array145[1] = horizontalStackLayout4;
			array145[2] = verticalStackLayout15;
			array145[3] = border5;
			object obj216;
			xamlServiceProvider172.Add(typeFromHandle146, obj216 = new SimpleValueTargetProvider(array145, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider172.Add(typeof(IReferenceProvider), obj216);
			xamlServiceProvider172.Add(typeof(IRootObjectProvider), obj216);
			xamlServiceProvider172.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(786, 37)));
			object obj217 = staticResourceExtension303.ProvideValue(xamlServiceProvider172);
			label66.SetValue(VisualElement.StyleProperty, (obj217 == null || !typeof(BindingBase).IsAssignableFrom(obj217.GetType())) ? obj217 : obj217);
			label66.SetValue(Label.TextProperty, "⛽");
			label66.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout4.Children.Add(label66);
			staticResourceExtension273.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension304 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider173 = new XamlServiceProvider();
			Type? typeFromHandle147 = typeof(IProvideValueTarget);
			int length13;
			object[] array146 = new object[(length13 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array146, 4, length13);
			array146[0] = label67;
			array146[1] = horizontalStackLayout4;
			array146[2] = verticalStackLayout15;
			array146[3] = border5;
			object obj218;
			xamlServiceProvider173.Add(typeFromHandle147, obj218 = new SimpleValueTargetProvider(array146, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider173.Add(typeof(IReferenceProvider), obj218);
			xamlServiceProvider173.Add(typeof(IRootObjectProvider), obj218);
			xamlServiceProvider173.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(790, 37)));
			object obj219 = staticResourceExtension304.ProvideValue(xamlServiceProvider173);
			label67.SetValue(VisualElement.StyleProperty, (obj219 == null || !typeof(BindingBase).IsAssignableFrom(obj219.GetType())) ? obj219 : obj219);
			translateExtension30.Text = "TripsPage_Costs_Fuel";
			BindingBase binding49 = ((IMarkupExtension<BindingBase>)translateExtension30).ProvideValue((IServiceProvider)null);
			label67.SetBinding(Label.TextProperty, binding49);
			label67.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout4.Children.Add(label67);
			staticResourceExtension274.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension305 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider174 = new XamlServiceProvider();
			Type? typeFromHandle148 = typeof(IProvideValueTarget);
			int length14;
			object[] array147 = new object[(length14 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array147, 4, length14);
			array147[0] = label68;
			array147[1] = horizontalStackLayout4;
			array147[2] = verticalStackLayout15;
			array147[3] = border5;
			object obj220;
			xamlServiceProvider174.Add(typeFromHandle148, obj220 = new SimpleValueTargetProvider(array147, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider174.Add(typeof(IReferenceProvider), obj220);
			xamlServiceProvider174.Add(typeof(IRootObjectProvider), obj220);
			xamlServiceProvider174.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(793, 40)));
			object obj221 = staticResourceExtension305.ProvideValue(xamlServiceProvider174);
			label68.SetValue(VisualElement.StyleProperty, (obj221 == null || !typeof(BindingBase).IsAssignableFrom(obj221.GetType())) ? obj221 : obj221);
			bindingExtension51.StringFormat = "{0:0.###}";
			bindingExtension51.Path = "FuelUsed";
			bindingExtension51.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.FuelUsed, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "FuelUsed")
			});
			bindingExtension51.TypedBinding.Mode = bindingExtension51.Mode;
			bindingExtension51.TypedBinding.Converter = bindingExtension51.Converter;
			bindingExtension51.TypedBinding.ConverterParameter = bindingExtension51.ConverterParameter;
			bindingExtension51.TypedBinding.StringFormat = bindingExtension51.StringFormat;
			bindingExtension51.TypedBinding.Source = bindingExtension51.Source;
			bindingExtension51.TypedBinding.UpdateSourceEventName = bindingExtension51.UpdateSourceEventName;
			bindingExtension51.TypedBinding.FallbackValue = bindingExtension51.FallbackValue;
			bindingExtension51.TypedBinding.TargetNullValue = bindingExtension51.TargetNullValue;
			BindingBase typedBinding50 = bindingExtension51.TypedBinding;
			label68.SetBinding(Label.TextProperty, typedBinding50);
			horizontalStackLayout4.Children.Add(label68);
			staticResourceExtension275.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension306 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider175 = new XamlServiceProvider();
			Type? typeFromHandle149 = typeof(IProvideValueTarget);
			int length15;
			object[] array148 = new object[(length15 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array148, 4, length15);
			array148[0] = label69;
			array148[1] = horizontalStackLayout4;
			array148[2] = verticalStackLayout15;
			array148[3] = border5;
			object obj222;
			xamlServiceProvider175.Add(typeFromHandle149, obj222 = new SimpleValueTargetProvider(array148, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider175.Add(typeof(IReferenceProvider), obj222);
			xamlServiceProvider175.Add(typeof(IRootObjectProvider), obj222);
			xamlServiceProvider175.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(795, 37)));
			object obj223 = staticResourceExtension306.ProvideValue(xamlServiceProvider175);
			label69.SetValue(VisualElement.StyleProperty, (obj223 == null || !typeof(BindingBase).IsAssignableFrom(obj223.GetType())) ? obj223 : obj223);
			bindingExtension52.Path = "FuelUsedUnit";
			bindingExtension52.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.FuelUsedUnit, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "FuelUsedUnit")
			});
			bindingExtension52.TypedBinding.Mode = bindingExtension52.Mode;
			bindingExtension52.TypedBinding.Converter = bindingExtension52.Converter;
			bindingExtension52.TypedBinding.ConverterParameter = bindingExtension52.ConverterParameter;
			bindingExtension52.TypedBinding.StringFormat = bindingExtension52.StringFormat;
			bindingExtension52.TypedBinding.Source = bindingExtension52.Source;
			bindingExtension52.TypedBinding.UpdateSourceEventName = bindingExtension52.UpdateSourceEventName;
			bindingExtension52.TypedBinding.FallbackValue = bindingExtension52.FallbackValue;
			bindingExtension52.TypedBinding.TargetNullValue = bindingExtension52.TargetNullValue;
			BindingBase typedBinding51 = bindingExtension52.TypedBinding;
			label69.SetBinding(Label.TextProperty, typedBinding51);
			label69.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout4.Children.Add(label69);
			verticalStackLayout15.Children.Add(horizontalStackLayout4);
			bindingExtension53.Path = "HasFuelUsed";
			bindingExtension53.TypedBinding = new TypedBinding<DriveCycleV2, bool>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.HasFuelUsed, true) : default((bool, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "HasFuelUsed")
			});
			bindingExtension53.TypedBinding.Mode = bindingExtension53.Mode;
			bindingExtension53.TypedBinding.Converter = bindingExtension53.Converter;
			bindingExtension53.TypedBinding.ConverterParameter = bindingExtension53.ConverterParameter;
			bindingExtension53.TypedBinding.StringFormat = bindingExtension53.StringFormat;
			bindingExtension53.TypedBinding.Source = bindingExtension53.Source;
			bindingExtension53.TypedBinding.UpdateSourceEventName = bindingExtension53.UpdateSourceEventName;
			bindingExtension53.TypedBinding.FallbackValue = bindingExtension53.FallbackValue;
			bindingExtension53.TypedBinding.TargetNullValue = bindingExtension53.TargetNullValue;
			BindingBase typedBinding52 = bindingExtension53.TypedBinding;
			horizontalStackLayout5.SetBinding(VisualElement.IsVisibleProperty, typedBinding52);
			horizontalStackLayout5.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension276.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension307 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider176 = new XamlServiceProvider();
			Type? typeFromHandle150 = typeof(IProvideValueTarget);
			int length16;
			object[] array149 = new object[(length16 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array149, 4, length16);
			array149[0] = label70;
			array149[1] = horizontalStackLayout5;
			array149[2] = verticalStackLayout15;
			array149[3] = border5;
			object obj224;
			xamlServiceProvider176.Add(typeFromHandle150, obj224 = new SimpleValueTargetProvider(array149, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider176.Add(typeof(IReferenceProvider), obj224);
			xamlServiceProvider176.Add(typeof(IRootObjectProvider), obj224);
			xamlServiceProvider176.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(805, 37)));
			object obj225 = staticResourceExtension307.ProvideValue(xamlServiceProvider176);
			label70.SetValue(VisualElement.StyleProperty, (obj225 == null || !typeof(BindingBase).IsAssignableFrom(obj225.GetType())) ? obj225 : obj225);
			label70.SetValue(Label.TextProperty, "\ud83d\udcc9");
			label70.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout5.Children.Add(label70);
			staticResourceExtension277.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension308 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider177 = new XamlServiceProvider();
			Type? typeFromHandle151 = typeof(IProvideValueTarget);
			int length17;
			object[] array150 = new object[(length17 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array150, 4, length17);
			array150[0] = label71;
			array150[1] = horizontalStackLayout5;
			array150[2] = verticalStackLayout15;
			array150[3] = border5;
			object obj226;
			xamlServiceProvider177.Add(typeFromHandle151, obj226 = new SimpleValueTargetProvider(array150, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider177.Add(typeof(IReferenceProvider), obj226);
			xamlServiceProvider177.Add(typeof(IRootObjectProvider), obj226);
			xamlServiceProvider177.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(809, 37)));
			object obj227 = staticResourceExtension308.ProvideValue(xamlServiceProvider177);
			label71.SetValue(VisualElement.StyleProperty, (obj227 == null || !typeof(BindingBase).IsAssignableFrom(obj227.GetType())) ? obj227 : obj227);
			translateExtension31.Text = "TripsPage_Consumption";
			BindingBase binding50 = ((IMarkupExtension<BindingBase>)translateExtension31).ProvideValue((IServiceProvider)null);
			label71.SetBinding(Label.TextProperty, binding50);
			label71.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout5.Children.Add(label71);
			staticResourceExtension278.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension309 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider178 = new XamlServiceProvider();
			Type? typeFromHandle152 = typeof(IProvideValueTarget);
			int length18;
			object[] array151 = new object[(length18 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array151, 4, length18);
			array151[0] = label72;
			array151[1] = horizontalStackLayout5;
			array151[2] = verticalStackLayout15;
			array151[3] = border5;
			object obj228;
			xamlServiceProvider178.Add(typeFromHandle152, obj228 = new SimpleValueTargetProvider(array151, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider178.Add(typeof(IReferenceProvider), obj228);
			xamlServiceProvider178.Add(typeof(IRootObjectProvider), obj228);
			xamlServiceProvider178.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(812, 40)));
			object obj229 = staticResourceExtension309.ProvideValue(xamlServiceProvider178);
			label72.SetValue(VisualElement.StyleProperty, (obj229 == null || !typeof(BindingBase).IsAssignableFrom(obj229.GetType())) ? obj229 : obj229);
			bindingExtension54.StringFormat = "{0:0.##}";
			bindingExtension54.Path = "AvgFuelConsumption";
			bindingExtension54.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.AvgFuelConsumption, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "AvgFuelConsumption")
			});
			bindingExtension54.TypedBinding.Mode = bindingExtension54.Mode;
			bindingExtension54.TypedBinding.Converter = bindingExtension54.Converter;
			bindingExtension54.TypedBinding.ConverterParameter = bindingExtension54.ConverterParameter;
			bindingExtension54.TypedBinding.StringFormat = bindingExtension54.StringFormat;
			bindingExtension54.TypedBinding.Source = bindingExtension54.Source;
			bindingExtension54.TypedBinding.UpdateSourceEventName = bindingExtension54.UpdateSourceEventName;
			bindingExtension54.TypedBinding.FallbackValue = bindingExtension54.FallbackValue;
			bindingExtension54.TypedBinding.TargetNullValue = bindingExtension54.TargetNullValue;
			BindingBase typedBinding53 = bindingExtension54.TypedBinding;
			label72.SetBinding(Label.TextProperty, typedBinding53);
			horizontalStackLayout5.Children.Add(label72);
			staticResourceExtension279.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension310 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider179 = new XamlServiceProvider();
			Type? typeFromHandle153 = typeof(IProvideValueTarget);
			int length19;
			object[] array152 = new object[(length19 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array152, 4, length19);
			array152[0] = label73;
			array152[1] = horizontalStackLayout5;
			array152[2] = verticalStackLayout15;
			array152[3] = border5;
			object obj230;
			xamlServiceProvider179.Add(typeFromHandle153, obj230 = new SimpleValueTargetProvider(array152, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider179.Add(typeof(IReferenceProvider), obj230);
			xamlServiceProvider179.Add(typeof(IRootObjectProvider), obj230);
			xamlServiceProvider179.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(814, 37)));
			object obj231 = staticResourceExtension310.ProvideValue(xamlServiceProvider179);
			label73.SetValue(VisualElement.StyleProperty, (obj231 == null || !typeof(BindingBase).IsAssignableFrom(obj231.GetType())) ? obj231 : obj231);
			bindingExtension55.Path = "AvgFuelConsumptionUnit";
			bindingExtension55.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.AvgFuelConsumptionUnit, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "AvgFuelConsumptionUnit")
			});
			bindingExtension55.TypedBinding.Mode = bindingExtension55.Mode;
			bindingExtension55.TypedBinding.Converter = bindingExtension55.Converter;
			bindingExtension55.TypedBinding.ConverterParameter = bindingExtension55.ConverterParameter;
			bindingExtension55.TypedBinding.StringFormat = bindingExtension55.StringFormat;
			bindingExtension55.TypedBinding.Source = bindingExtension55.Source;
			bindingExtension55.TypedBinding.UpdateSourceEventName = bindingExtension55.UpdateSourceEventName;
			bindingExtension55.TypedBinding.FallbackValue = bindingExtension55.FallbackValue;
			bindingExtension55.TypedBinding.TargetNullValue = bindingExtension55.TargetNullValue;
			BindingBase typedBinding54 = bindingExtension55.TypedBinding;
			label73.SetBinding(Label.TextProperty, typedBinding54);
			label73.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout5.Children.Add(label73);
			verticalStackLayout15.Children.Add(horizontalStackLayout5);
			bindingExtension56.Path = "HasEnergyUsed";
			bindingExtension56.TypedBinding = new TypedBinding<DriveCycleV2, bool>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.HasEnergyUsed, true) : default((bool, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "HasEnergyUsed")
			});
			bindingExtension56.TypedBinding.Mode = bindingExtension56.Mode;
			bindingExtension56.TypedBinding.Converter = bindingExtension56.Converter;
			bindingExtension56.TypedBinding.ConverterParameter = bindingExtension56.ConverterParameter;
			bindingExtension56.TypedBinding.StringFormat = bindingExtension56.StringFormat;
			bindingExtension56.TypedBinding.Source = bindingExtension56.Source;
			bindingExtension56.TypedBinding.UpdateSourceEventName = bindingExtension56.UpdateSourceEventName;
			bindingExtension56.TypedBinding.FallbackValue = bindingExtension56.FallbackValue;
			bindingExtension56.TypedBinding.TargetNullValue = bindingExtension56.TargetNullValue;
			BindingBase typedBinding55 = bindingExtension56.TypedBinding;
			horizontalStackLayout6.SetBinding(VisualElement.IsVisibleProperty, typedBinding55);
			horizontalStackLayout6.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension280.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension311 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider180 = new XamlServiceProvider();
			Type? typeFromHandle154 = typeof(IProvideValueTarget);
			int length20;
			object[] array153 = new object[(length20 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array153, 4, length20);
			array153[0] = label74;
			array153[1] = horizontalStackLayout6;
			array153[2] = verticalStackLayout15;
			array153[3] = border5;
			object obj232;
			xamlServiceProvider180.Add(typeFromHandle154, obj232 = new SimpleValueTargetProvider(array153, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider180.Add(typeof(IReferenceProvider), obj232);
			xamlServiceProvider180.Add(typeof(IRootObjectProvider), obj232);
			xamlServiceProvider180.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(825, 37)));
			object obj233 = staticResourceExtension311.ProvideValue(xamlServiceProvider180);
			label74.SetValue(VisualElement.StyleProperty, (obj233 == null || !typeof(BindingBase).IsAssignableFrom(obj233.GetType())) ? obj233 : obj233);
			label74.SetValue(Label.TextProperty, "\ud83d\udd0c");
			label74.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout6.Children.Add(label74);
			staticResourceExtension281.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension312 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider181 = new XamlServiceProvider();
			Type? typeFromHandle155 = typeof(IProvideValueTarget);
			int length21;
			object[] array154 = new object[(length21 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array154, 4, length21);
			array154[0] = label75;
			array154[1] = horizontalStackLayout6;
			array154[2] = verticalStackLayout15;
			array154[3] = border5;
			object obj234;
			xamlServiceProvider181.Add(typeFromHandle155, obj234 = new SimpleValueTargetProvider(array154, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider181.Add(typeof(IReferenceProvider), obj234);
			xamlServiceProvider181.Add(typeof(IRootObjectProvider), obj234);
			xamlServiceProvider181.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(829, 37)));
			object obj235 = staticResourceExtension312.ProvideValue(xamlServiceProvider181);
			label75.SetValue(VisualElement.StyleProperty, (obj235 == null || !typeof(BindingBase).IsAssignableFrom(obj235.GetType())) ? obj235 : obj235);
			translateExtension32.Text = "TripsPage_Costs_EV";
			BindingBase binding51 = ((IMarkupExtension<BindingBase>)translateExtension32).ProvideValue((IServiceProvider)null);
			label75.SetBinding(Label.TextProperty, binding51);
			label75.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout6.Children.Add(label75);
			staticResourceExtension282.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension313 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider182 = new XamlServiceProvider();
			Type? typeFromHandle156 = typeof(IProvideValueTarget);
			int length22;
			object[] array155 = new object[(length22 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array155, 4, length22);
			array155[0] = label76;
			array155[1] = horizontalStackLayout6;
			array155[2] = verticalStackLayout15;
			array155[3] = border5;
			object obj236;
			xamlServiceProvider182.Add(typeFromHandle156, obj236 = new SimpleValueTargetProvider(array155, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider182.Add(typeof(IReferenceProvider), obj236);
			xamlServiceProvider182.Add(typeof(IRootObjectProvider), obj236);
			xamlServiceProvider182.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(832, 40)));
			object obj237 = staticResourceExtension313.ProvideValue(xamlServiceProvider182);
			label76.SetValue(VisualElement.StyleProperty, (obj237 == null || !typeof(BindingBase).IsAssignableFrom(obj237.GetType())) ? obj237 : obj237);
			bindingExtension57.StringFormat = "{0:0.##}";
			bindingExtension57.Path = "EnergyUsed_kWh";
			bindingExtension57.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.EnergyUsed_kWh, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "EnergyUsed_kWh")
			});
			bindingExtension57.TypedBinding.Mode = bindingExtension57.Mode;
			bindingExtension57.TypedBinding.Converter = bindingExtension57.Converter;
			bindingExtension57.TypedBinding.ConverterParameter = bindingExtension57.ConverterParameter;
			bindingExtension57.TypedBinding.StringFormat = bindingExtension57.StringFormat;
			bindingExtension57.TypedBinding.Source = bindingExtension57.Source;
			bindingExtension57.TypedBinding.UpdateSourceEventName = bindingExtension57.UpdateSourceEventName;
			bindingExtension57.TypedBinding.FallbackValue = bindingExtension57.FallbackValue;
			bindingExtension57.TypedBinding.TargetNullValue = bindingExtension57.TargetNullValue;
			BindingBase typedBinding56 = bindingExtension57.TypedBinding;
			label76.SetBinding(Label.TextProperty, typedBinding56);
			horizontalStackLayout6.Children.Add(label76);
			staticResourceExtension283.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension314 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider183 = new XamlServiceProvider();
			Type? typeFromHandle157 = typeof(IProvideValueTarget);
			int length23;
			object[] array156 = new object[(length23 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array156, 4, length23);
			array156[0] = label77;
			array156[1] = horizontalStackLayout6;
			array156[2] = verticalStackLayout15;
			array156[3] = border5;
			object obj238;
			xamlServiceProvider183.Add(typeFromHandle157, obj238 = new SimpleValueTargetProvider(array156, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider183.Add(typeof(IReferenceProvider), obj238);
			xamlServiceProvider183.Add(typeof(IRootObjectProvider), obj238);
			xamlServiceProvider183.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(834, 37)));
			object obj239 = staticResourceExtension314.ProvideValue(xamlServiceProvider183);
			label77.SetValue(VisualElement.StyleProperty, (obj239 == null || !typeof(BindingBase).IsAssignableFrom(obj239.GetType())) ? obj239 : obj239);
			bindingExtension58.Path = "EnergyUsedUnit";
			bindingExtension58.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.EnergyUsedUnit, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "EnergyUsedUnit")
			});
			bindingExtension58.TypedBinding.Mode = bindingExtension58.Mode;
			bindingExtension58.TypedBinding.Converter = bindingExtension58.Converter;
			bindingExtension58.TypedBinding.ConverterParameter = bindingExtension58.ConverterParameter;
			bindingExtension58.TypedBinding.StringFormat = bindingExtension58.StringFormat;
			bindingExtension58.TypedBinding.Source = bindingExtension58.Source;
			bindingExtension58.TypedBinding.UpdateSourceEventName = bindingExtension58.UpdateSourceEventName;
			bindingExtension58.TypedBinding.FallbackValue = bindingExtension58.FallbackValue;
			bindingExtension58.TypedBinding.TargetNullValue = bindingExtension58.TargetNullValue;
			BindingBase typedBinding57 = bindingExtension58.TypedBinding;
			label77.SetBinding(Label.TextProperty, typedBinding57);
			label77.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout6.Children.Add(label77);
			verticalStackLayout15.Children.Add(horizontalStackLayout6);
			bindingExtension59.Path = "HasEnergyUsed";
			bindingExtension59.TypedBinding = new TypedBinding<DriveCycleV2, bool>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.HasEnergyUsed, true) : default((bool, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "HasEnergyUsed")
			});
			bindingExtension59.TypedBinding.Mode = bindingExtension59.Mode;
			bindingExtension59.TypedBinding.Converter = bindingExtension59.Converter;
			bindingExtension59.TypedBinding.ConverterParameter = bindingExtension59.ConverterParameter;
			bindingExtension59.TypedBinding.StringFormat = bindingExtension59.StringFormat;
			bindingExtension59.TypedBinding.Source = bindingExtension59.Source;
			bindingExtension59.TypedBinding.UpdateSourceEventName = bindingExtension59.UpdateSourceEventName;
			bindingExtension59.TypedBinding.FallbackValue = bindingExtension59.FallbackValue;
			bindingExtension59.TypedBinding.TargetNullValue = bindingExtension59.TargetNullValue;
			BindingBase typedBinding58 = bindingExtension59.TypedBinding;
			horizontalStackLayout7.SetBinding(VisualElement.IsVisibleProperty, typedBinding58);
			horizontalStackLayout7.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension284.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension315 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider184 = new XamlServiceProvider();
			Type? typeFromHandle158 = typeof(IProvideValueTarget);
			int length24;
			object[] array157 = new object[(length24 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array157, 4, length24);
			array157[0] = label78;
			array157[1] = horizontalStackLayout7;
			array157[2] = verticalStackLayout15;
			array157[3] = border5;
			object obj240;
			xamlServiceProvider184.Add(typeFromHandle158, obj240 = new SimpleValueTargetProvider(array157, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider184.Add(typeof(IReferenceProvider), obj240);
			xamlServiceProvider184.Add(typeof(IRootObjectProvider), obj240);
			xamlServiceProvider184.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(846, 37)));
			object obj241 = staticResourceExtension315.ProvideValue(xamlServiceProvider184);
			label78.SetValue(VisualElement.StyleProperty, (obj241 == null || !typeof(BindingBase).IsAssignableFrom(obj241.GetType())) ? obj241 : obj241);
			label78.SetValue(Label.TextProperty, "\ud83d\udcc9");
			label78.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout7.Children.Add(label78);
			staticResourceExtension285.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension316 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider185 = new XamlServiceProvider();
			Type? typeFromHandle159 = typeof(IProvideValueTarget);
			int length25;
			object[] array158 = new object[(length25 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array158, 4, length25);
			array158[0] = label79;
			array158[1] = horizontalStackLayout7;
			array158[2] = verticalStackLayout15;
			array158[3] = border5;
			object obj242;
			xamlServiceProvider185.Add(typeFromHandle159, obj242 = new SimpleValueTargetProvider(array158, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider185.Add(typeof(IReferenceProvider), obj242);
			xamlServiceProvider185.Add(typeof(IRootObjectProvider), obj242);
			xamlServiceProvider185.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(850, 37)));
			object obj243 = staticResourceExtension316.ProvideValue(xamlServiceProvider185);
			label79.SetValue(VisualElement.StyleProperty, (obj243 == null || !typeof(BindingBase).IsAssignableFrom(obj243.GetType())) ? obj243 : obj243);
			translateExtension33.Text = "TripsPage_Consumption";
			BindingBase binding52 = ((IMarkupExtension<BindingBase>)translateExtension33).ProvideValue((IServiceProvider)null);
			label79.SetBinding(Label.TextProperty, binding52);
			label79.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout7.Children.Add(label79);
			staticResourceExtension286.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension317 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider186 = new XamlServiceProvider();
			Type? typeFromHandle160 = typeof(IProvideValueTarget);
			int length26;
			object[] array159 = new object[(length26 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array159, 4, length26);
			array159[0] = label80;
			array159[1] = horizontalStackLayout7;
			array159[2] = verticalStackLayout15;
			array159[3] = border5;
			object obj244;
			xamlServiceProvider186.Add(typeFromHandle160, obj244 = new SimpleValueTargetProvider(array159, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider186.Add(typeof(IReferenceProvider), obj244);
			xamlServiceProvider186.Add(typeof(IRootObjectProvider), obj244);
			xamlServiceProvider186.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(853, 40)));
			object obj245 = staticResourceExtension317.ProvideValue(xamlServiceProvider186);
			label80.SetValue(VisualElement.StyleProperty, (obj245 == null || !typeof(BindingBase).IsAssignableFrom(obj245.GetType())) ? obj245 : obj245);
			bindingExtension60.StringFormat = "{0:0.##}";
			bindingExtension60.Path = "AvgEnergyConsumption";
			bindingExtension60.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.AvgEnergyConsumption, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "AvgEnergyConsumption")
			});
			bindingExtension60.TypedBinding.Mode = bindingExtension60.Mode;
			bindingExtension60.TypedBinding.Converter = bindingExtension60.Converter;
			bindingExtension60.TypedBinding.ConverterParameter = bindingExtension60.ConverterParameter;
			bindingExtension60.TypedBinding.StringFormat = bindingExtension60.StringFormat;
			bindingExtension60.TypedBinding.Source = bindingExtension60.Source;
			bindingExtension60.TypedBinding.UpdateSourceEventName = bindingExtension60.UpdateSourceEventName;
			bindingExtension60.TypedBinding.FallbackValue = bindingExtension60.FallbackValue;
			bindingExtension60.TypedBinding.TargetNullValue = bindingExtension60.TargetNullValue;
			BindingBase typedBinding59 = bindingExtension60.TypedBinding;
			label80.SetBinding(Label.TextProperty, typedBinding59);
			horizontalStackLayout7.Children.Add(label80);
			staticResourceExtension287.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension318 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider187 = new XamlServiceProvider();
			Type? typeFromHandle161 = typeof(IProvideValueTarget);
			int length27;
			object[] array160 = new object[(length27 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array160, 4, length27);
			array160[0] = label81;
			array160[1] = horizontalStackLayout7;
			array160[2] = verticalStackLayout15;
			array160[3] = border5;
			object obj246;
			xamlServiceProvider187.Add(typeFromHandle161, obj246 = new SimpleValueTargetProvider(array160, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider187.Add(typeof(IReferenceProvider), obj246);
			xamlServiceProvider187.Add(typeof(IRootObjectProvider), obj246);
			xamlServiceProvider187.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(855, 37)));
			object obj247 = staticResourceExtension318.ProvideValue(xamlServiceProvider187);
			label81.SetValue(VisualElement.StyleProperty, (obj247 == null || !typeof(BindingBase).IsAssignableFrom(obj247.GetType())) ? obj247 : obj247);
			bindingExtension61.Path = "AvgEnergyConsumptionUnit";
			bindingExtension61.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.AvgEnergyConsumptionUnit, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "AvgEnergyConsumptionUnit")
			});
			bindingExtension61.TypedBinding.Mode = bindingExtension61.Mode;
			bindingExtension61.TypedBinding.Converter = bindingExtension61.Converter;
			bindingExtension61.TypedBinding.ConverterParameter = bindingExtension61.ConverterParameter;
			bindingExtension61.TypedBinding.StringFormat = bindingExtension61.StringFormat;
			bindingExtension61.TypedBinding.Source = bindingExtension61.Source;
			bindingExtension61.TypedBinding.UpdateSourceEventName = bindingExtension61.UpdateSourceEventName;
			bindingExtension61.TypedBinding.FallbackValue = bindingExtension61.FallbackValue;
			bindingExtension61.TypedBinding.TargetNullValue = bindingExtension61.TargetNullValue;
			BindingBase typedBinding60 = bindingExtension61.TypedBinding;
			label81.SetBinding(Label.TextProperty, typedBinding60);
			label81.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout7.Children.Add(label81);
			verticalStackLayout15.Children.Add(horizontalStackLayout7);
			horizontalStackLayout8.SetValue(StackBase.SpacingProperty, 6.0);
			staticResourceExtension288.Key = "MetricIconStyle";
			StaticResourceExtension staticResourceExtension319 = new StaticResourceExtension
			{
				Key = "MetricIconStyle"
			};
			XamlServiceProvider xamlServiceProvider188 = new XamlServiceProvider();
			Type? typeFromHandle162 = typeof(IProvideValueTarget);
			int length28;
			object[] array161 = new object[(length28 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array161, 4, length28);
			array161[0] = label82;
			array161[1] = horizontalStackLayout8;
			array161[2] = verticalStackLayout15;
			array161[3] = border5;
			object obj248;
			xamlServiceProvider188.Add(typeFromHandle162, obj248 = new SimpleValueTargetProvider(array161, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider188.Add(typeof(IReferenceProvider), obj248);
			xamlServiceProvider188.Add(typeof(IRootObjectProvider), obj248);
			xamlServiceProvider188.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(862, 37)));
			object obj249 = staticResourceExtension319.ProvideValue(xamlServiceProvider188);
			label82.SetValue(VisualElement.StyleProperty, (obj249 == null || !typeof(BindingBase).IsAssignableFrom(obj249.GetType())) ? obj249 : obj249);
			label82.SetValue(Label.TextProperty, "\ud83d\udcb0");
			label82.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout8.Children.Add(label82);
			staticResourceExtension289.Key = "MetricTitleStyle";
			StaticResourceExtension staticResourceExtension320 = new StaticResourceExtension
			{
				Key = "MetricTitleStyle"
			};
			XamlServiceProvider xamlServiceProvider189 = new XamlServiceProvider();
			Type? typeFromHandle163 = typeof(IProvideValueTarget);
			int length29;
			object[] array162 = new object[(length29 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array162, 4, length29);
			array162[0] = label83;
			array162[1] = horizontalStackLayout8;
			array162[2] = verticalStackLayout15;
			array162[3] = border5;
			object obj250;
			xamlServiceProvider189.Add(typeFromHandle163, obj250 = new SimpleValueTargetProvider(array162, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider189.Add(typeof(IReferenceProvider), obj250);
			xamlServiceProvider189.Add(typeof(IRootObjectProvider), obj250);
			xamlServiceProvider189.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(866, 37)));
			object obj251 = staticResourceExtension320.ProvideValue(xamlServiceProvider189);
			label83.SetValue(VisualElement.StyleProperty, (obj251 == null || !typeof(BindingBase).IsAssignableFrom(obj251.GetType())) ? obj251 : obj251);
			translateExtension34.Text = "TripsPage_CostsFE";
			BindingBase binding53 = ((IMarkupExtension<BindingBase>)translateExtension34).ProvideValue((IServiceProvider)null);
			label83.SetBinding(Label.TextProperty, binding53);
			label83.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout8.Children.Add(label83);
			staticResourceExtension290.Key = "MetricValueStyle";
			StaticResourceExtension staticResourceExtension321 = new StaticResourceExtension
			{
				Key = "MetricValueStyle"
			};
			XamlServiceProvider xamlServiceProvider190 = new XamlServiceProvider();
			Type? typeFromHandle164 = typeof(IProvideValueTarget);
			int length30;
			object[] array163 = new object[(length30 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array163, 4, length30);
			array163[0] = label84;
			array163[1] = horizontalStackLayout8;
			array163[2] = verticalStackLayout15;
			array163[3] = border5;
			object obj252;
			xamlServiceProvider190.Add(typeFromHandle164, obj252 = new SimpleValueTargetProvider(array163, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider190.Add(typeof(IReferenceProvider), obj252);
			xamlServiceProvider190.Add(typeof(IRootObjectProvider), obj252);
			xamlServiceProvider190.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(869, 40)));
			object obj253 = staticResourceExtension321.ProvideValue(xamlServiceProvider190);
			label84.SetValue(VisualElement.StyleProperty, (obj253 == null || !typeof(BindingBase).IsAssignableFrom(obj253.GetType())) ? obj253 : obj253);
			bindingExtension62.StringFormat = "{0:0.##}";
			bindingExtension62.Path = "CostsTotal";
			bindingExtension62.TypedBinding = new TypedBinding<DriveCycleV2, double>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.CostsTotal, true) : default((double, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "CostsTotal")
			});
			bindingExtension62.TypedBinding.Mode = bindingExtension62.Mode;
			bindingExtension62.TypedBinding.Converter = bindingExtension62.Converter;
			bindingExtension62.TypedBinding.ConverterParameter = bindingExtension62.ConverterParameter;
			bindingExtension62.TypedBinding.StringFormat = bindingExtension62.StringFormat;
			bindingExtension62.TypedBinding.Source = bindingExtension62.Source;
			bindingExtension62.TypedBinding.UpdateSourceEventName = bindingExtension62.UpdateSourceEventName;
			bindingExtension62.TypedBinding.FallbackValue = bindingExtension62.FallbackValue;
			bindingExtension62.TypedBinding.TargetNullValue = bindingExtension62.TargetNullValue;
			BindingBase typedBinding61 = bindingExtension62.TypedBinding;
			label84.SetBinding(Label.TextProperty, typedBinding61);
			horizontalStackLayout8.Children.Add(label84);
			staticResourceExtension291.Key = "MetricUnitStyle";
			StaticResourceExtension staticResourceExtension322 = new StaticResourceExtension
			{
				Key = "MetricUnitStyle"
			};
			XamlServiceProvider xamlServiceProvider191 = new XamlServiceProvider();
			Type? typeFromHandle165 = typeof(IProvideValueTarget);
			int length31;
			object[] array164 = new object[(length31 = parentValues2.Length) + 4];
			Array.Copy(parentValues2, 0, array164, 4, length31);
			array164[0] = label85;
			array164[1] = horizontalStackLayout8;
			array164[2] = verticalStackLayout15;
			array164[3] = border5;
			object obj254;
			xamlServiceProvider191.Add(typeFromHandle165, obj254 = new SimpleValueTargetProvider(array164, VisualElement.StyleProperty, new NameScope[9] { nameScope956, nameScope956, nameScope956, nameScope956, nameScope956, nameScope954, nameScope259, nameScope257, nameScope29 }, root2));
			xamlServiceProvider191.Add(typeof(IReferenceProvider), obj254);
			xamlServiceProvider191.Add(typeof(IRootObjectProvider), obj254);
			xamlServiceProvider191.Add(typeof(IXmlLineInfoProvider), new XmlLineInfoProvider(new XmlLineInfo(871, 37)));
			object obj255 = staticResourceExtension322.ProvideValue(xamlServiceProvider191);
			label85.SetValue(VisualElement.StyleProperty, (obj255 == null || !typeof(BindingBase).IsAssignableFrom(obj255.GetType())) ? obj255 : obj255);
			bindingExtension63.Path = "Currency";
			bindingExtension63.TypedBinding = new TypedBinding<DriveCycleV2, string>((DriveCycleV2 P_0) => (P_0 != null) ? (P_0.Currency, true) : default((string, bool)), null, new Tuple<Func<DriveCycleV2, object>, string>[1]
			{
				new Tuple<Func<DriveCycleV2, object>, string>((DriveCycleV2 P_0) => P_0, "Currency")
			});
			bindingExtension63.TypedBinding.Mode = bindingExtension63.Mode;
			bindingExtension63.TypedBinding.Converter = bindingExtension63.Converter;
			bindingExtension63.TypedBinding.ConverterParameter = bindingExtension63.ConverterParameter;
			bindingExtension63.TypedBinding.StringFormat = bindingExtension63.StringFormat;
			bindingExtension63.TypedBinding.Source = bindingExtension63.Source;
			bindingExtension63.TypedBinding.UpdateSourceEventName = bindingExtension63.UpdateSourceEventName;
			bindingExtension63.TypedBinding.FallbackValue = bindingExtension63.FallbackValue;
			bindingExtension63.TypedBinding.TargetNullValue = bindingExtension63.TargetNullValue;
			BindingBase typedBinding62 = bindingExtension63.TypedBinding;
			label85.SetBinding(Label.TextProperty, typedBinding62);
			label85.SetValue(View.VerticalOptionsProperty, LayoutOptions.End);
			horizontalStackLayout8.Children.Add(label85);
			verticalStackLayout15.Children.Add(horizontalStackLayout8);
			border5.SetValue(Border.ContentProperty, verticalStackLayout15);
			return border5;
		};
		collectionView.SetValue(ItemsView.ItemTemplateProperty, dataTemplate2);
		grid32.Children.Add(collectionView);
		tripsPage.SetValue(ContentPage.ContentProperty, grid32);
	}
}
